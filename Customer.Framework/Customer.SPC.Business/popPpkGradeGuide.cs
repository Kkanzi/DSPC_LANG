using Customer.Framework.Data;
using System;
using System.Windows.Forms;

namespace Customer.SPC.Business
{
    // 
    public partial class popPpkGradeGuide : BaseFormPop
    {
        // 생성자
        public popPpkGradeGuide()
        {
            InitializeComponent();

            this.Text = MultiLanguageInfo.Info.GetTranslatedWord("[Cp / Cpk 등급 보기]");
        }

        // 닫기 버튼
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }   // end of class

}   // end of namespace
