using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;
using Customer.Framework.Data;
using Solva.Framework.Comm;
using Solva.Framework.Data;
using System.Data.SqlClient;

namespace Customer.SPC.Business
{
    // OCAP 등록
    public partial class SPC006040 : BaseForm
    {
        // 생성자
        public SPC006040()
        {
            InitializeComponent();
        }

        // 폼로드
        private void SPC006040_Load(object sender, EventArgs e)
        {
            this.doQuery();
        }

        // Row 셀스타일
        private void viewOCAP_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.RowHandle == DevExpress.XtraGrid.GridControl.AutoFilterRowHandle) //검색필터 로우 생상
            {
                e.Appearance.BackColor = Color.AliceBlue;
            }
        }

        // 조회
        public override void doQuery()
        {
            try
            {
                DataTable dtOcap = Query.Instance.GetOCAPList(MultiLanguageInfo.GetNameFieldSuffix(UserInfo.UserLang));
                this.gridOCAP.DataSource = dtOcap;
                this.viewOCAP.BestFitColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 저장
        public override void doSave()
        {
            DataTable dtOcap = ((DataTable)gridOCAP.DataSource);

            foreach (DataRow dr in dtOcap.Rows)
            {
                if (dr.RowState == DataRowState.Modified)
                {
                    Query.Instance.SaveOCAP(dr);
                }
            }
        }

        // 엑셀저장
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewOCAP, this.Text);
        }

        private void gridOCAP_Click(object sender, EventArgs e)
        {

        }

        private void repositoryItemButtonEdit1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            var row = viewOCAP.GetFocusedDataRow();
            if(row != null)
            {
                pop6m pop = new pop6m((int)row["GOODSINSPECT_ID"],true);
                pop.StartPosition = FormStartPosition.CenterParent;
                if (pop.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    this.MainForm.runTask(pop.UpdateTask);
                    this.doQuery();
                }
            }


        }
    }   // end of class

}   // end of namespace
