using Customer.Framework.Data;
using System;
using System.Data;
using System.Windows.Forms;

namespace Customer.SPC.Business
{
    // 이상점 Rule 보기 창
    public partial class popOutlierGuide : BaseFormPop
    {
        private bool blChoice = false;
        // 생성자
        public popOutlierGuide()
        {
            InitializeComponent();

            this.Text = MultiLanguageInfo.Info.GetTranslatedWord("[ 이상점 Rule 보기 ]");
        }

        public popOutlierGuide(bool ChoiceChart)
        {
            InitializeComponent();

            blChoice = ChoiceChart;
        }

        // 닫기버튼
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // 폼로드
        private void popOutlierGuide_Load(object sender, EventArgs e)
        {
            DataTable dtOutlier = new DataTable();
            dtOutlier.Columns.Add("Col1", typeof(string));
            dtOutlier.Columns.Add("Col2", typeof(string));

            if (blChoice)
            {
                DataRow dr = dtOutlier.NewRow();
                dr["Col1"] = "1";
                dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("1개의 점이 중심선으로부터 상한관리선 범위 밖에 있음");
                dtOutlier.Rows.Add(dr);
            }
            else
            {
                DataRow dr = dtOutlier.NewRow();
                dr["Col1"] = "1";
                dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("1개의 점이 중심선으로부터 3 표준편차 범위 밖에 있음");
                dtOutlier.Rows.Add(dr);

                dr = dtOutlier.NewRow();
                dr["Col1"] = "2";
                dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("9개의 연속된 점이 중심선으로 부터 같은 쪽에 있음");
                dtOutlier.Rows.Add(dr);

                dr = dtOutlier.NewRow();
                dr["Col1"] = "3";
                dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("6개의 연속된 점이 계속 증가하거나 하락함");
                dtOutlier.Rows.Add(dr);

                dr = dtOutlier.NewRow();
                dr["Col1"] = "4";
                dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("14개의 연속된 점이 반복적으로 증가와 감소함");
                dtOutlier.Rows.Add(dr);

                dr = dtOutlier.NewRow();
                dr["Col1"] = "5";
                dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("연속된 3개의 점중 2개 이상이 중심선으로부터 같은 2표준편차 밖에 있음");
                dtOutlier.Rows.Add(dr);

                dr = dtOutlier.NewRow();
                dr["Col1"] = "6";
                dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("연속된 5개의 점중 4개 이상이 중신선으로부터 같은 1표준편차 밖에 있음");
                dtOutlier.Rows.Add(dr);

                dr = dtOutlier.NewRow();
                dr["Col1"] = "7";
                dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("15개의 연속된 점이 중심선에서 양쪽 1표준편차 안에 있음");
                dtOutlier.Rows.Add(dr);

                dr = dtOutlier.NewRow();
                dr["Col1"] = "8";
                dr["Col2"] = MultiLanguageInfo.Info.GetTranslatedWord("8개의 연속된점이 중심선에서 양쪽 1표준편차 밖에 있음");
                dtOutlier.Rows.Add(dr);
            }
            
            this.gridRule.DataSource = dtOutlier;
        }

    }   // end of class

}   // end of namespace
