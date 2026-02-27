namespace Customer.Framework.Data
{
    partial class popGoodSelect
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.gdGoods = new DevExpress.XtraGrid.GridControl();
            this.gvGoods = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gdGodsId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gdGodsName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gdGoods)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGoods)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.CadetBlue;
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(637, 55);
            this.panel1.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnClose.Location = new System.Drawing.Point(538, 8);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(87, 36);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "닫 기";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSearch.Location = new System.Drawing.Point(445, 8);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(87, 36);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "검 색";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(12, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 40);
            this.label1.TabIndex = 2;
            this.label1.Text = "품번 조회";
            // 
            // gdGoods
            // 
            this.gdGoods.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gdGoods.Location = new System.Drawing.Point(0, 55);
            this.gdGoods.MainView = this.gvGoods;
            this.gdGoods.Name = "gdGoods";
            this.gdGoods.Size = new System.Drawing.Size(637, 432);
            this.gdGoods.TabIndex = 23;
            this.gdGoods.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvGoods});
            this.gdGoods.DoubleClick += new System.EventHandler(this.gdGoods_DoubleClick);
            // 
            // gvGoods
            // 
            this.gvGoods.ColumnPanelRowHeight = 30;
            this.gvGoods.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn4,
            this.gridColumn3,
            this.gridColumn2,
            this.gridColumn1,
            this.gdGodsId,
            this.gdGodsName});
            this.gvGoods.GridControl = this.gdGoods;
            this.gvGoods.Name = "gvGoods";
            this.gvGoods.OptionsBehavior.Editable = false;
            this.gvGoods.OptionsBehavior.ReadOnly = true;
            this.gvGoods.OptionsView.ShowAutoFilterRow = true;
            this.gvGoods.OptionsView.ShowGroupPanel = false;
            this.gvGoods.OptionsView.ShowIndicator = false;
            this.gvGoods.RowHeight = 30;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "공장ID";
            this.gridColumn4.FieldName = "FACT_ID";
            this.gridColumn4.Name = "gridColumn4";
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "고객사ID";
            this.gridColumn3.FieldName = "CUSTOMER_ID";
            this.gridColumn3.Name = "gridColumn3";
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "품목그룹ID";
            this.gridColumn2.FieldName = "GODSGRP_ID";
            this.gridColumn2.Name = "gridColumn2";
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "공정ID";
            this.gridColumn1.FieldName = "PROC_ID";
            this.gridColumn1.Name = "gridColumn1";
            // 
            // gdGodsId
            // 
            this.gdGodsId.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gdGodsId.AppearanceCell.Options.UseFont = true;
            this.gdGodsId.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gdGodsId.AppearanceHeader.Options.UseFont = true;
            this.gdGodsId.AppearanceHeader.Options.UseTextOptions = true;
            this.gdGodsId.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gdGodsId.Caption = "품번";
            this.gdGodsId.FieldName = "GODS_ID";
            this.gdGodsId.Name = "gdGodsId";
            this.gdGodsId.Visible = true;
            this.gdGodsId.VisibleIndex = 0;
            this.gdGodsId.Width = 150;
            // 
            // gdGodsName
            // 
            this.gdGodsName.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gdGodsName.AppearanceCell.Options.UseFont = true;
            this.gdGodsName.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gdGodsName.AppearanceHeader.Options.UseFont = true;
            this.gdGodsName.AppearanceHeader.Options.UseTextOptions = true;
            this.gdGodsName.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gdGodsName.Caption = "품명";
            this.gdGodsName.FieldName = "GODS_NAME";
            this.gdGodsName.Name = "gdGodsName";
            this.gdGodsName.Visible = true;
            this.gdGodsName.VisibleIndex = 1;
            this.gdGodsName.Width = 485;
            // 
            // popGoodSelect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(637, 487);
            this.Controls.Add(this.gdGoods);
            this.Controls.Add(this.panel1);
            this.Name = "popGoodSelect";
            this.Text = "품번 조회";
            this.Load += new System.EventHandler(this.popGoodSelect_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gdGoods)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGoods)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSearch;
        private DevExpress.XtraGrid.GridControl gdGoods;
        private DevExpress.XtraGrid.Views.Grid.GridView gvGoods;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gdGodsId;
        private DevExpress.XtraGrid.Columns.GridColumn gdGodsName;
    }
}