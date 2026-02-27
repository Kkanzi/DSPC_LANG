using System;
using System.Data;
using System.Windows.Forms;
using Solva.Framework.Comm;
using Solva.Framework.Data;
using Solva.SPC.Graph;
using System.Collections.Generic;
using Solva.Framework.DB;
using Customer.Framework.Data;
using System.Text;

namespace Customer.SPC.Business
{
    // 공정능력현항
    public partial class SPC005010 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 저장된 항목 파일
        private string spcConfigFile = System.IO.Path.Combine(Application.StartupPath, "spcConfig.ini");

        // 선택된 항목정보
        private List<string> selectedItems = new List<string>();

        private bool IsLoaded = false;

        // 생성자
        public SPC005010()
        {
            InitializeComponent();

            if (System.IO.File.Exists(spcConfigFile))
                loadItems(spcConfigFile);
        }

        // 폼로드
        private void SPC005010_Load(object sender, EventArgs e)
        {
            this.initScreen();
            IsLoaded = true;
        }

        private void cboInspDivision_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if(IsLoaded) doQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadInspDivison()
        {
            DataTable dtData = Query.Instance.GetInspectDivision();
            cboInspDivision.DataSource = dtData;
            cboInspDivision.ValueMember = "CODE";
            cboInspDivision.DisplayMember = "NAME";
            if (string.IsNullOrEmpty(UserInfo.InspDivision))
            {
                cboInspDivision.SelectedIndex = 0;
            }
            else
            {
                cboInspDivision.SelectedValue = UserInfo.InspDivision;
            }
        }

        // 초기 화면설정
        private void initScreen()
        {
            // 현재날짜 설정
            this.dtpYYYYMM.Value = DateTime.Now;

            // 공장설정
            DataTable dtFactory = Query.Instance.GetFactory();

            //DataRow dr = dtFactory.NewRow();
            //dr["FACT_ID"] = "all";
            //dr["FACT_NAME"] = "전체";
            //dtFactory.Rows.InsertAt(dr, 0);

            this.cboFactory.DisplayMember = "FACT_NAME";
            this.cboFactory.ValueMember = "FACT_ID";
            this.cboFactory.DataSource = dtFactory;

            LoadInspDivison();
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
            this.drawBarCumChart(strFactory, curYear, curMonth, curTitle, this.ucBarCumChart1);

            // 전월 현황
            this.drawBarCumChart(strFactory, lastYear, lastMonth, lastTitle, this.ucBarCumChart2);

            // 올해 현황
            this.drawBarCumChart(strFactory, lastYear, "all", yearTitle, this.ucBarCumChart3);

            // 월별공정능력 추이
            this.drawTrendsChart(strFactory, curYear, this.ucTrendChart1);
            this.writeTrendsCahrtDate(strFactory, curYear, this.gridData);
        }

        // 공정능력추이차트 그리기
        private void drawTrendsChart(string strFactory, string strYear, ucTrendChart chart)
        {
            try
            {
                DataTable dtTrends = Query.Instance.GetCPKTrendChart(strFactory, strYear, cboInspDivision.SelectedValue.ToString());

                // 그리기
                chart.ShowLabel = true;
                chart.RotateChart = false;
                chart.ChartTitle = string.Format("{0}년 공정능력 추이", strYear);
                chart.setData(dtTrends, "DEPARTMENT_NAME", "MONTH", "PROCESSINDEX_PPK");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 공정능력추이 피봇 데이터
        private void writeTrendsCahrtDate(string strFactory, string strYear, DevExpress.XtraGrid.GridControl grid)
        {
            try
            {
                DataTable dtData = Query.Instance.GetCPKTrendData(strFactory, strYear, cboInspDivision.SelectedValue.ToString());

                this.gridData.DataSource = dtData;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 누적바차트 그리기
        private void drawBarCumChart(string strFactory, string strYear, string strMonth, string strTitle, ucBarCumChart chart)
        {
            try
            {
                DataTable dtChart = Query.Instance.GetCPKMonth(strFactory, strYear, strMonth, cboInspDivision.SelectedValue.ToString());

                // 그리기
                chart.ShowBarLabel = true;
                chart.ShowYAxisLabel = false;
                chart.ChartTitle = strTitle;
                chart.setData(dtChart, "DEPARTMENT_NAME", "CNT", "GRADE_PPK");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            try
            {
                frmSetting fSetting = new frmSetting();
                DialogResult dr = fSetting.ShowDialog();

                if (dr == System.Windows.Forms.DialogResult.OK)
                {
                    loadItems(spcConfigFile);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void loadItems(string strPath)
        {
            IniHelper iniManager = new IniHelper(strPath);

            // 초기화
            selectedItems.Clear();
            string[] items = iniManager.GetPairsBySection("Items");

            if (items != null)
            {
                foreach (string item in items)
                {
                    string[] arrString = item.Split(new string[] { "=" }, StringSplitOptions.RemoveEmptyEntries);
                    this.selectedItems.Add(arrString[1]);
                }
            }
        }

        private string GetSelectList()
        {
            if (selectedItems == null || selectedItems.Count == 0) return "";

            StringBuilder selectList = new StringBuilder();

            bool isFirst = true;
            foreach (string item in selectedItems)
            {
                string[] arrInfo = item.Split(new string[] { "@" }, StringSplitOptions.RemoveEmptyEntries);
                if (arrInfo.Length >= 3)
                {
                    if (!isFirst)
                        selectList.AppendFormat(@", ");

                    selectList.AppendFormat(@"'{0}{1}{2}'", arrInfo[0], arrInfo[1], arrInfo[2]);
                }
                isFirst = false;
            }

            return selectList.ToString();
        }

        // 엑셀다운
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewData, this.Text);
        }
    }   // end of class

}   // end of namespace
