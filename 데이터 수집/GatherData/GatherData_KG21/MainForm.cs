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

using System.Net;
using System.Threading;

using System.Runtime.InteropServices;
using System.IO;


namespace GatherData_KG21
{
    public partial class MainForm : Form
    {


        private StringBuilder SportCount = new StringBuilder();
        private static SerialPort[] sPort;
        private string portName = "Select Port";

        private string buffer { get; set; }

        private static string url { get; set; }
        private static string plant { get; set; }

        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal,
                                                        int size, string filePath);

        public MainForm()
        {
            InitializeComponent();

            SetBaseInfo();
        }

        private void SetBaseInfo()
        {
            try
            {
                string strPath = System.IO.Directory.GetCurrentDirectory();

                GetPrivateProfileString("MAININFO", "PORTCOUNT", "(NONE)", SportCount, 32, strPath + @"\\config.ini");

                sPort = new SerialPort[Convert.ToInt32(SportCount.ToString())];

                string[] mcName = new string[Convert.ToInt32(SportCount.ToString())];
                string[] portNum = new string[Convert.ToInt32(SportCount.ToString())];

                for (int i = 0; i < Convert.ToInt32(SportCount.ToString()); i++)
                {
                    StringBuilder Sname = new StringBuilder();
                    StringBuilder SportNum = new StringBuilder();

                    GetPrivateProfileString("MACHINE" + (i + 1).ToString(), "NAME", "(NONE)", Sname, 32, strPath + @"\\config.ini");
                    GetPrivateProfileString("MACHINE" + (i + 1).ToString(), "PORTNUM", "(NONE)", SportNum, 32, strPath + @"\\config.ini");

                    mcName[i] = Sname.ToString();
                    portNum[i] = SportNum.ToString();
                }

                for (int i = 0; i < Convert.ToInt32(SportCount.ToString()); i++)
                {
                    sPort[i] = new SerialPort();
                    sPort[i].PortName = portNum[i];
                    sPort[i].BaudRate = 4800;
                    sPort[i].DataBits = 8;
                    sPort[i].Parity = Parity.None;
                    sPort[i].StopBits = StopBits.One;

                    //sPort[i].DataReceived += Port_DataReceived;
                    //sPort[i].DataReceived += Port_DataReceived;

                    sPort[i].DataReceived += new SerialDataReceivedEventHandler(Port_DataReceived);

                    sPort[i].Open();

                    if (sPort[i].IsOpen == true)
                    {
                        MessageBox.Show(mcName[i] + " 포트열기 성공");
                    }
                    else
                    {
                        MessageBox.Show(mcName[i] + " 포트열기 실패");
                    }
                }
            }
            catch (Exception ex)
            {

                CreateTxtFiles(ex.ToString());
            }
            

        }


        private void btnClose_Click(object sender, EventArgs e)
        {
        //    if (sPort != null && sPort.IsOpen)
        //    {
        //        sPort.Close();
        //    }

        }

        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort sp = null;
            try
            {
                Thread.Sleep(10);

                string strbuffer = string.Empty;
                sp = (SerialPort)sender;
                strbuffer = sp.ReadExisting();
                //for (int i = 0; i < Convert.ToInt32(SportCount.ToString()); i++)
                //{
                //    //buffer += sPort[i].ReadExisting();
                //    strbuffer += sPort[i].ReadExisting();
                //}
                CreateTxtFiles(sp.PortName + " - " + strbuffer, "GatherLogs");
                //this.Invoke(new EventHandler(DisplayText));
                this.Invoke(new Action(() => DisplayText(strbuffer)));

                //if (buffer.Length == 7)
                //{
                //MessageBox.Show("OK");
                //EnterKey((Convert.ToDouble(buffer) * 1000).ToString());
                EnterKey((Convert.ToDouble(strbuffer) * 1000).ToString());
                //}
                strbuffer = string.Empty;
                buffer = string.Empty;
            }
            catch (Exception ex)
            {

                CreateTxtFiles(sp.PortName + " - " + ex.ToString());
            }
            
        }

        private void TranslateMsg(string message)
        {
            if(message[0] == (char)0x2B || message[0] == (char)0x2D)
            {
                int dataLength = message.Length;
                string[] str = new string[7];
                str[0] = message.Substring(1, 2);   //+ or -

            }
        }

    
        private void Port_DataReceivedByBytes(object sender, SerialDataReceivedEventArgs e)
        {
            Thread.Sleep(10);

            for (int i = 0; i < Convert.ToInt32(SportCount.ToString()); i++)
            {
                
                int iCnt = sPort[i].BytesToRead;
                for (int ii = 0; ii < iCnt; ii++)
                {
                    int nBuff = sPort[ii].ReadByte();
                    if (nBuff== 0x0d)  //CR
                    {
                        string a = "a";
                    }
                }
                
                buffer += sPort[i].ReadExisting();
            }

            this.Invoke(new EventHandler(DisplayText));

            buffer = string.Empty;
        }

        private void EnterKey(string buffer)
        {
            try
            {
                Thread.Sleep(1000);
                //Thread.Sleep(10);
                SendKeys.SendWait("★" + buffer + "{ENTER}"); //'★' -> SPC에서 데이터 처리시 사용자 키보드 이벤트와 구분하기 위해 추가
                SendKeys.Flush();
            }
            catch (Exception ex)
            {
                CreateTxtFiles(ex.ToString());
            }

        }

        private void DisplayText(object sender, EventArgs s)
        {
            if(richTextBox1.TextLength > 1000)
            {
                richTextBox1.Text = string.Empty;
            }

            richTextBox1.Text += (Convert.ToDouble(buffer) * 1000).ToString() + Environment.NewLine;
            
        }

        private void DisplayText(string strData)
        {
            if (richTextBox1.TextLength > 1000)
            {
                richTextBox1.Text = string.Empty;
            }

            richTextBox1.Text += (Convert.ToDouble(strData) * 1000).ToString() + Environment.NewLine;
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            richTextBox1.SelectionStart = richTextBox1.Text.Length;
            richTextBox1.ScrollToCaret();
        }

        private void CreateTxtFiles(string strData) //Get test files
        {
            string date = DateTime.Now.ToString("yyyy-MM");
            string folder = Directory.GetCurrentDirectory() + "\\GatherErrorLogs\\" + date;

            DirectoryInfo dirInfo = new DirectoryInfo(folder);
            if (!dirInfo.Exists) dirInfo.Create();

            string txtFile = folder + "\\GatherErrorLogs.txt";

            FileStream fileStream = new FileStream(txtFile, FileMode.Append, FileAccess.Write);
            StreamWriter streamWriter = new StreamWriter(fileStream, System.Text.Encoding.Default);

            streamWriter.WriteLine(DateTime.Now.ToString("MM'/'dd'/'yyyy HH':'mm':'ss.fff") + " : " + strData);
            streamWriter.Flush();
            streamWriter.Close();
            fileStream.Close();
        }

        private void CreateTxtFiles(string strData, string strFolder) //Get test files
        {
            string date = DateTime.Now.ToString("yyyy-MM");
            string folder = Directory.GetCurrentDirectory() + "\\GatherLogs\\" + date;

            DirectoryInfo dirInfo = new DirectoryInfo(folder);
            if (!dirInfo.Exists) dirInfo.Create();

            string txtFile = folder + "\\GatherLogs.txt";

            FileStream fileStream = new FileStream(txtFile, FileMode.Append, FileAccess.Write);
            StreamWriter streamWriter = new StreamWriter(fileStream, System.Text.Encoding.Default);

            streamWriter.WriteLine(DateTime.Now.ToString("MM'/'dd'/'yyyy HH':'mm':'ss.fff") + " : " + strData);
            streamWriter.Flush();
            streamWriter.Close();
            fileStream.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string value = "-0.0234";
            //string value = "aA0-";
            EnterKey(value);

            value = "-1.056";
            EnterKey(value);

            value = "-0.99";
            EnterKey(value);

            value = "-0.62";
            EnterKey(value);



            // Convert the string into a byte[].
            byte[] asciiBytes = Encoding.ASCII.GetBytes(value);

            //MessageBox.Show(asciiBytes[0].ToString());
        }
    }
}
