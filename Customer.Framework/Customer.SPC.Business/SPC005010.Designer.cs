namespace Customer.SPC.Business
{
    partial class SPC005010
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
            this.lblInspDivision = new System.Windows.Forms.Label();
            this.cboInspDivision = new System.Windows.Forms.ComboBox();
            this.btnSetting = new System.Windows.Forms.Button();
            this.tlpPpkGrade = new System.Windows.Forms.TableLayoutPanel();
            this.lblDescE = new System.Windows.Forms.Label();
            this.lblE = new System.Windows.Forms.Label();
            this.lblDescD = new System.Windows.Forms.Label();
            this.lblD = new System.Windows.Forms.Label();
            this.lblDescC = new System.Windows.Forms.Label();
            this.lblC = new System.Windows.Forms.Label();
            this.lblDescB = new System.Windows.Forms.Label();
            this.lblB = new System.Windows.Forms.Label();
            this.lblDescA = new System.Windows.Forms.Label();
            this.lblA = new System.Windows.Forms.Label();
            this.btnGrade = new System.Windows.Forms.Button();
            this.cboFactory = new System.Windows.Forms.ComboBox();
            this.lblFactory = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpYYYYMM = new System.Windows.Forms.DateTimePicker();
            this.tlpPpkStatus = new System.Windows.Forms.TableLayoutPanel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabTrends = new System.Windows.Forms.TabPage();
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
            this.gridColumn14 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ucBarCumChart1 = new Solva.SPC.Graph.ucBarCumChart();
            this.ucBarCumChart2 = new Solva.SPC.Graph.ucBarCumChart();
            this.ucBarCumChart3 = new Solva.SPC.Graph.ucBarCumChart();
            this.pnlHead.SuspendLayout();
            this.tlpPpkGrade.SuspendLayout();
            this.tlpPpkStatus.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabTrends.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewData)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHead
            // 
            this.pnlHead.BackColor = System.Drawing.SystemColors.Control;
            this.pnlHead.Controls.Add(this.lblInspDivision);
            this.pnlHead.Controls.Add(this.cboInspDivision);
            this.pnlHead.Controls.Add(this.btnSetting);
            this.pnlHead.Controls.Add(this.tlpPpkGrade);
            this.pnlHead.Controls.Add(this.cboFactory);
            this.pnlHead.Controls.Add(this.lblFactory);
            this.pnlHead.Controls.Add(this.lblDate);
            this.pnlHead.Controls.Add(this.dtpYYYYMM);
            this.pnlHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHead.Location = new System.Drawing.Point(0, 3);
            this.pnlHead.Name = "pnlHead";
            this.pnlHead.Size = new System.Drawing.Size(1199, 42);
            this.pnlHead.TabIndex = 4;
            // 
            // lblInspDivision
            // 
            this.lblInspDivision.AutoSize = true;
            this.lblInspDivision.Location = new System.Drawing.Point(358, 15);
            this.lblInspDivision.Name = "lblInspDivision";
            this.lblInspDivision.Size = new System.Drawing.Size(53, 12);
            this.lblInspDivision.TabIndex = 41;
            this.lblInspDivision.Text = "검사대상";
            // 
            // cboInspDivision
            // 
            this.cboInspDivision.FormattingEnabled = true;
            this.cboInspDivision.Location = new System.Drawing.Point(423, 11);
            this.cboInspDivision.Name = "cboInspDivision";
            this.cboInspDivision.Size = new System.Drawing.Size(129, 20);
            this.cboInspDivision.TabIndex = 40;
            this.cboInspDivision.SelectedIndexChanged += new System.EventHandler(this.cboInspDivision_SelectedIndexChanged);
            // 
            // btnSetting
            // 
            this.btnSetting.Location = new System.Drawing.Point(498, 9);
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.Size = new System.Drawing.Size(75, 23);
            this.btnSetting.TabIndex = 30;
            this.btnSetting.Text = "설정";
            this.btnSetting.UseVisualStyleBackColor = true;
            this.btnSetting.Visible = false;
            this.btnSetting.Click += new System.EventHandler(this.btnSetting_Click);
            // 
            // tlpPpkGrade
            // 
            this.tlpPpkGrade.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpPpkGrade.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tlpPpkGrade.ColumnCount = 11;
            this.tlpPpkGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlpPpkGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpPpkGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tlpPpkGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpPpkGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tlpPpkGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpPpkGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tlpPpkGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpPpkGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tlpPpkGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpPpkGrade.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.tlpPpkGrade.Controls.Add(this.lblDescE, 10, 0);
            this.tlpPpkGrade.Controls.Add(this.lblE, 9, 0);
            this.tlpPpkGrade.Controls.Add(this.lblDescD, 8, 0);
            this.tlpPpkGrade.Controls.Add(this.lblD, 7, 0);
            this.tlpPpkGrade.Controls.Add(this.lblDescC, 6, 0);
            this.tlpPpkGrade.Controls.Add(this.lblC, 5, 0);
            this.tlpPpkGrade.Controls.Add(this.lblDescB, 4, 0);
            this.tlpPpkGrade.Controls.Add(this.lblB, 3, 0);
            this.tlpPpkGrade.Controls.Add(this.lblDescA, 2, 0);
            this.tlpPpkGrade.Controls.Add(this.lblA, 1, 0);
            this.tlpPpkGrade.Controls.Add(this.btnGrade, 0, 0);
            this.tlpPpkGrade.Location = new System.Drawing.Point(575, 9);
            this.tlpPpkGrade.Margin = new System.Windows.Forms.Padding(0);
            this.tlpPpkGrade.Name = "tlpPpkGrade";
            this.tlpPpkGrade.RowCount = 1;
            this.tlpPpkGrade.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPpkGrade.Size = new System.Drawing.Size(615, 23);
            this.tlpPpkGrade.TabIndex = 26;
            // 
            // lblDescE
            // 
            this.lblDescE.Location = new System.Drawing.Point(544, 1);
            this.lblDescE.Name = "lblDescE";
            this.lblDescE.Size = new System.Drawing.Size(69, 18);
            this.lblDescE.TabIndex = 10;
            this.lblDescE.Text = "∞ ~ 0.66";
            this.lblDescE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblE
            // 
            this.lblE.BackColor = System.Drawing.Color.Red;
            this.lblE.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblE.Location = new System.Drawing.Point(510, 1);
            this.lblE.Margin = new System.Windows.Forms.Padding(0);
            this.lblE.Name = "lblE";
            this.lblE.Size = new System.Drawing.Size(30, 21);
            this.lblE.TabIndex = 9;
            this.lblE.Text = "E";
            this.lblE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDescD
            // 
            this.lblDescD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescD.Location = new System.Drawing.Point(437, 1);
            this.lblDescD.Name = "lblDescD";
            this.lblDescD.Size = new System.Drawing.Size(69, 21);
            this.lblDescD.TabIndex = 8;
            this.lblDescD.Text = "0.67 ~ 0.99";
            this.lblDescD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblD
            // 
            this.lblD.BackColor = System.Drawing.Color.Orange;
            this.lblD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblD.Location = new System.Drawing.Point(403, 1);
            this.lblD.Margin = new System.Windows.Forms.Padding(0);
            this.lblD.Name = "lblD";
            this.lblD.Size = new System.Drawing.Size(30, 21);
            this.lblD.TabIndex = 7;
            this.lblD.Text = "D";
            this.lblD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDescC
            // 
            this.lblDescC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescC.Location = new System.Drawing.Point(330, 1);
            this.lblDescC.Name = "lblDescC";
            this.lblDescC.Size = new System.Drawing.Size(69, 21);
            this.lblDescC.TabIndex = 6;
            this.lblDescC.Text = "1.0 ~ 1.32";
            this.lblDescC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblC
            // 
            this.lblC.BackColor = System.Drawing.Color.Yellow;
            this.lblC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblC.Location = new System.Drawing.Point(296, 1);
            this.lblC.Margin = new System.Windows.Forms.Padding(0);
            this.lblC.Name = "lblC";
            this.lblC.Size = new System.Drawing.Size(30, 21);
            this.lblC.TabIndex = 5;
            this.lblC.Text = "C";
            this.lblC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDescB
            // 
            this.lblDescB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescB.Location = new System.Drawing.Point(223, 1);
            this.lblDescB.Name = "lblDescB";
            this.lblDescB.Size = new System.Drawing.Size(69, 21);
            this.lblDescB.TabIndex = 4;
            this.lblDescB.Text = "1.33 ~ 1.66";
            this.lblDescB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblB
            // 
            this.lblB.BackColor = System.Drawing.Color.PaleGreen;
            this.lblB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblB.Location = new System.Drawing.Point(189, 1);
            this.lblB.Margin = new System.Windows.Forms.Padding(0);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(30, 21);
            this.lblB.TabIndex = 3;
            this.lblB.Text = "B";
            this.lblB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDescA
            // 
            this.lblDescA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescA.Location = new System.Drawing.Point(116, 1);
            this.lblDescA.Name = "lblDescA";
            this.lblDescA.Size = new System.Drawing.Size(69, 21);
            this.lblDescA.TabIndex = 2;
            this.lblDescA.Text = "1.67 ~ ∞";
            this.lblDescA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblA
            // 
            this.lblA.BackColor = System.Drawing.Color.Lime;
            this.lblA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblA.Location = new System.Drawing.Point(82, 1);
            this.lblA.Margin = new System.Windows.Forms.Padding(0);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(30, 21);
            this.lblA.TabIndex = 1;
            this.lblA.Text = "A";
            this.lblA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnGrade
            // 
            this.btnGrade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGrade.Location = new System.Drawing.Point(1, 1);
            this.btnGrade.Margin = new System.Windows.Forms.Padding(0);
            this.btnGrade.Name = "btnGrade";
            this.btnGrade.Size = new System.Drawing.Size(80, 21);
            this.btnGrade.TabIndex = 11;
            this.btnGrade.Text = "Cpk 등급";
            this.btnGrade.UseVisualStyleBackColor = true;
            // 
            // cboFactory
            // 
            this.cboFactory.FormattingEnabled = true;
            this.cboFactory.Location = new System.Drawing.Point(216, 11);
            this.cboFactory.Name = "cboFactory";
            this.cboFactory.Size = new System.Drawing.Size(121, 20);
            this.cboFactory.TabIndex = 25;
            // 
            // lblFactory
            // 
            this.lblFactory.AutoSize = true;
            this.lblFactory.Location = new System.Drawing.Point(181, 15);
            this.lblFactory.Name = "lblFactory";
            this.lblFactory.Size = new System.Drawing.Size(29, 12);
            this.lblFactory.TabIndex = 24;
            this.lblFactory.Text = "공장";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(11, 15);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(57, 12);
            this.lblDate.TabIndex = 23;
            this.lblDate.Text = "년월 선택";
            // 
            // dtpYYYYMM
            // 
            this.dtpYYYYMM.CustomFormat = "yyyy-MM";
            this.dtpYYYYMM.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpYYYYMM.Location = new System.Drawing.Point(81, 11);
            this.dtpYYYYMM.Name = "dtpYYYYMM";
            this.dtpYYYYMM.Size = new System.Drawing.Size(92, 21);
            this.dtpYYYYMM.TabIndex = 22;
            // 
            // tlpPpkStatus
            // 
            this.tlpPpkStatus.ColumnCount = 3;
            this.tlpPpkStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33332F));
            this.tlpPpkStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlpPpkStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlpPpkStatus.Controls.Add(this.tabControl1, 0, 1);
            this.tlpPpkStatus.Controls.Add(this.ucBarCumChart1, 0, 0);
            this.tlpPpkStatus.Controls.Add(this.ucBarCumChart2, 1, 0);
            this.tlpPpkStatus.Controls.Add(this.ucBarCumChart3, 2, 0);
            this.tlpPpkStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPpkStatus.Location = new System.Drawing.Point(0, 45);
            this.tlpPpkStatus.Name = "tlpPpkStatus";
            this.tlpPpkStatus.RowCount = 2;
            this.tlpPpkStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpPpkStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpPpkStatus.Size = new System.Drawing.Size(1199, 560);
            this.tlpPpkStatus.TabIndex = 5;
            // 
            // tabControl1
            // 
            this.tlpPpkStatus.SetColumnSpan(this.tabControl1, 3);
            this.tabControl1.Controls.Add(this.tabTrends);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(3, 255);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1193, 302);
            this.tabControl1.TabIndex = 0;
            // 
            // tabTrends
            // 
            this.tabTrends.Controls.Add(this.ucTrendChart1);
            this.tabTrends.Location = new System.Drawing.Point(4, 22);
            this.tabTrends.Name = "tabTrends";
            this.tabTrends.Padding = new System.Windows.Forms.Padding(3);
            this.tabTrends.Size = new System.Drawing.Size(1185, 276);
            this.tabTrends.TabIndex = 0;
            this.tabTrends.Text = "월별 공정능력 추이";
            this.tabTrends.UseVisualStyleBackColor = true;
            // 
            // ucTrendChart1
            // 
            this.ucTrendChart1.ChartTitle = "";
            this.ucTrendChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucTrendChart1.Location = new System.Drawing.Point(3, 3);
            this.ucTrendChart1.Name = "ucTrendChart1";
            this.ucTrendChart1.PositionOfDeciaml = 2;
            this.ucTrendChart1.RotateChart = false;
            this.ucTrendChart1.ShowAverageBar = true;
            this.ucTrendChart1.ShowLabel = true;
            this.ucTrendChart1.ShowXAxisLabel = true;
            this.ucTrendChart1.ShowYAxisLabel = true;
            this.ucTrendChart1.Size = new System.Drawing.Size(1179, 270);
            this.ucTrendChart1.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.gridData);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1185, 276);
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
            this.gridData.Size = new System.Drawing.Size(1179, 270);
            this.gridData.TabIndex = 0;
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
            this.gridColumn13,
            this.gridColumn14});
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
            // gridColumn14
            // 
            this.gridColumn14.Caption = "올해평균";
            this.gridColumn14.FieldName = "AVERAGE";
            this.gridColumn14.Name = "gridColumn14";
            this.gridColumn14.OptionsColumn.AllowEdit = false;
            this.gridColumn14.Visible = true;
            this.gridColumn14.VisibleIndex = 13;
            // 
            // ucBarCumChart1
            // 
            this.ucBarCumChart1.ChartTitle = "";
            this.ucBarCumChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucBarCumChart1.Location = new System.Drawing.Point(3, 3);
            this.ucBarCumChart1.Name = "ucBarCumChart1";
            this.ucBarCumChart1.PositionOfDeciaml = 1;
            this.ucBarCumChart1.ShowBarLabel = true;
            this.ucBarCumChart1.ShowXAxisLabel = true;
            this.ucBarCumChart1.ShowYAxisLabel = true;
            this.ucBarCumChart1.Size = new System.Drawing.Size(393, 246);
            this.ucBarCumChart1.TabIndex = 1;
            // 
            // ucBarCumChart2
            // 
            this.ucBarCumChart2.ChartTitle = "";
            this.ucBarCumChart2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucBarCumChart2.Location = new System.Drawing.Point(402, 3);
            this.ucBarCumChart2.Name = "ucBarCumChart2";
            this.ucBarCumChart2.PositionOfDeciaml = 1;
            this.ucBarCumChart2.ShowBarLabel = true;
            this.ucBarCumChart2.ShowXAxisLabel = true;
            this.ucBarCumChart2.ShowYAxisLabel = true;
            this.ucBarCumChart2.Size = new System.Drawing.Size(393, 246);
            this.ucBarCumChart2.TabIndex = 2;
            // 
            // ucBarCumChart3
            // 
            this.ucBarCumChart3.ChartTitle = "";
            this.ucBarCumChart3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucBarCumChart3.Location = new System.Drawing.Point(801, 3);
            this.ucBarCumChart3.Name = "ucBarCumChart3";
            this.ucBarCumChart3.PositionOfDeciaml = 1;
            this.ucBarCumChart3.ShowBarLabel = true;
            this.ucBarCumChart3.ShowXAxisLabel = true;
            this.ucBarCumChart3.ShowYAxisLabel = true;
            this.ucBarCumChart3.Size = new System.Drawing.Size(395, 246);
            this.ucBarCumChart3.TabIndex = 3;
            // 
            // SPC005010
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1199, 608);
            this.Controls.Add(this.tlpPpkStatus);
            this.Controls.Add(this.pnlHead);
            this.Name = "SPC005010";
            this.Text = "SPC005010";
            this.Load += new System.EventHandler(this.SPC005010_Load);
            this.Controls.SetChildIndex(this.pnlHead, 0);
            this.Controls.SetChildIndex(this.tlpPpkStatus, 0);
            this.pnlHead.ResumeLayout(false);
            this.pnlHead.PerformLayout();
            this.tlpPpkGrade.ResumeLayout(false);
            this.tlpPpkStatus.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabTrends.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHead;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpYYYYMM;
        private System.Windows.Forms.Label lblFactory;
        private System.Windows.Forms.ComboBox cboFactory;
        private System.Windows.Forms.TableLayoutPanel tlpPpkStatus;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabTrends;
        private Solva.SPC.Graph.ucTrendChart ucTrendChart1;
        private System.Windows.Forms.TabPage tabPage2;
        private DevExpress.XtraGrid.GridControl gridData;
        private DevExpress.XtraGrid.Views.Grid.GridView viewData;
        private Solva.SPC.Graph.ucBarCumChart ucBarCumChart1;
        private Solva.SPC.Graph.ucBarCumChart ucBarCumChart2;
        private Solva.SPC.Graph.ucBarCumChart ucBarCumChart3;
        private System.Windows.Forms.TableLayoutPanel tlpPpkGrade;
        private System.Windows.Forms.Label lblDescE;
        private System.Windows.Forms.Label lblE;
        private System.Windows.Forms.Label lblDescD;
        private System.Windows.Forms.Label lblD;
        private System.Windows.Forms.Label lblDescC;
        private System.Windows.Forms.Label lblC;
        private System.Windows.Forms.Label lblDescB;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.Label lblDescA;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Button btnGrade;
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
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn14;
        private System.Windows.Forms.Button btnSetting;
        private System.Windows.Forms.Label lblInspDivision;
        private System.Windows.Forms.ComboBox cboInspDivision;
    }
}