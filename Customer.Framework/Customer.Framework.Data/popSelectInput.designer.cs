namespace Customer.Framework.Data
{
    partial class popSelectInput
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.gdGoods = new DevExpress.XtraGrid.GridControl();
            this.gvGoods = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridSelect = new DevExpress.XtraGrid.Columns.GridColumn();
            this.reposSelect = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.gdGodsName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridMin = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridMax = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lblTitle = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gdGoods)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGoods)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.reposSelect)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.CadetBlue;
            this.panel1.Controls.Add(this.btnClear);
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(635, 55);
            this.panel1.TabIndex = 0;
            // 
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnClear.Location = new System.Drawing.Point(350, 8);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(87, 36);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "초기화";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.Location = new System.Drawing.Point(536, 8);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(87, 36);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "초기화 후 닫 기";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAdd.Location = new System.Drawing.Point(443, 8);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(87, 36);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "적 용";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(12, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(205, 40);
            this.label1.TabIndex = 2;
            this.label1.Text = "선택 입력";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.tableLayoutPanel1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 55);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(635, 456);
            this.panel2.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.gdGoods, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblTitle, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.48544F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 89.51456F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(635, 456);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // gdGoods
            // 
            this.gdGoods.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gdGoods.Location = new System.Drawing.Point(3, 50);
            this.gdGoods.MainView = this.gvGoods;
            this.gdGoods.Name = "gdGoods";
            this.gdGoods.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.reposSelect});
            this.gdGoods.Size = new System.Drawing.Size(629, 403);
            this.gdGoods.TabIndex = 24;
            this.gdGoods.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvGoods});
            this.gdGoods.ProcessGridKey += new System.Windows.Forms.KeyEventHandler(this.gdGoods_ProcessGridKey);
            this.gdGoods.EditorKeyDown += new System.Windows.Forms.KeyEventHandler(this.gdGoods_EditorKeyDown);
            this.gdGoods.EditorKeyPress += new System.Windows.Forms.KeyPressEventHandler(this.gdGoods_EditorKeyPress);
            // 
            // gvGoods
            // 
            this.gvGoods.ColumnPanelRowHeight = 50;
            this.gvGoods.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridSelect,
            this.gdGodsName,
            this.gridMin,
            this.gridMax,
            this.gridColumn3});
            this.gvGoods.GridControl = this.gdGoods;
            this.gvGoods.Name = "gvGoods";
            this.gvGoods.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.gvGoods.OptionsSelection.EnableAppearanceHideSelection = false;
            this.gvGoods.OptionsView.ShowAutoFilterRow = true;
            this.gvGoods.OptionsView.ShowGroupPanel = false;
            this.gvGoods.OptionsView.ShowIndicator = false;
            this.gvGoods.RowHeight = 50;
            this.gvGoods.RowCellStyle += new DevExpress.XtraGrid.Views.Grid.RowCellStyleEventHandler(this.gvGoods_RowCellStyle);
            this.gvGoods.ShowingEditor += new System.ComponentModel.CancelEventHandler(this.gvGoods_ShowingEditor);
            this.gvGoods.HiddenEditor += new System.EventHandler(this.gvGoods_HiddenEditor);
            this.gvGoods.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvGoods_FocusedRowChanged);
            this.gvGoods.FocusedColumnChanged += new DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventHandler(this.gvGoods_FocusedColumnChanged);
            this.gvGoods.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gvGoods_CellValueChanged);
            this.gvGoods.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.gvGoods_CustomColumnDisplayText);
            this.gvGoods.KeyUp += new System.Windows.Forms.KeyEventHandler(this.gvGoods_KeyUp);
            // 
            // gridSelect
            // 
            this.gridSelect.AppearanceCell.Font = new System.Drawing.Font("맑은 고딕", 17F);
            this.gridSelect.AppearanceCell.Options.UseFont = true;
            this.gridSelect.AppearanceCell.Options.UseTextOptions = true;
            this.gridSelect.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridSelect.AppearanceHeader.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.gridSelect.AppearanceHeader.Options.UseFont = true;
            this.gridSelect.AppearanceHeader.Options.UseTextOptions = true;
            this.gridSelect.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridSelect.Caption = "선택";
            this.gridSelect.ColumnEdit = this.reposSelect;
            this.gridSelect.FieldName = "Select";
            this.gridSelect.Name = "gridSelect";
            this.gridSelect.OptionsColumn.AllowEdit = false;
            this.gridSelect.Visible = true;
            this.gridSelect.VisibleIndex = 0;
            this.gridSelect.Width = 49;
            // 
            // reposSelect
            // 
            this.reposSelect.AutoHeight = false;
            this.reposSelect.Name = "reposSelect";
            this.reposSelect.NullStyle = DevExpress.XtraEditors.Controls.StyleIndeterminate.Unchecked;
            this.reposSelect.ValueChecked = "Y";
            this.reposSelect.ValueUnchecked = "N";
            // 
            // gdGodsName
            // 
            this.gdGodsName.AppearanceCell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.gdGodsName.AppearanceCell.Font = new System.Drawing.Font("맑은 고딕", 17F);
            this.gdGodsName.AppearanceCell.Options.UseBackColor = true;
            this.gdGodsName.AppearanceCell.Options.UseFont = true;
            this.gdGodsName.AppearanceCell.Options.UseTextOptions = true;
            this.gdGodsName.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gdGodsName.AppearanceHeader.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.gdGodsName.AppearanceHeader.Options.UseFont = true;
            this.gdGodsName.AppearanceHeader.Options.UseTextOptions = true;
            this.gdGodsName.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gdGodsName.Caption = "no";
            this.gdGodsName.FieldName = "SEQ";
            this.gdGodsName.Name = "gdGodsName";
            this.gdGodsName.OptionsColumn.AllowEdit = false;
            this.gdGodsName.OptionsColumn.ReadOnly = true;
            this.gdGodsName.Visible = true;
            this.gdGodsName.VisibleIndex = 1;
            this.gdGodsName.Width = 92;
            // 
            // gridMin
            // 
            this.gridMin.AppearanceCell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.gridMin.AppearanceCell.Font = new System.Drawing.Font("맑은 고딕", 17F);
            this.gridMin.AppearanceCell.Options.UseBackColor = true;
            this.gridMin.AppearanceCell.Options.UseFont = true;
            this.gridMin.AppearanceCell.Options.UseTextOptions = true;
            this.gridMin.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridMin.AppearanceHeader.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.gridMin.AppearanceHeader.Options.UseFont = true;
            this.gridMin.AppearanceHeader.Options.UseTextOptions = true;
            this.gridMin.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridMin.Caption = "최소";
            this.gridMin.DisplayFormat.FormatString = "#.####";
            this.gridMin.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridMin.FieldName = "CUT_LOWER";
            this.gridMin.Name = "gridMin";
            this.gridMin.OptionsColumn.AllowEdit = false;
            this.gridMin.OptionsColumn.ReadOnly = true;
            this.gridMin.Visible = true;
            this.gridMin.VisibleIndex = 2;
            this.gridMin.Width = 120;
            // 
            // gridMax
            // 
            this.gridMax.AppearanceCell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.gridMax.AppearanceCell.Font = new System.Drawing.Font("맑은 고딕", 17F);
            this.gridMax.AppearanceCell.Options.UseBackColor = true;
            this.gridMax.AppearanceCell.Options.UseFont = true;
            this.gridMax.AppearanceCell.Options.UseTextOptions = true;
            this.gridMax.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridMax.AppearanceHeader.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.gridMax.AppearanceHeader.Options.UseFont = true;
            this.gridMax.AppearanceHeader.Options.UseTextOptions = true;
            this.gridMax.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridMax.Caption = "최대";
            this.gridMax.DisplayFormat.FormatString = "#.####";
            this.gridMax.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.gridMax.FieldName = "CUT_UPPER";
            this.gridMax.Name = "gridMax";
            this.gridMax.OptionsColumn.AllowEdit = false;
            this.gridMax.OptionsColumn.ReadOnly = true;
            this.gridMax.Visible = true;
            this.gridMax.VisibleIndex = 3;
            this.gridMax.Width = 120;
            // 
            // gridColumn3
            // 
            this.gridColumn3.AppearanceCell.Font = new System.Drawing.Font("맑은 고딕", 17F);
            this.gridColumn3.AppearanceCell.Options.UseFont = true;
            this.gridColumn3.AppearanceHeader.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.gridColumn3.AppearanceHeader.Options.UseFont = true;
            this.gridColumn3.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumn3.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn3.Caption = "결과";
            this.gridColumn3.FieldName = "Result";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 4;
            this.gridColumn3.Width = 246;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.Location = new System.Drawing.Point(3, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(453, 40);
            this.lblTitle.TabIndex = 2;
            // 
            // timer1
            // 
            this.timer1.Interval = 150;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // popSelectInput
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(635, 511);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "popSelectInput";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "선택 입력";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.popSelectInput_FormClosing);
            this.Load += new System.EventHandler(this.popManualInput_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gdGoods)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGoods)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.reposSelect)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private DevExpress.XtraGrid.GridControl gdGoods;
        private DevExpress.XtraGrid.Views.Grid.GridView gvGoods;
        private DevExpress.XtraGrid.Columns.GridColumn gdGodsName;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Timer timer1;
        private DevExpress.XtraGrid.Columns.GridColumn gridSelect;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit reposSelect;
        private DevExpress.XtraGrid.Columns.GridColumn gridMin;
        private DevExpress.XtraGrid.Columns.GridColumn gridMax;
    }
}