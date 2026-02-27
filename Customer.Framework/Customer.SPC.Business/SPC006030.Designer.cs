namespace Customer.SPC.Business
{
    partial class SPC006030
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
            this.cboFactory = new System.Windows.Forms.ComboBox();
            this.lblFactory = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpYYYYMM = new System.Windows.Forms.DateTimePicker();
            this.tlpOutlierStatus = new System.Windows.Forms.TableLayoutPanel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.ucTrendChart1 = new Solva.SPC.Graph.ucTrendChart();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.gridData = new DevExpress.XtraGrid.GridControl();
            this.viewData = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn10 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn11 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn12 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn13 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ucBarPointChart1 = new Solva.SPC.Graph.ucBarPointChart();
            this.ucBarPointChart2 = new Solva.SPC.Graph.ucBarPointChart();
            this.ucBarPointChart3 = new Solva.SPC.Graph.ucBarPointChart();
            this.pnlHead.SuspendLayout();
            this.tlpOutlierStatus.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewData)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHead
            // 
            this.pnlHead.BackColor = System.Drawing.SystemColors.Control;
            this.pnlHead.Controls.Add(this.cboFactory);
            this.pnlHead.Controls.Add(this.lblFactory);
            this.pnlHead.Controls.Add(this.lblDate);
            this.pnlHead.Controls.Add(this.dtpYYYYMM);
            this.pnlHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHead.Location = new System.Drawing.Point(0, 3);
            this.pnlHead.Name = "pnlHead";
            this.pnlHead.Size = new System.Drawing.Size(1082, 42);
            this.pnlHead.TabIndex = 5;
            // 
            // cboFactory
            // 
            this.cboFactory.FormattingEnabled = true;
            this.cboFactory.Location = new System.Drawing.Point(262, 11);
            this.cboFactory.Name = "cboFactory";
            this.cboFactory.Size = new System.Drawing.Size(121, 20);
            this.cboFactory.TabIndex = 25;
            // 
            // lblFactory
            // 
            this.lblFactory.AutoSize = true;
            this.lblFactory.Location = new System.Drawing.Point(227, 15);
            this.lblFactory.Name = "lblFactory";
            this.lblFactory.Size = new System.Drawing.Size(29, 12);
            this.lblFactory.TabIndex = 24;
            this.lblFactory.Text = "공장";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(31, 15);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(57, 12);
            this.lblDate.TabIndex = 23;
            this.lblDate.Text = "년월 선택";
            // 
            // dtpYYYYMM
            // 
            this.dtpYYYYMM.CustomFormat = "yyyy-MM";
            this.dtpYYYYMM.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpYYYYMM.Location = new System.Drawing.Point(101, 10);
            this.dtpYYYYMM.Name = "dtpYYYYMM";
            this.dtpYYYYMM.Size = new System.Drawing.Size(92, 21);
            this.dtpYYYYMM.TabIndex = 22;
            // 
            // tlpOutlierStatus
            // 
            this.tlpOutlierStatus.ColumnCount = 3;
            this.tlpOutlierStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlpOutlierStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlpOutlierStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlpOutlierStatus.Controls.Add(this.tabControl1, 0, 1);
            this.tlpOutlierStatus.Controls.Add(this.ucBarPointChart1, 0, 0);
            this.tlpOutlierStatus.Controls.Add(this.ucBarPointChart2, 1, 0);
            this.tlpOutlierStatus.Controls.Add(this.ucBarPointChart3, 2, 0);
            this.tlpOutlierStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpOutlierStatus.Location = new System.Drawing.Point(0, 45);
            this.tlpOutlierStatus.Name = "tlpOutlierStatus";
            this.tlpOutlierStatus.RowCount = 2;
            this.tlpOutlierStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpOutlierStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpOutlierStatus.Size = new System.Drawing.Size(1082, 475);
            this.tlpOutlierStatus.TabIndex = 6;
            // 
            // tabControl1
            // 
            this.tlpOutlierStatus.SetColumnSpan(this.tabControl1, 3);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(3, 216);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1076, 256);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.ucTrendChart1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1068, 230);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "이상조치율 월별추이";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // ucTrendChart1
            // 
            this.ucTrendChart1.ChartTitle = "";
            this.ucTrendChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucTrendChart1.Location = new System.Drawing.Point(3, 3);
            this.ucTrendChart1.Name = "ucTrendChart1";
            this.ucTrendChart1.PositionOfDeciaml = 2;
            this.ucTrendChart1.ShowAverageBar = true;
            this.ucTrendChart1.ShowLabel = true;
            this.ucTrendChart1.ShowXAxisLabel = true;
            this.ucTrendChart1.ShowYAxisLabel = true;
            this.ucTrendChart1.Size = new System.Drawing.Size(1062, 224);
            this.ucTrendChart1.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.gridData);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1068, 230);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "데이터";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // gridData
            // 
            this.gridData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridData.Location = new System.Drawing.Point(3, 3);
            this.gridData.MainView = this.viewData;
            this.gridData.Name = "gridData";
            this.gridData.Size = new System.Drawing.Size(1062, 224);
            this.gridData.TabIndex = 1;
            this.gridData.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewData});
            // 
            // viewData
            // 
            this.viewData.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumn2,
            this.gridColumn3,
            this.gridColumn4,
            this.gridColumn5,
            this.gridColumn6,
            this.gridColumn7,
            this.gridColumn8,
            this.gridColumn9,
            this.gridColumn10,
            this.gridColumn11,
            this.gridColumn12,
            this.gridColumn13});
            this.viewData.GridControl = this.gridData;
            this.viewData.Name = "viewData";
            this.viewData.OptionsView.ShowGroupPanel = false;
            this.viewData.RowHeight = 25;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "공정";
            this.gridColumn1.FieldName = "PROC_NAME";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.OptionsColumn.AllowEdit = false;
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "1월";
            this.gridColumn2.FieldName = "MONTH1";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.OptionsColumn.AllowEdit = false;
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 1;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "2월";
            this.gridColumn3.FieldName = "MONTH2";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.OptionsColumn.AllowEdit = false;
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 2;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "3월";
            this.gridColumn4.FieldName = "MONTH3";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.OptionsColumn.AllowEdit = false;
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 3;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "4월";
            this.gridColumn5.FieldName = "MONTH4";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.OptionsColumn.AllowEdit = false;
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 4;
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "5월";
            this.gridColumn6.FieldName = "MONTH5";
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.OptionsColumn.AllowEdit = false;
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 5;
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "6월";
            this.gridColumn7.FieldName = "MONTH6";
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.OptionsColumn.AllowEdit = false;
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 6;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "7월";
            this.gridColumn8.FieldName = "MONTH7";
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.OptionsColumn.AllowEdit = false;
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 7;
            // 
            // gridColumn9
            // 
            this.gridColumn9.Caption = "8월";
            this.gridColumn9.FieldName = "MONTH8";
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.OptionsColumn.AllowEdit = false;
            this.gridColumn9.Visible = true;
            this.gridColumn9.VisibleIndex = 8;
            // 
            // gridColumn10
            // 
            this.gridColumn10.Caption = "9월";
            this.gridColumn10.FieldName = "MONTH9";
            this.gridColumn10.Name = "gridColumn10";
            this.gridColumn10.OptionsColumn.AllowEdit = false;
            this.gridColumn10.Visible = true;
            this.gridColumn10.VisibleIndex = 9;
            // 
            // gridColumn11
            // 
            this.gridColumn11.Caption = "10월";
            this.gridColumn11.FieldName = "MONTH10";
            this.gridColumn11.Name = "gridColumn11";
            this.gridColumn11.OptionsColumn.AllowEdit = false;
            this.gridColumn11.Visible = true;
            this.gridColumn11.VisibleIndex = 10;
            // 
            // gridColumn12
            // 
            this.gridColumn12.Caption = "11월";
            this.gridColumn12.FieldName = "MONTH11";
            this.gridColumn12.Name = "gridColumn12";
            this.gridColumn12.OptionsColumn.AllowEdit = false;
            this.gridColumn12.Visible = true;
            this.gridColumn12.VisibleIndex = 11;
            // 
            // gridColumn13
            // 
            this.gridColumn13.Caption = "12월";
            this.gridColumn13.FieldName = "MONTH12";
            this.gridColumn13.Name = "gridColumn13";
            this.gridColumn13.OptionsColumn.AllowEdit = false;
            this.gridColumn13.Visible = true;
            this.gridColumn13.VisibleIndex = 12;
            // 
            // ucBarPointChart1
            // 
            this.ucBarPointChart1.ChartTitle = "";
            this.ucBarPointChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucBarPointChart1.Location = new System.Drawing.Point(3, 3);
            this.ucBarPointChart1.Name = "ucBarPointChart1";
            this.ucBarPointChart1.PositionOfDeciaml = 1;
            this.ucBarPointChart1.ShowLabel = true;
            this.ucBarPointChart1.ShowXAxisLabel = true;
            this.ucBarPointChart1.ShowYAxisLabel = true;
            this.ucBarPointChart1.Size = new System.Drawing.Size(354, 207);
            this.ucBarPointChart1.TabIndex = 1;
            // 
            // ucBarPointChart2
            // 
            this.ucBarPointChart2.ChartTitle = "";
            this.ucBarPointChart2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucBarPointChart2.Location = new System.Drawing.Point(363, 3);
            this.ucBarPointChart2.Name = "ucBarPointChart2";
            this.ucBarPointChart2.PositionOfDeciaml = 1;
            this.ucBarPointChart2.ShowLabel = true;
            this.ucBarPointChart2.ShowXAxisLabel = true;
            this.ucBarPointChart2.ShowYAxisLabel = true;
            this.ucBarPointChart2.Size = new System.Drawing.Size(354, 207);
            this.ucBarPointChart2.TabIndex = 2;
            // 
            // ucBarPointChart3
            // 
            this.ucBarPointChart3.ChartTitle = "";
            this.ucBarPointChart3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucBarPointChart3.Location = new System.Drawing.Point(723, 3);
            this.ucBarPointChart3.Name = "ucBarPointChart3";
            this.ucBarPointChart3.PositionOfDeciaml = 1;
            this.ucBarPointChart3.ShowLabel = true;
            this.ucBarPointChart3.ShowXAxisLabel = true;
            this.ucBarPointChart3.ShowYAxisLabel = true;
            this.ucBarPointChart3.Size = new System.Drawing.Size(356, 207);
            this.ucBarPointChart3.TabIndex = 3;
            // 
            // SPC006030
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1082, 523);
            this.Controls.Add(this.tlpOutlierStatus);
            this.Controls.Add(this.pnlHead);
            this.Name = "SPC006030";
            this.Text = "SPC006030";
            this.Load += new System.EventHandler(this.SPC006030_Load);
            this.Controls.SetChildIndex(this.pnlHead, 0);
            this.Controls.SetChildIndex(this.tlpOutlierStatus, 0);
            this.pnlHead.ResumeLayout(false);
            this.pnlHead.PerformLayout();
            this.tlpOutlierStatus.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHead;
        private System.Windows.Forms.ComboBox cboFactory;
        private System.Windows.Forms.Label lblFactory;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpYYYYMM;
        private System.Windows.Forms.TableLayoutPanel tlpOutlierStatus;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private Solva.SPC.Graph.ucBarPointChart ucBarPointChart1;
        private Solva.SPC.Graph.ucBarPointChart ucBarPointChart2;
        private Solva.SPC.Graph.ucBarPointChart ucBarPointChart3;
        private Solva.SPC.Graph.ucTrendChart ucTrendChart1;
        private DevExpress.XtraGrid.GridControl gridData;
        private DevExpress.XtraGrid.Views.Grid.GridView viewData;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn10;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn11;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn12;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn13;
    }
}