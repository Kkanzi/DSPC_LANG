namespace Customer.SPC.Setting
{
    partial class SPC002020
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SPC002020));
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.chkUseYN = new System.Windows.Forms.CheckBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtProdGroupName = new System.Windows.Forms.TextBox();
            this.txtProdGroupID = new System.Windows.Forms.TextBox();
            this.lblProdGroupName = new System.Windows.Forms.Label();
            this.lblProdGroupID = new System.Windows.Forms.Label();
            this.treeProdGroup = new System.Windows.Forms.TreeView();
            this.imageProdGroup = new System.Windows.Forms.ImageList(this.components);
            this.pnlLeftTop = new System.Windows.Forms.Panel();
            this.lblProdGroupTitle = new System.Windows.Forms.Label();
            this.gridProcList = new DevExpress.XtraGrid.GridControl();
            this.viewProcList = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.pnlLeft.SuspendLayout();
            this.pnlLeftTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridProcList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewProcList)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Controls.Add(this.chkUseYN);
            this.pnlLeft.Controls.Add(this.btnDelete);
            this.pnlLeft.Controls.Add(this.btnSave);
            this.pnlLeft.Controls.Add(this.txtProdGroupName);
            this.pnlLeft.Controls.Add(this.txtProdGroupID);
            this.pnlLeft.Controls.Add(this.lblProdGroupName);
            this.pnlLeft.Controls.Add(this.lblProdGroupID);
            this.pnlLeft.Controls.Add(this.treeProdGroup);
            this.pnlLeft.Controls.Add(this.pnlLeftTop);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 3);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(184, 474);
            this.pnlLeft.TabIndex = 4;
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
            // txtProdGroupName
            // 
            this.txtProdGroupName.Location = new System.Drawing.Point(12, 349);
            this.txtProdGroupName.Name = "txtProdGroupName";
            this.txtProdGroupName.Size = new System.Drawing.Size(152, 21);
            this.txtProdGroupName.TabIndex = 6;
            // 
            // txtProdGroupID
            // 
            this.txtProdGroupID.Location = new System.Drawing.Point(13, 305);
            this.txtProdGroupID.Name = "txtProdGroupID";
            this.txtProdGroupID.Size = new System.Drawing.Size(152, 21);
            this.txtProdGroupID.TabIndex = 5;
            // 
            // lblProdGroupName
            // 
            this.lblProdGroupName.AutoSize = true;
            this.lblProdGroupName.Location = new System.Drawing.Point(12, 334);
            this.lblProdGroupName.Name = "lblProdGroupName";
            this.lblProdGroupName.Size = new System.Drawing.Size(69, 12);
            this.lblProdGroupName.TabIndex = 4;
            this.lblProdGroupName.Text = "품번군 이름";
            // 
            // lblProdGroupID
            // 
            this.lblProdGroupID.AutoSize = true;
            this.lblProdGroupID.Location = new System.Drawing.Point(11, 290);
            this.lblProdGroupID.Name = "lblProdGroupID";
            this.lblProdGroupID.Size = new System.Drawing.Size(56, 12);
            this.lblProdGroupID.TabIndex = 3;
            this.lblProdGroupID.Text = "품번군 ID";
            // 
            // treeProdGroup
            // 
            this.treeProdGroup.ImageIndex = 0;
            this.treeProdGroup.ImageList = this.imageProdGroup;
            this.treeProdGroup.Location = new System.Drawing.Point(13, 34);
            this.treeProdGroup.Name = "treeProdGroup";
            this.treeProdGroup.SelectedImageIndex = 0;
            this.treeProdGroup.Size = new System.Drawing.Size(153, 245);
            this.treeProdGroup.TabIndex = 2;
            this.treeProdGroup.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeProdGroup_AfterSelect);
            // 
            // imageProdGroup
            // 
            this.imageProdGroup.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageProdGroup.ImageStream")));
            this.imageProdGroup.TransparentColor = System.Drawing.Color.Transparent;
            this.imageProdGroup.Images.SetKeyName(0, "FolderIcon.png");
            this.imageProdGroup.Images.SetKeyName(1, "FolderIcon_gray.png");
            // 
            // pnlLeftTop
            // 
            this.pnlLeftTop.Controls.Add(this.lblProdGroupTitle);
            this.pnlLeftTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLeftTop.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftTop.Name = "pnlLeftTop";
            this.pnlLeftTop.Size = new System.Drawing.Size(184, 34);
            this.pnlLeftTop.TabIndex = 1;
            // 
            // lblProdGroupTitle
            // 
            this.lblProdGroupTitle.AutoSize = true;
            this.lblProdGroupTitle.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblProdGroupTitle.Location = new System.Drawing.Point(39, 14);
            this.lblProdGroupTitle.Name = "lblProdGroupTitle";
            this.lblProdGroupTitle.Size = new System.Drawing.Size(99, 12);
            this.lblProdGroupTitle.TabIndex = 0;
            this.lblProdGroupTitle.Text = "[ 품번군 관리 ]";
            // 
            // gridProcList
            // 
            this.gridProcList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridProcList.Location = new System.Drawing.Point(184, 3);
            this.gridProcList.MainView = this.viewProcList;
            this.gridProcList.Name = "gridProcList";
            this.gridProcList.Size = new System.Drawing.Size(601, 474);
            this.gridProcList.TabIndex = 5;
            this.gridProcList.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewProcList});
            // 
            // viewProcList
            // 
            this.viewProcList.GridControl = this.gridProcList;
            this.viewProcList.Name = "viewProcList";
            // 
            // SPC002020
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(785, 480);
            this.Controls.Add(this.gridProcList);
            this.Controls.Add(this.pnlLeft);
            this.Name = "SPC002020";
            this.Text = "SPC002020";
            this.Load += new System.EventHandler(this.SPC002020_Load);
            this.Controls.SetChildIndex(this.pnlLeft, 0);
            this.Controls.SetChildIndex(this.gridProcList, 0);
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.pnlLeftTop.ResumeLayout(false);
            this.pnlLeftTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridProcList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewProcList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.CheckBox chkUseYN;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtProdGroupName;
        private System.Windows.Forms.TextBox txtProdGroupID;
        private System.Windows.Forms.Label lblProdGroupName;
        private System.Windows.Forms.Label lblProdGroupID;
        private System.Windows.Forms.TreeView treeProdGroup;
        private System.Windows.Forms.Panel pnlLeftTop;
        private System.Windows.Forms.Label lblProdGroupTitle;
        private System.Windows.Forms.ImageList imageProdGroup;
        private DevExpress.XtraGrid.GridControl gridProcList;
        private DevExpress.XtraGrid.Views.Grid.GridView viewProcList;
    }
}