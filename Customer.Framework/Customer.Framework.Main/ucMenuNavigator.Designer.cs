namespace Customer.Framework.Main
{
    partial class ucMenuNavigator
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

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.navBarMenu = new DevExpress.XtraNavBar.NavBarControl();
            this.navBarGroup1 = new DevExpress.XtraNavBar.NavBarGroup();
            ((System.ComponentModel.ISupportInitialize)(this.navBarMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // navBarMenu
            // 
            this.navBarMenu.ActiveGroup = this.navBarGroup1;
            this.navBarMenu.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat;
            this.navBarMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.navBarMenu.Groups.AddRange(new DevExpress.XtraNavBar.NavBarGroup[] {
            this.navBarGroup1});
            this.navBarMenu.Location = new System.Drawing.Point(0, 0);
            this.navBarMenu.LookAndFeel.SkinName = "Office 2010 Black";
            this.navBarMenu.LookAndFeel.UseDefaultLookAndFeel = false;
            this.navBarMenu.Name = "navBarMenu";
            this.navBarMenu.OptionsNavPane.ExpandedWidth = 212;
            this.navBarMenu.Size = new System.Drawing.Size(212, 358);
            this.navBarMenu.TabIndex = 0;
            this.navBarMenu.Text = "navBarControl1";
            this.navBarMenu.LinkClicked += new DevExpress.XtraNavBar.NavBarLinkEventHandler(this.navBarMenu_LinkClicked);
            // 
            // navBarGroup1
            // 
            this.navBarGroup1.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.navBarGroup1.Appearance.Options.UseFont = true;
            this.navBarGroup1.Caption = "테스트그룹";
            this.navBarGroup1.Expanded = true;
            this.navBarGroup1.Name = "navBarGroup1";
            // 
            // ucMenuNavigator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.navBarMenu);
            this.Name = "ucMenuNavigator";
            this.Size = new System.Drawing.Size(212, 358);
            ((System.ComponentModel.ISupportInitialize)(this.navBarMenu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraNavBar.NavBarGroup navBarGroup1;
        public DevExpress.XtraNavBar.NavBarControl navBarMenu;
    }
}
