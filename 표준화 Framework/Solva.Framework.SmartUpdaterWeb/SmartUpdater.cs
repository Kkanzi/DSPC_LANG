using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Net;
using System.ComponentModel;
using System.Configuration;

using Newtonsoft.Json;

namespace Solva.Framework.SmartUpdaterWeb
{
    public partial class SmartUpdaterWeb : Form
    {
        private delegate void CSafeSetMaximum(Int32 value);
        private delegate void CSafeSetValue(Int32 value);
        private delegate void CSafeSetText(string text);

        private WebClient wc;
        private List<UpdateInfo> lstUpdate;
        private List<UpdateInfo> lstOrg;
        private string strFileInfo;
        private int idx = 0;

        private CSafeSetMaximum cssm;
        private CSafeSetValue cssv;
        private CSafeSetText csst;

        private Boolean setBaseSize;

        public SmartUpdaterWeb()
        {
            InitializeComponent();

            cssm = new CSafeSetMaximum(CrossSafeSetMaximumMethod);
            cssv = new CSafeSetValue(CrossSafeSetValueMethod);
            csst = new CSafeSetText(CrossSafeSetTextMethod);

            wc = new WebClient();
        }

        private void SmartUpdater_Load(object sender, EventArgs e)
        {
            lstOrg = new List<UpdateInfo>();
            lstUpdate = new List<UpdateInfo>();
            wc.DownloadFileCompleted += new AsyncCompletedEventHandler(fileDownloadCompleted);
            wc.DownloadProgressChanged += new DownloadProgressChangedEventHandler(fileDownloadProgressChanged);

            UpdateFiles();
        }

        private void CrossSafeSetValueMethod(Int32 value)
        {
            if (pbFile.InvokeRequired)
                pbFile.Invoke(cssm, value);
            else
                pbFile.Value = value;
        }

        private void CrossSafeSetMaximumMethod(Int32 value)
        {
            if (pbFile.InvokeRequired)
                pbFile.Invoke(cssm, value);
            else
                pbFile.Maximum = value;
        }

        private void CrossSafeSetTextMethod(String text)
        {
            if (this.InvokeRequired)
                this.Invoke(csst, text);
            else
                this.Text = text;
        }

        private void fileDownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            if (!setBaseSize)
            {
                CrossSafeSetMaximumMethod((int)e.TotalBytesToReceive);
                setBaseSize = true;
            }

            // 받은 데이터 량을 나타낸다.
            CrossSafeSetValueMethod((int)e.BytesReceived);

            // 받은 데이터 / 받아야할 데이터 (퍼센트) 로 나타낸다.
            CrossSafeSetTextMethod(String.Format("{0:N0} / {1:N0} ({2:P})", e.BytesReceived, e.TotalBytesToReceive, (Double)e.BytesReceived / (Double)e.TotalBytesToReceive));
        }

        private void fileDownloadCompleted(object sender, AsyncCompletedEventArgs e)
        {
            setBaseSize = false;
            //if (e.Error != null && !string.IsNullOrEmpty(e.Error.Message))
            //{
            //    MessageBox.Show(e.Error.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            
            if (idx == lstUpdate.Count - 1)
            {
                File.WriteAllText(string.Format(@"{0}\{1}", Environment.CurrentDirectory, ConfigurationManager.AppSettings["FileInfo"]), strFileInfo);
                RunProgram();
            }
            else
            {
                idx++;
                DownloadUpdatedFile();
            }
        }

        private void DownloadUpdatedFile()
        {
            wc.DownloadFileAsync(new Uri(string.Format(@"{0}/{1}", ConfigurationManager.AppSettings["UpdateUrl"], lstUpdate[idx].FileName)), string.Format(@"{0}\{1}", Environment.CurrentDirectory, lstUpdate[idx].FileName));

            while (wc.IsBusy) { Application.DoEvents(); }
        }

        private void MakeUpdatedFileList(string fileName)
        {
            //파일 존재 확인
            if (!File.Exists(string.Format(@"{0}\{1}", Environment.CurrentDirectory, fileName)))
            {
                lstUpdate = lstOrg;
            }
            else
            {
                List<UpdateInfo> lstCurrent = JsonConvert.DeserializeObject<List<UpdateInfo>>(File.ReadAllText(string.Format(@"{0}\{1}", Environment.CurrentDirectory, fileName)));
                UpdateInfo updateInfo = null;
                foreach (UpdateInfo info in lstOrg)
                {
                    updateInfo = lstCurrent.Where(e => e.FileName == info.FileName && e.UpdateDate == info.UpdateDate).FirstOrDefault<UpdateInfo>();
                    if (updateInfo == null)
                    {
                        lstUpdate.Add(info);
                    }
                }
            }
        }

        private void UpdateFiles()
        {
            try
            {
                string fileName = ConfigurationManager.AppSettings["FileInfo"];
                strFileInfo = wc.DownloadString(string.Format(@"{0}/{1}", ConfigurationManager.AppSettings["UpdateUrl"], fileName));
                lstOrg = JsonConvert.DeserializeObject<List<UpdateInfo>>(strFileInfo);
                MakeUpdatedFileList(fileName);

                if (lstUpdate.Count > 0)
                {
                    DownloadUpdatedFile();
                }
                else
                {
                    RunProgram();
                }
            }
            catch (Exception ex)
            {
                RunProgram();
            }
        }

        public void RunProgram()
        {
            try
            {
                string fileToRun = AppConfigHelper.readAppSetting("runProgram");
                fileToRun = Path.Combine(Application.StartupPath, fileToRun);
                ProcessStartInfo info = new ProcessStartInfo();
                info.FileName = fileToRun;
                Process.Start(info);
            }
            catch (Exception ex)
            {
                //MessageBox.Show("실행할 프로그램을 설정하세요", "Smart Updater", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            finally
            {
                this.Close();
            }
        }
    }   // end of class

}   // end of namespace
