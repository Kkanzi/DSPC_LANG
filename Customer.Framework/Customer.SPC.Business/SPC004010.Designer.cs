namespace Customer.SPC.Business
{
    partial class SPC004010
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHead = new System.Windows.Forms.Panel();
            this.xtabControlChart = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.tlpScatter = new System.Windows.Forms.TableLayoutPanel();
            this.ucScatterChart1 = new Solva.SPC.Graph.ucScatterChart();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblFormular = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDesc = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRValue = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chkDrawLine = new DevExpress.XtraEditors.CheckEdit();
            this.ucHistoY = new Solva.SPC.Graph.ucHistogram();
            this.ucHistoX = new Solva.SPC.Graph.ucHistogram();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.gridData = new DevExpress.XtraGrid.GridControl();
            this.viewData = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.xtabControlChart)).BeginInit();
            this.xtabControlChart.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            this.tlpScatter.SuspendLayout();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkDrawLine.Properties)).BeginInit();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewData)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHead
            // 
            this.pnlHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHead.Location = new System.Drawing.Point(0, 3);
            this.pnlHead.Name = "pnlHead";
            this.pnlHead.Size = new System.Drawing.Size(1096, 84);
            this.pnlHead.TabIndex = 2;
            // 
            // xtabControlChart
            // 
            this.xtabControlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtabControlChart.Location = new System.Drawing.Point(0, 87);
            this.xtabControlChart.Name = "xtabControlChart";
            this.xtabControlChart.SelectedTabPage = this.xtraTabPage1;
            this.xtabControlChart.Size = new System.Drawing.Size(1096, 522);
            this.xtabControlChart.TabIndex = 4;
            this.xtabControlChart.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Appearance.Header.Options.UseTextOptions = true;
            this.xtraTabPage1.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.xtraTabPage1.Controls.Add(this.tlpScatter);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(1090, 493);
            this.xtraTabPage1.TabPageWidth = 100;
            this.xtraTabPage1.Text = "산점도";
            // 
            // tlpScatter
            // 
            this.tlpScatter.ColumnCount = 3;
            this.tlpScatter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpScatter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpScatter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.tlpScatter.Controls.Add(this.ucScatterChart1, 0, 0);
            this.tlpScatter.Controls.Add(this.pnlRight, 2, 0);
            this.tlpScatter.Controls.Add(this.ucHistoY, 1, 0);
            this.tlpScatter.Controls.Add(this.ucHistoX, 1, 1);
            this.tlpScatter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpScatter.Location = new System.Drawing.Point(0, 0);
            this.tlpScatter.Name = "tlpScatter";
            this.tlpScatter.RowCount = 2;
            this.tlpScatter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpScatter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpScatter.Size = new System.Drawing.Size(1090, 493);
            this.tlpScatter.TabIndex = 0;
            // 
            // ucScatterChart1
            // 
            this.ucScatterChart1.ChartTitle = "";
            this.ucScatterChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucScatterChart1.Location = new System.Drawing.Point(3, 3);
            this.ucScatterChart1.Name = "ucScatterChart1";
            this.ucScatterChart1.PositionOfDeciaml = 2;
            this.tlpScatter.SetRowSpan(this.ucScatterChart1, 2);
            this.ucScatterChart1.ShowCurvLine = false;
            this.ucScatterChart1.ShowRegressionLine = true;
            this.ucScatterChart1.ShowXAxisLabel = true;
            this.ucScatterChart1.ShowYAxisLabel = true;
            this.ucScatterChart1.Size = new System.Drawing.Size(540, 487);
            this.ucScatterChart1.TabIndex = 0;
            // 
            // pnlRight
            // 
            this.pnlRight.Controls.Add(this.lblFormular);
            this.pnlRight.Controls.Add(this.label3);
            this.pnlRight.Controls.Add(this.txtDesc);
            this.pnlRight.Controls.Add(this.label2);
            this.pnlRight.Controls.Add(this.txtRValue);
            this.pnlRight.Controls.Add(this.label1);
            this.pnlRight.Controls.Add(this.chkDrawLine);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(843, 3);
            this.pnlRight.Name = "pnlRight";
            this.tlpScatter.SetRowSpan(this.pnlRight, 2);
            this.pnlRight.Size = new System.Drawing.Size(244, 487);
            this.pnlRight.TabIndex = 1;
            // 
            // lblFormular
            // 
            this.lblFormular.AutoSize = true;
            this.lblFormular.Location = new System.Drawing.Point(77, 156);
            this.lblFormular.Name = "lblFormular";
            this.lblFormular.Size = new System.Drawing.Size(87, 12);
            this.lblFormular.TabIndex = 6;
            this.lblFormular.Text = "y = {0} x + {1}";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 157);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 12);
            this.label3.TabIndex = 5;
            this.label3.Text = "회귀 수식";
            // 
            // txtDesc
            // 
            this.txtDesc.BackColor = System.Drawing.SystemColors.Info;
            this.txtDesc.Location = new System.Drawing.Point(56, 44);
            this.txtDesc.Multiline = true;
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.Size = new System.Drawing.Size(172, 64);
            this.txtDesc.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 3;
            this.label2.Text = "해석";
            // 
            // txtRValue
            // 
            this.txtRValue.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtRValue.Location = new System.Drawing.Point(56, 12);
            this.txtRValue.Name = "txtRValue";
            this.txtRValue.Size = new System.Drawing.Size(172, 21);
            this.txtRValue.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "R 값";
            // 
            // chkDrawLine
            // 
            this.chkDrawLine.EditValue = true;
            this.chkDrawLine.Location = new System.Drawing.Point(12, 125);
            this.chkDrawLine.Name = "chkDrawLine";
            this.chkDrawLine.Properties.Caption = "회귀선 그리기";
            this.chkDrawLine.Size = new System.Drawing.Size(115, 19);
            this.chkDrawLine.TabIndex = 0;
            this.chkDrawLine.CheckedChanged += new System.EventHandler(this.chkDrawLine_CheckedChanged);
            // 
            // ucHistoY
            // 
            this.ucHistoY.ChartTitle = "";
            this.ucHistoY.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucHistoY.Location = new System.Drawing.Point(549, 3);
            this.ucHistoY.Name = "ucHistoY";
            this.ucHistoY.ShowHistogram = true;
            this.ucHistoY.ShowNormalDistribution = true;
            this.ucHistoY.ShowSpecLine = true;
            this.ucHistoY.ShowXAxisLabel = true;
            this.ucHistoY.ShowYAxisLabel = true;
            this.ucHistoY.Size = new System.Drawing.Size(288, 240);
            this.ucHistoY.TabIndex = 2;
            // 
            // ucHistoX
            // 
            this.ucHistoX.ChartTitle = "";
            this.ucHistoX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucHistoX.Location = new System.Drawing.Point(549, 249);
            this.ucHistoX.Name = "ucHistoX";
            this.ucHistoX.ShowHistogram = true;
            this.ucHistoX.ShowNormalDistribution = true;
            this.ucHistoX.ShowSpecLine = true;
            this.ucHistoX.ShowXAxisLabel = true;
            this.ucHistoX.ShowYAxisLabel = true;
            this.ucHistoX.Size = new System.Drawing.Size(288, 241);
            this.ucHistoX.TabIndex = 3;
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Appearance.Header.Options.UseTextOptions = true;
            this.xtraTabPage2.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.xtraTabPage2.Controls.Add(this.gridData);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(1090, 493);
            this.xtraTabPage2.TabPageWidth = 100;
            this.xtraTabPage2.Text = "데이터";
            // 
            // gridData
            // 
            this.gridData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridData.Location = new System.Drawing.Point(0, 0);
            this.gridData.MainView = this.viewData;
            this.gridData.Name = "gridData";
            this.gridData.Size = new System.Drawing.Size(1090, 493);
            this.gridData.TabIndex = 0;
            this.gridData.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewData});
            // 
            // viewData
            // 
            this.viewData.Appearance.HeaderPanel.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewData.Appearance.HeaderPanel.Options.UseFont = true;
            this.viewData.GridControl = this.gridData;
            this.viewData.Name = "viewData";
            this.viewData.OptionsView.ShowGroupPanel = false;
            this.viewData.RowHeight = 25;
            // 
            // SPC004010
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1096, 612);
            this.Controls.Add(this.xtabControlChart);
            this.Controls.Add(this.pnlHead);
            this.Name = "SPC004010";
            this.Text = "SPC004010";
            this.Controls.SetChildIndex(this.pnlHead, 0);
            this.Controls.SetChildIndex(this.xtabControlChart, 0);
            ((System.ComponentModel.ISupportInitialize)(this.xtabControlChart)).EndInit();
            this.xtabControlChart.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            this.tlpScatter.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkDrawLine.Properties)).EndInit();
            this.xtraTabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHead;
        private DevExpress.XtraTab.XtraTabControl xtabControlChart;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private System.Windows.Forms.TableLayoutPanel tlpScatter;
        private Solva.SPC.Graph.ucScatterChart ucScatterChart1;
        private System.Windows.Forms.Panel pnlRight;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private DevExpress.XtraGrid.GridControl gridData;
        private DevExpress.XtraGrid.Views.Grid.GridView viewData;
        private System.Windows.Forms.Label lblFormular;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtRValue;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.CheckEdit chkDrawLine;
        private Solva.SPC.Graph.ucHistogram ucHistoY;
        private Solva.SPC.Graph.ucHistogram ucHistoX;
    }
}