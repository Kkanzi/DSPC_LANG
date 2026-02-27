using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Solva.Framework.DB;

using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Columns;

namespace Customer.Framework.Data
{
    public partial class popChangeData : BaseFormPop
    {
        public DataTable dtData = null;

        public popChangeData(string _strFactId, string _strLine, string _strProc, string _strGodsId, string _strInspId, string _strLotId, string _strLotNo)
        {
            InitializeComponent();

            dtData = Query.Instance.GetInspectDataLot(_strFactId, _strLine, _strProc, _strGodsId, _strInspId, _strLotId);

            if(dtData != null && dtData.Rows.Count > 0)
            {
                foreach(DataRow dr in dtData.Rows)
                {
                    dr["LOT_NO"] = _strLotNo;
                }
            }
            reposUserInfo.DataSource = Query.Instance.GetUserList();
            reposUserInfo.ValueMember = "USER_ID";
            reposUserInfo.DisplayMember = "USER_ID";

            gdData.DataSource = dtData;
        }

        private void popChangeData_Load(object sender, EventArgs e)
        {
            SetInitFocus();
        }  

        private void gvData_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    Move_Next_Editable_Cell(sender);

                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (gdData.DataSource == null || gvData.DataRowCount == 0) return;

                DialogResult dResult2 = MessageBox.Show("등록 하시겠습니까?", "자주검사", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dResult2 == DialogResult.No) return;

                SaveData();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString(), "btnUpdate_Click");
            }
        }

        private void reposUserInfo_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            try
            {
                GridView gv = (GridView)gdData.MainView;
                lookupEditCloseUp("USER_ID", "USER_NAME", this.gdData, gv, reposUserInfo, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void lookupEditCloseUp(string code, string name, DevExpress.XtraGrid.GridControl gc, DevExpress.XtraGrid.Views.Grid.GridView gv, DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit lookUpEdit, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            if (gv.GetFocusedDataSourceRowIndex() == -2147483648)
            {
                return;
            }
            if (!string.IsNullOrEmpty(e.Value.ToString().Trim()))
            {
                int i = gv.GetFocusedDataSourceRowIndex();
                ((DataTable)gc.DataSource).Rows[i][code] = e.Value.ToString();
                ((DataTable)gc.DataSource).Rows[i][name] = lookUpEdit.GetDataSourceValue(name, lookUpEdit.GetDataSourceRowIndex(code, e.Value.ToString()));
                gv.RefreshData();
            }
        }

        private void SaveData()
        {
            string strFactId = string.Empty;
            string strLine = string.Empty;
            string strProc = string.Empty;
            string strGodsId = string.Empty;
            string strInspId = string.Empty;
            string strLotId = string.Empty;
            string strUserId = string.Empty;
            string strChoGubun = string.Empty;

            for (int i = 0; i < gvData.DataRowCount; i++)
            {
                strFactId = gvData.GetRowCellValue(i, "FACT_ID").ToString();
                strLine = gvData.GetRowCellValue(i, "LINE_ID").ToString();
                strProc = gvData.GetRowCellValue(i, "PROC_ID").ToString();
                strGodsId = gvData.GetRowCellValue(i, "GODS_ID").ToString();
                strInspId = gvData.GetRowCellValue(i, "INSP_ID").ToString();
                strLotId = gvData.GetRowCellValue(i, "LOT_ID").ToString();
                strUserId = gvData.GetRowCellValue(i, "USER_ID").ToString();
                strChoGubun = gvData.GetRowCellValue(i, "CHO_GUBUN").ToString();

                Query.Instance.ModifyInspectDataLot(strFactId, strLine, strProc, strGodsId, strInspId, strLotId, strUserId, strChoGubun);
            }

            MessageBox.Show("저장되었습니다.");
        }

        private void SetInitFocus()
        {
            gvData.FocusedColumn = gvData.Columns["A"];
            gvData.FocusedRowHandle = 0;
            gvData.ShowEditor();
        }

        public void Move_Next_Editable_Cell(object sender)
        {
            ColumnView view = sender as ColumnView;

            int rowHandle = view.FocusedRowHandle;

            if (++rowHandle >= view.DataRowCount)
            {
                btnUpdate.Focus();
            }
            else
            {
                view.FocusedColumn = view.Columns["INSP_DATA"];
                view.FocusedRowHandle = rowHandle;
                view.ShowEditor();
            }
        }
    }
}