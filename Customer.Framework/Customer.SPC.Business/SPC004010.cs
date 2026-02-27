using System;
using System.Data;
using Solva.Framework.Comm;
using Solva.Framework.Data;

namespace Customer.SPC.Business
{
    // 상관회귀분석
    public partial class SPC004010 : BaseForm
    {
        // 생성자
        public SPC004010()
        {
            InitializeComponent();
        }

        // 조회
        public override void doQuery()
        {
            // 실제 업체데이터와 되기 전, 랜덤 데이터를 생성하여 분석을 진행한다.
            DataTable dtData = new DataTable();
            dtData.Columns.Add("No", typeof(int));
            dtData.Columns.Add("X", typeof(double));
            dtData.Columns.Add("Y", typeof(double));

            Random r = new Random();
            for (int i = 0; i < 30; i++)
            {
                DataRow dr = dtData.NewRow();
                dr["No"] = i + 1;
                dr["X"] = r.NextDouble() * 10;
                dr["Y"] = 5 + r.NextDouble() * 5;

                dtData.Rows.Add(dr);
            }

            this.drawSactterChart(dtData, "X", "Y");
        }

        // 데이터 저장
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewData, this.Text);
        }

        // 관리도 그리기 및 분석
        private void drawSactterChart(DataTable dtData, string xColumn, string yColumn)
        {
            ///////////////////////////////////////////////////////////
            // 데이터 출력
            this.gridData.DataSource = dtData;

            ///////////////////////////////////////////////////////////
            // Y축 데이터 히스토그램
            ucHistoY.setData(dtData, "Y", double.NaN, double.NaN);
            ucHistoY.ChartTitle = "Y 인자";

            ///////////////////////////////////////////////////////////
            // Y축 데이터 히스토그램
            ucHistoX.setData(dtData, "X", double.NaN, double.NaN);
            ucHistoX.ChartTitle = "X 인자";

            ///////////////////////////////////////////////////////////
            // 산점도
            ucScatterChart1.setData(dtData, "X", "Y");
            ucScatterChart1.ShowRegressionLine = true;
            ucScatterChart1.ShowCurvLine = false;
            ucScatterChart1.ChartTitle = string.Format("{0}, {1} 간의 산점도", xColumn, yColumn);

            ///////////////////////////////////////////////////////////
            // 해석
            double rValue = ucScatterChart1.AnalysisCorrelation.RValue;
            double absValue = Math.Abs(rValue);
            this.txtRValue.Text = Math.Round(rValue, 3).ToString();

            string strDesc = "두 변수 {0}과(와) {1} 사이의 연관성이 {2}";
            if (absValue >= 0.7)
            {
                strDesc = string.Format(strDesc, xColumn, yColumn, "매우 강합니다.");
            }
            else if (absValue >= 0.3)
            {
                strDesc = string.Format(strDesc, xColumn, yColumn, "어느정도 있습니다.");
            }
            else
            {
                strDesc = string.Format(strDesc, xColumn, yColumn, "거의 없습니다.");
            }
            this.txtDesc.Text = strDesc;

            ///////////////////////////////////////////////////////////
            // 회귀직선
            string strX = Math.Round(ucScatterChart1.AnalysisRegression1.CoefficientOfX, 3).ToString();
            string strInter = Math.Round(ucScatterChart1.AnalysisRegression1.Intercept, 3).ToString();
            this.lblFormular.Text = string.Format("y = {0} x + {1}", strX, strInter);
        }

        // 회귀직선 그리기
        private void chkDrawLine_CheckedChanged(object sender, EventArgs e)
        {
            ucScatterChart1.ShowRegressionLine = this.chkDrawLine.Checked;
        }

    }   // end of class

}   // end of namespace
