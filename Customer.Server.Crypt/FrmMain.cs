using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Customer.Framework.Data;

namespace Customer.Server.Crypt
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            if (rbRSA.Checked)
            {
                txtEncryptResult.Text = clsCrypt.RSAEncrypt(txtEncryptOrg.Text);
            }
            else
            {
                txtEncryptResult.Text = clsCrypt.DESEncrypt(txtEncryptOrg.Text);
            }
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            if (rbRSA.Checked)
            {
                txtDecryptResult.Text = clsCrypt.RSADecrypt(txDecryptOrg.Text);
            }
            else
            {
                txtDecryptResult.Text = clsCrypt.DESDecrypt(txDecryptOrg.Text);
            }
        }
    }
}
