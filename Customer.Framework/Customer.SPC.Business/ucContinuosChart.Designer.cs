namespace Customer.SPC.Business
{
    partial class ucContinuosChart
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblInsp = new System.Windows.Forms.Label();
            this.lblPpk = new System.Windows.Forms.Label();
            this.lblGrade = new System.Windows.Forms.Label();
            this.txtPpk = new System.Windows.Forms.TextBox();
            this.txtGrade = new System.Windows.Forms.TextBox();
            this.tlpChart = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle2 = new System.Windows.Forms.Label();
            this.lblTitle1 = new System.Windows.Forms.Label();
            this.ucChartMain1 = new Solva.SPC.ControlChart.ucChartMain();
            this.ucChartSub1 = new Solva.SPC.ControlChart.ucChartSub();
            this.ucHistogram1 = new Solva.SPC.Graph.ucHistogram();
            this.pnlTop.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.tlpChart.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.tlpHeader);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(300, 80);
            this.pnlTop.TabIndex = 0;
            // 
            // tlpHeader
            // 
            this.tlpHeader.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tlpHeader.ColumnCount = 2;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Controls.Add(this.lblInsp, 0, 0);
            this.tlpHeader.Controls.Add(this.lblPpk, 0, 1);
            this.tlpHeader.Controls.Add(this.lblGrade, 0, 2);
            this.tlpHeader.Controls.Add(this.txtPpk, 1, 1);
            this.tlpHeader.Controls.Add(this.txtGrade, 1, 2);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpHeader.Location = new System.Drawing.Point(0, 0);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 3;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpHeader.Size = new System.Drawing.Size(300, 75);
            this.tlpHeader.TabIndex = 0;
            // 
            // lblInsp
            // 
            this.lblInsp.BackColor = System.Drawing.Color.Gray;
            this.tlpHeader.SetColumnSpan(this.lblInsp, 2);
            this.lblInsp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInsp.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblInsp.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.lblInsp.Location = new System.Drawing.Point(4, 1);
            this.lblInsp.Name = "lblInsp";
            this.lblInsp.Size = new System.Drawing.Size(292, 23);
            this.lblInsp.TabIndex = 0;
            this.lblInsp.Text = "항목 Inspection";
            this.lblInsp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPpk
            // 
            this.lblPpk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPpk.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblPpk.Location = new System.Drawing.Point(4, 25);
            this.lblPpk.Name = "lblPpk";
            this.lblPpk.Size = new System.Drawing.Size(69, 23);
            this.lblPpk.TabIndex = 1;
            this.lblPpk.Text = "PPK";
            this.lblPpk.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrade
            // 
            this.lblGrade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGrade.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblGrade.Location = new System.Drawing.Point(4, 49);
            this.lblGrade.Name = "lblGrade";
            this.lblGrade.Size = new System.Drawing.Size(69, 25);
            this.lblGrade.TabIndex = 2;
            this.lblGrade.Text = "등급";
            this.lblGrade.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtPpk
            // 
            this.txtPpk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPpk.Location = new System.Drawing.Point(80, 28);
            this.txtPpk.Name = "txtPpk";
            this.txtPpk.ReadOnly = true;
            this.txtPpk.Size = new System.Drawing.Size(216, 21);
            this.txtPpk.TabIndex = 3;
            this.txtPpk.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtGrade
            // 
            this.txtGrade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGrade.Location = new System.Drawing.Point(80, 52);
            this.txtGrade.Name = "txtGrade";
            this.txtGrade.ReadOnly = true;
            this.txtGrade.Size = new System.Drawing.Size(216, 21);
            this.txtGrade.TabIndex = 4;
            this.txtGrade.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tlpChart
            // 
            this.tlpChart.ColumnCount = 1;
            this.tlpChart.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChart.Controls.Add(this.lblTitle2, 0, 3);
            this.tlpChart.Controls.Add(this.lblTitle1, 0, 0);
            this.tlpChart.Controls.Add(this.ucChartMain1, 0, 1);
            this.tlpChart.Controls.Add(this.ucChartSub1, 0, 2);
            this.tlpChart.Controls.Add(this.ucHistogram1, 0, 4);
            this.tlpChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChart.Location = new System.Drawing.Point(0, 80);
            this.tlpChart.Name = "tlpChart";
            this.tlpChart.RowCount = 5;
            this.tlpChart.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpChart.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tlpChart.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpChart.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpChart.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpChart.Size = new System.Drawing.Size(300, 520);
            this.tlpChart.TabIndex = 1;
            // 
            // lblTitle2
            // 
            this.lblTitle2.BackColor = System.Drawing.Color.Gray;
            this.lblTitle2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle2.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.lblTitle2.Location = new System.Drawing.Point(3, 341);
            this.lblTitle2.Name = "lblTitle2";
            this.lblTitle2.Size = new System.Drawing.Size(294, 20);
            this.lblTitle2.TabIndex = 4;
            this.lblTitle2.Text = "히스토그램";
            this.lblTitle2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle1
            // 
            this.lblTitle1.BackColor = System.Drawing.Color.Gray;
            this.lblTitle1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle1.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.lblTitle1.Location = new System.Drawing.Point(3, 0);
            this.lblTitle1.Name = "lblTitle1";
            this.lblTitle1.Size = new System.Drawing.Size(294, 20);
            this.lblTitle1.TabIndex = 3;
            this.lblTitle1.Text = "XBar-R 관리도";
            this.lblTitle1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ucChartMain1
            // 
            this.ucChartMain1.CountOfXPoint = 20;
            this.ucChartMain1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucChartMain1.EnableXAxisZoomAndScroll = false;
            this.ucChartMain1.EnableYAxisZoomAndScroll = true;
            this.ucChartMain1.LegendAlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.RightOutside;
            this.ucChartMain1.Location = new System.Drawing.Point(3, 23);
            this.ucChartMain1.Name = "ucChartMain1";
            this.ucChartMain1.PositionOfDeciaml = 3;
            this.ucChartMain1.ShowLegend = false;
            this.ucChartMain1.ShowSigmaZone = false;
            this.ucChartMain1.ShowSpecLine = true;
            this.ucChartMain1.ShowTrendRule1 = false;
            this.ucChartMain1.ShowTrendRule2 = false;
            this.ucChartMain1.ShowTrendRule3 = false;
            this.ucChartMain1.ShowTrendRule4 = false;
            this.ucChartMain1.ShowTrendRule5 = false;
            this.ucChartMain1.ShowTrendRule6 = false;
            this.ucChartMain1.ShowTrendRule7 = false;
            this.ucChartMain1.ShowTrendRule8 = false;
            this.ucChartMain1.ShowXAxisLabel = true;
            this.ucChartMain1.ShowYAxisLabel = true;
            this.ucChartMain1.Size = new System.Drawing.Size(294, 157);
            this.ucChartMain1.TabIndex = 0;
            // 
            // ucChartSub1
            // 
            this.ucChartSub1.CountOfXPoint = 20;
            this.ucChartSub1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucChartSub1.EnableXAxisZoomAndScroll = false;
            this.ucChartSub1.EnableYAxisZoomAndScroll = true;
            this.ucChartSub1.Location = new System.Drawing.Point(3, 186);
            this.ucChartSub1.Name = "ucChartSub1";
            this.ucChartSub1.PositionOfDeciaml = 3;
            this.ucChartSub1.ShowLegend = false;
            this.ucChartSub1.ShowTrendRule1 = false;
            this.ucChartSub1.ShowTrendRule2 = false;
            this.ucChartSub1.ShowTrendRule3 = false;
            this.ucChartSub1.ShowTrendRule4 = false;
            this.ucChartSub1.ShowTrendRule5 = false;
            this.ucChartSub1.ShowTrendRule6 = false;
            this.ucChartSub1.ShowTrendRule7 = false;
            this.ucChartSub1.ShowTrendRule8 = false;
            this.ucChartSub1.ShowXAxisLabel = true;
            this.ucChartSub1.ShowYAxisLabel = true;
            this.ucChartSub1.Size = new System.Drawing.Size(294, 152);
            this.ucChartSub1.TabIndex = 1;
            // 
            // ucHistogram1
            // 
            this.ucHistogram1.ChartTitle = "";
            this.ucHistogram1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucHistogram1.Location = new System.Drawing.Point(3, 364);
            this.ucHistogram1.Name = "ucHistogram1";
            this.ucHistogram1.ShowHistogram = true;
            this.ucHistogram1.ShowNormalDistribution = true;
            this.ucHistogram1.ShowSpecLine = true;
            this.ucHistogram1.ShowXAxisLabel = true;
            this.ucHistogram1.ShowYAxisLabel = true;
            this.ucHistogram1.Size = new System.Drawing.Size(294, 153);
            this.ucHistogram1.TabIndex = 2;
            // 
            // ucContinuosChart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tlpChart);
            this.Controls.Add(this.pnlTop);
            this.Name = "ucContinuosChart";
            this.Size = new System.Drawing.Size(300, 600);
            this.pnlTop.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.tlpHeader.PerformLayout();
            this.tlpChart.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.TableLayoutPanel tlpHeader;
        private System.Windows.Forms.TableLayoutPanel tlpChart;
        private Solva.SPC.ControlChart.ucChartMain ucChartMain1;
        private Solva.SPC.ControlChart.ucChartSub ucChartSub1;
        private Solva.SPC.Graph.ucHistogram ucHistogram1;
        private System.Windows.Forms.Label lblInsp;
        private System.Windows.Forms.Label lblPpk;
        private System.Windows.Forms.Label lblGrade;
        private System.Windows.Forms.TextBox txtPpk;
        private System.Windows.Forms.TextBox txtGrade;
        private System.Windows.Forms.Label lblTitle2;
        private System.Windows.Forms.Label lblTitle1;
    }
}
