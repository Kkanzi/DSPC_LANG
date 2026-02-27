using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Customer.Framework.Data;
using DevExpress.XtraCharts;

namespace Customer.SPC.Business
{
    // 공정능력 추이현황 차트
    public partial class popTrendsPpk : BaseFormPop
    {
        DataRow drTrends = null;

        // 생성자
        public popTrendsPpk(DataRow dr)
        {
            InitializeComponent();
            this.drTrends = dr;

            this.Text = MultiLanguageInfo.Info.GetTranslatedWord("[ 공정능력 추이현황 ]");
        }

        // 폼로드
        private void popTrendsPpk_Load(object sender, EventArgs e)
        {
            this.drawChart();
        }

        private void drawChart()
        {
            this.chartTrends.Series.Clear();

            DevExpress.XtraCharts.Series trends = new DevExpress.XtraCharts.Series("Trends", DevExpress.XtraCharts.ViewType.Line);
            trends.ArgumentScaleType = DevExpress.XtraCharts.ScaleType.Qualitative;

            var view = (DevExpress.XtraCharts.LineSeriesView)trends.View;

            view.MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;
            view.LineMarkerOptions.Kind = DevExpress.XtraCharts.MarkerKind.Circle;
            view.LineMarkerOptions.Size = 5;

            view.Color = Color.Black;

            trends.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

            // 포인트
            for (int i = 1; i <= 12; i++)
            {
                string colName = "MONTH" + i.ToString();
                string colValue = drTrends[colName].ToString();

                if (string.IsNullOrEmpty(colValue))
                {
                    trends.Points.Add(new DevExpress.XtraCharts.SeriesPoint(i.ToString() + MultiLanguageInfo.Info.GetTranslatedWord("월")));
                }
                else
                {
                    trends.Points.Add(new DevExpress.XtraCharts.SeriesPoint(i.ToString() + MultiLanguageInfo.Info.GetTranslatedWord("월"), Convert.ToDouble(colValue)));
                }
            }
            this.chartTrends.Series.Add(trends);

            // 타이틀
            DevExpress.XtraCharts.ChartTitle chartTitle1 = new DevExpress.XtraCharts.ChartTitle();
            chartTitle1.Font = new System.Drawing.Font("맑은 고딕", 10, FontStyle.Bold);
            chartTitle1.Text = string.Format("{0} [ {1} ]", drTrends["FACT_NAME"].ToString(), drTrends["PROC_NAME"].ToString());

            DevExpress.XtraCharts.ChartTitle chartTitle2 = new DevExpress.XtraCharts.ChartTitle();
            chartTitle2.Font = new System.Drawing.Font("맑은 고딕", 10, FontStyle.Bold);
            chartTitle2.Text = string.Format("{0}, {1}", drTrends["GODS_NAME"].ToString(), drTrends["INSP_NAME"].ToString());

            this.chartTrends.Titles.Add(chartTitle1);
            this.chartTrends.Titles.Add(chartTitle2);

            // 연 평균 라인
            DevExpress.XtraCharts.ConstantLine yearAverage = new DevExpress.XtraCharts.ConstantLine();
            yearAverage.Name = MultiLanguageInfo.Info.GetTranslatedWord("연 평균 : ") + drTrends["AVERAGE"].ToString();
            yearAverage.AxisValue = Convert.ToDouble(drTrends["AVERAGE"].ToString());
            yearAverage.Color = Color.LightBlue;
            yearAverage.LineStyle.Thickness = 2;
            yearAverage.LineStyle.DashStyle = DevExpress.XtraCharts.DashStyle.Dash;
            yearAverage.Title.Alignment = ConstantLineTitleAlignment.Far;

            ((XYDiagram)chartTrends.Diagram).AxisY.ConstantLines.Clear();
            ((XYDiagram)chartTrends.Diagram).AxisY.ConstantLines.Add(yearAverage);

        }

        #region 차트 저장

        // 클립보드에 차트 복사
        private void copyChartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Solva.Framework.Comm.ChartSave.saveToClipBoard(this.chartTrends);
        }

        // 파일로 차트 저장
        private void saveChartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "image files (*.png)|*.png";
            sfd.RestoreDirectory = true;

            if (sfd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Solva.Framework.Comm.ChartSave.saveToFile(this.chartTrends, sfd.FileName);
            }
        }

        #endregion

        // 닫기버튼
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }        

    }   // end of class

}   // end of namespace
