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

namespace Customer.SPC.Business
{
    // 계량형 관리도
    public partial class SPC003010_SEAN : BaseForm
    {
        // 관리항목 선택팝업
        popInspectionSelect pop = new popInspectionSelect();

        InspectionSelectInfo SelectInfo = new InspectionSelectInfo();
        DataTable dtSource = new DataTable();
        DataTable dtSummary = new DataTable();
        DataTable dtLine = new DataTable();
        DataTable dtSpecHitory = new DataTable();
        DataTable dtChartData = new DataTable();

        //InspectionSelectInfo SpecInfo = new InspectionSelectInfo();

        // 이상점 변동사항 체크 시점
        bool bOutlierCheck = false;

        // 생성자
        public SPC003010_SEAN()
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
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "HOGI", "차대No", true, false, true, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "HQ_NAME", "회사명", true, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "HQUNIT_NAME", "본부명", true, false, true, 180, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "FACT_NAME", "공장명", true, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "LINE_NAME", "설비", true, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "PROC_NAME", "공정", true, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "GODS_ID", "품번", true, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "GODS_NAME", "품명", true, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "INSP_NAME", "항목명", true, false, true, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "SEQ", "SEQ", true, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "Sales_Order", "SALES_ORDER", false, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "CHO_GUBUN", "초품 구분", false, false, true, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "INSP_DATA", "측정값", true, true, false, 80, idxColumnCount++, DevExpress.Utils.FormatType.Custom, @"0.######"); // 2020-12-08  @"#.######");  -->null 표시 됨
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "INSPECT_DT", "검사일", true, true, false, true, true, 150, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "DIMSCODE", "항목코드", false, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "FACT_ID", "공장코드", false, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "PROC_ID", "공정ID", false, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "INSP_ID", "항목ID", false, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "LINE_ID", "설비ID", false, false, true, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridData, "LOT_NO", "LOT_NO", false, false, true, 80, idxColumnCount++);

            // 그리드 기본세팅
            base.InitGrid(this.gridData, "CUD_CHAR");
        }

        //private void cboRevision_EditValueChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        GridLookUpEdit grid = sender as GridLookUpEdit;
        //        DataRowView drv = grid.Properties.View.GetFocusedRow() as DataRowView;

        //        if (drv != null)
        //        {
        //            //InspectionSelectInfo info = new InspectionSelectInfo();
        //            //info.Copy(SelectInfo);
        //            SpecInfo = SelectInfo.JsonClone();


        //            SpecInfo.SpecLower = drv["SPEC_LOWER"].ToString();
        //            SpecInfo.SpecUpper = drv["SPEC_UPPER"].ToString();

        //            this.drawControlChart(dtSource, SpecInfo);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}

        // 화면 초기설정

        private void initControls()
        {
            // 탭컨트롤 naming
            this.xtraTabPage1.Text = "관리도";
            this.xtraTabPage2.Text = "통계량";
            this.xtraTabPage3.Text = "데이터";

            // 이상점 콤보박스 설정
            string[] itemValues = new string[] { "1", "2", "3", "4", "5", "6", "7", "8" };
            foreach (string value in itemValues)
            {
                bool bChecked = true;
                bChecked = (value == "1") ? true : false;

                this.ccbOutlier.Properties.Items.Add(value, bChecked);
            }

            ccbOutlier.EditValue = "1";

            // 이 시점 이후로 이상점 변경 체크
            this.bOutlierCheck = true;
        }
        
        #region 툴바 버튼

        // 조회
        public override void doQuery()
        {
            // 정량인 항목만 보이도록
            pop.QuaType = QuaType.qtN;

            // 싱글 선택
            this.pop.MultiSelect = false;
            this.pop.StartPosition = FormStartPosition.CenterParent;

            if (pop.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                // 선택항목 정보
                InspectionSelectInfo info = this.pop.selectedItems[0];

                SelectInfo = info;

                this.txtHQ.Text = info.HQ_Name;
                this.txtHQUNIT.Text = info.HQUNIT_Name;
                this.txtFact.Text = info.FactName;      // 공장명
                this.txtLine.Text = info.LineName;
                this.txtProc.Text = info.ProcName;      // 공정명
                this.txtChart.Text = string.Format("{0}", Query.Instance.GetCodeText("charttype", info.ChartCode));   // 관리도 종류
                this.txtGodsId.Text = info.GodsId;      // 품번
                this.txtGodsName.Text = info.GodsName;  // 품명
                this.txtLSL.Text = info.SpecLower;      // 규격 하한
                this.txtUSL.Text = info.SpecUpper;      // 규격 상한
                this.txtInspName.Text = info.InspName;  // 항목

                //2020 - 06 - 30 협력사SPC 시스템 화면정의서에 의한 수정 / 개발
                //계량형 관리도(SPC003010)에서 Cp/ Cpk 구분값을 보여준다.
                //수정 불가이며, 현재정의된 데이터를 보여줌
                //this.txtCpCpk.Text = info.CpCpk;  
                this.txtCpCpk.Text = info.CpCpkName;  

                dtChartData = Query.Instance.GetInspectData_SEAN(info, MultiLanguageInfo.GetNameField(UserInfo.UserLang));
                dtSource = dtChartData.Copy();

                // 데이터가 있는 경우만 처리
                if (dtChartData != null && dtChartData.Rows.Count > 0)
                {
                    // 데이터탭
                    this.gridData.DataSource = dtChartData;
                    
                    ((GridView)this.gridData.MainView).Columns["LOT_ID"].SortIndex = 0;
                    ((GridView)this.gridData.MainView).Columns["LOT_ID"].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;

                    ((GridView)this.gridData.MainView).BestFitColumns();

                    //gridView1.Columns["SEQ"].SortIndex = 1;
                    //gridView1.Columns["SEQ"].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;

                    // 관리도탭
                    this.drawControlChart(dtChartData, info);
                }
                else
                {
                    MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("데이터가 존재하지 않습니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        public override void doSave()
        {
            if (xtabControlChart.SelectedTabPageIndex != 2) return;

            DialogResult dResult2 = MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("데이터를 수정 하시겠습니까?"), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dResult2 == DialogResult.No) return;

            DataTable dtInspectData = this.gridData.DataSource as DataTable;
            if (dtInspectData != null && dtInspectData.Rows.Count > 0)
            {
                foreach (DataRow dr in dtInspectData.Rows)
                {
                    switch (dr["CUD_CHAR"].ToString())
                    {
                        case "U":
                            this.doUpdate(dr);
                            break;
                    }

                    dr["CUD_CHAR"] = "";
                }
            }
        }

        private void doUpdate(DataRow dr)
        {
            try
            {
                string strHQ = dr["HQ"].ToString();
                string strHQUNIT = dr["HQUNIT"].ToString();
                string strfactid = dr["FACT_ID"].ToString();
                string strlineid = dr["LINE_ID"].ToString();
                string strprocid = dr["PROC_ID"].ToString();
                string strgodsid = dr["GODS_ID"].ToString();
                string strinspid = dr["INSP_ID"].ToString();
                string strlotid = dr["LOT_ID"].ToString();
                string strseq = dr["SEQ"].ToString();
                string strvalue = dr["INSP_DATA"].ToString();
                DateTime dateUpdateDt = Convert.ToDateTime(dr["INSPECT_DT"].ToString());
                Query.Instance.ModifyInspectDataLotValue(strHQ, strHQUNIT, strfactid, strlineid, strprocid, strgodsid, strinspid, strlotid, strseq, strvalue, dateUpdateDt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ucChartMain1_ChartDoubleClick()
        {
            SeriesPoint point = ucChartMain1.dclickPoint;
            int rule = 0;
            string name = string.Empty;
            bool result = false;

            try
            {
                rule = 0;
                name = ucChartMain1.clickpoint.Name;
                result = int.TryParse(name, out rule);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(MultiLanguageInfo.Info.GetTranslatedWord("이상점을 등록할 수 없습니다({0}) - {1}"), name, ex), "ucChartMain2_ChartDoubleClick(1)");
                return;
            }

            if (!result)
            {
                MessageBox.Show(string.Format(MultiLanguageInfo.Info.GetTranslatedWord("이상점을 등록할 수 없습니다({0})"), name));
                return;
            }

            try
            {
                DataRow[] drs = dtChartData.Select(string.Format(@"LOT_NO = '{0}'", point.Argument));
                if (drs.Length == 0)
                {
                    MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("해당 포인트를 검색할 수 없습니다.(point.Argument : {0})"), point.Argument);
                    return;
                }
                if (name.Equals("0"))
                {
                    string type = point.Tag as string;
                    showSpecOutRegister(point.Argument, type, drs);
                }
                else if (txtChart.Text.Contains(MultiLanguageInfo.Info.GetTranslatedWord("고정성")) || txtChart.Text.Contains(MultiLanguageInfo.Info.GetTranslatedWord("관리용")))
                { 
                    showAlarmRegister(point.Argument, drs);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ucChartMain2_ChartDoubleClick(2)");
            }
        }

        private void showAlarmRegister(string strLotNo, DataRow[] drs)
        {
            SpcPointInfo spi = new SpcPointInfo();
            string strDataValue = string.Empty;

            spi.HQ = SelectInfo.HQ;
            spi.HQ_Name = SelectInfo.HQ_Name;

            spi.HQUNIT = SelectInfo.HQUNIT;
            spi.HQUNIT_Name = SelectInfo.HQUNIT_Name;

            spi.FactId = SelectInfo.FactId;
            spi.FactName = SelectInfo.FactName;

            spi.ProcId = SelectInfo.ProcId;
            spi.ProcName = SelectInfo.ProcName;

            spi.GodsId = SelectInfo.GodsId;
            spi.GodsName = SelectInfo.GodsName;

            spi.InspId = SelectInfo.InspId;
            spi.InspName = SelectInfo.InspName;

            spi.LineId = SelectInfo.LineId;
            spi.LineName = SelectInfo.LineName;

            spi.strLotId = drs[0]["LOT_ID"].ToString();
            spi.strLotNo = drs[0]["LOT_NO"].ToString();

            spi.GoodsInspectId = SelectInfo.GoodsInspectId;

            for (int i = 0; i < drs.Length; i++)
            {
                strDataValue += drs[i]["INSP_DATA"].ToString() + "\t";
                strDataValue += Convert.ToDateTime(drs[i]["INSPECT_DT"]).ToString("yyyy-MM-dd HH:mm:ss");
                if (i < drs.Length - 1) strDataValue += "\r\n";
            }

            spi.wdate = Convert.ToDateTime(drs[0]["INSPECT_DT"]).ToString("yyyy-MM-dd HH:mm:ss");

            spi.ABNO_DETAILDATA = strDataValue;

            spi.Type = ucChartMain1.clickpoint.Name;

            spi.strIsDoosanItem = SelectInfo.IsDoosanItem;

            // 이상조치 창 띄우기
            popOutlierAction frm = new popOutlierAction();
            frm.setDataRow(spi);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
        }

        private void showSpecOutRegister(string strLotNo, string type, DataRow[] drs)
        {
            SpcPointInfo spi = new SpcPointInfo();
            string strDataValue = string.Empty;

            spi.HQ = SelectInfo.HQ;
            spi.HQ_Name = SelectInfo.HQ_Name;

            spi.HQUNIT = SelectInfo.HQUNIT;
            spi.HQUNIT_Name = SelectInfo.HQUNIT_Name;

            spi.FactId = SelectInfo.FactId;
            spi.FactName = SelectInfo.FactName;

            spi.ProcId = SelectInfo.ProcId;
            spi.ProcName = SelectInfo.ProcName;

            spi.GodsId = SelectInfo.GodsId;
            spi.GodsName = SelectInfo.GodsName;

            spi.InspId = SelectInfo.InspId;
            spi.InspName = SelectInfo.InspName;

            spi.LineId = SelectInfo.LineId;
            spi.LineName = SelectInfo.LineName;

            spi.strLotId = drs[0]["LOT_ID"].ToString();
            spi.strLotNo = drs[0]["LOT_NO"].ToString();

            spi.GoodsInspectId = SelectInfo.GoodsInspectId;

            for (int i = 0; i < drs.Length; i++)
            {
                strDataValue += drs[i]["INSP_DATA"].ToString() + "\t";
                strDataValue += Convert.ToDateTime(drs[i]["INSPECT_DT"]).ToString("yyyy-MM-dd HH:mm:ss");
                if (i < drs.Length - 1) strDataValue += "\r\n";
            }

            spi.wdate = Convert.ToDateTime(drs[0]["INSPECT_DT"]).ToString("yyyy-MM-dd HH:mm:ss");

            spi.ABNO_DETAILDATA = strDataValue;

            spi.Type = type;

            spi.strIsDoosanItem = SelectInfo.IsDoosanItem;

            spi.SpecLower = SelectInfo.SpecLower;
            spi.SpecMid = SelectInfo.SpecMid;
            spi.SpecUpper = SelectInfo.SpecUpper;

            popSpecOut frm = new popSpecOut();
            frm.setDataRow(spi);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
        }

        // 관리도 그리기
        private void drawControlChart(DataTable dtData, InspectionSelectInfo info)
        {
            int sampleSize = Int32.Parse(info.SampleSize);
            double dUsl = string.IsNullOrEmpty(info.SpecUpper) ? double.NaN : Double.Parse(info.SpecUpper);
            double dLsl = string.IsNullOrEmpty(info.SpecLower) ? double.NaN : Double.Parse(info.SpecLower);

            if (dUsl.Equals(double.NaN) && dLsl.Equals(double.NaN))
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("스펙정보가 입력되지 않았습니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dtSummary = ConrolChartManager.summaryData(dtData, "LOT_NO", "INSPECT_DT", "INSP_DATA", sampleSize, SpcSummaryMehtod.ssmSampleSize, SpcMissingMethod.ssmRemove);
            if (dtSummary == null || (!info.ChartCode.Equals("xrs") && dtSummary.Rows.Count == 0) || (info.ChartCode.Equals("xrs") && dtSummary.Rows.Count < 2))
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("해당 조건에 데이터가 충분히 존재하지 않습니다."), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ControlLine cl = new ControlLine();

            int k = 1;
            int mcnt = 0;
            string md = string.Empty;
            string old_md = string.Empty;
            int index = 0;

            //번호 LOT_ID->LOT_NO로 변경되어 아래 채번로직 필요없어짐
            //foreach (DataRow ddr in dtSummary.Rows)
            //{
            //    md = ddr["XLabel"].ToString();
            //
            //    if (string.IsNullOrEmpty(old_md))
            //    {
            //        old_md = md;
            //    }
            //
            //    mcnt++;
            //    if (old_md != md)
            //    {
            //        mcnt = 1;
            //    }
            //
            //    index = mcnt;
            //
            //    ddr["XLabel"] = md + "-" + index.ToString();
            //
            //    old_md = md;
            //    k++;
            //}

            #region 메인 관리도 설정
            ucChartMain1.ShowSigmaZone = chkShowZone.Checked; // Zone 보이기
            ucChartMain1.ShowSpecLine = chkShowSpec.Checked;  // 스펙선 보이기
            ucChartMain1.ShowXAxisLabel = true;                   // X축라벨 보이기
            ucChartMain1.ShowYAxisLabel = true;                    // Y축라벨 보이기
            ucChartMain1.CountOfXPoint = 0;                        // X축 데이터 수
            ucChartMain1.EnableXAxisZoomAndScroll = chkScaleY.Checked;          // X축 스크롤 여부
            ucChartMain1.EnableYAxisZoomAndScroll = chkScaleY.Checked;          // Y축 스크롤 여부

            ucChartMain1.ShowLegend = false;

            // 서브 관리도 설정
            ucChartSub1.ShowXAxisLabel = false;
            ucChartSub1.ShowYAxisLabel = true;
            ucChartSub1.CountOfXPoint = 0;
            ucChartSub1.EnableYAxisZoomAndScroll = chkScaleY.Checked;

            ucChartSub1.ShowLegend = false;

            initChartAbnormal();
            #endregion

            #region 관리용 규격 데이터테이블
            DataTable dtSpec = new DataTable();
            dtSpec.Columns.Add("SpecDate", typeof(DateTime));
            dtSpec.Columns.Add("Usl", typeof(double));
            dtSpec.Columns.Add("Lsl", typeof(double));

            DataRow drSpec = dtSpec.NewRow();
            drSpec["SpecDate"] = DateTime.Now.AddYears(-10);
            if (double.IsNaN(dUsl)) drSpec["Usl"] = DBNull.Value;
            else drSpec["Usl"] = Convert.ToDecimal(dUsl);

            if (double.IsNaN(dLsl))
                drSpec["Lsl"] = DBNull.Value;
            else
                drSpec["Lsl"] = Convert.ToDecimal(dLsl);

            dtSpec.Rows.Add(drSpec);

            #endregion

            #region 관리용 관리선 데이터테이블
            dtLine = new DataTable();

            SpcChart spcChart = new SpcChart();

            if (string.IsNullOrEmpty(info.ChartCode))
            {
                //if (sampleSize == 1) info.ChartCode = "xrs";
                //else info.ChartCode = "xbarr";
            }

            switch (info.ChartCode)
            {
                case "xbarr": spcChart = SpcChart.scXBarR; break;
                case "xbars": spcChart = SpcChart.scXbarS; break;
                case "xrs": spcChart = SpcChart.scXRs; break;
                case "xbarsnew": spcChart = SpcChart.scXBarsNew; break;
                case "xrsnew": spcChart = SpcChart.scXRsNew; break;
            }
            if (info.ForcedManageChartYn.Equals("Y"))
                dtLine = Query.Instance.GetInterpretControlLine(info);
            else
                dtLine = Query.Instance.GetControlLine(info);

            #endregion


            cl.calcuateControlLine(spcChart, dtSummary, info);

            ControlLine lastControlLine = ConrolChartManager.GetLastControlLine(dtSummary, dtLine, info);

            #region 관리도 그리기
            ucChartMain1.dtOrgData = dtSource;
            ucChartMain1.PositionOfDeciaml = 4;
            ucChartMain1.DrawChartMain(spcChart, lastControlLine.ChartKind, dtSummary, dtSpec, dtLine, cl, info);

            ucChartSub1.PositionOfDeciaml = 4;
            ucChartSub1.DrawChartMain(spcChart, lastControlLine.ChartKind, dtSummary, dtLine, cl, info);
            
            #endregion

            #region 마지막 관리선 선택

            #endregion

            #region 관리도 타입 표시 문구


            txtChart.Text = info.GetChartName(lastControlLine.ChartKind);
            if (info.ForcedManageChartYn.Equals("Y"))
            {
                // 통계량 계산하기
                this.calculateStatistics(dtData, info, dtSummary, cl, cl);
            }
            else
            {
                // 통계량 계산하기
                this.calculateStatistics(dtData, info, dtSummary, lastControlLine, cl);
            }

            #endregion
        }

        // 통계량 계산하기
        private void calculateStatistics(DataTable dtData, InspectionSelectInfo info, DataTable dtSummary, ControlLine cl, ControlLine clInterpreat)
        {
            ///////////////////////////////////////////////////////
            // 히스토그램 그리기
            double dUsl = string.IsNullOrEmpty(info.SpecUpper) ? double.NaN : Double.Parse(info.SpecUpper);
            double dLsl = string.IsNullOrEmpty(info.SpecLower) ? double.NaN : Double.Parse(info.SpecLower);
            double dMsl = (dUsl + dLsl) / 2;

            this.ucHistogram1.RotateChart = false;
            this.ucHistogram1.ShowSpecLine = true;
            this.ucHistogram1.ShowXAxisLabel = true;
            this.ucHistogram1.ShowYAxisLabel = true;
            this.ucHistogram1.ShowHistogram = true;
            this.ucHistogram1.ShowNormalDistribution = true;
            this.ucHistogram1.setData(dtData, "INSP_DATA", dUsl, dLsl);

            // 데이터 Row
            DataRow dr = null;

            ///////////////////////////////////////////////////////
            // 규격 테이블
            DataTable dtSpecData = new DataTable();
            dtSpecData.Columns.Add("Col1", typeof(string));
            dtSpecData.Columns.Add("Col2", typeof(string));
            dtSpecData.Columns.Add("Col3", typeof(string));
            dtSpecData.Columns.Add("Col4", typeof(string));
            dtSpecData.Columns.Add("Col5", typeof(string));
            dtSpecData.Columns.Add("Col6", typeof(string));

            dr = dtSpecData.NewRow();
            dr["Col1"] = "USL";
            dr["Col2"] = dUsl;
            dr["Col3"] = "UCL";
            dr["Col4"] = Math.Round(cl.MainUCL, DataInfo.DecimalPointControlLine).ToString();
            dr["Col5"] = "UCL";
            dr["Col6"] = Math.Round(cl.SubUCL, DataInfo.DecimalPointControlLine).ToString();
            dtSpecData.Rows.Add(dr);

            dr = dtSpecData.NewRow();
            dr["Col1"] = "SL";
            dr["Col2"] = dMsl;
            dr["Col3"] = "CL";
            dr["Col4"] = Math.Round(cl.MainCL, DataInfo.DecimalPointControlLine);
            dr["Col5"] = "CL";
            dr["Col6"] = Math.Round(cl.SubCL, DataInfo.DecimalPointControlLine);
            dtSpecData.Rows.Add(dr);

            dr = dtSpecData.NewRow();
            dr["Col1"] = "LSL";
            dr["Col2"] = dLsl;
            dr["Col3"] = "LCL";
            dr["Col4"] = Math.Round(cl.MainLCL, DataInfo.DecimalPointControlLine).ToString();
            dr["Col5"] = "LCL";
            dr["Col6"] = Math.Round(cl.SubLCL, DataInfo.DecimalPointControlLine).ToString();
            dtSpecData.Rows.Add(dr);

            this.gridSpec.DataSource = dtSpecData;

            ///////////////////////////////////////////////////////
            // 통계계산
            Solva.STAT.Basic.BasicStat bs = new Solva.STAT.Basic.BasicStat();
            bs.addData(dtData, "INSP_DATA");
            Solva.STAT.Basic.CapabilityStat cs = new Solva.STAT.Basic.CapabilityStat(dUsl, dLsl,
                Convert.ToDouble(bs.getAverage()), Convert.ToDouble(bs.getStandardDeviation()), clInterpreat.WithinStandardDeviation);

            this.txtPpk.Text = string.Format("{0} 등급({1})", DataInfo.getPpkGrade(cs.CPK), Math.Round(cs.CPK, DataInfo.DecimalPointCpPpk));
            this.txtPpk.BackColor = DataInfo.getPpkColor(cs.CPK);

            Dictionary<string, string> DicResult = Solva.STAT.Basic.NormalityTest.getAndersonDarlingValue(dtData, "INSP_DATA");

            ///////////////////////////////////////////////////////
            // 통계량 테이블1
            DataTable dtStatistics1 = new DataTable();
            dtStatistics1.Columns.Add("Col1", typeof(string));
            dtStatistics1.Columns.Add("Col2", typeof(string));

            dr = dtStatistics1.NewRow();
            dr["Col1"] = MultiLanguageInfo.Info.GetTranslatedWord("시료수 (n/N)");
            dr["Col2"] = string.Format("{0} / {1}", info.SampleSize, dtData.Rows.Count);
            dtStatistics1.Rows.Add(dr);

            dr = dtStatistics1.NewRow();
            dr["Col1"] = MultiLanguageInfo.Info.GetTranslatedWord("평균 (Center Line)");
            dr["Col2"] = string.Format("{0}", Math.Round(clInterpreat.MainCL, DataInfo.DecimalPointAvgStdVar));
            dtStatistics1.Rows.Add(dr);

            dr = dtStatistics1.NewRow();
            dr["Col1"] = MultiLanguageInfo.Info.GetTranslatedWord("표준편차(s) / 분산(V)");
            dr["Col2"] = string.Format("{0} / {1}", Math.Round(bs.getStandardDeviation(), DataInfo.DecimalPointAvgStdVar),
                Math.Round(bs.getVariation(), DataInfo.DecimalPointAvgStdVar));
            dtStatistics1.Rows.Add(dr);

            dr = dtStatistics1.NewRow();
            dr["Col1"] = MultiLanguageInfo.Info.GetTranslatedWord("정규성 테스트");
            dr["Col2"] = string.Format("{0} ({1})", DicResult["Result"], DicResult["PValue"]);
            dtStatistics1.Rows.Add(dr);

            dr = dtStatistics1.NewRow();
            dr["Col1"] = "Cp / Cpk";
            if (string.IsNullOrEmpty(info.SpecLower) || string.IsNullOrEmpty(info.SpecUpper))
                dr["Col2"] = string.Format("- / {1}", Math.Round(cs.CP, DataInfo.DecimalPointCpPpk), Math.Round(cs.CPK, DataInfo.DecimalPointCpPpk));
            else
                dr["Col2"] = string.Format("{0} / {1}", Math.Round(cs.CP, DataInfo.DecimalPointCpPpk), Math.Round(cs.CPK, DataInfo.DecimalPointCpPpk));
            dtStatistics1.Rows.Add(dr);

            //dr = dtStatistics1.NewRow();
            //dr["Col1"] = "Pp / Ppk";
            //dr["Col1"] = "Pp / Ppk";
            //if (string.IsNullOrEmpty(info.SpecLower) || string.IsNullOrEmpty(info.SpecUpper))
            //    dr["Col2"] = string.Format("- / {1}", Math.Round(cs.Pp, DataInfo.DecimalPointCpPpk), Math.Round(cs.PPK, DataInfo.DecimalPointCpPpk));
            //else
            //    dr["Col2"] = string.Format("{0} / {1}", Math.Round(cs.Pp, DataInfo.DecimalPointCpPpk), Math.Round(cs.PPK, DataInfo.DecimalPointCpPpk));
            //dtStatistics1.Rows.Add(dr);

            this.gridStat1.DataSource = dtStatistics1;

            ///////////////////////////////////////////////////////
            // 통계량 테이블2
            DataTable dtStatistics2 = new DataTable();
            dtStatistics2.Columns.Add("Col1", typeof(string));
            dtStatistics2.Columns.Add("Col2", typeof(string));
            dtStatistics2.Columns.Add("Col3", typeof(string));

            dr = dtStatistics2.NewRow();
            dr["Col1"] = MultiLanguageInfo.Info.GetTranslatedWord("단기공정 (Short Term)");
            dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("군내표준편차");
            dr["Col3"] = string.Format("{0}", Math.Round(clInterpreat.WithinStandardDeviation, DataInfo.DecimalPointAvgStdVar));
            dtStatistics2.Rows.Add(dr);

            dr = dtStatistics2.NewRow();
            dr["Col1"] = MultiLanguageInfo.Info.GetTranslatedWord("단기공정 (Short Term)");
            dr["Col2"] = "K";
            dr["Col3"] = string.Format("{0}", Math.Round(cs.K, DataInfo.DecimalPointEtcStat));
            dtStatistics2.Rows.Add(dr);

            dr = dtStatistics2.NewRow();
            dr["Col1"] = MultiLanguageInfo.Info.GetTranslatedWord("단기공정 (Short Term)");
            dr["Col2"] = "Zst";
            dr["Col3"] = string.Format("{0}", Math.Round(cs.CPK * 3, DataInfo.DecimalPointEtcStat));
            dtStatistics2.Rows.Add(dr);

            dr = dtStatistics2.NewRow();
            dr["Col1"] = MultiLanguageInfo.Info.GetTranslatedWord("장기공정 (Long Term)");
            dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("전체표준편차");
            dr["Col3"] = string.Format("{0}", Math.Round(bs.getStandardDeviation(), DataInfo.DecimalPointAvgStdVar));
            dtStatistics2.Rows.Add(dr);

            dr = dtStatistics2.NewRow();
            dr["Col1"] = MultiLanguageInfo.Info.GetTranslatedWord("장기공정 (Long Term)");
            dr["Col2"] = "Zlt";
            dr["Col3"] = string.Format("{0}", Math.Round(cs.PPK * 3, DataInfo.DecimalPointEtcStat));
            dtStatistics2.Rows.Add(dr);

            dr = dtStatistics2.NewRow();
            dr["Col1"] = "";
            dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("추정불량율(상한,ppm)");
            dr["Col3"] = string.Format("{0}/{1}", Math.Round(cs.PUPPM, DataInfo.DecimalPointEtcStat), Math.Round(cs.T_PUPPM, DataInfo.DecimalPointEtcStat));
            dtStatistics2.Rows.Add(dr);

            dr = dtStatistics2.NewRow();
            dr["Col1"] = "";
            dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("추정불량율(하한,ppm)");
            dr["Col3"] = string.Format("{0}/{1}", Math.Round(cs.PLPPM, DataInfo.DecimalPointEtcStat), Math.Round(cs.T_PTPPM, DataInfo.DecimalPointEtcStat));
            dtStatistics2.Rows.Add(dr);

            dr = dtStatistics2.NewRow();
            dr["Col1"] = "";
            dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("추정불량율(전체,ppm)");
            dr["Col3"] = string.Format("{0}/{1}", Math.Round(cs.PTPPM, DataInfo.DecimalPointEtcStat), Math.Round(cs.T_PTPPM, DataInfo.DecimalPointEtcStat));
            dtStatistics2.Rows.Add(dr);

            this.gridStat2.DataSource = dtStatistics2;
        }

        // 엑셀다운로드
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.gridView1, this.Text);
        }

        #endregion
        // 이상점 Rule 보기
        private void btnShowRule_Click(object sender, EventArgs e)
        {
            popOutlierGuide pop = new popOutlierGuide();
            pop.StartPosition = FormStartPosition.CenterParent;
            pop.ShowDialog();
        }

        // Ppk 등급보기
        private void btnShowGrade_Click(object sender, EventArgs e)
        {
            popPpkGradeGuide pop = new popPpkGradeGuide();
            pop.StartPosition = FormStartPosition.CenterParent;
            pop.ShowDialog();
        }

        // 이상점 선택버튼 변경
        private void ccbOutlier_EditValueChanged(object sender, EventArgs e)
        {
            if (this.bOutlierCheck)
            {
                initChartAbnormal();
            }   // end of if
        }

        private void initChartAbnormal()
        {
            string[] outLier = this.ccbOutlier.Text.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);

            this.ucChartMain1.ShowTrendRule1 = false;
            this.ucChartMain1.ShowTrendRule2 = false;
            this.ucChartMain1.ShowTrendRule3 = false;
            this.ucChartMain1.ShowTrendRule4 = false;
            this.ucChartMain1.ShowTrendRule5 = false;
            this.ucChartMain1.ShowTrendRule6 = false;
            this.ucChartMain1.ShowTrendRule7 = false;
            this.ucChartMain1.ShowTrendRule8 = false;

            this.ucChartSub1.ShowTrendRule1 = false;
            this.ucChartSub1.ShowTrendRule2 = false;
            this.ucChartSub1.ShowTrendRule3 = false;
            this.ucChartSub1.ShowTrendRule4 = false;
            this.ucChartSub1.ShowTrendRule5 = false;
            this.ucChartSub1.ShowTrendRule6 = false;
            this.ucChartSub1.ShowTrendRule7 = false;
            this.ucChartSub1.ShowTrendRule8 = false;

            foreach (string value in outLier)
            {
                switch (value.Trim())
                {
                    case "1":
                        this.ucChartMain1.ShowTrendRule1 = true;
                        this.ucChartSub1.ShowTrendRule1 = true;
                        break;
                    case "2":
                        this.ucChartMain1.ShowTrendRule2 = true;
                        this.ucChartSub1.ShowTrendRule2 = true;
                        break;
                    case "3":
                        this.ucChartMain1.ShowTrendRule3 = true;
                        this.ucChartSub1.ShowTrendRule3 = true;
                        break;
                    case "4":
                        this.ucChartMain1.ShowTrendRule4 = true;
                        this.ucChartSub1.ShowTrendRule4 = true;
                        break;
                    case "5":
                        this.ucChartMain1.ShowTrendRule5 = true;
                        this.ucChartSub1.ShowTrendRule5 = true;
                        break;
                    case "6":
                        this.ucChartMain1.ShowTrendRule6 = true;
                        this.ucChartSub1.ShowTrendRule6 = true;
                        break;
                    case "7":
                        this.ucChartMain1.ShowTrendRule7 = true;
                        this.ucChartSub1.ShowTrendRule7 = true;
                        break;
                    case "8":
                        this.ucChartMain1.ShowTrendRule8 = true;
                        this.ucChartSub1.ShowTrendRule8 = true;
                        break;
                }

            }   // end of foreach
        }

        // SPEC 표시
        private void chkShowSpec_CheckedChanged(object sender, EventArgs e)
        {
            this.ucChartMain1.ShowSpecLine = this.chkShowSpec.Checked;
        }

        // 관리도 Zone 표시
        private void chkShowZone_CheckedChanged(object sender, EventArgs e)
        {
            this.ucChartMain1.ShowSigmaZone = this.chkShowZone.Checked;
        }

        // 스케일 조정
        private void chkScaleX_CheckedChanged(object sender, EventArgs e)
        {
            this.ucChartMain1.EnableXAxisZoomAndScroll = this.chkScaleX.Checked;
            this.ucChartSub1.EnableXAxisZoomAndScroll = this.chkScaleX.Checked;
        }

        private void chkScaleY_CheckedChanged(object sender, EventArgs e)
        {
            this.ucChartMain1.EnableYAxisZoomAndScroll = this.chkScaleY.Checked;
            this.ucChartSub1.EnableYAxisZoomAndScroll = this.chkScaleY.Checked;
        }

        private void bandedGridView2_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            //2020-06-19 김성남 부장님 지시
            // 계량형 관리 통계량 CPK 값에 따라 셀 색 변경
            GridView view = sender as GridView;
            if (view == null)
                return;

            if (e.RowHandle != view.FocusedRowHandle)
            {
                string strSubTitle = view.GetRowCellDisplayText(e.RowHandle, view.Columns["Col1"]);
                if ((strSubTitle == "Cp / Cpk"
                    || strSubTitle == "Pp / Ppk")
                    && e.Column.FieldName == "Col2")
                {
                    e.Appearance.BackColor = txtPpk.BackColor;
                }
            }
        }

    }   // end of class

}   // end of namespace
