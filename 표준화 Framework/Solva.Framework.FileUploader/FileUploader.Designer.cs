namespace Solva.Framework.FileUploader
{
    partial class FileUploader
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAddFile = new System.Windows.Forms.Button();
            this.txtFileVersion = new System.Windows.Forms.MaskedTextBox();
            this.lblFileVersion = new System.Windows.Forms.Label();
            this.btnDeleteFile = new System.Windows.Forms.Button();
            this.cboFiles = new System.Windows.Forms.ComboBox();
            this.lvFileList = new System.Windows.Forms.ListView();
            this.colNumber = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFileName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFileVersion = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colInsertDt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUpdateDt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // btnAddFile
            // 
            this.btnAddFile.Location = new System.Drawing.Point(17, 43);
            this.btnAddFile.Name = "btnAddFile";
            this.btnAddFile.Size = new System.Drawing.Size(88, 25);
            this.btnAddFile.TabIndex = 0;
            this.btnAddFile.Text = "파일 업로드";
            this.btnAddFile.UseVisualStyleBackColor = true;
            this.btnAddFile.Click += new System.EventHandler(this.btnAddFile_Click);
            // 
            // txtFileVersion
            // 
            this.txtFileVersion.Location = new System.Drawing.Point(121, 8);
            this.txtFileVersion.Mask = "00000000-00";
            this.txtFileVersion.Name = "txtFileVersion";
            this.txtFileVersion.Size = new System.Drawing.Size(80, 21);
            this.txtFileVersion.TabIndex = 1;
            // 
            // lblFileVersion
            // 
            this.lblFileVersion.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblFileVersion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFileVersion.Location = new System.Drawing.Point(17, 7);
            this.lblFileVersion.Name = "lblFileVersion";
            this.lblFileVersion.Size = new System.Drawing.Size(88, 25);
            this.lblFileVersion.TabIndex = 2;
            this.lblFileVersion.Text = "파일 버젼";
            this.lblFileVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnDeleteFile
            // 
            this.btnDeleteFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteFile.Location = new System.Drawing.Point(554, 45);
            this.btnDeleteFile.Name = "btnDeleteFile";
            this.btnDeleteFile.Size = new System.Drawing.Size(88, 23);
            this.btnDeleteFile.TabIndex = 3;
            this.btnDeleteFile.Text = "파일 삭제";
            this.btnDeleteFile.UseVisualStyleBackColor = true;
            this.btnDeleteFile.Click += new System.EventHandler(this.btnDeleteFile_Click);
            // 
            // cboFiles
            // 
            this.cboFiles.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboFiles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFiles.FormattingEnabled = true;
            this.cboFiles.Location = new System.Drawing.Point(266, 47);
            this.cboFiles.Name = "cboFiles";
            this.cboFiles.Size = new System.Drawing.Size(282, 20);
            this.cboFiles.TabIndex = 4;
            this.cboFiles.Visible = false;
            // 
            // lvFileList
            // 
            this.lvFileList.AllowDrop = true;
            this.lvFileList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colNumber,
            this.colFileName,
            this.colFileVersion,
            this.colInsertDt,
            this.colUpdateDt});
            this.lvFileList.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lvFileList.FullRowSelect = true;
            this.lvFileList.GridLines = true;
            this.lvFileList.HideSelection = false;
            this.lvFileList.Location = new System.Drawing.Point(0, 86);
            this.lvFileList.Name = "lvFileList";
            this.lvFileList.Size = new System.Drawing.Size(654, 303);
            this.lvFileList.TabIndex = 10;
            this.lvFileList.UseCompatibleStateImageBehavior = false;
            this.lvFileList.View = System.Windows.Forms.View.Details;
            this.lvFileList.DragDrop += new System.Windows.Forms.DragEventHandler(this.lvFileList_DragDrop);
            this.lvFileList.DragEnter += new System.Windows.Forms.DragEventHandler(this.lvFileList_DragEnter);
            this.lvFileList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lvFileList_KeyDown);
            // 
            // colNumber
            // 
            this.colNumber.Text = "번호";
            this.colNumber.Width = 40;
            // 
            // colFileName
            // 
            this.colFileName.Text = "파일명";
            this.colFileName.Width = 300;
            // 
            // colFileVersion
            // 
            this.colFileVersion.Text = "버젼";
            this.colFileVersion.Width = 90;
            // 
            // colInsertDt
            // 
            this.colInsertDt.Text = "입력일시";
            this.colInsertDt.Width = 110;
            // 
            // colUpdateDt
            // 
            this.colUpdateDt.Text = "수정일시";
            this.colUpdateDt.Width = 110;
            // 
            // FileUploader
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(654, 389);
            this.Controls.Add(this.lvFileList);
            this.Controls.Add(this.cboFiles);
            this.Controls.Add(this.btnDeleteFile);
            this.Controls.Add(this.lblFileVersion);
            this.Controls.Add(this.txtFileVersion);
            this.Controls.Add(this.btnAddFile);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FileUploader";
            this.Text = "파일 업로더";
            this.Load += new System.EventHandler(this.FileUploader_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAddFile;
        private System.Windows.Forms.MaskedTextBox txtFileVersion;
        private System.Windows.Forms.Label lblFileVersion;
        private System.Windows.Forms.Button btnDeleteFile;
        private System.Windows.Forms.ComboBox cboFiles;
        private System.Windows.Forms.ListView lvFileList;
        private System.Windows.Forms.ColumnHeader colNumber;
        private System.Windows.Forms.ColumnHeader colFileName;
        private System.Windows.Forms.ColumnHeader colFileVersion;
        private System.Windows.Forms.ColumnHeader colInsertDt;
        private System.Windows.Forms.ColumnHeader colUpdateDt;
    }
}

