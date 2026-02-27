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
    public partial class popManualInput : BaseFormPop
    {
        private IStepData parent = null;

        public string strLine = string.Empty;

        public string strProc = string.Empty;

        public string strGodsId = string.Empty;

        public string strInspId = string.Empty;

        public string strUsl = string.Empty;

        public string strLsl = string.Empty;

        public int dSampleCnt = 0;

        public DataTable dtData = null;

        public DataTable dtSource = null;


        public popManualInput(IStepData _parent, DataTable _dtSource, string _strInspId, string _strUsl, string _strLsl, int _dSampleCnt)
        {
            InitializeComponent();

            parent = _parent;
            dtSource = _dtSource;
            strInspId = _strInspId;
            strUsl = _strUsl;
            strLsl = _strLsl;
            dSampleCnt = _dSampleCnt;
            makeTable();
        }

        private void popManualInput_Load(object sender, EventArgs e)
        {
            Move_First_Cell(gvGoods);
        }

        private void makeTable()
        {
            dtData = new DataTable();
            dtData.Columns.Add("SEQ", typeof(string));
            dtData.Columns.Add("Result", typeof(string));

            for (int i = 0; i < dSampleCnt; i++)
            {
                DataRow newrow = dtData.NewRow();

                newrow["SEQ"] = (i + 1).ToString();
                
                dtData.Rows.Add(newrow);
            }

            gdGoods.DataSource = dtData;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            Add();
        }

        private void Add()
        {
            Apply();

            parent.CopyData(dtSource);
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            btnClear.PerformClick();
            this.Close();
        }

        public void Apply()
        {
            string strResult = string.Empty;
            string seq = string.Empty;

            for (int i = 0; i < gvGoods.DataRowCount; i++)
            {
                seq = gvGoods.GetRowCellValue(i, "SEQ").ToString();
                strResult = gvGoods.GetRowCellValue(i, "Result").ToString();

                DataRow[] drs = dtSource.Select(string.Format("검사항목 = '{0}'", (i + 1)));

                if (drs != null && drs.Length > 0)
                {
                    drs[0][string.Format("{0}", strInspId)] = strResult;
                }
            }
        }

        public void Move_First_Cell(object sender)
        {
            gdGoods.Select();

            ColumnView view = sender as ColumnView;

            view.FocusedColumn = view.Columns["Result"];
            view.FocusedRowHandle = 0;
            view.ShowEditor();
        }

        public void Move_Next_Editable_Cell(object sender)
        {
            ColumnView view = sender as ColumnView;

            int colHandle = view.FocusedColumn.AbsoluteIndex;
            int rowHandle = view.FocusedRowHandle;

            if (++rowHandle >= view.DataRowCount)
            {
                view.FocusedColumn = view.Columns["Result"];
                view.FocusedRowHandle = 0;
                view.ShowEditor();
            }
            else
            {
                view.FocusedColumn = view.Columns["Result"];
                view.FocusedRowHandle = rowHandle;
                view.ShowEditor();
            }
        }

        private void gvGoods_KeyUp(object sender, KeyEventArgs e)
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
                MessageBox.Show(ex.ToString());
            }
        }

        private void gvGoods_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            try
            {
                if (e.RowHandle < 0) return;
                if (!e.Column.FieldName.Equals("Result")) return;
                GridView view = sender as GridView;

                string usl = strUsl;
                string lsl = strLsl;

                double dusl = 0;
                double dlsl = 0;

                if(!string.IsNullOrEmpty(usl))
                {
                    double.TryParse(usl, out dusl);
                }

                if (!string.IsNullOrEmpty(lsl))
                {
                    double.TryParse(lsl, out dlsl);
                }

                double dValue = 0;

                string value = view.GetRowCellValue(e.RowHandle, "Result").ToString();

                if (!string.IsNullOrEmpty(value))
                {
                    if (!string.IsNullOrEmpty(value))
                    {
                        double.TryParse(value, out dValue);

                        if (!string.IsNullOrEmpty(usl) && dValue > dusl)
                        {
                            e.Appearance.BackColor = Color.Red;
                        }

                        if (!string.IsNullOrEmpty(lsl) && dValue < dlsl)
                        {
                            e.Appearance.BackColor = Color.Red;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < gvGoods.DataRowCount; i++)
                {
                    gvGoods.SetRowCellValue(i, "Result", "");
                }
                parent.ClearOneData(strInspId);

                Move_First_Cell(gvGoods);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //GetInspDataCurrentFocus();
        }

        //private void GetInspDataCurrentFocus()
        //{
        //    if (gdGoods.DataSource == null || gvGoods.Columns.Count < 2) return;

        //    GridColumn column = gvGoods.FocusedColumn;

        //    if (!column.FieldName.Equals("A") && !column.FieldName.Contains("B")) return;

        //    int focusRowhandle = gvGoods.FocusedRowHandle;

        //    string strInsp = gvGoods.FocusedColumn.FieldName;
            
        //    if (!gvGoods.IsFocusedView) return;

        //    gvGoods.PostEditor();

        //    string strValue = string.Empty;

        //    bool existsValue = true;
        //    bool isRefresh = false;

        //    try
        //    {
        //        DevExpress.XtraEditors.TextEdit editor = gvGoods.ActiveEditor as DevExpress.XtraEditors.TextEdit;
        //        if (editor != null)
        //        {
        //            if (editor.SelectionLength > 0)
        //            {
        //                isRefresh = true;
        //            }
        //            else if (!string.IsNullOrEmpty(editor.Text))
        //            {
        //                isRefresh = true;
        //            }
        //        }

        //        existsValue = true;

        //        strValue = gvGoods.GetRowCellValue(focusRowhandle, strInsp).ToString();
        //        if (string.IsNullOrEmpty(strValue))
        //        {
        //            existsValue = false;
        //        }

        //        if (!existsValue || isRefresh)
        //        {
        //            gvGoods.SetRowCellValue((int)InputGridIdx.eAverage, strInsp, "");
        //        }

        //        gvGoods.RefreshData();
        //    }
        //    catch (Exception ex)
        //    {
        //        //MessageBox.Show(ex.ToString());
        //    }
        //}
    }
}