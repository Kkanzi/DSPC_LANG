using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Solva.Framework.DB;
using DevExpress.XtraGrid.Views.Grid;
using System.Drawing;

namespace Customer.Framework.Data
{
    // 항목선택 팝업
    public partial class popInspectionSelect : BaseFormPop
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 데이터베이스 Helper
        private MsSqlHelper dbHelper = null;
        public MsSqlHelper DbHelper
        {
            get { return dbHelper; }
            set { dbHelper = value; }
        }

        // 관리항목 타입
        private QuaType quaType = QuaType.qtAll;
        public QuaType QuaType
        {
            get { return quaType; }
            set { quaType = value; }
        } 

        // 관리항목 선택
        private bool multiSelect = false;
        public bool MultiSelect
        {
            get { return multiSelect; }
            set { multiSelect = value; }
        }

        // 항목선택 구조체
        public List<InspectionSelectInfo> selectedItems = new List<InspectionSelectInfo>();

        // 생성자
        public popInspectionSelect()
        {
            InitializeComponent();

            this.Text = MultiLanguageInfo.Info.GetTranslatedWord("[ 항목 선택 ]");

            DataTable dtFactory = Query.Instance.GetFactory(MultiLanguageInfo.GetNameField(UserInfo.UserLang));

            this.cboFactory.DisplayMember = "FACT_NAME";
            this.cboFactory.ValueMember = "FACT_ID";
            this.cboFactory.DataSource = dtFactory;

            DataTable dtHQ = Query.Instance.GetHQList(MultiLanguageInfo.GetNameField(UserInfo.UserLang));

            this.cboHQ.DisplayMember = "HQ_NAME";
            this.cboHQ.ValueMember = "HQ";
            this.cboHQ.DataSource = dtHQ;
            this.cboHQ.SelectedIndex = 0;

            DataTable dtHQUNIT = Query.Instance.GetHQUnitList(cboHQ.SelectedValue.ToString(), MultiLanguageInfo.GetNameField(UserInfo.UserLang));

            this.cboHQUNIT.DisplayMember = "HQUNIT_NAME";
            this.cboHQUNIT.ValueMember = "HQUNIT";
            this.cboHQUNIT.DataSource = dtHQUNIT;

            this.cboDate.Items.Clear();
            this.cboDate.Items.Add(MultiLanguageInfo.Info.GetTranslatedWord("당월"));
            this.cboDate.Items.Add(MultiLanguageInfo.Info.GetTranslatedWord("전월"));
            this.cboDate.Items.Add(MultiLanguageInfo.Info.GetTranslatedWord("삼개월"));
            this.cboDate.SelectedIndex = 0;
        }

        // 폼로드
        private void popInspectionSelect_Load(object sender, EventArgs e)
        {
            //2020-09-24 김건호 검색필터 로우 색상 추가
            #region 검색필터 로우 색상
            gvGoods.RowCellStyle += new RowCellStyleEventHandler(gvGoods_RowCellStyle);
            gvLine.RowCellStyle += new RowCellStyleEventHandler(gvLine_RowCellStyle);
            gvProcess.RowCellStyle += new RowCellStyleEventHandler(gvProcess_RowCellStyle);
            #endregion
        }

        #region 검색필터 로우 색상
        void gvGoods_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.RowHandle == DevExpress.XtraGrid.GridControl.AutoFilterRowHandle)
            {
                e.Appearance.BackColor = Color.AliceBlue;
            }
        }
        void gvLine_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.RowHandle == DevExpress.XtraGrid.GridControl.AutoFilterRowHandle)
            {
                e.Appearance.BackColor = Color.AliceBlue;
            }
        }
        void gvProcess_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.RowHandle == DevExpress.XtraGrid.GridControl.AutoFilterRowHandle)
            {
                e.Appearance.BackColor = Color.AliceBlue;
            }
        }
        #endregion

        // 일자 콤보박스 변경
        private void cboDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dtTemp = DateTime.Now;

            switch (this.cboDate.SelectedIndex)
            {
                case 0: // 당월 (1일 ~ 현재)
                    //dtpFrom.Value = Convert.ToDateTime(DateTime.Now.Year.ToString() + "-" + DateTime.Now.ToString("MM") + "-" + "01");
                    //dtpTo.Value = DateTime.Now;
                    dtpFrom.DateTime = Convert.ToDateTime(DateTime.Now.Year.ToString() + "-" + DateTime.Now.ToString("MM") + "-" + "01");
                    dtpTo.DateTime = DateTime.Now;
                    break;
                case 1: // 전월 (전월1일 ~ 전월말일)
                    //dtTemp = dtTemp.AddMonths(-1);
                    //dtpFrom.Value = Convert.ToDateTime(dtTemp.Year.ToString() + "-" + dtTemp.ToString("MM") + "-" + "01");
                    //dtTemp = Convert.ToDateTime(DateTime.Now.Year.ToString() + "-" + DateTime.Now.ToString("MM") + "-" + "01");
                    //dtpTo.Value = dtTemp.AddDays(-1);
                    dtTemp = dtTemp.AddMonths(-1);
                    dtpFrom.DateTime = Convert.ToDateTime(dtTemp.Year.ToString() + "-" + dtTemp.ToString("MM") + "-" + "01");
                    dtTemp = Convert.ToDateTime(DateTime.Now.Year.ToString() + "-" + DateTime.Now.ToString("MM") + "-" + "01");
                    dtpTo.DateTime = dtTemp.AddDays(-1);
                    break;
                case 2: // 삼개월 (-90일 ~ 현재)
                    //dtpFrom.Value = DateTime.Now.AddDays(-90);
                    //dtpTo.Value = DateTime.Now;
                    dtpFrom.DateTime = DateTime.Now.AddDays(-90);
                    dtpTo.DateTime = DateTime.Now;
                    break;
            }
        }

        private void cboFactory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboHQ_SelectedIndexChanged(object sender, EventArgs e)
        {
            string strHQ = cboHQ.SelectedValue.ToString();

            DataTable dtHQUNIT = Query.Instance.GetHQUnitList(strHQ, MultiLanguageInfo.GetNameField(UserInfo.UserLang));

            this.cboHQUNIT.DisplayMember = "HQUNIT_NAME";
            this.cboHQUNIT.ValueMember = "HQUNIT";
            this.cboHQUNIT.DataSource = dtHQUNIT;

        }

        private void cboHQUNIT_SelectedIndexChanged(object sender, EventArgs e)
        {
            gdLine.DataSource = null;
            gdProcess.DataSource = null;
            gdGoods.DataSource = null;
            this.clbInspect.Items.Clear();

            string strFactory = cboFactory.SelectedValue?.ToString() ?? "all";
            string strHQ = cboHQ.SelectedValue?.ToString() ?? "all";
            string strHQUNIT = cboHQUNIT.SelectedValue?.ToString() ?? "all";

            DataTable dtLine = Query.Instance.GetLine(strHQ, strHQUNIT, strFactory, MultiLanguageInfo.GetNameField(UserInfo.UserLang));

            if (dtLine.Rows.Count > 0)
            {
                DataRow dr = dtLine.NewRow();
                dr["LINE_ID"] = "all";
                dr["LINE_NAME"] = MultiLanguageInfo.Info.GetTranslatedWord("전체");
                dtLine.Rows.InsertAt(dr, 0);

                gdLine.DataSource = dtLine;
            }
        }

        private void gvLine_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            try
            {
                string strFactory = cboFactory.SelectedValue?.ToString() ?? "all";
                string strHQ = cboHQ.SelectedValue?.ToString() ?? "all";
                string strHQUNIT = cboHQUNIT.SelectedValue?.ToString() ?? "all";


                DataRowView drv = gvLine.GetFocusedRow() as DataRowView;
                string strLine = drv["LINE_ID"].ToString();

                DataTable dtProcess = Query.Instance.GetProcess(strHQ, strHQUNIT, strFactory, strLine, MultiLanguageInfo.GetNameField(UserInfo.UserLang));
                DataRow dr = dtProcess.NewRow();
                dr["PROC_ID"] = "all";
                dr["PROC_NAME"] = MultiLanguageInfo.Info.GetTranslatedWord("전체");
                dtProcess.Rows.InsertAt(dr, 0);

                gdProcess.DataSource = dtProcess;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        private void gvProcess_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            try
            {
                string strFactory = cboFactory.SelectedValue?.ToString() ?? "all";
                string strHQ = cboHQ.SelectedValue?.ToString() ?? "all";
                string strHQUNIT = cboHQUNIT.SelectedValue?.ToString() ?? "all";


                DataRowView drv2 = gvLine.GetFocusedRow() as DataRowView;
                string strLine = drv2["LINE_ID"].ToString();

                DataRowView drv = gvProcess.GetFocusedRow() as DataRowView;
                string strProc = drv["PROC_ID"].ToString();

                DataTable dtGoods = Query.Instance.GetGoods(strHQ, strHQUNIT, strFactory, strProc, strLine, MultiLanguageInfo.GetNameField(UserInfo.UserLang));
                gdGoods.DataSource = dtGoods;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        // 항목 설정
        private void gvGoods_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            try
            {
                // 항목초기화
                this.clbInspect.Items.Clear();

                DataRowView drv = gvGoods.GetFocusedRow() as DataRowView;

                string strHQ = drv["HQ"].ToString();
                string strHQUNIT = drv["HQUNIT"].ToString();
                string strFactory = drv["FACT_ID"].ToString();
                string strLine = drv["LINE_ID"].ToString();
                string strProcId = drv["PROC_ID"].ToString();
                string strGodsId = drv["GODS_ID"].ToString();

                string strQuaType = string.Empty;
                if (this.quaType == Data.QuaType.qtAll) strQuaType = "all";
                else if (this.quaType == Data.QuaType.qtL) strQuaType = "L";
                else if (this.quaType == Data.QuaType.qtN) strQuaType = "N";
                else strQuaType = "N";

                DataTable dtInsp = Query.Instance.GetGoodsInspectList(strHQ, strHQUNIT, strFactory, strProcId, strGodsId, strLine, strQuaType, MultiLanguageInfo.GetNameField(UserInfo.UserLang));
                if (dtInsp == null || dtInsp.Rows.Count == 0) return;

                foreach (DataRow dr in dtInsp.Rows)
                {
                    // 값 설정
                    InspectionSelectInfo insp = new InspectionSelectInfo(dr);

                    //2020 - 06 - 30 협력사SPC 시스템 화면정의서에 의한 수정 / 개발
                    //계량형 관리도(SPC003010)에서 Cp/ Cpk 구분값을 보여준다.
                    //수정 불가이며, 현재정의된 데이터를 보여줌

                    insp.CpCpk = dr["Cp_Cpk_Use"].ToString();
                    insp.CpCpkName = dr["CPCPK_NAME"].ToString();

                    this.clbInspect.Items.Add(insp);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        // 항목선택 시 멀티, 싱글 처리
        private void clbInspect_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (this.multiSelect == true) return;
            else
            {
                if (e.NewValue == CheckState.Checked)
                {
                    for (int ix = 0; ix < clbInspect.Items.Count; ++ix)
                    {
                        if (e.Index != ix) clbInspect.SetItemChecked(ix, false);
                    }
                }
            }
        }

        // 취소버튼
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        // 확인버튼
        private void btnOk_Click(object sender, EventArgs e)
        {
            if (this.clbInspect.CheckedItems.Count > 0)
            {
                this.selectedItems.Clear();

                foreach(InspectionSelectInfo insp in this.clbInspect.CheckedItems)
                {
                    //insp.DateFrom = this.dtpFrom.Value.ToString("yyyy-MM-dd");
                    //insp.DateTo = this.dtpTo.Value.ToString("yyyy-MM-dd");

                    insp.DateFrom = this.dtpFrom.DateTime.ToString("yyyy-MM-dd");
                    insp.DateTo = this.dtpTo.DateTime.ToString("yyyy-MM-dd");

                    if (cboInterpret.Checked)
                    {
                        insp.ForcedManageChartYn = "Y";
                    }
                    else
                    {
                        insp.ForcedManageChartYn = "N";
                    }

                    this.selectedItems.Add(insp);               
                }

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("항목을 선택해주세요."), MultiLanguageInfo.Info.GetTranslatedWord("항목선택"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 더블클릭 아닌 클릭으로 선택되도록
        private void clbInspect_Click(object sender, EventArgs e)
        {
            int i = this.clbInspect.SelectedIndex;

            if (i > -1)
            {
                object item = this.clbInspect.Items[i];
                int y = this.clbInspect.Items.IndexOf(item);
                this.clbInspect.SetItemCheckState(y, CheckState.Checked);
            }
        }

        // 멀티선택 시에 모두 선택/비선택 하기
        private void lblInspect_Click(object sender, EventArgs e)
        {
            if (this.multiSelect == true)
            {
                bool bTmp = clbInspect.GetItemChecked(0);

                for (int ix = 0; ix < clbInspect.Items.Count; ++ix)
                {
                    clbInspect.SetItemChecked(ix, !bTmp);
                }
            }
        }

        
    }   // end of class

}   // end of namespace
