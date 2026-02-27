namespace Customer.SPC.Setting
{
    partial class SPC001030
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SPC001030));
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.chkUseYN = new System.Windows.Forms.CheckBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtRoleName = new System.Windows.Forms.TextBox();
            this.txtRoleID = new System.Windows.Forms.TextBox();
            this.lblRoleName = new System.Windows.Forms.Label();
            this.lblRoleID = new System.Windows.Forms.Label();
            this.treeRole = new System.Windows.Forms.TreeView();
            this.imageRole = new System.Windows.Forms.ImageList(this.components);
            this.pnlLeftTop = new System.Windows.Forms.Panel();
            this.lblRoleTitle = new System.Windows.Forms.Label();
            this.gridRoleMenu = new DevExpress.XtraGrid.GridControl();
            this.viewRoleMenu = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.pnlLeft.SuspendLayout();
            this.pnlLeftTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRoleMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewRoleMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Controls.Add(this.chkUseYN);
            this.pnlLeft.Controls.Add(this.btnDelete);
            this.pnlLeft.Controls.Add(this.btnSave);
            this.pnlLeft.Controls.Add(this.txtRoleName);
            this.pnlLeft.Controls.Add(this.txtRoleID);
            this.pnlLeft.Controls.Add(this.lblRoleName);
            this.pnlLeft.Controls.Add(this.lblRoleID);
            this.pnlLeft.Controls.Add(this.treeRole);
            this.pnlLeft.Controls.Add(this.pnlLeftTop);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 3);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(180, 481);
            this.pnlLeft.TabIndex = 3;
            // 
            // chkUseYN
            // 
            this.chkUseYN.AutoSize = true;
            this.chkUseYN.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkUseYN.Checked = true;
            this.chkUseYN.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUseYN.Location = new System.Drawing.Point(14, 382);
            this.chkUseYN.Name = "chkUseYN";
            this.chkUseYN.Size = new System.Drawing.Size(76, 16);
            this.chkUseYN.TabIndex = 9;
            this.chkUseYN.Text = "사용 여부";
            this.chkUseYN.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(89, 429);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 29);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "삭제";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(12, 429);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 29);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "저장";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtRoleName
            // 
            this.txtRoleName.Location = new System.Drawing.Point(12, 349);
            this.txtRoleName.Name = "txtRoleName";
            this.txtRoleName.Size = new System.Drawing.Size(152, 21);
            this.txtRoleName.TabIndex = 6;
            // 
            // txtRoleID
            // 
            this.txtRoleID.Location = new System.Drawing.Point(13, 305);
            this.txtRoleID.Name = "txtRoleID";
            this.txtRoleID.Size = new System.Drawing.Size(152, 21);
            this.txtRoleID.TabIndex = 5;
            // 
            // lblRoleName
            // 
            this.lblRoleName.AutoSize = true;
            this.lblRoleName.Location = new System.Drawing.Point(12, 334);
            this.lblRoleName.Name = "lblRoleName";
            this.lblRoleName.Size = new System.Drawing.Size(57, 12);
            this.lblRoleName.TabIndex = 4;
            this.lblRoleName.Text = "역할 이름";
            // 
            // lblRoleID
            // 
            this.lblRoleID.AutoSize = true;
            this.lblRoleID.Location = new System.Drawing.Point(11, 290);
            this.lblRoleID.Name = "lblRoleID";
            this.lblRoleID.Size = new System.Drawing.Size(44, 12);
            this.lblRoleID.TabIndex = 3;
            this.lblRoleID.Text = "역할 ID";
            // 
            // treeRole
            // 
            this.treeRole.ImageIndex = 0;
            this.treeRole.ImageList = this.imageRole;
            this.treeRole.Location = new System.Drawing.Point(13, 34);
            this.treeRole.Name = "treeRole";
            this.treeRole.SelectedImageIndex = 0;
            this.treeRole.Size = new System.Drawing.Size(153, 245);
            this.treeRole.TabIndex = 2;
            this.treeRole.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeRole_AfterSelect);
            // 
            // imageRole
            // 
            this.imageRole.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageRole.ImageStream")));
            this.imageRole.TransparentColor = System.Drawing.Color.Transparent;
            this.imageRole.Images.SetKeyName(0, "FolderIcon.png");
            this.imageRole.Images.SetKeyName(1, "FolderIcon_gray.png");
            // 
            // pnlLeftTop
            // 
            this.pnlLeftTop.Controls.Add(this.lblRoleTitle);
            this.pnlLeftTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLeftTop.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftTop.Name = "pnlLeftTop";
            this.pnlLeftTop.Size = new System.Drawing.Size(180, 34);
            this.pnlLeftTop.TabIndex = 1;
            // 
            // lblRoleTitle
            // 
            this.lblRoleTitle.AutoSize = true;
            this.lblRoleTitle.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRoleTitle.Location = new System.Drawing.Point(44, 14);
            this.lblRoleTitle.Name = "lblRoleTitle";
            this.lblRoleTitle.Size = new System.Drawing.Size(86, 12);
            this.lblRoleTitle.TabIndex = 0;
            this.lblRoleTitle.Text = "[ 역할 관리 ]";
            // 
            // gridRoleMenu
            // 
            this.gridRoleMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRoleMenu.Location = new System.Drawing.Point(180, 3);
            this.gridRoleMenu.MainView = this.viewRoleMenu;
            this.gridRoleMenu.Name = "gridRoleMenu";
            this.gridRoleMenu.Size = new System.Drawing.Size(556, 481);
            this.gridRoleMenu.TabIndex = 4;
            this.gridRoleMenu.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewRoleMenu});
            // 
            // viewRoleMenu
            // 
            this.viewRoleMenu.GridControl = this.gridRoleMenu;
            this.viewRoleMenu.Name = "viewRoleMenu";
            // 
            // SPC001030
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(736, 487);
            this.Controls.Add(this.gridRoleMenu);
            this.Controls.Add(this.pnlLeft);
            this.Name = "SPC001030";
            this.Text = "SPC001030";
            this.Load += new System.EventHandler(this.SPC001030_Load);
            this.Controls.SetChildIndex(this.pnlLeft, 0);
            this.Controls.SetChildIndex(this.gridRoleMenu, 0);
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.pnlLeftTop.ResumeLayout(false);
            this.pnlLeftTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRoleMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewRoleMenu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtRoleName;
        private System.Windows.Forms.TextBox txtRoleID;
        private System.Windows.Forms.Label lblRoleName;
        private System.Windows.Forms.Label lblRoleID;
        private System.Windows.Forms.TreeView treeRole;
        private System.Windows.Forms.Panel pnlLeftTop;
        private System.Windows.Forms.Label lblRoleTitle;
        private System.Windows.Forms.ImageList imageRole;
        private DevExpress.XtraGrid.GridControl gridRoleMenu;
        private DevExpress.XtraGrid.Views.Grid.GridView viewRoleMenu;
        private System.Windows.Forms.CheckBox chkUseYN;


    }
}