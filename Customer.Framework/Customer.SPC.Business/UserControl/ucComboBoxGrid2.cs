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
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;

namespace Customer.SPC.Business
{
    public partial class ucComboBoxGrid2 : UserControl
    {
        public bool ShowHeader
        {
            get
            {
                return this.lookUpEdit1.Properties.View.OptionsView.ShowColumnHeaders;
            }
            set
            {
                this.lookUpEdit1.Properties.View.OptionsView.ShowColumnHeaders = value;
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

        public RepositoryItemGridLookUpEdit Properties
        {
            get { return this.lookUpEdit1.Properties; }
        }

        public event EventHandler EditValueChanged;
        public event KeyEventHandler ucKeyDown;
        public event EventHandler Click;



        public ucComboBoxGrid2()
        {
            InitializeComponent();
        }

        public void SetAutoFiterRow(bool show)
        {
            lookUpEdit1.Properties.View.OptionsView.ShowAutoFilterRow = show;
        }

        public bool InitGridLookUpEdit(DataTable dtSource, string DisplayMember, string ValueMember, string SetDefault = "선택", bool Reset = false)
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
            lookUpEdit1.Properties.DataSource = null;
            lookUpEdit1.Properties.DataSource = dtSource;
            lookUpEdit1.Properties.DisplayMember = DisplayMember;
            lookUpEdit1.Properties.ValueMember = ValueMember;
            lookUpEdit1.Properties.View.PopulateColumns(lookUpEdit1.Properties.DataSource);

            if (Reset)
            {
                lookUpEdit1.EditValue = "선택";
            }
            lookUpEdit1.EditValue = SetDefault;

            lookUpEdit1.Properties.View.OptionsView.ShowFooter = false;
            lookUpEdit1.Properties.View.OptionsView.ShowGroupPanel = false;
            lookUpEdit1.Properties.View.OptionsView.ShowIndicator = false;
            lookUpEdit1.Properties.View.OptionsView.ShowColumnHeaders = true;

            return true;
        }

        public void HideColumn(string ColumnName)
        {
            if (lookUpEdit1.Properties.View.Columns.Count > 0)
                lookUpEdit1.Properties.View.Columns[ColumnName].Visible = false;
        }

        public void HideAllColumn()
        {
            foreach (GridColumn gc in lookUpEdit1.Properties.View.Columns)
            {
                gc.Visible = false;
            }
        }

        public void ShowColumn(string ColumnName)
        {
            if(lookUpEdit1.Properties.View.Columns.Count > 0)
                lookUpEdit1.Properties.View.Columns[ColumnName].Visible = true;
        }

        public void SetColumnHeader(bool show)
        {
            this.lookUpEdit1.Properties.View.OptionsView.ShowColumnHeaders = show;
        }

        public bool IsValid(string ValueMember)
        {
            var item = this.lookUpEdit1.GetSelectedDataRow() as DataRowView;
            if (item == null) return false;
            string var = item.Row[ValueMember].ToString();
            if (var.Equals("선택")) return false;
            return true;
        }

        internal void InitGridLookUpEdit()
        {
            throw new NotImplementedException();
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
            try
            {
                DataTable dtData = this.lookUpEdit1.Properties.DataSource as DataTable;

                if (dtData != null && dtData.Rows.Count > 0)
                {
                    int index = 0;

                    switch (e.KeyCode)
                    {
                        case Keys.Up:

                            index = this.lookUpEdit1.Properties.GetIndexByKeyValue(this.lookUpEdit1.EditValue);
                            if (index > 0)
                            {
                                string strValue = this.lookUpEdit1.Properties.GetKeyValue(index - 1).ToString();
                                this.lookUpEdit1.EditValue = strValue;
                            }

                            break;
                        case Keys.Down:

                            index = this.lookUpEdit1.Properties.GetIndexByKeyValue(this.lookUpEdit1.EditValue);
                            if (index < (dtData.Rows.Count - 1))
                            {
                                string strValue = this.lookUpEdit1.Properties.GetKeyValue(index + 1).ToString();
                                this.lookUpEdit1.EditValue = strValue;
                            }

                            break;
                    }
                }
            }
            catch(Exception ex)
            {

            }

            if(ucKeyDown != null)
            {
                ucKeyDown(sender, e);
            }
        }

        private void lookUpEdit1_Click(object sender, EventArgs e)
        {
            lookUpEdit1.MaskBox.MaskBoxSelectAll();
            lookUpEdit1.ShowPopup();
            if (Click != null)
            {
                Click(sender, e);
               
            }
        }
    }
}
