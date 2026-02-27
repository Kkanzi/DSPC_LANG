

namespace Solva.Framework.Data
{
    public partial class frmWait : DevExpress.XtraWaitForm.WaitForm
    {
        public frmWait()
        {
            InitializeComponent();

            // 환경설정
            this.setEnvironments();
        }

        // 환경설정
        private void setEnvironments()
        {
            this.BackColor = System.Drawing.Color.White;

            // WaitForm 설정
            this.progressPanel1.LookAndFeel.SkinName = "Office 2013";
            this.progressPanel1.LookAndFeel.UseDefaultLookAndFeel = false;

            // 폰트
            System.Drawing.Font fontCaption = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold);
            System.Drawing.Font fontDescription = new System.Drawing.Font("맑은 고딕", 9F);

            this.progressPanel1.Caption = "작업이 진행중입니다.";
            this.progressPanel1.Description = "잠시 기다려주세요...";
            this.progressPanel1.AppearanceCaption.Font = fontCaption;
            this.progressPanel1.AppearanceDescription.Font = fontDescription;
            this.progressPanel1.CaptionToDescriptionDistance = 5;
        }

    }   // end of class

}   // end of namespace
