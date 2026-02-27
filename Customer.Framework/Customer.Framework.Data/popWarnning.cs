using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Solva.Framework.DB;

namespace Customer.Framework.Data
{
    public partial class popWarnning : BaseFormPop
    {
        public popWarnning(string strMessage, string strTitle)
        {
            InitializeComponent();

            Text = strTitle;
            lblMessage.Text = strMessage;
        }

        private void popWarnning_Load(object sender, EventArgs e)
        {
            try
            {
                btnCancel.Select();
            }
            catch (Exception ex)
            {

            }
        }

        public void SetMessage(string strMessage, string strTitle)
        {
            Text = strTitle;
            lblMessage.Text = strMessage;
        }
    }   // end of class

}   // end of namespace
