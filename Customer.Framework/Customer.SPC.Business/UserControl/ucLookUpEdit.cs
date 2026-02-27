using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.XtraEditors.Popup;
using DevExpress.XtraEditors;
using System.Drawing;

namespace Customer.SPC.Business
{
    public class ucLookUpEdit : LookUpEdit
    {
        protected override PopupBaseForm GetPopupForm()
        {
            PopupLookUpEditForm form = base.GetPopupForm() as PopupLookUpEditForm;
            VScrollBar scroll = this.PopupForm.Controls.OfType<VScrollBar>().FirstOrDefault();
            
            scroll.ScrollBarAutoSize = false;
            //scroll.Width = 70;
            this.UpdateViewInfo(null);
            return form;
        }
    }
}
