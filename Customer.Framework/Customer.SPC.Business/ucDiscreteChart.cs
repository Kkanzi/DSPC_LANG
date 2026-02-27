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
    // 정성형 관리도 유져컨트롤
    public partial class ucDiscreteChart : UserControl
    {
        // 생성자
        public ucDiscreteChart()
        {
            InitializeComponent();
        }

        // 데이터 설정
        public void setData(InspectionSelectInfo pInfo, MsSqlHelper pDbHelper)
        {
            lblTitle1.Text = pInfo.GetChartName(ChartKind.none);

            // 항목명 설정
            this.lblInsp.Text = pInfo.InspName;

            // P차트 지원
            if (pInfo.ChartCode != "p") return;

            // 데이터 쿼리
            DataTable dtData = Query.Instance.GetInspectDisceteData(pInfo);

            // 데이터가 있는 경우만 처리
            if (dtData != null && dtData.Rows.Count > 0)
            {
                // P관리도 그리기
                this.ucChartAttributes1.ShowXAxisLabel = false;
                this.ucChartAttributes1.ShowYAxisLabel = false;
                this.ucChartAttributes1.PositionOfDeciaml = 4;
                this.ucChartAttributes1.EnableYAxisZoomAndScroll = false;
                this.ucChartAttributes1.ShowTrendRule1 = true;
                this.ucChartAttributes1.ShowTrendRule2 = false;
                this.ucChartAttributes1.ShowTrendRule3 = false;
                this.ucChartAttributes1.ShowTrendRule4 = false;
                this.ucChartAttributes1.setDataForPChart(dtData, "LOT_ID", "PRODUCT_CNT", "BAD_CNT");

                // 통계량 계산하기
                double dPbar = this.ucChartAttributes1.getPbar(dtData, "PRODUCT_CNT", "BAD_CNT");
                double dTotalCount = Convert.ToDouble(dtData.Compute("Sum(PRODUCT_CNT)", ""));
                double dBadCount = Convert.ToDouble(dtData.Compute("Sum(BAD_CNT)", ""));
                double dTemp = double.NaN;

                dTemp = (-Solva.STAT.Basic.NormalDistributionLib.NormInv(dBadCount / dTotalCount) - 0.5) / 3;
                this.txtPpk.Text = string.Format("{0}", Math.Round(dTemp, DataInfo.DecimalPointCpPpk));
                this.txtGrade.Text = string.Format("{0} 등급", DataInfo.getPpkGrade(dTemp));
                this.txtGrade.BackColor = DataInfo.getPpkColor(dTemp);
            }
        }
            
    }   // end of class

}   // end of namespace
