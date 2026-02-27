using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO.Ports;
using System.Threading;
using System.IO;
using System.Net;

namespace GatherData
{
    public partial class MainForm : Form
    {
        private static SerialPort m_SerialPort;
        private Thread m_Thread = null;
        private bool m_CtrlFlg;
        private bool m_PortConnected;

        const char CR = (char)0x0D;
        const char LF = (char)0x0A;

        private string buffer { get; set; }

        public MainForm()
        {
            InitializeComponent();
        }

        #region Event
        private void MainForm_Load(object sender, EventArgs e)
        {         
            string strPath = System.IO.Directory.GetParent(System.IO.Directory.GetCurrentDirectory()).Parent.FullName;

            int useCnt = StructInfo.PORT_USE_CNT;
  
            m_SerialPort = new SerialPort();
            m_CtrlFlg = new bool();
            m_PortConnected = new bool();

            f_Start();

            this.ShowInTaskbar = false;
            this.Opacity = 0;
            notifyIcon.Visible = true;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("계근데이터 수집을 멈추시겠습니까?" + "\n(해당 프로그램 종료시 자동으로 수집되지 않습니다.)", "경고", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
            {
                f_Stop();
                e.Cancel = false;
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if(this.WindowState == FormWindowState.Minimized)
            {
                Hide();
                notifyIcon.Visible = true;
            }
        }

        private void notifyIcon_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Show();
            this.Opacity = 100;
            this.WindowState = FormWindowState.Normal;
            notifyIcon.Visible = false;
        }
        #endregion

        public void f_Start()
        {
            m_CtrlFlg = true;

            if(m_Thread == null || m_Thread.ThreadState == ThreadState.Stopped)
            {
                m_Thread = new Thread(new ThreadStart(PLC_ONE_CHECK));
            }

            if(m_Thread != null)
            {
                m_Thread.Start();
            }
        }

        public void f_Stop()
        {
            m_CtrlFlg = false;
            SerialPortClose();
        }

        private void PLC_ONE_CHECK()
        {
            while(m_CtrlFlg == true)
            {
                try
                {
                    SerialPortOpen();
                    Thread.Sleep(10);
                    AutoRead();
                    Thread.Sleep(10);

                }
                catch(Exception ex)
                {
                    GetErrorLog(ex.Message);
                }
            }
        }

        private void SerialPortOpen()
        {
            try
            {
                if(!m_PortConnected)
                {
                    m_SerialPort = new SerialPort();
                    m_SerialPort.PortName = StructInfo.COMNO;
                    m_SerialPort.BaudRate = StructInfo.BAUDRATE;
                    m_SerialPort.DataBits = StructInfo.DATABIT;

                    m_SerialPort.Parity = Parity.Even;
                    m_SerialPort.StopBits = StopBits.One;
                    m_SerialPort.Handshake = Handshake.None;
                    m_SerialPort.ReadTimeout = 500;
                    m_SerialPort.WriteTimeout = 500;
                }

                if(!m_SerialPort.IsOpen)
                {
                    m_SerialPort.Open();

                    m_PortConnected = true;
                }

                //lblStatus.Text = m_SerialPort.PortName + " 에 정상적으로 연결되었습니다.";
            }
            catch(Exception ex)
            {
                //lblStatus.Text = m_SerialPort.PortName + " 의 연결이 끊겼습니다.";

                m_PortConnected = false;

                GetErrorLog(ex.Message);
            }
        }

        private void SerialPortClose()
        {
            if(m_Thread.IsAlive)
            {
                Thread.Sleep(100);
                m_Thread.Abort();
            }

            if(m_SerialPort.IsOpen)
            {
                Thread.Sleep(100);
                m_SerialPort.Close();
            }
                
        }

        private void AutoRead()
        {
            string strMessage = string.Empty;

            BuildMessage(m_SerialPort, ref strMessage);

            try
            {
                //lblRawData.Text = "Raw Value : " + strMessage;
                if(strMessage.Length != 0)
                    SendData(strMessage);
            }
            catch(Exception ex)
            {
                GetErrorLog(ex.Message);
            }
        }

        private void BuildMessage(SerialPort m_serialPort, ref string message)
        {
            Thread.Sleep(10);
            buffer += m_serialPort.ReadExisting();

            // Protocol : ST,GS,+1234.56Kg<CR><LF>
            //if(buffer.Contains(CR + "" + LF) && buffer.Length == 18)    
            //{
            //    //CreateTxtFiles(buffer); //For Test

            //    message = buffer;
            //    buffer = string.Empty;
            //}
            if (buffer.Length >= 16)
            {
                //CreateTxtFiles(buffer); //For Test

                message = buffer;
                Thread.Sleep(100);
                
            }
            buffer = string.Empty;
        }

        private void CreateTxtFiles(string strData)
        {
            string folder = @"C:/test";

            DirectoryInfo dirInfo = new DirectoryInfo(folder);

            if (!dirInfo.Exists) dirInfo.Create();

            string txtFile = folder + @"\test.txt";

            FileStream fileStream = new FileStream(txtFile, FileMode.Append, FileAccess.Write);
            StreamWriter streamWriter = new StreamWriter(fileStream, System.Text.Encoding.Default);

            streamWriter.WriteLine(DateTime.Now.ToString("MM'/'dd'/'yyyy HH':'mm':'ss.fff") + " : " + strData);
            streamWriter.Flush();
            streamWriter.Close();
            fileStream.Close();
        }

        private void GetErrorLog(string strMessage)
        {
            string folder = @"C:/test/ErrorLogs";

            DirectoryInfo dirInfo = new DirectoryInfo(folder);

            if (!dirInfo.Exists) dirInfo.Create();

            string txtFile = folder + @"\log.txt";

            FileStream fileStream = new FileStream(txtFile, FileMode.Append, FileAccess.Write);
            StreamWriter streamWriter = new StreamWriter(fileStream, System.Text.Encoding.Default);

            streamWriter.WriteLine(DateTime.Now.ToString("MM'/'dd'/'yyyy HH':'mm':'ss.fff") + " : " + strMessage);
            streamWriter.Flush();
            streamWriter.Close();
            fileStream.Close();

        }

        private void SendData(string strData)
        {
            string url = "http://songwon.my.com/App/Mweight/MWeight/ReceiveWeightData?";
//#if !DEBUG
//            string url = "http://mes.tkeco.co.kr/App/Mweight/MWeight/ReceiveWeightData?";
//#endif
            using (var client=new WebClient())
            {
                try
                {
                    client.Encoding = System.Text.Encoding.UTF8;
                    string result = client.DownloadString($"{url}data={strData}");
                }
                catch(Exception ex)
                {

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SendData(textBox1.Text);
        }
    }
}
