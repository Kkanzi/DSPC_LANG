using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using Solva.STAT.Basic;

namespace Solva.SPC.Graph
{
    // 트렌드 차트 (월별추이도 + 평균)
    public partial class ucTrendChart : UserControl
    {
        // 데브차트
        public ChartControl DevChart
        {
            get { return this.chartTrend; }
        }

        // 소수점 위치
        private int positionOfDeciaml = 2;
        public int PositionOfDeciaml
        {
            get { return positionOfDeciaml; }
            set { positionOfDeciaml = value; }
        }

        // 라벨 보이기 여부
        private bool showLabel = true;
        public bool ShowLabel
        {
            get { return showLabel; }
            set { showLabel = value; }
        }

        // X축 라벨 보이기 여부
        private bool showXAxisLabel = true;
        public bool ShowXAxisLabel
        {
            get { return showXAxisLabel; }
            set { showXAxisLabel = value; }
        }

        // Y축 라벨 보이기 여부
        private bool showYAxisLabel = true;
        public bool ShowYAxisLabel
        {
            get { return showYAxisLabel; }
            set { showYAxisLabel = value; }
        }

        // 평균 바 보이기 여부
        private bool showAverageBar = true;
        public bool ShowAverageBar
        {
            get { return showAverageBar; }
            set { this.averageSeries.Visible = value; }
        }

        // 타이틀 설정
        private string chartTitle = string.Empty;
        public string ChartTitle
        {
            get { return chartTitle; }
            set
            {
                chartTitle = value;
                if (string.IsNullOrEmpty(chartTitle))
                {
                    if (this.chartTrend.Titles.Count > 0)
                    {
                        this.chartTrend.Titles[0].Visibility = DevExpress.Utils.DefaultBoolean.False;
                    }
                }
                else
                {
                    DevExpress.XtraCharts.ChartTitle title = new DevExpress.XtraCharts.ChartTitle();
                    title.Font = new System.Drawing.Font("맑은 고딕", 10, FontStyle.Bold);
                    title.Text = chartTitle;
                    this.chartTrend.Titles.Clear();
                    this.chartTrend.Titles.Add(title);
                    this.chartTrend.Titles[0].Visibility = DevExpress.Utils.DefaultBoolean.True;
                }
            }
        }

        // 차트회전
        public bool RotateChart
        {
            get { return ((XYDiagram)this.chartTrend.Diagram).Rotated; }
            set { ((XYDiagram)this.chartTrend.Diagram).Rotated = value; }
        }

        // 평균 바
        Series averageSeries = new Series("전체평균", ViewType.Bar);

        // 생성자
        public ucTrendChart()
        {
            InitializeComponent();
        }

        // 트렌드차트 데이터 설정
        public void setData(DataTable dtData, String colSeries, String colPoint, String colValue)
        {
            // 초기화
            averageSeries.Points.Clear();
            this.chartTrend.Series.Clear();

            // 차트 범례 보이도록
            this.chartTrend.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;

            // Series
            DataTable dtSeries = dtData.DefaultView.ToTable(true, new string[] { colSeries });

            // Point
            /* 소팅할 경우
            DataView dvPoint = dtData.DefaultView;
            dvPoint.Sort = colPoint;
            DataTable dtPoint = dvPoint.ToTable(true, new string[] { colPoint });
            */
            DataTable dtPoint = dtData.DefaultView.ToTable(true, new string[] { colPoint });

            // 데이터 수
            int countOfSeries = dtSeries.Rows.Count;
            int countOfPoint = dtPoint.Rows.Count;

            // 데이터 피봇
            double[,] trendData = this.makeData(dtData, colSeries, colPoint, colValue, dtSeries, dtPoint);

            // 평균데이터 계산
            double[] averageData = new double[countOfPoint];

            for (int i = 0; i < countOfPoint; i++)
            {
                double sumValue = 0;
                int countOfData = 0;

                for (int j = 0; j < countOfSeries; j++)
                {
                    if (!Double.IsNaN(trendData[j, i]))
                    {
                        countOfData++;
                        sumValue += trendData[j, i];
                    }
                }

                averageData[i] = Math.Round(sumValue / countOfData, this.positionOfDeciaml);
            }

            // 동적 Series 생성
            Series[] chartSeries = new Series[countOfSeries];
            for (int i = 0; i < countOfSeries; i++)
            {
                // 마커 종류
                Array kinds = Enum.GetValues(typeof(DevExpress.XtraCharts.MarkerKind));
                Random rand = new Random(unchecked((int)DateTime.Now.Ticks) + i);

                chartSeries[i] = new Series(dtSeries.Rows[i][0].ToString(), ViewType.Line);
                chartSeries[i].ArgumentScaleType = ScaleType.Qualitative;
                ((LineSeriesView)chartSeries[i].View).LineStyle.Thickness = 2;
                ((LineSeriesView)chartSeries[i].View).LineMarkerOptions.Size = 6;
                ((PointSeriesView)chartSeries[i].View).PointMarkerOptions.Size = 6;
                ((PointSeriesView)chartSeries[i].View).PointMarkerOptions.Kind = (DevExpress.XtraCharts.MarkerKind) kinds.GetValue(rand.Next(kinds.Length));
                ((LineSeriesView)chartSeries[i].View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;
            }

            // 평균 데이터 Series 생성
            averageSeries.ArgumentScaleType = ScaleType.Qualitative;

            // SeriesPoint 변수
            SeriesPoint sp = null;

            // 데이터 바인딩
            for (int i = 0; i < countOfPoint; i++)
            {
                string strPoint = dtPoint.Rows[i][0].ToString();

                // 트렌드 데이터 바인딩
                for (int j = 0; j < countOfSeries; j++)
                {    
                    if(!Double.IsNaN(trendData[j, i]))
                    {
                        sp = new SeriesPoint(strPoint, trendData[j, i]);
                        chartSeries[j].Points.Add(sp);
                    }
                }

                // 평균 데이터 바인딩
                sp = new SeriesPoint(strPoint, averageData[i]);
                averageSeries.Points.Add(sp);
            }

            // 차트에 데이터 반영
            this.chartTrend.Series.Add(averageSeries);
            for (int i = 0; i < countOfSeries; i++)
            {
                this.chartTrend.Series.Add(chartSeries[i]);
            }

            // 바에 대한 모양
            ((BarSeriesView)averageSeries.View).Color = Color.Navy;
            ((BarSeriesView)averageSeries.View).FillStyle.FillMode = FillMode.Solid;
            ((BarSeriesView)averageSeries.View).Transparency = 200;

            if (showLabel)
            {
                averageSeries.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                averageSeries.Label.BackColor = Color.Transparent;
                averageSeries.Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                averageSeries.Label.TextColor = Color.Black;
                for (int i = 0; i < countOfSeries; i++)
                {
                    chartSeries[i].LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                    chartSeries[i].Label.BackColor = Color.Transparent;
                    chartSeries[i].Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                    chartSeries[i].Label.TextColor = Color.Black;
                }
            }
            else
            {
                averageSeries.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
                for (int i = 0; i < countOfSeries; i++)
                {
                    chartSeries[i].LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
                }
            }

            // 평균바 보이기 여부
            if (showAverageBar)
            {
                averageSeries.Visible = true;
            }
            else
            {
                averageSeries.Visible = false;
            }

            // X,Y축 라벨 표시
            ((XYDiagram)chartTrend.Diagram).AxisX.Label.Visible = this.showXAxisLabel;
            ((XYDiagram)chartTrend.Diagram).AxisY.Label.Visible = this.showYAxisLabel;
        }

        // 트렌드차트 데이터 생성
        private double[,] makeData(DataTable dtData, String colSeries, String colPoint, String colValue, DataTable dtSeries, DataTable dtPoint)
        {
            int countOfSeries = dtSeries.Rows.Count;
            int countOfPoint = dtPoint.Rows.Count;
            double[,] trendData = new double[countOfSeries, countOfPoint];

            // 데이터 초기화
            for (int i = 0; i < countOfSeries; i++)
            {
                for (int j = 0; j < countOfPoint; j++)
                {
                    trendData[i, j] = double.NaN;
                }
            }

            foreach (DataRow drData in dtData.Rows)
            {
                string strSeries = drData[colSeries].ToString();
                string strPoint = drData[colPoint].ToString();
                double dValue = double.NaN;

                try
                {
                    dValue = Math.Round(Convert.ToDouble(drData[colValue].ToString()), this.positionOfDeciaml);
                }
                catch
                {
                    continue;
                }

                // Series의 위치
                DataRow[] drSeries = dtSeries.Select(string.Format("{0} = '{1}'", colSeries, strSeries));
                int indexOfSeries = dtSeries.Rows.IndexOf(drSeries[0]);

                // Point의 위치
                DataRow[] drPoint = dtPoint.Select(string.Format("{0} = '{1}'", colPoint, strPoint));
                int indexOfPoint = dtPoint.Rows.IndexOf(drPoint[0]);

                trendData[indexOfSeries, indexOfPoint] = dValue;
            }

            return trendData;
        }

        #region 차트 저장

        private void saveFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "image files (*.png)|*.png";
            sfd.RestoreDirectory = true;

            if (sfd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Solva.Framework.Comm.ChartSave.saveToFile(this.chartTrend, sfd.FileName);
            }
        }

        private void copyClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Solva.Framework.Comm.ChartSave.saveToClipBoard(this.chartTrend);
        }

        #endregion

    }   // end of class

}   // end of namespace
