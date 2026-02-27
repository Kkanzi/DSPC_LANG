namespace Customer.Framework.Data
{
    partial class popUserSelect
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
            this.button1 = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.gdUser = new DevExpress.XtraGrid.GridControl();
            this.gvUser = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gdUserId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gdUserName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gdUser)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvUser)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.CadetBlue;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(637, 55);
            this.panel1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button1.Location = new System.Drawing.Point(538, 8);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(87, 36);
            this.button1.TabIndex = 4;
            this.button1.Text = "닫 기";
            this.button1.UseVisualStyleBackColor = true;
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
            this.label1.Size = new System.Drawing.Size(164, 40);
            this.label1.TabIndex = 2;
            this.label1.Text = "사용자 조회";
            // 
            // gdUser
            // 
            this.gdUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gdUser.Location = new System.Drawing.Point(0, 55);
            this.gdUser.MainView = this.gvUser;
            this.gdUser.Name = "gdUser";
            this.gdUser.Size = new System.Drawing.Size(637, 432);
            this.gdUser.TabIndex = 23;
            this.gdUser.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvUser});
            this.gdUser.DoubleClick += new System.EventHandler(this.gdUser_DoubleClick);
            // 
            // gvUser
            // 
            this.gvUser.ColumnPanelRowHeight = 30;
            this.gvUser.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gdUserId,
            this.gdUserName});
            this.gvUser.GridControl = this.gdUser;
            this.gvUser.Name = "gvUser";
            this.gvUser.OptionsBehavior.Editable = false;
            this.gvUser.OptionsBehavior.ReadOnly = true;
            this.gvUser.OptionsView.ShowAutoFilterRow = true;
            this.gvUser.OptionsView.ShowGroupPanel = false;
            this.gvUser.OptionsView.ShowIndicator = false;
            this.gvUser.RowHeight = 30;
            // 
            // gdUserId
            // 
            this.gdUserId.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gdUserId.AppearanceCell.Options.UseFont = true;
            this.gdUserId.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gdUserId.AppearanceHeader.Options.UseFont = true;
            this.gdUserId.AppearanceHeader.Options.UseTextOptions = true;
            this.gdUserId.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gdUserId.Caption = "아이디";
            this.gdUserId.FieldName = "USER_ID";
            this.gdUserId.Name = "gdUserId";
            this.gdUserId.Visible = true;
            this.gdUserId.VisibleIndex = 0;
            this.gdUserId.Width = 150;
            // 
            // gdUserName
            // 
            this.gdUserName.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gdUserName.AppearanceCell.Options.UseFont = true;
            this.gdUserName.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gdUserName.AppearanceHeader.Options.UseFont = true;
            this.gdUserName.AppearanceHeader.Options.UseTextOptions = true;
            this.gdUserName.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gdUserName.Caption = "이름";
            this.gdUserName.FieldName = "USER_NAME";
            this.gdUserName.Name = "gdUserName";
            this.gdUserName.Visible = true;
            this.gdUserName.VisibleIndex = 1;
            this.gdUserName.Width = 485;
            // 
            // popUserSelect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(637, 487);
            this.Controls.Add(this.gdUser);
            this.Controls.Add(this.panel1);
            this.Name = "popUserSelect";
            this.Text = "사용자 조회";
            this.Load += new System.EventHandler(this.popGoodSelect_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gdUser)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvUser)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnSearch;
        private DevExpress.XtraGrid.GridControl gdUser;
        private DevExpress.XtraGrid.Views.Grid.GridView gvUser;
        private DevExpress.XtraGrid.Columns.GridColumn gdUserId;
        private DevExpress.XtraGrid.Columns.GridColumn gdUserName;
    }
}