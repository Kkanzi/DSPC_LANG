namespace Customer.SPC.Business
{
    partial class pop6m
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.gridRule = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnCauseUse = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.gridColumnCauseCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnCauseName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnStepUse = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnStepCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumnStepName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemRadioCause = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.pnlTop.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRule)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemRadioCause)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(993, 39);
            this.pnlTop.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.Location = new System.Drawing.Point(8, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(156, 19);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "이상조치 목록표";
            // 
            // pnlBottom
            // 
            this.pnlBottom.Controls.Add(this.btnCancel);
            this.pnlBottom.Controls.Add(this.btnClose);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 514);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(993, 37);
            this.pnlBottom.TabIndex = 2;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Location = new System.Drawing.Point(906, 6);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 25);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "취 소";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(825, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 25);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "저 장";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // gridRule
            // 
            this.gridRule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRule.Location = new System.Drawing.Point(0, 39);
            this.gridRule.MainView = this.gridView1;
            this.gridRule.Name = "gridRule";
            this.gridRule.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemCheckEdit1,
            this.repositoryItemRadioCause});
            this.gridRule.Size = new System.Drawing.Size(993, 475);
            this.gridRule.TabIndex = 3;
            this.gridRule.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumnCauseUse,
            this.gridColumnCauseCode,
            this.gridColumnCauseName,
            this.gridColumnStepUse,
            this.gridColumnStepCode,
            this.gridColumnStepName});
            this.gridView1.GridControl = this.gridRule;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsCustomization.AllowGroup = false;
            this.gridView1.OptionsCustomization.AllowQuickHideColumns = false;
            this.gridView1.OptionsCustomization.AllowSort = false;
            this.gridView1.OptionsView.AllowCellMerge = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.RowHeight = 25;
            this.gridView1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.gridView1_MouseMove);
            // 
            // gridColumn1
            // 
            this.gridColumn1.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn1.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumn1.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn1.Caption = "구분";
            this.gridColumn1.FieldName = "SIXM_NAME";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.OptionsColumn.AllowEdit = false;
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            this.gridColumn1.Width = 117;
            // 
            // gridColumnCauseUse
            // 
            this.gridColumnCauseUse.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumnCauseUse.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumnCauseUse.Caption = "사용여부";
            this.gridColumnCauseUse.ColumnEdit = this.repositoryItemCheckEdit1;
            this.gridColumnCauseUse.FieldName = "CAUSE_USE";
            this.gridColumnCauseUse.Name = "gridColumnCauseUse";
            this.gridColumnCauseUse.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.gridColumnCauseUse.Visible = true;
            this.gridColumnCauseUse.VisibleIndex = 1;
            this.gridColumnCauseUse.Width = 81;
            // 
            // repositoryItemCheckEdit1
            // 
            this.repositoryItemCheckEdit1.AutoHeight = false;
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            this.repositoryItemCheckEdit1.ValueChecked = "Y";
            this.repositoryItemCheckEdit1.ValueUnchecked = "N";
            // 
            // gridColumnCauseCode
            // 
            this.gridColumnCauseCode.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumnCauseCode.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumnCauseCode.Caption = " ";
            this.gridColumnCauseCode.FieldName = "CAUSE_CODE";
            this.gridColumnCauseCode.Name = "gridColumnCauseCode";
            this.gridColumnCauseCode.OptionsColumn.AllowEdit = false;
            this.gridColumnCauseCode.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.gridColumnCauseCode.Visible = true;
            this.gridColumnCauseCode.VisibleIndex = 2;
            this.gridColumnCauseCode.Width = 112;
            // 
            // gridColumnCauseName
            // 
            this.gridColumnCauseName.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumnCauseName.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumnCauseName.Caption = "원인";
            this.gridColumnCauseName.FieldName = "CAUSE_NAME";
            this.gridColumnCauseName.Name = "gridColumnCauseName";
            this.gridColumnCauseName.OptionsColumn.AllowEdit = false;
            this.gridColumnCauseName.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.gridColumnCauseName.Visible = true;
            this.gridColumnCauseName.VisibleIndex = 3;
            this.gridColumnCauseName.Width = 200;
            // 
            // gridColumnStepUse
            // 
            this.gridColumnStepUse.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumnStepUse.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumnStepUse.Caption = "사용여부";
            this.gridColumnStepUse.ColumnEdit = this.repositoryItemCheckEdit1;
            this.gridColumnStepUse.FieldName = "STEP_USE";
            this.gridColumnStepUse.Name = "gridColumnStepUse";
            this.gridColumnStepUse.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.gridColumnStepUse.Visible = true;
            this.gridColumnStepUse.VisibleIndex = 4;
            this.gridColumnStepUse.Width = 77;
            // 
            // gridColumnStepCode
            // 
            this.gridColumnStepCode.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumnStepCode.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumnStepCode.Caption = " ";
            this.gridColumnStepCode.FieldName = "STEP_CODE";
            this.gridColumnStepCode.Name = "gridColumnStepCode";
            this.gridColumnStepCode.OptionsColumn.AllowEdit = false;
            this.gridColumnStepCode.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.gridColumnStepCode.Visible = true;
            this.gridColumnStepCode.VisibleIndex = 5;
            this.gridColumnStepCode.Width = 110;
            // 
            // gridColumnStepName
            // 
            this.gridColumnStepName.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumnStepName.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumnStepName.Caption = "조치";
            this.gridColumnStepName.FieldName = "STEP_NAME";
            this.gridColumnStepName.Name = "gridColumnStepName";
            this.gridColumnStepName.OptionsColumn.AllowEdit = false;
            this.gridColumnStepName.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.gridColumnStepName.Visible = true;
            this.gridColumnStepName.VisibleIndex = 6;
            this.gridColumnStepName.Width = 278;
            // 
            // repositoryItemRadioCause
            // 
            this.repositoryItemRadioCause.AutoHeight = false;
            this.repositoryItemRadioCause.CheckStyle = DevExpress.XtraEditors.Controls.CheckStyles.Radio;
            this.repositoryItemRadioCause.Name = "repositoryItemRadioCause";
            this.repositoryItemRadioCause.NullStyle = DevExpress.XtraEditors.Controls.StyleIndeterminate.Inactive;
            this.repositoryItemRadioCause.RadioGroupIndex = 1;
            // 
            // pop6m
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(993, 551);
            this.ControlBox = false;
            this.Controls.Add(this.gridRule);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "pop6m";
            this.Text = " [ 이상조치 목록표 ]";
            this.Load += new System.EventHandler(this.popOutlierGuide_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridRule)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemRadioCause)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Button btnClose;
        private DevExpress.XtraGrid.GridControl gridRule;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnCauseUse;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnCauseCode;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnCauseName;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnStepUse;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnStepCode;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnStepName;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private System.Windows.Forms.Button btnCancel;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemRadioCause;
    }
}