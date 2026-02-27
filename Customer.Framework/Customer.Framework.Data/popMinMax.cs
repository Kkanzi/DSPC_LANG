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
    public partial class popMinMax : BaseFormPop
    {
        private IStepData parent = null;

        public string strInspId = string.Empty;

        public string strUsl = string.Empty;

        public string strLsl = string.Empty;

        public int dSampleCnt = 0;
        public int dValueCnt = 0;

        private double resultRound = 0;

        public DataTable dtData = null;

        public DataTable dtSource = null;

        private readonly RawInput _rawinput;
        const bool CaptureOnlyInForeground = true;

        clsVirualDiviceInput deviceInput = new clsVirualDiviceInput();

        bool IsCasQcMng = false;

        public popMinMax(IStepData _parent, DataTable _dtSource, string _strInspId, string _strUsl, string _strLsl, int _dSampleCnt, int _dValueCnt, bool _IsCasQcMng, RawInput __rawinput)
        {
            InitializeComponent();

            parent = _parent;
            dtSource = _dtSource;
            strInspId = _strInspId;
            strUsl = _strUsl;
            strLsl = _strLsl;
            dSampleCnt = _dSampleCnt;
            dValueCnt = _dValueCnt;
            makeGridColumn();
            makeTable();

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

        private void makeGridColumn()
        {
            gvGoods.Columns.Clear();
            GridColumn colSeq = new GridColumn();
            colSeq.AppearanceCell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            colSeq.AppearanceCell.Font = new System.Drawing.Font("맑은 고딕", 17F);
            colSeq.AppearanceCell.Options.UseBackColor = true;
            colSeq.AppearanceCell.Options.UseFont = true;
            colSeq.AppearanceHeader.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            colSeq.AppearanceHeader.Options.UseFont = true;
            colSeq.AppearanceHeader.Options.UseTextOptions = true;
            colSeq.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colSeq.Caption = "no";
            colSeq.FieldName = "SEQ";
            colSeq.Name = "gdGodsName";
            colSeq.OptionsColumn.AllowEdit = false;
            colSeq.Visible = true;
            colSeq.VisibleIndex = 0;
            colSeq.Width = 58;

            gvGoods.Columns.Add(colSeq);

            for (int j = 0; j < dValueCnt; j++)
            {
                GridColumn col = new GridColumn();

                col.AppearanceCell.Font = new System.Drawing.Font("맑은 고딕", 17F);
                col.AppearanceCell.Options.UseFont = true;
                col.AppearanceHeader.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
                col.AppearanceHeader.Options.UseFont = true;
                col.AppearanceHeader.Options.UseTextOptions = true;
                col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                col.Caption = $@"측정값{(j + 1)}";
                col.FieldName = $@"v{(j + 1)}";
                col.Name = $@"v{(j + 1)}";
                col.Visible = true;
                col.VisibleIndex = 1;
                col.Width = 148;

                gvGoods.Columns.Add(col);
            }

            GridColumn colMax = new GridColumn();
            colMax.AppearanceCell.Font = new System.Drawing.Font("맑은 고딕", 17F);
            colMax.AppearanceCell.Options.UseFont = true;
            colMax.AppearanceHeader.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            colMax.AppearanceHeader.Options.UseFont = true;
            colMax.AppearanceHeader.Options.UseTextOptions = true;
            colMax.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colMax.Caption = "최대";
            colMax.FieldName = "MaxValue";
            colMax.Name = "colMax";
            colMax.Visible = true;
            colMax.OptionsColumn.AllowEdit = false;
            colMax.VisibleIndex = 1;
            colMax.Width = 148;
            gvGoods.Columns.Add(colMax);

            GridColumn colMin = new GridColumn();
            colMin.AppearanceCell.Font = new System.Drawing.Font("맑은 고딕", 17F);
            colMin.AppearanceCell.Options.UseFont = true;
            colMin.AppearanceHeader.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            colMin.AppearanceHeader.Options.UseFont = true;
            colMin.AppearanceHeader.Options.UseTextOptions = true;
            colMin.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colMin.Caption = "최소";
            colMin.FieldName = "MinValue";
            colMin.Name = "colMin";
            colMin.OptionsColumn.AllowEdit = false;
            colMin.Visible = true;
            colMin.VisibleIndex = 1;
            colMin.Width = 148;
            gvGoods.Columns.Add(colMin);

            GridColumn colResult = new GridColumn();
            colResult.AppearanceCell.Font = new System.Drawing.Font("맑은 고딕", 17F);
            colResult.AppearanceCell.Options.UseFont = true;
            colResult.AppearanceHeader.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            colResult.AppearanceHeader.Options.UseFont = true;
            colResult.AppearanceHeader.Options.UseTextOptions = true;
            colResult.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colResult.Caption = "결과";
            colResult.FieldName = "Result";
            colResult.Name = "gridColumn3";
            colResult.Visible = true;
            colResult.VisibleIndex = 1;
            colResult.Width = 148;

            gvGoods.Columns.Add(colResult);
        }

        private void makeTable()
        {
            dtData = new DataTable();
            dtData.Columns.Add("SEQ", typeof(string));
            dtData.Columns.Add("Result", typeof(string));
            dtData.Columns.Add("MaxValue", typeof(string));
            dtData.Columns.Add("MinValue", typeof(string));

            for(int j = 0; j < dValueCnt; j++)
            {
                dtData.Columns.Add($@"v{(j+1)}", typeof(string));
            }

            for (int i = 0; i < dSampleCnt; i++)
            {
                DataRow newrow = dtData.NewRow();

                newrow["SEQ"] = (i + 1).ToString();

                DataRow[] drs = dtSource.Select(string.Format("검사항목 = '{0}'", (i + 1)));

                if (drs != null && drs.Length > 0)
                {
                    try
                    {
                        for (int j = 0; j < dValueCnt; j++)
                        {
                            newrow[$@"v{(j + 1)}"] = drs[0][$@"{strInspId}__FLAT__v{(j + 1)}"].ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }

                dtData.Rows.Add(newrow);
            }

            gdGoods.DataSource = dtData;
            calculateMinMaxData();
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

                    for (int j = 0; j < dValueCnt; j++)
                    {
                        drs[0][$@"{strInspId}__FLAT__v{(j + 1)}"] = gvGoods.GetRowCellValue(i, $@"v{(j + 1)}").ToString();
                    }
                }
            }
        }

        private void calculateMinMaxData()
        {
            bool bResult = false;

            string strValue = string.Empty;

            double dValue = 0;
            double result = 0;
            double max = 0;
            double min = 0;

            for (int i = 0; i < gvGoods.DataRowCount; i++)
            {
                max = 0;
                min = 0;

                bResult = false;

                List<double> values = new List<double>();

                for (int j = 0; j < dValueCnt; j++)
                {
                    try
                    {
                        strValue = gvGoods.GetRowCellValue(i, $@"v{(j + 1)}").ToString();

                        bResult = double.TryParse(strValue, out dValue);

                        if (bResult)
                        {
                            values.Add(dValue);
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }

                if (values.Count > 0)
                {
                    //try
                    //{
                        max = values.Max();
                        min = values.Min();

                        result = max - min;

                        resultRound = Math.Round(result, DataInfo.DecimalPointData);

                    gvGoods.SetRowCellValue(i, "MaxValue", max);
                    gvGoods.SetRowCellValue(i, "MinValue", min);
                    gvGoods.SetRowCellValue(i, "Result", resultRound);
                    //}
                    //catch (Exception ex)
                    //{

                    //}
                }
            }
        }

        private void gvGoods_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            try
            {
                if (e.Column.FieldName == "SEQ"
                    || e.Column.FieldName == "Result"
                    || e.Column.FieldName == "MaxValue"
                    || e.Column.FieldName == "MinValue"
                  )
                    return;

                calculateMinMaxData();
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

            view.FocusedColumn = view.Columns["v1"];
            view.FocusedRowHandle = 0;
            view.ShowEditor();
        }

        public void Move_Next_Editable_Cell(object sender)
        {
            ColumnView view = sender as ColumnView;

            int colHandle = view.FocusedColumn.AbsoluteIndex;
            int rowHandle = view.FocusedRowHandle;


            if(view.FocusedColumn.FieldName.Equals("SEQ"))
            {

            }
            else if(view.FocusedColumn.FieldName.Equals("Result"))
            {

            }
            else if (view.FocusedColumn.FieldName.Equals($@"v{dValueCnt}"))
            {
                if (++rowHandle >= view.DataRowCount)
                {
                    view.FocusedColumn = view.Columns["v1"];
                    view.FocusedRowHandle = 0;
                    view.ShowEditor();
                }
                else
                {
                    view.FocusedColumn = view.Columns["v1"];
                    view.FocusedRowHandle = rowHandle;
                    view.ShowEditor();
                }
            }
            else
            {
                string fieldindex = string.Empty;
                int index = 1;
                try
                {
                    bool rst = int.TryParse(view.FocusedColumn.FieldName[1].ToString(), out index);
                    if (rst)
                        index++;
                    else
                        index = 1;

                    view.FocusedColumn = view.Columns[$@"v{index}"];
                    view.FocusedRowHandle = rowHandle;
                    view.ShowEditor();
                }
                catch
                {

                }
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
                    for (int j = 0; j < dValueCnt; j++)
                    {
                        gvGoods.SetRowCellValue(i, $@"v{(j + 1)}", "");
                    }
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

        private void gvGoods_FocusedColumnChanged(object sender, FocusedColumnChangedEventArgs e)
        {
            GridView view = sender as GridView;

            int colHandle = view.FocusedColumn.AbsoluteIndex;
            int rowHandle = view.FocusedRowHandle;

            if (view.FocusedColumn.FieldName.Equals("MaxValue"))
            {
                if (++rowHandle >= view.DataRowCount)
                {
                    view.FocusedColumn = view.Columns["v1"];
                    view.FocusedRowHandle = 0;
                    view.ShowEditor();
                }
                else
                {
                    view.FocusedColumn = view.Columns["v1"];
                    view.FocusedRowHandle = rowHandle;
                    view.ShowEditor();
                }
            }
            else
            {
                view.ShowEditor();
            }

            try
            {
                showEditor(sender);
            }
            catch (Exception ex)
            {

            }
        }

        private void popMinMax_FormClosing(object sender, FormClosingEventArgs e)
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
    }
}