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
using DevExpress.XtraCharts;
using Customer.Framework;
using System.Drawing;
using DevExpress.XtraGrid.Views.Base;
using System.Globalization;

namespace Customer.SPC.Business
{
    // 측정 데이타 조회
    public partial class SPC003015 : BaseForm
    {
        // 관리항목 선택팝업
        popInspectionSelect pop = new popInspectionSelect();

        string nameField = "NAME_K";

        DataTable dtChartData = new DataTable();

        // 생성자
        public SPC003015()
        {
            InitializeComponent();
        }

        // 폼로드
        private void SPC003010_Load(object sender, EventArgs e)
        {
            // DB Helper연결
            pop.DbHelper = this.DbHelper;

            // 화면 초기설정
            this.initControls();

            initGrid();

            setContextMenu();
        }

        private void setContextMenu()
        {
            if (UserInfo.RoleID.Equals(DataInfo.FinalAdmin))
            {
                cMenuAddEdit();
            }
            else
            {
                clearContextMenu();
            }
        }

        private void initGrid()
        {
            // 정보
            int idxColumnCount = 0;

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridData, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "LOT_ID", "LOT_ID", true, false, true, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "HQ_NAME", "회사명", true, false, true, 150, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "HQUNIT_NAME", "본부명", true, false, true, 150, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "LINE_NAME", "설비", true, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "PROC_NAME", "공정", true, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "GODS_ID", "품번", true, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "GODS_NAME", "품명", true, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "INSP_NAME", "항목명", true, false, true, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "SEQ", "SEQ", true, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "Sales_Order", "SALES_ORDER", false, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "CHO_GUBUN", "초품 구분", false, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "INSP_DATA", "측정값", true, true, false, 80, idxColumnCount++, DevExpress.Utils.FormatType.Custom, @"0.######");  // 2020-12-08  @"#.######");  -->null 표시 됨
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "INSPECT_DT", "검사일", true, true, false, true, true, 150, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "DIMSCODE", "항목코드", false, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "FACT_ID", "공장코드", false, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "PROC_ID", "공정ID", false, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "INSP_ID", "항목ID", false, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "LINE_ID", "설비ID", false, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "LOT_NO", "LOT_NO", false, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "QUA_TYPE", "QUA_TYPE", false, false, true, 80, idxColumnCount++);

            // 그리드 기본세팅
            base.InitGrid(this.gridData, "CUD_CHAR");
        }
        
        private void initControls()
        {
            DataTable dtHQ = Query.Instance.GetHQList(MultiLanguageInfo.GetNameField(UserInfo.UserLang));
            dtHQ.Columns.Add("HQ_ID_NAME", typeof(string), "HQ + ' / ' + HQ_NAME");

            this.cboHQ.DisplayMember = "HQ_ID_NAME";
            this.cboHQ.ValueMember = "HQ";
            this.cboHQ.DataSource = dtHQ;

            DataTable dtHQUNIT = Query.Instance.GetHQUnitList(cboHQ.SelectedValue.ToString(), MultiLanguageInfo.GetNameField(UserInfo.UserLang));
            dtHQUNIT.Columns.Add("HQUNIT_ID_NAME", typeof(string), "HQUNIT + ' / ' + HQUNIT_NAME");

            this.cboHQUNIT.DisplayMember = "HQUNIT_ID_NAME";
            this.cboHQUNIT.ValueMember = "HQUNIT";
            this.cboHQUNIT.DataSource = dtHQUNIT;

            DataTable dtFactory = Query.Instance.GetFactory(MultiLanguageInfo.GetNameField(UserInfo.UserLang));
            dtFactory.Columns.Add("FACT_ID_NAME", typeof(string), "FACT_ID + ' / ' + FACT_NAME");

            this.cboFactory.DisplayMember = "FACT_ID_NAME";
            this.cboFactory.ValueMember = "FACT_ID";
            this.cboFactory.DataSource = dtFactory;

            DataTable dtProcess = Query.Instance.GetProcId(MultiLanguageInfo.GetNameField(UserInfo.UserLang));
            dtProcess.Columns.Add("PROC_ID_NAME", typeof(string), "PROC_ID + ' / ' + PROC_NAME");

            DataRow drP = dtProcess.NewRow();
            drP["PROC_ID"] = "all";
            drP["PROC_NAME"] = MultiLanguageInfo.Info.GetTranslatedWord("전체");
            dtProcess.Rows.InsertAt(drP, 0);

            this.cboProcId.DisplayMember = "PROC_ID_NAME";
            this.cboProcId.ValueMember = "PROC_ID";
            this.cboProcId.DataSource = dtProcess;

            DataTable dtLine = Query.Instance.GetLine(MultiLanguageInfo.GetNameField(UserInfo.UserLang));
            dtLine.Columns.Add("LINE_ID_NAME", typeof(string), "LINE_ID + ' / ' + LINE_NAME");

            DataRow drL = dtLine.NewRow();
            drL["LINE_ID"] = "all";
            drL["LINE_NAME"] = MultiLanguageInfo.Info.GetTranslatedWord("전체");
            dtLine.Rows.InsertAt(drL, 0);

            this.cboLineId.DisplayMember = "LINE_ID_NAME";
            this.cboLineId.ValueMember = "LINE_ID";
            this.cboLineId.DataSource = dtLine;


            this.cboGodsId.DisplayMember = "GODS_ID_NAME";
            this.cboGodsId.ValueMember = "GODS_ID";

            this.cboInspect.DisplayMember = "INSP_ID_NAME";
            this.cboInspect.ValueMember = "INSP_ID";

            this.cboQuaType.DisplayMember = "QUA_TYPE";
            this.cboQuaType.ValueMember = "CODE";

            string strQuery = "SELECT CODE, {0} QUA_TYPE FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'qua' AND USE_YN = 'Y'";
            strQuery = string.Format(strQuery, MultiLanguageInfo.GetNameField(UserInfo.UserLang));
            DataTable dtQua = this.DbHelper.DirectQuery(strQuery);

            DataRow drQ = dtQua.NewRow();
            drQ["CODE"] = "all";
            drQ["QUA_TYPE"] = MultiLanguageInfo.Info.GetTranslatedWord("전체");
            dtQua.Rows.InsertAt(drQ, 0);
            this.cboQuaType.DataSource = dtQua;


            this.cboDate.Items.Clear();
            this.cboDate.Items.Add(MultiLanguageInfo.Info.GetTranslatedWord("당월"));
            this.cboDate.Items.Add(MultiLanguageInfo.Info.GetTranslatedWord("전월"));
            this.cboDate.Items.Add(MultiLanguageInfo.Info.GetTranslatedWord("삼개월"));
            this.cboDate.SelectedIndex = 0;

        }

        #region 툴바 버튼

        public override void doQuery()
        {
            //DateTime dtStartdate = dtpFrom.Value;
            //DateTime dtenddate = dtpTo.Value;

            //TimeSpan timediff = dtenddate - dtStartdate;

            //if(timediff.Days > 90)
            //{
            //    MessageBox.Show("날짜 구간이 90일 이내여야 합니다.");
            //    return;
            //}

            string strHQ = cboHQ.SelectedValue?.ToString() ?? "all";
            string strHQUNIT = cboHQUNIT.SelectedValue?.ToString() ?? "all";
            string strFact_id = cboFactory.SelectedValue?.ToString() ?? "all";
            string strLine_Id = cboLineId.SelectedValue?.ToString() ?? "all";
            string strProc_Id = cboProcId.SelectedValue?.ToString() ?? "all";
            string strGods_Id = cboGodsId.SelectedValue?.ToString() ?? "all";
            string strInsp_id = cboInspect.SelectedValue?.ToString() ?? "all";
            string strQua_type = cboQuaType.SelectedValue?.ToString() ?? "all";
            string strStart_dt = this.dtpFrom.DateTime.ToString("yyyy-MM-dd"); 
            string strEnd_dt = this.dtpTo.DateTime.ToString("yyyy-MM-dd");

            dtChartData = Query.Instance.GetInspectData(strHQ, strHQUNIT, strFact_id, strLine_Id, strProc_Id, strGods_Id, strInsp_id, strStart_dt, strEnd_dt, strQua_type, MultiLanguageInfo.GetNameField(UserInfo.UserLang));
            
            // 데이터탭
            this.gridData.DataSource = dtChartData;

            // 데이터가 있는 경우만 처리
            if (dtChartData != null && dtChartData.Rows.Count > 0)
            {
                ((GridView)this.gridData.MainView).Columns["LOT_ID"].SortIndex = 0;
                ((GridView)this.gridData.MainView).Columns["LOT_ID"].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;

                ((GridView)this.gridData.MainView).BestFitColumns();
            }
            else
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("데이터가 존재하지 않습니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public override void doSave()
        {
        }

        // 엑셀다운로드
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.gridView1, this.Text);
        }

        #endregion

        #region 컨트롤 이벤트
        private void cboHQ_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string strHQ = cboHQ.SelectedValue.ToString();
                
                DataTable dtHQUNIT = Query.Instance.GetHQUnitList(strHQ);

                dtHQUNIT.Columns.Add("HQUNIT_ID_NAME", typeof(string), "HQUNIT + ' / ' + HQUNIT_NAME");

                this.cboHQUNIT.DataSource = dtHQUNIT;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboHQUNIT_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string strHQ = cboHQ.SelectedValue?.ToString() ?? "all";
                string strHQUNIT = cboHQUNIT.SelectedValue?.ToString() ?? "all";

                DataTable dtFactory = Query.Instance.GetFactory(strHQ, strHQUNIT);

                dtFactory.Columns.Add("FACT_ID_NAME", typeof(string), "FACT_ID + ' / ' + FACT_NAME");

                DataRow drF = dtFactory.NewRow();
                drF["FACT_ID"] = "all";
                drF["FACT_NAME"] = MultiLanguageInfo.Info.GetTranslatedWord("전체");
                dtFactory.Rows.InsertAt(drF, 0);

                this.cboFactory.DataSource = dtFactory;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboFactory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string strFactId = cboFactory.SelectedValue?.ToString() ?? "all";
                string strHQ = cboHQ.SelectedValue?.ToString() ?? "all";
                string strHQUNIT = cboHQUNIT.SelectedValue?.ToString() ?? "all";
                DataTable dtLine = Query.Instance.GetLine(strHQ, strHQUNIT, strFactId);
                
                dtLine.Columns.Add("LINE_ID_NAME", typeof(string), "LINE_ID + ' / ' + LINE_NAME");

                DataRow drL = dtLine.NewRow();
                drL["LINE_ID"] = "all";
                drL["LINE_NAME"] = MultiLanguageInfo.Info.GetTranslatedWord("전체");
                dtLine.Rows.InsertAt(drL, 0);

                this.cboLineId.DataSource = dtLine;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboLineId_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(cboProcId.DisplayMember))
                {
                    string strFactId = cboFactory.SelectedValue?.ToString() ?? "all";
                    string strHQ = cboHQ.SelectedValue?.ToString() ?? "all";
                    string strHQUNIT = cboHQUNIT.SelectedValue?.ToString() ?? "all";
                    string strLineId = cboLineId.SelectedValue?.ToString() ?? "all";

                    DataTable dtProcess = Query.Instance.GetProcess(strHQ, strHQUNIT, strFactId, strLineId, MultiLanguageInfo.GetNameField(UserInfo.UserLang));
                    
                    dtProcess.Columns.Add("PROC_ID_NAME", typeof(string), "PROC_ID + ' / ' + PROC_NAME");

                    DataRow drP = dtProcess.NewRow();
                    drP["PROC_ID"] = "all";
                    drP["PROC_NAME"] = MultiLanguageInfo.Info.GetTranslatedWord("전체");
                    dtProcess.Rows.InsertAt(drP, 0);

                    this.cboProcId.DataSource = dtProcess;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboProcId_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(cboGodsId.DisplayMember))
                {
                    string strFactId = cboFactory.SelectedValue?.ToString() ?? "all";
                    string strHQ = cboHQ.SelectedValue?.ToString() ?? "all";
                    string strHQUNIT = cboHQUNIT.SelectedValue?.ToString() ?? "all";
                    string strLineId = cboLineId.SelectedValue?.ToString() ?? "all";
                    string strProcId = cboProcId.SelectedValue?.ToString() ?? "all";

                    DataTable dtGoods = Query.Instance.GetGoods(strHQ, strHQUNIT, strFactId, strProcId, strLineId, MultiLanguageInfo.GetNameField(UserInfo.UserLang));
                    //2020-10-08 김건호 콤보박스UI VALUE -> CODE + VALUE 변경
                    dtGoods.Columns.Add("GODS_ID_NAME", typeof(string), "GODS_ID + ' / ' + GODS_NAME");

                    DataRow drG = dtGoods.NewRow();
                    drG["GODS_ID"] = "all";
                    drG["GODS_NAME"] = MultiLanguageInfo.Info.GetTranslatedWord("전체");
                    dtGoods.Rows.InsertAt(drG, 0);

                    this.cboGodsId.DataSource = dtGoods;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboGodsId_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(cboInspect.DisplayMember))
                {
                    string strFactId = cboFactory.SelectedValue?.ToString() ?? "all";
                    string strHQ = cboHQ.SelectedValue?.ToString() ?? "all";
                    string strHQUNIT = cboHQUNIT.SelectedValue?.ToString() ?? "all";
                    string strLineId = cboLineId.SelectedValue?.ToString() ?? "all";
                    string strProcId = cboProcId.SelectedValue?.ToString() ?? "all";
                    string strGodsId = cboGodsId.SelectedValue?.ToString() ?? "all";
                    string strQuaType = cboQuaType.SelectedValue?.ToString() ?? "all";


                    DataTable dtInsp = Query.Instance.GetGoodsInspectList(strHQ, strHQUNIT, strFactId, strProcId, strGodsId, strLineId, strQuaType, MultiLanguageInfo.GetNameField(UserInfo.UserLang));
                    //2020-10-08 김건호 콤보박스UI VALUE -> CODE + VALUE 변경
                    dtInsp.Columns.Add("INSP_ID_NAME", typeof(string), "INSP_ID + ' / ' + INSP_NAME");

                    DataRow drI = dtInsp.NewRow();
                    drI["INSP_ID"] = "all";
                    drI["INSP_NAME"] = MultiLanguageInfo.Info.GetTranslatedWord("전체");
                    dtInsp.Rows.InsertAt(drI, 0);

                    this.cboInspect.DataSource = dtInsp;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dtTemp = DateTime.Now;

            switch (this.cboDate.SelectedIndex)
            {
                case 0: // 당월 (1일 ~ 현재)
                    dtpFrom.DateTime = Convert.ToDateTime(DateTime.Now.Year.ToString() + "-" + DateTime.Now.ToString("MM") + "-" + "01");
                    dtpTo.DateTime = DateTime.Now;
                    break;
                case 1: // 전월 (전월1일 ~ 전월말일)
                    dtTemp = dtTemp.AddMonths(-1);
                    dtpFrom.DateTime = Convert.ToDateTime(dtTemp.Year.ToString() + "-" + dtTemp.ToString("MM") + "-" + "01");
                    dtTemp = Convert.ToDateTime(DateTime.Now.Year.ToString() + "-" + DateTime.Now.ToString("MM") + "-" + "01");
                    dtpTo.DateTime = dtTemp.AddDays(-1);
                    break;
                case 2: // 삼개월 (-90일 ~ 현재)
                    dtpFrom.DateTime = DateTime.Now.AddDays(-90);
                    dtpTo.DateTime = DateTime.Now;
                    break;
            }
        }

        #endregion

        public override void gView_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            base.gView_CustomColumnDisplayText(sender, e);

            var view = sender as DevExpress.XtraGrid.Views.Base.ColumnView;
            if (view == null) return;

            // 필터 드롭다운/특수 상황이면 InvalidRowHandle이 들어올 수 있음
            if (e.ListSourceRowIndex == DevExpress.XtraGrid.GridControl.InvalidRowHandle)
                return;

            int rowHandle = view.GetRowHandle(e.ListSourceRowIndex);

            GridView gv = sender as GridView;
            try
            {
                if (e.Column.FieldName.Equals("INSP_DATA"))
                {
                    if (gv.GetRowCellValue(rowHandle, "QUA_TYPE").ToString().Equals("L"))
                    {
                        if (!string.IsNullOrEmpty(e.Value.ToString()))
                        {
                            if (SpcEnumeration.GetChoiceDataName(e.Value).Equals("OK"))
                            {
                                e.DisplayText = "OK";
                            }
                            else if (SpcEnumeration.GetChoiceDataName(e.Value).Equals("NG"))
                            {
                                e.DisplayText = "NG";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

    }   // end of class

}   // end of namespace
