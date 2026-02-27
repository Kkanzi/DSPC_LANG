namespace Customer.Framework.Main
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.tabMdiManager = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(this.components);
            this.statusMainForm = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripProgressBar1 = new System.Windows.Forms.ToolStripProgressBar();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlArrow = new System.Windows.Forms.Panel();
            this.lblArrow = new System.Windows.Forms.Label();
            this.picBackGround = new System.Windows.Forms.PictureBox();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblInform = new DevExpress.XtraEditors.LabelControl();
            this.ucMenuNavigator1 = new Customer.Framework.Main.ucMenuNavigator();
            this.ucToolBar1 = new Customer.Framework.Main.ucToolBar();
            ((System.ComponentModel.ISupportInitialize)(this.tabMdiManager)).BeginInit();
            this.statusMainForm.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlArrow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBackGround)).BeginInit();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // tabMdiManager
            // 
            this.tabMdiManager.ClosePageButtonShowMode = DevExpress.XtraTab.ClosePageButtonShowMode.InAllTabPageHeaders;
            this.tabMdiManager.MdiParent = this;
            this.tabMdiManager.SelectedPageChanged += new System.EventHandler(this.tabMdiManager_SelectedPageChanged);
            this.tabMdiManager.PageAdded += new DevExpress.XtraTabbedMdi.MdiTabPageEventHandler(this.tabMdiManager_PageAdded);
            this.tabMdiManager.PageRemoved += new DevExpress.XtraTabbedMdi.MdiTabPageEventHandler(this.tabMdiManager_PageRemoved);
            // 
            // statusMainForm
            // 
            this.statusMainForm.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripProgressBar1});
            this.statusMainForm.Location = new System.Drawing.Point(0, 551);
            this.statusMainForm.Name = "statusMainForm";
            this.statusMainForm.Size = new System.Drawing.Size(1109, 26);
            this.statusMainForm.TabIndex = 4;
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.AutoSize = false;
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(892, 21);
            this.toolStripStatusLabel1.Spring = true;
            this.toolStripStatusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripProgressBar1
            // 
            this.toolStripProgressBar1.Name = "toolStripProgressBar1";
            this.toolStripProgressBar1.Size = new System.Drawing.Size(200, 20);
            this.toolStripProgressBar1.Step = 1;
            // 
            // pnlLeft
            // 
            this.pnlLeft.Controls.Add(this.pnlArrow);
            this.pnlLeft.Controls.Add(this.ucMenuNavigator1);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 49);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(190, 502);
            this.pnlLeft.TabIndex = 5;
            // 
            // pnlArrow
            // 
            this.pnlArrow.BackgroundImage = global::Customer.Framework.Main.Properties.Resources.arrow_bg;
            this.pnlArrow.Controls.Add(this.lblArrow);
            this.pnlArrow.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlArrow.Location = new System.Drawing.Point(181, 0);
            this.pnlArrow.Margin = new System.Windows.Forms.Padding(0);
            this.pnlArrow.Name = "pnlArrow";
            this.pnlArrow.Size = new System.Drawing.Size(9, 502);
            this.pnlArrow.TabIndex = 3;
            // 
            // lblArrow
            // 
            this.lblArrow.BackColor = System.Drawing.Color.Transparent;
            this.lblArrow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblArrow.Image = global::Customer.Framework.Main.Properties.Resources.arrow_close;
            this.lblArrow.Location = new System.Drawing.Point(0, 0);
            this.lblArrow.Name = "lblArrow";
            this.lblArrow.Size = new System.Drawing.Size(9, 502);
            this.lblArrow.TabIndex = 6;
            this.lblArrow.Click += new System.EventHandler(this.lblArrow_Click);
            // 
            // picBackGround
            // 
            this.picBackGround.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picBackGround.Image = global::Customer.Framework.Main.Properties.Resources.main_Re;
            this.picBackGround.Location = new System.Drawing.Point(190, 49);
            this.picBackGround.Name = "picBackGround";
            this.picBackGround.Size = new System.Drawing.Size(919, 502);
            this.picBackGround.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBackGround.TabIndex = 6;
            this.picBackGround.TabStop = false;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.BackgroundImage = global::Customer.Framework.Main.Properties.Resources.bg;
            this.pnlTop.Controls.Add(this.lblInform);
            this.pnlTop.Controls.Add(this.picLogo);
            this.pnlTop.Controls.Add(this.ucToolBar1);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1109, 49);
            this.pnlTop.TabIndex = 1;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = global::Customer.Framework.Main.Properties.Resources.logo_solva;
            this.picLogo.Location = new System.Drawing.Point(-5, 1);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(190, 50);
            this.picLogo.TabIndex = 1;
            this.picLogo.TabStop = false;
            this.picLogo.Click += new System.EventHandler(this.picLogo_Click);
            // 
            // lblInform
            // 
            this.lblInform.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInform.Appearance.Options.UseFont = true;
            this.lblInform.Location = new System.Drawing.Point(201, 16);
            this.lblInform.Name = "lblInform";
            this.lblInform.Size = new System.Drawing.Size(365, 17);
            this.lblInform.TabIndex = 10;
            this.lblInform.Text = "※ 표의 첫 줄 (파란색) 은 검색어 필터링이 가능한 부분입니다.";
            // 
            // ucMenuNavigator1
            // 
            this.ucMenuNavigator1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucMenuNavigator1.Location = new System.Drawing.Point(0, 0);
            this.ucMenuNavigator1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucMenuNavigator1.Name = "ucMenuNavigator1";
            this.ucMenuNavigator1.Size = new System.Drawing.Size(190, 502);
            this.ucMenuNavigator1.TabIndex = 2;
            this.ucMenuNavigator1.MenuClick += new Solva.Framework.Data.MenuClickEventHandler(this.ucMenuNavigator1_MenuClick);
            // 
            // ucToolBar1
            // 
            this.ucToolBar1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ucToolBar1.BackColor = System.Drawing.Color.Transparent;
            this.ucToolBar1.Location = new System.Drawing.Point(720, -1);
            this.ucToolBar1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucToolBar1.Name = "ucToolBar1";
            this.ucToolBar1.Size = new System.Drawing.Size(379, 45);
            this.ucToolBar1.TabIndex = 0;
            this.ucToolBar1.ToolButtonClick += new Solva.Framework.Data.ToolButtonClickEventHandler(this.ucToolBar1_ToolButtonClick);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1109, 577);
            this.Controls.Add(this.picBackGround);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.statusMainForm);
            this.Controls.Add(this.pnlTop);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Name = "frmMain";
            this.Text = " 솔바테크놀러지 SPC  시스템 [2017.06.29.01]";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.MdiChildActivate += new System.EventHandler(this.frmMain_MdiChildActivate);
            ((System.ComponentModel.ISupportInitialize)(this.tabMdiManager)).EndInit();
            this.statusMainForm.ResumeLayout(false);
            this.statusMainForm.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlArrow.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picBackGround)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager tabMdiManager;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.StatusStrip statusMainForm;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar1;
        private ucToolBar ucToolBar1;
        private System.Windows.Forms.PictureBox picLogo;
        private ucMenuNavigator ucMenuNavigator1;
        private System.Windows.Forms.Panel pnlArrow;
        private System.Windows.Forms.Label lblArrow;
        private System.Windows.Forms.PictureBox picBackGround;
        private DevExpress.XtraEditors.LabelControl lblInform;
    }
}