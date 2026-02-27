using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Net;
using System.ComponentModel;
using System.Configuration;

using Newtonsoft.Json;
using Solva.Framework.DB;

namespace Solva.Framework.DownloadOnlyWebtoDB
{
    public partial class DownloadOnlyWebtoDB : Form
    {
        MsSqlHelper dbManager = null;
        bool bDBConnected = true;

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

        public DownloadOnlyWebtoDB()
        {
            InitializeComponent();

            connectDatabase();

            string strLocalPath = ConfigurationManager.AppSettings["DownloadPath"];
            if (!Directory.Exists(strLocalPath)) Directory.CreateDirectory(strLocalPath);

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
                SendDB(idx);

                File.WriteAllText(string.Format(@"{0}\{1}", ConfigurationManager.AppSettings["DownloadPath"], ConfigurationManager.AppSettings["FileInfo"]), strFileInfo);
                this.Close();
            }
            else
            {
                SendDB(idx);

                idx++;
                DownloadUpdatedFile();
            }
        }

        private void DownloadUpdatedFile()
        {
            string fileFullPath = Path.Combine(ConfigurationManager.AppSettings["DownloadPath"], lstUpdate[idx].FileName);
            wc.DownloadFileAsync(new Uri(string.Format(@"{0}/{1}", ConfigurationManager.AppSettings["UpdateUrl"], lstUpdate[idx].FileName)), fileFullPath);

            while (wc.IsBusy) { Application.DoEvents(); }
        }

        private int SendDB(int setFileidx)
        {
            int iResult = 0;
            string siteID = AppConfigHelper.readAppSetting("siteID");
            string strVersion = lstUpdate[setFileidx].UpdateDate.ToString("yyyyMMddHHmmss");
            string strFilePath = Path.Combine(ConfigurationManager.AppSettings["DownloadPath"], lstUpdate[setFileidx].FileName);
            // 파일읽기
            string strFileName = System.IO.Path.GetFileName(strFilePath);
            FileStream fs = new FileStream(strFilePath, FileMode.Open, FileAccess.Read);
            byte[] fileImage = new byte[fs.Length];

            BinaryReader br = new BinaryReader(fs);
            br.Read(fileImage, 0, Convert.ToInt32(fs.Length));
            br.Close();
            fs.Close();

            // 파일보내기
            string strQuery = @"IF NOT EXISTS ( SELECT * FROM TBL_COM_FILEUPLOAD WHERE SITE_ID = '{0}' AND FILE_ID = '{1}' )
	                                BEGIN
		                                INSERT INTO TBL_COM_FILEUPLOAD (SITE_ID, FILE_ID, FILE_VERSION, FILE_IMAGE, INSERT_DT)
		                                VALUES ('{0}', '{1}', '{2}', @fileImage, getdate())
	                                END
                                ELSE
	                                BEGIN
		                                UPDATE TBL_COM_FILEUPLOAD
		                                SET	 FILE_IMAGE = @fileImage, FILE_VERSION = '{2}', UPDATE_DT = getdate()
		                                WHERE SITE_ID = '{0}' AND FILE_ID = '{1}'
	                            END ";

            strQuery = string.Format(strQuery, siteID, strFileName, strVersion);

            SqlCommand sc = dbManager.GetSqlQueryCommand(strQuery);
            dbManager.AddInParameter(sc, "@fileImage", SqlDbType.VarBinary, fileImage);
            iResult += dbManager.ExecuteNonQuery(sc);

            return iResult;
        }


        private void MakeUpdatedFileList(string fileName)
        {
            //파일 존재 확인
            if (!File.Exists(string.Format(@"{0}\{1}", ConfigurationManager.AppSettings["DownloadPath"], fileName)))
            {
                lstUpdate = lstOrg;
            }
            else
            {
                List<UpdateInfo> lstCurrent = JsonConvert.DeserializeObject<List<UpdateInfo>>(File.ReadAllText(string.Format(@"{0}\{1}", ConfigurationManager.AppSettings["DownloadPath"], fileName)));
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
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                this.Close();
            }
        }

        private void connectDatabase()
        {
            string connStringMsSQL = clsCrypt.RSADecrypt(AppConfigHelper.getConnectionString("StandardSpc"));
            this.dbManager = new MsSqlHelper(connStringMsSQL);
        }
    }   // end of class
}   // end of namespace
