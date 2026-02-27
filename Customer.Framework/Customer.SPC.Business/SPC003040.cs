using System;
using System.Data;
using System.Drawing;
using Solva.Framework.Comm;
using Solva.Framework.Data;
using Customer.Framework.Data;

namespace Customer.SPC.Business
{
    // 관리도 적용현황
    public partial class SPC003040 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 생성자
        public SPC003040()
        {
            InitializeComponent();
        }

        // 폼로드
        private void SPC003040_Load(object sender, EventArgs e)
        {
            // 현재날짜 설정
            this.dtpYYYYMM.Value = DateTime.Now.AddMonths(-1);
        }

        // 다운로드
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewManageChart, this.Text);
        }

        // 쿼리
        public override void doQuery()
        {
            DataTable dtManageChartStatus = Query.Instance.GetManageChartHistory();
            this.gridManageChart.DataSource = dtManageChartStatus;

            this.viewManageChart.BestFitColumns();
        }

        // 색상 설정
        private void viewManageChart_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
            if (e.RowHandle == DevExpress.XtraGrid.GridControl.AutoFilterRowHandle)
            {
                e.Appearance.BackColor = Color.AliceBlue;
            }
            else
            {
                // 해당 행의 색을 변경
                if (viewManageChart.GetRowCellValue(e.RowHandle, "MANAGECHART_YN").ToString() == "Y")
                {
                    e.Appearance.BackColor = Color.Linen;
                }

                /*
                // 해당 셀의 색을 변경
                if (e.Column.Caption == "관리도 타입" && e.CellValue.ToString() == "관리용")
                {
                    e.Appearance.BackColor = Color.LightGreen;
                }
                */
            }
        }

        // 관리용 관리도 적용기준 보기
        private void btnShowRule_Click(object sender, EventArgs e)
        {
            popManageChartGuide pop = new popManageChartGuide();
            pop.ShowDialog();
        }

    }   // end of class

}   // end of namespace
