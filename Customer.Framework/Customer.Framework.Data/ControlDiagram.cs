using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Customer.Framework.Data
{
    public class ControlDiagram
    {
        ConnecNetworkFolder connectNetworkFolder = new ConnecNetworkFolder();

        public string GetLocalFilePath(string strFileName)
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), DataInfo.DiagramSubFolder);
            return Path.Combine(path, strFileName);
        }

        public string GetServerFilePath(string strFileName)
        {
            string serverfolder = Query.Instance.GetCodeText("server_info", "folder");
            return Path.Combine(serverfolder, strFileName);
        }

        public void CreateLocalDiagramSubFolder()
        {
            string sDirPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), DataInfo.DiagramSubFolder);
            CreateFolder(sDirPath);
        }

        public void CreateFolder(string FilePath)
        {
            DirectoryInfo di = new DirectoryInfo(FilePath);
            if (!di.Exists) di.Create();
        }

        public bool CheckExistsDiagram(string strLocalFilePath)
        {
            FileInfo fileInfo = new FileInfo(strLocalFilePath);

            if (fileInfo.Exists) return true;
            else return false;
        }

        public bool UploadDiagram(string strServerLocation, string strLocalFilePath, string strServerFilePath, string strUserId, string strPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(strLocalFilePath) || string.IsNullOrEmpty(strServerFilePath)) return false;

                connectNetworkFolder.ConnectRemoteServer(strServerLocation, strUserId, strPassword);
                
                string filepath = Path.GetDirectoryName(strServerFilePath);
                CreateFolder(filepath);
                File.Copy(strLocalFilePath, strServerFilePath);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
            finally
            {
                connectNetworkFolder.CloseRemoteServer(strServerFilePath);
            }
        }

        public string DownloadDiagram(string strServerLocation, string strFileName, string strUserId, string strPassword)
        {
            string strLocalFilePath = string.Empty;
            string strServerFilePath = string.Empty;

            try
            {
                strLocalFilePath = GetLocalFilePath(strFileName);
                bool exists = CheckExistsDiagram(strLocalFilePath);
                if (exists) return strLocalFilePath;

                CreateLocalDiagramSubFolder();

                strServerFilePath = Path.Combine(strServerLocation, strFileName);

                connectNetworkFolder.ConnectRemoteServer(string.Format(@"{0}", strServerFilePath), strUserId, strPassword);

                File.Copy(strServerFilePath, strLocalFilePath);
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
            finally
            {
                connectNetworkFolder.CloseRemoteServer(strServerFilePath);
            }

            return strLocalFilePath;
        }
    }
}
