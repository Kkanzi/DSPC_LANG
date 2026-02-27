using System;
using System.Data;
using System.Drawing;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using Solva.Framework.Data;
using Customer.Framework.Data;

namespace Customer.SPC.Business
{
    // 이상발생 현황
    public partial class SPC008020 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 그리드버튼
        RepositoryItemButtonEdit rbtnRegister = new RepositoryItemButtonEdit();

        // 생성자
        public SPC008020()
        {
            InitializeComponent();
        }

        // 폼 로드
        private void SPC006010_Load(object sender, EventArgs e)
        {
            this.cboDate.Items.Add("당월");
            this.cboDate.Items.Add("전월");
            this.cboDate.Items.Add("삼개월");
            this.cboDate.SelectedIndex = 0;
        }

        void viewLogInHistory_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.RowHandle == DevExpress.XtraGrid.GridControl.AutoFilterRowHandle) //검색필터 로우 생상
            {
                e.Appearance.BackColor = Color.AliceBlue;
            }
            else
            {
                //e.Appearance.BackColor = Color.LavenderBlush;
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
            
            DataTable dtData = Query.Instance.GetLogInHistory(dtpFrom.Value, dtpTo.Value);
           
            this.gridLogInHistory.DataSource = dtData;
            this.viewLogInHistory.BestFitColumns();
        }

    }   // end of class

}   // end of namespace
