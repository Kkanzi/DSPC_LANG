using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Customer.Framework.Data
{
    public partial class popComfort : BaseFormPop
    {
        string setText1;
        public string textStr { get { return setText1; } set { setText1 = value; } }
        public popComfort()
        {
            InitializeComponent();
        }

        private void COMFORT_Load(object sender, EventArgs e)
        {
            comboBox_port.DataSource = SerialPort.GetPortNames(); //연결 가능한 시리얼포트 이름을 콤보박스에 가져오기 
        }

        private void SbAdd_Click(object sender, EventArgs e)
        {
            setText1 = string.IsNullOrEmpty(comboBox_port.Text) ? "COM2" : comboBox_port.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
