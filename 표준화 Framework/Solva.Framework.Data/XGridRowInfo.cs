using System;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System.Drawing;

namespace Solva.Framework.Data
{
    public class XGridRowInfo
    {
        string cudChar;
        string gridName;
        System.Drawing.Color baseBackColor = System.Drawing.Color.Transparent;
        System.Drawing.Color createUpdateBackColor = System.Drawing.Color.Honeydew;
        System.Drawing.Color deleteBackColor = System.Drawing.Color.LavenderBlush;

        private GridControl _Grid;
        private readonly GridView _View;

        public List<string> _colCheckBox = new List<string>();

        //SetColorReadOnlyColumn = true 설정하면 그리드에서 읽기 컬럼은 색칼 회색으로 표시
        public bool SetColorReadOnlyColumn = false;

        public XGridRowInfo(GridControl _Grid, bool _SetColorReadOnlyColumn = false)
        {
            this._Grid = _Grid;
            this.gridName = this._Grid.Name;
            _View = this._Grid.MainView as GridView;

            SetColorReadOnlyColumn = _SetColorReadOnlyColumn;
        }

        [DefaultValue("cudChar")]
        public string CudChar
        {
            get { return cudChar; }
            set { cudChar = value; }
        }

        public string GridName
        {
            get { return gridName; }
            set { gridName = value; }
        }

        public System.Drawing.Color BaseBackColor
        {
            get { return baseBackColor; }
            set { baseBackColor = value; }
        }

        public System.Drawing.Color CreateUpdateBackColor
        {
            get { return createUpdateBackColor; }
            set { createUpdateBackColor = value; }
        }

        public System.Drawing.Color DeleteBackColor
        {
            get { return deleteBackColor; }
            set { deleteBackColor = value; }
        }

        // BaseForm에서 사용할 RowCellStyle이벤트 정의(칼럼의 백그라운드 색상 세팅)
        public void _View_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            //검색필터 로우 생상
            if (e.RowHandle == DevExpress.XtraGrid.GridControl.AutoFilterRowHandle)
            {
                e.Appearance.BackColor = Color.AliceBlue;
                return;
            }

            GridView gView = sender as GridView;
            if (cudChar == null || cudChar == "" || _View.GetRowCellValue(e.RowHandle, gView.Columns[cudChar].Name) == DBNull.Value)
                return;
            switch ((string)(_View.GetRowCellValue(e.RowHandle, gView.Columns[cudChar].Name)))
            {
                case "C":
                case "U":
                    if (SetColorReadOnlyColumn && !e.Column.OptionsColumn.AllowEdit)
                    {
                        e.Appearance.BackColor = Color.LightGray;
                    }
                    else
                    {
                        e.Appearance.BackColor = createUpdateBackColor;
                    }
                    break;
                case "D":
                    {
                        e.Appearance.BackColor = deleteBackColor;
                        break;
                    }
                default:
                    if (SetColorReadOnlyColumn && !e.Column.OptionsColumn.AllowEdit)
                    {
                        e.Appearance.BackColor = Color.LightGray;
                    }
                    else
                    {
                        e.Appearance.BackColor = baseBackColor;
                    }
                    break;
            }
        }

    }   // end of class

}   // end of namespace
