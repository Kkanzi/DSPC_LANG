using System;
using System.Data;
using System.Drawing;
using DevExpress.XtraGrid.Views.Grid;
using Solva.Framework.Data;
using Customer.Framework.Data;
using Solva.Framework.Comm;

namespace Customer.SPC.Business
{
    // 항목별 이상유형
    public partial class SPC006020 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 생성자
        public SPC006020()
        {
            InitializeComponent();
        }

        // 폼 로드
        private void SPC006020_Load(object sender, EventArgs e)
        {
            //////////////////////////////////////////////////////////////////////////////////////////////
            // 공장 콤보박스 설정
            string strQuery = "Select FACT_ID, {0} FACT_NAME FROM TBL_COM_FACTORY WHERE USE_YN = 'Y' ";
            strQuery = string.Format(strQuery, this.nameField);
            DataTable dtFactory = this.DbHelper.DirectQuery(strQuery);

            this.cboFactory.DisplayMember = "FACT_NAME";
            this.cboFactory.ValueMember = "FACT_ID";
            this.cboFactory.DataSource = dtFactory;

            //////////////////////////////////////////////////////////////////////////////////////////////
            // 일자선택 콤보박스 설정
            this.cboDate.Items.Add("당월");
            this.cboDate.Items.Add("전월");
            this.cboDate.Items.Add("삼개월");
            this.cboDate.SelectedIndex = 0;

            // 셀스타일
            this.viewOutlierType.RowCellStyle += new RowCellStyleEventHandler(viewOutlierType_RowCellStyle);
        }

        void viewOutlierType_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.RowHandle == DevExpress.XtraGrid.GridControl.AutoFilterRowHandle) //검색필터 로우 생상
            {
                e.Appearance.BackColor = Color.AliceBlue;
            }
        }

        // 일자 콤보박스 변경
        private void cboDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dtTemp = DateTime.Now;

            switch (this.cboDate.SelectedIndex)
            {
                case 0: // 당월 (1일 ~ 현재)
                    dtpFrom.Value = Convert.ToDateTime(DateTime.Now.Year.ToString() + "-" + DateTime.Now.ToString("MM") + "-" + "01");
                    dtpTo.Value = DateTime.Now;
                    break;
                case 1: // 전월 (전월1일 ~ 전월말일)
                    dtTemp = dtTemp.AddMonths(-1);
                    dtpFrom.Value = Convert.ToDateTime(dtTemp.Year.ToString() + "-" + dtTemp.ToString("MM") + "-" + "01");
                    dtTemp = Convert.ToDateTime(DateTime.Now.Year.ToString() + "-" + DateTime.Now.ToString("MM") + "-" + "01");
                    dtpTo.Value = dtTemp.AddDays(-1);
                    break;
                case 2: // 삼개월 (-90일 ~ 현재)
                    dtpFrom.Value = DateTime.Now.AddDays(-90);
                    dtpTo.Value = DateTime.Now;
                    break;
            }
        }

        // 쿼리
        public override void doQuery()
        {
            // 공장코드
            string strFactory = cboFactory.SelectedValue.ToString();

            DataTable dtOutlierType = Query.Instance.GetAbnormalRuleList(strFactory, dtpFrom.Value, dtpTo.Value);
            if (UserInfo.RoleID.Equals(DataInfo.Auditor))
            {
                dtOutlierType.Rows.Clear();
            }

            this.gridOutlierType.DataSource = dtOutlierType;
            this.viewOutlierType.BestFitColumns();
        }

        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewOutlierType, this.Text);
        }

    }   // end of class

}   // end of namespace
