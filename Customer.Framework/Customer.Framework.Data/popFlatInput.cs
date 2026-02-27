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
using System.Diagnostics;
using RawInput_dll;

namespace Customer.Framework.Data
{
    public partial class popFlatInput : BaseFormPop
    {
        private IStepData parent = null;

        public string strDepartment = string.Empty;

        public string strLine = string.Empty;

        public string strProc = string.Empty;

        public string strGodsId = string.Empty;

        public string strInspId = string.Empty;

        public string strUsl = string.Empty;

        public string strLsl = string.Empty;

        public int dSampleCnt = 0;
        public int dSampleSize = 0;

        private double resultRound = 0;

        public DataTable dtData = null;

        public DataTable dtSource = null;

        public int CalcType = 2;

        /*
         * CalcType 1 : (a - b) / a
         * CalcType 2 : a / b
         * 
         * **/


        private readonly RawInput _rawinput;
        const bool CaptureOnlyInForeground = true;
        clsVirualDiviceInput deviceInput = new clsVirualDiviceInput();

        bool IsCasQcMng = false;

        public popFlatInput(IStepData _parent, DataTable _dtSource, string _strInspId, string _strUsl, string _strLsl, int _dSampleCnt, int _dSampleSize, bool _IsCasQcMng, RawInput __rawinput)
        {
            InitializeComponent();

            parent = _parent;
            dtSource = _dtSource;
            strInspId = _strInspId;
            strUsl = _strUsl;
            strLsl = _strLsl;
            dSampleCnt = _dSampleCnt;
            dSampleSize = _dSampleSize;
            makeTable();
            InitTitle();

            IsCasQcMng = _IsCasQcMng;

            if (!IsCasQcMng)
            {
                _rawinput = __rawinput;
                //AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
                //_rawinput = new RawInput(handle, CaptureOnlyInForeground, dtDevice);
                _rawinput.KeyPressed += OnKeyPressed;
            }
        }

        private void popStepInput_Load(object sender, EventArgs e)
        {
            Move_First_Cell(gvGoods);
        }

        private void InitTitle()
        {
            if(CalcType == 1)
            {
                lblTitle.Text = string.Format(@"● 공 식 : (A - B) / MAX(A, B)");
            }
            else
            {
                lblTitle.Text = string.Format(@"● 공 식 : A / B");
            }
        }

        private void OnKeyPressed(object sender, RawInputEventArg e)
        {
            Debug.WriteLine($@"(OnKeyPressed) 1) KeyChar : {e.KeyPressEvent.VKey}");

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

        public void refreshData(DataTable _dtSource)
        {
            dtSource = _dtSource;

            for (int i = 0; i < gvGoods.DataRowCount; i++)
            {
                DataRow[] drs = dtSource.Select(string.Format("검사항목 = '{0}'", (i + 1)));

                gvGoods.SetRowCellValue(i, "A", drs[0][string.Format("{0}__FLAT__A", strInspId)].ToString());
                gvGoods.SetRowCellValue(i, "B", drs[0][string.Format("{0}__FLAT__B", strInspId)].ToString());
            }

            gvGoods.RefreshData();
        }

        private void makeTable()
        {
            dtData = new DataTable();
            dtData.Columns.Add("SEQ", typeof(string));
            dtData.Columns.Add("Result", typeof(string));
            dtData.Columns.Add("A", typeof(string));
            dtData.Columns.Add("B", typeof(string));

            for (int i = 0; i < dSampleCnt; i++)
            {
                DataRow newrow = dtData.NewRow();

                newrow["SEQ"] = (i + 1).ToString();

                DataRow[] drs = dtSource.Select(string.Format("검사항목 = '{0}'", (i + 1)));

                if (drs != null && drs.Length > 0)
                {
                    try
                    {
                        newrow["A"] = drs[0][string.Format("{0}__FLAT__A", strInspId)].ToString();
                        newrow["B"] = drs[0][string.Format("{0}__FLAT__B", strInspId)].ToString();
                    }
                    catch (Exception ex)
                    {
                    }
                }

                dtData.Rows.Add(newrow);
            }

            gdGoods.DataSource = dtData;
            calculateStepData();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            Add();
        }

        private void Add()
        {
            Apply();

            int cnt_a = 0;
            int cnt_b = 0;
            int cnt_t = 0;

            for (int i = 0; i < dtSource.Rows.Count; i++)
            {
                if (!string.IsNullOrEmpty(dtSource.Rows[i][string.Format("{0}__FLAT__A", strInspId).ToString()].ToString())) cnt_a++;
                if (!string.IsNullOrEmpty(dtSource.Rows[i][string.Format("{0}__FLAT__B", strInspId).ToString()].ToString())) cnt_b++;
                if (!string.IsNullOrEmpty(dtSource.Rows[i][string.Format("{0}__FLAT__A", strInspId).ToString()].ToString())
                    && !string.IsNullOrEmpty(dtSource.Rows[i][string.Format("{0}__FLAT__B", strInspId).ToString()].ToString())) cnt_t++;
            }

            if(cnt_a == 0 && cnt_b == 0 && cnt_t == 0)
            {
                parent.CopyData(dtSource);
                this.Close();
                return;
            }

            if(cnt_a != cnt_t || cnt_b != cnt_t || cnt_a == 0 || cnt_b == 0)
            {
                MessageBox.Show("입력하신 데이터 수가 올바르지 않습니다.");
                return;
            }

            if (cnt_a % dSampleSize == 0 && cnt_a > 0)
            {
                parent.CopyData(dtSource);
                this.Close();
            }
            else
            {
                MessageBox.Show("시료수 만큼 데이터가 입력 되지 않았습니다");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            btnClear.PerformClick();
            this.Close();
        }

        public void Apply()
        {
            string stra = string.Empty;
            string strb = string.Empty;
            string strResult = string.Empty;
            string seq = string.Empty;

            for (int i = 0; i < gvGoods.DataRowCount; i++)
            {
                seq = gvGoods.GetRowCellValue(i, "SEQ").ToString();

                stra = gvGoods.GetRowCellValue(i, "A").ToString();
                strb = gvGoods.GetRowCellValue(i, "B").ToString();
                strResult = gvGoods.GetRowCellValue(i, "Result").ToString();

                DataRow[] drs = dtSource.Select(string.Format("검사항목 = '{0}'", (i + 1)));

                if (drs != null && drs.Length > 0)
                {
                    drs[0][string.Format("{0}__FLAT__A", strInspId)] = stra;
                    drs[0][string.Format("{0}__FLAT__B", strInspId)] = strb;
                    drs[0][string.Format("{0}", strInspId)] = strResult;
                }
            }
        }

        private void calculateStepData()
        {
            string stra = string.Empty;
            string strb = string.Empty;

            double da = 0;
            double db = 0;

            double result = 0;

            for (int i = 0; i < gvGoods.DataRowCount; i++)
            {
                stra = gvGoods.GetRowCellValue(i, "A").ToString();
                strb = gvGoods.GetRowCellValue(i, "B").ToString();

                if (string.IsNullOrEmpty(stra) || string.IsNullOrEmpty(strb))
                {
                    gvGoods.SetRowCellValue(i, "Result", "");
                }
                else
                {

                    double.TryParse(stra, out da);
                    double.TryParse(strb, out db);

                    if (CalcType == 1)
                    {
                        result = Math.Abs(da - db) / Math.Max(da, db);
                    }
                    else
                    {
                        result = da / db;
                    }
                    resultRound = Math.Round(result, DataInfo.DecimalPointData);

                    gvGoods.SetRowCellValue(i, "Result", resultRound);
                }
            }
        }

        private void gvGoods_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            try
            {
                switch (e.Column.FieldName)
                {
                    case "A":
                    case "B":
                        calculateStepData();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void Move_First_Cell(object sender)
        {
            gdGoods.Select();

            ColumnView view = sender as ColumnView;

            view.FocusedColumn = view.Columns["A"];
            view.FocusedRowHandle = 0;
            view.ShowEditor();
        }

        public void Move_Next_Editable_Cell(object sender)
        {
            ColumnView view = sender as ColumnView;

            int colHandle = view.FocusedColumn.AbsoluteIndex;
            int rowHandle = view.FocusedRowHandle;

            if(view.FocusedColumn.FieldName.Equals("A"))
            {
                view.FocusedColumn = view.Columns["B"];
                view.FocusedRowHandle = rowHandle;
                view.ShowEditor();
            }
            else
            {
                if (++rowHandle >= view.DataRowCount)
                {
                    //btnAdd.Focus();
                    view.FocusedColumn = view.Columns["A"];
                    view.FocusedRowHandle = 0;
                    view.ShowEditor();
                }
                else
                {
                    view.FocusedColumn = view.Columns["A"];
                    view.FocusedRowHandle = rowHandle;
                    view.ShowEditor();
                }
            }
        }

        private void gvGoods_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                Debug.WriteLine($@"(gvGoods_KeyUp) 1) KeyChar : {e.KeyCode}");

                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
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

                //DataRow[] usls = dtSource.Select(string.Format("검사항목 = '규격 상한'"));
                //DataRow[] lsls = dtSource.Select(string.Format("검사항목 = '규격 하한'"));

                //string usl = usls[0][string.Format("{0}", strInspId)].ToString().Replace("-", "");
                //string lsl = lsls[0][string.Format("{0}", strInspId)].ToString().Replace("-", "");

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
                    gvGoods.SetRowCellValue(i, "A", "");
                    gvGoods.SetRowCellValue(i, "B", "");
                }
                parent.ClearOneData(strInspId);

                deviceInput.ClearValue();

                Move_First_Cell(gvGoods);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            GetInspDataCurrentFocus();
        }

        private void GetInspDataCurrentFocus()
        {
            if (gdGoods.DataSource == null || gvGoods.Columns.Count < 2) return;

            GridColumn column = gvGoods.FocusedColumn;

            if (!column.FieldName.Equals("A") && !column.FieldName.Contains("B")) return;

            int focusRowhandle = gvGoods.FocusedRowHandle;

            string strInsp = gvGoods.FocusedColumn.FieldName;
            
            if (!gvGoods.IsFocusedView) return;

            gvGoods.PostEditor();

            string strValue = string.Empty;
            string strValueb = string.Empty;
            bool existsValue = true;

            string strDBValue = string.Empty;
            string strDBValueb = string.Empty;
            string trendchart = DataInfo.TrendChartOK;
            string measureno = string.Empty;
            string measurenob = string.Empty;

            int measureinfoMaxLoop = 10;

            bool isRefresh = false;

            try
            {
                DevExpress.XtraEditors.TextEdit editor = gvGoods.ActiveEditor as DevExpress.XtraEditors.TextEdit;
                if (editor != null)
                {
                    if (editor.SelectionLength > 0)
                    {
                        isRefresh = true;
                    }
                    else if (!string.IsNullOrEmpty(editor.Text))
                    {
                        isRefresh = true;
                    }
                }

                existsValue = true;

                strValue = gvGoods.GetRowCellValue(focusRowhandle, strInsp).ToString();
                if (string.IsNullOrEmpty(strValue))
                {
                    existsValue = false;
                }

                if (!existsValue || isRefresh)
                {
                    gvGoods.SetRowCellValue((int)InputGridIdx.eAverage, strInsp, "");

                }

                gvGoods.RefreshData();
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
            }
        }

        private void popFlatInput_FormClosing(object sender, FormClosingEventArgs e)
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
                if (_rawinput != null)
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
            catch(Exception ex)
            {

            }
        }

        private void gdGoods_EditorKeyDown(object sender, KeyEventArgs e)
        {
            Debug.WriteLine($@"(gdGoods_EditorKeyDown) 1) KeyChar : {e.KeyCode}");

            if (!IsCasQcMng) return;

            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                Debug.WriteLine($@"(gdGoods_EditorKeyDown) 2) KeyChar : {e.KeyCode}");

                KeyPressEventArgs e2 = new KeyPressEventArgs((char)e.KeyValue);

                gdGoods_EditorKeyPress(sender, e2);

                Move_Next_Editable_Cell(gvGoods);
            }
            else
            {
                Debug.WriteLine($@"(gdGoods_EditorKeyDown) 3) KeyChar : {e.KeyCode}");
                deviceInput.ClearValue();
            }
        }

        private void gdGoods_EditorKeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                Debug.WriteLine($@"(gdGoods_EditorKeyPress) 1) KeyChar : {e.KeyChar}");

                if (!IsCasQcMng) return;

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

        private void gvGoods_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            try
            {
                showEditor(sender);
            }
            catch(Exception ex)
            {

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

        private void showEditor(object sender)
        {
            GridView view = sender as GridView;
            view.GridControl.BeginInvoke(new MethodInvoker(() => {
                view.ShowEditor();
            }));
        }
    }
}