using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using Solva.STAT.Basic;

namespace Solva.SPC.Graph
{
    // 산점도
    public partial class ucScatterChart : UserControl
    {
        // 데브차트
        public ChartControl DevChart
        {
            get { return this.chartScatter; }
        }

        // 소수점 위치
        private int positionOfDeciaml = 2;
        public int PositionOfDeciaml
        {
            get { return positionOfDeciaml; }
            set { positionOfDeciaml = value; }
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
                    if (this.chartScatter.Titles.Count > 0)
                    {
                        this.chartScatter.Titles[0].Visibility = DevExpress.Utils.DefaultBoolean.False;
                    }
                }
                else
                {
                    DevExpress.XtraCharts.ChartTitle title = new DevExpress.XtraCharts.ChartTitle();
                    title.Font = new System.Drawing.Font("맑은 고딕", 10, FontStyle.Bold);
                    title.Text = chartTitle;
                    this.chartScatter.Titles.Clear();
                    this.chartScatter.Titles.Add(title);
                    this.chartScatter.Titles[0].Visibility = DevExpress.Utils.DefaultBoolean.True;
                }
            }
        }

        // 차트회전
        public bool RotateChart
        {
            set { ((XYDiagram)this.chartScatter.Diagram).Rotated = value; }
        }

        // 회귀직선 보이기 여부
        private bool showRegressionLine = true;
        public bool ShowRegressionLine
        {
            get { return showRegressionLine; }
            set { this.sLinearLine.Visible = value; }
        }

        // 회귀곡선 보이기 여부
        private bool showCurvLine = false;
        public bool ShowCurvLine
        {
            get { return showCurvLine; }
            set { this.sCurvLine.Visible = value; }
        }

        private bool enableYAxisZoomAndScroll = false;
        public bool EnableYAxisZoomAndScroll
        {
            get { return enableYAxisZoomAndScroll; }
            set
            {
                ((XYDiagram)chartScatter.Diagram).EnableAxisYZooming = value;
                ((XYDiagram)chartScatter.Diagram).EnableAxisYScrolling = value;
                if (value)
                {
                    ((XYDiagram)chartScatter.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.True;
                }
                else
                {
                    ((XYDiagram)chartScatter.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
                }
            }
        }

        // 차트 데이터 정의
        Series sData = new Series("Data", ViewType.Point);          // 산점도
        Series sLinearLine = new Series("Linear", ViewType.Line);   // 1차 회귀직선
        Series sCurvLine = new Series("Curv", ViewType.Spline);     // 2차 회귀곡선

        // 상관분석 모듈
        Correlation analysisCorr = new Correlation();
        public Correlation AnalysisCorrelation
        {
            get { return analysisCorr; }
        }

        // 1차회귀분석 모듈
        Regression analysisReg1 = new Regression();
        public Regression AnalysisRegression1
        {
            get { return analysisReg1; }
        }

        // 2차회귀분석 모듈
        Regression analysisReg2 = new Regression();
        public Regression AnalysisRegression2
        {
            get { return analysisReg2; }
        }

        // 생성자
        public ucScatterChart()
        {
            InitializeComponent();
            this.initSeries();
        }

        // 차트 Seriese 초기화
        private void initSeries()
        {
            sData.Points.Clear();
            sData.ArgumentScaleType = ScaleType.Numerical;

            sLinearLine.Points.Clear();
            sLinearLine.ArgumentScaleType = ScaleType.Numerical;
            sLinearLine.CrosshairEnabled = DevExpress.Utils.DefaultBoolean.False;
            
            sCurvLine.Points.Clear();
            sCurvLine.ArgumentScaleType = ScaleType.Numerical;
            sCurvLine.CrosshairEnabled = DevExpress.Utils.DefaultBoolean.False;
        }

        // 히스토그램 데이터 설정
        public void setData(DataTable dtData, String colX, String colY)
        {
            try
            {
                // 초기화
                this.sData.Points.Clear();
                this.sLinearLine.Points.Clear();
                this.sCurvLine.Points.Clear();

                // 차트 범례 안보이도록
                this.chartScatter.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;

                // SeriesPoint 변수
                SeriesPoint sp = null;

                // 초기화
                this.chartScatter.Series.Clear();

                // 기초통계
                BasicStat bs = new BasicStat();
                bs.addData(dtData, colX);

                // 상관 분석
                this.analysisCorr.analysisData(dtData, colX, colY);
                
                // 상관분석 데이터 바인딩
                foreach (DataRow drCorr in dtData.Rows)
                {
                    try
                    {
                        double x = Convert.ToDouble(drCorr[colX].ToString());
                        double y = Convert.ToDouble(drCorr[colY].ToString());

                        sp = new SeriesPoint(x, y);
                        this.sData.Points.Add(sp);
                    }
                    catch
                    {
                        continue;
                    }
                }

                // 1차 회귀분석
                this.analysisReg1.addData(dtData, colX, colY);
                this.analysisReg1.analysisLinear();
                DataTable dtReg1 = this.makeDataReg1((double)bs.getMin(), (double)bs.getMax(), this.analysisReg1);

                // 1차 회귀분석 데이터 바인딩
                foreach (DataRow drReg in dtReg1.Rows)
                {
                    try
                    {
                        double x = Convert.ToDouble(drReg["X"].ToString());
                        double y = Convert.ToDouble(drReg["Y"].ToString());

                        sp = new SeriesPoint(x, y);
                        this.sLinearLine.Points.Add(sp);
                    }
                    catch
                    {
                        continue;
                    }
                }

                // 2차 회귀분석
                this.analysisReg2.addData(dtData, colX, colY);
                this.analysisReg2.analysisPolynomial();
                DataTable dtReg2 = this.makeDataReg2((double)bs.getMin(), (double)bs.getMax(), this.analysisReg2);

                // 1차 회귀분석 데이터 바인딩
                foreach (DataRow drReg in dtReg2.Rows)
                {
                    try
                    {
                        double x = Convert.ToDouble(drReg["X"].ToString());
                        double y = Convert.ToDouble(drReg["Y"].ToString());

                        sp = new SeriesPoint(x, y);
                        this.sCurvLine.Points.Add(sp);
                    }
                    catch
                    {
                        continue;
                    }
                }

                // 차트에 데이터 반영
                this.chartScatter.Series.AddRange(new Series[] { sData, sLinearLine, sCurvLine });

                // 포인트 모양
                sData.View.Color = Color.Black;
                sData.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
                ((PointSeriesView)sData.View).PointMarkerOptions.Kind = MarkerKind.Square;

                // 1차 회귀라인 모양
                sLinearLine.View.Color = Color.Blue;
                sLinearLine.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
                ((LineSeriesView)sLinearLine.View).LineStyle.Thickness = 2;
                ((LineSeriesView)sLinearLine.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
                
                // 2차 회귀라인 모양
                sCurvLine.View.Color = Color.Brown;
                sCurvLine.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
                ((LineSeriesView)sCurvLine.View).LineStyle.Thickness = 2;
                ((LineSeriesView)sCurvLine.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;

                // X,Y축 라벨 표시
                ((XYDiagram)chartScatter.Diagram).AxisX.Label.Visible = this.showXAxisLabel;
                ((XYDiagram)chartScatter.Diagram).AxisY.Label.Visible = this.showYAxisLabel;

                ((XYDiagram)chartScatter.Diagram).EnableAxisXScrolling = true;
                ((XYDiagram)chartScatter.Diagram).DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.True;
                ((XYDiagram)chartScatter.Diagram).DefaultPane.ScrollBarOptions.XAxisScrollBarVisible = true;
                ((XYDiagram)chartScatter.Diagram).DefaultPane.ScrollBarOptions.BackColor = Color.WhiteSmoke;
                ((XYDiagram)chartScatter.Diagram).DefaultPane.ScrollBarOptions.BarColor = Color.SteelBlue;
                ((XYDiagram)chartScatter.Diagram).DefaultPane.ScrollBarOptions.BarThickness = 5;

                if (enableYAxisZoomAndScroll)
                {
                    ((XYDiagram)chartScatter.Diagram).EnableAxisYZooming = true;
                    ((XYDiagram)chartScatter.Diagram).EnableAxisYScrolling = true;
                }
                else
                {
                    ((XYDiagram)chartScatter.Diagram).EnableAxisYZooming = false;
                    ((XYDiagram)chartScatter.Diagram).EnableAxisYScrolling = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Scatter Chart", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 1차 회귀직선 데이터 만들기
        private DataTable makeDataReg1(Double minValue, Double maxValue, Regression analysis1)
        {   
            DataTable dtReg1 = new DataTable();
            dtReg1.Columns.Add("X", typeof(System.Double));
            dtReg1.Columns.Add("Y", typeof(System.Double));

            DataRow dr = null;

            dr = dtReg1.NewRow();
            dr["X"] = Math.Round(minValue, this.positionOfDeciaml);
            dr["Y"] = Math.Round(analysis1.CoefficientOfX * minValue + analysis1.Intercept, this.positionOfDeciaml);
            dtReg1.Rows.Add(dr);

            dr = dtReg1.NewRow();
            dr["X"] = Math.Round(maxValue, this.positionOfDeciaml);
            dr["Y"] = Math.Round(analysis1.CoefficientOfX * maxValue + analysis1.Intercept, this.positionOfDeciaml);
            dtReg1.Rows.Add(dr);

            return dtReg1;
        }

        // 2차 회귀곡선 데이터 만들기
        private DataTable makeDataReg2(Double minValue, Double maxValue, Regression analysis2)
        {
            double intervalValue = (maxValue - minValue) / 100;
            double xValue = minValue;

            DataTable dtReg2 = new DataTable();
            dtReg2.Columns.Add("X", typeof(System.Double));
            dtReg2.Columns.Add("Y", typeof(System.Double));

            DataRow dr = null;

            for (int i = 0; i < 100; i++)
            {
                dr = dtReg2.NewRow();
                dr["X"] = Math.Round(xValue, this.positionOfDeciaml);
                dr["Y"] = Math.Round(analysis2.CoefficientOfX2 * Math.Pow(xValue, 2) + analysis2.CoefficientOfX * xValue + analysis2.Intercept, this.positionOfDeciaml);

                xValue += intervalValue;
                dtReg2.Rows.Add(dr);
            }

            return dtReg2;
        }

        #region 차트 저장

        private void saveFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "image files (*.png)|*.png";
            sfd.RestoreDirectory = true;

            if (sfd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Solva.Framework.Comm.ChartSave.saveToFile(this.chartScatter, sfd.FileName);
            }
        }

        private void copyClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Solva.Framework.Comm.ChartSave.saveToClipBoard(this.chartScatter);
        }

        #endregion

    }   // end of class

}   // end of namespace
