using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;

namespace Solva.Framework.SmartUpdater
{
    static class Program
    {
        /// <summary>
        /// 해당 응용 프로그램의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // DB 연결
            MsSqlHelper dbManager = null;
            string connString = clsCrypt.RSADecrypt(AppConfigHelper.getConnectionString("StandardSpc"));
            dbManager = new MsSqlHelper(connString);

            doUpdate(dbManager);
        }

        static void doUpdate(MsSqlHelper dbManager)
        {
            // 현재 파일리스트
            string strQuery = @"SELECT FILE_ID, FILE_VERSION FROM TBL_COM_FILEUPLOAD 
                               WHERE SITE_ID = '{0}' ORDER BY FILE_ID ";
            strQuery = string.Format(strQuery, AppConfigHelper.readAppSetting("siteID"));
            DataTable dtServerFile = null;
            DataTable dtLocalFile = null;

            try
            {
                dtServerFile = dbManager.DirectQuery(strQuery);
                dtServerFile.TableName = "UpdateFile";
                dtServerFile.WriteXml(System.IO.Path.Combine(Application.StartupPath, "serverFile.xml"));

                // 로컬 파일리스트
                string localFile = System.IO.Path.Combine(Application.StartupPath, "localFile.xml");
                dtLocalFile = new DataTable("UpdateFile");
                dtLocalFile.Columns.Add("FILE_ID", typeof(string));
                dtLocalFile.Columns.Add("FILE_VERSION", typeof(string));

                try
                {
                    dtLocalFile.ReadXml(localFile);
                }
                catch
                {
                }
            }
            catch(Exception ex)
            {
                string strMessage = ex.ToString();
                DialogResult dr = MessageBox.Show("업데이터 서버 접속에 문제가 있습니다. 이전 프로그램을 실행하시겠습니까?", "[알림]", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (dr == DialogResult.Yes)
                {
                    runProgram();
                }

                return;
            }

            // 업데이트할 파일목록
            List<string> fileToUpdate = new List<string>();

            foreach (DataRow serverDR in dtServerFile.Rows)
            {
                string serverID = serverDR["FILE_ID"].ToString();
                string severVer = serverDR["FILE_VERSION"].ToString();

                bool updateFile = true;
                foreach (DataRow localDR in dtLocalFile.Rows)
                {
                    string localID = localDR["FILE_ID"].ToString();
                    string localVer = localDR["FILE_VERSION"].ToString();

                    if (serverID == localID && string.Compare(localVer, severVer) >= 0)
                    {
                        updateFile = false;
                        break;
                    }
                }

                if (updateFile) fileToUpdate.Add(serverID);
            }

            if (fileToUpdate.Count > 0)
            {
                DialogResult dr = MessageBox.Show("업데이트 내용이 있습니다. 진행하시겠습니까?", "Smart Updater", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new SmartUpdater(dbManager, fileToUpdate));
                }
                else
                {
                    runProgram();
                }
            }
            else
            {
                runProgram();
            }
        }

        // 프로그램 실행
        static void runProgram()
        {
            try
            {
                string fileToRun = AppConfigHelper.readAppSetting("runProgram");
                fileToRun = System.IO.Path.Combine(Application.StartupPath, fileToRun);

                ProcessStartInfo info = new ProcessStartInfo();
                info.FileName = fileToRun;
                Process.Start(info);
            }
            catch
            {
                MessageBox.Show("실행할 프로그램 설정이 안되어있습니다.", "Smart Updater", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }   // end of class

}   // end of namespace
