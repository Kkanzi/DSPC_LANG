using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraCharts;

namespace Solva.SPC.Graph
{
    // 히스토그램
    public partial class ucHistogram : UserControl
    {
        // 데브차트
        public ChartControl DevChart
        {
            get { return this.chartHistogram; }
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

        // 정규분포 곡선 보이기
        private bool showNormalDistribution = true;
        public bool ShowNormalDistribution
        {
            get { return showNormalDistribution; }
            set { this.sNormalDistribution.Visible = value; }
        }

        // 히스토그램 보이기
        private bool showHistogram = true;
        public bool ShowHistogram
        {
            get { return showHistogram; }
            set { this.sHistogram.Visible = value; }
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
                    if (this.chartHistogram.Titles.Count > 0)
                    {
                        this.chartHistogram.Titles[0].Visibility = DevExpress.Utils.DefaultBoolean.False;
                    }
                }
                else
                {
                    DevExpress.XtraCharts.ChartTitle title = new DevExpress.XtraCharts.ChartTitle();
                    title.Font = new System.Drawing.Font("맑은 고딕", 10, FontStyle.Bold);
                    title.Text = chartTitle;
                    this.chartHistogram.Titles.Clear();
                    this.chartHistogram.Titles.Add(title);
                    this.chartHistogram.Titles[0].Visibility = DevExpress.Utils.DefaultBoolean.True;
                }
            }
        }

        // SPEC선 보이기
        private bool showSpecLine = true;
        public bool ShowSpecLine
        {
            get { return showSpecLine; }
            set { showSpecLine = value; }
        }

        // 차트회전
        public bool RotateChart
        {
            set { ((XYDiagram)chartHistogram.Diagram).Rotated = value; }
        }

        // 차트 데이터 정의
        Series sHistogram = new Series("histogram", ViewType.StepArea); // 히스토그램
        Series sNormalDistribution = new Series("normalDistribution", ViewType.Line); // 정규분포

        // 생성자
        public ucHistogram()
        {
            InitializeComponent();
            this.initSeries();
        }

        // 차트 Seriese 초기화
        private void initSeries()
        {
            sHistogram.Points.Clear();

            sNormalDistribution.Points.Clear();
            sNormalDistribution.CrosshairEnabled = DevExpress.Utils.DefaultBoolean.False;
        }

        // 히스토그램 데이터 설정
        public void setData(DataTable dtData, String colData, Double usl, Double lsl)
        {
            // 차트초기화
            this.initSeries();

            try
            {
                // 타이틀에 대한 처리 (안보이도록)
                //foreach (ChartTitle chartTitle in this.chartHistogram.Titles)
                //{
                //    chartTitle.Visible = false;
                //}

                // 차트 범례 안보이도록
                this.chartHistogram.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

                // 차트 데이터 초기화
                this.chartHistogram.Series.Clear();

                // SeriesPoint 변수
                SeriesPoint sp = null;

                // 히스토그램 데이터 생성
                DataTable dtHistogram = HistogramData.makeData(dtData, colData);

                // 정규분포 데이터 생성
                DataTable dtNormalCurve = NormalCurveData.makeData(dtData, colData, dtHistogram);

                // 히스토그램 데이터 바인딩
                foreach (DataRow drHisto in dtHistogram.Rows)
                {
                    sp = new SeriesPoint(drHisto["TermLow"].ToString(), drHisto["Cnt"].ToString() == "" ? "0" : drHisto["Cnt"].ToString());
                    sHistogram.Points.Add(sp);
                }

                // 정규분포 데이터 바인딩
                foreach (DataRow drNormal in dtNormalCurve.Rows)
                {
                    sp = new SeriesPoint(drNormal["Avg"].ToString(), drNormal["Value"].ToString());
                    sNormalDistribution.Points.Add(sp);
                }

                // 차트에 데이터 반영
                this.chartHistogram.Series.AddRange(new Series[] { sHistogram, sNormalDistribution });

                // 히스토그램에 대한 모양
                ((StepAreaSeriesView)sHistogram.View).Color = Color.LightSkyBlue;
                ((StepAreaSeriesView)sHistogram.View).FillStyle.FillMode = FillMode.Solid;
                ((StepAreaSeriesView)sHistogram.View).MarkerOptions.Size = 1;

                // 정규분포곡선에 대한 모양
                ((LineSeriesView)sNormalDistribution.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False; // 포인트 제거

                //정규분포를 위한 y축 추가
                SecondaryAxisY secondAxisY = new SecondaryAxisY();
                ((XYDiagram)chartHistogram.Diagram).SecondaryAxesY.Add(secondAxisY);
                ((LineSeriesView)sNormalDistribution.View).AxisY = secondAxisY;

                //표값 없애기
                secondAxisY.Visibility = DevExpress.Utils.DefaultBoolean.False;
                secondAxisY.NumericScaleOptions.AutoGrid = true;
                secondAxisY.WholeRange.Auto = true;
                secondAxisY.VisualRange.Auto = true;
                secondAxisY.WholeRange.AlwaysShowZeroLevel = true;

                // 상 하한 규격 선 추가
                DevExpress.XtraCharts.ConstantLine lineLSL = new DevExpress.XtraCharts.ConstantLine();
                DevExpress.XtraCharts.ConstantLine lineUSL = new DevExpress.XtraCharts.ConstantLine();

                ((XYDiagram)chartHistogram.Diagram).AxisX.ConstantLines.Clear();

                if(!Double.IsNaN(usl) && !Double.IsInfinity(usl))
                {
                    lineUSL.AxisValue = usl;
                    lineUSL.LineStyle.Thickness = 2;
                    lineUSL.Color = Color.Red;
                    lineUSL.Name = "USL";
                    lineUSL.Title.Alignment = ConstantLineTitleAlignment.Far;
                    lineUSL.Title.TextColor = Color.Red;
                    ((XYDiagram)chartHistogram.Diagram).AxisX.ConstantLines.AddRange(new DevExpress.XtraCharts.ConstantLine[] { lineUSL });
                }
                else
                {
                    lineUSL.Visible = false;
                }

                if(!Double.IsNaN(lsl) && !Double.IsInfinity(lsl))
                {
                    lineLSL.AxisValue = lsl;
                    lineLSL.LineStyle.Thickness = 2;
                    lineLSL.Color = Color.Red;
                    lineLSL.Name = "LSL";
                    lineLSL.Title.Alignment = ConstantLineTitleAlignment.Far;
                    lineLSL.Title.TextColor = Color.Red;
                    ((XYDiagram)chartHistogram.Diagram).AxisX.ConstantLines.AddRange(new DevExpress.XtraCharts.ConstantLine[] { lineLSL });
                }
                else
                {
                    lineLSL.Visible = false;
                }

                if (!this.showSpecLine)
                {
                    lineLSL.Visible = false;
                    lineUSL.Visible = false;
                }

                // X,Y축 라벨 표시
                ((XYDiagram)chartHistogram.Diagram).AxisX.Label.Visible = this.showXAxisLabel;
                ((XYDiagram)chartHistogram.Diagram).AxisY.Label.Visible = this.showYAxisLabel;

                // 최대.최소
                double minValue = Convert.ToDouble(dtNormalCurve.Compute("min(avg)", ""));
                double maxValue = Convert.ToDouble(dtNormalCurve.Compute("max(avg)", ""));

                if (this.showSpecLine)
                {
                    if (!Double.IsNaN(lsl)) minValue = minValue > lsl ? lsl : minValue;
                    if (!Double.IsNaN(usl)) maxValue = maxValue < usl ? usl : maxValue;
                }

                double rangeValue = maxValue - minValue;

                if (rangeValue == 0) rangeValue = 1;

                ((XYDiagram)chartHistogram.Diagram).AxisX.WholeRange.SetMinMaxValues(minValue - rangeValue * 0.05 , maxValue + rangeValue * 0.05 );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Histogram Chart", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #region 차트 저장

        private void saveFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "image files (*.png)|*.png";
            sfd.RestoreDirectory = true;

            if (sfd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Solva.Framework.Comm.ChartSave.saveToFile(this.chartHistogram, sfd.FileName);
            }
        }

        private void copyClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Solva.Framework.Comm.ChartSave.saveToClipBoard(this.chartHistogram);
        }

        #endregion

    }   // end of class

}   // end of namespace
