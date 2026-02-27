using System;
using System.Data;
using Customer.Framework.Data;
using Solva.Framework.Comm;
using Solva.Framework.Data;
using System.Collections.Generic;
using Solva.SPC.ControlChart;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using System.Net;
using System.Drawing;
using DevExpress.XtraGrid.Views.Base;
using System.IO;
using System.ComponentModel;
using System.Linq;
using System.Drawing.Imaging;
using Solva.Framework.DB;
using RawInput_dll;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Text;
using System.IO.Ports;
using System.Threading.Tasks;

namespace Customer.SPC.Business
{
    // 계량형 관리도
    public partial class InputMeasureData_SEAN : BaseForm, IStepData
    {
        // 2020-12-30 DataInfo의 문장을 이동 함
        public static string DataTypeDatabase = "dtDatabase";
        // 2020-12-30 이동 
        private string QUA_TYPE = "N";
        //
        #region Variable & Constants 일반
        DataTable dtUser = new DataTable();
        DataTable dtDataInputInfo = new DataTable();
        DataTable dtDataInputInfoBackup = new DataTable();
        DataTable dtSpectInfo = new DataTable();

        ControlDiagram controldiagram = new ControlDiagram();

        string strServerUserId = string.Empty;
        string strServerPassword = string.Empty;
        string strServerFolder = string.Empty;
        string strFactoryName = string.Empty;

        private bool IsCasQcMng = false; //공통코드 옵션으로 빼자

        string nameField = "NAME_K";

        BackgroundWorker imageDownload = new BackgroundWorker();
        
        bool bFirst = true;
        /// <summary>
        /// 데이터 읽기 기능을 사용중인지 확인합니다.
        /// </summary>
        bool isReadDatabase = false;
        #endregion

        #region Variable & Constants 키보드 입력 관련
        private readonly RawInput _rawinput;
        const bool CaptureOnlyInForeground = true;
        DataTable dtDevice = new DataTable();

        clsVirualDiviceInput deviceInput = new clsVirualDiviceInput();

        IntPtr handle;
        #endregion

        #region Init & Base Event
        // 생성자
        public InputMeasureData_SEAN(IntPtr _handle)
        {
            InitializeComponent();

            dtDevice = Query.Instance.GetDeviceList();

            LoadCasInputOption();
            IsCasQcMng = chkIsCas.Checked;

            handle = _handle;

            if (!IsCasQcMng)
            {
                AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
                _rawinput = new RawInput(handle, CaptureOnlyInForeground, dtDevice);
                _rawinput.KeyPressed += OnKeyPressed;
            }
            // Webview초기화
            _ = InitializeWebView2Async();
        }
        // 폼로드
        private void SPC003010_Load(object sender, EventArgs e)
        {
            InitControl();

            LoadServerInfo();
            InitImageDownloader();


            LoadFactoryName();
            LoadNoImage(strFactoryName, 10, 10);

            string strHQ = AppConfigHelper.readAppSetting("INPUT_HQ");
            if (!strHQ.Trim().Equals("")) cboHQ.EditValue = strHQ;
            string strHQUNIT = AppConfigHelper.readAppSetting("INPUT_HQUNIT");
            if (!strHQUNIT.Trim().Equals("")) cboHQUNIT.EditValue = strHQUNIT;
            string strFactId = AppConfigHelper.readAppSetting("INPUT_FACT_ID");
            if (!strFactId.Trim().Equals("")) cboFactory.EditValue = strFactId;
            string strProcId = AppConfigHelper.readAppSetting("INPUT_PROC_ID");
            if (!strProcId.Trim().Equals("")) cboProcId.EditValue = strProcId;
            string strLineId = AppConfigHelper.readAppSetting("INPUT_LINE_ID");
            if (!strLineId.Trim().Equals("")) cboLineId.EditValue = strLineId;
            string strUserId = AppConfigHelper.readAppSetting("INPUT_USER_ID");
            if (!strUserId.Trim().Equals("")) cboUserId.EditValue = strUserId;
            string strGodsId = AppConfigHelper.readAppSetting("INPUT_GODS_ID");
            if (!strGodsId.Trim().Equals("")) cboGodsId.EditValue = strGodsId;

            bFirst = false;

            if (!bFirst)
            {
                if (imageDownload.IsBusy)
                {
                    imageDownload.CancelAsync();
                }

                imageDownload.RunWorkerAsync();
            }
        }

        private enum ImgFit { Contain, Cover, Original }

        private string BuildImageHtml(string imgPath, ImgFit fit, bool allowScroll)
        {
            string uri = new Uri(imgPath).AbsoluteUri;
            string fitCss = fit == ImgFit.Cover ? "cover" :
                            fit == ImgFit.Contain ? "contain" : "none";
            string overflow = allowScroll ? "auto" : "hidden";

            return $@"<!doctype html>
<html>
<head><meta charset='utf-8'>
<style>
html,body{{height:100%;margin:0;background:#fff;}}
.wrapper{{position:fixed;inset:0;background:#fff;overflow:{overflow};}}
.wrapper img{{
  position:absolute;inset:0;width:100%;height:100%;
  object-fit:{fitCss};
}}
</style>
</head>
<body>
  <div class='wrapper'><img src=""{uri}"" alt=""img""></div>
</body>
</html>";
        }

        private async Task NavigateImageWithHtmlAsync(string imgPath, ImgFit fit, bool allowScroll, bool allowZoom)
        {
            await InitializeWebView2Async();
            webView2.CoreWebView2.Settings.IsZoomControlEnabled = allowZoom; // Ctrl+휠/핀치 줌 제어

            string html = BuildImageHtml(imgPath, fit, allowScroll);
            string htmlFile = Path.Combine(Path.GetTempPath(), $"wv2_{Guid.NewGuid():N}.html");
            File.WriteAllText(htmlFile, html, Encoding.UTF8);

            webView2.CoreWebView2.Navigate(new Uri(htmlFile).AbsoluteUri);
        }

        private async Task InitializeWebView2Async()
        {
            try
            {
                if (webView2.CoreWebView2 == null)
                {
                    await webView2.EnsureCoreWebView2Async(null);
                    webView2.DefaultBackgroundColor = Color.White;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("WebView2 초기화 실패: " + ex.Message);
            }
        }

        private async Task NavigateFileAsync(string localPath)
        {
            if (string.IsNullOrWhiteSpace(localPath) || !File.Exists(localPath))
                throw new FileNotFoundException("파일을 찾을 수 없습니다.", localPath);

            if (webView2.InvokeRequired)
            {
                await (Task)webView2.Invoke(new Func<Task>(() => NavigateFileAsync(localPath)));
                return;
            }

            await InitializeWebView2Async();

            string uri = new Uri(localPath).AbsoluteUri;
            webView2.CoreWebView2.Navigate(uri);
        }

        private string CreateNoImageWithText(string StrMessage, float x, float y)
        {
            Bitmap img = clsCommonFunction.SetBitmapImgByCompany(this);
            using (Graphics g = Graphics.FromImage(img))
            using (SolidBrush brush = new SolidBrush(Color.Black))
            using (Font font = new Font("맑은 고딕", 11.25F, FontStyle.Bold))
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                g.DrawString(StrMessage ?? string.Empty, font, brush, x, y);
            }
            string tmpFilePath = Path.Combine(Application.StartupPath, "tmpImage.bmp");
            DeleteTmpFile(tmpFilePath);
            img.Save(tmpFilePath, ImageFormat.Bmp);
            img.Dispose();
            return tmpFilePath;
        }

        private async Task ShowNoImageAsync(string message, float x, float y)
        {
            string tmp = CreateNoImageWithText(message, x, y);
            // 화면 꽉 채움(자유롭게 Cover/Contain 선택), 스크롤/줌 금지
            await NavigateImageWithHtmlAsync(tmp, ImgFit.Cover, allowScroll: false, allowZoom: false);
        }

        private async void LoadNoImage(string strMessage, float x, float y)
        {
            try
            {
                if (webView2.InvokeRequired)
                {
                    await (Task)webView2.Invoke(new Func<Task>(() => ShowNoImageAsync(strMessage, x, y)));
                }
                else
                {
                    await ShowNoImageAsync(strMessage, x, y);
                }
            }
            catch { }
        }


        private void InputMeasureData_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (_rawinput != null)
                {
                    _rawinput.KeyPressed -= OnKeyPressed;
                    _rawinput.RemoveMessageFilter();
                    _rawinput.ReleaseHandle();
                }

                if (isReadDatabase)
                {
                    timerDbRead.Enabled = false;
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void InitControl()
        {
            DataTable dtFactory = Query.Instance.GetInputFactory("N");

            //2020-09-24 김건호 콤보박스 컬럼 한글로 변경
            dtFactory.Columns["FACT_ID"].Caption = "공장ID";
            dtFactory.Columns["FACT_NAME"].Caption = "공장명";
            cboFactory.InitGridLookUpEdit(dtFactory, "FACT_NAME", "FACT_ID");
            cboFactory.SetColumnHeader(true);

            DataTable dtHQ = Query.Instance.GetInputHQList("N");

            dtHQ.Columns["HQ"].Caption = "회사ID";
            dtHQ.Columns["HQ_NAME"].Caption = "회사명";
            cboHQ.InitGridLookUpEdit(dtHQ, "HQ_NAME", "HQ");
            cboHQ.SetColumnHeader(true);

            DataTable dtHQUNIT = Query.Instance.GetInputHQUnitList("N");

            dtHQUNIT.Columns["HQUNIT"].Caption = "본부ID";
            dtHQUNIT.Columns["HQUNIT_NAME"].Caption = "본부명";
            cboHQUNIT.InitGridLookUpEdit(dtHQUNIT, "HQUNIT_NAME", "HQUNIT");
            cboHQUNIT.SetColumnHeader(true);

            DataTable dtProcess = Query.Instance.GetInputProcId("N");
            dtProcess.Columns["PROC_ID"].Caption = "공정ID";
            dtProcess.Columns["PROC_NAME"].Caption = "공정명";

            cboProcId.InitGridLookUpEdit(dtProcess, "PROC_NAME", "PROC_ID");
            cboProcId.SetColumnHeader(true);

            DataTable dtLine = Query.Instance.GetInputLine("N");
            dtLine.Columns["LINE_ID"].Caption = "설비ID";
            dtLine.Columns["LINE_NAME"].Caption = "설비명";

            cboLineId.InitGridLookUpEdit(dtLine, "LINE_NAME", "LINE_ID");
            cboLineId.SetColumnHeader(true);

            dtUser = Query.Instance.GetUserList();
            dtUser.Columns["USER_ID"].Caption = "검사자ID";
            dtUser.Columns["USER_NAME"].Caption = "검사자명";

            cboUserId.InitGridLookUpEdit(dtUser, "USER_ID", "USER_ID");
            cboUserId.EditValue = UserInfo.UserID;

            cboFactory.Select();
        }

        #endregion

        #region 이벤트
        private void cboHQ_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                LoadGoodsList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboHQUNIT_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                LoadGoodsList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboFactory_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                LoadGoodsList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboProcId_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                LoadGoodsList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboLineId_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                LoadGoodsList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboGodsId_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                deviceInput.ClearValue();

                string strHQ = cboHQ.GetSelectedValueMember("HQ");
                string strHQUNIT = cboHQUNIT.GetSelectedValueMember("HQUNIT");
                string strFactId = cboFactory.GetSelectedValueMember("FACT_ID");
                string strProcId = cboProcId.GetSelectedValueMember("PROC_ID");
                string strLineId = cboLineId.GetSelectedValueMember("LINE_ID");
                string strGodsId = cboGodsId.GetSelectedValueMember("GODS_ID");

                LoadGoodsInspectList(strHQ, strHQUNIT, strFactId, strProcId, strGodsId, strLineId);

                string filename = string.Empty;
                string filepath = string.Empty;

                if (dtSpectInfo != null && dtSpectInfo.Rows.Count > 0)
                {
                    filename = dtSpectInfo.Rows[0]["FILENAME"].ToString();
                    filepath = dtSpectInfo.Rows[0]["PATH"].ToString();
                }

                //ShowDiagram(filepath, filename, strServerUserId, strServerPassword);
                if (!bFirst)
                {
                    if (imageDownload.IsBusy)
                    {
                        imageDownload.CancelAsync();
                    }

                    imageDownload.RunWorkerAsync();
                }

                timerDbRead.Enabled = false;
                isReadDatabase = false;

                // 2020-12-22 성진산업에서 검사규격 오표기 문제 확인
                // 해당 코드 실행 시 검사규격이 어떤 계산된 값이 표기됨
                // Application.DoEvents();

                SetShowDetailSpecInfo(chkShowSpecInfo.Checked);

                GotoFirtX1Column();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboUserId_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                SetUserName();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboUserId_ucKeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    GotoFirtX1Column();
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void btnClearItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (gdInputData.DataSource == null || gvInputData.Columns.Count < 2) return;

                string strInspId = gvInputData.FocusedColumn.FieldName;
                string strInspName = gvInputData.FocusedColumn.Caption;

                DialogResult dResult = MessageBox.Show($"{strInspName} 항목에 입력한 측정값을 초기화 하시겠습니까?", "그리드에 있는 데이터가 초기화니다.");
                if (dResult == DialogResult.Cancel) return;

                for (int i = 0; i < gvInputData.DataRowCount; i++)
                {
                    if (i >= GetRowIndex(InputGridIdx.eX1))
                    {
                        gvInputData.SetRowCellValue(i, strInspId, "");
                    }
                }

                GotoFirtX1Column();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            try
            {
                if (gdInputData.DataSource == null || gvInputData.Columns.Count < 2) return;

                DialogResult dResult = MessageBox.Show($"그리드에 입력한 모든 측정값을 초기화 하시겠습니까?", "그리드에 있는 데이터가 초기화니다.");
                if (dResult == DialogResult.Cancel) return;

                foreach (GridColumn col in gvInputData.Columns)
                {
                    if (!col.FieldName.Equals("검사항목"))
                    {
                        for (int i = 0; i < gvInputData.DataRowCount; i++)
                        {
                            if (i >= GetRowIndex(InputGridIdx.eX1))
                            {
                                gvInputData.SetRowCellValue(i, col.FieldName, "");
                            }
                        }
                    }
                }

                GotoFirtX1Column();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            try
            {
                if (gdInputData.DataSource == null || gvInputData.Columns.Count < 2)
                {
                    MessageBox.Show("데이터가 존재하지 않습니다.");
                    return;
                }

                DataResult dataresult2 = chkDataExist2();
                if (dataresult2 == DataResult.eNoData)
                {
                    MessageBox.Show("데이터가 입력 되지 않았습니다", "DATA 입력");
                    return;
                }

                string strHogi = txtHogi.Text;
                bool IsHogi = false;

                if (String.IsNullOrEmpty(strHogi))
                {
                    popWarnning warnning = new popWarnning("차대No. 입력되지 않았습니다. 그래고 등록하시겠습니까?", "차대No. 미입력");
                    DialogResult dResult = warnning.ShowDialog();
                    if (dResult == DialogResult.Cancel) return;
                }
                else 
                {
                    IsHogi = chkHogi(strHogi);

                    if (IsHogi == true)
                    {
                        popWarnning warnning = new popWarnning("차대No. 이미 등록되었습니다. 그래고 등록하시겠습니까?", "차대No. 존재");
                        DialogResult dResult = warnning.ShowDialog();
                        if (dResult == DialogResult.Cancel) return;
                    }
                }
                    
                DataResult dataresult = chkDataAbnormalSpecOut();
                if (dataresult == DataResult.eSpecOut)
                {
                    DialogResult dResultCheck = MessageBox.Show("※※ 회사/본부 구분을 제대로 확인하셨습니까? ※※", "DATA 입력", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dResultCheck == DialogResult.Yes)
                    {
                        popWarnning warnning = new popWarnning("규격이탈 되었습니다. 등록 하시겠습니까?", "규격 이탈");
                        DialogResult dResult = warnning.ShowDialog();
                        if (dResult == DialogResult.Cancel) return;
                    }
                    else
                    {
                        return;
                    }
                }
                else if (dataresult == DataResult.eAbnormal)
                {
                    DialogResult dResultCheck = MessageBox.Show("※※ 회사/본부 구분을 제대로 확인하셨습니까? ※※", "DATA 입력", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dResultCheck == DialogResult.Yes)
                    {
                        popWarnning warnning = new popWarnning("이상발생 되었습니다. 등록 하시겠습니까?", "이상 발생");
                        DialogResult dResult = warnning.ShowDialog();
                        if (dResult == DialogResult.Cancel) return;
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    DialogResult dResultCheck = MessageBox.Show("※※ 회사/본부 구분을 제대로 확인하셨습니까? ※※", "DATA 입력", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dResultCheck == DialogResult.Yes)
                    {
                        DialogResult dResult2 = MessageBox.Show("등록 하시겠습니까?", "DATA 입력", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dResult2 == DialogResult.No) return;
                    }
                    else
                    {
                        return;
                    }
                }

                //if (chkSampleSizeCNT()) //각 컬럼별 시료수 체크로직 필요?? U1
                //{
                //    MessageBox.Show("입력하신 데이터와 시료수와 맞지 않습니다.");
                //    return;
                //}
                if (isReadDatabase)
                {
                    timerDbRead.Enabled = false;
                    SaveMeasureDataByRowSeq();
                    timerDbRead.Enabled = true;
                }
                else
                {
                    SaveMeasureData();
                    txtHogi.Clear();
                }

                ClearData();

                //2020-12-08  저장후 입력칸 다시 올라오는 부분  blocking
                //cboGodsId_EditValueChanged(null, null);

                //2020-06-29 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //관리도  View 선택시 챠트 표현 
                // 모달이 아닌 별도의 창으로
                // 측정값 하나가 저장되면
                //창이 없으면 popup을 띄우며 데이타를 보여준다
                //창이 있으면 앞으로 나오게 하고 데이터를 보여준다
                if (chkChartView.Checked)
                {
                    string strHQ = cboHQ.GetSelectedValueMember("HQ");
                    string strHQUNIT = cboHQUNIT.GetSelectedValueMember("HQUNIT");
                    string strFactId = cboFactory.GetSelectedValueMember("FACT_ID");
                    string strProcId = cboProcId.GetSelectedValueMember("PROC_ID");
                    string strLineId = cboLineId.GetSelectedValueMember("LINE_ID");
                    string strGodsId = cboGodsId.GetSelectedValueMember("GODS_ID");

                    DataTable dtInsp = Query.Instance.GetGoodsInspectList(strHQ, strHQUNIT, strFactId, strProcId, strGodsId, strLineId, "N");
                    if (dtInsp != null && dtInsp.Rows.Count > 0)
                    {
                        // 값 설정
                        InspectionSelectInfo insp = new InspectionSelectInfo(dtInsp.Rows[0]);
                        insp.DateFrom = dtDate.Value.ToString("yyyy-MM-dd");
                        insp.DateTo = dtDate.Value.ToString("yyyy-MM-dd");

                        if (!Application.OpenForms.Cast<Form>().Any(form => form.Name == "popSPC3010"))
                        {
                            popSPC3010 childForm = new popSPC3010();
                            if (childForm != null)
                            {
                                childForm.DbHelper = this.DbHelper;
                                childForm.showWaitForm = new BaseForm.MyEventHandler(showWaitForm);
                                childForm.closeWiatForm = new BaseForm.MyEventHandler(closeWiatForm);
                                childForm.clearContextMenu();
                                childForm.EditableMenu = false;
                                //childForm.MenuData.Save_Yn = "N";
                                childForm.Show();
                                childForm.BringToFront();
                                childForm.PopQuery(insp);
                            }
                        }
                        else
                        {
                            Form childForm = Application.OpenForms["popSPC3010"];
                            if (childForm != null)
                            {
                                ((popSPC3010)childForm).PopQuery(insp);
                                childForm.Invalidate();
                                // 활성화
                                childForm.Activate();
                                childForm.BringToFront();
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("저장되었습니다.", "DATA 입력");
                }

                GotoFirtX1Column();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void timerInput_Tick(object sender, EventArgs e)
        {
            try
            {
                UpdateCurrentTime();

                CalculateAverage();

                UpdateResultStatus();

            }
            catch (Exception ex)
            {

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (gvInputData.IsVisible)
                {
                    timer1.Enabled = false;
                    gvInputData.ShowEditor();
                }
            }
            catch
            {

            }
        }


        private void chkShowSpecInfo_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ChangeInputGrid(chkShowSpecInfo.Checked);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        #endregion

        #region 툴바 버튼
        // 조회
        public override void doQuery()
        {

        }

        public override void doSave()
        {
            btnSave.PerformClick();
            deviceInput.ClearValue();
        }

        #endregion

        #region 일반함수
        public bool IsEditableData()
        {
            try
            {
                string value = AppConfigHelper.readAppSetting("AddTime");
                string valueReal = clsCrypt.DESDecrypt(value);

                if (valueReal == "1")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public void Move_Next_Editable_Cell(object sender)
        {
            ColumnView view = sender as ColumnView;

            int colHandle = view.FocusedColumn.AbsoluteIndex;
            int rowHandle = view.FocusedRowHandle;
            int sampleCount = Convert.ToInt32(GetSpecData(view.FocusedColumn.FieldName, "SAMPLESIZE"));
            int visiableColHandle = view.FocusedColumn.VisibleIndex;

            while (true)
            {
                if (view.Columns[colHandle].Visible)
                {
                    rowHandle++;

                    if (rowHandle >= (GetRowIndex(InputGridIdx.eX1) + sampleCount))
                    {
                        rowHandle = GetRowIndex(InputGridIdx.eX1);

                        ++visiableColHandle;

                        foreach (GridColumn col in view.Columns)
                        {
                            if (col.VisibleIndex == visiableColHandle)
                            {
                                colHandle = col.AbsoluteIndex;
                                break;
                            }
                        }

                        if (colHandle > view.Columns.Count - 1) return;
                        else if (view.Columns[colHandle].Visible) break;
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    ++visiableColHandle;

                    foreach (GridColumn col in view.Columns)
                    {
                        if (col.VisibleIndex == visiableColHandle)
                        {
                            colHandle = col.AbsoluteIndex;
                            break;
                        }
                    }

                    if (colHandle > view.Columns.Count - 1) return;
                }
            }

            view.FocusedColumn = view.Columns[colHandle];
            view.FocusedRowHandle = rowHandle;
            view.ShowEditor();
        }

        public bool Move_Next_Editable_Cell2(object sender)
        {
            if (chkCursorDirect.Checked) return Move_Next_Editable_Cell_Right(sender);
            else return Move_Next_Editable_Cell_Bottom(sender);
        }

        public bool Move_Next_Editable_Cell_Bottom(object sender)
        {
            ColumnView view = sender as ColumnView;

            if (view == null) return false;

            int colHandle = view.FocusedColumn.AbsoluteIndex;
            int rowHandle = view.FocusedRowHandle;
            int sampleCount = Convert.ToInt32(GetSpecData(view.FocusedColumn.FieldName, "SAMPLESIZE"));
            int visiableColHandle = view.FocusedColumn.VisibleIndex;
            int colhandleBack = 0;

            while (true)
            {
                if (view.Columns[colHandle].Visible)
                {
                    rowHandle++;

                    //if (rowHandle >= (GetRowIndex(InputGridIdx.eX1) + sampleCount)) 201907291344_U1
                    if (rowHandle >= gvInputData.DataRowCount) //시료수 이상으로 데이터 입력을 하기위함
                    {
                        rowHandle = GetRowIndex(InputGridIdx.eX1);

                        ++visiableColHandle;

                        colhandleBack = colHandle;

                        foreach (GridColumn col in view.Columns)
                        {
                            if (col.VisibleIndex == visiableColHandle)
                            {
                                colHandle = col.AbsoluteIndex;
                                break;
                            }
                        }
                        if (colhandleBack == colHandle) return true;
                        if (colHandle > view.Columns.Count - 1) return false;
                        else if (view.Columns[colHandle].Visible) break;
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    ++visiableColHandle;

                    foreach (GridColumn col in view.Columns)
                    {
                        if (col.VisibleIndex == visiableColHandle)
                        {
                            colHandle = col.AbsoluteIndex;
                            break;
                        }
                    }

                    if (colHandle > view.Columns.Count - 1) return false;
                }
            }

            view.FocusedColumn = view.Columns[colHandle];
            view.FocusedRowHandle = rowHandle;
            view.ShowEditor();
            return false;
        }

        public bool Move_Next_Editable_Cell_Right(object sender)
        {
            ColumnView view = sender as ColumnView;

            int colHandle = view.FocusedColumn.AbsoluteIndex;
            int rowHandle = view.FocusedRowHandle;
            int sampleCount = Convert.ToInt32(GetSpecData(view.FocusedColumn.FieldName, "SAMPLESIZE"));
            int visiableColHandle = view.FocusedColumn.VisibleIndex;
            int colhandleBack = 0;

            while (true)
            {
                colHandle++;

                if (colHandle >= view.Columns.Count)
                {
                    if (rowHandle >= (view.DataRowCount - 1)) return true;

                    colHandle = 1;
                    rowHandle++;
                    break;
                }
                else if (view.Columns[colHandle].Visible)
                {
                    break;
                }
            }

            view.FocusedColumn = view.Columns[colHandle];
            view.FocusedRowHandle = rowHandle;
            view.ShowEditor();
            return false;
        }

        private int GetRowIndex(InputGridIdx GridIdx)
        {
            int rstIdx = 0;

            if (chkShowSpecInfo.Checked)
            {
                switch (GridIdx)
                {
                    case InputGridIdx.eSpecUpper: return 0;
                    case InputGridIdx.eSpecMid: return 1;
                    case InputGridIdx.eSpecLower: return 2;
                    case InputGridIdx.eSampleCount: return 3;
                    case InputGridIdx.eAverage: return 4;
                    case InputGridIdx.eX1: return 5;
                    case InputGridIdx.eX2: return 6;
                    case InputGridIdx.eX3: return 7;
                    case InputGridIdx.eX4: return 8;
                    case InputGridIdx.eX5: return 9;
                    case InputGridIdx.eX6: return 10;
                    case InputGridIdx.eX7: return 11;
                    case InputGridIdx.eX8: return 12;
                    case InputGridIdx.eX9: return 13;
                    case InputGridIdx.eX10: return 14;
                }
            }
            else
            {
                switch (GridIdx)
                {
                    case InputGridIdx.eSpec: return 0;
                    case InputGridIdx.eSampleCount: return 1;
                    case InputGridIdx.eAverage: return 2;
                    case InputGridIdx.eX1: return 3;
                    case InputGridIdx.eX2: return 4;
                    case InputGridIdx.eX3: return 5;
                    case InputGridIdx.eX4: return 6;
                    case InputGridIdx.eX5: return 7;
                    case InputGridIdx.eX6: return 8;
                    case InputGridIdx.eX7: return 9;
                    case InputGridIdx.eX8: return 10;
                    case InputGridIdx.eX9: return 11;
                    case InputGridIdx.eX10: return 12;
                }
            }

            return rstIdx;
        }

        private void ShowSearchInTblSubRight()
        {
            this.tblSubRightBottom.ColumnCount = 1;
            this.tblSubRightBottom.BackColor = System.Drawing.Color.White;
            this.tblSubRightBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSubRightBottom.Controls.Add(this.tlpSearchItem, 0, 0);
            this.tblSubRightBottom.Controls.Add(this.gdInputData, 0, 1);
            this.tblSubRightBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblSubRightBottom.Location = new System.Drawing.Point(6, 106);
            this.tblSubRightBottom.Margin = new System.Windows.Forms.Padding(6);
            this.tblSubRightBottom.Name = "tblSubRightBottom";
            this.tblSubRightBottom.RowCount = 2;
            this.tblSubRightBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tblSubRightBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tblSubRightBottom.Size = new System.Drawing.Size(566, 651);
            this.tblSubRightBottom.TabIndex = 2;
            this.tblSubRightBottom.SetRowSpan(this.gdInputData, 1);
            this.tlpSearchItem.Visible = true;
        }

        private void HideSearchInTblSubRight()
        {
            this.tblSubRightBottom.ColumnCount = 1;
            this.tblSubRightBottom.BackColor = System.Drawing.Color.White;
            this.tblSubRightBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSubRightBottom.Controls.Add(this.gdInputData, 0, 0);
            this.tblSubRightBottom.Controls.Add(this.tlpSearchItem, 0, 1);
            this.tblSubRightBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblSubRightBottom.Location = new System.Drawing.Point(6, 106);
            this.tblSubRightBottom.Margin = new System.Windows.Forms.Padding(6);
            this.tblSubRightBottom.Name = "tblSubRightBottom";
            this.tblSubRightBottom.RowCount = 2;
            this.tblSubRightBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tblSubRightBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tblSubRightBottom.Size = new System.Drawing.Size(566, 651);
            this.tblSubRightBottom.TabIndex = 2;
            this.tblSubRightBottom.SetRowSpan(this.gdInputData, 2);
            this.tlpSearchItem.Visible = false;
        }

        private void ChangeInputGrid(bool IsHideSearch)
        {
            if (IsHideSearch)
            {
                HideSearchInTblSubRight();
            }
            else
            {
                ShowSearchInTblSubRight();
            }

            SetShowDetailSpecInfo(IsHideSearch);
            InitGridType(IsHideSearch);
        }

        private void InitGridType(bool IsAllSpecInfo)
        {
            if (IsAllSpecInfo)
            {
                gvInputData.RowHeight = 50;
            }
            else
            {
                gvInputData.RowHeight = 49;
            }
        }

        private void SetUserName()
        {
            if (dtUser == null || dtUser.Rows.Count == 0) return;

            string strUserId = this.cboUserId.GetSelectedDisplayMember("USER_ID");
            DataRow[] drs = dtUser.Select(string.Format("USER_ID = '{0}'", strUserId));
            if (drs != null && drs.Length > 0)
            {
                lblUserName.Text = drs[0]["USER_NAME"].ToString();
            }
        }

        private void LoadGoodsList()
        {
            string strHQ = cboHQ.GetSelectedValueMember("HQ");
            string strHQUNIT = cboHQUNIT.GetSelectedValueMember("HQUNIT");
            string strFactId = cboFactory.GetSelectedValueMember("FACT_ID");
            string strProcId = cboProcId.GetSelectedValueMember("PROC_ID");
            string strLineId = cboLineId.GetSelectedValueMember("LINE_ID");

            DataTable dtGoods = Query.Instance.GetGodsId(strHQ, strHQUNIT, strFactId, strProcId, strLineId, this.QUA_TYPE);
            
            dtGoods.Columns["GODS_ID"].Caption = "품번ID";
            dtGoods.Columns["GODS_NAME"].Caption = "품번명";

            cboGodsId.InitGridLookUpEdit(dtGoods, "GODS_ID", "GODS_ID");
            cboGodsId.SetColumnHeader(true);
        }

        private void LoadGoodsInspectList(string strHQ, string strHQUNIT, string strFactId, string strProcId, string strGodsId, string strLineId)
        {
            dtDataInputInfo = Query.Instance.GetData(strHQ, strHQUNIT, strFactId, strProcId, strGodsId, strLineId, this.QUA_TYPE);

            dtSpectInfo = Query.Instance.GetGoodsInspectList(strHQ, strHQUNIT, strFactId, strProcId, strGodsId, strLineId);

            /////////////////////////////////DB에서 samplesize max로 늘려서 dtDataInputInfo에 가져옴 201907291535_U1
            int samplesize = Convert.ToInt32(dtSpectInfo.AsEnumerable().Max(row => row["SAMPLESIZE"])); // Row 세팅 수 Convert.ToInt32(dtSpectInfo.AsEnumerable().Max(row => row["SAMPLESIZE"]));

            CodeUtils cu = new CodeUtils(this.DbHelper);

            string rowCNT = cu.getCodeText("DataInput", "dtRowCount"); //DB 세팅 Row

            int setRow = Convert.ToInt32(string.IsNullOrEmpty(rowCNT) ? "5" : rowCNT);

            samplesize = (samplesize < setRow) ? setRow : samplesize;

            int settingsize = dtDataInputInfo.Rows.Count - 6;

            if (settingsize < samplesize)
            {
                for (int i = settingsize + 1; i <= samplesize; i++)
                {
                    DataRow dr = dtDataInputInfo.NewRow();
                    dr["검사항목"] = i;
                    dtDataInputInfo.Rows.Add(dr);
                }
            }

            /////////////////////////////////

            gdInputData.DataSource = null;
            gdInputData.DataSource = AddFlatColumn(dtDataInputInfo);
            gvInputData.RefreshData();
            gvInputData.PopulateColumns();
            gvInputData.Columns["검사항목"].OptionsColumn.ReadOnly = true;
            gvInputData.Columns["검사항목"].OptionsColumn.AllowEdit = false;

            for (int i = 0; i < gvInputData.Columns.Count; i++)
            {
                gvInputData.Columns[i].OptionsColumn.AllowEdit = true;

                if (!gvInputData.Columns[i].FieldName.Equals("검사항목") && !gvInputData.Columns[i].FieldName.Contains("__FLAT__"))
                {
                    DataRow[] drs = dtSpectInfo.Select(string.Format("INSP_ID = '{0}'", gvInputData.Columns[i].FieldName));
                    if (drs != null && drs.Length > 0)
                    {
                        gvInputData.Columns[i].Caption = drs[0]["INSP_NAME"].ToString();
                    }
                }
                gvInputData.Columns[i].Width = 150;

                if (gvInputData.Columns[i].FieldName.Equals("검사항목"))
                {
                    gvInputData.Columns[i].AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    gvInputData.Columns[i].AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                }
            }

            setShowHidenField(false);

            dtDataInputInfoBackup = dtDataInputInfo.Copy();

            if (IsEditableData())
            {
                gvInputData.OptionsBehavior.ReadOnly = false;
            }
        }

        private string GetSpecData(string strInspId, string strColumn)
        {
            if (dtSpectInfo == null || dtSpectInfo.Rows.Count == 0) return "";

            try
            {
                DataRow[] drs = dtSpectInfo.Select(string.Format("INSP_ID = '{0}'", strInspId));
                if (drs != null && drs.Length > 0)
                {
                    return drs[0][strColumn].ToString();
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        private void CalculateAverage()
        {
            if (gdInputData.DataSource == null || gvInputData.Columns.Count < 2) return;

            bool existsValue = false;
            string strValue = string.Empty;
            int samplesize = 0;
            double totalSum = 0;
            double doubleValue = 0;
            int count = 0;
            int totalCount = 0;
            try
            {
                count = gvInputData.RowCount - GetRowIndex(InputGridIdx.eX1);

                foreach (GridColumn col in gvInputData.Columns)
                {
                    if (!col.FieldName.Equals("검사항목") && !col.FieldName.Contains("__FLAT__") && !col.FieldName.Equals("InputDt"))
                    {
                        //    string strsample = GetSpecData(col.FieldName, "SAMPLESIZE");
                        //    int.TryParse(strsample, out samplesize);

                        string chartType = GetSpecData(col.FieldName, "CHARTCODE");

                        existsValue = false;
                        totalSum = 0;
                        totalCount = 0;
                        for (int i = 0; i < count; i++)
                        {
                            strValue = gvInputData.GetRowCellValue(GetRowIndex(InputGridIdx.eX1) + i, col.FieldName).ToString();
                            if (!string.IsNullOrEmpty(strValue))
                            {
                                existsValue = true;
                                double.TryParse(strValue, out doubleValue);
                                totalSum += doubleValue;
                                totalCount++;
                            }
                        }

                        if (existsValue && totalCount > 0)
                        {
                            gvInputData.SetRowCellValue(GetRowIndex(InputGridIdx.eAverage), col.FieldName, (Math.Round((totalSum / (1.0 * totalCount)), DataInfo.DecimalPointData)).ToString());
                        }
                        else
                        {
                            gvInputData.SetRowCellValue(GetRowIndex(InputGridIdx.eAverage), col.FieldName, "");
                        }
                    }
                }

                gvInputData.RefreshData();
            }
            catch (Exception ex)
            {

            }
        }

        private DataResult chkDataExist()
        {
            int samplesize = 0;

            string strInspId = string.Empty;
            string strValue = string.Empty;

            int datacount = 0;

            foreach (GridColumn col in gvInputData.Columns)
            {
                strInspId = col.FieldName;

                if (!strInspId.Equals("검사항목") && !strInspId.Contains("__FLAT__"))
                {
                    string strsample = GetSpecData(strInspId, "SAMPLESIZE");
                    int.TryParse(strsample, out samplesize);

                    datacount = 0;
                    for (int i = 0; i < samplesize; i++)
                    {
                        strValue = gvInputData.GetRowCellValue(GetRowIndex(InputGridIdx.eX1) + i, strInspId).ToString();

                        if (!string.IsNullOrEmpty(strValue))
                        {
                            datacount++;
                        }
                    }

                    if (datacount < samplesize)
                    {
                        return DataResult.eNoData;
                    }
                }
            }
            return DataResult.eOK;
        }

        private DataResult chkDataExist2()
        {
            int samplesize = 0;

            string strInspId = string.Empty;
            string strValue = string.Empty;

            int datacount = 0;

            foreach (GridColumn col in gvInputData.VisibleColumns)
            {
                strInspId = col.FieldName;

                if (!strInspId.Equals("검사항목") && !strInspId.Contains("__FLAT__") && !strInspId.Equals("InputDt"))
                {
                    string strsample = GetSpecData(strInspId, "SAMPLESIZE");
                    int.TryParse(strsample, out samplesize);

                    for (int i = 0; i < gvInputData.RowCount - GetRowIndex(InputGridIdx.eX1); i++)
                    {
                        strValue = gvInputData.GetRowCellValue(GetRowIndex(InputGridIdx.eX1) + i, strInspId).ToString();

                        if (!string.IsNullOrEmpty(strValue))
                        {
                            datacount++;
                        }
                    }

                }
            }

            if (datacount < 1)
            {
                return DataResult.eNoData;
            }

            return DataResult.eOK;
        }

        private DataResult chkDataSpecOut()
        {
            string strInspId = string.Empty;
            string strValue = string.Empty;
            string strSpecLower = string.Empty;
            string strSpecUpper = string.Empty;

            double dUsl = 0;
            double dLsl = 0;

            bool specUpperResult = false;
            bool specLowerResult = false;

            string strControlLineLower = string.Empty;
            string strControlLineUpper = string.Empty;

            bool controlUpperResult = false;
            bool controlLowerResult = false;

            double dLcl = 0;
            double dUcl = 0;

            double dValue = 0;

            bool existsData = false;

            // 20191206 스펙상한 하한 대신 최소 최대로 제한 하는 로직( 최소,최대가 값이 없으면 기존스펙값으로 제한)
            //string strCutlower = string.Empty;
            //string strCutupper = string.Empty;

            //bool bcutUpperResult = false;
            //bool bscutLowerResult = false;

            //double dcLcl = 0;
            //double dcUcl = 0;

            int rowCount = gvInputData.DataRowCount - GetRowIndex(InputGridIdx.eX1);

            foreach (GridColumn col in gvInputData.VisibleColumns)
            {
                strInspId = col.FieldName;

                if (!strInspId.Equals("검사항목") && !strInspId.Contains("__FLAT__") && !strInspId.Equals("InputDt"))
                {
                    string strsample = GetSpecData(strInspId, "SAMPLESIZE");

                    //existsData = false;

                    strSpecLower = GetSpecData(strInspId, "SPEC_LOWER");
                    strSpecUpper = GetSpecData(strInspId, "SPEC_UPPER");

                    strControlLineLower = GetSpecData(strInspId, "LOPL");
                    strControlLineUpper = GetSpecData(strInspId, "UOPL");

                    controlLowerResult = double.TryParse(strControlLineLower, out dLcl);
                    controlUpperResult = double.TryParse(strControlLineUpper, out dUcl);

                    string oplUse = GetSpecData(strInspId, "OPL_YN");

                    // 20191206 스펙상한 하한 대신 최소 최대로 제한 하는 로직( 최소,최대가 값이 없으면 기존스펙값으로 제한)
                    //strCutlower = GetSpecData(strInspId, "CUT_LOWER");
                    //strCutupper = GetSpecData(strInspId, "CUT_UPPER");

                    for (int i = 0; i < rowCount; i++)
                    {
                        strValue = gvInputData.GetRowCellValue(GetRowIndex(InputGridIdx.eX1) + i, strInspId).ToString();

                        if (!string.IsNullOrEmpty(strValue))
                        {
                            #region 기존 스펙아웃 방식
                            existsData = true;

                            specLowerResult = double.TryParse(strSpecLower, out dLsl);
                            specUpperResult = double.TryParse(strSpecUpper, out dUsl);

                            double.TryParse(strValue, out dValue);

                            if (specLowerResult)
                            {
                                if (dValue < dLsl)
                                {
                                    return DataResult.eSpecOut;
                                }
                            }

                            if (specUpperResult)
                            {
                                if (dValue > dUsl)
                                {
                                    return DataResult.eSpecOut;
                                }
                            }
                            #endregion 기존 스펙아웃 방식

                            #region 수정 스펙아웃방식

                            //existsData = true;

                            //specLowerResult = double.TryParse(strSpecLower, out dLsl);
                            //specUpperResult = double.TryParse(strSpecUpper, out dUsl);
                            //bscutLowerResult = double.TryParse(strCutlower, out dcLcl);
                            //bcutUpperResult = double.TryParse(strCutupper, out dcUcl);

                            //double.TryParse(strValue, out dValue);

                            //if (bscutLowerResult)
                            //{
                            //    if (dValue < dcLcl)
                            //    {
                            //        return DataResult.eSpecOut;
                            //    }
                            //}
                            //else
                            //{
                            //    if (specLowerResult)
                            //    {
                            //        if (dValue < dLsl)
                            //        {
                            //            return DataResult.eSpecOut;
                            //        }
                            //    }
                            //}

                            //if (bcutUpperResult)
                            //{
                            //    if (dValue > dcUcl)
                            //    {
                            //        return DataResult.eSpecOut;
                            //    }
                            //}
                            //else
                            //{
                            //    if (specUpperResult)
                            //    {
                            //        if (dValue > dUsl)
                            //        {
                            //            return DataResult.eSpecOut;
                            //        }
                            //    }
                            //}

                            #endregion 수정 스펙아웃 방식

                        }
                    }
                }
            }
            if (existsData)
            {
                return DataResult.eOK;
            }
            else
            {
                return DataResult.eNoData;
            }
        }

        private DataResult chkDataAbnormal()
        {
            string strInspId = string.Empty;
            string strValue = string.Empty;
            string strSpecLower = string.Empty;
            string strSpecUpper = string.Empty;

            double dUsl = 0;
            double dLsl = 0;

            bool specUpperResult = false;
            bool specLowerResult = false;

            string strControlLineLower = string.Empty;
            string strControlLineUpper = string.Empty;

            bool controlUpperResult = false;
            bool controlLowerResult = false;

            double dLcl = 0;
            double dUcl = 0;

            double dValue = 0;

            bool existsData = false;

            int rowCount = gvInputData.DataRowCount - GetRowIndex(InputGridIdx.eX1);

            foreach (GridColumn col in gvInputData.VisibleColumns)
            {
                strInspId = col.FieldName;

                if (!strInspId.Equals("검사항목") && !strInspId.Contains("__FLAT__") && !strInspId.Equals("InputDt"))
                {
                    string strsample = GetSpecData(strInspId, "SAMPLESIZE");

                    //existsData = false;

                    strSpecLower = GetSpecData(strInspId, "SPEC_LOWER");
                    strSpecUpper = GetSpecData(strInspId, "SPEC_UPPER");

                    strControlLineLower = GetSpecData(strInspId, "LOPL");
                    strControlLineUpper = GetSpecData(strInspId, "UOPL");

                    controlLowerResult = double.TryParse(strControlLineLower, out dLcl);
                    controlUpperResult = double.TryParse(strControlLineUpper, out dUcl);

                    string oplUse = GetSpecData(strInspId, "OPL_YN");

                    for (int i = 0; i < rowCount; i++)
                    {
                        strValue = gvInputData.GetRowCellValue(GetRowIndex(InputGridIdx.eX1) + i, strInspId).ToString();

                        if (!string.IsNullOrEmpty(strValue))
                        {
                            existsData = true;

                            specLowerResult = double.TryParse(strSpecLower, out dLsl);
                            specUpperResult = double.TryParse(strSpecUpper, out dUsl);

                            double.TryParse(strValue, out dValue);

                            if (oplUse == "Y")
                            {
                                if (controlLowerResult)
                                {
                                    if (dValue < dLcl)
                                    {
                                        return DataResult.eAbnormal;
                                    }
                                }

                                if (controlUpperResult)
                                {
                                    if (dValue > dUcl)
                                    {
                                        return DataResult.eAbnormal;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (existsData)
            {
                return DataResult.eOK;
            }
            else
            {
                return DataResult.eNoData;
            }
        }

        private DataResult chkDataAbnormalSpecOut()
        {
            DataResult result1 = chkDataSpecOut();
            if (result1 == DataResult.eSpecOut) return result1;
            else return chkDataAbnormal();
        }

        private void UpdateResultStatus()
        {
            DataResult result = chkDataAbnormalSpecOut();

            if (result == DataResult.eOK)
            {
                btnSave.Text = "OK";
                this.btnSave.ForeColor = Color.White;
                this.btnSave.BackColor = Color.Green;
            }
            else if (result == DataResult.eNoData)
            {
                btnSave.Text = "Data Save";
                this.btnSave.ForeColor = Color.Black;
                this.btnSave.BackColor = SystemColors.Control;
            }
            else if (result == DataResult.eSpecOut)
            {
                btnSave.Text = "NG(규격이탈)";
                this.btnSave.ForeColor = Color.White;
                this.btnSave.BackColor = Color.Red;
            }
            else
            {
                btnSave.Text = "NG(관리이탈)";
                this.btnSave.ForeColor = Color.Black;
                this.btnSave.BackColor = Color.Yellow;
            }

        }

        private DataTable MakeTempInspDataTable()
        {
            DataTable dtData = new DataTable();

            dtData.Columns.Add(new DataColumn("SEQ"));
            dtData.Columns.Add(new DataColumn("XValue"));
            dtData.Columns.Add(new DataColumn("CHO_GUBUN"));

            return dtData;
        }

        private Boolean chkSampleSizeCNT()
        {

            Boolean flag = true;
            int CNT = 0;

            foreach (GridColumn col in gvInputData.Columns)
            {
                CNT = 0;

                if (!col.FieldName.Equals("검사항목") && !col.FieldName.Contains("__FLAT__"))
                {
                    string strsample = GetSpecData(col.FieldName, "SAMPLESIZE");

                    for (int i = 0; i < gvInputData.DataRowCount - GetRowIndex(InputGridIdx.eX1); i++)
                    {
                        string strVal = gvInputData.GetRowCellValue(GetRowIndex(InputGridIdx.eX1) + i, col.FieldName).ToString();

                        if (!string.IsNullOrEmpty(strVal))
                        {
                            CNT++;
                        }
                    }
                    if (CNT % Convert.ToInt32(strsample) == 0)
                    {
                        flag = false;
                    }
                    else
                    {
                        flag = true;
                    }

                }

                if (flag) break;
            }

            return flag;
        }

        private Boolean chkDataEmpty(string colName)
        {
            Boolean flag = true;
            int CNT = 0;

            for (int i = 0; i < gvInputData.DataRowCount - GetRowIndex(InputGridIdx.eX1); i++)
            {
                string strVal = gvInputData.GetRowCellValue(GetRowIndex(InputGridIdx.eX1) + i, colName).ToString();

                if (!string.IsNullOrEmpty(strVal))
                {
                    CNT++;
                }
            }

            if (CNT == 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }

            return flag;
        }

        private Boolean chkHogi(string Hogi)
        {
            Boolean flag = true;

            string strHogi = Hogi;

            string strFactId = cboFactory.GetSelectedValueMember("FACT_ID");
            string strProcId = cboProcId.GetSelectedValueMember("PROC_ID");
            string strLineId = cboLineId.GetSelectedValueMember("LINE_ID");

            DataTable dtHogis = Query.Instance.GetHogis(strFactId, strProcId, strLineId, Hogi);

            if (dtHogis.Rows.Count == 0)
            {
                flag = false;
            }

            return flag;
        }

        private void SaveMeasureData()
        {
            int samplesize = 0;
            string strDate = dtDate.Value.ToString("yyMMdd");
            int MaxLotCount = Query.Instance.GetLotCount(strDate);
            int currLotIndex = MaxLotCount;

            var lotIdBySeq = new Dictionary<int, string>();

            foreach (GridColumn col in gvInputData.Columns)
            {
                if (!col.FieldName.Equals("검사항목") && !col.FieldName.Contains("__FLAT__") && !col.FieldName.Equals("InputDt"))
                {
                    string strsample = GetSpecData(col.FieldName, "SAMPLESIZE");
                    int.TryParse(strsample, out samplesize);

                    if (chkDataEmpty(col.FieldName)) continue; //항목에 해당하는 Data 유무 확인

                    //20190730 U1
                    InspectionSelectInfo selectInfo = new InspectionSelectInfo();

                    selectInfo.HQ = cboHQ.GetSelectedValueMember("HQ");
                    selectInfo.HQUNIT = cboHQUNIT.GetSelectedValueMember("HQUNIT");
                    selectInfo.FactId = cboFactory.GetSelectedValueMember("FACT_ID");
                    selectInfo.ProcId = cboProcId.GetSelectedValueMember("PROC_ID");
                    selectInfo.GodsId = cboGodsId.GetSelectedValueMember("GODS_ID");
                    selectInfo.LineId = cboLineId.GetSelectedValueMember("LINE_ID");
                    selectInfo.InspId = col.FieldName;
                    selectInfo.SampleSize = strsample;
                    selectInfo.Hogi = txtHogi.Text;

                    int clc = 0; //GridView의 Row순서
                    int drows = gvInputData.DataRowCount - GetRowIndex(InputGridIdx.eX1); //Row의 측정데이터 입력칸 수를 알기 위함?
                    int seq = 1;

                    bool result = false;
                    double dValue = 0.0;

                    while (clc < drows)
                    {
                        DataTable dtInsert = MakeTempInspDataTable();
                        int CNT_W = 1;

                        while (CNT_W <= Convert.ToInt32(strsample)) //데이터 Row 순서 무시하고 SampleSize로 타점을 묶어서 저장하기 위함
                        {
                            if (clc >= drows) break;

                            string strVal = gvInputData.GetRowCellValue(GetRowIndex(InputGridIdx.eX1) + clc, col.FieldName).ToString();
                            clc++;

                            if (strVal.Equals("") || string.IsNullOrEmpty(strVal)) continue;

                            result = double.TryParse(strVal, out dValue);
                            if (!result) continue;

                            DataRow dr = dtInsert.NewRow();
                            dr["SEQ"] = CNT_W.ToString();
                            dr["XValue"] = Math.Round(dValue, DataInfo.DecimalPointData).ToString();

                            dtInsert.Rows.Add(dr);

                            CNT_W++;
                        }

                        if (dtInsert.Rows.Count > 0)
                        {
                            if (!lotIdBySeq.TryGetValue(seq, out string strLotId))
                            {
                                currLotIndex++;
                                strLotId = strDate + currLotIndex.ToString("D4");
                                lotIdBySeq[seq] = strLotId; // 최초 생성만 증가/저장
                            }

                            string strInspDate = dtDate.Value.ToString("yyyy-MM-dd HH:mm:ss");
                            string strResult = (chkDataAbnormalSpecOut() == DataResult.eOK) ? "1" : "0";
                            string strUserId = cboUserId.EditValue.ToString();
                            Query.Instance.SaveInspectData(selectInfo, strLotId, strInspDate, strResult, dtInsert, strUserId, seq.ToString());
                            Query.Instance.SaveInspectData_SEAN(selectInfo, strLotId, strInspDate, strResult, dtInsert, strUserId, seq.ToString());

                            seq++; // Lot 중복막을려고
                        }
                    }
                }
            }
        }

        /// <summary>
        /// <see cref="gvInputData"/>의 데이터를 <see cref="DataRow"/>순으로 저장합니다. 
        /// </summary>
        private void SaveMeasureDataByRowSeq()
        {
            InspectionSelectInfo selectInfo = new InspectionSelectInfo();
            selectInfo.HQ = cboHQ.GetSelectedValueMember("HQ");
            selectInfo.HQUNIT = cboHQUNIT.GetSelectedValueMember("HQUNIT");
            selectInfo.FactId = cboFactory.GetSelectedValueMember("FACT_ID");
            selectInfo.ProcId = cboProcId.GetSelectedValueMember("PROC_ID");
            selectInfo.GodsId = cboGodsId.GetSelectedValueMember("GODS_ID");
            selectInfo.LineId = cboLineId.GetSelectedValueMember("LINE_ID");

            int seq = 0;
            // Row순으로 저장한다.
            for (int index = GetRowIndex(InputGridIdx.eX1); index < GetFirstDataNullRowIndex(); index++)
            {
                foreach (GridColumn column in gvInputData.Columns)
                {
                    if (column.FieldName.Equals("검사항목") ||
                        column.FieldName.Contains("__FLAT__") ||
                        column.FieldName.Equals("InputDt"))
                    {
                        continue;
                    }

                    string strsample = GetSpecData(column.FieldName, "SAMPLESIZE");
                    selectInfo.InspId = column.FieldName;
                    selectInfo.SampleSize = strsample;

                    DataTable dtInsert = MakeTempInspDataTable();
                    DataRow dr = dtInsert.NewRow();

                    dr["SEQ"] = seq;
                    dr["XValue"] = dtDataInputInfo.Rows[index][column.FieldName];

                    dtInsert.Rows.Add(dr);

                    string strDate = dtDate.Value.ToString("yyMMdd");
                    int MaxLotCount = Query.Instance.GetLotCount(strDate);
                    int currLotIndex = MaxLotCount;

                    string strLotId = strDate + currLotIndex.ToString("D4");

                    string strInspDate = $"{dtDataInputInfo.Rows[index]["InputDt"]}";
                    string strResult = (chkDataAbnormalSpecOut() == DataResult.eOK) ? "1" : "0";
                    string strUserId = cboUserId.EditValue.ToString();

                    Query.Instance.SaveInspectData(selectInfo, strLotId, strInspDate, strResult, dtInsert, strUserId, seq.ToString());
                    Query.Instance.SaveTempData(selectInfo, dtInsert, dtDataInputInfo, index);
                }

                seq++;
            }
        }

        private void UpdateCurrentTime()
        {
            dtDate.Value = DateTime.Now;
        }

        private void ClearData()
        {
            dtDataInputInfo = dtDataInputInfoBackup.Copy();
            gdInputData.DataSource = dtDataInputInfo;
            gvInputData.RefreshData();
            SetShowDetailSpecInfo(chkShowSpecInfo.Checked);
        }

        /// <summary>
        /// <see cref="gvInputData"/>에서 <see cref="DataRow"/>가 비어있는
        /// RowIndex를 반환합니다. 
        /// 데이터가 전부 차있을경우 <see cref="gvInputData.RowCount"/>를 반환합니다.
        /// </summary>
        /// <returns></returns>
        private int GetFirstDataNullRowIndex()
        {
            int samplesize = 0;

            string strInspId = string.Empty;
            string strValue = string.Empty;

            foreach (GridColumn col in gvInputData.Columns)
            {
                strInspId = col.FieldName;

                if (!strInspId.Equals("검사항목") && !strInspId.Contains("__FLAT__") && !strInspId.Equals("InputDt"))
                {
                    string strsample = GetSpecData(strInspId, "SAMPLESIZE");
                    int.TryParse(strsample, out samplesize);

                    for (int i = 0; i < gvInputData.RowCount - GetRowIndex(InputGridIdx.eX1); i++)
                    {
                        strValue = gvInputData.GetRowCellValue(GetRowIndex(InputGridIdx.eX1) + i, strInspId).ToString();

                        if (string.IsNullOrEmpty(strValue))
                        {
                            return GetRowIndex(InputGridIdx.eX1) + i;
                        }
                    }

                }
            }

            return gvInputData.RowCount;
        }
        #endregion

        #region App.Config Or ini Config 셋팅
        private void LoadCasInputOption()
        {
            string strPath = System.IO.Path.Combine(Application.StartupPath, "spcConfig.ini");
            IniHelper iniManager = new IniHelper(strPath);

            string value = iniManager.GetPairByKey("INPUT_OPTION", "ISCAS_PROGRAM");
            if (!string.IsNullOrEmpty(value) && value.Equals("1")) chkIsCas.Checked = true;
            else chkIsCas.Checked = false;
        }

        private void SaveCasInputOption()
        {
            string strPath = System.IO.Path.Combine(Application.StartupPath, "spcConfig.ini");
            IniHelper iniManager = new IniHelper(strPath);

            if (chkIsCas.Checked) iniManager.WritePair("INPUT_OPTION", "ISCAS_PROGRAM", "1");
            else iniManager.WritePair("INPUT_OPTION", "ISCAS_PROGRAM", "0");
        }

        private void SaveCommNameInputOption(string serialPort)
        {
            string strPath = System.IO.Path.Combine(Application.StartupPath, "spcConfig.ini");
            IniHelper iniManager = new IniHelper(strPath);

            iniManager.WritePair("INPUT_OPTION", "ISCAS_PROGRAMNAME", serialPort);


        }

        #endregion

        private DataTable AddFlatColumn(DataTable dtData)
        {
            List<string> inspId = new List<string>();

            foreach (DataColumn col in dtData.Columns)
            {
                if (!col.ColumnName.Equals("검사항목") && !col.ColumnName.Contains("__FLAT__"))
                {
                    string datatype = GetSpecData(col.ColumnName, "DATA_TYPE_ID");

                    if (datatype.Contains(DataInfo.DataTypeFlat))
                    {
                        inspId.Add(string.Format("{0}__FLAT__A", col.ColumnName));
                        inspId.Add(string.Format("{0}__FLAT__B", col.ColumnName));
                    }
                    else if (datatype.Contains(DataInfo.DataTypeMinMax))
                    {
                        int valueCount = 6;

                        if (datatype.Contains(DataInfo.DataTypeMinMax4))
                        {
                            valueCount = 4;
                        }

                        for (int i = 0; i < valueCount; i++)
                        {
                            inspId.Add($@"{col.ColumnName}__FLAT__v{(i + 1)}");
                        }
                    }
                }
            }

            if (inspId.Count > 0)
            {
                foreach (string inspid in inspId)
                {
                    dtData.Columns.Add(inspid, typeof(string));
                }
            }

            return dtData;
        }

        public void ClearOneData(string strInsp)
        {

        }

        public void CopyData(DataTable _dtStepData)
        {
            dtDataInputInfo = _dtStepData;
            gdInputData.DataSource = dtDataInputInfo;
            SetShowDetailSpecInfo(chkShowSpecInfo.Checked);
            gvInputData.RefreshData();
        }

        private void setShowHidenField(bool show)
        {
            if (gdInputData.DataSource == null || gvInputData.Columns.Count < 2) return;

            foreach (GridColumn col in gvInputData.Columns)
            {
                if (col.FieldName.Contains("__FLAT__"))
                {
                    col.Visible = show;
                }
            }
        }

        #region 도면 다운로드 및 보여주기 Thread

        private void LoadServerInfo()
        {
            DataTable dtServerInfo = Query.Instance.GetServerInfo();
            if (dtServerInfo != null && dtServerInfo.Rows.Count > 0)
            {
                DataRow[] drs = dtServerInfo.Select(string.Format(@"CODE = 'folder'"));
                if (drs != null && drs.Length > 0)
                {
                    strServerFolder = drs[0][nameField].ToString();
                }

                drs = dtServerInfo.Select(string.Format(@"CODE = 'userid'"));
                if (drs != null && drs.Length > 0)
                {
                    strServerUserId = drs[0][nameField].ToString();
                }

                drs = dtServerInfo.Select(string.Format(@"CODE = 'password'"));
                if (drs != null && drs.Length > 0)
                {
                    strServerPassword = drs[0][nameField].ToString();
                }
            }
        }

        private void InitImageDownloader()
        {
            imageDownload.WorkerSupportsCancellation = true;
            imageDownload.DoWork += new DoWorkEventHandler(worker_DoWork);
            imageDownload.RunWorkerCompleted += new RunWorkerCompletedEventHandler(worker_RunWorkerCompleted);
        }

        private void worker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker work = sender as BackgroundWorker;
            //Solva.Framework.DB.LogHelper.writeLogOnFile("도면다운워커", "Test", "STart");
            try
            {
                if (work.CancellationPending)
                {
                    e.Cancel = true;
                }
                else
                {
                    string strHQ = cboHQ.GetSelectedValueMember("HQ");
                    string strHQUNIT = cboHQUNIT.GetSelectedValueMember("HQUNIT");
                    string strFactId = cboFactory.GetSelectedValueMember("FACT_ID");
                    string strProcId = cboProcId.GetSelectedValueMember("PROC_ID");
                    string strLineId = cboLineId.GetSelectedValueMember("LINE_ID");
                    string strGodsId = cboGodsId.GetSelectedValueMember("GODS_ID");

                    string filename = string.Empty;
                    string filepath = string.Empty;

                    if (dtSpectInfo != null && dtSpectInfo.Rows.Count > 0)
                    {
                        filename = dtSpectInfo.Rows[0]["FILENAME"].ToString();
                        filepath = dtSpectInfo.Rows[0]["PATH"].ToString();

                        if (!string.IsNullOrEmpty(filename))
                        {
                            string strLocalFilePath = controldiagram.DownloadDiagram(filepath, filename, strServerUserId, strServerPassword);

                            e.Result = strLocalFilePath;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //Solva.Framework.DB.LogHelper.writeLogOnFile("도면다운워커", "worker_DoWork", ex.Message);
                //MessageBox.Show(ex.Message);
            }
        }

        // 작업 완료 - UI Thread
        private async void worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                if (!e.Cancelled && e.Error == null && e.Result != null && !string.IsNullOrEmpty(e.Result.ToString()))
                {
                    string strfilename = e.Result.ToString();
                    await NavigateFileAsync(strfilename);   // 이미지/문서 모두 한 함수로 처리
                }
                else
                {
                    await ShowNoImageAsync(strFactoryName, 10, 10); // NoImage는 꽉 차게 + 줌/스크롤 금지
                }
            }
            catch { }
        }

        private void LoadFactoryName()
        {
            //2020-07-16 김성남부장님 지시
            //팩토리가 두개일경우도 있어 사용안함으로 처리
            strFactoryName = "";
            //DataTable dtFactory = Query.Instance.GetFactory();
            //if (dtFactory != null && dtFactory.Rows.Count > 0)
            //{
            //    strFactoryName = dtFactory.Rows[0]["FACT_NAME"].ToString();
            //}
        }

        private void DeleteTmpFile(string tmpFilePath)
        {
            try
            {
                FileInfo fi = new FileInfo(tmpFilePath);

                if (fi.Exists)
                {
                    File.Delete(tmpFilePath);
                }
            }
            catch (Exception ex)
            {

            }
        }



        #endregion

        #region 입력 그리드 셋팅 
        private void SetShowDetailSpecInfo(bool IsAllSpecInfo)
        {
            if (gdInputData.DataSource == null || gvInputData.Columns.Count < 2) return;
            string strColValue = string.Empty;

            if (IsAllSpecInfo)
            {
                string columName = "검사 규격";
                DataRow[] rows = dtDataInputInfo.Select(string.Format(@"검사항목 = '{0}'", columName));
                if (rows != null && rows.Length > 0)
                {
                    dtDataInputInfo.Rows.Remove(rows[0]);
                }

                columName = "규격 상한";
                rows = dtDataInputInfo.Select(string.Format(@"검사항목 = '{0}'", columName));

                if (rows == null || rows.Length == 0)
                {
                    DataRow newrow = dtDataInputInfo.NewRow();
                    DataRow[] orgrows = dtDataInputInfoBackup.Select(string.Format(@"검사항목 = '{0}'", columName));
                    if (orgrows != null && orgrows.Length > 0)
                    {
                        newrow.ItemArray = orgrows[0].ItemArray.Clone() as object[];
                        dtDataInputInfo.Rows.InsertAt(newrow, GetRowIndex(InputGridIdx.eSpecUpper));
                    }
                }

                columName = "규격 중앙";
                rows = dtDataInputInfo.Select(string.Format(@"검사항목 = '{0}'", columName));

                if (rows == null || rows.Length == 0)
                {
                    DataRow newrow = dtDataInputInfo.NewRow();
                    DataRow[] orgrows = dtDataInputInfoBackup.Select(string.Format(@"검사항목 = '{0}'", columName));
                    if (orgrows != null && orgrows.Length > 0)
                    {
                        newrow.ItemArray = orgrows[0].ItemArray.Clone() as object[];
                        dtDataInputInfo.Rows.InsertAt(newrow, GetRowIndex(InputGridIdx.eSpecMid));
                    }
                }

                columName = "규격 하한";
                rows = dtDataInputInfo.Select(string.Format(@"검사항목 = '{0}'", columName));
                if (rows == null || rows.Length == 0)
                {
                    DataRow newrow = dtDataInputInfo.NewRow();
                    DataRow[] orgrows = dtDataInputInfoBackup.Select(string.Format(@"검사항목 = '{0}'", columName));
                    if (orgrows != null && orgrows.Length > 0)
                    {
                        newrow.ItemArray = orgrows[0].ItemArray.Clone() as object[];
                        dtDataInputInfo.Rows.InsertAt(newrow, GetRowIndex(InputGridIdx.eSpecLower));
                    }
                }

                gvInputData.RefreshData();
            }
            else
            {
                string columName = "규격 상한";
                DataRow[] rows = dtDataInputInfo.Select(string.Format(@"검사항목 = '{0}'", columName));
                if (rows != null && rows.Length > 0)
                {
                    dtDataInputInfo.Rows.Remove(rows[0]);
                }

                columName = "규격 중앙";
                rows = dtDataInputInfo.Select(string.Format(@"검사항목 = '{0}'", columName));
                if (rows != null && rows.Length > 0)
                {
                    dtDataInputInfo.Rows.Remove(rows[0]);
                }

                columName = "규격 하한";
                rows = dtDataInputInfo.Select(string.Format(@"검사항목 = '{0}'", columName));
                if (rows != null && rows.Length > 0)
                {
                    dtDataInputInfo.Rows.Remove(rows[0]);
                }

                columName = "검사 규격";
                rows = dtDataInputInfo.Select(string.Format(@"검사항목 = '{0}'", columName));

                if (rows == null || rows.Length == 0)
                {
                    DataRow newrow = dtDataInputInfo.NewRow();
                    DataRow[] orgrows = dtDataInputInfoBackup.Select(string.Format(@"검사항목 = '{0}'", columName));
                    if (orgrows != null && orgrows.Length > 0)
                    {
                        newrow.ItemArray = orgrows[0].ItemArray.Clone() as object[];
                        dtDataInputInfo.Rows.InsertAt(newrow, GetRowIndex(InputGridIdx.eSpec));
                    }
                }

                gvInputData.RefreshData();
            }
        }

        private void GotoFirtX1Column()
        {
            if (gdInputData.DataSource != null && gvInputData.Columns.Count > 1)
            {
                gvInputData.FocusedColumn = gvInputData.VisibleColumns[1];
                gvInputData.FocusedRowHandle = GetRowIndex(InputGridIdx.eX1);

                if (bFirst)
                {
                    timer1.Interval = 1000;
                    timer1.Enabled = true;
                }
                else
                    gvInputData.ShowEditor();
            }
        }

        #endregion

        #region 입력 그리드  입력받기

        private void gvInputData_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            try
            {
                bool specUpperResult = false;
                bool specLowerResult = false;
                bool controlUpperResult = false;
                bool controlLowerResult = false;
                string strInspId = e.Column.FieldName;

                double dUsl = 0;
                double dLsl = 0;

                double dLcl = 0;
                double dUcl = 0;

                if (e.RowHandle < GetRowIndex(InputGridIdx.eX1))
                {
                    e.Appearance.BackColor = System.Drawing.ColorTranslator.FromHtml("#f0f0f0");
                }

                if (!strInspId.Equals("검사항목") && !strInspId.Contains("__FLAT__"))
                {
                    if (e.RowHandle == GetRowIndex(InputGridIdx.eAverage))
                    {
                        GridView view = sender as GridView;
                        string value = view.GetRowCellValue(e.RowHandle, e.Column.FieldName).ToString();

                        if (!string.IsNullOrEmpty(value))
                        {
                            #region 스팩 아웃
                            string strSpecLower = GetSpecData(e.Column.FieldName, "SPEC_LOWER");
                            string strSpecUpper = GetSpecData(e.Column.FieldName, "SPEC_UPPER");
                            specLowerResult = double.TryParse(strSpecLower, out dLsl);
                            specUpperResult = double.TryParse(strSpecUpper, out dUsl);

                            //int iSampleCnt = 0;
                            //string strSampleCnt = GetSpecData(e.Column.FieldName, "SAMPLESIZE");
                            //int.TryParse(strSampleCnt, out iSampleCnt);
                            string TmpValue = string.Empty;
                            double TmpDValue = 0;
                            bool TmpBResult = false;
                            int count = view.RowCount - GetRowIndex(InputGridIdx.eX1);

                            if (specLowerResult)
                            {
                                for (int i = 0; i < count; i++)
                                {
                                    TmpValue = view.GetRowCellValue(GetRowIndex(InputGridIdx.eX1) + i, e.Column.FieldName).ToString();

                                    TmpBResult = double.TryParse(TmpValue, out TmpDValue);

                                    if (TmpBResult && TmpDValue < dLsl)
                                    {
                                        e.Appearance.BackColor = Color.Red;
                                        return;
                                    }
                                }
                            }

                            if (specUpperResult)
                            {
                                for (int i = 0; i < count; i++)
                                {
                                    TmpValue = view.GetRowCellValue(GetRowIndex(InputGridIdx.eX1) + i, e.Column.FieldName).ToString();

                                    TmpBResult = double.TryParse(TmpValue, out TmpDValue);

                                    if (TmpBResult && TmpDValue > dUsl)
                                    {
                                        e.Appearance.BackColor = Color.Red;
                                        return;
                                    }
                                }
                            }

                            #endregion

                            #region 관리선 이탈
                            double dValue = Convert.ToDouble(value);
                            string strControlLineLower = GetSpecData(e.Column.FieldName, "LOPL");
                            string strControlLineUpper = GetSpecData(e.Column.FieldName, "UOPL");
                            controlLowerResult = double.TryParse(strControlLineLower, out dLcl);
                            controlUpperResult = double.TryParse(strControlLineUpper, out dUcl);

                            string oplUse = GetSpecData(strInspId, "OPL_YN");

                            if (oplUse == "Y")
                            {
                                if (controlLowerResult)
                                {
                                    if (dValue < dLcl)
                                    {
                                        e.Appearance.BackColor = Color.Yellow;
                                        return;
                                    }
                                }

                                if (controlUpperResult)
                                {
                                    if (dValue > dUcl)
                                    {
                                        e.Appearance.BackColor = Color.Yellow;
                                        return;
                                    }
                                }
                            }
                            #endregion
                        }
                    }
                    else if (e.RowHandle >= GetRowIndex(InputGridIdx.eX1))
                    {
                        GridView view = sender as GridView;

                        e.Appearance.BackColor = Color.White;

                        string value = view.GetRowCellValue(e.RowHandle, e.Column.FieldName).ToString();

                        if (!string.IsNullOrEmpty(value))
                        {
                            double dValue = Convert.ToDouble(value);

                            #region 스팩 아웃
                            string strSpecLower = GetSpecData(e.Column.FieldName, "SPEC_LOWER");
                            string strSpecUpper = GetSpecData(e.Column.FieldName, "SPEC_UPPER");
                            specLowerResult = double.TryParse(strSpecLower, out dLsl);
                            specUpperResult = double.TryParse(strSpecUpper, out dUsl);

                            if (specLowerResult)
                            {
                                if (dValue < dLsl)
                                {
                                    e.Appearance.BackColor = Color.Red;
                                    return;
                                }
                            }

                            if (specUpperResult)
                            {
                                if (dValue > dUsl)
                                {
                                    e.Appearance.BackColor = Color.Red;
                                    return;
                                }
                            }

                            string oplUse = GetSpecData(strInspId, "OPL_YN");

                            if (oplUse == "Y")
                            {
                                string strControlLineLower = GetSpecData(e.Column.FieldName, "LOPL");
                                string strControlLineUpper = GetSpecData(e.Column.FieldName, "UOPL");
                                controlLowerResult = double.TryParse(strControlLineLower, out dLcl);
                                controlUpperResult = double.TryParse(strControlLineUpper, out dUcl);

                                if (controlLowerResult)
                                {
                                    if (dValue < dLcl)
                                    {
                                        e.Appearance.BackColor = Color.Yellow;
                                        return;
                                    }
                                }

                                if (controlUpperResult)
                                {
                                    if (dValue > dUcl)
                                    {
                                        e.Appearance.BackColor = Color.Yellow;
                                        return;
                                    }
                                }
                            }

                            #endregion
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void gvInputData_ShowingEditor(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                if (!IsCasQcMng)
                {
                    _rawinput.AddMessageFilter();
                }

                GridView view = sender as GridView;

                string strInspId = view.FocusedColumn.FieldName;

                if (!strInspId.Equals("검사항목"))
                {
                    if (!strInspId.Contains("__FLAT__"))
                    {
                        if (view.FocusedRowHandle < GetRowIndex(InputGridIdx.eX1))
                        {
                            e.Cancel = true;
                        }
                        else
                        {
                            string strAutoGetYn = GetSpecData(strInspId, "AUTOGET_YN");

                            string strDatatype = GetSpecData(strInspId, "DATA_TYPE_ID");
                            string strSampleCnt = (gvInputData.DataRowCount - GetRowIndex(InputGridIdx.eX1)).ToString();// GetSpecData(strInspId, "SAMPLESIZE"); 데이터 Row 수넘기기 위함
                            int dSampleCnt = 0;
                            int.TryParse(strSampleCnt, out dSampleCnt);

                            if (strDatatype.Contains(DataInfo.DataTypeFlat) && (Application.OpenForms["popFlatInput"] == null)) //상한과 하한의 데이터가 필요함 (관리선 벗어난거 표시하기위함)
                            {
                                DataRow[] usls = dtDataInputInfoBackup.Select(string.Format("검사항목 = '규격 상한'"));
                                DataRow[] lsls = dtDataInputInfoBackup.Select(string.Format("검사항목 = '규격 하한'"));

                                string usl = usls[0][string.Format("{0}", strInspId)].ToString().Replace("-", "");
                                string lsl = lsls[0][string.Format("{0}", strInspId)].ToString().Replace("-", "");

                                if (_rawinput != null)
                                {
                                    _rawinput.KeyPressed -= OnKeyPressed;
                                    _rawinput.RemoveMessageFilter();
                                }

                                deviceInput.ClearValue();

                                Application.DoEvents();

                                popFlatInput frm = new popFlatInput(this as IStepData, dtDataInputInfo, strInspId, usl, lsl, dSampleCnt, Convert.ToInt32(GetSpecData(strInspId, "SAMPLESIZE")), IsCasQcMng, _rawinput);
                                frm.ShowDialog();

                                if (!IsCasQcMng)
                                {
                                    _rawinput.KeyPressed += OnKeyPressed;
                                    _rawinput.AddMessageFilter();
                                }

                                gvInputData.FocusedRowHandle = gvInputData.DataRowCount - 1; // ((int)InputGridIdx.eX1 + 5) - 1; 마지막이동

                                Move_Next_Editable_Cell2(gvInputData);
                            }
                            else if (strDatatype.Contains(DataInfo.DataTypeMinMax) && (Application.OpenForms["popMinMax"] == null)) //상한과 하한의 데이터가 필요함 (관리선 벗어난거 표시하기위함)
                            {
                                string strSpecLower = GetSpecData(strInspId, "SPEC_LOWER");
                                string strSpecUpper = GetSpecData(strInspId, "SPEC_UPPER");
                                int valueCount = 6;

                                if (strDatatype == DataInfo.DataTypeMinMax4)
                                {
                                    valueCount = 4;
                                }
                                else
                                {
                                    valueCount = 6;
                                }

                                if (_rawinput != null)
                                {
                                    _rawinput.KeyPressed -= OnKeyPressed;
                                    _rawinput.RemoveMessageFilter();
                                }

                                deviceInput.ClearValue();

                                Application.DoEvents();

                                popMinMax frm = new popMinMax(this as IStepData, dtDataInputInfo, strInspId, strSpecUpper, strSpecLower, dSampleCnt, valueCount, IsCasQcMng, _rawinput);
                                frm.ShowDialog();

                                if (!IsCasQcMng)
                                {
                                    _rawinput.KeyPressed += OnKeyPressed;
                                    _rawinput.AddMessageFilter();
                                }

                                gvInputData.FocusedRowHandle = gvInputData.DataRowCount - 1; // ((int)InputGridIdx.eX1 + 5) - 1; 마지막이동

                                Move_Next_Editable_Cell2(gvInputData);
                            }
                            else if (strDatatype.Contains(DataInfo.DataTypeSelect) && (Application.OpenForms["popSelectInput"] == null))
                            {
                                string strSpecLower = GetSpecData(strInspId, "SPEC_LOWER");
                                string strSpecUpper = GetSpecData(strInspId, "SPEC_UPPER");

                                string strLowerCut = GetSpecData(strInspId, "CUT_LOWER");
                                string strUpperCut = GetSpecData(strInspId, "CUT_UPPER");

                                if (_rawinput != null)
                                {
                                    _rawinput.KeyPressed -= OnKeyPressed;
                                    _rawinput.RemoveMessageFilter();
                                }

                                deviceInput.ClearValue();

                                Application.DoEvents();

                                popSelectInput frm = new popSelectInput(this as IStepData, dtDataInputInfo, strInspId, strUpperCut, strLowerCut, strSpecUpper, strSpecLower, dSampleCnt, IsCasQcMng, _rawinput);
                                frm.ShowDialog();

                                if (!IsCasQcMng)
                                {
                                    _rawinput.KeyPressed += OnKeyPressed;
                                    _rawinput.AddMessageFilter();
                                }

                                gvInputData.FocusedRowHandle = gvInputData.DataRowCount - 1; // ((int)InputGridIdx.eX1 + 5) - 1; 마지막이동

                                Move_Next_Editable_Cell2(gvInputData);
                            }
                            else if (strDatatype.Contains(DataTypeDatabase) && isReadDatabase == false)
                            {
                                Application.DoEvents();

                                // TODO : Database Read 시작
                                // Timer On
                                timerDbRead.Enabled = true;
                                isReadDatabase = true;

                                DataColumn dataColumn = new DataColumn("InputDt", typeof(DateTime));
                                dtDataInputInfo.Columns.Add(dataColumn);

                                GridColumn gridColumn = new GridColumn();
                                gridColumn.Name = "colInputDt";
                                gridColumn.FieldName = "InputDt";
                                gridColumn.Visible = false;
                                gvInputData.Columns.Add(gridColumn);
                            }
                            else if (strAutoGetYn == "N")
                            {
                                string strSpecLower = GetSpecData(strInspId, "SPEC_LOWER");
                                string strSpecUpper = GetSpecData(strInspId, "SPEC_UPPER");

                                Application.DoEvents();

                                popManualInput frm = new popManualInput(this as IStepData, dtDataInputInfo, strInspId, strSpecUpper, strSpecLower, dSampleCnt);
                                frm.ShowDialog();
                                gvInputData.FocusedRowHandle = gvInputData.DataRowCount - 1; // ((int)InputGridIdx.eX1 + 5) - 1; 마지막이동

                                Move_Next_Editable_Cell2(gvInputData);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "gvInputData_ShowingEditor");
            }
        }

        private void gvInputData_HiddenEditor(object sender, EventArgs e)
        {
            try
            {
                if (_rawinput != null)
                {
                    _rawinput.RemoveMessageFilter();
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void gvInputData_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            try
            {
                var view = sender as DevExpress.XtraGrid.Views.Base.ColumnView;
                if (view == null) return;

                if (e.ListSourceRowIndex == DevExpress.XtraGrid.GridControl.InvalidRowHandle)
                    return;

                int rowHandle = view.GetRowHandle(e.ListSourceRowIndex);

                if (e.Column.FieldName.Equals("검사항목") || e.Column.FieldName.Contains("__FLAT__")) return;
                if (string.IsNullOrEmpty(e.Value.ToString())) return;
                if (rowHandle >= GetRowIndex(InputGridIdx.eX1)) return;
                double tmpValue = 0;
                bool result = double.TryParse(e.Value.ToString(), out tmpValue);
                if (result)
                {
                    if (rowHandle >= GetRowIndex(InputGridIdx.eSpecUpper) && rowHandle <= GetRowIndex(InputGridIdx.eSpecLower))
                    {
                        string strUnit = GetSpecData(e.Column.FieldName, "UNIT_NAME");
                        if (!string.IsNullOrEmpty(strUnit))
                        {
                            e.DisplayText = string.Format("{0:0.####} ({1})", Convert.ToDouble(e.Value.ToString()), strUnit);
                        }
                        else
                        {
                            e.DisplayText = string.Format("{0:0.####}", Convert.ToDouble(e.Value.ToString()));
                        }
                    }
                    else
                    {
                        e.DisplayText = string.Format("{0:0.####}", Convert.ToDouble(e.Value.ToString()));
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void gvInputData_ShownEditor(object sender, EventArgs e)
        {
            GridView view1 = sender as GridView;
            string data = view1.ActiveEditor.Text;
            //Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "gvInputData_ShownEditor", data);

            try
            {
                GridView view = sender as GridView;
                string strInspId = view.FocusedColumn.FieldName;

                if (!strInspId.Equals("검사항목") && view.FocusedRowHandle >= GetRowIndex(InputGridIdx.eX1))
                {
                    DevExpress.XtraEditors.TextEdit editor = view.ActiveEditor as DevExpress.XtraEditors.TextEdit;
                    editor.BackColor = Color.Violet;
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void gvInputData_CustomRowCellEditForEditing(object sender, CustomRowCellEditEventArgs e)
        {
            string colname = e.Column.FieldName;
            int rowhandle = e.RowHandle;
            if (!colname.Equals("검사항목") && rowhandle >= GetRowIndex(InputGridIdx.eX1) && e.CellValue != null && !string.IsNullOrEmpty(e.CellValue.ToString()))
            {
                //Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "gvInputData_CustomRowCellEditForEditing", $@"FileName : {colname}, RowHandle : {rowhandle}, CellValue : {e.CellValue.ToString()}");
            }
        }

        private void gvInputData_CustomRowCellEdit(object sender, CustomRowCellEditEventArgs e)
        {
            string colname = e.Column.FieldName;
            int rowhandle = e.RowHandle;
            if (!colname.Equals("검사항목") && rowhandle >= GetRowIndex(InputGridIdx.eX1) && e.CellValue != null && !string.IsNullOrEmpty(e.CellValue.ToString()))
            {
                //Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "gvInputData_CustomRowCellEdit", $@"FileName : {colname}, RowHandle : {rowhandle}, CellValue : CellValue : {e.CellValue.ToString()}");
            }
        }

        private void gvInputData_CellValueChanging(object sender, CellValueChangedEventArgs e)
        {
            //Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "gvInputData_CellValueChanging", e.Value.ToString());
        }

        private void gdInputData_ProcessGridKey(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Tab) e.Handled = true;
            }
            catch (Exception ex)
            {

            }
        }

        #endregion

        #region 카스일경우 입력

        private void chkIsCas_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                SaveCasInputOption();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void InputMeasureData_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                //Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "InputMeasureData_KeyDown(1)", $@"KeyCode : {e.KeyCode}, KeyData : {e.KeyData}, KeyValue : {e.KeyValue}");
                if (!IsCasQcMng) return;

                Debug.WriteLine($@"(InputMeasureData_KeyDown) 1) KeyChar : {e.KeyCode}");

                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
                {
                    //Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "InputMeasureData_KeyDown(2)", $@"KeyCode : {e.KeyCode}, KeyData : {e.KeyData}, KeyValue : {e.KeyValue}");
                    Debug.WriteLine($@"(InputMeasureData_KeyDown) 2) KeyChar : {e.KeyCode}");
                    KeyPressEventArgs e2 = new KeyPressEventArgs((char)e.KeyValue);

                    InputMeasureData_KeyPress(sender, e2);

                    if (gvInputData.FocusedColumn != null)
                    {
                        string strInspId = gvInputData.FocusedColumn.FieldName;
                        if (!strInspId.Equals("검사항목") && !strInspId.Contains("__FLAT__"))
                        {
                            Debug.WriteLine($@"(InputMeasureData_KeyDown) 3)");
                            bool IsEnd = Move_Next_Editable_Cell2(gvInputData);
                            if (IsEnd) btnSave.Select();
                        }
                    }
                }
                else
                {
                    Debug.WriteLine($@"(InputMeasureData_KeyDown) 4) KeyChar : {e.KeyCode}");
                    deviceInput.ClearValue();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void InputMeasureData_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!IsCasQcMng) return;

                if (e.KeyChar != ' ')
                {
                    Debug.WriteLine($@"(InputMeasureData_KeyPress) KeyChar : {e.KeyChar}");
                    deviceInput.GetDeviceData(gvInputData, e.KeyChar);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        #endregion

        #region 카스가 아닐경우 입력
        private static void CurrentDomain_UnhandledException(Object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;

            if (ex == null) return;
        }
        private void OnKeyPressed(object sender, RawInputEventArg e)
        {
            if (e.KeyPressEvent.Message != myWin32.WM_KEYDOWN) return;

            deviceInput.GetDeviceData(gvInputData, e.KeyPressEvent.VKey);

            if (gvInputData.FocusedColumn != null && (e.KeyPressEvent.VKey == (int)Keys.Enter || e.KeyPressEvent.VKey == (int)Keys.Tab))
            {
                string strInspId = gvInputData.FocusedColumn.FieldName;
                if (!strInspId.Equals("검사항목") && !strInspId.Contains("__FLAT__"))
                {
                    Debug.WriteLine($@"(OnKeyPressed) 1) e.KeyPressEvent.VKey : {e.KeyPressEvent.VKey}");
                    bool IsEnd = Move_Next_Editable_Cell2(gvInputData);
                    if (IsEnd) btnSave.Select();
                }
            }
        }
        #endregion

        private void btnSaveSelectState_Click(object sender, EventArgs e)
        {
            string strHQ = cboHQ.GetSelectedValueMember("HQ");
            string strHQUNIT = cboHQUNIT.GetSelectedValueMember("HQUNIT");
            string strFactId = cboFactory.GetSelectedValueMember("FACT_ID");
            string strProcId = cboProcId.GetSelectedValueMember("PROC_ID");
            string strLineId = cboLineId.GetSelectedValueMember("LINE_ID");
            string strGodsId = cboGodsId.GetSelectedValueMember("GODS_ID");
            string strUserId = cboUserId.GetSelectedValueMember("USER_ID");
            
            AppConfigHelper.writeAppSettng("INPUT_HQ", strHQ);
            AppConfigHelper.writeAppSettng("INPUT_HQUNIT", strHQUNIT);
            AppConfigHelper.writeAppSettng("INPUT_FACT_ID", strFactId);
            AppConfigHelper.writeAppSettng("INPUT_PROC_ID", strProcId);
            AppConfigHelper.writeAppSettng("INPUT_LINE_ID", strLineId);
            AppConfigHelper.writeAppSettng("INPUT_GODS_ID", strGodsId);
            AppConfigHelper.writeAppSettng("INPUT_USER_ID", strUserId);
        }


        /// <summary>
        /// 지정된 시간 마다 TBL_TEMP_REAL_DATA를 확인하여
        /// 추가된 데이터를 가져와서 <see cref="gvInputData"/>에 추가합니다.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timerDbRead_Tick(object sender, EventArgs e)
        {
            string procId = cboProcId.GetSelectedValueMember("PROC_ID");
            string lineId = cboLineId.GetSelectedValueMember("LINE_ID");

            if (!dtDataInputInfo.Columns.Contains("InputDt"))
            {
                DataColumn dataColumn = new DataColumn("InputDt", typeof(DateTime));
                dtDataInputInfo.Columns.Add(dataColumn);
            }

            StringBuilder builder = new StringBuilder();
            foreach (DataColumn column in dtDataInputInfo.Columns)
            {
                if (column.Caption.Contains("검사항목") || column.ColumnName.Equals("InputDt"))
                {
                    continue;
                }
                builder.Append($"{column.ColumnName},");
            }
            builder.Remove(builder.Length - 1, 1);

            DataTable dataTable = Query.Instance.GetTempRealData(procId, lineId, builder.ToString());

            int rowIndex = GetFirstDataNullRowIndex();

            foreach (DataRow dataRow in dataTable.Rows)
            {
                DataRow targetRow;
                if (dtDataInputInfo.Rows.Count <= rowIndex)
                {
                    targetRow = dtDataInputInfo.NewRow();
                    dtDataInputInfo.Rows.Add(targetRow);
                }
                else
                {
                    targetRow = dtDataInputInfo.Rows[rowIndex];
                }

                foreach (DataColumn column in dtDataInputInfo.Columns)
                {
                    if (column.ColumnName.Equals("검사항목"))
                    {
                        targetRow["검사항목"] = rowIndex - GetRowIndex(InputGridIdx.eX1) + 1;
                        continue;
                    }

                    targetRow[column] = dataRow[column.ColumnName];
                }
                rowIndex++;
            }
        }

        private void txtHogi_Click(object sender, EventArgs e)
        {
            txtHogi.SelectAll();
        }
    }   // end of class

}   // end of namespace
