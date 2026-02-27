using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraCharts;

namespace Solva.SPC.ControlChart
{
    // 계수형 관리도 : P, NP, C, U
    public partial class ucChartAttributes : UserControl
    {
        // 이벤트
        public event ChartDoubleClickEventHandler ChartDoubleClick;

        ///////////////////////////////////////////////////////////////////
        // 차트 종류
        SpcChart spcChart;

        // 데브차트
        public ChartControl DevChart
        {
            get { return this.chartAttributes; }
        }

        // 8 Trend Rule
        SpcTrendRulesAttributes trendRule = new SpcTrendRulesAttributes();

        #region 차트 옵션

        // 8 Trend Rule 보이기 여부
        private bool showTrendRule1 = false;
        public bool ShowTrendRule1
        {
            get { return showTrendRule1; }
            set
            {
                showTrendRule1 = value;
                this.sRule1.Visible = showTrendRule1;
            }
        }

        private bool showTrendRule2 = false;
        public bool ShowTrendRule2
        {
            get { return showTrendRule2; }
            set
            {
                showTrendRule2 = value;
                this.sRule2.Visible = showTrendRule2;
            }
        }

        private bool showTrendRule3 = false;
        public bool ShowTrendRule3
        {
            get { return showTrendRule3; }
            set
            {
                showTrendRule3 = value;
                this.sRule3.Visible = showTrendRule3;
            }
        }

        private bool showTrendRule4 = false;
        public bool ShowTrendRule4
        {
            get { return showTrendRule4; }
            set
            {
                showTrendRule4 = value;
                this.sRule4.Visible = showTrendRule4;
            }
        }

        // X축 타점의 수
        private int countOfXPoint = 20;
        public int CountOfXPoint
        {
            get { return countOfXPoint; }
            set { countOfXPoint = value; }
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

        // Y축 확대 여부
        private bool enableYAxisZoomAndScroll = false;
        public bool EnableYAxisZoomAndScroll
        {
            get { return enableYAxisZoomAndScroll; }
            set
            {
                ((XYDiagram)chartAttributes.Diagram).EnableAxisYZooming = value;
                ((XYDiagram)chartAttributes.Diagram).EnableAxisYScrolling = value;
                if (value)
                {
                    ((XYDiagram)chartAttributes.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.True;
                }
                else
                {
                    ((XYDiagram)chartAttributes.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
                }
            }
        }

        // 차트회전
        public bool RotateChart
        {
            set { ((XYDiagram)chartAttributes.Diagram).Rotated = value; }
        }

        #endregion

        #region 차트 데이터 정의

        Series sValue = new Series("value", ViewType.Line); // 측정값

        // 계수형에서는 4가지 룰만 지원한다.
        Series sRule1 = new Series("1", ViewType.Point);    // Rule 1 : 관리이탈
        Series sRule2 = new Series("2", ViewType.Point);    // Rule 2
        Series sRule3 = new Series("3", ViewType.Point);    // Rule 3
        Series sRule4 = new Series("4", ViewType.Point);    // Rule 4

        Series sUCL = new Series("ucl", ViewType.StepLine); // UCL
        Series sCL = new Series("cl", ViewType.StepLine);   // CL
        Series sLCL = new Series("lcl", ViewType.StepLine); // LCL

        #endregion

        // 더블클릭시 시리즈포인트
        public SeriesPoint dclickPoint = null;

        // 생성자
        public ucChartAttributes()
        {
            InitializeComponent();
            this.initSeries();
        }

        // 차트 Seriese 초기화
        private void initSeries()
        {
            sValue.Points.Clear();
            sValue.ArgumentScaleType = ScaleType.Qualitative;

            sRule1.Points.Clear();
            sRule1.Label.TextPattern = "{S}";
            sRule1.ArgumentScaleType = ScaleType.Qualitative;

            sRule2.Points.Clear();
            sRule2.Label.TextPattern = "{S}";
            sRule2.ArgumentScaleType = ScaleType.Qualitative;

            sRule3.Points.Clear();
            sRule3.Label.TextPattern = "{S}";
            sRule3.ArgumentScaleType = ScaleType.Qualitative;

            sRule4.Points.Clear();
            sRule4.Label.TextPattern = "{S}";
            sRule4.ArgumentScaleType = ScaleType.Qualitative;

            sUCL.Points.Clear();
            sUCL.ArgumentScaleType = ScaleType.Qualitative;

            sCL.Points.Clear();
            sCL.ArgumentScaleType = ScaleType.Qualitative;

            sLCL.Points.Clear();
            sLCL.ArgumentScaleType = ScaleType.Qualitative;
        }

        // P차트용 데이터 설정
        public void setDataForPChart(DataTable dtData, String colLabel, String colGroupCount, String colOccurCount)
        {
            this.setData(SpcChart.scP, dtData, colLabel, colGroupCount, colOccurCount);
        }

        // NP차트용 데이터 설정
        public void setDataForNPChart(DataTable dtData, String colLabel, String colGroupCount, String colOccurCount)
        {
            this.setData(SpcChart.scNP, dtData, colLabel, colGroupCount, colOccurCount);
        }

        // C차트용 데이터 설정
        public void setDataForCChart(DataTable dtData, String colLabel, String colOccurCount)
        {
            this.setData(SpcChart.scC, dtData, colLabel, string.Empty, colOccurCount);
        }

        // U차트용 데이터 설정
        public void setDataForUChart(DataTable dtData, String colLabel, String colGroupCount, String colOccurCount)
        {
            this.setData(SpcChart.scU, dtData, colLabel, colGroupCount, colOccurCount);
        }

        // P, NP, C, U차트용 데이터설정
        private void setData(SpcChart spcChart, DataTable dtData, String colLabel, String colGroupCount, String colOccurCount)
        {
            // 차트초기화
            this.initSeries();

            // 계수형 차트종류
            this.spcChart = spcChart;

            try
            {
                // 타이틀에 대한 처리 (안보이도록)
                foreach (ChartTitle chartTitle in this.chartAttributes.Titles)
                {
                    chartTitle.Visibility = DevExpress.Utils.DefaultBoolean.False;
                }

                // 차트 범례 안보이도록
                this.chartAttributes.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

                // 차트 데이터 초기화
                this.chartAttributes.Series.Clear();

                // 타점 인덱스
                int pointIndex = 0;

                // 검사수, 결점수, 불량률
                int countOfInspect = 0;
                int countOfDefect = 0;
                double dValue = double.NaN;

                // 최대최소
                double dMin = 0, dMax = 0;

                // 관리선 값
                double dUCL = double.NaN, dCL = double.NaN, dLCL = double.NaN;

                // P Bar
                double dPBar = double.NaN;

                // SeriesPoint 변수
                SeriesPoint sp = null, spLastUcl = null, spLastLcl = null, spLastCl = null;

                // CL 계산
                switch (spcChart)
                {
                    case SpcChart.scP:
                        dCL = getPbar(dtData, colGroupCount, colOccurCount);
                        break;
                    case SpcChart.scNP:
                        dPBar = getPbar(dtData, colGroupCount, colOccurCount);
                        break;
                    case SpcChart.scC:
                        dCL = getCbar(dtData, colOccurCount);
                        break;
                    case SpcChart.scU:
                        dCL = getUbar(dtData, colGroupCount, colOccurCount);
                        break;
                    default:
                        return;
                }

                ///////////////////////////////////////////////////////////////////////
                // 차트 데이터 바인딩
                foreach (DataRow dr in dtData.Rows)
                {
                    // 측정값
                    try
                    {
                        if (!String.IsNullOrEmpty(colGroupCount))
                        {
                            countOfInspect = Convert.ToInt32(dr[colGroupCount]);
                        }

                        countOfDefect = Convert.ToInt32(dr[colOccurCount]);
                    }
                    catch
                    {
                        continue;
                    }

                    // UCL, LCL계산
                    switch (spcChart)
                    {
                        case SpcChart.scP:
                            dUCL = dCL + 3 * Math.Sqrt(dCL * (1 - dCL) / countOfInspect);
                            dLCL = dCL - 3 * Math.Sqrt(dCL * (1 - dCL) / countOfInspect);
                            dValue = Math.Round((double) countOfDefect / countOfInspect, positionOfDeciaml);
                            break;
                        case SpcChart.scNP:
                            dCL = dPBar * countOfInspect;
                            dUCL = dCL + 3 * Math.Sqrt(countOfInspect * dPBar * (1 - dPBar));
                            dLCL = dCL - 3 * Math.Sqrt(countOfInspect * dPBar * (1 - dPBar));
                            if (dLCL < 0) dLCL = 0;
                            dValue = countOfDefect;
                            break;
                        case SpcChart.scC:
                            dUCL = dCL + 3 * Math.Sqrt(dCL);
                            dLCL = dCL - 3 * Math.Sqrt(dCL);
                            if (dLCL < 0) dLCL = 0;
                            dValue = countOfDefect;
                            break;
                        case SpcChart.scU:
                            dUCL = dCL + 3 * Math.Sqrt(dCL / countOfInspect);
                            dLCL = dCL - 3 * Math.Sqrt(dCL / countOfInspect);
                            dValue = Math.Round((double)countOfDefect / countOfInspect, positionOfDeciaml);
                            break;
                        default:
                            return;
                    }

                    if (pointIndex < 1)
                    {
                        dMin = dValue;
                        dMax = dValue;
                    }

                    // 최대.최소 계산
                    dMax = dMax < dValue ? dValue : dMax;
                    dMin = dMin > dValue ? dValue : dMin;

                    // 최대.최소 계산
                    dMax = dMax < dUCL ? dUCL : dMax;
                    dMin = dMin > dLCL ? dLCL : dMin;

                    for (int i = 0; i < 2; i++)
                    {
                        // X축 라벨
                        string strLabel = string.Empty;
                        if (i == 1) strLabel = dr[colLabel].ToString();
                        else strLabel = dr[colLabel].ToString() + "&" + i.ToString();

                        if (i == 1)
                        {
                            // 데이터 바인딩
                            sp = new SeriesPoint(strLabel, dValue);
                            this.sValue.Points.Add(sp);
                        }

                        // 관리선 바인딩
                        //dUCL = Math.Round(dUCL, positionOfDeciaml);
                        sp = new SeriesPoint(strLabel, Math.Round(dUCL, positionOfDeciaml));
                        spLastUcl = sp;
                        this.sUCL.Points.Add(sp);

                        //dCL = Math.Round(dCL, positionOfDeciaml);
                        sp = new SeriesPoint(strLabel, Math.Round(dCL, positionOfDeciaml));
                        spLastCl = sp;
                        this.sCL.Points.Add(sp);

                        //dLCL = Math.Round(dLCL, positionOfDeciaml);
                        sp = new SeriesPoint(strLabel, Math.Round(dLCL, positionOfDeciaml));
                        spLastLcl = sp;
                        this.sLCL.Points.Add(sp);

                        if (i == 1)
                        {
                            // 4 TrendRule 체크
                            string ruleResult = this.trendRule.addPointValue(dValue, dLCL, dCL, dUCL);
                            if (ruleResult.Contains("1")) sRule1.Points.Add(new SeriesPoint(strLabel, dValue));
                            //if (ruleResult.Contains("2")) sRule2.Points.Add(new SeriesPoint(strLabel, dValue));
                            //if (ruleResult.Contains("3")) sRule3.Points.Add(new SeriesPoint(strLabel, dValue));
                            //if (ruleResult.Contains("4")) sRule4.Points.Add(new SeriesPoint(strLabel, dValue));
                        }
                    }

                    //// X축 라벨
                    //string strLabel = string.Empty;
                    //strLabel = dr[colLabel].ToString();

                    //// 데이터 바인딩
                    //sp = new SeriesPoint(strLabel, dValue);
                    //this.sValue.Points.Add(sp);

                    //// 관리선 바인딩
                    ////dUCL = Math.Round(dUCL, positionOfDeciaml);
                    //sp = new SeriesPoint(strLabel, Math.Round(dUCL, positionOfDeciaml));
                    //spLastUcl = sp;
                    //this.sUCL.Points.Add(sp);

                    ////dCL = Math.Round(dCL, positionOfDeciaml);
                    //sp = new SeriesPoint(strLabel, Math.Round(dCL, positionOfDeciaml));
                    //spLastCl = sp;
                    //this.sCL.Points.Add(sp);

                    ////dLCL = Math.Round(dLCL, positionOfDeciaml);
                    //sp = new SeriesPoint(strLabel, Math.Round(dLCL, positionOfDeciaml));
                    //spLastLcl = sp;
                    //this.sLCL.Points.Add(sp);

                    // 타점 인덱스 증가
                    pointIndex++;
                }

                // 마지막 관리선에만 라벨 보이도록
                spLastLcl.Tag = "Show";
                spLastCl.Tag = "Show";
                spLastUcl.Tag = "Show";

                // 차트에 데이타 반영
                this.chartAttributes.Series.AddRange(new Series[] { sValue, sUCL, sCL, sLCL, sRule1, sRule2, sRule3, sRule4 });

                // 데이터 타점에 대한 모양
                ((LineSeriesView)sValue.View).Color = Color.Black;
                ((LineSeriesView)sValue.View).LineStyle.Thickness = 2;
                ((PointSeriesView)sValue.View).PointMarkerOptions.Size = 6;
                ((LineSeriesView)sValue.View).LineMarkerOptions.Size = 6;
                ((LineSeriesView)sValue.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;

                // 관리선 모양
                ((LineSeriesView)sLCL.View).LineStyle.DashStyle = DashStyle.Solid;
                ((LineSeriesView)sCL.View).LineStyle.DashStyle = DashStyle.DashDotDot;
                ((LineSeriesView)sUCL.View).LineStyle.DashStyle = DashStyle.Solid;

                // LCL
                ((LineSeriesView)sLCL.View).LineMarkerOptions.Size = 1;
                ((LineSeriesView)sLCL.View).LineStyle.Thickness = 2;
                ((LineSeriesView)sLCL.View).Color = Color.Blue;
                ((LineSeriesView)sLCL.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
                ((LineSeriesView)sLCL.View).LineMarkerOptions.Kind = MarkerKind.Plus;
                sLCL.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sLCL.Visible = false;

                // CL
                ((LineSeriesView)sCL.View).LineMarkerOptions.Size = 1;
                ((LineSeriesView)sCL.View).LineStyle.Thickness = 2;
                ((LineSeriesView)sCL.View).Color = Color.Black;
                ((LineSeriesView)sCL.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
                ((LineSeriesView)sCL.View).LineMarkerOptions.Kind = MarkerKind.Plus;
                sCL.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                // UCL
                ((LineSeriesView)sUCL.View).LineMarkerOptions.Size = 1;
                ((LineSeriesView)sUCL.View).LineStyle.Thickness = 2;
                ((LineSeriesView)sUCL.View).Color = Color.Blue;
                ((LineSeriesView)sUCL.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
                ((LineSeriesView)sUCL.View).LineMarkerOptions.Kind = MarkerKind.Plus;
                sUCL.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                // 측정값 색상
                ((LineSeriesView)sValue.View).Color = Color.Black;

                // Trend Rule 색상 및 모양
                ((PointSeriesView)sRule1.View).Color = Color.Red;
                ((PointSeriesView)sRule2.View).Color = Color.Red;
                ((PointSeriesView)sRule3.View).Color = Color.Red;
                ((PointSeriesView)sRule4.View).Color = Color.Red;

                ((PointSeriesView)sRule1.View).PointMarkerOptions.Size = 6;
                ((PointSeriesView)sRule2.View).PointMarkerOptions.Size = 6;
                ((PointSeriesView)sRule3.View).PointMarkerOptions.Size = 6;
                ((PointSeriesView)sRule4.View).PointMarkerOptions.Size = 6;

                sRule1.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule2.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule3.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule4.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                // 차트 Y축 범위
                if (!(dMin == 0 && dMax == 0))
                {
                    if (dMin != dMax)
                    {
                        double dRange = dMax - dMin;
                        ((XYDiagram)chartAttributes.Diagram).AxisY.WholeRange.SetMinMaxValues(dMin - dRange * 0.1, dMax + dRange * 0.15);
                    }
                    else
                    {
                        ((XYDiagram)chartAttributes.Diagram).AxisY.WholeRange.SetMinMaxValues(dMin * 0.9, dMax * 1.15);
                    }
                }

                // spcChartFeature.CountOfXPoint 보다 타점이 많은 경우
                if (this.CountOfXPoint > 1 && pointIndex  > this.CountOfXPoint)
                {
                    ((XYDiagram)chartAttributes.Diagram).EnableAxisXScrolling = true;
                    ((XYDiagram)chartAttributes.Diagram).DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.True;
                    ((XYDiagram)chartAttributes.Diagram).DefaultPane.ScrollBarOptions.XAxisScrollBarVisible = true;
                    ((XYDiagram)chartAttributes.Diagram).DefaultPane.ScrollBarOptions.BackColor = Color.WhiteSmoke;
                    ((XYDiagram)chartAttributes.Diagram).DefaultPane.ScrollBarOptions.BarColor = Color.SteelBlue;
                    ((XYDiagram)chartAttributes.Diagram).DefaultPane.ScrollBarOptions.BarThickness = 15;
                    //((XYDiagram)chartAttributes.Diagram).AxisX.Range.MaxValueInternal = this.CountOfXPoint;
                }

                // Y축 스크롤 및 Zoom 여부
                ((XYDiagram)chartAttributes.Diagram).EnableAxisYZooming = this.enableYAxisZoomAndScroll;
                ((XYDiagram)chartAttributes.Diagram).EnableAxisYScrolling = this.enableYAxisZoomAndScroll;
                if (this.enableYAxisZoomAndScroll)
                {
                    ((XYDiagram)chartAttributes.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.True;
                }
                else
                {
                    ((XYDiagram)chartAttributes.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
                }
                ((XYDiagram)chartAttributes.Diagram).DefaultPane.ScrollBarOptions.YAxisScrollBarVisible = true;
                ((XYDiagram)chartAttributes.Diagram).DefaultPane.ScrollBarOptions.BackColor = Color.WhiteSmoke;
                ((XYDiagram)chartAttributes.Diagram).DefaultPane.ScrollBarOptions.BarColor = Color.SteelBlue;
                ((XYDiagram)chartAttributes.Diagram).DefaultPane.ScrollBarOptions.BarThickness = 15;

                // X,Y축 라벨 표시
                ((XYDiagram)chartAttributes.Diagram).AxisX.Label.Visible = this.showXAxisLabel;
                ((XYDiagram)chartAttributes.Diagram).AxisY.Label.Visible = this.showYAxisLabel;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Attributes Chart", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // P, NP관리도에서 CL 계산에 이용
        public double getPbar(DataTable dtData, String colGroupCount, String colOccurCount)
        {
            double pBar = double.NaN;

            int sumOfInspect = 0;
            int sumOfDefect = 0;

            foreach (DataRow dr in dtData.Rows)
            {
                try
                {
                    sumOfInspect += Convert.ToInt32(dr[colGroupCount]);
                    sumOfDefect += Convert.ToInt32(dr[colOccurCount]);
                }
                catch
                {
                    continue;
                }
            }

            pBar = sumOfDefect / (double) sumOfInspect;

            return pBar;
        }

        // C관리도에서 CL로 이용
        public double getCbar(DataTable dtData, String colOccurCount)
        {
            double cBar = double.NaN;

            int sumOfDefect = 0;
            int countOfGroup = 0;

            foreach (DataRow dr in dtData.Rows)
            {
                try
                {
                    sumOfDefect += Convert.ToInt32(dr[colOccurCount]);
                    countOfGroup++;
                }
                catch
                {
                    continue;
                }
            }

            cBar = sumOfDefect / (double)countOfGroup;

            return cBar;
        }

        // U관리도에서 CL로 이용
        public double getUbar(DataTable dtData, String colGroupCount, String colOccurCount)
        {
            return this.getPbar(dtData, colGroupCount, colOccurCount);
        }

        // 라인(스펙, 관리선)의 끝에만 라벨이 보이도록
        private void chartAttributes_CustomDrawSeriesPoint(object sender, CustomDrawSeriesPointEventArgs e)
        {
            if (e.Series.Name == "ucl" || e.Series.Name == "lcl" || e.Series.Name == "cl")
            {
                if (e.SeriesPoint.Tag == null)
                {
                    e.LabelText = string.Empty;
                }
            }
        }

        // 마우스 오버된 SeriesPoint 잡기
        private void chartAttributes_ObjectSelected(object sender, HotTrackEventArgs e)
        {
            if (e.HitInfo.InSeries)
            {
                if (e.HitInfo.SeriesPoint != null)
                {
                    this.dclickPoint = e.HitInfo.SeriesPoint;
                }
            }
        }

        // 더블클릭
        private void chartAttributes_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (this.dclickPoint != null)
            {
                if (this.ChartDoubleClick != null)
                {
                    this.ChartDoubleClick();
                    this.dclickPoint = null;
                }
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
                Solva.Framework.Comm.ChartSave.saveToFile(this.chartAttributes, sfd.FileName);
            }
        }

        private void copyClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Solva.Framework.Comm.ChartSave.saveToClipBoard(this.chartAttributes);
        }

        #endregion

        // 늘려진 X축 라벨에 대한 숨기기
        private void chartAttributes_CustomDrawAxisLabel(object sender, CustomDrawAxisLabelEventArgs e)
        {
            if (e.Item.Axis.Name == "Primary AxisX")
            {
                if (e.Item.Text.IndexOf("&") > 0)
                {
                    e.Item.Text = "";
                }
            }
        }

    }   // end of class

}   // end of namespace
