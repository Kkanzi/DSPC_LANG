using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using Customer.Framework.Data;

namespace Customer.SPC.Business
{
    // 공정능력 추이현황 차트
    public partial class popDayTrends : Form
    {
        DataTable drTrends = null;

        // 생성자
        public popDayTrends(DataTable dr)
        {
            InitializeComponent();
            this.drTrends = dr;
        }

        // 폼로드
        private void popDayTrends_Load(object sender, EventArgs e)
        {
            this.drawChart();
        }

        private void drawChart()
        {
            // 데이터가 있는 경우만 처리
            if (drTrends != null && drTrends.Rows.Count > 0)
            {
                this.gridData.DataSource = drTrends;
            }
        }

        // 닫기버튼
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }        

    }   // end of class

}   // end of namespace
