using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using Solva.STAT.Basic;

namespace Solva.SPC.Graph
{
    // 누적 Bar 차트 (기준별 공정능력 등급 현황)
    public partial class ucBarCumChart : UserControl
    {
        // 데브차트
        public ChartControl DevChart
        {
            get { return this.chartBarCum; }
        }

        // 소수점 위치
        private int positionOfDeciaml = 1;
        public int PositionOfDeciaml
        {
            get { return positionOfDeciaml; }
            set { positionOfDeciaml = value; }
        }

        // Bar 라벨 보이기 여부
        private bool showBarLabel = true;
        public bool ShowBarLabel
        {
            get { return showBarLabel; }
            set { showBarLabel = value; }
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
                    if (this.chartBarCum.Titles.Count > 0)
                    {
                        this.chartBarCum.Titles[0].Visibility = DevExpress.Utils.DefaultBoolean.False;
                    }
                }
                else
                {
                    DevExpress.XtraCharts.ChartTitle title = new DevExpress.XtraCharts.ChartTitle();
                    title.Font = new System.Drawing.Font("맑은 고딕", 10, FontStyle.Bold);
                    title.Text = chartTitle;
                    this.chartBarCum.Titles.Clear();
                    this.chartBarCum.Titles.Add(title);
                    this.chartBarCum.Titles[0].Visibility = DevExpress.Utils.DefaultBoolean.True;
                }
            }
        }


        // 차트회전
        public bool RotateChart
        {
            set { ((XYDiagram)this.chartBarCum.Diagram).Rotated = value; }
        }

        // 차트 데이터 정의
        Series sA = new Series("A", ViewType.StackedBar); // A등급
        Series sB = new Series("B", ViewType.StackedBar); // B등급
        Series sC = new Series("C", ViewType.StackedBar); // C등급
        Series sD = new Series("D", ViewType.StackedBar); // D등급
        Series sE = new Series("E", ViewType.StackedBar); // E등급

        // 생성자
        public ucBarCumChart()
        {
            InitializeComponent();
            this.initSeries();
        }

        // 차트 Seriese 초기화
        private void initSeries()
        {
            sA.Points.Clear();
            sB.Points.Clear();
            sC.Points.Clear();
            sD.Points.Clear();
            sE.Points.Clear();   
        }

        // 누적 바차트 데이터 설정
        public void setData(DataTable dtData, String colPoint, String colCount, String colRank)
        {
            // 차트초기화
            this.initSeries();

            try
            {
                // 차트 데이터 초기화
                this.chartBarCum.Series.Clear();

                // 차트 범례 보이도록
                this.chartBarCum.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;

                // SeriesPoint 변수
                SeriesPoint sp = null;

                // Series
                DataTable dtSeries = dtData.DefaultView.ToTable(true, new string[] { colPoint });

                // 누적바 데이터 생성
                double[,] barCumData = this.makeData(dtData, colPoint, colCount, colRank, dtSeries);
                
                // 데이터 바인딩
                int i=0;
                foreach (DataRow drSeries in dtSeries.Rows)
                {
                    string pointName = drSeries[0].ToString();

                    sp = new SeriesPoint(pointName, barCumData[0, i]);
                    sA.Points.Add(sp);

                    sp = new SeriesPoint(pointName, barCumData[1, i]);
                    sB.Points.Add(sp);

                    sp = new SeriesPoint(pointName, barCumData[2, i]);
                    sC.Points.Add(sp);

                    sp = new SeriesPoint(pointName, barCumData[3, i]);
                    sD.Points.Add(sp);

                    sp = new SeriesPoint(pointName, barCumData[4, i]);
                    sE.Points.Add(sp);

                    i++;
                }

                // 차트에 데이터 반영
                this.chartBarCum.Series.AddRange(new Series[] { sA, sB, sC, sD, sE });

                // 바에 대한 모양
                sA.View.Color = Color.Lime;
                ((BarSeriesView)sA.View).FillStyle.FillMode = FillMode.Solid;
                
                sB.View.Color = Color.PaleGreen;
                ((BarSeriesView)sB.View).FillStyle.FillMode = FillMode.Solid;

                sC.View.Color = Color.Yellow;
                ((BarSeriesView)sC.View).FillStyle.FillMode = FillMode.Solid;

                sD.View.Color = Color.Orange;
                ((BarSeriesView)sD.View).FillStyle.FillMode = FillMode.Solid;

                sE.View.Color = Color.Red;
                ((BarSeriesView)sE.View).FillStyle.FillMode = FillMode.Solid;

                if (showBarLabel)
                {
                    sA.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                    sA.Label.BackColor = Color.Transparent;
                    sA.Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                    sA.Label.TextColor = Color.Black;

                    sB.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                    sB.Label.BackColor = Color.Transparent;
                    sB.Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                    sB.Label.TextColor = Color.Black;

                    sC.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                    sC.Label.BackColor = Color.Transparent;
                    sC.Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                    sC.Label.TextColor = Color.Black;

                    sD.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                    sD.Label.BackColor = Color.Transparent;
                    sD.Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                    sD.Label.TextColor = Color.Black;

                    sE.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                    sE.Label.BackColor = Color.Transparent;
                    sE.Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                    sE.Label.TextColor = Color.Black;
                }
                else
                {
                    sA.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
                    sB.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
                    sC.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
                    sD.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
                    sE.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
                }

                // X,Y축 라벨 표시
                ((XYDiagram)chartBarCum.Diagram).AxisX.Label.Visible = this.showXAxisLabel;
                ((XYDiagram)chartBarCum.Diagram).AxisY.Label.Visible = this.showYAxisLabel;

                // 최대.최소 설정
                ((XYDiagram)chartBarCum.Diagram).AxisY.WholeRange.SetMinMaxValues(0, 100);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "BarCum Chart", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 누적바 데이터 생성
        private double[,] makeData(DataTable dtData, String colPoint, String colCount, String colRank, DataTable dtSeries)
        {
            int countOfSeries = dtSeries.Rows.Count;
            double[,] barCumData = new double[5, countOfSeries];

            for(int i=0; i<dtSeries.Rows.Count; i++)
            {
                string pointName = dtSeries.Rows[i][0].ToString();
                DataTable dtPoint = dtData.Select(string.Format("{0} = '{1}'", colPoint, pointName)).CopyToDataTable();
                BasicStat bs = new BasicStat();
                bs.addData(dtPoint, colCount);
                double sumOfCount = Convert.ToDouble(bs.getSum());

                foreach (DataRow drPoint in dtPoint.Rows)
                {
                    string strRank = drPoint[colRank].ToString();
                    double countOfRank = Convert.ToDouble(drPoint[colCount]);

                    switch (strRank)
                    {
                        case "A":
                            barCumData[0, i] = Math.Round(100 * countOfRank / sumOfCount, positionOfDeciaml);
                            break;
                        case "B":
                            barCumData[1, i] = Math.Round(100 * countOfRank / sumOfCount, positionOfDeciaml);
                            break;
                        case "C":
                            barCumData[2, i] = Math.Round(100 * countOfRank / sumOfCount, positionOfDeciaml);
                            break;
                        case "D":
                            barCumData[3, i] = Math.Round(100 * countOfRank / sumOfCount, positionOfDeciaml);
                            break;
                        case "E":
                            barCumData[4, i] = Math.Round(100 * countOfRank / sumOfCount, positionOfDeciaml);
                            break;
                    }
                }
            }

            return barCumData;
        }

        private void chartBarCum_CustomDrawSeriesPoint(object sender, CustomDrawSeriesPointEventArgs e)
        {
            e.LabelText += "%";
        }

        #region 차트 저장

        private void saveFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "image files (*.png)|*.png";
            sfd.RestoreDirectory = true;

            if (sfd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Solva.Framework.Comm.ChartSave.saveToFile(this.chartBarCum, sfd.FileName);
            }
        }

        private void copyClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Solva.Framework.Comm.ChartSave.saveToClipBoard(this.chartBarCum);
        }

        #endregion

    }   // end of class

}   // end of namespace
