using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using Solva.STAT.Basic;

namespace Solva.SPC.Graph
{
    // 파래토 차트
    public partial class ucPareto : UserControl
    {
        // 데브차트
        public ChartControl DevChart
        {
            get { return this.chartPareto; }
        }

        // 소수점 위치
        private int positionOfDeciaml = 3;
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

        // 2번째 Y축 라벨 보이기 여부
        private bool showY2AxisLabel = true;
        public bool ShowY2AxisLabel
        {
            get { return showY2AxisLabel; }
            set { showY2AxisLabel = value; }
        }

        // 파레토의 데이터 합
        private decimal dSum = 0;

        // 차트회전
        public bool RotateChart
        {
            set { ((XYDiagram)chartPareto.Diagram).Rotated = value; }
        }

        // 차트 데이터 정의
        Series sBar = new Series("bar", ViewType.Bar); // 바
        Series sRatio = new Series("ratio", ViewType.Line); // 누적비율

        // 생성자
        public ucPareto()
        {
            InitializeComponent();
            this.initSeries();
        }

        // 차트 Seriese 초기화
        private void initSeries()
        {
            sBar.Points.Clear();
            sRatio.Points.Clear();
        }

        // 파레토차트 데이터 설정
        public void setData(DataTable dtData, String colItem, String colData)
        {
            // 차트초기화
            this.initSeries();

            try
            {
                // 타이틀에 대한 처리 (안보이도록)
                foreach (ChartTitle chartTitle in this.chartPareto.Titles)
                {
                    chartTitle.Visibility = DevExpress.Utils.DefaultBoolean.False;
                }

                // 차트 범례 안보이도록
                this.chartPareto.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

                // 차트 데이터 초기화
                this.chartPareto.Series.Clear();

                // SeriesPoint 변수
                SeriesPoint sp = null;

                // 파레토 데이터 생성
                DataTable dtPareto = this.makeData(dtData, colItem, colData);

                // 데이터 바인딩
                foreach (DataRow dr in dtPareto.Rows)
                {
                    sp = new SeriesPoint(dr["Item"].ToString(), dr["Count"].ToString());
                    sBar.Points.Add(sp);

                    sp = new SeriesPoint(dr["Item"].ToString(), dr["Ratio"].ToString());
                    sRatio.Points.Add(sp);
                }

                // 차트에 데이터 반영
                this.chartPareto.Series.AddRange(new Series[] { sBar, sRatio });

                // 바에 대한 모양
                ((BarSeriesView)sBar.View).Color = Color.LightSkyBlue;
                ((BarSeriesView)sBar.View).FillStyle.FillMode = FillMode.Solid;

                // 비율에 대한 모양
                ((LineSeriesView)sRatio.View).Color = Color.Red;
                ((LineSeriesView)sRatio.View).LineStyle.Thickness = 2;
                ((PointSeriesView)sRatio.View).PointMarkerOptions.Size = 6;
                ((LineSeriesView)sRatio.View).LineMarkerOptions.Size = 6;
                ((LineSeriesView)sRatio.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;

                //Ratio를 위한 y축 추가
                SecondaryAxisY secondAxisY = new SecondaryAxisY();
                ((XYDiagram)this.chartPareto.Diagram).SecondaryAxesY.Add(secondAxisY);
                ((LineSeriesView)sRatio.View).AxisY = secondAxisY;

                // 2번째 Y축 옵션
                secondAxisY.Visibility = DevExpress.Utils.DefaultBoolean.True;
                secondAxisY.NumericScaleOptions.AutoGrid = true;
                secondAxisY.WholeRange.Auto = true;
                secondAxisY.WholeRange.AlwaysShowZeroLevel = true;

                // X,Y축 라벨 표시
                ((XYDiagram)chartPareto.Diagram).AxisX.Label.Visible = this.showXAxisLabel;
                ((XYDiagram)chartPareto.Diagram).AxisY.Label.Visible = this.showYAxisLabel;
                secondAxisY.Label.Visible = this.showY2AxisLabel;

                // 최대.최소
                ((XYDiagram)chartPareto.Diagram).AxisY.WholeRange.SetMinMaxValues(0, Convert.ToDouble(dSum) * 1.1);
                secondAxisY.WholeRange.SetMinMaxValues(0, 110);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Pareto Chart", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 파레토 데이터 생성
        private DataTable makeData(DataTable dtData, String colItem, String colData)
        {
            DataTable dtPareto = new DataTable();
            dtPareto.Columns.Add("Item", typeof(System.String));
            dtPareto.Columns.Add("Count", typeof(System.Decimal));
            dtPareto.Columns.Add("Ratio", typeof(System.Decimal));

            DataRow[] drSorce = dtData.Select("", colData + " desc");
            
            // 통계량 계산
            BasicStat bs = new BasicStat();
            bs.addData(dtData, colData);
            decimal sumValue = bs.getSum();
            decimal sumOfRation = 0;
            this.dSum = sumValue;

            foreach (DataRow dr in drSorce)
            {
                DataRow drPareto = dtPareto.NewRow();
                drPareto["Item"] = dr[colItem];
                drPareto["Count"] = dr[colData];

                decimal ratio = 100 * Convert.ToDecimal(dr[colData]) / sumValue;
                sumOfRation += Math.Round(ratio, this.positionOfDeciaml);
                drPareto["Ratio"] = sumOfRation;

                dtPareto.Rows.Add(drPareto);
            }

            return dtPareto;
        }

        #region 차트 저장

        private void saveFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "image files (*.png)|*.png";
            sfd.RestoreDirectory = true;

            if (sfd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Solva.Framework.Comm.ChartSave.saveToFile(this.chartPareto, sfd.FileName);
            }
        }

        private void copyClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Solva.Framework.Comm.ChartSave.saveToClipBoard(this.chartPareto);
        }

        #endregion

    }   // end of class

}   // end of namespace
