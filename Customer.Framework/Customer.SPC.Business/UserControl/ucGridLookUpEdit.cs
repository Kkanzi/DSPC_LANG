using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Popup;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace Customer.SPC.Business
{
    public class ucGridLookUpEdit : GridLookUpEdit
    {
        private DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit fProperties;
        private GridView fPropertiesView;

        private void InitializeComponent()
        {
            this.fProperties = new DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit();
            this.fPropertiesView = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.fProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fPropertiesView)).BeginInit();
            this.SuspendLayout();
            // 
            // fProperties
            // 
            this.fProperties.Name = "fProperties";
            this.fProperties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            // 
            // fPropertiesView
            // 
            this.fPropertiesView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.fPropertiesView.Name = "fPropertiesView";
            this.fPropertiesView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.fPropertiesView.OptionsView.ShowGroupPanel = false;
            ((System.ComponentModel.ISupportInitialize)(this.fProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fPropertiesView)).EndInit();
            this.ResumeLayout(false);

        }
        //protected override PopupBaseForm GetPopupForm()
        //{
        //    DevExpress.XtraEditors.Repository.RepositoryItemGridLookUpEdit form = this.Properties;
        //    DevExpress.XtraEditors.VScrollBar scroll = this.Properties.View.GridControl.Controls.OfType<DevExpress.XtraEditors.VScrollBar>().FirstOrDefault();

        //    scroll.ScrollBarAutoSize = false;
        //    scroll.Width = 70;
        //    this.UpdateViewInfo(null);
        //    this.PopupForm.Update();
        //    return form;
        //}
    }
}
