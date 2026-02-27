using Customer.Framework.Data;
using System;
using System.Windows.Forms;

namespace Customer.SPC.Business
{
    // 관리용 관리도 적용기준
    public partial class popManageChartGuide : BaseFormPop
    {
        // 생성자
        public popManageChartGuide()
        {
            InitializeComponent();
            initControls();
        }

        private void initControls()
        {
            memoEdit1.Text = string.Format(@"
관리용 관리도 변경 기준
1. 군의 수가 25개
2. Cpk 1.0이상

관리용 관리도 재산출 기준
3. 6개월마다 재산출
4. 군의 수가 10개 이상
5. Cpk 1.0 이상

위 조건시에 관리용으로 변경됩니다.");
        }

        // 닫기버튼
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }   // end of class

}   // end of namespace
