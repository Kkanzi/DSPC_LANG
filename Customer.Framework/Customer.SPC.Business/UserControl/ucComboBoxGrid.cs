using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors.Popup;
using DevExpress.XtraEditors.Controls;

namespace Customer.SPC.Business
{
    public partial class ucComboBoxGrid : UserControl
    {
        public bool ShowHeader
        {
            get
            {
                return this.lookUpEdit1.Properties.ShowHeader;
            }
            set
            {
                this.lookUpEdit1.Properties.ShowHeader = value;
            }
        }
        public TextEditStyles TextEditStyle
        {
            get 
            { 
                return this.lookUpEdit1.Properties.TextEditStyle; 
            }
            set 
            { 
                this.lookUpEdit1.Properties.TextEditStyle = value;
            }
        }

        public Font MainFont
        {
            get
            {
                return this.lookUpEdit1.Properties.Appearance.Font;
            }
            set
            {
                this.lookUpEdit1.Properties.Appearance.Font = value;
            }
        }

        public Font DropDownFont
        {
            get
            {
                return this.lookUpEdit1.Properties.AppearanceDropDown.Font;
            }
            set
            {
                this.lookUpEdit1.Properties.AppearanceDropDown.Font = value;
            }
        }

        public Font DropDownHeaderFont
        {
            get
            {
                return this.lookUpEdit1.Properties.AppearanceDropDownHeader.Font;
            }
            set
            {
                this.lookUpEdit1.Properties.AppearanceDropDownHeader.Font = value;
            }
        }

        public virtual object EditValue 
        { 
            get 
            {
                return this.lookUpEdit1.EditValue;
            }
            set
            {
                this.lookUpEdit1.EditValue = value;
            }
        }

        public Size PopupFormMinSize
        {
            get
            {
                return this.lookUpEdit1.Properties.PopupFormMinSize;
            }
            set
            {
                this.lookUpEdit1.Properties.PopupFormMinSize = value;
            }
        }

        public int ItemIndex
        {
            get
            {
                return this.lookUpEdit1.ItemIndex;
            }
            set
            {
                this.lookUpEdit1.ItemIndex = value;
            }
        }

        public event EventHandler EditValueChanged;
        public event KeyEventHandler ucKeyDown;
        

        public ucComboBoxGrid()
        {
            InitializeComponent();
        }

        public bool InitGridLookUpEdit(DataTable dtSource, string DisplayMember, string ValueMember)
        {
            if (dtSource == null || dtSource.Rows.Count == 0)
            {
                this.lookUpEdit1.Properties.DataSource = null;
                return false;
            }

            DataRow dr = dtSource.NewRow();
            for (int i = 0; i < dtSource.Columns.Count; i++)
            {
                if (Type.GetTypeCode(dtSource.Columns[i].DataType) == TypeCode.String)
                    dr[i] = "선택";
                else
                    dr[i] = "0";
            }
            dtSource.Rows.InsertAt(dr, 0);

            this.lookUpEdit1.Properties.DataSource = dtSource;
            this.lookUpEdit1.Properties.DisplayMember = DisplayMember;
            this.lookUpEdit1.Properties.ValueMember = ValueMember;

            this.lookUpEdit1.EditValue = "선택";

            lookUpEdit1.Properties.PopulateColumns();
            foreach (LookUpColumnInfo column in lookUpEdit1.Properties.Columns)
            {
                if(column.FieldName.Equals(DisplayMember))
                {
                    column.Visible = true;
                }
                else
                {
                    column.Visible = false;
                }
            }

            ShowHeader = false;

            //lookUpEdit1.Properties.SearchMode = SearchMode.

            return true;
        }

        public void HideColumn(string ColumnName)
        {
            this.lookUpEdit1.Properties.Columns[ColumnName].Visible = false;
        }

        public void ShowColumn(string ColumnName)
        {
            this.lookUpEdit1.Properties.Columns[ColumnName].Visible = true;
        }

        public bool IsValid(string ValueMember)
        {
            var item = this.lookUpEdit1.GetSelectedDataRow() as DataRowView;
            if (item == null) return false;
            string var = item.Row[ValueMember].ToString();
            if (var.Equals("선택")) return false;
            return true;
        }

        public string GetSelectedValueMember(string ValueMember)
        {
            var item = this.lookUpEdit1.GetSelectedDataRow() as DataRowView;
            if (item == null) return string.Empty;
            string var = item.Row[ValueMember].ToString();
            return var;
        }

        public string GetSelectedDisplayMember(string DisplayMember)
        {
            var item = this.lookUpEdit1.GetSelectedDataRow() as DataRowView;
            if (item == null) return string.Empty;
            string var = item.Row[DisplayMember].ToString();
            return var;
        }

        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (EditValueChanged != null)
                {
                    EditValueChanged(sender, e);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void lookUpEdit1_KeyDown(object sender, KeyEventArgs e)
        {

        }
    }
}
