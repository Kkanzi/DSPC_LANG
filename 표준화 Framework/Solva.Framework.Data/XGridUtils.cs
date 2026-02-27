using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System.ComponentModel;

namespace Solva.Framework.Data
{
    public class XGridUtils
    {
        static public string ClipboardDataText()
        {
            IDataObject iData = Clipboard.GetDataObject();
            if (iData == null) return "";

            if (iData.GetDataPresent(DataFormats.Text))
                return (string)iData.GetData(DataFormats.Text);
            return "";
        }

        #region ContextMenu

        // 그리드뷰의 설정을 저장
        public static void DevGrid_SaveLayOutView(string FormName, GridView gView)
        {
            string tmpLayOut = Path.GetTempFileName();
            gView.SaveLayoutToXml(tmpLayOut);

            byte[] data = null;
            FileInfo fInfo = new FileInfo(tmpLayOut);
            long numBytes = fInfo.Length;

            FileStream fs = new FileStream(tmpLayOut, FileMode.Open, FileAccess.Read);
            BinaryReader br = new BinaryReader(fs);
            data = br.ReadBytes((int)numBytes);
            br.Close();
            fs.Close();

            fInfo.Delete();
        }

        // 저장된 그리드뷰의 설정값을 불러옴
        public static void DevGrid_LoadLayOutView(string FormName, GridView gView)
        {
            string tmpLayOut = Path.GetTempFileName();

            gView.ActiveFilterEnabled = true;
            gView.OptionsFilter.AllowFilterEditor = true;
            gView.OptionsFilter.DefaultFilterEditorView = DevExpress.XtraEditors.FilterEditorViewMode.Visual;
            gView.OptionsView.ShowAutoFilterRow = true;
        }

        // 저장된 그리드뷰의 설정값을 불러옴
        public static void DevBandedGrid_LoadLayOutView(string FormName, BandedGridView gView)
        {
            string tmpLayOut = Path.GetTempFileName();
        }

        // 저장된 그리드뷰의 설정값을 삭제
        public static void DevGrid_InitLayOutView(string FormName, GridView gView)
        {
        }

        // 마지막 row에 row 추가(한줄)
        //  추가시 crud 컬럼 C로 세팅
        public static void DevGrid_AddRow(GridControl xGrid, XGridRowInfo xInfo)
        {
            DevGrid_AddRow(xGrid, 1, xInfo);
        }

        // 마지막에 복수개의 row 추가
        //  추가시 crud 컬럼 C로 세팅
        public static void DevGrid_AddRow(GridControl xGrid, int RowCnt, XGridRowInfo xInfo)
        {
            GridView gView = (GridView)xGrid.MainView;
            int[] pos = gView.GetSelectedRows();
            if (pos.Length == 0)
            {
                pos = new int[1];
                pos[0] = 0;
            }

            DataTable dt = (DataTable)xGrid.DataSource;
            if (dt == null) return;

            for (int j = 0; j < RowCnt; j++)
            {
                DataRow row = dt.NewRow();
                if (xInfo.CudChar != null && xInfo.CudChar != "")
                    row[xInfo.CudChar] = "C";
                dt.Rows.Add(row);
            }
            gView.FocusedRowHandle = gView.GetRowHandle(pos[pos.Length - 1]);
        }
        
        // row 중간에 row 추가
        // 추가시 crud 컬럼 C로 세팅
        public static void DevGrid_InsertRow(GridControl xGrid, XGridRowInfo xInfo)
        {
            DevGrid_InsertRow(xGrid, 1, xInfo);
        }
        
        //  row 중간에 복수row 추가
        //  추가시 crud 컬럼 C로 세팅
        static public void DevGrid_InsertRow(GridControl xGrid, int InsertCnt, XGridRowInfo xInfo)
        {
            GridView gView = (GridView)xGrid.MainView;
            int[] pos = gView.GetSelectedRows();

            if (pos.Length <= 0 || pos[0] < 0) return;
            
            DataTable dt = (DataTable)xGrid.DataSource;
            if (dt == null) return;

            for (int j = 0; j < InsertCnt; j++)
            {
                DataRow row = dt.NewRow();
                if (xInfo.CudChar != null && xInfo.CudChar != "")
                    row[xInfo.CudChar] = "C";
                dt.Rows.InsertAt(row, pos[0]);
            }

            gView.FocusedRowHandle = gView.GetRowHandle(pos[0]);
        }
        
        // 선택된 Row에 대해서 편집모드로 변경(조회된 입력데이타)
        public static void DevGrid_EditRow(GridView gView, XGridRowInfo xInfo)
        {

            int[] sel_row = gView.GetSelectedRows();
            for (int i = 0; i < sel_row.Length; i++)
            {
                if (gView.GetRowCellValue(sel_row[i], xInfo.CudChar) == DBNull.Value || (string)(gView.GetRowCellValue(sel_row[i], xInfo.CudChar)) == "" || (string)(gView.GetRowCellValue(sel_row[i], xInfo.CudChar)) == "D")
                {
                    gView.SetRowCellValue(sel_row[i], xInfo.CudChar, "U");

                }
                else if ((string)(gView.GetRowCellValue(sel_row[i], xInfo.CudChar)) == "U")
                {
                    gView.SetRowCellValue(sel_row[i], xInfo.CudChar, "");
                }
            }
        }

        // 추가된 행에 대해서 또는 수정모드로 변경된 행에 대해서 삭제하거나 초기모드로 crud를 변경
        public static void DevGrid_CancelRow(GridView gView, XGridRowInfo xInfo)
        {
            int[] sel_row = gView.GetSelectedRows();
            for (int i = 0; i < sel_row.Length; i++)
            {
                if (gView.GetRowCellValue(sel_row[i], xInfo.CudChar) == DBNull.Value || (string)(gView.GetRowCellValue(sel_row[i], xInfo.CudChar)) == "U" || (string)(gView.GetRowCellValue(sel_row[i], xInfo.CudChar)) == "D")
                {
                    gView.SetRowCellValue(sel_row[i], xInfo.CudChar, "");
                }
                else if ((string)(gView.GetRowCellValue(sel_row[i], xInfo.CudChar)) == "C")
                {
                    gView.DeleteRow(sel_row[i]);
                }
            }
        }

        // 선택된 행을 삭제
        // crud가 ""인 경우에 대해서 crud를 D로 표기하고 추가된(C)행에 대해서는 삭제
        public static void DevGrid_DeleteRow(GridView gView, XGridRowInfo xInfo)
        {
            int[] sel_row = gView.GetSelectedRows();
            for (int i = 0; i < sel_row.Length; i++)
            {
                if (gView.GetRowCellValue(sel_row[i], xInfo.CudChar) == DBNull.Value || (string)(gView.GetRowCellValue(sel_row[i], xInfo.CudChar)) == "")
                {
                    gView.SetRowCellValue(sel_row[i], xInfo.CudChar, "D");
                }
                else if ((string)(gView.GetRowCellValue(sel_row[i], xInfo.CudChar)) == "D")
                {
                    gView.SetRowCellValue(sel_row[i], xInfo.CudChar, "");
                }
                else if ((string)(gView.GetRowCellValue(sel_row[i], xInfo.CudChar)) == "C")
                {
                    gView.DeleteRow(sel_row[i]);
                }
            }
        }

        // 선택된 행을 복사하기 위해서 잘라내기함.
        // crud "","U" 인경우에는 "D"로 플래그를 변경함.
        // crud "C"인경우는 행을 삭제함.
        public static void DevGrid_CutRow(GridView gView, XGridRowInfo xInfo)
        {
            int[] sel_row = gView.GetSelectedRows();
            for (int i = 0; i < sel_row.Length; i++)
            {
                if (gView.GetRowCellValue(sel_row[i], xInfo.CudChar) == DBNull.Value || (string)(gView.GetRowCellValue(sel_row[i], xInfo.CudChar)) == "" || (string)(gView.GetRowCellValue(sel_row[i], xInfo.CudChar)) == "U")
                {
                    gView.SetRowCellValue(sel_row[i], xInfo.CudChar, "D");
                }
                else if ((string)(gView.GetRowCellValue(sel_row[i], xInfo.CudChar)) == "C")
                {
                    gView.DeleteRow(sel_row[i]);
                }
            }
        }

        // 선택된 행을 복사함.(클립보드로 이동)
        public static void DevGrid_Copy(GridView gView)
        {
            if (gView.SelectedRowsCount == 0) return;
            int[] sel_row = gView.GetSelectedRows();
            DataTable dt = gView.GridControl.DataSource as DataTable;
            if (dt == null) return;

            string _ClipText = string.Empty;
            for (int _row = 0; _row < sel_row.Length; _row++)
            {
                for (int _col = 0; _col < gView.Columns.Count; _col++)
                {
                    if (_col > 0) _ClipText += "\t";
                    _ClipText += gView.GetRowCellValue(sel_row[_row], gView.Columns[_col]);
                }
                _ClipText += "\n";
            }

            Clipboard.Clear();
            Clipboard.SetData(System.Windows.Forms.DataFormats.Text, _ClipText);
        }

        // 선택된 행을 복사한 후 행을 삭제처리함.
        public static void DevGrid_Cut(GridView gView, XGridRowInfo xInfo)
        {
            if (gView.SelectedRowsCount == 0) return;
            int[] sel_row = gView.GetSelectedRows();
            
            DataTable dt = gView.GridControl.DataSource as DataTable;
            if (dt == null) return;

            string _ClipText = string.Empty;
            for (int _row = 0; _row < sel_row.Length; _row++)
            {
                for (int _col = 0; _col < gView.Columns.Count; _col++)
                {
                    if (_col > 0)
                        _ClipText += "\t";
                    _ClipText += gView.GetRowCellValue(sel_row[_row], gView.Columns[_col]);
                }
                _ClipText += "\n";
            }

            Clipboard.Clear();
            Clipboard.SetData(System.Windows.Forms.DataFormats.Text, _ClipText);

            DevGrid_CutRow(gView, xInfo);
        }

        // 복사한 행을 붙여넣기 함.
        public static void DevGrid_Paste(GridView gView, XGridRowInfo xInfo)
        {
            string _ClipData = ClipboardDataText();
            DataTable dt = gView.GridControl.DataSource as DataTable;

            if (dt == null) return;

            int[] sel_row = gView.GetSelectedRows();
            if (sel_row.Length == 0)
            {
                sel_row = new int[1];
                sel_row[0] = 0;
            }
            string[] _data = _ClipData.Split('\n');
            if (_data.Length < 1) return;
            foreach (string _row in _data)
            {
                //AddRow(row);
                if (_row.Length > 0)
                {
                    string[] _rowData = _row.Split(new char[] { '\r', '\x09' });

                    DataRow dr = dt.NewRow();
                    for (int i = 0; i < gView.Columns.Count; i++)
                    //                    for (int i = 0; i < _rowData.Length; i++)
                    {
                        if (i >= gView.Columns.Count)
                            break;
                        if (i < _rowData.Length && i < dt.Columns.Count)
                        {
                            if (!string.IsNullOrEmpty(gView.Columns[i].FieldName))
                            {
                                try
                                {
                                    dr[gView.Columns[i].FieldName] = _rowData[i];
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                    }
                    if (xInfo.CudChar != "")
                        dr[xInfo.CudChar] = "C";
                    dt.Rows.InsertAt(dr, sel_row[0]++);
                }
            }
        }

        #endregion ContextMenu

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 기본 컬럼 속성을 추가해주는 것만 추려놓은 것임
        private static GridColumn DevGrid_Add_Cell(DevExpress.XtraGrid.Views.Grid.GridView gView, GridColumn col, string grdColName, string grdCaption)
        {
            col.Name = grdColName;
            col.FieldName = grdColName;
            col.Caption = grdCaption;

            if (gView.Columns[grdColName] == null)
                gView.Columns.Add(col);
            col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;

            return col;
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static GridColumn DevGrid_Add_Cell(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, int grdWidth, int grdIndex)
        {
            return DevGrid_Add_Cell(gList, grdColName, grdCaption, grdVisible, true, false, grdWidth, grdIndex);
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static GridColumn DevGrid_Add_Cell(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, int grdWidth, int grdIndex, System.Drawing.Font pFont)
        {
            return DevGrid_Add_Cell(gList, grdColName, grdCaption, grdVisible, true, false, grdWidth, grdIndex, pFont);
        }
        
        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static GridColumn DevGrid_Add_Cell(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex)
        {
            return DevGrid_Add_Cell(gList, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, DevExpress.Utils.FormatType.None, "");
        }
        
        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static GridColumn DevGrid_Add_Cell(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, HorzAlignment pAlign)
        {
            return DevGrid_Add_Cell(gList, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, DevExpress.Utils.FormatType.None, "", new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular), pAlign);
        }
        
        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static GridColumn DevGrid_Add_Cell(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, System.Drawing.Font pFont)
        {
            return DevGrid_Add_Cell(gList, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, DevExpress.Utils.FormatType.None, "", pFont);
        }
        
        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static GridColumn DevGrid_Add_Cell(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, DevExpress.Utils.FormatType colFormatType, string colFormatString)
        {
            return DevGrid_Add_Cell(gList, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, colFormatType, colFormatString);
        }
        
        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        static public GridColumn DevGrid_Add_Cell(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, DevExpress.Utils.FormatType colFormatType, string colFormatString, System.Drawing.Font pFont)
        {
            return DevGrid_Add_Cell(gList, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, colFormatType, colFormatString, pFont);
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static GridColumn DevGrid_Add_Cell(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, Boolean grdFixedWidth, Boolean grdAllowSize, int grdWidth, int grdIndex, DevExpress.Utils.FormatType colFormatType, string colFormatString)
        {
            return DevGrid_Add_Cell(gList, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, colFormatType, colFormatString, new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular));
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static GridColumn DevGrid_Add_Cell(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, Boolean grdFixedWidth, Boolean grdAllowSize, int grdWidth, int grdIndex, DevExpress.Utils.FormatType colFormatType, string colFormatString, System.Drawing.Font pFont)
        {
            return DevGrid_Add_Cell(gList, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, colFormatType, colFormatString, new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular), HorzAlignment.Near);
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static GridColumn DevGrid_Add_Cell(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, Boolean grdFixedWidth, Boolean grdAllowSize, int grdWidth, int grdIndex, DevExpress.Utils.FormatType colFormatType, string colFormatString, System.Drawing.Font pFont, HorzAlignment pAlign)
        {
            GridView gView = gList.MainView as GridView;
            //GridColumn col = gView.Columns[grdCol];
            GridColumn col = new GridColumn();
            DevGrid_Add_Cell(gView, col, grdColName, grdCaption);

            col.OptionsColumn.AllowEdit = grdEdit;
            col.OptionsColumn.FixedWidth = grdFixedWidth;
            col.OptionsColumn.AllowSize = grdAllowSize;
            col.OptionsColumn.ReadOnly = grdReadOnly;
            col.AppearanceCell.BackColor = Color.Transparent;
            col.VisibleIndex = grdIndex;
            col.Width = grdWidth;
            col.AppearanceCell.Font = pFont;

            //헤더는 센터로 고정
            col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            col.AppearanceCell.TextOptions.HAlignment = pAlign;

            if (colFormatType != FormatType.None)
            {
                if (colFormatType == DevExpress.Utils.FormatType.Numeric)
                {
                    col.DisplayFormat.FormatType = colFormatType;
                    col.DisplayFormat.FormatString = colFormatString;
                    DevExpress.XtraEditors.Repository.RepositoryItemTextEdit txt = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
                    txt.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
                    txt.Mask.UseMaskAsDisplayFormat = true;
                    col.ColumnEdit = txt;
                }
                if (colFormatType == DevExpress.Utils.FormatType.DateTime)
                {
                    DevExpress.XtraEditors.Repository.RepositoryItemDateEdit txt = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();

                    txt.EditMask = colFormatString;
                    txt.DisplayFormat.FormatString = colFormatString;
                    col.ColumnEdit = txt;
                    col.DisplayFormat.FormatType = colFormatType;
                    col.DisplayFormat.FormatString = colFormatString;
                }
                if (colFormatType == DevExpress.Utils.FormatType.Custom)
                {
                    col.DisplayFormat.FormatType = colFormatType;
                    col.DisplayFormat.FormatString = colFormatString;
                    DevExpress.XtraEditors.Repository.RepositoryItemTextEdit txt = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
                    txt.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Custom;
                    txt.Mask.UseMaskAsDisplayFormat = true;
                    col.ColumnEdit = txt;
                }
            }
            else
            {
                DevExpress.XtraEditors.Repository.RepositoryItemTextEdit txt = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
                txt.AllowNullInput = DefaultBoolean.True;
                txt.Validating += new CancelEventHandler(DevGrid_TextBox_Validating);
                col.ColumnEdit = txt;
            }
            
            col.Visible = grdVisible;

            return col;
        }

        private static void DevGrid_TextBox_Validating(object sender, CancelEventArgs e)
        {
            DevExpress.XtraEditors.TextEdit control = sender as DevExpress.XtraEditors.TextEdit;
            if (string.IsNullOrEmpty(control.EditValue.ToString()))
            {
                control.EditValue = null;
            }
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 체크박스칼럼 속성을 추가해줌
        public static GridColumn DevGrid_Add_CheckBox(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, object[] grdValue)
        {

            GridView gView = gList.MainView as GridView;
            GridColumn col = new GridColumn();
            DevGrid_Add_Cell(gView, col, grdColName, grdCaption);

            col.OptionsColumn.AllowEdit = grdEdit;
            col.OptionsColumn.FixedWidth = true;
            col.OptionsColumn.AllowSize = true;
            col.OptionsColumn.ReadOnly = grdReadOnly;
            col.AppearanceCell.BackColor = Color.Transparent;
            col.VisibleIndex = grdIndex;
            col.Width = grdWidth;
            col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;

            //checkbox property
            DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit chk = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();

            chk.NullText = "";
            chk.ValueChecked = grdValue[0];
            chk.ValueUnchecked = grdValue[1];
            chk.ValueGrayed = grdValue[2];

            gList.RepositoryItems.Add(chk);
            col.ColumnEdit = chk;
            col.UnboundType = DevExpress.Data.UnboundColumnType.Boolean;
            col.Visible = grdVisible;

            return col;
        }

        // 콤보박스타입 컬럼 추가
        public static GridColumn DevGrid_Add_DropDownBox(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, DataTable dt)
        {
            return DevGrid_Add_DropDownBox(gList, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, grdWidth, grdIndex, dt, new System.Drawing.Font("맑은 고딕", 10F, FontStyle.Regular));
        }

        // 콤보박스타입 컬럼 추가
        public static GridColumn DevGrid_Add_DropDownBox(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, DataTable dt, System.Drawing.Font pFont)
        {

            GridView gView = gList.MainView as GridView;
            GridColumn col = new GridColumn();
            DevGrid_Add_Cell(gView, col, grdColName, grdCaption);

            col.OptionsColumn.AllowEdit = grdEdit;
            col.OptionsColumn.FixedWidth = true;
            col.OptionsColumn.AllowSize = true;
            col.OptionsColumn.ReadOnly = grdReadOnly;
            col.AppearanceCell.BackColor = Color.Transparent;
            col.VisibleIndex = grdIndex;
            col.Width = grdWidth;
            col.AppearanceCell.Font = pFont;
            // dropdown box(combo box)-->> code name
            //// DevExpress.XtraEditors.GridLookUpEdit gLookup = new DevExpress.XtraEditors.GridLookUpEdit();

            RepositoryItemLookUpEdit mLookup = new RepositoryItemLookUpEdit();

            mLookup.DisplayMember = dt.Columns[1].ColumnName;
            mLookup.NullText = "";
            mLookup.ValueMember = dt.Columns[0].ColumnName;
            //mLookup.Columns["code"].Visible = false;
            //mLookup.Columns["name"].Caption = grdCaption;
            //       mLookup.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(grdCol, 0, grdCaption));
            mLookup.DataSource = dt;
            col.ColumnEdit = mLookup;
            col.Visible = grdVisible;

            return col;
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static GridColumn DevGrid_Add_Button(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, int grdWidth, int grdIndex)
        {
            return DevGrid_Add_Button(gList, grdColName, grdCaption, grdVisible, true, false, grdWidth, grdIndex);
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static GridColumn DevGrid_Add_Button(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex)
        {
            return DevGrid_Add_Button(gList, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex);
        }
        
        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트버튼타입 칼럼 속성을 추가해줌
        public static GridColumn DevGrid_Add_Button(GridControl gList, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, Boolean grdFixedWidth, Boolean grdAllowSize, int grdWidth, int grdIndex)
        {
            GridView gView = gList.MainView as GridView;
            //GridColumn col = gView.Columns[grdCol];
            GridColumn col = new GridColumn();
            DevGrid_Add_Cell(gView, col, grdColName, grdCaption);

            // Form frm = (Form)(gList.Parent);

            col.OptionsColumn.AllowEdit = grdEdit;
            col.OptionsColumn.FixedWidth = grdFixedWidth;
            col.OptionsColumn.AllowSize = grdAllowSize;
            col.OptionsColumn.ReadOnly = grdReadOnly;
            col.AppearanceCell.BackColor = Color.Transparent;
            col.VisibleIndex = grdIndex;
            col.Width = grdWidth;

            DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit txt = new RepositoryItemButtonEdit();
            txt.ButtonsStyle = BorderStyles.Style3D;
            txt.Name = grdColName;
            // txt.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(Evnt);
            col.ColumnEdit = txt;
            col.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;
            col.Visible = grdVisible;

            return col;
        }

        // 그리드의 내부 정의 속성 클래스를 검색 반환
        public static XGridRowInfo GetDevGridxGridRowInfo(List<XGridRowInfo> ListOfxGridRowInfo, string GridName)
        {
            foreach (XGridRowInfo Info in ListOfxGridRowInfo)
            {
                if (Info.GridName == GridName)
                {
                    return Info;
                }
            }
            return null;
        }
        
        // DevExpress GridView의 CRUD속성 칼럼 이름을 반환
        public static string GetDevGridCrud(List<XGridRowInfo> ListOfxGridRowInfo, string GridName)
        {
            foreach (XGridRowInfo Info in ListOfxGridRowInfo)
            {
                if (Info.GridName == GridName)
                {
                    return Info.CudChar;
                }
            }
            return string.Empty;
        }
        
        // DevExpress GridView의 CRUD속성 칼럼 이름을 세팅
        public static void SetDevGridCrud(List<XGridRowInfo> ListOfxGridRowInfo, string GridName, string crud)
        {
            foreach (XGridRowInfo Info in ListOfxGridRowInfo)
            {
                if (Info.GridName == GridName)
                {
                    Info.CudChar = crud;
                }
            }
        }

        public static void SetDevGridBackColor(List<XGridRowInfo> ListOfxGridRowInfo, string GridName, System.Drawing.Color pColor)
        {
            foreach (XGridRowInfo Info in ListOfxGridRowInfo)
            {
                if (Info.GridName == GridName)
                {
                    Info.BaseBackColor = pColor;
                }
            }
        }

        public static void SetDevGrid_CU_BackColor(List<XGridRowInfo> ListOfxGridRowInfo, string GridName, System.Drawing.Color pColor)
        {
            foreach (XGridRowInfo Info in ListOfxGridRowInfo)
            {
                if (Info.GridName == GridName)
                {
                    Info.CreateUpdateBackColor = pColor;
                }
            }
        }

        public static void SetDevGrid_D_BackColor(List<XGridRowInfo> ListOfxGridRowInfo, string GridName, System.Drawing.Color pColor)
        {
            foreach (XGridRowInfo Info in ListOfxGridRowInfo)
            {
                if (Info.GridName == GridName)
                {
                    Info.DeleteBackColor = pColor;
                }
            }
        }

        // DevGrid의 초기화세팅
        public static void InitDevGrid(GridControl gList, DataTable dt)
        {
            InitDevGrid(gList, dt, false, false, false, true, GridMultiSelectMode.RowSelect);
        }

        // DevGrid의 초기화세팅
        public static void InitDevGridBanded(GridControl gList, DataTable dt)
        {
            InitDevGridBanded(gList, dt, false, false, false, true, GridMultiSelectMode.RowSelect);
        }

        // DevGrid의 초기화세팅
        public static void InitDevGridBanded(GridControl gList, BandedGridView gView, DataTable dt)
        {
            InitDevGridBanded(gList, gView, dt, false, false, false, true, GridMultiSelectMode.RowSelect);
        }

        // DevGrid의 초기화세팅
        public static void InitDevGrid(GridControl gList, DataTable dt, Boolean pShowAutoFilterRow, Boolean pColumnAutoWidth, Boolean pRowAutoHeight)
        {
            InitDevGrid(gList, dt, pShowAutoFilterRow, pColumnAutoWidth, pRowAutoHeight, true, GridMultiSelectMode.RowSelect);
        }

        // DevGrid의 초기화세팅
        public static void InitDevGridBanded(GridControl gList, DataTable dt, Boolean pShowAutoFilterRow, Boolean pColumnAutoWidth, Boolean pRowAutoHeight)
        {
            InitDevGridBanded(gList, dt, pShowAutoFilterRow, pColumnAutoWidth, pRowAutoHeight, true, GridMultiSelectMode.RowSelect);
        }

        // DevGrid의 초기화세팅
        public static void InitDevGridBanded(GridControl gList, BandedGridView gView, DataTable dt, Boolean pShowAutoFilterRow, Boolean pColumnAutoWidth, Boolean pRowAutoHeight)
        {
            InitDevGridBanded(gList, gView, dt, pShowAutoFilterRow, pColumnAutoWidth, pRowAutoHeight, true, GridMultiSelectMode.RowSelect);
        }
        
        // DevGrid의 초기화세팅
        public static void InitDevGrid(GridControl gList, DataTable dt, Boolean pShowAutoFilterRow, Boolean pColumnAutoWidth, Boolean pRowAutoHeight, Boolean bGridEdit, GridMultiSelectMode _SelectionMode)
        {
            DevExpress.XtraGrid.Views.Grid.GridView gView = new GridView();
            gList.ViewCollection.Clear();
            gList.ViewCollection.Add(gView);
            gView.Name = "gView";
            gList.MainView = gView;

            gView.GridControl = gList;
            gView.OptionsView.ShowAutoFilterRow = pShowAutoFilterRow;
            gView.OptionsView.ColumnAutoWidth = pColumnAutoWidth;
            gView.OptionsSelection.MultiSelect = true;
            gView.OptionsSelection.MultiSelectMode = _SelectionMode;
            gView.OptionsView.HeaderFilterButtonShowMode = FilterButtonShowMode.Default;
            gView.OptionsView.ShowFilterPanelMode = ShowFilterPanelMode.Default;
            gView.ColumnPanelRowHeight = 35;

            gList.DataSource = dt;
            gView.Columns.Clear();
            gView.OptionsBehavior.Editable = bGridEdit;
        }

        // DevGrid의 초기화세팅
        public static void InitDevGridBanded(GridControl gList, DataTable dt, Boolean pShowAutoFilterRow, Boolean pColumnAutoWidth, Boolean pRowAutoHeight, Boolean bGridEdit, GridMultiSelectMode _SelectionMode)
        {
            DevExpress.XtraGrid.Views.BandedGrid.BandedGridView gView = new BandedGridView();
            gList.ViewCollection.Clear();
            gList.ViewCollection.Add(gView);
            gView.Name = "gView";
            gList.MainView = gView;

            gView.GridControl = gList;
            gView.OptionsView.ShowAutoFilterRow = pShowAutoFilterRow;
            gView.OptionsView.ColumnAutoWidth = pColumnAutoWidth;
            gView.OptionsSelection.MultiSelect = true;
            gView.OptionsSelection.MultiSelectMode = _SelectionMode;
            gView.OptionsView.HeaderFilterButtonShowMode = FilterButtonShowMode.Default;
            gView.OptionsView.ShowFilterPanelMode = ShowFilterPanelMode.Never;//하단의 필터판넬 show property 
            gView.ColumnPanelRowHeight = 35;

            gList.DataSource = dt;
            gView.Columns.Clear();
            gView.OptionsBehavior.Editable = bGridEdit;
            //gView.OptionsBehavior.CopyToClipboardWithColumnHeaders = false;  //엑셀다운로드시에는 true로 해야할 것.
        }

        // DevGrid의 초기화세팅
        public static void InitDevGridBanded(GridControl gList, DevExpress.XtraGrid.Views.BandedGrid.BandedGridView gView, DataTable dt, Boolean pShowAutoFilterRow, Boolean pColumnAutoWidth, Boolean pRowAutoHeight, Boolean bGridEdit, GridMultiSelectMode _SelectionMode)
        {
            //gView = new BandedGridView();
            gList.ViewCollection.Clear();
            gList.ViewCollection.Add(gView);
            gView.Name = "gView";
            gList.MainView = gView;

            gView.GridControl = gList;
            gView.OptionsView.ShowAutoFilterRow = pShowAutoFilterRow;
            gView.OptionsView.ColumnAutoWidth = pColumnAutoWidth;
            gView.OptionsSelection.MultiSelect = true;
            gView.OptionsSelection.MultiSelectMode = _SelectionMode;
            gView.OptionsView.HeaderFilterButtonShowMode = FilterButtonShowMode.Default;
            gView.OptionsView.ShowFilterPanelMode = ShowFilterPanelMode.Never;//하단의 필터판넬 show property 
            gView.ColumnPanelRowHeight = 35;

            gList.DataSource = dt;
            gView.Bands.Clear();
            gView.Columns.Clear();
            gView.OptionsBehavior.Editable = bGridEdit;
            //gView.OptionsBehavior.CopyToClipboardWithColumnHeaders = false;  //엑셀다운로드시에는 true로 해야할 것.
        }


        #region Banded Grid 관련

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 기본 컬럼 속성을 추가해주는 것만 추려놓은 것임
        private static void DevBandedGrid_Add_Cell(DevExpress.XtraGrid.Views.BandedGrid.BandedGridView gView, BandedGridColumn col, GridBand gbBand, string grdColName, string grdCaption)
        {
            col.Name = grdColName;
            col.FieldName = grdColName;
            col.Caption = grdCaption;


            if (gView.Columns[grdColName] == null)
                gView.Columns.Add(col);

            col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            col.OptionsColumn.ShowCaption = false;

            //if (gbBand != null)
            //{
            //gbBand.Columns.Add(col);
            //}
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static void DevBandedGrid_Add_Cell(GridControl gList, BandedGridView gView, GridBand gband, string grdColName, string grdCaption, Boolean grdVisible, int grdWidth, int grdIndex)
        {
            DevBandedGrid_Add_Cell(gList, gView, gband, grdColName, grdCaption, grdVisible, true, false, grdWidth, grdIndex);
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static void DevBandedGrid_Add_Cell(GridControl gList, BandedGridView gView, GridBand gBand, string grdColName, string grdCaption, Boolean grdVisible, int grdWidth, int grdIndex, System.Drawing.Font pFont)
        {
            DevBandedGrid_Add_Cell(gList, gView, gBand, grdColName, grdCaption, grdVisible, true, false, grdWidth, grdIndex, pFont);
        }
        
        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static void DevBandedGrid_Add_Cell(GridControl gList, BandedGridView gView, GridBand gbBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex)
        {
            DevBandedGrid_Add_Cell(gList, gView, gbBand, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, DevExpress.Utils.FormatType.None, "");
        }
        
        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        static public void DevBandedGrid_Add_Cell(GridControl gList, BandedGridView gView, GridBand gbBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, HorzAlignment pAlign)
        {
            DevBandedGrid_Add_Cell(gList, gView, gbBand, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, DevExpress.Utils.FormatType.None, "", new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular), pAlign);
        }
        
        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static void DevBandedGrid_Add_Cell(GridControl gList, BandedGridView gView, GridBand gbBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, System.Drawing.Font pFont)
        {
            DevBandedGrid_Add_Cell(gList, gView, gbBand, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, DevExpress.Utils.FormatType.None, "", pFont);
        }
        
        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static void DevBandedGrid_Add_Cell(GridControl gList, BandedGridView gView, GridBand gbBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, DevExpress.Utils.FormatType colFormatType, string colFormatString)
        {
            DevBandedGrid_Add_Cell(gList, gView, gbBand, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, colFormatType, colFormatString);
        }
        
        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static void DevBandedGrid_Add_Cell(GridControl gList, BandedGridView gView, GridBand gbBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, DevExpress.Utils.FormatType colFormatType, string colFormatString, System.Drawing.Font pFont)
        {
            DevBandedGrid_Add_Cell(gList, gView, gbBand, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, colFormatType, colFormatString, pFont);
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static void DevBandedGrid_Add_Cell(GridControl gList, BandedGridView gView, GridBand gbBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, Boolean grdFixedWidth, Boolean grdAllowSize, int grdWidth, int grdIndex, DevExpress.Utils.FormatType colFormatType, string colFormatString)
        {
            DevBandedGrid_Add_Cell(gList, gView, gbBand, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, colFormatType, colFormatString, new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular));
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static void DevBandedGrid_Add_Cell(GridControl gList, BandedGridView gView, GridBand gbBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, Boolean grdFixedWidth, Boolean grdAllowSize, int grdWidth, int grdIndex, DevExpress.Utils.FormatType colFormatType, string colFormatString, System.Drawing.Font pFont)
        {
            DevBandedGrid_Add_Cell(gList, gView, gbBand, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex, colFormatType, colFormatString, new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular), HorzAlignment.Near);
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static void DevBandedGrid_Add_Cell(GridControl gList, BandedGridView gView, GridBand gbBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, Boolean grdFixedWidth, Boolean grdAllowSize, int grdWidth, int grdIndex, DevExpress.Utils.FormatType colFormatType, string colFormatString, System.Drawing.Font pFont, HorzAlignment pAlign)
        {
            //BandedGridView gView = gList.MainView as BandedGridView;
            //GridColumn col = gView.Columns[grdCol];
            BandedGridColumn col = new BandedGridColumn();
            gbBand.Columns.Add(col);
            DevBandedGrid_Add_Cell(gView, col, gbBand, grdColName, grdCaption);

            col.OptionsColumn.AllowEdit = grdEdit;
            col.OptionsColumn.FixedWidth = grdFixedWidth;
            col.OptionsColumn.AllowSize = grdAllowSize;
            col.OptionsColumn.ReadOnly = grdReadOnly;
            col.OptionsColumn.ShowCaption = false;
            col.AppearanceCell.BackColor = Color.Transparent;
            col.VisibleIndex = grdIndex;
            col.Width = grdWidth;
            col.AppearanceCell.Font = pFont;

            //헤더는 센터로 고정
            col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            col.AppearanceCell.TextOptions.HAlignment = pAlign;

            if (colFormatType != FormatType.None)
            {
                if (colFormatType == DevExpress.Utils.FormatType.Numeric)
                {
                    col.DisplayFormat.FormatType = colFormatType;
                    col.DisplayFormat.FormatString = colFormatString;
                    DevExpress.XtraEditors.Repository.RepositoryItemTextEdit txt = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
                    txt.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
                    txt.Mask.UseMaskAsDisplayFormat = true;
                    col.ColumnEdit = txt;
                }
                if (colFormatType == DevExpress.Utils.FormatType.DateTime)
                {
                    DevExpress.XtraEditors.Repository.RepositoryItemDateEdit txt = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();

                    txt.EditMask = colFormatString;
                    txt.DisplayFormat.FormatString = colFormatString;

                    //RepositoryItemDateEdit item = new RepositoryItemDateEdit();
                    //item.EditMask = "d";
                    //item.DisplayFormat.FormatString = "d";                    

                    //  txt.VistaEditTime = DefaultBoolean.True;
                    col.ColumnEdit = txt;
                    col.DisplayFormat.FormatType = colFormatType;
                    col.DisplayFormat.FormatString = colFormatString;
                    //  col.UnboundType = DevExpress.Data.UnboundColumnType.DateTime;
                }
                if (colFormatType == DevExpress.Utils.FormatType.Custom)
                {
                    col.DisplayFormat.FormatType = colFormatType;
                    col.DisplayFormat.FormatString = colFormatString;
                    DevExpress.XtraEditors.Repository.RepositoryItemTextEdit txt = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
                    txt.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Custom;
                    txt.Mask.UseMaskAsDisplayFormat = true;
                    col.ColumnEdit = txt;
                }
            }
            else
            {
                DevExpress.XtraEditors.Repository.RepositoryItemTextEdit txt = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
                col.ColumnEdit = txt;
            }
            //col.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;
            col.Visible = grdVisible;
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 체크박스칼럼 속성을 추가해줌
        public static void DevBandedGrid_Add_CheckBox(GridControl gList, BandedGridView gView, GridBand gBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, object[] grdValue)
        {

            //BandedGridView gView = gList.MainView as BandedGridView;
            BandedGridColumn col = new BandedGridColumn();
            DevBandedGrid_Add_Cell(gView, col, gBand, grdColName, grdCaption);

            col.OptionsColumn.AllowEdit = grdEdit;
            col.OptionsColumn.FixedWidth = true;
            col.OptionsColumn.AllowSize = true;
            col.OptionsColumn.ReadOnly = grdReadOnly;
            col.OptionsColumn.ShowCaption = false;
            col.AppearanceCell.BackColor = Color.Transparent;
            col.VisibleIndex = grdIndex;
            col.Width = grdWidth;
            col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;

            //checkbox property
            DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit chk = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();

            chk.NullText = "";
            chk.ValueChecked = grdValue[0];
            chk.ValueUnchecked = grdValue[1];
            chk.ValueGrayed = grdValue[2];

            gList.RepositoryItems.Add(chk);
            col.ColumnEdit = chk;
            col.UnboundType = DevExpress.Data.UnboundColumnType.Boolean;
            col.Visible = grdVisible;

        }

        // 콤보박스타입 컬럼 추가
        // </summary>
        public static void DevBandedGrid_Add_DropDownBox(GridControl gList, BandedGridView gView, GridBand gBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, DataTable dt)
        {
            DevBandedGrid_Add_DropDownBox(gList, gView, gBand, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, grdWidth, grdIndex, dt, new System.Drawing.Font("맑은 고딕", 10F, FontStyle.Regular), HorzAlignment.Default);
        }

        // 콤보박스타입 컬럼 추가
        // </summary>
        public static void DevBandedGrid_Add_DropDownBox(GridControl gList, BandedGridView gView, GridBand gBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, DataTable dt, HorzAlignment Align)
        {
            DevBandedGrid_Add_DropDownBox(gList, gView, gBand, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, grdWidth, grdIndex, dt, new System.Drawing.Font("맑은 고딕", 10F, FontStyle.Regular), Align);
        }

        // 콤보박스타입 컬럼 추가
        public static void DevBandedGrid_Add_DropDownBox(GridControl gList, BandedGridView gView, GridBand gBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex, DataTable dt, System.Drawing.Font pFont, HorzAlignment Align)
        {

            //BandedGridView gView = gList.MainView as BandedGridView;
            BandedGridColumn col = new BandedGridColumn();
            gBand.Columns.Add(col);
            DevBandedGrid_Add_Cell(gView, col, gBand, grdColName, grdCaption);

            col.OptionsColumn.AllowEdit = grdEdit;
            col.OptionsColumn.FixedWidth = true;
            col.OptionsColumn.AllowSize = true;
            col.OptionsColumn.ReadOnly = grdReadOnly;
            col.OptionsColumn.ShowCaption = false;
            col.AppearanceCell.BackColor = Color.Transparent;
            col.VisibleIndex = grdIndex;
            col.Width = grdWidth;
            col.AppearanceCell.Font = pFont;
            // dropdown box(combo box)-->> code name
            //// DevExpress.XtraEditors.GridLookUpEdit gLookup = new DevExpress.XtraEditors.GridLookUpEdit();

            RepositoryItemLookUpEdit mLookup = new RepositoryItemLookUpEdit();

            mLookup.DisplayMember = dt.Columns[1].ColumnName;
            mLookup.NullText = "";
            mLookup.ValueMember = dt.Columns[0].ColumnName;
            //mLookup.Columns["code"].Visible = false;
            //mLookup.Columns["name"].Caption = grdCaption;
            //       mLookup.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo(grdCol, 0, grdCaption));
            mLookup.DataSource = dt;
            col.ColumnEdit = mLookup;
            col.Visible = grdVisible;
            col.AppearanceCell.TextOptions.HAlignment = Align;

        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        static public void DevBandedGrid_Add_Button(GridControl gList, BandedGridView gView, GridBand gBand, string grdColName, string grdCaption, Boolean grdVisible, int grdWidth, int grdIndex)
        {
            DevBandedGrid_Add_Button(gList, gView, gBand, grdColName, grdCaption, grdVisible, true, false, grdWidth, grdIndex);
        }

        
        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트타입 칼럼 속성을 추가해줌
        public static void DevBandedGrid_Add_Button(GridControl gList, BandedGridView gView, GridBand gBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, int grdWidth, int grdIndex)
        {
            DevBandedGrid_Add_Button(gList, gView, gBand, grdColName, grdCaption, grdVisible, grdEdit, grdReadOnly, true, true, grdWidth, grdIndex);
        }

        
        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트버튼타입 칼럼 속성을 추가해줌
        public static void DevBandedGrid_Add_Button(GridControl gList, BandedGridView gView, GridBand gBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, Boolean grdFixedWidth, Boolean grdAllowSize, int grdWidth, int grdIndex)
        {
            //BandedGridView gView = gList.MainView as BandedGridView;
            //GridColumn col = gView.Columns[grdCol];
            BandedGridColumn col = new BandedGridColumn();
            gBand.Columns.Add(col);
            DevBandedGrid_Add_Cell(gView, col, gBand, grdColName, grdCaption);

            // Form frm = (Form)(gList.Parent);

            col.OptionsColumn.AllowEdit = grdEdit;
            col.OptionsColumn.FixedWidth = grdFixedWidth;
            col.OptionsColumn.AllowSize = grdAllowSize;
            col.OptionsColumn.ReadOnly = grdReadOnly;
            col.OptionsColumn.ShowCaption = false;
            col.AppearanceCell.BackColor = Color.Transparent;
            col.VisibleIndex = grdIndex;
            col.Width = grdWidth;

            DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit txt = new RepositoryItemButtonEdit();
            txt.ButtonsStyle = BorderStyles.Style3D;
            txt.Name = grdColName;
            // txt.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(Evnt);
            col.ColumnEdit = txt;
            col.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;
            col.Visible = grdVisible;
        }

        // 데브그리드뷰에 칼럼 추가(데이타테이블의 칼럼을 추가해줄것)
        // 텍스트버튼타입 칼럼 속성을 추가해줌
        public static void DevBandedGrid_Add_Calendar(GridControl gList, BandedGridView gView, GridBand gBand, string grdColName, string grdCaption, Boolean grdVisible, Boolean grdEdit, Boolean grdReadOnly, Boolean grdFixedWidth, Boolean grdAllowSize, int grdWidth, int grdIndex)
        {
            //BandedGridView gView = gList.MainView as BandedGridView;
            //GridColumn col = gView.Columns[grdCol];
            BandedGridColumn col = new BandedGridColumn();
            gBand.Columns.Add(col);
            DevBandedGrid_Add_Cell(gView, col, gBand, grdColName, grdCaption);

            // Form frm = (Form)(gList.Parent);

            col.OptionsColumn.AllowEdit = grdEdit;
            col.OptionsColumn.FixedWidth = grdFixedWidth;
            col.OptionsColumn.AllowSize = grdAllowSize;
            col.OptionsColumn.ReadOnly = grdReadOnly;
            col.OptionsColumn.ShowCaption = false;
            col.AppearanceCell.BackColor = Color.Transparent;
            col.VisibleIndex = grdIndex;
            col.Width = grdWidth;

            DevExpress.XtraEditors.Repository.RepositoryItemDateEdit txt = new RepositoryItemDateEdit();
            txt.ButtonsStyle = BorderStyles.Style3D;
            txt.Name = grdColName;
            // txt.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(Evnt);
            col.ColumnEdit = txt;
            col.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;
            col.Visible = grdVisible;
        }


        #endregion

        //Null check 해야됨...테이블이 비엇으면 널 오류
        //add row
        public static void addRow(DevExpress.XtraGrid.GridControl gc, DevExpress.XtraGrid.Views.Grid.GridView gv)
        {
            int idx = gv.GetFocusedDataSourceRowIndex();
            DataTable dt = (DataTable)gc.DataSource;

            DataRow dr = dt.NewRow();

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (dt.Columns[i].DataType.Name.Equals("String"))
                {
                    dr[i] = "";
                }
                else
                {
                    dr[i] = DBNull.Value;
                }
            }
            dt.Rows.Add(dr);


            gv.FocusedRowHandle = dt.Rows.Count - 1;
            gv.FocusedColumn = gv.Columns[0];

            //gv.RowStyle += new DevExpress.XtraGrid.Views.Grid.RowStyleEventHandler(gridView1_RowStyle);
        }

        private static void gridView1_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e)
        {
            DevExpress.XtraGrid.Views.Grid.GridView View = sender as DevExpress.XtraGrid.Views.Grid.GridView;
            if (e.RowHandle >= 0)
            {
                DataRow drow = (DataRow)View.GetRow(e.RowHandle);
                if (drow.RowState == DataRowState.Added)
                {
                    e.Appearance.BackColor = System.Drawing.Color.Salmon;
                    e.Appearance.BackColor2 = System.Drawing.Color.SeaShell;
                }
            }
        }

        public static string ClipboardData
        {
            get
            {
                IDataObject iData = Clipboard.GetDataObject();
                if (iData == null) return "";

                if (iData.GetDataPresent(DataFormats.Text))
                    return (string)iData.GetData(DataFormats.Text);
                return "";
            }
            set { Clipboard.SetDataObject(value); }
        }

        //붙여넣기
        public static void pasteRow(DevExpress.XtraGrid.GridControl gc)
        {
            string[] data = ClipboardData.Split('\n');
            if (data.Length < 1) return;
            foreach (string row in data)
            {
                Add(row, gc);
            }
        }

        //붙여넣기 특정 1컬럼만 있을경우.. 특정column에..ucManualRegister에서만 쓰임.
        public static void pasteRow(DevExpress.XtraGrid.GridControl gc, int col)
        {
            string[] data = ClipboardData.Split('\n');
            if (data.Length < 1) return;
            foreach (string row in data)
            {
                if (row == string.Empty) return;
                string[] rowData = row.Split(new char[] { '\r', '\x09' });
                DataTable dt = (DataTable)gc.DataSource;
                DataRow newRow = dt.NewRow();
                for (int i = 0; i < rowData.Length; i++)
                {
                    if (i >= dt.Columns.Count) break;

                    newRow[col] = rowData[i].ToString();
                }

                dt.Rows.Add(newRow);
            }
        }

        //붙여넣기 특정 1컬럼만 있을경우.. 특정column에..ucManualRegister에서만 쓰임.
        public static void pasteRow2(DevExpress.XtraGrid.GridControl gc, DevExpress.XtraGrid.Views.Grid.GridView gv, int col)
        {
            string[] data = ClipboardData.Split('\n');
            if (data.Length < 1) return;
            int iRowCount = 0;
            foreach (string row in data)
            {
                if (row == string.Empty) return;
                string[] rowData = row.Split(new char[] { '\r', '\x09' });
                DataTable dt = (DataTable)gc.DataSource;

                if (iRowCount >= dt.Rows.Count)
                {
                    DataRow newRow = dt.NewRow();
                    for (int i = 0; i < rowData.Length; i++)
                    {
                        if (i >= dt.Columns.Count) break;

                        newRow[col] = rowData[0].ToString();
                    }

                    dt.Rows.Add(newRow);
                }
                else
                {
                    for (int i = 0; i < rowData.Length; i++)
                    {
                        if (i >= dt.Columns.Count) break;

                        dt.Rows[iRowCount][col] = rowData[0].ToString();
                    }
                }
                iRowCount++;
            }
        }

        private static void Add(string data, DevExpress.XtraGrid.GridControl gc)
        {
            if (data == string.Empty) return;
            string[] rowData = data.Split(new char[] { '\r', '\x09' });
            DataTable dt = (DataTable)gc.DataSource;
            DataRow newRow = dt.NewRow();
            for (int i = 0; i < rowData.Length; i++)
            {
                if (i >= dt.Columns.Count) break;

                newRow[i] = rowData[i];
            }

            dt.Rows.Add(newRow);
        }

        //취소
        public static void cancleRow(DevExpress.XtraGrid.GridControl gc, DevExpress.XtraGrid.Views.Grid.GridView gv)
        {
            int idx = gv.GetFocusedDataSourceRowIndex();
            DataTable dt = (DataTable)gc.DataSource;
            int[] arrSelected = gv.GetSelectedRows();

            if (arrSelected.Length == 0)
            {
                MessageBox.Show("선택된 행이 없습니다.", "경고");
                return;
            }

            if (dt.Rows[idx].RowState == DataRowState.Added)
            {

                if (MessageBox.Show("선택된 행을 삭제하시겠습니까?", "확인", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                {
                    for (int i = arrSelected.Length - 1; i > -1; i--)
                    {
                        if (dt.Rows[arrSelected[i]].RowState == DataRowState.Added)
                        {
                            dt.Rows[arrSelected[i]].Delete();
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("등록된 데이터는 취소할 수 없습니다.\n추가된 행에 대해서만 취소기능을 사용할 수 있습니다.", "경고");
            }

        }

        //repositoryItemLookUpEdit Closeup ---LookUpEdit col1선택 시 col1, col2가 그리드의 col1, col2 에 바인딩
        public static void lookupEditCloseUp(string code, string name, DevExpress.XtraGrid.GridControl gc, DevExpress.XtraGrid.Views.Grid.GridView gv, DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit lookUpEdit, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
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

        //repositoryItemLookUpEdit Closeup ---LookUpEdit col1선택 시 col1, col2, col3가 그리드의 col1, col2, col3 에 바인딩
        public static void lookupEditCloseUp(string code, string name, string name2, DevExpress.XtraGrid.GridControl gc, DevExpress.XtraGrid.Views.Grid.GridView gv, DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit lookUpEdit, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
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
                ((DataTable)gc.DataSource).Rows[i][name2] = lookUpEdit.GetDataSourceValue(name2, lookUpEdit.GetDataSourceRowIndex(code, e.Value.ToString()));
                gv.RefreshData();
            }
        }

        //repositoryItemLookUpEdit Closeup ---LookUpEdit col1선택 시 col1, col2, col3, col4가 그리드의 col1, col2, col3, col4 에 바인딩
        public static void lookupEditCloseUp(string code, string name, string name2, string name3, DevExpress.XtraGrid.GridControl gc, DevExpress.XtraGrid.Views.Grid.GridView gv, DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit lookUpEdit, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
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
                ((DataTable)gc.DataSource).Rows[i][name2] = lookUpEdit.GetDataSourceValue(name2, lookUpEdit.GetDataSourceRowIndex(code, e.Value.ToString()));
                gv.RefreshData();
                ((DataTable)gc.DataSource).Rows[i][name3] = lookUpEdit.GetDataSourceValue(name3, lookUpEdit.GetDataSourceRowIndex(code, e.Value.ToString()));
                gv.RefreshData();
            }
        }


        // 추가된 행에 Key Filed를 표시해 줄 때 사용
        public static void pkRowStyle(DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e, DevExpress.XtraGrid.Views.Grid.GridView gv, List<string> fields)
        {
            for (int i = 0; i < fields.Count; i++)
            {
                if (e.Column.FieldName == fields[i])
                {
                    string strplant = gv.GetRowCellDisplayText(e.RowHandle, gv.Columns[fields[i]]);
                    if (string.IsNullOrEmpty(strplant))
                    {
                        e.Appearance.BackColor = System.Drawing.Color.Salmon;
                        e.Appearance.BackColor2 = System.Drawing.Color.SeaShell;
                    }
                }

            }

        }

        // 데이터 검증 및 중복체크 
        public static bool DataPkDupleCheck(DataTable dtOrg, int col1) // pk2개
        {
            #region 행추가시 validation check 1.PK Null 체크 2. PK Duple 체크
            int drNum = 0;
            //int drrNum = 0;
            string strErr = "";
            foreach (DataRow dr in dtOrg.Rows)
            {
                drNum++;
                if (dr.RowState == DataRowState.Added) //행추가시만
                {
                    /*if (dr[col1].ToString().Trim() == ""  )
                    {
                        MessageBox.Show("필수코드가 입력되지 않은 행이 있습니다.\r\n확인하시고 저장하여 주세요.", "저장실패");
                        return false;
                    }

                    drrNum = 0;
                    foreach (DataRow drr in dtOrg.Rows)
                    {
                        drrNum++;
                        if (dr[col1].ToString().Trim() == drr[col1].ToString().Trim() && drNum != drrNum)
                        {
                            strErr += "중복코드 : 코드 (" + dr[col1].ToString() + ")가 이미 존재합니다.(" + drrNum + "행).\r\n";
                        }
                    }*/
                }
            }
            if (strErr != "")
            {
                MessageBox.Show(strErr + "확인하시고 저장하여 주세요.", "저장실패");
                return false;
            }
            return true;
            #endregion
        }

        // 데이터 중복체크시 사용
        public static bool DataPkDupleCheck(DataTable dtOrg, int col1, int col2)
        {
            int drNum = 0, drrNum = 0;
            string strErr = "";
            foreach (DataRow dr in dtOrg.Rows)
            {
                drNum++;
                if (dr.RowState == DataRowState.Added) //행추가시만
                {
                    if (dr[col1].ToString().Trim() == "" || dr[col2].ToString().Trim() == "")
                    {
                        MessageBox.Show("필수코드가 입력되지 않은 행이 있습니다.\r\n확인하시고 저장하여 주세요.", "저장실패");
                        return false;
                    }
                    drrNum = 0;
                    foreach (DataRow drr in dtOrg.Rows)
                    {
                        drrNum++;
                        if (dr[col1].ToString().Trim() == drr[col1].ToString().Trim() && dr[col2].ToString().Trim() == drr[col2].ToString().Trim() && drNum != drrNum)
                        {
                            strErr += "중복코드 : 코드 (" + dr[col1].ToString() + "," + dr[col2].ToString() + ")가 이미 존재합니다.(" + drrNum + "행).\r\n";
                        }
                    }
                }
            }
            if (strErr != "")
            {
                MessageBox.Show(strErr + "확인하시고 저장하여 주세요.", "저장실패");
                return false;
            }
            return true;

        }


        // 데이터 중복체크시 사용
        public static bool DataPkDupleCheck(DataTable dtOrg, int col1, int col2, int col3, int col4)
        {
            int drNum = 0, drrNum = 0;
            string strErr = "";

            foreach (DataRow dr in dtOrg.Rows)
            {
                drNum++;
                if (dr.RowState == DataRowState.Added) //행추가시만
                {
                    if (dr[col1].ToString().Trim() == "" || dr[col2].ToString().Trim() == "" || dr[col3].ToString().Trim() == "" || dr[col4].ToString().Trim() == "")
                    {
                        MessageBox.Show("필수코드가 입력되지 않은 행이 있습니다.\r\n확인하시고 저장하여 주세요.", "저장실패");
                        return false;
                    }
                    drrNum = 0;
                    foreach (DataRow drr in dtOrg.Rows)
                    {
                        drrNum++;
                        if (dr[col1].ToString().Trim() == drr[col1].ToString().Trim() && drNum != drrNum
                            && dr[col2].ToString().Trim() == drr[col2].ToString().Trim()
                            && dr[col3].ToString().Trim() == drr[col3].ToString().Trim()
                            && dr[col4].ToString().Trim() == drr[col4].ToString().Trim())
                        {
                            strErr += "중복코드 : 코드 (" + dr[col1].ToString() + "," + dr[col2].ToString() + dr[col3].ToString() + "," + dr[col4].ToString() + ")가 이미 존재합니다.(" + drrNum + "행).\r\n";
                        }
                    }
                }

            }
            if (strErr != "")
            {
                MessageBox.Show(strErr + "확인하시고 저장하여 주세요.", "저장실패");
                return false;
            }
         
            return true;
        }

    }   // end of class

}   // end of namespace
