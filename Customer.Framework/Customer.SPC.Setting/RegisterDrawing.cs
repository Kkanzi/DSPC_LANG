using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Customer.Framework.Data;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Solva.Framework.Comm;
using Solva.Framework.Data;
using System.Text.RegularExpressions;
using DevExpress.XtraEditors;
using System.IO;
//using System.Net;
using System.Drawing;

namespace Customer.SPC.Setting
{
    // 스펙관리
    public partial class RegisterDrawing : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 레포지토리
        RepositoryItemLookUpEdit reposFactory;
        RepositoryItemLookUpEdit reposProcess;
        RepositoryItemLookUpEdit reposGoods;
        RepositoryItemLookUpEdit reposLine;

        RepositoryItemLookUpEdit reposHQ;
        RepositoryItemLookUpEdit reposHQUNIT;

        RepositoryItemButtonEdit rbtnRegisterDrawing;
        RepositoryItemButtonEdit rbtnShowDrawing;

        ControlDiagram controldiagram = new ControlDiagram();

        string strServerUserId = string.Empty;
        string strServerPassword = string.Empty;
        string strServerFolder = string.Empty;

        // 트리뷰 선택시 procList
        string strCondition = string.Empty;

        DataTable dtAssemblyDiagramList = new DataTable();

        // 생성자
        public RegisterDrawing()
        {
            InitializeComponent();
        }

        // DB연결이 필요한 세팅은 Load에서
        private void SPC002100_Load(object sender, EventArgs e)
        {
            this.initGrid();
            this.viewGodsInsp = this.gridGodsInsp.MainView as GridView;

            // 쿼리
            this.doQuery();
        }

        #region 왼쪽 판넬부 설정

        private void reposHQ_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("HQ", "HQ_NAME", this.gridGodsInsp, gv, reposHQ, e);
        }

        private void reposHQUNIT_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("HQUNIT", "HQUNIT_NAME", this.gridGodsInsp, gv, reposHQUNIT, e);
        }

        private void reposFactory_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("FACT_ID", "FACT_NAME", this.gridGodsInsp, gv, reposFactory, e);
        }

        private void reposLine_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("LINE_ID", "LINE_NAME", this.gridGodsInsp, gv, reposLine, e);
        }

        private void reposProcess_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("PROC_ID", "PROC_NAME", this.gridGodsInsp, gv, reposProcess, e);
        }

        private void reposGoods_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("GODS_ID", "GODS_NAME", this.gridGodsInsp, gv, reposGoods, e);
        }

        private void rbtnRegisterDrawing_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            DataRow dr = this.viewGodsInsp.GetDataRow(viewGodsInsp.FocusedRowHandle);

            string strLocalFilePath = SelectDiagramImage();
            if (!string.IsNullOrEmpty(strLocalFilePath))
            {
                AssignPathInfo(strLocalFilePath, dr);
            }
        }

        private void rbtnShowDrawing_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            DataRow dr = this.viewGodsInsp.GetDataRow(viewGodsInsp.FocusedRowHandle);
            string strPath = dr["PATH"].ToString();
            string filename = dr["FILENAME"].ToString();

            popDiagram pop = new popDiagram();
            pop.StartPosition = FormStartPosition.CenterParent;

            pop.ShowDiagram(strPath, filename, strServerUserId, strServerPassword);

            pop.ShowDialog();
        }

        #endregion

        // 그리드 세팅
        private void initGrid()
        {
            // 정보
            int idxColumnCount = 0;

            #region 레포지토리 설정
            string strQuery;

            // 다국어
            this.nameField = MultiLanguageInfo.GetNameField(UserInfo.UserLang);

            // YesNo
            RepositoryItemRadioGroup reposYN = new RepositoryItemRadioGroup();
            reposYN.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("Y", "Y"),
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("N", "N")});

            reposHQ = new RepositoryItemLookUpEdit();
            reposHQ.DataSource = Query.Instance.GetHQList();
            reposHQ.DisplayMember = "HQ";
            reposHQ.ValueMember = "HQ";
            reposHQ.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposHQ_CloseUp);
            reposHQ.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;

            reposHQUNIT = new RepositoryItemLookUpEdit();
            reposHQUNIT.DataSource = Query.Instance.GetHQUnitList();
            reposHQUNIT.DisplayMember = "HQUNIT";
            reposHQUNIT.ValueMember = "HQUNIT";
            reposHQUNIT.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposHQUNIT_CloseUp);
            reposHQUNIT.QueryPopUp += reposHQUNIT_QueryPopUp;
            reposHQUNIT.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;

            reposFactory = new RepositoryItemLookUpEdit();
            reposFactory.DataSource = Query.Instance.GetFactory();
            reposFactory.DisplayMember = "FACT_ID";
            reposFactory.ValueMember = "FACT_ID";
            reposFactory.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposFactory_CloseUp);
            reposFactory.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;

            reposProcess = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT PROC_ID, {0} PROC_NAME
                            FROM TBL_COM_PROCESS
                            WHERE USE_YN = 'Y'";
            strQuery = string.Format(strQuery, this.nameField);
            reposProcess.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposProcess.DisplayMember = "PROC_ID";
            reposProcess.ValueMember = "PROC_ID";

            // 품목 레포지토리
            reposGoods = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT G.GODS_ID, G.{0} GODS_NAME 
                            FROM TBL_COM_GOODS G
                            WHERE G.USE_YN = 'Y' ";
            strQuery = string.Format(strQuery, this.nameField);
            reposGoods.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposGoods.DisplayMember = "GODS_ID";
            reposGoods.ValueMember = "GODS_ID";
            reposGoods.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposGoods_CloseUp);
            //reposGoods.EditValueChanged += new System.EventHandler(this.reposGoods_EditValueChanged);
            reposGoods.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
          
            // 라인
            reposLine = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT LINE_ID, {0} LINE_NAME
                            FROM TBL_COM_LINE
                            WHERE USE_YN = 'Y'";
            strQuery = string.Format(strQuery, this.nameField);
            reposLine.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposLine.DisplayMember = "LINE_ID";
            reposLine.ValueMember = "LINE_ID";
            
            rbtnRegisterDrawing = new RepositoryItemButtonEdit();
            rbtnRegisterDrawing.Buttons[0].Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph;
            rbtnRegisterDrawing.Buttons[0].Caption = MultiLanguageInfo.Info.GetTranslatedWord("등록");
            rbtnRegisterDrawing.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat;
            rbtnRegisterDrawing.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            rbtnRegisterDrawing.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(rbtnRegisterDrawing_ButtonClick);


            rbtnShowDrawing = new RepositoryItemButtonEdit();
            rbtnShowDrawing.Buttons[0].Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph;
            rbtnShowDrawing.Buttons[0].Caption = MultiLanguageInfo.Info.GetTranslatedWord("도면보기");
            rbtnShowDrawing.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat;
            rbtnShowDrawing.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            rbtnShowDrawing.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(rbtnShowDrawing_ButtonClick);

            this.gridGodsInsp.RepositoryItems.Add(reposHQ);
            this.gridGodsInsp.RepositoryItems.Add(reposHQUNIT);
            this.gridGodsInsp.RepositoryItems.Add(reposFactory);
            this.gridGodsInsp.RepositoryItems.Add(reposProcess);
            this.gridGodsInsp.RepositoryItems.Add(reposGoods);
            this.gridGodsInsp.RepositoryItems.Add(reposLine);
            this.gridGodsInsp.RepositoryItems.Add(rbtnRegisterDrawing);
            this.gridGodsInsp.RepositoryItems.Add(rbtnShowDrawing);
            this.gridGodsInsp.RepositoryItems.Add(reposYN);

            #endregion

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridGodsInsp, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "HQ", "회사", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposHQ;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "HQ_NAME", "회사명", true, false, true, 150, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "HQUNIT", "본부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposHQUNIT;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "HQUNIT_NAME", "본부명", true, false, true, 150, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "FACT_ID", "공장ID", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposFactory;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "FACT_NAME", "공장명", true, false, true, 150, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "LINE_ID", "설비ID", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = this.reposLine;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "LINE_NAME", "설비명", true, false, true, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "PROC_ID", "공정ID", true, true, false, 100, idxColumnCount++);
            gridCol.ColumnEdit = this.reposProcess;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "PROC_NAME", "공정", true, false, true, 100, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "GODS_ID", "품번", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposGoods;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "GODS_NAME", "품명", true, false, true, 150, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "REGISTER_STATUS", "도면상태", false, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "REGISTER", "도면등록", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = rbtnRegisterDrawing;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SHOW_DIAGRAM__FORCED_BUTTON__", "도면보기", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = rbtnShowDrawing;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "PATH", "도면경로", false, false, true, 150, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "FILENAME", "도면이름", true, false, true, 200, idxColumnCount++);

            //gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "USE_YN", "사용여부", true, true, false, 80, idxColumnCount++);
            //gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "LOCAL_PATH", "로컬경로", false, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SERVER_PATH", "서버경로", false, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "INDEX_KEY", "INDEX_KEY", false, false, true, 80, idxColumnCount++);

            // 그리드 기본세팅
            base.InitGrid(this.gridGodsInsp, "CUD_CHAR", true);

            GridView view = viewGodsInsp as GridView;

            LoadServerInfo();
        }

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

        private string SelectDiagramImage()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            ofd.RestoreDirectory = true;
            ofd.Filter = "All File|*.*";
            DialogResult dr = ofd.ShowDialog();
            if (dr == DialogResult.OK)
            {
                return ofd.FileName;
            }
            else
            {
                return "";
            }
        }

        private void AssignPathInfo(string strLocalFilePath, DataRow currentRow)
        {
            DateTime dtNow = DateTime.Now;
            string filename = Path.GetFileName(strLocalFilePath);
            string filenameResult = string.Format("{0}_{1}", dtNow.ToString("yyyyMMddHHmmssff"), filename);
            string serverLocation = Query.Instance.GetCodeText("server_info", "folder");
            string serverPath = Path.Combine(serverLocation, dtNow.Year.ToString(), dtNow.Month.ToString());

            currentRow["FILENAME"] = filenameResult;
            currentRow["PATH"] = serverPath;
            currentRow["LOCAL_PATH"] = strLocalFilePath;
            currentRow["SERVER_PATH"] = Path.Combine(serverPath, filenameResult);
        }

        #region 툴바버튼

        // 조회
        public override void doQuery()
        {
            dtAssemblyDiagramList = Query.Instance.GetAssemblyDiagramList(MultiLanguageInfo.GetNameFieldSuffix(UserInfo.UserLang));
            this.gridGodsInsp.DataSource = dtAssemblyDiagramList;
            this.viewGodsInsp.BestFitColumns();
        }

        // 저장
        public override void doSave()
        {
            DataTable dtGodsInsp = this.gridGodsInsp.DataSource as DataTable;
            if (dtGodsInsp != null)
            {
                string msg = string.Empty;

                foreach (DataRow dr in dtGodsInsp.Rows)
                {
                    switch (dr["CUD_CHAR"].ToString())
                    {
                        case "C":
                        case "U":
                            this.doInsert(dr);
                            break;
                    }
                }

                // 변경내용 조회
                this.doQuery();
            }
        }

        // 입력 : 이력을 남기기위해 수정없이 추가만 있다.
        private void doInsert(DataRow dr)
        {
            // ID가 비어있으면 입력할 수 없도록
            if (string.IsNullOrEmpty(dr["HQ"].ToString())
                || string.IsNullOrEmpty(dr["HQUNIT"].ToString())
                || string.IsNullOrEmpty(dr["FACT_ID"].ToString()) 
                || string.IsNullOrEmpty(dr["LINE_ID"].ToString())
                || string.IsNullOrEmpty(dr["GODS_ID"].ToString())
                || string.IsNullOrEmpty(dr["PROC_ID"].ToString())) return;

            try
            {
                string strHQ = dr["HQ"].ToString();
                string strHQUNIT = dr["HQUNIT"].ToString();
                string strFactId = dr["FACT_ID"].ToString();
                string strProcId = dr["PROC_ID"].ToString();
                string strLineId = dr["LINE_ID"].ToString();
                string strGodsId = dr["GODS_ID"].ToString();
                string strPath = dr["PATH"].ToString();
                string strFilename = dr["FILENAME"].ToString();

                string strLocalPath = dr["LOCAL_PATH"].ToString();
                string strServerPath = dr["SERVER_PATH"].ToString();

                string serverLocation = Query.Instance.GetCodeText("server_info", "folder");

                bool bSuccess = controldiagram.UploadDiagram(serverLocation, strLocalPath, strServerPath, strServerUserId, strServerPassword);

                if (bSuccess)
                {
                    Query.Instance.InsertDiagram(strHQ, strHQUNIT, strFactId, strProcId, strGodsId, strLineId, strPath, strFilename);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 삭제
        public override void doDelete()
        {
            DataTable dtGodsInsp = this.gridGodsInsp.DataSource as DataTable;
            if (dtGodsInsp != null)
            {
                DialogResult dResult = MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("정말로 데이터를 삭제하시겠습니까?"), this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dResult == System.Windows.Forms.DialogResult.Yes)
                {
                    foreach (DataRow dr in dtGodsInsp.Rows)
                    {
                        switch (dr["CUD_CHAR"].ToString())
                        {
                            case "D":
                                this.doDelete(dr);
                                break;
                        }
                    }

                    // 변경내용 조회
                    this.doQuery();
                }
            }
        }

        // 삭제
        private void doDelete(DataRow dr)
        {
            try
            {
                //Query.Instance.DeleteGoodsInspect(dr);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 엑셀다운로드
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewGodsInsp, this.Text);
        }

        // 엑셀업로드
        public override void doUpload()
        {
            if ((DataTable)this.gridGodsInsp.DataSource == null)
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("먼저 조회를 한 후에 업로드를 해야합니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 코드값 변환
            CodeUtils cu = new CodeUtils(this.DbHelper);

            List<string> xlsFile = ExcelUtils.OpenExcelFileDialogWin();

            if (xlsFile.Count > 0)
            {
                try
                {
                    DataTable dtFile = ExcelUtils.ExceltoTable(xlsFile);
                    if (dtFile.Rows.Count < 1) return;

                    int rowCnt = this.viewGodsInsp.RowCount;
                   
                    foreach (DataRow dr in dtFile.Rows)
                    {
                        if (string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("회사")].ToString()) 
                            || string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("본부")].ToString()) 
                            || string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("공장ID")].ToString()) 
                            || string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("설비ID")].ToString()) 
                            || string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("공정ID")].ToString()) 
                            || string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("품번")].ToString()))
                        {
                            continue;
                        }

                        DataRow newDR;
                        DataRow[] drs = ((DataTable)gridGodsInsp.DataSource).Select(string.Format(@"HQ = '{4}' AND HQUNIT = '{5}' AND FACT_ID = '{0}' AND LINE_ID = '{1}' AND PROC_ID = '{2}' AND GODS_ID = '{3}'"
                                                                                                    , dr[MultiLanguageInfo.Info.GetTranslatedWord("공장ID")].ToString()
                                                                                                    , dr[MultiLanguageInfo.Info.GetTranslatedWord("설비ID")].ToString()
                                                                                                    , dr[MultiLanguageInfo.Info.GetTranslatedWord("공정ID")].ToString()
                                                                                                    , dr[MultiLanguageInfo.Info.GetTranslatedWord("품번")].ToString()
                                                                                                    , dr[MultiLanguageInfo.Info.GetTranslatedWord("회사")].ToString()
                                                                                                    , dr[MultiLanguageInfo.Info.GetTranslatedWord("본부")].ToString()));
                        if (drs.Length > 0)
                        {
                            newDR = drs[0];
                            newDR["CUD_CHAR"] = "U";
                        }
                        else
                        {
                            newDR = ((DataTable)gridGodsInsp.DataSource).NewRow();
                            newDR["CUD_CHAR"] = "C";
                            newDR["HQ"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("회사")];
                            newDR["HQUNIT"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("본부")];
                            newDR["FACT_ID"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("공장ID")];
                            newDR["LINE_ID"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("설비ID")];
                            newDR["PROC_ID"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("공정ID")];
                            newDR["GODS_ID"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("품번")];
                        }
                        
                        newDR["USE_YN"] = string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")].ToString()) ?"Y" : dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")].ToString();

                        try
                        {
                            if (!newDR["CUD_CHAR"].ToString().Equals("U"))
                            {
                               ((DataTable)gridGodsInsp.DataSource).Rows.Add(newDR);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void reposHQUNIT_QueryPopUp(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var gv = gridGodsInsp.MainView as GridView;
            if (gv == null) return;

            var editor = sender as LookUpEdit;
            if (editor == null) return;

            var hq = gv.GetFocusedRowCellValue("HQ")?.ToString();

            // HQ 기준 HQUNIT 목록 (필요시 전체 받아와서 DataView.Filter 도 가능)
            var dt = Query.Instance.GetHQUnitList(hq); // HQ별 조회 메서드 하나 추가

            editor.Properties.DataSource = dt;
            editor.Properties.DisplayMember = "HQUNIT";
            editor.Properties.ValueMember = "HQUNIT";
            editor.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
        }

        #endregion        
    }   // end of class

}   // end of namespace
