using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using Solva.STAT.Basic;

namespace Solva.SPC.Graph
{
    // Bar, Point 차트 (기준별 발생건수, 조치율 현황)
    public partial class ucBarPointChart : UserControl
    {
        // 데브차트
        public ChartControl DevChart
        {
            get { return this.chartBarPoint; }
        }

        // 소수점 위치
        private int positionOfDeciaml = 1;
        public int PositionOfDeciaml
        {
            get { return positionOfDeciaml; }
            set { positionOfDeciaml = value; }
        }

        // Bar 라벨 보이기 여부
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
                    if (this.chartBarPoint.Titles.Count > 0)
                    {
                        this.chartBarPoint.Titles[0].Visibility = DevExpress.Utils.DefaultBoolean.False;
                    }
                }
                else
                {
                    DevExpress.XtraCharts.ChartTitle title = new DevExpress.XtraCharts.ChartTitle();
                    title.Font = new System.Drawing.Font("맑은 고딕", 10, FontStyle.Bold);
                    title.Text = chartTitle;
                    this.chartBarPoint.Titles.Clear();
                    this.chartBarPoint.Titles.Add(title);
                    this.chartBarPoint.Titles[0].Visibility = DevExpress.Utils.DefaultBoolean.True;
                }
            }
        }

        // 차트 데이터 정의
        Series sBar = new Series("Occurrence", ViewType.Bar); // Bar
        Series sPoint = new Series("Action", ViewType.Point); // Point

        // 차트회전
        public bool RotateChart
        {
            set { ((XYDiagram)this.chartBarPoint.Diagram).Rotated = value; }
        }

        // 생성자
        public ucBarPointChart()
        {
            InitializeComponent();
            this.initSeries();
        }

        // 차트 Seriese 초기화
        private void initSeries()
        {
            sBar.Points.Clear();
            sPoint.Points.Clear();
        }

        // 바.포인트 차트 데이터 설정
        public void setData(DataTable dtData, String colPoint, String colOccur, String colAction)
        {
            // 차트초기화
            this.initSeries();

            try
            {
                // 차트 데이터 초기화
                this.chartBarPoint.Series.Clear();

                // 차트 범례 보이도록
                this.chartBarPoint.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;

                // SeriesPoint 변수
                SeriesPoint sp = null;

                // 데이터 바인딩
                foreach (DataRow dr in dtData.Rows)
                {
                    string pointName = dr[colPoint].ToString();
                    int countOfOccur = 0;
                    int countOfAction = 0;

                    try
                    {
                        countOfOccur = Convert.ToInt32(dr[colOccur].ToString());
                        countOfAction = Convert.ToInt32(dr[colAction].ToString());
                    }
                    catch
                    {
                        continue;
                    }

                    double ratioOfAction = Math.Round((double)countOfAction * 100 / countOfOccur, positionOfDeciaml);

                    sp = new SeriesPoint(pointName, countOfOccur);
                    sBar.Points.Add(sp);

                    sp = new SeriesPoint(pointName, countOfAction);
                    sp.Tag = ratioOfAction; // 조치율
                    sPoint.Points.Add(sp);
                }

                // 차트에 데이터 반영
                this.chartBarPoint.Series.AddRange(new Series[] { sBar, sPoint });

                // 차트모양
                sBar.View.Color = Color.RoyalBlue;
                ((BarSeriesView)sBar.View).FillStyle.FillMode = FillMode.Solid;

                sPoint.View.Color = Color.Red;
                ((PointSeriesView)sPoint.View).PointMarkerOptions.Kind = MarkerKind.Square;
                
                // 라벨모양
                if (showLabel)
                {
                    sBar.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                    sBar.Label.BackColor = Color.White;
                    sBar.Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
                    sBar.Label.TextColor = Color.Black;

                    sPoint.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                    sPoint.Label.BackColor = Color.White;
                    sPoint.Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
                    sPoint.Label.TextColor = Color.Black;
                }
                else
                {
                    sBar.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
                    sPoint.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
                }

                // X,Y축 라벨 표시
                ((XYDiagram)chartBarPoint.Diagram).AxisX.Label.Visible = this.showXAxisLabel;
                ((XYDiagram)chartBarPoint.Diagram).AxisY.Label.Visible = this.showYAxisLabel;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BarPoint Chart", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void chartBarPoint_CustomDrawSeriesPoint(object sender, CustomDrawSeriesPointEventArgs e)
        {
            if (e.Series.Name == "Action")
            {
                e.LabelText = e.SeriesPoint.Tag.ToString() + "%";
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
                Solva.Framework.Comm.ChartSave.saveToFile(this.chartBarPoint, sfd.FileName);
            }
        }

        private void copyClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Solva.Framework.Comm.ChartSave.saveToClipBoard(this.chartBarPoint);
        }

        #endregion

    }   // end of class

}   // end of namespace
