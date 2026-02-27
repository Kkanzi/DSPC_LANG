using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Solva.Framework.SmartUpdater
{
    public partial class SmartUpdater : Form
    {
        // DB관리자
        MsSqlHelper dbManager = null;

        // 업데이트할 파일
        List<string> fileToUpdate = null;

        public SmartUpdater(MsSqlHelper dbMan, List<string> files)
        {
            InitializeComponent();
            this.dbManager = dbMan;
            this.fileToUpdate = files;

            this.pbFile.Maximum = files.Count;
        }

        private void SmartUpdater_Load(object sender, EventArgs e)
        {
            // 파일 다운
            string[] files = fileToUpdate.ToArray<string>();
            string strFiles = "'" + string.Join("', '", files) + "' ";
            string strSite = AppConfigHelper.readAppSetting("siteID");
            string strQuery = string.Format("Select FILE_ID, FILE_IMAGE From TBL_COM_FILEUPLOAD Where SITE_ID = '{0}' AND FILE_ID in ({1}) ", strSite, strFiles);
            DataTable dtFile = dbManager.DirectQuery(strQuery);

            int fileIndex = 0;
            foreach (DataRow dr in dtFile.Rows)
            {
                // 프로그래스 바
                fileIndex++;
                this.pbFile.Value = fileIndex;
                this.lblFile.Text = dr["FILE_ID"].ToString();

                // 파일복사
                byte[] fileImage = (byte[])dr["FILE_IMAGE"];
                string fileDown = Path.Combine(Application.StartupPath, dr["FILE_ID"].ToString());

                FileStream fs = new FileStream(fileDown, FileMode.OpenOrCreate, FileAccess.Write);
                fs.Write(fileImage, 0, fileImage.Length);
                fs.Close();
            }

            // serverFile.xml을 localFile.xml로 변경
            FileInfo fiServer = new FileInfo(System.IO.Path.Combine(Application.StartupPath, "serverFile.xml"));
            FileInfo fiLocal = new FileInfo(System.IO.Path.Combine(Application.StartupPath, "localFile.xml"));
            if (fiLocal.Exists) fiLocal.Delete();

            fiServer.MoveTo(System.IO.Path.Combine(Application.StartupPath, "localFile.xml"));

            // 프로그램 실행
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
            finally
            {
                this.Close();
            }

        }

    }   // end of class

}   // end of namespace
