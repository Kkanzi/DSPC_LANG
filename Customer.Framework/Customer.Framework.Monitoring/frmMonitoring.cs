using System;
using System.Data;
using Customer.Framework.Data;
using Solva.Framework.Comm;
using Solva.Framework.Data;
using System.Collections.Generic;
using Solva.SPC.ControlChart;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraCharts;

using Solva.Framework.DB;
using System.Drawing;

namespace Customer.Framework.Monitoring
{
    // 계량형 관리도
    public partial class frmMonitoring : BaseFormPop
    {
        #region Variable & Constants

        // DB Helper
        MsSqlHelper DbHelper = null;

        InspectionSelectInfo SelectInfo = new InspectionSelectInfo();
        DataTable dtSource = new DataTable();
        DataTable dtSummary = new DataTable();
        DataTable dtLine = new DataTable();
        DataTable dtSpecHitory = new DataTable();
        DataTable dtChartData = new DataTable();

        private bool _isFullScreen = false;
        private Rectangle _prevBounds;
        private FormBorderStyle _prevBorderStyle;
        private bool _prevTopMost;
        private FormWindowState _prevWindowState;
        private bool _prevControlBox;
        private bool _prevShowIcon;

        // 이상점 변동사항 체크 시점
        bool bOutlierCheck = false;

        // 시작 정지 모드
        bool isMonitoring = false;
        bool bAction = true;

        private int currentInspNum = -1;

        bool realDataGet = false;
        bool bChartFirst = true;

        DataTable dtInsp = null;

        // 모니터링 / 차트 색상 정의
        //System.Drawing.Color chartbgClr =  System.Drawing.Color.FromArgb(30, 36, 48);
        //System.Drawing.Color chartpaneClr = System.Drawing.Color.FromArgb(30, 36, 48);
        //System.Drawing.Color chartLineClr = System.Drawing.Color.DimGray;//DodgerBlue
        //System.Drawing.Color chartSeriseClr = System.Drawing.Color.White;
        //System.Drawing.Color chartGridClr = System.Drawing.Color.DarkGray;

        System.Drawing.Color chartbgClr = System.Drawing.Color.FromArgb(30, 36, 48);
        System.Drawing.Color chartpaneClr = System.Drawing.Color.FromArgb(30, 36, 48);
        System.Drawing.Color chartLineClr = System.Drawing.Color.White;
        System.Drawing.Color chartSeriseClr = System.Drawing.Color.White;
        System.Drawing.Color chartGridClr = System.Drawing.Color.DimGray;
        System.Drawing.Color chartGridSelectedClr = System.Drawing.Color.Orange;
        System.Drawing.Color chartTextlClr = System.Drawing.Color.White;

        System.Drawing.Color chartOutPointClr = System.Drawing.Color.OrangeRed;
        System.Drawing.Color chartUclClLclClr = System.Drawing.Color.SkyBlue;
        System.Drawing.Color chartUslLslClr = System.Drawing.Color.Red;

        #endregion

        #region Init & Base Event

        // 생성자
        public frmMonitoring(MsSqlHelper dbMan)
        {
            InitializeComponent();

            // DB연결
            this.DbHelper = dbMan;

            txtSiryoCnt.Text = AppConfigHelper.readAppSetting("SAMPLESIZE");
            txtRefresh.Text = AppConfigHelper.readAppSetting("REFRESH");

            UserInfo.UserID = "spcadmin";
            UserInfo.RoleID = DataInfo.Auditor;

            lbYYYYMMDD.Text = DateTime.Now.ToString("yyyy-MM-dd");
            lbHHMMSS.Text = DateTime.Now.ToString("HH:mm:ss");

            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape && _isFullScreen)
                    ExitFullScreen();
            };
        }

        // 폼로드
        private void SPC003010_Load(object sender, EventArgs e)
        {
            // 화면 초기설정
            initControls();

            tmRefresh.Stop();
            tmRefresh.Enabled = false;

            tmNextItem.Stop();
            tmNextItem.Enabled = false;

            GetTodayInspList();

            btnStart_Click(null, null);
        }

        private void label1_DoubleClick(object sender, EventArgs e)
        {
            if (_isFullScreen)
                ExitFullScreen();
            else
                EnterFullScreen();
        }

        private void EnterFullScreen()
        {
            if (_isFullScreen) return;

            // 현재 상태 백업
            _prevBounds = this.Bounds;
            _prevBorderStyle = this.FormBorderStyle;
            _prevTopMost = this.TopMost;
            _prevWindowState = this.WindowState;
            _prevControlBox = this.ControlBox;
            _prevShowIcon = this.ShowIcon;

            // 어떤 모니터에서 풀스크린 할지 결정 (라벨/폼 기준 모니터)
            var screen = Screen.FromControl(this);

            // 진입: 작업표시줄까지 덮으려면 보더를 없애고, Normal로 바꾼 뒤 Bounds를 "모니터 전체"로 맞춤.
            // TopMost를 켜서 작업표시줄 위에 올라오게 함.
            this.SuspendLayout();
            try
            {
                this.TopMost = true;
                this.ControlBox = false;
                this.ShowIcon = false;
                this.FormBorderStyle = FormBorderStyle.None;

                // Maximized 상태에서 보더리스로 바꾸면 Bounds 적용이 안될 수 있으니 Normal로
                this.WindowState = FormWindowState.Normal;
                this.StartPosition = FormStartPosition.Manual;
                this.Bounds = screen.Bounds;   // 작업표시줄 포함 전체 영역

                _isFullScreen = true;
            }
            finally
            {
                this.ResumeLayout();
            }
        }

        private void ExitFullScreen()
        {
            if (!_isFullScreen) return;

            this.SuspendLayout();
            try
            {
                // 복귀: 이전 상태 그대로
                this.TopMost = _prevTopMost;
                this.ControlBox = _prevControlBox;
                this.ShowIcon = _prevShowIcon;
                this.FormBorderStyle = _prevBorderStyle;

                // 복귀 순서: Normal로 만들고 Bounds 복원 후, 원래가 Maximized였다면 마지막에 Maximized
                this.WindowState = FormWindowState.Normal;
                this.Bounds = _prevBounds;
                this.WindowState = _prevWindowState;

                _isFullScreen = false;
            }
            finally
            {
                this.ResumeLayout();
            }
        }


        private void SPC003010_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmRefresh.Stop();
            tmRefresh.Enabled = false;

            tmNextItem.Stop();
            tmNextItem.Enabled = false;
        }

        // 화면 초기설정
        private void initControls()
        {
            gridView1.Appearance.VertLine.BackColor = chartbgClr;
            gridView1.Appearance.HorzLine.BackColor = chartGridClr;
            gridView1.Appearance.SelectedRow.ForeColor = chartGridSelectedClr;
            gridView1.Appearance.FocusedCell.ForeColor = chartGridSelectedClr;
            gridView1.Appearance.FocusedRow.ForeColor = chartGridSelectedClr;
            gridView1.Appearance.HideSelectionRow.ForeColor = chartGridSelectedClr; //chartGridSelectedClr;
            //gridView1.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.LightGray;
            //gridView1.Columns["INSP_ID"].SortIndex = 0;
            //gridView1.Columns["INSP_ID"].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;

            tableLayoutPanel1.BackColor = chartbgClr;
            
            this.ucHistogram1.DevChart.BackColor = chartbgClr;
            this.ucHistogram1.DevChart.BorderOptions.Color = chartbgClr;
            this.ucHistogram1.DevChart.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            ((DevExpress.XtraCharts.XYDiagram)this.ucHistogram1.DevChart.Diagram).AxisX.Color = chartLineClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucHistogram1.DevChart.Diagram).AxisX.GridLines.Color = chartGridClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucHistogram1.DevChart.Diagram).AxisX.GridLines.Visible = false;
            ((DevExpress.XtraCharts.XYDiagram)this.ucHistogram1.DevChart.Diagram).AxisX.VisibleInPanesSerializable = "-1";
            ((DevExpress.XtraCharts.XYDiagram)this.ucHistogram1.DevChart.Diagram).AxisY.VisibleInPanesSerializable = "-1";
            ((DevExpress.XtraCharts.XYDiagram)this.ucHistogram1.DevChart.Diagram).AxisY.Color = chartLineClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucHistogram1.DevChart.Diagram).AxisY.GridLines.Color = chartGridClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucHistogram1.DevChart.Diagram).AxisY.GridLines.Visible = true;
            ((DevExpress.XtraCharts.XYDiagram)this.ucHistogram1.DevChart.Diagram).DefaultPane.BackColor = chartpaneClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucHistogram1.DevChart.Diagram).Margins.All = 0;

            this.ucChartMain1.ShowTitle = true;
            this.ucChartMain1.TitleColor = "White";
            this.ucChartMain1.DevChart.BackColor = chartbgClr;
            this.ucChartMain1.DevChart.BorderOptions.Color = chartbgClr;
            this.ucChartMain1.DevChart.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.ucChartMain1.DevChart.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Left;
            this.ucChartMain1.DevChart.Legend.AlignmentVertical = LegendAlignmentVertical.Top;
            this.ucChartMain1.DevChart.Legend.BackColor = chartbgClr;
            this.ucChartMain1.DevChart.Legend.TextColor = chartTextlClr;
            this.ucChartMain1.DevChart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).Margins.All = 5;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisX.Label.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisX.Label.TextColor = chartTextlClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisX.VisibleInPanesSerializable = "-1";
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisX.Color = chartLineClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisX.GridLines.Color = chartGridClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisX.NumericScaleOptions.AutoGrid = true;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisX.GridLines.Visible = false;

            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisY.Color = chartLineClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisY.GridLines.Color = chartGridClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisY.GridLines.LineStyle.DashStyle = DevExpress.XtraCharts.DashStyle.Solid;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisY.NumericScaleOptions.GridSpacing = 2D;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisY.GridLines.Color = chartGridClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisY.NumericScaleOptions.AutoGrid = true;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisY.GridLines.Visible = true;

            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisY.Label.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisY.Label.TextColor = chartTextlClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).AxisY.VisibleInPanesSerializable = "-1";
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartMain1.DevChart.Diagram).DefaultPane.BackColor = chartpaneClr;

            this.ucChartSub1.ShowTitle = true;
            this.ucChartSub1.TitleColor = "White";
            this.ucChartSub1.DevChart.BackColor = chartbgClr;
            this.ucChartSub1.DevChart.BorderOptions.Color = chartbgClr;
            this.ucChartSub1.DevChart.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.ucChartSub1.DevChart.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Left;
            this.ucChartSub1.DevChart.Legend.AlignmentVertical = LegendAlignmentVertical.Top;
            this.ucChartSub1.DevChart.Legend.BackColor = chartbgClr;
            this.ucChartSub1.DevChart.Legend.TextColor = chartTextlClr;
            this.ucChartSub1.DevChart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartSub1.DevChart.Diagram).Margins.All = 5;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartSub1.DevChart.Diagram).AxisX.VisibleInPanesSerializable = "-1";
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartSub1.DevChart.Diagram).AxisX.Color = chartLineClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartSub1.DevChart.Diagram).AxisX.GridLines.Color = chartGridClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartSub1.DevChart.Diagram).AxisX.GridLines.Visible = false;

            ((DevExpress.XtraCharts.XYDiagram)this.ucChartSub1.DevChart.Diagram).AxisY.Color = chartLineClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartSub1.DevChart.Diagram).AxisY.VisibleInPanesSerializable = "-1";
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartSub1.DevChart.Diagram).AxisY.GridLines.Color = chartGridClr;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartSub1.DevChart.Diagram).AxisY.GridLines.Visible = true;
            ((DevExpress.XtraCharts.XYDiagram)this.ucChartSub1.DevChart.Diagram).DefaultPane.BackColor = chartpaneClr;

        }
        #endregion

        #region Control Event

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (bAction == true)
                {
                    bAction = false;

                    if (dtInsp != null && dtInsp.Rows.Count > 0)
                    {
                        lbAlert.Visible = false;
                        this.btnStart.Enabled = false;
                        this.btnStop.Enabled = true;
                    }
                    else
                    {
                        lbAlert.Visible = true;
                        lbAlert.Text = "No Data";
                    }

                    // 모니터링 호출
                    this.tmNextItem_Tick(this, null);

                    bAction = true;
                }
            }
            catch (Exception ex)
            {
                bAction = true;
            }
        }
        private void btnStop_Click(object sender, EventArgs e)
        {
            try
            {
                this.btnStart.Enabled = true;
                this.btnStop.Enabled = false;
                this.btnClose.Enabled = true;

                tmRefresh.Stop();
                tmRefresh.Enabled = false;

                tmNextItem.Stop();
                tmNextItem.Enabled = false;
            }
            catch
            {
            }
        }
        private void tmNextItem_Tick(object sender, EventArgs e)
        {
            tmRefresh.Stop();
            tmRefresh.Enabled = false;

            tmNextItem.Stop();
            tmNextItem.Enabled = false;

            try
            {
                if (bAction == true)
                {
                    bAction = false;

                    lbYYYYMMDD.Text = DateTime.Now.ToString("yyyy-MM-dd");
                    lbHHMMSS.Text = DateTime.Now.ToString("HH:mm:ss");

                    if (dtInsp == null || dtInsp.Rows.Count == 0)
                    {
                        GetTodayInspList();
                        currentInspNum = -1;
                    }

                    if (dtInsp != null && dtInsp.Rows.Count > 0)
                    {
                        lbAlert.Visible = false;
                        lbAlert.Text = "";

                        if (currentInspNum > dtInsp.Rows.Count - 1)
                        {
                            GetTodayInspList();
                            currentInspNum = -1;
                            gridView1.MoveFirst();
                        }

                        currentInspNum++;

                        InspectionSelectInfo info = new InspectionSelectInfo(dtInsp.Rows[currentInspNum]);
                        info.DateFrom = ((DateTime)dtInsp.Rows[currentInspNum]["STARTDT"]).ToString("yyyy-MM-dd");
                        info.DateTo = ((DateTime)dtInsp.Rows[currentInspNum]["ENDDT"]).ToString("yyyy-MM-dd");

                        //gridView1.SelectRow(gridView1.)
                        //DataRow row = gridView1.GetDataRow(gridView1.GetSelectedRows()[0]);
                        //gridView1.FocusedRowHandle = gridView1.LocateByValue("NUM", currentInspNum+1, null);
                        //gridView1.SelectRow(3);
                        
                        gridView1.FocusedRowHandle = currentInspNum;
                        //gridView1.MakeRowVisible(currentInspNum);
                        gridView1.TopRowIndex = currentInspNum;

                        if (dtInsp.Rows[currentInspNum]["Cp_Cpk_Use"].ToString().Trim().Equals("Cp"))
                        {
                            lb02.ForeColor = System.Drawing.Color.Yellow;
                            lbCp.ForeColor = System.Drawing.Color.Yellow;
                        }
                        else
                        {
                            lb02.ForeColor = System.Drawing.Color.White;
                            lbCp.ForeColor = System.Drawing.Color.White;
                        }


                        if (dtInsp.Rows[currentInspNum]["Cp_Cpk_Use"].ToString().Trim().Equals("Cpk"))
                        {
                            lb03.ForeColor = System.Drawing.Color.Yellow;
                            lbCpk.ForeColor = System.Drawing.Color.Yellow;
                        }
                        else
                        {
                            lb03.ForeColor = System.Drawing.Color.White;
                            lbCpk.ForeColor = System.Drawing.Color.White;
                        }

                        drawChart(info);
                    }
                    else
                    {
                        lbAlert.Visible = true;
                        lbAlert.Text = "No Data";

                        lblCntXbar.Text = "";
                        lb02.ForeColor = System.Drawing.Color.White;
                        lbCp.ForeColor = System.Drawing.Color.White;
                        lbCp.Text = "";
                        lb03.ForeColor = System.Drawing.Color.White;
                        lbCpk.ForeColor = System.Drawing.Color.White;
                        lbCpk.Text = "";

                        gridData.DataSource = null;

                        for (int i = 0; i < ucHistogram1.DevChart.Series.Count; i++)
                            ucHistogram1.DevChart.Series[i].Points.Clear();

                        for (int i = 0; i < ucChartMain1.DevChart.Series.Count;i++)
                            ucChartMain1.DevChart.Series[i].Points.Clear();

                        for (int i = 0; i < ucChartSub1.DevChart.Series.Count; i++)
                            ucChartSub1.DevChart.Series[i].Points.Clear();
                    }

                    int RefreshSec = Int32.Parse(txtRefresh.Text);
                    tmNextItem.Interval = RefreshSec * 1000;
                }
                else
                    tmNextItem.Interval = 100;

                bAction = true;
            }
            catch
            {
            }
            finally
            {
                bAction = true;
                tmNextItem.Enabled = true;
                tmNextItem.Start();

                tmRefresh.Enabled = true;
                tmRefresh.Start();
            }
        }
        private void tmRefresh_Tick(object sender, EventArgs e)
        {
            tmRefresh.Stop();
            tmRefresh.Enabled = false;
            try
            {
                if (bAction == true && tmNextItem.Enabled == true)
                {
                    lbYYYYMMDD.Text = DateTime.Now.ToString("yyyy-MM-dd");
                    lbHHMMSS.Text = DateTime.Now.ToString("HH:mm:ss");

                    if (dtInsp != null && dtInsp.Rows.Count > 0)
                    {
                        InspectionSelectInfo info = new InspectionSelectInfo(dtInsp.Rows[currentInspNum]);
                        info.DateFrom = ((DateTime)dtInsp.Rows[currentInspNum]["STARTDT"]).ToString("yyyy-MM-dd");
                        info.DateTo = ((DateTime)dtInsp.Rows[currentInspNum]["ENDDT"]).ToString("yyyy-MM-dd");

                        drawChart(info);
                    }
                    tmRefresh.Interval = 1000;
                }
                else
                    tmRefresh.Interval = 1000;
            }
            catch
            {
            }
            finally
            {
                tmRefresh.Enabled = true;
                tmRefresh.Start();
            }
        }

        private void txtRefresh_TextChanged(object sender, EventArgs e)
        {
            AppConfigHelper.writeAppSettng("REFRESH", txtRefresh.Text);
        }

        private void txtSiryoCnt_TextChanged(object sender, EventArgs e)
        {
            AppConfigHelper.writeAppSettng("SAMPLESIZE", txtSiryoCnt.Text);
        }
        #endregion

        #region Chart Drawning
        // 관리도 그리기
        private void drawControlChart(DataTable dtData, InspectionSelectInfo info)
        {
            try { 
                int sampleSize = Int32.Parse(info.SampleSize);
                double dUsl = string.IsNullOrEmpty(info.SpecUpper) ? double.NaN : Double.Parse(info.SpecUpper);
                double dLsl = string.IsNullOrEmpty(info.SpecLower) ? double.NaN : Double.Parse(info.SpecLower);

                if (dUsl.Equals(double.NaN) && dLsl.Equals(double.NaN))
                {
                    //MessageBox.Show("스펙정보가 입력되지 않았습니다.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable dtSummary = ConrolChartManager.summaryData(dtData, "LOT_NO", "INSPECT_DT", "INSP_DATA", sampleSize, SpcSummaryMehtod.ssmSampleSize, SpcMissingMethod.ssmRemove);
                if (dtSummary == null || (!info.ChartCode.Equals("xrs") && dtSummary.Rows.Count == 0) || (info.ChartCode.Equals("xrs") && dtSummary.Rows.Count < 2))
                {
                    //MessageBox.Show("해당 조건에 데이터가 충분히 존재하지 않습니다.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                ControlLine cl = new ControlLine();

                int k = 1;
                int mcnt = 0;
                string md = string.Empty;
                string old_md = string.Empty;
                int index = 0;

                #region 메인 관리도 설정
                ucChartMain1.ShowSigmaZone = false; // Zone 보이기
                ucChartMain1.ShowSpecLine = true;  // 스펙선 보이기
                ucChartMain1.ShowXAxisLabel = true;                   // X축라벨 보이기
                ucChartMain1.ShowYAxisLabel = true;                    // Y축라벨 보이기
                ucChartMain1.CountOfXPoint = 0;                        // X축 데이터 수
                ucChartMain1.EnableXAxisZoomAndScroll = false;          // X축 스크롤 여부
                ucChartMain1.EnableYAxisZoomAndScroll = false;          // Y축 스크롤 여부
                ucChartMain1.ShowLegend = true;

                // 서브 관리도 설정
                ucChartSub1.ShowXAxisLabel = true;
                ucChartSub1.ShowYAxisLabel = true;
                ucChartSub1.CountOfXPoint = 0;
                ucChartSub1.EnableYAxisZoomAndScroll = false;
                ucChartSub1.ShowLegend = true;

                #endregion

                #region 관리용 규격 데이터테이블
                DataTable dtSpec = new DataTable();
                dtSpec.Columns.Add("SpecDate", typeof(DateTime));
                dtSpec.Columns.Add("Usl", typeof(double));
                dtSpec.Columns.Add("Lsl", typeof(double));

                DataRow drSpec = dtSpec.NewRow();
                drSpec["SpecDate"] = DateTime.Now.AddYears(-10);
                if (double.IsNaN(dUsl)) drSpec["Usl"] = DBNull.Value;
                else drSpec["Usl"] = Convert.ToDecimal(dUsl);

                if (double.IsNaN(dLsl))
                    drSpec["Lsl"] = DBNull.Value;
                else
                    drSpec["Lsl"] = Convert.ToDecimal(dLsl);

                dtSpec.Rows.Add(drSpec);

                string charttype = GetCartXName(info.ChartCode);

                #endregion

                #region 관리용 관리선 데이터테이블
                dtLine = new DataTable();

                SpcChart spcChart = new SpcChart();

                if (string.IsNullOrEmpty(info.ChartCode))
                {
                    //if (sampleSize == 1) info.ChartCode = "xrs";
                    //else info.ChartCode = "xbarr";
                }

                switch (info.ChartCode)
                {
                    case "xbarr": spcChart = SpcChart.scXBarR; break;
                    case "xbars": spcChart = SpcChart.scXbarS; break;
                    case "xrs": spcChart = SpcChart.scXRs; break;
                    case "xbarsnew": spcChart = SpcChart.scXBarsNew; break;
                    case "xrsnew": spcChart = SpcChart.scXRsNew; break;
                }
                if (info.ForcedManageChartYn.Equals("Y"))
                    dtLine = Query.Instance.GetInterpretControlLine(info);
                else
                    dtLine = Query.Instance.GetControlLine(info);
                #endregion


                cl.calcuateControlLine(spcChart, dtSummary, info);

                ControlLine lastControlLine = ConrolChartManager.GetLastControlLine(dtSummary, dtLine, info);

                #region 관리도 그리기
                ucChartMain1.dtOrgData = dtSource;
                ucChartMain1.PositionOfDeciaml = 4;
                ucChartMain1.DrawChartMain(spcChart, lastControlLine.ChartKind, dtSummary, dtSpec, dtLine, cl, info);
                ucChartMain1.DevChart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
                ((ChartTitle)ucChartMain1.DevChart.Titles[0]).Indent = 0;

                ((XYDiagram)ucChartMain1.DevChart.Diagram).AxisX.Label.Visible = false;
                ((XYDiagram)ucChartMain1.DevChart.Diagram).AxisX.Color = chartLineClr;
                ((XYDiagram)ucChartMain1.DevChart.Diagram).AxisY.Color = chartLineClr;
                ((XYDiagram)ucChartMain1.DevChart.Diagram).AxisX.Label.TextColor = chartTextlClr;
                ((XYDiagram)ucChartMain1.DevChart.Diagram).AxisY.Label.TextColor = chartTextlClr;
                ((XYDiagram)ucChartMain1.DevChart.Diagram).AxisY.GridLines.Color = chartGridClr;
                ((XYDiagram)ucChartMain1.DevChart.Diagram).AxisY.GridLines.LineStyle.DashStyle = DashStyle.Dash;
                ((XYDiagram)ucChartMain1.DevChart.Diagram).AxisY.NumericScaleOptions.AutoGrid = true;
                ((XYDiagram)ucChartMain1.DevChart.Diagram).AxisY.WholeRange.Auto = true;
                ((XYDiagram)ucChartMain1.DevChart.Diagram).AxisY.WholeRange.AlwaysShowZeroLevel = false;
                ((XYDiagram)ucChartMain1.DevChart.Diagram).Margins.All = 0;


                if(bChartFirst)
                    ucChartMain1.DevChart.Series["value"].Name = "측정값";

                ucChartMain1.DevChart.Series["측정값"].Label.Font = new System.Drawing.Font("맑은고딕", 12, System.Drawing.FontStyle.Regular);
                ucChartMain1.DevChart.Series["측정값"].Label.TextColor = chartTextlClr;
                ucChartMain1.DevChart.Series["측정값"].Label.TextPattern = "{V}";
                ucChartMain1.DevChart.Series["측정값"].Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartMain1.DevChart.Series["측정값"].Label.BackColor = chartbgClr;
                ucChartMain1.DevChart.Series["측정값"].LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                ((LineSeriesView)ucChartMain1.DevChart.Series["측정값"].View).Color = chartSeriseClr; // 측정값
                ((LineSeriesView)ucChartMain1.DevChart.Series["측정값"].View).PointMarkerOptions.Size = 11;
                ((LineSeriesView)ucChartMain1.DevChart.Series["측정값"].View).LineMarkerOptions.Size = 11;
                ((LineSeriesView)ucChartMain1.DevChart.Series["측정값"].View).LineMarkerOptions.BorderVisible = false;
                ((LineSeriesView)ucChartMain1.DevChart.Series["측정값"].View).LineStyle.Thickness = 4;
                ((LineSeriesView)ucChartMain1.DevChart.Series["측정값"].View).Shadow.Color = System.Drawing.Color.DimGray;
                ((LineSeriesView)ucChartMain1.DevChart.Series["측정값"].View).Shadow.Visible = true;

                ucChartMain1.DevChart.Series["ucl"].CrosshairLabelVisibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartMain1.DevChart.Series["ucl"].Label.TextColor = chartTextlClr;
                ucChartMain1.DevChart.Series["ucl"].Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartMain1.DevChart.Series["ucl"].Label.BackColor = chartbgClr;
                ((LineSeriesView)ucChartMain1.DevChart.Series["ucl"].View).Color = chartUclClLclClr;  // LCL
                ((LineSeriesView)ucChartMain1.DevChart.Series["ucl"].View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;;
                ((LineSeriesView)ucChartMain1.DevChart.Series["ucl"].View).LineStyle.Thickness = 1;
                ((LineSeriesView)ucChartMain1.DevChart.Series["ucl"].View).LineStyle.DashStyle = DashStyle.Dash;


                ucChartMain1.DevChart.Series["cl"].CrosshairLabelVisibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartMain1.DevChart.Series["cl"].Label.TextColor = chartTextlClr;
                ucChartMain1.DevChart.Series["cl"].Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartMain1.DevChart.Series["cl"].Label.BackColor = chartbgClr;
                ((LineSeriesView)ucChartMain1.DevChart.Series["cl"].View).Color = chartUclClLclClr;  // CL
                ((LineSeriesView)ucChartMain1.DevChart.Series["cl"].View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
                ((LineSeriesView)ucChartMain1.DevChart.Series["cl"].View).LineStyle.Thickness = 1;

                ucChartMain1.DevChart.Series["lcl"].CrosshairLabelVisibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartMain1.DevChart.Series["lcl"].Label.TextColor = chartTextlClr;
                ucChartMain1.DevChart.Series["lcl"].Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartMain1.DevChart.Series["lcl"].Label.BackColor = chartbgClr;
                ((LineSeriesView)ucChartMain1.DevChart.Series["lcl"].View).Color = chartUclClLclClr;  // UCL
                ((LineSeriesView)ucChartMain1.DevChart.Series["lcl"].View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;;
                ((LineSeriesView)ucChartMain1.DevChart.Series["lcl"].View).LineStyle.Thickness = 1;
                ((LineSeriesView)ucChartMain1.DevChart.Series["lcl"].View).LineStyle.DashStyle = DashStyle.Dash;

                ucChartMain1.DevChart.Series["usl"].CrosshairLabelVisibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartMain1.DevChart.Series["usl"].Label.TextColor = chartTextlClr;
                ucChartMain1.DevChart.Series["usl"].Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartMain1.DevChart.Series["usl"].Label.BackColor = chartbgClr;
                ((LineSeriesView)ucChartMain1.DevChart.Series["usl"].View).Color = chartUslLslClr;   // USL
                ((LineSeriesView)ucChartMain1.DevChart.Series["usl"].View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;;

                ucChartMain1.DevChart.Series["lsl"].CrosshairLabelVisibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartMain1.DevChart.Series["lsl"].Label.TextColor = chartTextlClr;
                ucChartMain1.DevChart.Series["lsl"].Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartMain1.DevChart.Series["lsl"].Label.BackColor = chartbgClr;
                ((LineSeriesView)ucChartMain1.DevChart.Series["lsl"].View).Color = chartUslLslClr;   // LSL

                int nCount = 0;

                for (int i = 0; i <= 8; i++)
                {
                    if (bChartFirst)
                        ucChartMain1.DevChart.Series[i.ToString()].Name = "관리이탈-" + i.ToString();

                    ucChartMain1.DevChart.Series["관리이탈-" + i.ToString()].CrosshairLabelVisibility = DevExpress.Utils.DefaultBoolean.False;
                    ucChartMain1.DevChart.Series["관리이탈-" + i.ToString()].Label.TextColor = chartTextlClr;
                    ucChartMain1.DevChart.Series["관리이탈-" + i.ToString()].Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                    ucChartMain1.DevChart.Series["관리이탈-" + i.ToString()].Label.BackColor = chartbgClr;
                    ucChartMain1.DevChart.Series["관리이탈-" + i.ToString()].LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
                    ((PointSeriesView)ucChartMain1.DevChart.Series["관리이탈-" + i.ToString()].View).Color = chartOutPointClr;   // 관리이탈
                    ((PointSeriesView)ucChartMain1.DevChart.Series["관리이탈-" + i.ToString()].View).PointMarkerOptions.Size = 12;

                    //if(ucChartMain1.DevChart.Series["관리이탈-" + i.ToString()].Points != null)
                    //    nCount = nCount + ucChartMain1.DevChart.Series["관리이탈-" + i.ToString()].Points.Count;

                }

                bool bExist = false;
                int nruleResult = -1;
                for (int i = 0; i < ucChartMain1.DevChart.Series["측정값"].Points.Count; i++)
                {
                    bExist = false;
                    for (int s = 0; s <= 8; s++)
                    {
                        if (ucChartMain1.DevChart.Series["관리이탈-" + s.ToString()].Points != null 
                            && ucChartMain1.DevChart.Series["관리이탈-" + s.ToString()].Visible == true)
                        {
                            for (int c = 0; c < ucChartMain1.DevChart.Series["관리이탈-" + s.ToString()].Points.Count; c++)
                            {
                                if (ucChartMain1.DevChart.Series["측정값"].Points[i].Argument == ucChartMain1.DevChart.Series["관리이탈-" + s.ToString()].Points[c].Argument)
                                {
                                    bExist = true;
                                    nruleResult = s;
                                }
                            }
                        }
                    }
                    if (bExist) nCount++;
                }

                this.lblCntXbar.Text = nCount.ToString();
                if (nCount > 0) lblCntXbar.ForeColor = System.Drawing.Color.Red;
                else lblCntXbar.ForeColor = System.Drawing.Color.White;

                ucChartSub1.PositionOfDeciaml = 4;
                ucChartSub1.DrawChartMain(spcChart, lastControlLine.ChartKind, dtSummary, dtLine, cl, info);
                ucChartSub1.DevChart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
                ((ChartTitle)ucChartSub1.DevChart.Titles[0]).Indent = 0;

                ((XYDiagram)ucChartSub1.DevChart.Diagram).AxisX.WholeRange.Auto = false;
                ((XYDiagram)ucChartSub1.DevChart.Diagram).AxisX.Color = chartLineClr;
                ((XYDiagram)ucChartSub1.DevChart.Diagram).AxisY.Color = chartLineClr;
                ((XYDiagram)ucChartSub1.DevChart.Diagram).AxisX.Label.TextColor = chartTextlClr;
                ((XYDiagram)ucChartSub1.DevChart.Diagram).AxisY.Label.TextColor = chartTextlClr;
                ((XYDiagram)ucChartSub1.DevChart.Diagram).AxisY.GridLines.Color = chartGridClr;
                ((XYDiagram)ucChartSub1.DevChart.Diagram).AxisY.GridLines.LineStyle.DashStyle = DashStyle.Dash;
                ((XYDiagram)ucChartSub1.DevChart.Diagram).AxisY.NumericScaleOptions.AutoGrid = true;
                ((XYDiagram)ucChartSub1.DevChart.Diagram).AxisY.WholeRange.Auto = true;
                ((XYDiagram)ucChartSub1.DevChart.Diagram).AxisY.WholeRange.AlwaysShowZeroLevel = false;
                ((XYDiagram)ucChartSub1.DevChart.Diagram).Margins.All = 0;

                if(bChartFirst)
                    ucChartSub1.DevChart.Series["value"].Name = "Rs측정값";

                ucChartSub1.DevChart.Series["Rs측정값"].Label.Font = new System.Drawing.Font("맑은고딕", 12, System.Drawing.FontStyle.Regular);
                ucChartSub1.DevChart.Series["Rs측정값"].Label.TextColor = chartTextlClr;
                ucChartSub1.DevChart.Series["Rs측정값"].Label.TextPattern = "{V}";
                ucChartSub1.DevChart.Series["Rs측정값"].Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartSub1.DevChart.Series["Rs측정값"].Label.BackColor = chartbgClr;
                ucChartSub1.DevChart.Series["Rs측정값"].LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;

                ((LineSeriesView)ucChartSub1.DevChart.Series["Rs측정값"].View).Color = chartSeriseClr; // 측정값
                ((LineSeriesView)ucChartSub1.DevChart.Series["Rs측정값"].View).PointMarkerOptions.Size = 11;
                ((LineSeriesView)ucChartSub1.DevChart.Series["Rs측정값"].View).LineMarkerOptions.Size = 11;
                ((LineSeriesView)ucChartSub1.DevChart.Series["Rs측정값"].View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;
                ((LineSeriesView)ucChartSub1.DevChart.Series["Rs측정값"].View).LineStyle.Thickness = 4;
                ((LineSeriesView)ucChartSub1.DevChart.Series["Rs측정값"].View).Shadow.Visible = true;

                ucChartSub1.DevChart.Series["ucl"].Label.TextColor = chartTextlClr;
                ucChartSub1.DevChart.Series["ucl"].Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartSub1.DevChart.Series["ucl"].Label.BackColor = chartbgClr;
                ((LineSeriesView)ucChartSub1.DevChart.Series["ucl"].View).Color = chartUclClLclClr;  // UCL
                ((LineSeriesView)ucChartSub1.DevChart.Series["ucl"].View).LineStyle.Thickness = 1;
                ((LineSeriesView)ucChartSub1.DevChart.Series["ucl"].View).LineStyle.DashStyle = DashStyle.Dash;
                ((LineSeriesView)ucChartSub1.DevChart.Series["ucl"].View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;;

                ucChartSub1.DevChart.Series["cl"].Label.TextColor = chartTextlClr;
                ucChartSub1.DevChart.Series["cl"].Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
                ucChartSub1.DevChart.Series["cl"].Label.BackColor = chartbgClr;
                ((LineSeriesView)ucChartSub1.DevChart.Series["cl"].View).Color = chartUclClLclClr;  // CL
                ((LineSeriesView)ucChartSub1.DevChart.Series["cl"].View).LineStyle.Thickness = 1;
                ((LineSeriesView)ucChartSub1.DevChart.Series["cl"].View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;;


                for (int i = 1; i <= 8; i++)
                {

                    if (bChartFirst)
                    ucChartSub1.DevChart.Series[i.ToString()].Name = "관리이탈-" + i.ToString();

                    ucChartSub1.DevChart.Series["관리이탈-" + i.ToString()].Visible = false;
                    ((PointSeriesView)ucChartSub1.DevChart.Series["관리이탈-" + i.ToString()].View).Color = chartOutPointClr; // 관리이탈
                    ((PointSeriesView)ucChartSub1.DevChart.Series["관리이탈-" + i.ToString()].View).PointMarkerOptions.Size = 12;
                }

                #endregion

                #region 마지막 관리선 선택

                #endregion

                #region 관리도 타입 표시 문구

                if (info.ForcedManageChartYn.Equals("Y"))
                {
                    // 통계량 계산하기
                    this.calculateStatistics(dtData, info, dtSummary, cl, cl);
                }
                else
                {
                    // 통계량 계산하기
                    this.calculateStatistics(dtData, info, dtSummary, lastControlLine, cl);
                }

                #endregion

                bChartFirst = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("drawControlChart" + ex.Message.ToString());
            }
        }
        // 통계량 계산하기
        private void calculateStatistics(DataTable dtData, InspectionSelectInfo info, DataTable dtSummart, ControlLine cl, ControlLine clInterpreat)
        {
            try
            {
                ///////////////////////////////////////////////////////
                // 히스토그램 그리기
                double dUsl = string.IsNullOrEmpty(info.SpecUpper) ? double.NaN : Double.Parse(info.SpecUpper);
                double dLsl = string.IsNullOrEmpty(info.SpecLower) ? double.NaN : Double.Parse(info.SpecLower);
                double dMsl = (dUsl + dLsl) / 2;

                this.ucHistogram1.RotateChart = false;
                this.ucHistogram1.ShowSpecLine = true;
                this.ucHistogram1.ShowXAxisLabel = true;
                this.ucHistogram1.ShowYAxisLabel = true;
                this.ucHistogram1.ShowHistogram = true;
                this.ucHistogram1.ShowNormalDistribution = true;
                this.ucHistogram1.setData(dtData, "INSP_DATA", dUsl, dLsl);
                ///////////////////////////////////////////////////////
                // 통계계산
                Solva.STAT.Basic.BasicStat bs = new Solva.STAT.Basic.BasicStat();
                bs.addData(dtData, "INSP_DATA");
                Solva.STAT.Basic.CapabilityStat cs = new Solva.STAT.Basic.CapabilityStat(dUsl, dLsl,
                    Convert.ToDouble(bs.getAverage()), Convert.ToDouble(bs.getStandardDeviation()), clInterpreat.WithinStandardDeviation);

                ///////////////////////////////////////////////////////
                // 통계량 테이블1
                lbCp.Text = Math.Round(cs.CP, DataInfo.DecimalPointCpPpk).ToString();
                lbCpk.Text = Math.Round(cs.CPK, DataInfo.DecimalPointCpPpk).ToString();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("calculateStatistics" + ex.Message.ToString());
            }
        }

        #endregion

        #region Data Process
        // 조회

        public void GetTodayInspList()
        {
            try
            {
                dtInsp = Query.Instance.GetMonInspectTodayList();
                if (dtInsp != null && dtInsp.Rows.Count > 0)
                {
                    gridData.DataSource = dtInsp;
                    DateTime dtDateFrom = (DateTime)dtInsp.Rows[0]["STARTDT"];
                    DateTime dtDateTo = (DateTime)dtInsp.Rows[0]["ENDDT"];

                    DataTable dtAbnomalCnt = Query.Instance.GetMonInspectTodayAbnomalCnt(dtDateFrom, dtDateTo);
                    if (dtAbnomalCnt != null && dtAbnomalCnt.Rows.Count > 0)
                    {
                        lbNgCnt.Text = "NG(규격이탈) : " + dtAbnomalCnt.Rows[0]["BAD_CNT"].ToString() + " / " + dtAbnomalCnt.Rows[0]["BAD_END_CNT"].ToString() + "건(" + dtAbnomalCnt.Rows[0]["BAD_PER"].ToString() + "%)";
                        //if (!dtAbnomalCnt.Rows[0]["BAD_END_CNT"].ToString().Equals("0")) lbNgCnt.ForeColor = System.Drawing.Color.Red;
                        //else lbNgCnt.ForeColor = System.Drawing.Color.White;

                        lbAbnormalCnt.Text = "이상점 : " + dtAbnomalCnt.Rows[0]["AB_CNT"].ToString() + " / " + dtAbnomalCnt.Rows[0]["AB_END_CNT"].ToString() + "건(" + dtAbnomalCnt.Rows[0]["AB_PER"].ToString() + "%)";
                        //if (!dtAbnomalCnt.Rows[0]["AB_END_CNT"].ToString().Equals("0")) lbAbnormalCnt.ForeColor = System.Drawing.Color.Yellow;
                        //else lbAbnormalCnt.ForeColor = System.Drawing.Color.White;
                    }
                }
                else
                {
                    lbNgCnt.Text = "NG(규격이탈) : 0 / 0건(0%)";
                    lbAbnormalCnt.Text = "이상점 : 0 / 0건(0%)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("GetTodayInspList" + ex.Message.ToString());
            }
        }

        public void drawChart(InspectionSelectInfo info)
        {
            try
            {
                if (info != null)
                {
                    SelectInfo = info;
                    int nCnt = 0;
                    string strCnt = "10";
                    if(Int32.TryParse(txtSiryoCnt.Text,out nCnt)) { strCnt = nCnt.ToString(); }

                    dtChartData = Query.Instance.GetMonInspectData(info, strCnt);
                    dtSource = dtChartData.Copy();
                    if (dtChartData != null && dtChartData.Rows.Count > 0)
                    {
                        lbAlert.Visible = false;
                        drawControlChart(dtChartData, info);
                    }
                    else
                    {
                        lbAlert.Visible = true;
                        lbAlert.Text = "No Data";

                        lblCntXbar.Text = "";
                        lb02.ForeColor = System.Drawing.Color.White;
                        lbCp.ForeColor = System.Drawing.Color.White;
                        lbCp.Text = "";
                        lb03.ForeColor = System.Drawing.Color.White;
                        lbCpk.ForeColor = System.Drawing.Color.White;
                        lbCpk.Text = "";

                        gridData.DataSource = null;

                        for (int i = 0; i < ucHistogram1.DevChart.Series.Count; i++)
                            ucHistogram1.DevChart.Series[i].Points.Clear();

                        for (int i = 0; i < ucChartMain1.DevChart.Series.Count; i++)
                            ucChartMain1.DevChart.Series[i].Points.Clear();

                        for (int i = 0; i < ucChartSub1.DevChart.Series.Count; i++)
                            ucChartSub1.DevChart.Series[i].Points.Clear();

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("drawChart" + ex.Message.ToString());
            }
        }

        private string GetCartXName(string chartType)
        {
            string chartname = string.Empty;

            //2020-06-11 김성남 부장님 지시
            // 차트 타입을 001~006 등에서 xbars,xbarr 등으로 교체
            switch (chartType)
            {
                case "xbars":
                case "xbarr":
                    chartname = "XBar";
                    break;
                case "xrs":
                    chartname = "X";
                    break;
                default:
                    chartname = "XBar";
                    break;
            }

            return chartname;
        }

        #endregion

        
    }   

}   
