using System;
using System.Data;
using Customer.Framework.Data;
using Solva.Framework.Comm;
using Solva.Framework.Data;
using System.Collections.Generic;
using Solva.SPC.ControlChart;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Customer.SPC.Business
{
    // 계량형 관리도
    public partial class SPC003050 : BaseForm
    {
        // 관리항목 선택팝업
        popInspectionSelect pop = new popInspectionSelect();

        InspectionSelectInfo SelectInfo = new InspectionSelectInfo();
        DataTable dtSource = new DataTable();
        DataTable dtSummary = new DataTable();
        DataTable dtLine = new DataTable();
        DataTable dtSpecHitory = new DataTable();

        // 이상점 변동사항 체크 시점
        bool bOutlierCheck = false;

        // 생성자
        public SPC003050()
        {
            InitializeComponent();
        }

        // 폼로드
        private void SPC003050_Load(object sender, EventArgs e)
        {
            // DB Helper연결
            pop.DbHelper = this.DbHelper;

            // 화면 초기설정
            this.initControls();
        }

        private void cboRevision_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                GridLookUpEdit grid = sender as GridLookUpEdit;
                DataRowView drv = grid.Properties.View.GetFocusedRow() as DataRowView;

                if (drv != null)
                {
                    //InspectionSelectInfo info = new InspectionSelectInfo();
                    //info.Copy(SelectInfo);
                    InspectionSelectInfo info = SelectInfo.JsonClone();

                    info.SpecLower = drv["SPEC_LOWER"].ToString();
                    info.SpecUpper = drv["SPEC_UPPER"].ToString();

                    this.drawControlChart(dtSource, info);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 화면 초기설정
        private void initControls()
        {
            // 탭컨트롤 naming
            this.xtraTabPage1.Text = "관리도";
            this.xtraTabPage3.Text = "데이터";

            // 이상점 콤보박스 설정
            string[] itemValues = new string[] { "1", "2", "3", "4", "5", "6", "7", "8" };
            foreach (string value in itemValues)
            {
                bool bChecked = true;
                bChecked = (value == "1" )? true : false;

                this.ccbOutlier.Properties.Items.Add(value, bChecked);
            }

            ccbOutlier.EditValue = "1, 2, 3";

            // 이 시점 이후로 이상점 변경 체크
            this.bOutlierCheck = true;
        }

        private void LoadSpecHistory(InspectionSelectInfo info)
        {
            dtSpecHitory = Query.Instance.GetSpecHistory(info);
            cboRevision.Properties.DataSource = dtSpecHitory;
            cboRevision.Properties.ValueMember = "REVISION";
            cboRevision.Properties.DisplayMember = "REVISION";

            DataRow[] drs = dtSpecHitory.Select(string.Format(@"ControlLineDate >= '{0}' AND ControlLineDate < '{1}'", info.DateFrom, info.DateTo));
            if (drs != null && drs.Length > 0)
            {
                MessageBox.Show(string.Format(@"'{0}~{1} 기간내 스펙 변경 이력이 있습니다.", info.DateFrom, info.DateTo), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #region 툴바 버튼

        // 조회
        public override void doQuery()
        {
            // 정량인 항목만 보이도록
            pop.QuaType = QuaType.qtT;

            // 싱글 선택
            this.pop.MultiSelect = false;

            if (pop.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                // 선택항목 정보
                InspectionSelectInfo info = this.pop.selectedItems[0];

                SelectInfo = info;

                this.txtFact.Text = info.FactName;      // 공장명
                this.txtLine.Text = info.LineName;
                this.txtProc.Text = info.ProcName;      // 공정명
                this.txtChart.Text = Query.Instance.GetCodeText("charttype", info.ChartCode);   // 관리도 종류
                this.txtGodsId.Text = info.GodsId;      // 품번
                this.txtGodsName.Text = info.GodsName;  // 품명
                this.txtLSL.Text = info.SpecLower;      // 규격 하한
                this.txtUSL.Text = info.SpecUpper;      // 규격 상한
                this.txtInspName.Text = info.InspName;  // 항목
                
                DataTable dtData = Query.Instance.GetInspectData(info);
                dtSource = dtData.Copy();

                // 데이터가 있는 경우만 처리
                if (dtData != null && dtData.Rows.Count > 0)
                {
                    LoadSpecHistory(info);

                    // 데이터탭
                    this.gridData.DataSource = dtData;

                    gridView1.Columns["LOT_ID"].SortIndex = 0;
                    gridView1.Columns["LOT_ID"].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;

                    //gridView1.Columns["SEQ"].SortIndex = 1;
                    //gridView1.Columns["SEQ"].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;

                    // 관리도탭
                    this.drawControlChart(dtData, info);
                }
                else
                {
                    MessageBox.Show("데이터가 존재하지 않습니다.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // 관리도 그리기
        private void drawControlChart(DataTable dtData, InspectionSelectInfo info)
        {
            int sampleSize = Int32.Parse(info.SampleSize);
            double dUsl = string.IsNullOrEmpty(info.SpecUpper) ? double.NaN : Double.Parse(info.SpecUpper);
            double dLsl = string.IsNullOrEmpty(info.SpecLower) ? double.NaN : Double.Parse(info.SpecLower);

            if(dUsl.Equals(double.NaN) && dLsl.Equals(double.NaN))
            {
                MessageBox.Show("스펙정보가 입력되지 않았습니다.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dtSummary = ConrolChartManager.summaryData(dtData, "LOT_NO", "INSPECT_DT", "INSP_DATA", sampleSize, SpcSummaryMehtod.ssmSampleSize, SpcMissingMethod.ssmRemove);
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
            ucChartMain1.ShowTrendRule1 = false;                    // Rule1 보이기
            ucChartMain1.ShowTrendRule2 = false;                   // Rule2 보이기
            ucChartMain1.ShowTrendRule3 = false;                   // Rule3 보이기
            ucChartMain1.ShowTrendRule4 = false;                   // Rule4 보이기
            ucChartMain1.ShowTrendRule5 = false;                   // Rule5 보이기
            ucChartMain1.ShowTrendRule6 = false;                   // Rule6 보이기
            ucChartMain1.ShowTrendRule7 = false;                   // Rule7 보이기
            ucChartMain1.ShowTrendRule8 = false;                   // Rule8 보이기
            ucChartMain1.ShowLegend = false;

 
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

            //switch (info.ChartCode)
            //{
            //    case "trend": spcChart = SpcChart.; break;
            //    case "xbars": spcChart = SpcChart.scXbarS; break;
            //    case "xrs": spcChart = SpcChart.scXRs; break;
            //    case "xbarsnew": spcChart = SpcChart.scXBarsNew; break;
            //    case "xrsnew": spcChart = SpcChart.scXRsNew; break;
            //}
            if (info.ForcedManageChartYn.Equals("Y"))
                dtLine = Query.Instance.GetInterpretControlLine(info);
            else
                dtLine = Query.Instance.GetControlLine(info);
            #endregion

            #region 관리도 그리기
            ucChartMain1.DrawChartMain(spcChart, ChartKind.chartInterpret, dtSummary, dtSpec, dtData);
            ucChartMain1.PositionOfDeciaml = DataInfo.DecimalPointEtcStat;
            #endregion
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
            pop.ShowDialog();
        }

        // Ppk 등급보기
        private void btnShowGrade_Click(object sender, EventArgs e)
        {
            popPpkGradeGuide pop = new popPpkGradeGuide();
            pop.ShowDialog();
        }

        // 이상점 선택버튼 변경
        private void ccbOutlier_EditValueChanged(object sender, EventArgs e)
        {
            if (this.bOutlierCheck)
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

                foreach (string value in outLier)
                {
                    switch (value.Trim())
                    {
                        case "1":
                            this.ucChartMain1.ShowTrendRule1 = true;
                            break;
                        case "2":
                            this.ucChartMain1.ShowTrendRule2 = true;
                            break;
                        case "3":
                            this.ucChartMain1.ShowTrendRule3 = true;
                            break;
                        case "4":
                            this.ucChartMain1.ShowTrendRule4 = true;
                            break;
                        case "5":
                            this.ucChartMain1.ShowTrendRule5 = true;
                            break;
                        case "6":
                            this.ucChartMain1.ShowTrendRule6 = true;
                            break;
                        case "7":
                            this.ucChartMain1.ShowTrendRule7 = true;
                            break;
                        case "8":
                            this.ucChartMain1.ShowTrendRule8 = true;
                            break;
                    }

                }   // end of foreach
            }   // end of if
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
            //this.ucChartSub1.EnableXAxisZoomAndScroll = this.chkScaleX.Checked;
        }

        private void chkScaleY_CheckedChanged(object sender, EventArgs e)
        {
            this.ucChartMain1.EnableYAxisZoomAndScroll = this.chkScaleY.Checked;
            //this.ucChartSub1.EnableYAxisZoomAndScroll = this.chkScaleY.Checked;
        }
    }   // end of class

}   // end of namespace
