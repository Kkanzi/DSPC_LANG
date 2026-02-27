using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Solva.Framework.DB;
using RawInput_dll;

using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Columns;
using System.Diagnostics;

namespace Customer.Framework.Data
{
    public partial class popSelectInput : BaseFormPop
    {
        private IStepData parent = null;

        public string strLine = string.Empty;

        public string strProc = string.Empty;

        public string strGodsId = string.Empty;

        public string strInspId = string.Empty;

        string strUpperCut = string.Empty;

        string strLowerCut = string.Empty;

        public string strUsl = string.Empty;

        public string strLsl = string.Empty;

        public int dSampleCnt = 0;

        public DataTable dtData = null;

        public DataTable dtSource = null;

        private readonly RawInput _rawinput;
        const bool CaptureOnlyInForeground = true;

        clsVirualDiviceInput deviceInput = new clsVirualDiviceInput();

        bool IsCasQcMng = false;

        public bool IsEditableData()
        {
            try
            {
                string value = AppConfigHelper.readAppSetting("AddTime");
                string valueReal = clsCrypt.DESDecrypt(value);

                if (valueReal == "1")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public popSelectInput(IStepData _parent, DataTable _dtSource, string _strInspId, string _strUpperCut, string _strLowerCut, string _strUsl, string _strLsl, int _dSampleCnt, bool _IsCasQcMng, RawInput __rawinput)
        {
            InitializeComponent();

            parent = _parent;
            dtSource = _dtSource;
            strInspId = _strInspId;
            strUpperCut = _strUpperCut;
            strLowerCut = _strLowerCut;
            strUsl = _strUsl;
            strLsl = _strLsl;
            dSampleCnt = _dSampleCnt;
            makeTable();

            IsCasQcMng = _IsCasQcMng;

            if (!IsCasQcMng)
            {
                _rawinput = __rawinput;
                //AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
                //_rawinput = new RawInput(handle, CaptureOnlyInForeground, dtDevice);
                _rawinput.KeyPressed += OnKeyPressed;
            }

            if (IsEditableData())
            {
                gvGoods.OptionsBehavior.ReadOnly = false;
            }
        }

        private void popManualInput_Load(object sender, EventArgs e)
        {
            Move_First_Cell(gvGoods);
        }

        private void OnKeyPressed(object sender, RawInputEventArg e)
        {
            if (e.KeyPressEvent.Message != myWin32.WM_KEYDOWN) return;

            deviceInput.GetDeviceData(gvGoods, e.KeyPressEvent.VKey);

            if (gvGoods.FocusedColumn != null && (e.KeyPressEvent.VKey == (int)Keys.Enter || e.KeyPressEvent.VKey == (int)Keys.Tab))
            {
                Move_Next_Editable_Cell(gvGoods);
            }
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;

            if (ex == null) return;
        }

        private void makeTable()
        {
            dtData = new DataTable();
            dtData.Columns.Add("Select", typeof(string));
            dtData.Columns.Add("SEQ", typeof(string));
            dtData.Columns.Add("CUT_LOWER", typeof(string));
            dtData.Columns.Add("CUT_UPPER", typeof(string));
            dtData.Columns.Add("Result", typeof(string));

            for (int i = 0; i < dSampleCnt; i++)
            {
                DataRow newrow = dtData.NewRow();

                newrow["Select"] = "N";
                newrow["SEQ"] = (i + 1).ToString();

                newrow["CUT_LOWER"] = strLowerCut;
                newrow["CUT_UPPER"] = strUpperCut;

                DataRow[] drs = dtSource.Select(string.Format("검사항목 = '{0}'", (i + 1)));
                if (drs != null && drs.Length > 0)
                {
                    try
                    {
                        newrow["Result"] = drs[0][$@"{strInspId}"].ToString();
                    }
                    catch (Exception ex)
                    {
                    }
                }

                dtData.Rows.Add(newrow);
            }

            gdGoods.DataSource = dtData;
            CheckCutValue();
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

            int rowIndex = 0;

            string strCheck = string.Empty;

            for (int i = 0; i < gvGoods.DataRowCount; i++)
            {
                strCheck = gvGoods.GetRowCellValue(i, "Select").ToString();

                if (!strCheck.Equals("Y")) continue;

                strResult = gvGoods.GetRowCellValue(i, "Result").ToString();

                DataRow[] drs = dtSource.Select(string.Format("검사항목 = '{0}'", (rowIndex + 1)));

                if (drs != null && drs.Length > 0)
                {
                    drs[0][string.Format("{0}", strInspId)] = strResult;
                }


                rowIndex++;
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
                    //Move_Next_Editable_Cell(sender);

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
        }

        private void gvGoods_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            try
            {
                if (!e.Column.FieldName.Equals("Result")) return;

                CheckCutValue();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void CheckCutValue()
        {
            string usl = strUsl;
            string lsl = strLsl;

            double dusl = 0;
            double dlsl = 0;

            if (!string.IsNullOrEmpty(usl))
            {
                double.TryParse(usl, out dusl);
            }

            if (!string.IsNullOrEmpty(lsl))
            {
                double.TryParse(lsl, out dlsl);
            }

            string lowercut = string.Empty;
            string uppercut = string.Empty;
            string value = string.Empty;

            double dLowerCut = 0;
            double dUpperCut = 0;
            double dValue = 0;

            for (int i = 0; i < gvGoods.DataRowCount; i++)
            {
                value = gvGoods.GetRowCellValue(i, "Result").ToString();

                if (string.IsNullOrEmpty(value)) continue;

                if (!string.IsNullOrEmpty(value))
                {
                    double.TryParse(value, out dValue);
                }

                lowercut = gvGoods.GetRowCellValue(i, "CUT_LOWER").ToString();
                uppercut = gvGoods.GetRowCellValue(i, "CUT_UPPER").ToString();

                if (!string.IsNullOrEmpty(lowercut))
                {
                    double.TryParse(lowercut, out dLowerCut);

                    if (dValue < dLowerCut)
                    {
                        gvGoods.SetRowCellValue(i, "Select", "N");
                        continue;
                    }
                }

                if (!string.IsNullOrEmpty(uppercut))
                {
                    double.TryParse(uppercut, out dUpperCut);

                    if (dValue > dUpperCut)
                    {
                        gvGoods.SetRowCellValue(i, "Select", "N");
                        continue;
                    }
                }

                gvGoods.SetRowCellValue(i, "Select", "Y");
            }
        }

        private void gvGoods_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            try
            {
                if (!e.Column.FieldName.Equals("CUT_LOWER") && !e.Column.FieldName.Equals("CUT_UPPER")) return;

                e.DisplayText = string.Format("{0:0.####}", Convert.ToDouble(e.Value.ToString()));
            }
            catch(Exception ex)
            {

            }
        }

        private void popSelectInput_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (_rawinput != null)
                {
                    _rawinput.KeyPressed -= OnKeyPressed;
                    _rawinput.RemoveMessageFilter();
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void gvGoods_ShowingEditor(object sender, CancelEventArgs e)
        {
            try
            {
                if (!IsCasQcMng)
                {
                    _rawinput.AddMessageFilter();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "gvInputData_ShowingEditor");
            }
        }

        private void gvGoods_HiddenEditor(object sender, EventArgs e)
        {
            try
            {
                if (!IsCasQcMng)
                {
                    _rawinput.RemoveMessageFilter();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "gvGoods_HiddenEditor");
            }
        }

        private void gdGoods_ProcessGridKey(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Tab) e.Handled = true;
            }
            catch (Exception ex)
            {

            }
        }

        private void gdGoods_EditorKeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!IsCasQcMng) return;

                Debug.WriteLine($@"(gdGoods_EditorKeyDown) 1) KeyChar : {e.KeyCode}");

                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
                {
                    Debug.WriteLine($@"(gdGoods_EditorKeyDown) 2) KeyChar : {e.KeyCode}");

                    KeyPressEventArgs e2 = new KeyPressEventArgs((char)e.KeyValue);

                    gdGoods_EditorKeyPress(sender, e2);

                    if (gvGoods.FocusedColumn != null)
                    {
                        string strInspId = gvGoods.FocusedColumn.FieldName;
                        if (!strInspId.Equals("검사항목") && !strInspId.Contains("__FLAT__"))
                        {
                            Move_Next_Editable_Cell(gvGoods);
                        }
                    }
                }
                else
                {
                    Debug.WriteLine($@"(gdGoods_EditorKeyDown) 3) KeyChar : {e.KeyCode}");
                    deviceInput.ClearValue();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void gdGoods_EditorKeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!IsCasQcMng) return;

                Debug.WriteLine($@"(gdGoods_EditorKeyPress) 1) KeyChar : {e.KeyChar}");

                if (e.KeyChar != ' ')
                {
                    Debug.WriteLine($@"(gdGoods_EditorKeyPress) 2) KeyChar : {e.KeyChar}");

                    deviceInput.GetDeviceData(gvGoods, e.KeyChar);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void gvGoods_FocusedColumnChanged(object sender, FocusedColumnChangedEventArgs e)
        {
            try
            {
                showEditor(sender);
            }
            catch (Exception ex)
            {

            }
        }

        private void gvGoods_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            try
            {
                showEditor(sender);
            }
            catch (Exception ex)
            {

            }
        }

        private void showEditor(object sender)
        {
            GridView view = sender as GridView;
            view.GridControl.BeginInvoke(new MethodInvoker(() => {
                view.ShowEditor();
            }));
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