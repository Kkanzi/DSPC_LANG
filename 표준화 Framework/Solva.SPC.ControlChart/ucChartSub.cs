using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using Customer.Framework.Data;
using DevExpress.Utils;

namespace Solva.SPC.ControlChart
{
    // 서브차트 : R, S, Rs
    public partial class ucChartSub : UserControl
    {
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

        ///////////////////////////////////////////////////////////////////
        // 차트 종류
        SpcChart spcChart;

        // 데브차트
        public ChartControl DevChart
        {
            get { return this.chartSub; }
        }

        ///////////////////////////////////////////////////////////////////
        // ControlLine 데이터
        // controlLineData 규격 : ControlLineDate(DateTime), UclMain(decimal), ClMain(decimal), LclMain(decimal), 
        //                                                   UclSub(decimal), ClSub(decimal), LclSub(decimal)
        DataTable controlLineData = null;

        ///////////////////////////////////////////////////////////////////
        // 관리용, 해석용 여부
        public ChartKind chartKind = ChartKind.chartInterpret;
        InspectionSelectInfo info;
        ControlLine controlLine = new ControlLine();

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

        private bool showTrendRule5 = false;
        public bool ShowTrendRule5
        {
            get { return showTrendRule5; }
            set
            {
                showTrendRule5 = value;
                this.sRule5.Visible = showTrendRule5;
            }
        }

        private bool showTrendRule6 = false;
        public bool ShowTrendRule6
        {
            get { return showTrendRule6; }
            set
            {
                showTrendRule6 = value;
                this.sRule6.Visible = showTrendRule6;
            }
        }

        private bool showTrendRule7 = false;
        public bool ShowTrendRule7
        {
            get { return showTrendRule7; }
            set
            {
                showTrendRule7 = value;
                this.sRule7.Visible = showTrendRule7;
            }
        }

        private bool showTrendRule8 = false;
        public bool ShowTrendRule8
        {
            get { return showTrendRule8; }
            set
            {
                showTrendRule8 = value;
                this.sRule8.Visible = showTrendRule8;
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
                if (chartSub == null || (XYDiagram)chartSub.Diagram == null) return;
                enableYAxisZoomAndScroll = value;
                ((XYDiagram)chartSub.Diagram).EnableAxisYZooming = value;
                ((XYDiagram)chartSub.Diagram).EnableAxisYScrolling = value;
                if (value)
                {
                    ((XYDiagram)chartSub.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.True;
                }
                else
                {
                    ((XYDiagram)chartSub.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
                }
            }
        }

        private bool enableXAxisZoomAndScroll = false;
        public bool EnableXAxisZoomAndScroll
        {
            get { return enableXAxisZoomAndScroll; }
            set
            {
                if (chartSub == null || (XYDiagram)chartSub.Diagram == null) return;
                enableXAxisZoomAndScroll = value;
                ((XYDiagram)chartSub.Diagram).EnableAxisXZooming = value;
                ((XYDiagram)chartSub.Diagram).EnableAxisXScrolling = value;
                if (value)
                {
                    ((XYDiagram)chartSub.Diagram).DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.True;
                }
                else
                {
                    ((XYDiagram)chartSub.Diagram).DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.False;
                }
            }
        }

        // 차트회전
        public bool RotateChart
        {
            set { ((XYDiagram)chartSub.Diagram).Rotated = value; }
        }

        public bool ShowLegend
        {
            get => chartSub.Legend.Visibility == DefaultBoolean.True;
            set => chartSub.Legend.Visibility =
                value ? DefaultBoolean.True
                      : DefaultBoolean.False;
        }
        #endregion

        #region 차트 데이터 정의

        Series sValue = new Series("value", ViewType.Line); // 측정값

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

        #endregion

        public bool ShowTitle = true;
        public string TitleColor = "blue";

        // 생성자
        public ucChartSub()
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
        }

        ///////////////////////////////////////////////////
        public void DrawChartMain(SpcChart spcChart, ChartKind chartKind, DataTable summaryData, DataTable controlLineData, ControlLine controlLine, InspectionSelectInfo info)
        {
            // 차트 종류
            this.spcChart = spcChart;

            ////////////////////////////////////////////////
            // 할당
            this.summaryData = summaryData;
            this.controlLineData = controlLineData;
            this.controlLine = controlLine;
            this.info = info;
            this.chartKind = chartKind;

            ////////////////////////////////////////////////
            // 그리기
            this.drawChart();

        }

        ///////////////////////////////////////////////////
        // 그리기
        public void drawChart()
        {
            // 차트초기화
            this.initSeries();

            try
            {
                if (this.chartSub.Titles.Count > 0)
                    this.chartSub.Titles.RemoveAt(0);

                if (ShowTitle)
                {
                    // Create chart titles.
                    ChartTitle chartTitle1 = new ChartTitle();

                    // Define the text for the titles.
                    string chartTypeName = string.Empty;
                    switch (this.spcChart)
                    {
                        case SpcChart.scXBarR: chartTypeName = "R"; break;
                        case SpcChart.scXbarS: chartTypeName = "S"; break;
                        case SpcChart.scXRs: chartTypeName = "Rs"; break;
                        default: chartTypeName = "R"; break;
                    }

                    chartTitle1.Text = string.Format("<color=" + TitleColor + ">{0}{1}</color>", chartTypeName, MultiLanguageInfo.Info.GetTranslatedWord("관리도")); //+LangLib.GetString("SPC000071", strLang) + "</color>"; //R 관리도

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
                    this.chartSub.Titles.Add(chartTitle1);
                    chartTitle1 = null;
                }
                // 타이틀에 대한 처리 (안보이도록)
                //foreach (ChartTitle chartTitle in this.chartSub.Titles)
                //{
                //    chartTitle.Visible = false;
                //}

                // 차트 범례 안보이도록
                //this.chartSub.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

                this.chartSub.Series.BeginUpdate();

                // 차트 데이터 초기화
                this.chartSub.Series.Clear();


                // 데이터 타점에 대한 모양
                ((LineSeriesView)sValue.View).Color = Color.Black;
                ((LineSeriesView)sValue.View).LineStyle.Thickness = 2;
                ((PointSeriesView)sValue.View).PointMarkerOptions.Size = 6;
                ((LineSeriesView)sValue.View).LineMarkerOptions.Size = 6;
                ((LineSeriesView)sValue.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;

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
                sLCL.Visible = false;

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
                ((PointSeriesView)sRule1.View).Color = Color.Red;
                ((PointSeriesView)sRule2.View).Color = Color.Red;
                ((PointSeriesView)sRule3.View).Color = Color.Red;
                ((PointSeriesView)sRule4.View).Color = Color.Red;
                ((PointSeriesView)sRule5.View).Color = Color.Red;
                ((PointSeriesView)sRule6.View).Color = Color.Red;
                ((PointSeriesView)sRule7.View).Color = Color.Red;
                ((PointSeriesView)sRule8.View).Color = Color.Red;

                ((PointSeriesView)sRule1.View).PointMarkerOptions.Size = 6;
                ((PointSeriesView)sRule2.View).PointMarkerOptions.Size = 6;
                ((PointSeriesView)sRule3.View).PointMarkerOptions.Size = 6;
                ((PointSeriesView)sRule4.View).PointMarkerOptions.Size = 6;
                ((PointSeriesView)sRule5.View).PointMarkerOptions.Size = 6;
                ((PointSeriesView)sRule6.View).PointMarkerOptions.Size = 6;
                ((PointSeriesView)sRule7.View).PointMarkerOptions.Size = 6;
                ((PointSeriesView)sRule8.View).PointMarkerOptions.Size = 6;

                sRule1.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule2.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule3.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule4.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule5.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule6.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule7.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                sRule8.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                // 타점 인덱스
                int pointIndex = 0;

                // 8 Trend Rule
                SpcTrendRules trendRule = null;

                // 최대최소
                double dMin = 0, dMax = 0;

                // 관리선 값
                double dUCL = double.NaN, dCL = double.NaN, dLCL = double.NaN;
                double dFormerUCL = 0, dFormerCL = 0, dFormerLCL = 0;

                ChartKind tChartKind = new ChartKind();
                ChartKind tFormerChartKind = new ChartKind();

                // SeriesPoint 변수
                SeriesPoint sp = null;

                string strFirstDate = summaryData.Compute("MIN(XDATE)", string.Empty).ToString();
                string strLastDate = summaryData.Compute("MAX(XDATE)", string.Empty).ToString(); ;

                string strCurrentManageChartYN = "N";

                DataRow[] drCompareControlLine1 = controlLineData.Select("", "ControlLineDate desc");
                if (drCompareControlLine1 != null && drCompareControlLine1.Length > 0)
                {
                    if (drCompareControlLine1[0]["OPL_YN"].ToString().Equals("Y"))
                    {
                        strCurrentManageChartYN = "Y";
                        chartKind = ChartKind.chartOpl;
                    }
                    else if (drCompareControlLine1[0]["MANAGECHART_YN"].ToString().Equals("Y"))
                    {
                        strCurrentManageChartYN = "Y";
                        chartKind = ChartKind.chartManagement;
                    }
                    else
                    {
                        chartKind = ChartKind.chartInterpret;
                    }
                }
                else
                {
                    chartKind = ChartKind.chartInterpret;
                }

                ///////////////////////////////////////////////////////////////////////
                // 차트 데이터 바인딩
                foreach (DataRow dr in this.summaryData.Rows)
                {
                    // X축 라벨
                    string strLabel = dr["XLabel"].ToString();

                    // 측정값
                    double dValue = 0;
                    switch (this.spcChart)
                    {
                        case SpcChart.scXBarR:
                            dValue = Convert.ToDouble(dr["R"]);
                            if (pointIndex < 1)
                            {
                                dMin = dValue;
                                dMax = dValue;
                            }
                            break;
                        case SpcChart.scXbarS:
                            dValue = Convert.ToDouble(dr["S"]);
                            if (pointIndex < 1)
                            {
                                dMin = dValue;
                                dMax = dValue;
                            }
                            break;
                        case SpcChart.scXRs:
                            if (dr["Rs"] != DBNull.Value)
                            {
                                dValue = Convert.ToDouble(dr["Rs"]);
                                if (pointIndex < 2)
                                {
                                    dMin = dValue;
                                    dMax = dValue;
                                }
                            }
                            else
                            {
                                dValue = double.NaN;
                            }
                            break;
                    }

                    if (!double.IsNaN(dValue))
                    {
                        dMax = dMax < dValue ? dValue : dMax;
                        dMin = dMin > dValue ? dValue : dMin;

                        // 측정값 바인딩
                        dValue = Math.Round(dValue, positionOfDeciaml);
                        sValue.Points.Add(new SeriesPoint(strLabel, dValue));
                    }

                    // 관리용 해석용에 따른 스펙선과 관리선
                    string strDate = Convert.ToDateTime(dr["XDATE"]).ToString("yyyy-MM-dd HH:mm:ss");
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

                    if (strCurrentManageChartYN.Equals("N"))
                    {
                        dUCL = controlLine.SubUCL;
                        dCL = controlLine.SubCL;
                        dLCL = controlLine.SubLCL;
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
                                double.TryParse(drControlLine[0]["RUOPL"].ToString(), out dUCL);
                                double.TryParse(drControlLine[0]["ROPL"].ToString(), out dCL);
                                double.TryParse(drControlLine[0]["RLOPL"].ToString(), out dLCL);
                            }
                            else if (drControlLine[0]["MANAGECHART_YN"].ToString().Equals("Y"))
                            {
                                double.TryParse(drControlLine[0]["UclSub"].ToString(), out dUCL);
                                double.TryParse(drControlLine[0]["ClSub"].ToString(), out dCL);
                                double.TryParse(drControlLine[0]["LClSub"].ToString(), out dLCL);
                            }
                        }
                    }



                    // 관리선 바인딩
                    dUCL = Math.Round(dUCL, positionOfDeciaml);
                    sp = new SeriesPoint(strLabel, dUCL);
                    if (pointIndex >= (this.summaryData.Rows.Count - 1)) sp.Tag = "Show";
                    if (strCurrentManageChartYN.Equals("N") || tChartKind != ChartKind.chartInterpret) sUCL.Points.Add(sp);

                    dCL = Math.Round(dCL, positionOfDeciaml);
                    sp = new SeriesPoint(strLabel, dCL);
                    if (strCurrentManageChartYN.Equals("N") || tChartKind != ChartKind.chartInterpret) sCL.Points.Add(sp);

                    dLCL = Math.Round(dLCL, positionOfDeciaml);
                    sp = new SeriesPoint(strLabel, dLCL);
                    if (pointIndex >= (this.summaryData.Rows.Count - 1)) sp.Tag = "Show";
                    if (strCurrentManageChartYN.Equals("N") || tChartKind != ChartKind.chartInterpret) sLCL.Points.Add(sp);

                    // 관리선포함 최대최소
                    dMax = dMax < dUCL ? dUCL : dMax;
                    dMin = dMin > dLCL ? dLCL : dMin;

                    // 시그마존 계산
                    double dSigmaWidth = (dUCL - dCL) / 3;
                    dSigmaWidth = Math.Round(dSigmaWidth, positionOfDeciaml);

                    // 관리선이 바뀌었으면 8 Trend Rule 다시 시작
                    if (dUCL != dFormerUCL || dCL != dFormerCL || dLCL != dFormerLCL || trendRule == null || tFormerChartKind != tChartKind)
                    {
                        if (strCurrentManageChartYN.Equals("N") || tChartKind != ChartKind.chartInterpret)
                        {
                            trendRule = new SpcTrendRules(dUCL, dCL, dLCL);
                        }
                    }

                    // 8 TrendRule 체크
                    if (!double.IsNaN(dValue) && trendRule != null)
                    {
                        string ruleResult = trendRule.addPointValue(dValue, OneSideSpec.eNone);

                        if (!UserInfo.RoleID.Equals(DataInfo.Auditor))
                        {
                            if (ruleResult.Contains("1") && dValue > dUCL) sRule1.Points.Add(new SeriesPoint(strLabel, dValue));
                            if (ruleResult.Contains("2")) sRule2.Points.Add(new SeriesPoint(strLabel, dValue));
                            if (ruleResult.Contains("3")) sRule3.Points.Add(new SeriesPoint(strLabel, dValue));
                            if (ruleResult.Contains("4")) sRule4.Points.Add(new SeriesPoint(strLabel, dValue));
                            if (ruleResult.Contains("5")) sRule5.Points.Add(new SeriesPoint(strLabel, dValue));
                            if (ruleResult.Contains("6")) sRule6.Points.Add(new SeriesPoint(strLabel, dValue));
                            if (ruleResult.Contains("7")) sRule7.Points.Add(new SeriesPoint(strLabel, dValue));
                            if (ruleResult.Contains("8")) sRule8.Points.Add(new SeriesPoint(strLabel, dValue));
                        }
                    }

                    // 관리선 저장
                    dFormerUCL = dUCL;
                    dFormerCL = dCL;
                    dFormerLCL = dLCL;

                    // 타점 인덱스 증가
                    pointIndex++;
                }

                // 차트에 데이타 반영
                this.chartSub.Series.AddRange(new Series[] { sValue, sUCL, sCL, sLCL, sRule8, sRule7, sRule6, sRule5, sRule4, sRule3, sRule2, sRule1 });

                this.chartSub.Series.EndUpdate();

                this.chartSub.BeginInit();

                // 차트 Y축 범위
                if (dMin != dMax)
                {
                    double dRange = dMax - dMin;
                    //((XYDiagram)chartSub.Diagram).AxisY.WholeRange.SetMinMaxValues(dMin - dRange * 0.1, dMax + dRange * 0.15);
                }
                else
                {
                    if (dMin == 0)
                    {
                        dMin = -0.1;
                        dMax = 0.1;
                    }
                    //((XYDiagram)chartSub.Diagram).AxisY.WholeRange.SetMinMaxValues(dMin * 0.9, dMax * 1.15);
                }

                // spcChartFeature.CountOfXPoint 보다 타점이 많은 경우
                if (this.CountOfXPoint > 1 && pointIndex > this.CountOfXPoint)
                {
                    ((XYDiagram)chartSub.Diagram).EnableAxisXScrolling = true;
                    ((XYDiagram)chartSub.Diagram).DefaultPane.EnableAxisXScrolling = DevExpress.Utils.DefaultBoolean.True;
                    ((XYDiagram)chartSub.Diagram).DefaultPane.ScrollBarOptions.XAxisScrollBarVisible = true;
                    ((XYDiagram)chartSub.Diagram).DefaultPane.ScrollBarOptions.BackColor = Color.WhiteSmoke;
                    ((XYDiagram)chartSub.Diagram).DefaultPane.ScrollBarOptions.BarColor = Color.SteelBlue;
                    ((XYDiagram)chartSub.Diagram).DefaultPane.ScrollBarOptions.BarThickness = 15;
                    //((XYDiagram)chartSub.Diagram).AxisX.Range.MaxValueInternal = this.CountOfXPoint;
                }

                // Y축 스크롤 및 Zoom 여부
                ((XYDiagram)chartSub.Diagram).EnableAxisYZooming = this.enableYAxisZoomAndScroll;
                ((XYDiagram)chartSub.Diagram).EnableAxisYScrolling = this.enableYAxisZoomAndScroll;
                if (this.enableYAxisZoomAndScroll)
                {
                    ((XYDiagram)chartSub.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.True;
                }
                else
                {
                    ((XYDiagram)chartSub.Diagram).DefaultPane.EnableAxisYScrolling = DevExpress.Utils.DefaultBoolean.False;
                }
                ((XYDiagram)chartSub.Diagram).DefaultPane.ScrollBarOptions.YAxisScrollBarVisible = true;
                ((XYDiagram)chartSub.Diagram).DefaultPane.ScrollBarOptions.BackColor = Color.WhiteSmoke;
                ((XYDiagram)chartSub.Diagram).DefaultPane.ScrollBarOptions.BarColor = Color.SteelBlue;
                ((XYDiagram)chartSub.Diagram).DefaultPane.ScrollBarOptions.BarThickness = 15;

                //((XYDiagram)chartSub.Diagram).AxisX.Range.Auto = false;
                //((XYDiagram)chartSub.Diagram).AxisX.Range.SideMarginsEnabled = false;
                //((XYDiagram)chartSub.Diagram).EnableAxisXScrolling = true;

                // X,Y축 라벨 표시
                ((XYDiagram)chartSub.Diagram).AxisX.Label.Visible = this.showXAxisLabel;
                ((XYDiagram)chartSub.Diagram).AxisY.Label.Visible = this.showYAxisLabel;

                //((XYDiagram)chartSub.Diagram).AxisY.Range.AlwaysShowZeroLevel = false;

                this.chartSub.EndInit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ChartSub", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 라인(스펙, 관리선)의 끝에만 라벨이 보이도록
        private void chartSub_CustomDrawSeriesPoint(object sender, CustomDrawSeriesPointEventArgs e)
        {
            if (e.Series.Name == "ucl" || e.Series.Name == "lcl")
            {
                if (e.SeriesPoint.Tag == null)
                {
                    e.LabelText = string.Empty;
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
                Solva.Framework.Comm.ChartSave.saveToFile(this.chartSub, sfd.FileName);
            }
        }

        private void copyClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Solva.Framework.Comm.ChartSave.saveToClipBoard(this.chartSub);
        }

        #endregion
    }

}   // end of namespace
