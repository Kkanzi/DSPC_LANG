using System;
using System.Data;
using System.Windows.Forms;
using Solva.Framework.Comm;
using Solva.Framework.Data;
using Solva.SPC.Graph;
using Customer.Framework.Data;

namespace Customer.SPC.Business
{
    // 이상조치 추이
    public partial class SPC006030 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 생성자
        public SPC006030()
        {
            InitializeComponent();
        }

        // 폼로드
        private void SPC006030_Load(object sender, EventArgs e)
        {
            this.initScreen();
        }

        // 초기 화면설정
        private void initScreen()
        {
            // 현재날짜 설정
            this.dtpYYYYMM.Value = DateTime.Now;

            // 공장설정
            string strQuery = "SELECT FACT_ID, {0} FACT_NAME FROM TBL_COM_FACTORY WHERE USE_YN = 'Y' ";
            strQuery = string.Format(strQuery, this.nameField);
            DataTable dtFactory = this.DbHelper.DirectQuery(strQuery);

            DataRow dr = dtFactory.NewRow();
            dr["FACT_ID"] = "all";
            dr["FACT_NAME"] = "전체";
            dtFactory.Rows.InsertAt(dr, 0);

            this.cboFactory.DisplayMember = "FACT_NAME";
            this.cboFactory.ValueMember = "FACT_ID";
            this.cboFactory.DataSource = dtFactory;
        }

        // 조회
        public override void doQuery()
        {
            // 공장코드
            DataRow row = ((DataTable)this.cboFactory.DataSource).Rows[this.cboFactory.SelectedIndex];
            string strFactory = row["FACT_ID"].ToString();

            // 날짜
            DateTime dateValue = this.dtpYYYYMM.Value;
            string curYear = dateValue.Year.ToString();
            string curMonth = dateValue.Month.ToString("0#");
            string curTitle = string.Format("{0}월 현황", dateValue.Month);

            string lastYear = dateValue.AddMonths(-1).Year.ToString();
            string lastMonth = dateValue.AddMonths(-1).Month.ToString("0#");
            string lastTitle = string.Format("{0}월 현황", dateValue.AddMonths(-1).Month);
            string yearTitle = string.Format("{0}년 현황", dateValue.Year);

            // 당월 현황
            this.drawBarPointChart(strFactory, curYear, curMonth, curTitle, this.ucBarPointChart1);

            // 전월 현황
            this.drawBarPointChart(strFactory, lastYear, lastMonth, lastTitle, this.ucBarPointChart2);

            // 올해 현황
            this.drawBarPointChart(strFactory, lastYear, "all", yearTitle, this.ucBarPointChart3);

            // 월별 이상점조치율 추이
            this.drawTrendsChart(strFactory, curYear, this.ucTrendChart1);
            this.writeTrendsCahrtDate(strFactory, curYear, this.gridData);
        }

        // 월별 이상점조치율 추이
        private void drawTrendsChart(string strFactory, string strYear, ucTrendChart chart)
        {
            DateTime dtpFrom = DateTime.Parse(string.Format("{0}-01-01", strYear));
            DateTime dtpTo = dtpFrom.AddYears(1);

            try
            {
                // 그리기
                DataTable dtTrends = Query.Instance.GetAbnormalTrend(strFactory, dtpFrom, dtpTo);

                if (UserInfo.RoleID.Equals(DataInfo.Auditor))
                {
                    dtTrends.Rows.Clear();
                }

                chart.ShowLabel = true;
                chart.ChartTitle = string.Format("{0}년 이상 조치율 추이", strYear);
                chart.setData(dtTrends, "PROC_NAME", "MONTH", "RATE");
                chart.ShowAverageBar = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 이상점 조치율 피봇 데이터
        private void writeTrendsCahrtDate(string strFactory, string strYear, DevExpress.XtraGrid.GridControl grid)
        {
            DateTime dtpFrom = DateTime.Parse(string.Format("{0}-01-01", strYear));
            DateTime dtpTo = dtpFrom.AddYears(1);

            DataTable dtData = Query.Instance.GetAbnormalMonthlyTrend(strFactory, dtpFrom, dtpTo);
            if (UserInfo.RoleID.Equals(DataInfo.Auditor))
            {
                dtData.Rows.Clear();
            }
            this.gridData.DataSource = dtData;
        }

        // 바.포인트 차트 그리기
        private void drawBarPointChart(string strFactory, string strYear, string strMonth, string strTitle, ucBarPointChart chart)
        {
            DateTime dtpFrom = new DateTime();
            DateTime dtpTo = new DateTime();

            if (strMonth == "all")
            {
                dtpFrom = DateTime.Parse(string.Format("{0}-01-01", strYear));
                dtpTo = dtpFrom.AddYears(1);
            }
            else
            {
                dtpFrom = DateTime.Parse(string.Format("{0}-{1}-01", strYear, strMonth));
                dtpTo = dtpFrom.AddMonths(1);
            }

            try
            {
                // 그리기
                DataTable dtChart = Query.Instance.GetAbnormalTotalTrend(strFactory, dtpFrom, dtpTo);
                if (UserInfo.RoleID.Equals(DataInfo.Auditor))
                {
                    dtChart.Rows.Clear();
                }
                chart.ShowYAxisLabel = false;
                chart.ChartTitle = strTitle;
                chart.setData(dtChart, "PROC_NAME", "OCCUR_CNT", "ACTION_CNT");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 엑셀다운
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewData, this.Text);
        }

    }   // end of class

}   // end of namespace
