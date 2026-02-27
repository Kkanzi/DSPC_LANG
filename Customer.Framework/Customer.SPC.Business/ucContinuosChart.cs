using System;
using System.Data;
using System.Windows.Forms;
using Customer.Framework.Data;
using Solva.Framework.Comm;
using Solva.Framework.Data;
using System.Collections.Generic;
using Solva.SPC.ControlChart;
using Solva.Framework.DB;

namespace Customer.SPC.Business
{
    // 정량형 관리도 유져컨트롤
    public partial class ucContinuosChart : UserControl
    {
        // 생성자
        public ucContinuosChart()
        {
            InitializeComponent();
        }

        // 데이터 설정
        public void setData(InspectionSelectInfo pInfo, MsSqlHelper pDbHelper)
        {
            // 항목명 설정
            this.lblInsp.Text = pInfo.InspName;

            // 데이터 쿼리
            DataTable dtData = Query.Instance.GetInspectData(pInfo);

            // 데이터가 있는 경우만 처리
            if (dtData != null && dtData.Rows.Count > 0)
            {
                int sampleSize = Int32.Parse(pInfo.SampleSize);
                double dUsl = string.IsNullOrEmpty(pInfo.SpecUpper) ? double.NaN : Double.Parse(pInfo.SpecUpper);
                double dLsl = string.IsNullOrEmpty(pInfo.SpecLower) ? double.NaN : Double.Parse(pInfo.SpecLower);
                double dMsl = (dUsl + dLsl) / 2;

                DataTable dtSummary = ConrolChartManager.summaryData(dtData, "LOT_NO", "INSPECT_DT", "INSP_DATA", sampleSize, SpcSummaryMehtod.ssmSampleSize, SpcMissingMethod.ssmRemove);
                ControlLine cl = new ControlLine();

                #region 메인 관리도 설정
                ucChartMain1.ShowSigmaZone = false;                    // Zone 보이기
                ucChartMain1.ShowSpecLine = true;                      // 스펙선 보이기
                ucChartMain1.ShowXAxisLabel = false;                   // X축라벨 보이기
                ucChartMain1.ShowYAxisLabel = false;                   // Y축라벨 보이기
                ucChartMain1.CountOfXPoint = 0;                        // X축 데이터 수
                ucChartMain1.EnableYAxisZoomAndScroll = false;         // Y축 스크롤 여부
                ucChartMain1.ShowTrendRule1 = true;                    // Rule1 보이기
                ucChartMain1.ShowTrendRule2 = false;                   // Rule2 보이기
                ucChartMain1.ShowTrendRule3 = false;                   // Rule3 보이기
                ucChartMain1.ShowTrendRule4 = false;                   // Rule4 보이기
                ucChartMain1.ShowTrendRule5 = false;                   // Rule5 보이기
                ucChartMain1.ShowTrendRule6 = false;                   // Rule6 보이기
                ucChartMain1.ShowTrendRule7 = false;                   // Rule7 보이기
                ucChartMain1.ShowTrendRule8 = false;                   // Rule8 보이기
                ucChartMain1.ShowLegend = false;

                // 서브 관리도 설정
                ucChartSub1.ShowXAxisLabel = false;
                ucChartSub1.ShowYAxisLabel = false;
                ucChartSub1.CountOfXPoint = 0;
                ucChartSub1.EnableYAxisZoomAndScroll = false;
                ucChartSub1.ShowTrendRule1 = true;                    // Rule1 보이기
                ucChartSub1.ShowTrendRule2 = false;                   // Rule2 보이기
                ucChartSub1.ShowTrendRule3 = false;                   // Rule3 보이기
                ucChartSub1.ShowTrendRule4 = false;                   // Rule4 보이기
                ucChartSub1.ShowTrendRule5 = false;                   // Rule5 보이기
                ucChartSub1.ShowTrendRule6 = false;                   // Rule6 보이기
                ucChartSub1.ShowTrendRule7 = false;                   // Rule7 보이기
                ucChartSub1.ShowTrendRule8 = false;                   // Rule8 보이기
                ucChartSub1.ShowLegend = false;
                #endregion

                #region 관리용 규격 데이터테이블
                DataTable dtSpec = new DataTable();
                dtSpec.Columns.Add("SpecDate", typeof(DateTime));
                dtSpec.Columns.Add("Usl", typeof(Decimal));
                dtSpec.Columns.Add("Lsl", typeof(Decimal));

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
                DataTable dtLine = new DataTable();

                SpcChart spcChart = new SpcChart();

                if (string.IsNullOrEmpty(pInfo.ChartCode))
                {
                    if (sampleSize == 1) pInfo.ChartCode = "xrs";
                    else pInfo.ChartCode = "xbarr";
                }

                switch (pInfo.ChartCode)
                {
                    case "xbarr": spcChart = SpcChart.scXBarR; break;
                    case "xbars": spcChart = SpcChart.scXbarS; break;
                    case "xrs": spcChart = SpcChart.scXRs; break;
                }

                dtLine = Query.Instance.GetControlLine(pInfo);
                #endregion

                cl.calcuateControlLine(spcChart, dtSummary, pInfo);

                ControlLine lastControlLine = ConrolChartManager.GetLastControlLine(dtSummary, dtLine, pInfo);

                #region 관리도 그리기
                ucChartMain1.dtOrgData = dtData;
                ucChartMain1.DrawChartMain(spcChart, lastControlLine.ChartKind, dtSummary, dtSpec, dtLine, cl, pInfo);
                ucChartSub1.DrawChartMain(spcChart, lastControlLine.ChartKind, dtSummary, dtLine, cl, pInfo);
                #endregion

                // 히스토그램
                this.ucHistogram1.RotateChart = false;
                this.ucHistogram1.ShowSpecLine = true;
                this.ucHistogram1.ShowXAxisLabel = true;
                this.ucHistogram1.ShowYAxisLabel = false;
                this.ucHistogram1.ShowHistogram = true;
                this.ucHistogram1.ShowNormalDistribution = true;
                this.ucHistogram1.setData(dtData, "INSP_DATA", dUsl, dLsl);

                // 통계계산
                Solva.STAT.Basic.BasicStat bs = new Solva.STAT.Basic.BasicStat();
                bs.addData(dtData, "INSP_DATA");
                Solva.STAT.Basic.CapabilityStat cs = new Solva.STAT.Basic.CapabilityStat(dUsl, dLsl,
                    Convert.ToDouble(bs.getAverage()), Convert.ToDouble(bs.getStandardDeviation()), lastControlLine.WithinStandardDeviation);

                this.txtPpk.Text = string.Format("{0}", Math.Round(cs.PPK, 2));
                this.txtGrade.Text = string.Format("{0} 등급", DataInfo.getPpkGrade(cs.PPK));
                this.txtGrade.BackColor = DataInfo.getPpkColor(cs.PPK);

                lblTitle1.Text = pInfo.GetChartName(lastControlLine.ChartKind);
            }
            else
            {
                lblTitle1.Text = pInfo.GetChartName(ChartKind.none);
            }
        }


    }   // end of class

}   // end of namespace
