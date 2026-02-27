namespace Customer.Server.UploadBasicInfo
{
    partial class frmMain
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
            this.pnlHead = new System.Windows.Forms.Panel();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblStartTime = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnAction = new System.Windows.Forms.Button();
            this.bWorker = new System.ComponentModel.BackgroundWorker();
            this.chkClearSent = new System.Windows.Forms.CheckBox();
            this.chkCrud = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lstMessages = new System.Windows.Forms.ListBox();
            this.pnlHead.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHead
            // 
            this.pnlHead.BackColor = System.Drawing.Color.White;
            this.pnlHead.Controls.Add(this.lblVersion);
            this.pnlHead.Controls.Add(this.lblStartTime);
            this.pnlHead.Controls.Add(this.lblTitle);
            this.pnlHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHead.Location = new System.Drawing.Point(0, 0);
            this.pnlHead.Name = "pnlHead";
            this.pnlHead.Size = new System.Drawing.Size(621, 54);
            this.pnlHead.TabIndex = 0;
            // 
            // lblVersion
            // 
            this.lblVersion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVersion.AutoSize = true;
            this.lblVersion.Location = new System.Drawing.Point(389, 13);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(115, 12);
            this.lblVersion.TabIndex = 2;
            this.lblVersion.Text = "프로그램 버젼 : 1.00";
            // 
            // lblStartTime
            // 
            this.lblStartTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStartTime.AutoSize = true;
            this.lblStartTime.Location = new System.Drawing.Point(389, 31);
            this.lblStartTime.Name = "lblStartTime";
            this.lblStartTime.Size = new System.Drawing.Size(135, 12);
            this.lblStartTime.TabIndex = 1;
            this.lblStartTime.Text = "프로그램 시작시간 : {0}";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("굴림", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.Location = new System.Drawing.Point(10, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(258, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "기준정보 업로드";
            // 
            // btnAction
            // 
            this.btnAction.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAction.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAction.Location = new System.Drawing.Point(496, 9);
            this.btnAction.Name = "btnAction";
            this.btnAction.Size = new System.Drawing.Size(113, 24);
            this.btnAction.TabIndex = 3;
            this.btnAction.Text = "처리";
            this.btnAction.UseVisualStyleBackColor = true;
            this.btnAction.Click += new System.EventHandler(this.btnAction_Click);
            // 
            // chkClearSent
            // 
            this.chkClearSent.AutoSize = true;
            this.chkClearSent.Location = new System.Drawing.Point(17, 16);
            this.chkClearSent.Name = "chkClearSent";
            this.chkClearSent.Size = new System.Drawing.Size(116, 16);
            this.chkClearSent.TabIndex = 4;
            this.chkClearSent.Text = "전체 다시 보내기";
            this.chkClearSent.UseVisualStyleBackColor = true;
            // 
            // chkCrud
            // 
            this.chkCrud.AutoSize = true;
            this.chkCrud.Location = new System.Drawing.Point(147, 16);
            this.chkCrud.Name = "chkCrud";
            this.chkCrud.Size = new System.Drawing.Size(122, 16);
            this.chkCrud.TabIndex = 5;
            this.chkCrud.Text = "추가(체크 해제시)";
            this.chkCrud.UseVisualStyleBackColor = true;
            this.chkCrud.CheckedChanged += new System.EventHandler(this.chkCrud_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.chkClearSent);
            this.panel1.Controls.Add(this.chkCrud);
            this.panel1.Controls.Add(this.btnAction);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 54);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(621, 43);
            this.panel1.TabIndex = 6;
            // 
            // progressBar
            // 
            this.progressBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.progressBar.Location = new System.Drawing.Point(0, 97);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(621, 10);
            this.progressBar.TabIndex = 7;
            // 
            // lstMessages
            // 
            this.lstMessages.BackColor = System.Drawing.Color.Black;
            this.lstMessages.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstMessages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstMessages.ForeColor = System.Drawing.Color.White;
            this.lstMessages.FormattingEnabled = true;
            this.lstMessages.HorizontalScrollbar = true;
            this.lstMessages.ItemHeight = 12;
            this.lstMessages.Location = new System.Drawing.Point(0, 107);
            this.lstMessages.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.lstMessages.Name = "lstMessages";
            this.lstMessages.ScrollAlwaysVisible = true;
            this.lstMessages.Size = new System.Drawing.Size(621, 515);
            this.lstMessages.TabIndex = 90;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(621, 622);
            this.Controls.Add(this.lstMessages);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlHead);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmMain";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmServer_FormClosed);
            this.Load += new System.EventHandler(this.frmServer_Load);
            this.pnlHead.ResumeLayout(false);
            this.pnlHead.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHead;
        private System.Windows.Forms.Label lblStartTime;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Button btnAction;
        private System.ComponentModel.BackgroundWorker bWorker;
        private System.Windows.Forms.CheckBox chkClearSent;
        private System.Windows.Forms.CheckBox chkCrud;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.ListBox lstMessages;
    }
}

