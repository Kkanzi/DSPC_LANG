using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

using Solva.Framework.DB;

namespace Solva.Framework.FileUploader
{
    public partial class FileUploader : Form
    {
        // DB Helper
        MsSqlHelper dbManager = null;
        String siteID = string.Empty;

        // DB 접속여부
        bool bDBConnected = true;

        public FileUploader()
        {
            InitializeComponent();

            // 설정
            this.setEnvironments();
        }

        // 환경설정
        private void setEnvironments()
        {
            // DB 연결
            this.connectDatabase();

            // 사이트ID 가져오기
            this.siteID = AppConfigHelper.readAppSetting("siteID");

            // 최신버젼 읽어오기
            this.txtFileVersion.Text = AppConfigHelper.readAppSetting("lastedVer");
            this.Text += " : " + AppConfigHelper.readAppSetting("siteName");

            // 파일리스트하기
            try
            {
                this.listFiles();
            }
            catch (Exception ex)
            {
                string strMessage = ex.ToString();
                MessageBox.Show("파일배포 서버 접속에 문제가 있습니다. 관리자에게 문의하세요.", "[알림]", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.bDBConnected = false;
            }
        }

        // DB 연결
        private void connectDatabase()
        {
            string connString = AppConfigHelper.getConnectionString("dbConnString01");
            this.dbManager = new MsSqlHelper(connString);
        }

        // 파일 등록
        private void btnAddFile_Click(object sender, EventArgs e)
        {
            string strVersion = this.txtFileVersion.Text.Replace("-", "").Trim();

            if (string.IsNullOrEmpty(strVersion) || strVersion.Length != 10)
            {
                MessageBox.Show("파일버젼을 잘 입력해주세요.", this.Text);
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            ofd.RestoreDirectory = true;
            ofd.Filter = "All File|*.*";
            DialogResult dr = ofd.ShowDialog();
            if (dr == DialogResult.OK)
            {
                int iResult=AddFiles(strVersion, ofd.FileNames, ofd.SafeFileNames);

                if (iResult > 0)
                {
                    AppConfigHelper.writeAppSettng("lastedVer", strVersion);
                    MessageBox.Show("파일이 저장되었습니다.", this.Text);

                    // 파일리스트하기
                    this.listFiles();
                }
                else
                {
                    MessageBox.Show("저장된 파일이 없습니다.", this.Text);
                }
            }

        }

        private int AddFiles(string strVersion, string[] files, string[] safeFiles)
        {
            int iResult = 0;
            for (int i = 0; i < files.Length; i++)
            {
                // 파일읽기
                string strFile = files[i];
                string strFileName = safeFiles?[i] ?? System.IO.Path.GetFileName(strFile);
                FileStream fs = new FileStream(strFile, FileMode.Open, FileAccess.Read);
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

                strQuery = string.Format(strQuery, this.siteID, strFileName, strVersion);

                SqlCommand sc = dbManager.GetSqlQueryCommand(strQuery);
                dbManager.AddInParameter(sc, "@fileImage", SqlDbType.VarBinary, fileImage);
                iResult += dbManager.ExecuteNonQuery(sc);

                
            }

            return iResult;
        }

        // 파일 리스트
        private void listFiles()
        {
            // 초기화
            this.lvFileList.Items.Clear();
            //this.cboFiles.Items.Clear();

            string strQuery = @"SELECT FILE_ID, FILE_VERSION, CONVERT(VARCHAR(16), INSERT_DT, 121) INSERT_DT, CONVERT(VARCHAR(16), UPDATE_DT, 121) UPDATE_DT
                                FROM TBL_COM_FILEUPLOAD
                                WHERE SITE_ID = '{0}'
                                ORDER BY UPDATE_DT DESC, INSERT_DT DESC ";
            strQuery = string.Format(strQuery, this.siteID);
            DataTable dtFiles = dbManager.DirectQuery(strQuery);

            for(int i=1; i<=dtFiles.Rows.Count; i++)
            {
                // 리스트뷰
                DataRow dr = dtFiles.Rows[i-1];
                ListViewItem lvi = new ListViewItem(i.ToString());
                lvi.SubItems.Add(dr["FILE_ID"].ToString());
                lvi.SubItems.Add(dr["FILE_VERSION"].ToString());
                lvi.SubItems.Add(dr["INSERT_DT"].ToString());
                lvi.SubItems.Add(dr["UPDATE_DT"].ToString());
                this.lvFileList.Items.Add(lvi);

                // 콤보박스
                //this.cboFiles.Items.Add(dr["FILE_ID"].ToString());
            }
        }


        private void DeleteFile()
        {
            if (this.lvFileList.SelectedItems.Count < 0)
            {
                MessageBox.Show("삭제할 파일을 선택해주세요.", this.Text);
                return;
            }

            DialogResult dr = MessageBox.Show("선택한 파일을 삭제하시겠습니까?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == System.Windows.Forms.DialogResult.Yes)
            {
                int iResult = 0;
                foreach (ListViewItem item in lvFileList.SelectedItems)
                {
                    string strFileName = item.SubItems[1].Text;
                    string strQuery = "DELETE FROM TBL_COM_FILEUPLOAD WHERE SITE_ID = '{0}' AND FILE_ID = '{1}' ";
                    strQuery = string.Format(strQuery, this.siteID, strFileName);

                    iResult += this.dbManager.DirectNonQuery(strQuery);
                }

                if (iResult > 0)
                {
                    MessageBox.Show("파일이 삭제되었습니다.", this.Text);

                    // 파일리스트하기
                    this.listFiles();
                }
                else
                {
                    MessageBox.Show("삭제된 파일이 없습니다.", this.Text);
                }
            }
        }
        // 파일 삭제
        private void btnDeleteFile_Click(object sender, EventArgs e)
        {
            DeleteFile();
        }

        // 폼로드
        private void FileUploader_Load(object sender, EventArgs e)
        {
            if (this.bDBConnected == false)
            {
                this.Close();
            }
        }

        private void lvFileList_DragDrop(object sender, DragEventArgs e)
        {
            string strVersion = this.txtFileVersion.Text.Replace("-", "").Trim();
            string[] s = (string[])e.Data.GetData(DataFormats.FileDrop, false);
            int iResult = AddFiles(strVersion, s, null);
            if (iResult > 0)
            {
                AppConfigHelper.writeAppSettng("lastedVer", strVersion);
                MessageBox.Show("파일이 저장되었습니다.", this.Text);

                // 파일리스트하기
                this.listFiles();
            }
            else
            {
                MessageBox.Show("저장된 파일이 없습니다.", this.Text);
            }
        }

        private void lvFileList_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.All;
            else
                e.Effect = DragDropEffects.None;
        }

        private void lvFileList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A && e.Control)
            {
                foreach (ListViewItem item in lvFileList.Items)
                {
                    item.Selected = true;
                }
            }

            if (e.KeyCode == Keys.Delete)
            {
                DeleteFile();
            }

            e.SuppressKeyPress = true;
        }
    }   // end of class

}   // end of namespace
