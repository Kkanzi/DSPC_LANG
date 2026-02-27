namespace Customer.SPC.Setting
{
    partial class SPC001010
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SPC001010));
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtCodeName = new System.Windows.Forms.TextBox();
            this.txtCodeID = new System.Windows.Forms.TextBox();
            this.lblCodeName = new System.Windows.Forms.Label();
            this.lblCodeID = new System.Windows.Forms.Label();
            this.treeCodeGroup = new System.Windows.Forms.TreeView();
            this.imageCommonCode = new System.Windows.Forms.ImageList(this.components);
            this.pnlLeftTop = new System.Windows.Forms.Panel();
            this.lblCodeGroupTitle = new System.Windows.Forms.Label();
            this.gridCommonCode = new DevExpress.XtraGrid.GridControl();
            this.viewCommonCode = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.pnlLeft.SuspendLayout();
            this.pnlLeftTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCommonCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewCommonCode)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Controls.Add(this.btnDelete);
            this.pnlLeft.Controls.Add(this.btnSave);
            this.pnlLeft.Controls.Add(this.txtCodeName);
            this.pnlLeft.Controls.Add(this.txtCodeID);
            this.pnlLeft.Controls.Add(this.lblCodeName);
            this.pnlLeft.Controls.Add(this.lblCodeID);
            this.pnlLeft.Controls.Add(this.treeCodeGroup);
            this.pnlLeft.Controls.Add(this.pnlLeftTop);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 3);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(318, 538);
            this.pnlLeft.TabIndex = 2;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(89, 394);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 29);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "삭제";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(12, 394);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 29);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "저장";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtCodeName
            // 
            this.txtCodeName.Location = new System.Drawing.Point(12, 349);
            this.txtCodeName.Name = "txtCodeName";
            this.txtCodeName.Size = new System.Drawing.Size(288, 21);
            this.txtCodeName.TabIndex = 6;
            // 
            // txtCodeID
            // 
            this.txtCodeID.Location = new System.Drawing.Point(13, 305);
            this.txtCodeID.Name = "txtCodeID";
            this.txtCodeID.Size = new System.Drawing.Size(287, 21);
            this.txtCodeID.TabIndex = 5;
            // 
            // lblCodeName
            // 
            this.lblCodeName.AutoSize = true;
            this.lblCodeName.Location = new System.Drawing.Point(12, 334);
            this.lblCodeName.Name = "lblCodeName";
            this.lblCodeName.Size = new System.Drawing.Size(57, 12);
            this.lblCodeName.TabIndex = 4;
            this.lblCodeName.Text = "코드 이름";
            // 
            // lblCodeID
            // 
            this.lblCodeID.AutoSize = true;
            this.lblCodeID.Location = new System.Drawing.Point(11, 290);
            this.lblCodeID.Name = "lblCodeID";
            this.lblCodeID.Size = new System.Drawing.Size(44, 12);
            this.lblCodeID.TabIndex = 3;
            this.lblCodeID.Text = "코드 ID";
            // 
            // treeCodeGroup
            // 
            this.treeCodeGroup.ImageIndex = 0;
            this.treeCodeGroup.ImageList = this.imageCommonCode;
            this.treeCodeGroup.Location = new System.Drawing.Point(13, 34);
            this.treeCodeGroup.Name = "treeCodeGroup";
            this.treeCodeGroup.SelectedImageIndex = 0;
            this.treeCodeGroup.Size = new System.Drawing.Size(287, 245);
            this.treeCodeGroup.TabIndex = 2;
            this.treeCodeGroup.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeCodeGroup_AfterSelect);
            // 
            // imageCommonCode
            // 
            this.imageCommonCode.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageCommonCode.ImageStream")));
            this.imageCommonCode.TransparentColor = System.Drawing.Color.Transparent;
            this.imageCommonCode.Images.SetKeyName(0, "FolderIcon.png");
            // 
            // pnlLeftTop
            // 
            this.pnlLeftTop.Controls.Add(this.lblCodeGroupTitle);
            this.pnlLeftTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLeftTop.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftTop.Name = "pnlLeftTop";
            this.pnlLeftTop.Size = new System.Drawing.Size(318, 34);
            this.pnlLeftTop.TabIndex = 1;
            // 
            // lblCodeGroupTitle
            // 
            this.lblCodeGroupTitle.AutoSize = true;
            this.lblCodeGroupTitle.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblCodeGroupTitle.Location = new System.Drawing.Point(19, 14);
            this.lblCodeGroupTitle.Name = "lblCodeGroupTitle";
            this.lblCodeGroupTitle.Size = new System.Drawing.Size(138, 12);
            this.lblCodeGroupTitle.TabIndex = 0;
            this.lblCodeGroupTitle.Text = "[ 공통코드 카테고리 ]";
            // 
            // gridCommonCode
            // 
            this.gridCommonCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCommonCode.Location = new System.Drawing.Point(318, 3);
            this.gridCommonCode.MainView = this.viewCommonCode;
            this.gridCommonCode.Name = "gridCommonCode";
            this.gridCommonCode.Size = new System.Drawing.Size(592, 538);
            this.gridCommonCode.TabIndex = 3;
            this.gridCommonCode.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewCommonCode});
            // 
            // viewCommonCode
            // 
            this.viewCommonCode.GridControl = this.gridCommonCode;
            this.viewCommonCode.Name = "viewCommonCode";
            // 
            // SPC001010
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(910, 544);
            this.Controls.Add(this.gridCommonCode);
            this.Controls.Add(this.pnlLeft);
            this.Name = "SPC001010";
            this.Text = "SPC001010";
            this.Load += new System.EventHandler(this.SPC001010_Load);
            this.Controls.SetChildIndex(this.pnlLeft, 0);
            this.Controls.SetChildIndex(this.gridCommonCode, 0);
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.pnlLeftTop.ResumeLayout(false);
            this.pnlLeftTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCommonCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewCommonCode)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.TreeView treeCodeGroup;
        private System.Windows.Forms.Panel pnlLeftTop;
        private System.Windows.Forms.Label lblCodeGroupTitle;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtCodeName;
        private System.Windows.Forms.TextBox txtCodeID;
        private System.Windows.Forms.Label lblCodeName;
        private System.Windows.Forms.Label lblCodeID;
        private DevExpress.XtraGrid.GridControl gridCommonCode;
        private DevExpress.XtraGrid.Views.Grid.GridView viewCommonCode;
        private System.Windows.Forms.ImageList imageCommonCode;

    }
}