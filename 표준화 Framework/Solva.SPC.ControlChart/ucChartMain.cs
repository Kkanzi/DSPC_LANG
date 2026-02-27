
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using System.Collections.Generic;
using Customer.Framework.Data;
using DevExpress.Utils;

namespace Solva.SPC.ControlChart
{
    // 메인차트 : XBar, X
    public partial class ucChartMain : UserControl
    {
        //1
        // 이벤트
        public event ChartDoubleClickEventHandler ChartDoubleClick;

        ///////////////////////////////////////////////////////////////////
        // Summary 데이터
        ///////////////////////////////////////////////////////////////////
        // No (System.Int32));
        // XLabel (System.String));
        // XDate (System.String));
        // X (System.Decimal));
        // Rs (System.Decimal));
        // XBar (System.Decimal));
        // R (System.Decimal));
        // S (System.Decimal));
        // Sum (System.Decimal));
        // Min (System.Decimal));
        // Max (System.Decimal));
        // Count (System.Int32));

        DataTable summaryData = null;
        public DataTable dtOrgData = null;

        ///////////////////////////////////////////////////////////////////
        // 차트 종류
        SpcChart spcChart;
        private string _strResult = "";
        // 데브차트
        public ChartControl DevChart
        {
            get { return this.chartMain; }
        }

        ///////////////////////////////////////////////////////////////////
        // Spec 데이터
        // specData 규격 : SpecDate(DateTime), Usl(decimal), Lsl(decimal)
        DataTable specData = null;

        ///////////////////////////////////////////////////////////////////
        // ControlLine 데이터
        // controlLineData 규격 : ControlLineDate(DateTime), UclMain(decimal), ClMain(decimal), LclMain(decimal), 
        //                                                   UclSub(decimal), ClSub(decimal), LclSub(decimal)
        DataTable controlLineData = null;

        ///////////////////////////////////////////////////////////////////
        // 관리용, 해석용 여부
        public ChartKind chartKind = ChartKind.chartInterpret;
        public ControlLine controlLine;
        public InspectionSelectInfo info;  

        public bool isTrendChart = false;

        #region 차트 옵션

        // 스펙 보이기 여부
        private bool showSpecLine = true;
        public bool ShowSpecLine
        {
            get { return showSpecLine; }
            set
            {
                showSpecLine = value;
                this.sUSL.Visible = showSpecLine;
                this.sLSL.Visible = showSpecLine;
            }
        }

        // 시그마존 보이기 여부
        private bool showSigmaZone = false;
        public bool ShowSigmaZone
        {
            get { return showSigmaZone; }
            set
            {
                showSigmaZone = value;
                sZone3L.Visible = showSigmaZone;
                sZone2L.Visible = showSigmaZone;
                sZone1L.Visible = showSigmaZone;
                sZone1U.Visible = showSigmaZone;
                sZone2U.Visible = showSigmaZone;
                sZone3U.Visible = showSigmaZone;
            }
        }

        // 8 Trend Rule 보이기 여부
        private bool showTrendRule0 = false;
        //public bool ShowTrendRule0
        //{
        //    get { return ShowTrendRule0; }
        //    set
        //    {
        //        ShowTrendRule0 = value;
        //        sRule0.Visible = ShowTrendRule0;
        //    }
        //}

        private bool showTrendRule1 = false;
        public bool ShowTrendRule1
        {
            get { return showTrendRule1; }
            set
            {
                showTrendRule1 = value;
                sRule1.Visible = showTrendRule1;
            }
        }

        private bool showTrendRule2 = false;
        public bool ShowTrendRule2
        {
            get { return showTrendRule2; }
            set
            {
                showTrendRule2 = value;
                sRule2.Visible = showTrendRule2;
            }
        }

        private bool showTrendRule3 = false;
        public bool ShowTrendRule3
        {
            get { return showTrendRule3; }
            set
            {
                showTrendRule3 = value;
                sRule3.Visible = showTrendRule3;
            }
        }

        private bool showTrendRule4 = false;
        public bool ShowTrendRule4
        {
            get { return showTrendRule4; }
            set
            {
                showTrendRule4 = value;
                sRule4.Visible = showTrendRule4;
            }
        }

        private bool showTrendRule5 = false;
        public bool ShowTrendRule5
        {
            get { return showTrendRule5; }
            set
            {
                showTrendRule5 = value;
                sRule5.Visible = showTrendRule5;
            }
        }

        private bool showTrendRule6 = false;
        public bool ShowTrendRule6
        {
            get { return showTrendRule6; }
            set
            {
                showTrendRule6 = value;
                sRule6.Visible = showTrendRule6;
            }
        }

        private bool showTrendRule7 = false;
        public bool ShowTrendRule7
        {
            get { return showTrendRule7; }
            set
            {
                showTrendRule7 = value;
                sRule7.Visible = showTrendRule7;
            }
        }

        private bool showTrendRule8 = false;
        public bool ShowTrendRule8
        {
            get { return showTrendRule8; }
            set
            {
                showTrendRule8 = value;
                sRule8.Visible = showTrendRule8;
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
                if (chartMain == null || (XYDiagram)chartMain.Diagram == null) return;
                enableYAxisZoomAndScroll = value;
                ((XYDiagram)chartMain.Diagram).EnableAxisYZooming = value;
                ((XYDiagram)chartMain.Diagram).EnableAxisYScrolling = value;
                if (value)
                {
                    ((XYDiagram)chartMain.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.True;
                }
                else
                {
                    ((XYDiagram)chartMain.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
                }
            }
        }

        private bool enableXAxisZoomAndScroll = false;
        public bool EnableXAxisZoomAndScroll
        {
            get { return enableXAxisZoomAndScroll; }
            set
            {
                if (chartMain == null || (XYDiagram)chartMain.Diagram == null) return;
                enableXAxisZoomAndScroll = value;
                ((XYDiagram)chartMain.Diagram).EnableAxisXZooming = value;
                ((XYDiagram)chartMain.Diagram).EnableAxisXScrolling = value;
                if (value)
                {
                    ((XYDiagram)chartMain.Diagram).DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.True;
                }
                else
                {
                    ((XYDiagram)chartMain.Diagram).DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.False;
                }
            }
        }

        //private bool showChangeControlLine = false;
        //public bool ShowChangeControlLine
        //{
        //    get { return showChangeControlLine; }
        //    set
        //    {
        //        showChangeControlLine = value;
        //        foreach (ConstantLine constline in changeControlLine)
        //        {
        //            constline.Visible = value;
        //        }
        //    }
        //}

        public bool ShowLegend
        {
            get => chartMain.Legend.Visibility == DefaultBoolean.True;
            set => chartMain.Legend.Visibility =
                value ? DefaultBoolean.True
                      : DefaultBoolean.False;
        }

        public LegendAlignmentHorizontal LegendAlignmentHorizontal
        {
            get { return chartMain.Legend.AlignmentHorizontal; }
            set
            {
                chartMain.Legend.AlignmentHorizontal = value;
            }
        }

        public void showLabel(bool show = true)
        {
            var visibility = show
                ? DefaultBoolean.True
                : DefaultBoolean.False;

            sUCL.Label.LineVisibility = visibility;
            sCL.Label.LineVisibility = visibility;
            sLCL.Label.LineVisibility = visibility;

            sUSL.Label.LineVisibility = visibility;
            sLSL.Label.LineVisibility = visibility;
        }

        // 차트회전
        public bool RotateChart
        {
            set { ((XYDiagram)chartMain.Diagram).Rotated = value; }
        }

        #endregion

        #region 차트 데이터 정의

        Series sValue = new Series("value", ViewType.Line); // 측정값        
#if true //!DEBUG
        Series sRule0 = new Series("0", ViewType.Point);    // Rule 0 : 스펙아웃
#endif
        Series sRule1 = new Series("1", ViewType.Point);    // Rule 1 : 관리이탈
        Series sRule2 = new Series("2", ViewType.Point);    // Rule 2
        Series sRule3 = new Series("3", ViewType.Point);    // Rule 3
        Series sRule4 = new Series("4", ViewType.Point);    // Rule 4
        Series sRule5 = new Series("5", ViewType.Point);    // Rule 5
        Series sRule6 = new Series("6", ViewType.Point);    // Rule 6
        Series sRule7 = new Series("7", ViewType.Point);    // Rule 7
        Series sRule8 = new Series("8", ViewType.Point);    // Rule 8

        Series sUCL = new Series("ucl", ViewType.Line);     // UCL
        Series sCL = new Series("cl", ViewType.Line);     // CL
        Series sLCL = new Series("lcl", ViewType.Line);     // LCL

        Series sUSL = new Series("usl", ViewType.Line);     // USL
        Series sLSL = new Series("lsl", ViewType.Line);     // LSL

        Series sZone1U = new Series("+1 Sigma", ViewType.RangeArea); // Upper 1Sigma Zone
        Series sZone2U = new Series("+2 Sigma", ViewType.RangeArea); // Upper 2Sigma Zone
        Series sZone3U = new Series("+3 Sigma", ViewType.RangeArea); // Upper 3Sigma Zone
        Series sZone1L = new Series("-1 Sigma", ViewType.RangeArea); // Lower 1Sigma Zone
        Series sZone2L = new Series("-2 Sigma", ViewType.RangeArea); // Lower 2Sigma Zone
        Series sZone3L = new Series("-3 Sigma", ViewType.RangeArea); // Lower 3Sigma Zone

        //List<ConstantLine> changeControlLine = new List<ConstantLine>();

#endregion

        // 더블클릭시 시리즈포인트
        public SeriesPoint dclickPoint = null;
        public Series clickpoint = null;

        public bool ShowTitle = true;

        public string TitleColor = "blue";

        // 생성자
        public ucChartMain()
        {
            InitializeComponent();
            this.initSeries();
        }

       

        // 차트 Seriese 초기화
        private void initSeries()
        {
            sValue.Points.Clear();
            sValue.ArgumentScaleType = ScaleType.Qualitative;

#if true //!DEBUG
            sRule0.Points.Clear();
            sRule0.Label.TextPattern = "{S}";
            sRule0.ArgumentScaleType = ScaleType.Qualitative;
#endif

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

            sRule5.Points.Clear();
            sRule5.Label.TextPattern = "{S}";
            sRule5.ArgumentScaleType = ScaleType.Qualitative;

            sRule6.Points.Clear();
            sRule6.Label.TextPattern = "{S}";
            sRule6.ArgumentScaleType = ScaleType.Qualitative;

            sRule7.Points.Clear();
            sRule7.Label.TextPattern = "{S}";
            sRule7.ArgumentScaleType = ScaleType.Qualitative;

            sRule8.Points.Clear();
            sRule8.Label.TextPattern = "{S}";
            sRule8.ArgumentScaleType = ScaleType.Qualitative;

            sUCL.Points.Clear();
            sUCL.ArgumentScaleType = ScaleType.Qualitative;

            sCL.Points.Clear();
            sCL.ArgumentScaleType = ScaleType.Qualitative;

            sLCL.Points.Clear();
            sLCL.ArgumentScaleType = ScaleType.Qualitative;

            sUSL.Points.Clear();
            sUSL.ArgumentScaleType = ScaleType.Qualitative;

            sLSL.Points.Clear();
            sLSL.ArgumentScaleType = ScaleType.Qualitative;

            sZone1U.Points.Clear();
            sZone1U.ArgumentScaleType = ScaleType.Qualitative;
            sZone2U.Points.Clear();
            sZone2U.ArgumentScaleType = ScaleType.Qualitative;
            sZone3U.Points.Clear();
            sZone3U.ArgumentScaleType = ScaleType.Qualitative;
            sZone1L.Points.Clear();
            sZone1L.ArgumentScaleType = ScaleType.Qualitative;
            sZone2L.Points.Clear();
            sZone2L.ArgumentScaleType = ScaleType.Qualitative;
            sZone3L.Points.Clear();
            sZone3L.ArgumentScaleType = ScaleType.Qualitative;
        }

        public void ShowZoneLegend(bool show)
        {
            sZone1U.ShowInLegend = show;
            sZone2U.ShowInLegend = show;
            sZone3U.ShowInLegend = show;

            sZone1L.ShowInLegend = show;
            sZone2L.ShowInLegend = show;
            sZone3L.ShowInLegend = show;
        }

        ///////////////////////////////////////////////////
        public void DrawChartMain(SpcChart spcChart, ChartKind chartKind, DataTable summaryData, DataTable specData, DataTable controlLineData, ControlLine controlLine, InspectionSelectInfo info)
        {
            isTrendChart = false;

            // 차트 종류
            this.spcChart = spcChart;

            ////////////////////////////////////////////////
            // 할당
            this.summaryData = summaryData;
            this.specData = specData;
            this.controlLineData = controlLineData;
            this.controlLine = controlLine;
            this.chartKind = chartKind;
            this.info = info;

            ////////////////////////////////////////////////
            // 그리기
            this.drawChart();

        }

        public void DrawChartMain(SpcChart spcChart, ChartKind chartKind, DataTable summaryData, DataTable specData, DataTable controlLineData, ControlLine controlLine, InspectionSelectInfo info, out string strResult)
        {
            isTrendChart = false;

            strResult = "";
            // 차트 종류
            this.spcChart = spcChart;

            ////////////////////////////////////////////////
            // 할당
            this.summaryData = summaryData;
            this.specData = specData;
            this.controlLineData = controlLineData;
            this.controlLine = controlLine;
            this.chartKind = chartKind;
            this.info = info;

            ////////////////////////////////////////////////
            // 그리기
            _strResult = "";

            this.drawChart();

            strResult = _strResult;

        }


        public void DrawChartMain(SpcChart spcChart, ChartKind chartKind, DataTable summaryData, DataTable specData, DataTable orgdata)
        {
            isTrendChart = true;

            // 차트 종류
            this.spcChart = spcChart;

            ////////////////////////////////////////////////
            // 할당
            this.summaryData = summaryData;
            this.specData = specData;
            this.chartKind = chartKind;
            this.dtOrgData = orgdata;

            ////////////////////////////////////////////////
            // 그리기
            _strResult = "";

            this.drawTrendChart();
        }

        public void clearChart()
        {
            this.chartMain.Series.Clear();
        }

        ///////////////////////////////////////////////////
        // 그리기
        public void drawChart()
        {
            // 차트초기화
            this.initSeries();

            try
            {
                double dXBase;
                double dxLowDist;
                double dXHighDist;


#region 차트 타입

                if (this.chartMain.Titles.Count > 0)
                    this.chartMain.Titles.RemoveAt(0);

                if (ShowTitle)
                {
                    // Create chart titles.
                    ChartTitle chartTitle1 = new ChartTitle();

                    string chartTypeName = string.Empty;
                    switch (this.spcChart)
                    {
                        case SpcChart.scXBarsNew:
                        case SpcChart.scXBarR:
                        case SpcChart.scXbarS: chartTypeName = "XBar"; break;
                        case SpcChart.scXRsNew:
                        case SpcChart.scXRs: chartTypeName = "X"; break;
                        default: chartTypeName = "XBar"; break;
                    }

                    chartTitle1.Text = string.Format("<color=" + TitleColor + ">{0} {1}</color>", chartTypeName, MultiLanguageInfo.Info.GetTranslatedWord("관리도")); //+LangLib.GetString("SPC000071", strLang) + "</color>"; //R 관리도

                    // Define the alignment of the titles.
                    chartTitle1.Alignment = StringAlignment.Near;

                    // Place the titles where it's required.
                    chartTitle1.Dock = ChartTitleDockStyle.Top;

                    // Customize a title's appearance.
                    //chartTitle1.Antialiasing = true;
                    chartTitle1.Font = new Font("맑은고딕", 8, FontStyle.Bold);
                    chartTitle1.TextColor = Color.Red;
                    chartTitle1.Indent = 10;
                    // Add the titles to the chart.
                    this.chartMain.Titles.Add(chartTitle1);
                    chartTitle1 = null;
                }

                // 차트 범례 안보이도록
                //this.chartMain.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

                this.chartMain.Series.BeginUpdate();

                // 차트 데이터 초기화
                this.chartMain.Series.Clear();

                // 데이터 타점에 대한 모양
                ((LineSeriesView)sValue.View).Color = Color.Black;
                ((LineSeriesView)sValue.View).LineStyle.Thickness = 2;
                ((PointSeriesView)sValue.View).PointMarkerOptions.Size = 6;
                ((LineSeriesView)sValue.View).LineMarkerOptions.Size = 6;
                ((LineSeriesView)sValue.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;

                // 스펙선 모양
                // LSL
                ((LineSeriesView)sLSL.View).LineMarkerOptions.Size = 1;
                ((LineSeriesView)sLSL.View).LineStyle.Thickness = 3;
                ((LineSeriesView)sLSL.View).Color = Color.Red;
                ((LineSeriesView)sLSL.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
                ((LineSeriesView)sLSL.View).LineMarkerOptions.Kind = MarkerKind.Plus;
                sLSL.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                // USL
                ((LineSeriesView)sUSL.View).LineMarkerOptions.Size = 1;
                ((LineSeriesView)sUSL.View).LineStyle.Thickness = 3;
                ((LineSeriesView)sUSL.View).Color = Color.Red;
                ((LineSeriesView)sUSL.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
                ((LineSeriesView)sUSL.View).LineMarkerOptions.Kind = MarkerKind.Plus;
                sUSL.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;


                // 관리선 모양
                if (this.chartKind == ChartKind.chartInterpret) // 해석용
                {
                    ((LineSeriesView)sLCL.View).LineStyle.DashStyle = DashStyle.Dot;
                    ((LineSeriesView)sCL.View).LineStyle.DashStyle = DashStyle.Dot;
                    ((LineSeriesView)sUCL.View).LineStyle.DashStyle = DashStyle.Dot;
                }
                else // 관리용
                {
                    ((LineSeriesView)sLCL.View).LineStyle.DashStyle = DashStyle.DashDotDot;
                    ((LineSeriesView)sCL.View).LineStyle.DashStyle = DashStyle.DashDotDot;
                    ((LineSeriesView)sUCL.View).LineStyle.DashStyle = DashStyle.DashDotDot;
                }

                // LCL
                ((LineSeriesView)sLCL.View).LineMarkerOptions.Size = 1;
                ((LineSeriesView)sLCL.View).LineStyle.Thickness = 3;
                ((LineSeriesView)sLCL.View).Color = Color.Blue;
                ((LineSeriesView)sLCL.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
                ((LineSeriesView)sLCL.View).LineMarkerOptions.Kind = MarkerKind.Plus;
                sLCL.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                // CL
                ((LineSeriesView)sCL.View).LineMarkerOptions.Size = 1;
                ((LineSeriesView)sCL.View).LineStyle.Thickness = 3;
                ((LineSeriesView)sCL.View).Color = Color.Black;
                ((LineSeriesView)sCL.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
                ((LineSeriesView)sCL.View).LineMarkerOptions.Kind = MarkerKind.Plus;

                // UCL
                ((LineSeriesView)sUCL.View).LineMarkerOptions.Size = 1;
                ((LineSeriesView)sUCL.View).LineStyle.Thickness = 3;
                ((LineSeriesView)sUCL.View).Color = Color.Blue;
                ((LineSeriesView)sUCL.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
                ((LineSeriesView)sUCL.View).LineMarkerOptions.Kind = MarkerKind.Plus;
                sUCL.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                // 측정값 색상
                ((LineSeriesView)sValue.View).Color = Color.Black;

                // Trend Rule 색상 및 모양
#if true //!DEBUG
                ((PointSeriesView)sRule0.View).Color = Color.Red;
#endif
                ((PointSeriesView)sRule1.View).Color = Color.Red;
                ((PointSeriesView)sRule2.View).Color = Color.Red;
                ((PointSeriesView)sRule3.View).Color = Color.Red;
                ((PointSeriesView)sRule4.View).Color = Color.Red;
                ((PointSeriesView)sRule5.View).Color = Color.Red;
                ((PointSeriesView)sRule6.View).Color = Color.Red;
                ((PointSeriesView)sRule7.View).Color = Color.Red;
                ((PointSeriesView)sRule8.View).Color = Color.Red;
#if true //!DEBUG
                ((PointSeriesView)sRule0.View).PointMarkerOptions.Size = 15;
#endif
                ((PointSeriesView)sRule1.View).PointMarkerOptions.Size = 15;
                ((PointSeriesView)sRule2.View).PointMarkerOptions.Size = 15;
                ((PointSeriesView)sRule3.View).PointMarkerOptions.Size = 15;
                ((PointSeriesView)sRule4.View).PointMarkerOptions.Size = 15;
                ((PointSeriesView)sRule5.View).PointMarkerOptions.Size = 15;
                ((PointSeriesView)sRule6.View).PointMarkerOptions.Size = 15;
                ((PointSeriesView)sRule7.View).PointMarkerOptions.Size = 15;
                ((PointSeriesView)sRule8.View).PointMarkerOptions.Size = 15;

#if true //!DEBUG
                sRule0.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
#endif
                sRule1.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule2.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule3.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule4.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule5.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule6.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule7.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule8.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                // Zone 데이터 색상 및 모양
                ((RangeAreaSeriesView)sZone3L.View).Color = Color.Red;
                ((RangeAreaSeriesView)sZone2L.View).Color = Color.Yellow;
                ((RangeAreaSeriesView)sZone1L.View).Color = Color.Green;
                ((RangeAreaSeriesView)sZone1U.View).Color = Color.Green;
                ((RangeAreaSeriesView)sZone2U.View).Color = Color.Yellow;
                ((RangeAreaSeriesView)sZone3U.View).Color = Color.Red;

                ((RangeAreaSeriesView)sZone3L.View).Transparency = 200;
                ((RangeAreaSeriesView)sZone2L.View).Transparency = 200;
                ((RangeAreaSeriesView)sZone1L.View).Transparency = 200;
                ((RangeAreaSeriesView)sZone1U.View).Transparency = 200;
                ((RangeAreaSeriesView)sZone2U.View).Transparency = 200;
                ((RangeAreaSeriesView)sZone3U.View).Transparency = 200;

                ((PointSeriesView)sZone3L.View).PointMarkerOptions.Size = 1;
                ((PointSeriesView)sZone3L.View).PointMarkerOptions.BorderColor = Color.Transparent;
                ((PointSeriesView)sZone3L.View).PointMarkerOptions.BorderVisible = false;

                ((PointSeriesView)sZone2L.View).PointMarkerOptions.Size = 1;
                ((PointSeriesView)sZone2L.View).PointMarkerOptions.BorderColor = Color.Transparent;
                ((PointSeriesView)sZone2L.View).PointMarkerOptions.BorderVisible = false;

                ((PointSeriesView)sZone1L.View).PointMarkerOptions.Size = 1;
                ((PointSeriesView)sZone1L.View).PointMarkerOptions.BorderColor = Color.Transparent;
                ((PointSeriesView)sZone1L.View).PointMarkerOptions.BorderVisible = false;

                ((PointSeriesView)sZone1U.View).PointMarkerOptions.Size = 1;
                ((PointSeriesView)sZone1U.View).PointMarkerOptions.BorderColor = Color.Transparent;
                ((PointSeriesView)sZone1U.View).PointMarkerOptions.BorderVisible = false;

                ((PointSeriesView)sZone2U.View).PointMarkerOptions.Size = 1;
                ((PointSeriesView)sZone2U.View).PointMarkerOptions.BorderColor = Color.Transparent;
                ((PointSeriesView)sZone2U.View).PointMarkerOptions.BorderVisible = false;

                ((PointSeriesView)sZone3U.View).PointMarkerOptions.Size = 1;
                ((PointSeriesView)sZone3U.View).PointMarkerOptions.BorderColor = Color.Transparent;
                ((PointSeriesView)sZone3U.View).PointMarkerOptions.BorderVisible = false;

#endregion

                // 타점 인덱스
                int pointIndex = 0;

                // 8 Trend Rule
                SpcTrendRules trendRule = null;

                // 최대최소
                double dMin = 0, dMax = 0;

                // 스펙 값
                double dUSL = double.NaN, dLSL = double.NaN;
                double dFormerUSL = 0, dFormerLSL = 0;

                // 관리선 값
                double dUCL = double.NaN, dCL = double.NaN, dLCL = double.NaN;
                double dFormerUCL = 0, dFormerCL = 0, dFormerLCL = 0;

                ChartKind tChartKind = new ChartKind();
                ChartKind tFormerChartKind = new ChartKind();

                string tmpFormerChartCode = string.Empty;

                // SeriesPoint 변수
                SeriesPoint sp = null;

                ///////////////////////////////////////////////////////////////////////
                // 차트 데이터 바인딩
                string cartKindName = string.Empty;

                string strFirstDate = summaryData.Compute("MIN(XDATE)", string.Empty).ToString();
                string strLastDate = summaryData.Compute("MAX(XDATE)", string.Empty).ToString();
                string strCurrentManageChartYN = "N";

                DataRow[] drCompareControlLine1 = controlLineData.Select("", "ControlLineDate desc");
                if (drCompareControlLine1 != null && drCompareControlLine1.Length > 0)
                {
                    if (drCompareControlLine1[0]["OPL_YN"].ToString().Equals("Y"))
                    {
                        strCurrentManageChartYN = "Y";
                        chartKind = ChartKind.chartOpl;
                        cartKindName = MultiLanguageInfo.Info.GetTranslatedWord("고정성");
                    }
                    else if (drCompareControlLine1[0]["MANAGECHART_YN"].ToString().Equals("Y"))
                    {
                        strCurrentManageChartYN = "Y";
                        chartKind = ChartKind.chartManagement;
                        cartKindName = MultiLanguageInfo.Info.GetTranslatedWord("관리용");
                    }
                    else
                    {
                        chartKind = ChartKind.chartInterpret;
                        cartKindName = MultiLanguageInfo.Info.GetTranslatedWord("해석용");
                    }
                }
                else
                {
                    chartKind = ChartKind.chartInterpret;
                    cartKindName = MultiLanguageInfo.Info.GetTranslatedWord("해석용");
                }

                foreach (DataRow dr in summaryData.Rows)
                {
                    // X축 라벨
                    string strLabel = dr["XLabel"].ToString();

                    // 측정값
                    double dValue = 0;
                    switch (this.spcChart)
                    {
                        case SpcChart.scXBarsNew:
                        case SpcChart.scXBarR:
                        case SpcChart.scXbarS:
                            dValue = Convert.ToDouble(dr["XBar"]);
                            break;
                        case SpcChart.scXRs:
                        case SpcChart.scXRsNew:
                            dValue = Convert.ToDouble(dr["X"]);
                            break;
                    }

                    // 데이터의 최대최소
                    if (pointIndex < 1)
                    {
                        dMin = dValue;
                        dMax = dValue;
                    }
                    else
                    {
                        dMax = dMax < dValue ? dValue : dMax;
                        dMin = dMin > dValue ? dValue : dMin;
                    }

                    // 측정값 바인딩
                    dValue = Math.Round(dValue, positionOfDeciaml);
                    sValue.Points.Add(new SeriesPoint(strLabel, dValue));

                    // 관리용 해석용에 따른 스펙선과 관리선
                    string strDate = Convert.ToDateTime(dr["XDATE"]).ToString("yyyy-MM-dd HH:mm:ss");
                    DataRow[] drSpec = controlLineData.Select("SpecDate <= '" + strDate + "'", "SpecDate desc");
                    DataRow[] drControlLine = controlLineData.Select("ControlLineDate <= '" + strDate + "'", "ControlLineDate desc");

                    if (drControlLine != null && drControlLine.Length > 0)
                    {
                        if (drControlLine[0]["OPL_YN"].ToString().Equals("Y"))
                        {
                            tChartKind = ChartKind.chartOpl;
                        }
                        else if (drControlLine[0]["MANAGECHART_YN"].ToString().Equals("Y"))
                        {
                            tChartKind = ChartKind.chartManagement;
                        }
                        else
                        {
                            tChartKind = ChartKind.chartInterpret;
                        }
                    }
                    else
                    {
                        tChartKind = ChartKind.chartInterpret;
                    }


                    // 스팩상한
                    if (drSpec.Length > 0 && drSpec[0]["Usl"] != DBNull.Value)
                    {
                        //dUSL = Convert.ToDouble(drSpec[0]["Usl"].ToString());
                        double.TryParse(drSpec[0]["Usl"].ToString(), out dUSL);
                        dUSL = Math.Round(dUSL, positionOfDeciaml);
                        sp = new SeriesPoint(strLabel, dUSL);
                        if (pointIndex >= (this.summaryData.Rows.Count - 1)) sp.Tag = "Show";
                        sUSL.Points.Add(sp);

                        if (this.showSpecLine)
                        {
                            // 스펙포함 최대
                            dMax = dMax < dUSL ? dUSL : dMax;
                        }
                    }

                    // 스팩하한
                    if (drSpec.Length > 0 && drSpec[0]["Lsl"] != DBNull.Value)
                    {
                        //dLSL = Convert.ToDouble(drSpec[0]["Lsl"].ToString());
                        double.TryParse(drSpec[0]["Lsl"].ToString(), out dLSL);
                        dLSL = Math.Round(dLSL, positionOfDeciaml);
                        sp = new SeriesPoint(strLabel, dLSL);
                        if (pointIndex >= (this.summaryData.Rows.Count - 1)) sp.Tag = "Show";
                        sLSL.Points.Add(sp);

                        if (this.showSpecLine)
                        {
                            // 스펙포함 최소
                            dMin = dMin > dLSL ? dLSL : dMin;
                        }
                    }

                    if(strCurrentManageChartYN.Equals("N"))
                    {
                        dUCL = controlLine.MainUCL;
                        dCL = controlLine.MainCL;
                        dLCL = controlLine.MainLCL;
                    }
                    else
                    {
                        if (drControlLine == null || drControlLine.Length == 0)
                        {
                            dUCL = double.NaN;
                            dCL = double.NaN;
                            dLCL = double.NaN;
                        }
                        else
                        {
                            if (drControlLine[0]["OPL_YN"].ToString().Equals("Y"))
                            {
                                double.TryParse(drControlLine[0]["UOPL"].ToString(), out dUCL);
                                double.TryParse(drControlLine[0]["OPL"].ToString(), out dCL);
                                double.TryParse(drControlLine[0]["LOPL"].ToString(), out dLCL);
                            }
                            else if (drControlLine[0]["MANAGECHART_YN"].ToString().Equals("Y"))
                            {
                                double.TryParse(drControlLine[0]["UclMain"].ToString(), out dUCL);
                                double.TryParse(drControlLine[0]["ClMain"].ToString(), out dCL);
                                double.TryParse(drControlLine[0]["LclMain"].ToString(), out dLCL);
                            }
                        }
                    }


                    // 관리선 바인딩
                    dUCL = Math.Round(dUCL, positionOfDeciaml);
                    sp = new SeriesPoint(strLabel, dUCL);
                    if (pointIndex >= (summaryData.Rows.Count - 1)) sp.Tag = "Show";
                    if (strCurrentManageChartYN.Equals("N") || tChartKind != ChartKind.chartInterpret) sUCL.Points.Add(sp);

                    dCL = Math.Round(dCL, positionOfDeciaml);
                    sp = new SeriesPoint(strLabel, dCL);
                    if (pointIndex >= (summaryData.Rows.Count - 1)) sp.Tag = "Show";
                    if (strCurrentManageChartYN.Equals("N") || tChartKind != ChartKind.chartInterpret) sCL.Points.Add(sp);

                    dLCL = Math.Round(dLCL, positionOfDeciaml);
                    sp = new SeriesPoint(strLabel, dLCL);
                    if (pointIndex >= (summaryData.Rows.Count - 1)) sp.Tag = "Show";
                    if (strCurrentManageChartYN.Equals("N") || tChartKind != ChartKind.chartInterpret) sLCL.Points.Add(sp);

                    OneSideSpec opensideSpec = new OneSideSpec();
                    opensideSpec = OneSideSpec.eNone;

                    if (drSpec.Length > 0)
                    {
                        if (drSpec[0]["Usl"] == DBNull.Value && drSpec[0]["Lsl"] != DBNull.Value)
                        {
                            opensideSpec = OneSideSpec.eUpperNone;
                        }
                        else if(drSpec[0]["Usl"] != DBNull.Value && drSpec[0]["Lsl"] == DBNull.Value)
                        {
                            opensideSpec = OneSideSpec.eLowerNone;
                        }
                    }

                    // 관리선포함 최대최소
                    dMax = dMax < dUCL ? dUCL : dMax;
                    dMin = dMin > dLCL ? dLCL : dMin;

                    dXBase = dLCL;
                    dxLowDist = (dCL - dLCL) / 3;
                    dXHighDist = (dUCL - dCL) / 3;

                    // 시그마존 바인딩
                    if (opensideSpec != OneSideSpec.eLowerNone && !double.IsNaN(dxLowDist))
                    {
                        sZone3L.Points.Add(new SeriesPoint(strLabel, Math.Round(dLCL, positionOfDeciaml), Math.Round(dLCL + dxLowDist, positionOfDeciaml)));
                        sZone2L.Points.Add(new SeriesPoint(strLabel, Math.Round(dLCL + dxLowDist, positionOfDeciaml), Math.Round(dLCL + dxLowDist + dxLowDist, positionOfDeciaml)));
                        sZone1L.Points.Add(new SeriesPoint(strLabel, Math.Round(dLCL + dxLowDist + dxLowDist, positionOfDeciaml), Math.Round(dCL, positionOfDeciaml)));
                    }
                    if (opensideSpec != OneSideSpec.eUpperNone && !double.IsNaN(dXHighDist))
                    {
                        sZone1U.Points.Add(new SeriesPoint(strLabel, Math.Round(dCL, positionOfDeciaml), Math.Round(dCL + dXHighDist, positionOfDeciaml)));
                        sZone2U.Points.Add(new SeriesPoint(strLabel, Math.Round(dCL + dXHighDist, positionOfDeciaml), Math.Round(dCL + dXHighDist + dXHighDist, positionOfDeciaml)));
                        sZone3U.Points.Add(new SeriesPoint(strLabel, Math.Round(dCL + dXHighDist + dXHighDist, positionOfDeciaml), Math.Round(dUCL, positionOfDeciaml)));
                    }

                    // 관리선이 바뀌었으면 8 Trend Rule 다시 시작
                    if (dUCL != dFormerUCL || dCL != dFormerCL || dLCL != dFormerLCL || trendRule == null || tFormerChartKind != tChartKind)
                    {
                        if (strCurrentManageChartYN.Equals("N") || tChartKind != ChartKind.chartInterpret)
                        {
                            trendRule = new SpcTrendRules(dUCL, dCL, dLCL);
                        }
                    }

                    if (trendRule != null)
                    {
                        // 8 TrendRule 체크
                        string ruleResult = trendRule.addPointValue(dValue, opensideSpec);

                        DataRow[] drs = dtOrgData.Select(string.Format("LOT_NO = '{0}'", dr["XLabel"].ToString()));
                        bool specout = false;
                        string lowerupper = string.Empty;
                        string TmpValue = string.Empty;
                        double TmpDValue = 0;
                        foreach (DataRow drow in drs)
                        {
                            TmpValue = drow["INSP_DATA"].ToString();
                            if (!string.IsNullOrEmpty(TmpValue))
                            {
                                double.TryParse(TmpValue, out TmpDValue);

                                if (drSpec.Length > 0 && drSpec[0]["Lsl"] != DBNull.Value)
                                {
                                    if (TmpDValue < dLSL)
                                    {
                                        specout = true;
                                        lowerupper = "spuLower";
                                        break;
                                    }
                                }

                                if (drSpec.Length > 0 && drSpec[0]["Usl"] != DBNull.Value)
                                {
                                    if (TmpDValue > dUSL)
                                    {
                                        specout = true;
                                        lowerupper = "spuUpper";
                                        break;
                                    }
                                }
                            }
                        }

                        if (specout)
                        {
                            SeriesPoint spvalue = new SeriesPoint(strLabel, dValue);
                            spvalue.Tag = lowerupper;
                            sRule0.Points.Add(spvalue);
                        }

                        if ((strCurrentManageChartYN.Equals("N") || tChartKind != ChartKind.chartInterpret))
                        {
                            if (ruleResult.Contains("1")) sRule1.Points.Add(new SeriesPoint(strLabel, dValue));

                            //2020-07-03 김성남 수정
                            //2번이상 이탈점 제외함 
                            //if (ruleResult.Contains("2")) sRule2.Points.Add(new SeriesPoint(strLabel, dValue));
                            //if (ruleResult.Contains("3")) sRule3.Points.Add(new SeriesPoint(strLabel, dValue));
                            //if (ruleResult.Contains("4")) sRule4.Points.Add(new SeriesPoint(strLabel, dValue));
                            //if (ruleResult.Contains("5")) sRule5.Points.Add(new SeriesPoint(strLabel, dValue));
                            //if (ruleResult.Contains("6")) sRule6.Points.Add(new SeriesPoint(strLabel, dValue));
                            //if (ruleResult.Contains("7")) sRule7.Points.Add(new SeriesPoint(strLabel, dValue));
                            //if (ruleResult.Contains("8")) sRule8.Points.Add(new SeriesPoint(strLabel, dValue));
                        }
                    }

                    // 스펙선과 관리선 저장
                    dFormerUSL = dUSL;
                    dFormerLSL = dLSL;
                    dFormerUCL = dUCL;
                    dFormerCL = dCL;
                    dFormerLCL = dLCL;
                    tFormerChartKind = tChartKind;

                    // 타점 인덱스 증가
                    pointIndex++;
                }

                sUCL.Visible = true;
                sLCL.Visible = true;
                sRule1.Visible = true;

                // 차트에 데이타 반영
                this.chartMain.Series.AddRange(new Series[] {
                    sValue,sUSL, sLSL, sUCL, sCL, sLCL, sZone3U, sZone2U, sZone1U, sZone1L, sZone2L, sZone3L
                    , sRule8, sRule7, sRule6, sRule5, sRule4, sRule3, sRule2, sRule1
#if true //!DEBUG
                    , sRule0
#endif
                });

                this.chartMain.Series.EndUpdate();

                this.chartMain.BeginInit();

                // 차트 Y축 범위
                if (dMin != dMax)
                {
                    //double dRange = dMax - dMin;
                    //((XYDiagram)chartMain.Diagram).AxisY.WholeRange.SetMinMaxValues(Math.Round(dMin - dRange * 0.1, 2), Math.Round(dMax + dRange * 0.15, 2));

                    // ex. 스펙선, 관리선의 최대최소 범위가 소수점 2째자리이지만, 측정값이 소수점 5~6자리인경우
                    // Y축 최대최소범위를 소수점2째자리로 고정하게되면 모든차트가 직선으로나오기때문에 수정함.
                    decimal min = (decimal)dMin;
                    decimal max = (decimal)dMax;
                    decimal range = max - min;      

                    double yMin = (double)(min - range * 0.1m);
                    double yMax = (double)(max + range * 0.15m);

                    //double yMin = (double)Math.Round(min - range * 0.1m, 2);
                    //double yMax = (double)Math.Round(max + range * 0.15m, 2);

                    ((XYDiagram)chartMain.Diagram).AxisY.WholeRange.SetMinMaxValues(yMin, yMax);
                }
                else
                {
                    if (dMin == 0)
                    {
                        dMin = -0.1;
                        dMax = 0.1;
                    }
                    ((XYDiagram)chartMain.Diagram).AxisY.WholeRange.SetMinMaxValues(Math.Round(dMin * 0.9, 4), Math.Round(dMax * 1.15, 4));
                }

                if (this.CountOfXPoint > 1 && pointIndex > this.CountOfXPoint)
                {
                    ((XYDiagram)chartMain.Diagram).EnableAxisXScrolling = true;
                    ((XYDiagram)chartMain.Diagram).DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.True;
                    ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.XAxisScrollBarVisible = true;
                    ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.BackColor = Color.WhiteSmoke;
                    ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.BarColor = Color.SteelBlue;
                    ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.BarThickness = 15;
                }

                // Y축 스크롤 및 Zoom 여부
                ((XYDiagram)chartMain.Diagram).EnableAxisYZooming = this.enableYAxisZoomAndScroll;
                ((XYDiagram)chartMain.Diagram).EnableAxisYScrolling = this.enableYAxisZoomAndScroll;
                if (this.enableYAxisZoomAndScroll)
                {
                    ((XYDiagram)chartMain.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.True;
                }
                else
                {
                    ((XYDiagram)chartMain.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
                }

                ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.YAxisScrollBarVisible = true;
                ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.BackColor = Color.WhiteSmoke;
                ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.BarColor = Color.SteelBlue;
                ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.BarThickness = 15;

                // X,Y축 라벨 표시
                ((XYDiagram)chartMain.Diagram).AxisX.Label.Visible = this.showXAxisLabel;
                ((XYDiagram)chartMain.Diagram).AxisY.Label.Visible = this.showYAxisLabel;

                ((XYDiagram)chartMain.Diagram).AxisY.WholeRange.AlwaysShowZeroLevel = false;
                chartMain.EndInit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "ChartMain", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public void drawTrendChart()
        {
            // 차트초기화
            this.initSeries();

            try
            {
#region 차트 타입

                if (this.chartMain.Titles.Count > 0)
                    this.chartMain.Titles.RemoveAt(0);
                // Create chart titles.
                ChartTitle chartTitle1 = new ChartTitle();

                string chartTypeName = "OK/NG Trend";


                chartTitle1.Text = string.Format("<color=blue>{0}</color>", chartTypeName); //+LangLib.GetString("SPC000071", strLang) + "</color>"; //R 관리도

                // Define the alignment of the titles.
                chartTitle1.Alignment = StringAlignment.Near;

                // Place the titles where it's required.
                chartTitle1.Dock = ChartTitleDockStyle.Top;

                // Customize a title's appearance.
                //chartTitle1.Antialiasing = true;
                chartTitle1.Font = new Font("맑은고딕", 8, FontStyle.Bold);
                chartTitle1.TextColor = Color.Red;
                chartTitle1.Indent = 10;
                // Add the titles to the chart.
                this.chartMain.Titles.Add(chartTitle1);
                chartTitle1 = null;

                // 차트 범례 안보이도록
                this.chartMain.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

                this.chartMain.Series.BeginUpdate();

                // 차트 데이터 초기화
                this.chartMain.Series.Clear();

                // 데이터 타점에 대한 모양
                ((LineSeriesView)sValue.View).Color = Color.Black;
                ((LineSeriesView)sValue.View).LineStyle.Thickness = 2;
                ((PointSeriesView)sValue.View).PointMarkerOptions.Size = 6;
                ((LineSeriesView)sValue.View).LineMarkerOptions.Size = 6;
                ((LineSeriesView)sValue.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;

                // 스펙선 모양
                // USL
                ((LineSeriesView)sUSL.View).LineMarkerOptions.Size = 1;
                ((LineSeriesView)sUSL.View).LineStyle.Thickness = 3;
                ((LineSeriesView)sUSL.View).Color = Color.Red;
                ((LineSeriesView)sUSL.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
                ((LineSeriesView)sUSL.View).LineMarkerOptions.Kind = MarkerKind.Plus;
                sUSL.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                // 측정값 색상
                ((LineSeriesView)sValue.View).Color = Color.Black;

                ((PointSeriesView)sRule0.View).Color = Color.Red;
                ((PointSeriesView)sRule0.View).PointMarkerOptions.Size = 15;

                sRule0.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                #endregion

                // 타점 인덱스
                int pointIndex = 0;

                // 스펙 값
                double dUSL = double.NaN, dLSL = double.NaN;
                double dFormerUSL = 0, dFormerLSL = 0;

                // SeriesPoint 변수
                SeriesPoint sp = null;

                ///////////////////////////////////////////////////////////////////////
                // 차트 데이터 바인딩
                string cartKindName = string.Empty;

                DataRow[] rows;
                double curDValue = 0;
                foreach (DataRow dr in summaryData.Rows)
                {
                    // X축 라벨
                    string strLabel = dr["XLabel"].ToString();

                    rows = dtOrgData.Select(string.Format("LOT_NO = '{0}'", strLabel));

                    int dValue = 0;

                    foreach (DataRow dr1 in rows)
                    {
                        double.TryParse(dr1["INSP_DATA"].ToString(), out curDValue);
                        if (curDValue > 0)
                        {
                            dValue = 1;
                            break;
                        }
                    }

                    // 측정값 바인딩
                    sValue.Points.Add(new SeriesPoint(strLabel, dValue));
                    if(dValue > 0)
                    {
                        sRule0.Points.Add(new SeriesPoint(strLabel, dValue));
                    }

                    // 관리용 해석용에 따른 스펙선과 관리선
                    string strDate = Convert.ToDateTime(dr["XDATE"]).ToString("yyyy-MM-dd HH:mm:ss");
                    DataRow[] drSpec = this.specData.Select("SpecDate <= '" + strDate + "'", "SpecDate desc");
                  
                    // 스팩상한
                    if (drSpec.Length > 0 && drSpec[0]["Usl"] != DBNull.Value)
                    {
                        dUSL = Convert.ToDouble(drSpec[0]["Usl"].ToString());
                        dUSL = Math.Round(dUSL, positionOfDeciaml);
                        sp = new SeriesPoint(strLabel, dUSL);
                        if (pointIndex >= (this.summaryData.Rows.Count - 1)) sp.Tag = "Show";
                        sUSL.Points.Add(sp);
                    }

                    // 스펙선과 관리선 저장
                    dFormerUSL = dUSL;

                    // 타점 인덱스 증가
                    pointIndex++;
                }

                // 차트에 데이타 반영
                this.chartMain.Series.AddRange(new Series[] { sValue, sUSL, sRule0 });

                this.chartMain.Series.EndUpdate();

                this.chartMain.BeginInit();

                ((XYDiagram)chartMain.Diagram).AxisY.WholeRange.SetMinMaxValues(-0.1, 1.1);

                //// 차트 Y축 범위
                //if (dMin != dMax)
                //{
                //    double dRange = dMax - dMin;
                //    ((XYDiagram)chartMain.Diagram).AxisY.WholeRange.SetMinMaxValues(dMin - dRange * 0.1, dMax + dRange * 0.15);
                //}
                //else
                //{
                //    if (dMin == 0)
                //    {
                //        dMin = -0.1;
                //        dMax = 0.1;
                //    }
                //    ((XYDiagram)chartMain.Diagram).AxisY.WholeRange.SetMinMaxValues(dMin * 0.9, dMax * 1.15);
                //}

                // spcChartFeature.CountOfXPoint 보다 타점이 많은 경우
                if (this.CountOfXPoint > 1 && pointIndex > this.CountOfXPoint)
                {
                    ((XYDiagram)chartMain.Diagram).EnableAxisXScrolling = true;
                    ((XYDiagram)chartMain.Diagram).DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.True;
                    ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.XAxisScrollBarVisible = true;
                    ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.BackColor = Color.WhiteSmoke;
                    ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.BarColor = Color.SteelBlue;
                    ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.BarThickness = 15;
                    //((XYDiagram)chartMain.Diagram).AxisX.Range.MaxValueInternal = this.CountOfXPoint;
                }

                // Y축 스크롤 및 Zoom 여부
                ((XYDiagram)chartMain.Diagram).EnableAxisYZooming = this.enableYAxisZoomAndScroll;
                ((XYDiagram)chartMain.Diagram).EnableAxisYScrolling = this.enableYAxisZoomAndScroll;
                if (this.enableYAxisZoomAndScroll)
                {
                    ((XYDiagram)chartMain.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.True;
                }
                else
                {
                    ((XYDiagram)chartMain.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
                }

                //((XYDiagram)chartMain.Diagram).AxisX.Range.Auto = false;
                //((XYDiagram)chartMain.Diagram).AxisX.Range.SideMarginsEnabled = false;
                //((XYDiagram)chartMain.Diagram).EnableAxisXScrolling = true;

                ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.YAxisScrollBarVisible = true;
                ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.BackColor = Color.WhiteSmoke;
                ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.BarColor = Color.SteelBlue;
                ((XYDiagram)chartMain.Diagram).DefaultPane.ScrollBarOptions.BarThickness = 15;

                // X,Y축 라벨 표시
                ((XYDiagram)chartMain.Diagram).AxisX.Label.Visible = this.showXAxisLabel;
                ((XYDiagram)chartMain.Diagram).AxisY.Label.Visible = this.showYAxisLabel;

                ((XYDiagram)chartMain.Diagram).AxisY.WholeRange.AlwaysShowZeroLevel = false;

                //((XYDiagram)chartMain.Diagram).AxisX.ConstantLines.AddRange(changeControlLine.ToArray());
                //ShowChangeControlLine = false;
                chartMain.EndInit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ChartMain", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        //해석용
        public void setDataForInterpret(SpcChart spcChart, DataTable summaryData, double dUSL, double dLSL, ControlLine cl)
        {
            // 차트 종류
            this.spcChart = spcChart;

            ////////////////////////////////////////////////
            // 규격 데이터를 specData 테이블로 변환
            DataTable specData = new DataTable();
            specData.Columns.Add("SpecDate", typeof(DateTime));
            specData.Columns.Add("Usl", typeof(double));
            specData.Columns.Add("Lsl", typeof(double));        

            DataRow drSpec = specData.NewRow();

            drSpec["SpecDate"] = DateTime.Now;

            if (double.IsNaN(dUSL)) drSpec["Usl"] = DBNull.Value;
            else drSpec["Usl"] = dUSL;

            if (double.IsNaN(dLSL)) drSpec["Lsl"] = DBNull.Value;
            else drSpec["Lsl"] = dLSL;

            specData.Rows.Add(drSpec);

            ////////////////////////////////////////////////
            // 관리선 데이터를 controlLineData 테이블로 변환
            DataTable controlLineData = new DataTable();
            controlLineData.Columns.Add("ControlLineDate", typeof(DateTime));
            controlLineData.Columns.Add("UclMain", typeof(double));
            controlLineData.Columns.Add("ClMain", typeof(double));
            controlLineData.Columns.Add("LclMain", typeof(double));
            controlLineData.Columns.Add("UclSub", typeof(double));
            controlLineData.Columns.Add("ClSub", typeof(double));
            controlLineData.Columns.Add("LclSub", typeof(double));

            DataRow drCL = controlLineData.NewRow();
            drCL["ControlLineDate"] = DateTime.Now;
            drCL["UclMain"] = cl.MainUCL;
            drCL["ClMain"] = cl.MainCL;
            drCL["LclMain"] = cl.MainLCL;
            drCL["UclSub"] = cl.SubUCL;
            drCL["ClSub"] = cl.SubCL;
            drCL["LclSub"] = cl.SubLCL;
            controlLineData.Rows.Add(drCL);

            ////////////////////////////////////////////////
            // 할당
            this.summaryData = summaryData;
            this.specData = specData;
            this.controlLineData = controlLineData;
            this.chartKind = ChartKind.chartInterpret;

            ////////////////////////////////////////////////
            // 그리기
            this.drawChart();

        }

        // 라인(스펙, 관리선)의 끝에만 라벨이 보이도록
        private void chartMain_CustomDrawSeriesPoint(object sender, CustomDrawSeriesPointEventArgs e)
        {
            if (e.Series.Name == "usl" || e.Series.Name == "lsl" || e.Series.Name == "ucl" || e.Series.Name == "lcl")
            {
                if (e.SeriesPoint.Tag == null)
                {
                    e.LabelText = string.Empty;
                }
            }
        }

        // 더블클릭
        private void chartMain_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            ChartHitInfo hi = this.chartMain.CalcHitInfo(e.Location);
            if (hi.InSeries)
            {
                if (hi.SeriesPoint != null)
                {
                    if (ChartDoubleClick != null)
                    {
                        this.ChartDoubleClick();
                        this.dclickPoint = null;
                    }
                }
            }
        }

        // 마우스 오버된 SeriesPoint 잡기
        private void chartMain_ObjectSelected(object sender, HotTrackEventArgs e)
        {
            if (e.HitInfo.InSeries)
            {
                if (e.HitInfo.SeriesPoint != null)
                {
                    this.dclickPoint = e.HitInfo.SeriesPoint;
                    clickpoint = e.HitInfo.HitObject as Series;
                }
            }
        }

        private void chartMain_CustomDrawAxisLabel(object sender, CustomDrawAxisLabelEventArgs e)
        {
            if (!isTrendChart) return;

            if (e.Item.Axis is AxisY)
            {
                double AxisValue = (double)e.Item.AxisValue;
                if (AxisValue == 0) e.Item.Text = "OK";
                else if (Math.Round(AxisValue, 1) == 0.9) e.Item.Text = "NG";
                else e.Item.Text = "";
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
                Solva.Framework.Comm.ChartSave.saveToFile(this.chartMain, sfd.FileName);
            }
        }

        private void copyClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Solva.Framework.Comm.ChartSave.saveToClipBoard(this.chartMain);
        }

        #endregion
        
    }

}   // end of namespace
