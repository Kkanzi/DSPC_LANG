using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace AppConfigEncrypter
{
    public partial class FrmMain : Form
    {
        private List<string> fileList = new List<string>();

        public FrmMain()
        {
            InitializeComponent();
        }

        private DateTime Delay(int MS)
        {
            DateTime ThisMoment = DateTime.Now;
            TimeSpan duration = new TimeSpan(0, 0, 0, 0, MS);
            DateTime AfterWards = ThisMoment.Add(duration);

            while (AfterWards >= ThisMoment)
            {
                Application.DoEvents();
                ThisMoment = DateTime.Now;
            }

            return DateTime.Now;
        }

        public void BackupConfigFile(string fileName)
        {
            string destPath = fileName.Replace(".config", $@".config.bak.{DateTime.Now.ToString("yyyyMMdd HHmmssfff")}");
            File.Copy(fileName, destPath);
            Delay(10);
        }

        public void EncryptAppConfig(bool encrypt, string openFileName)
        {
            Configuration configuration = null;

            try
            {
                configuration = ConfigurationManager.OpenExeConfiguration(openFileName);

                BackupConfigFile(configuration.FilePath);

                ConnectionStringsSection configSection = configuration.GetSection("connectionStrings") as ConnectionStringsSection;

                if ((!(configSection.ElementInformation.IsLocked)) && (!(configSection.SectionInformation.IsLocked)))
                {
                    if (encrypt)
                    {
                        if (!configSection.SectionInformation.IsProtected)
                        {
                            configSection.SectionInformation.ProtectSection("DataProtectionConfigurationProvider");
                        }
                    }
                    else
                    {
                        if (configSection.SectionInformation.IsProtected)
                        {
                            configSection.SectionInformation.UnprotectSection();
                        }
                    }

                    configSection.SectionInformation.ForceSave = true;
                }

                AppSettingsSection configSection2 = configuration.GetSection("appSettings") as AppSettingsSection;
                if ((!(configSection2.ElementInformation.IsLocked)) && (!(configSection2.SectionInformation.IsLocked)))
                {
                    if (encrypt)
                    {
                        if (!configSection2.SectionInformation.IsProtected)
                        {
                            configSection2.SectionInformation.ProtectSection("DataProtectionConfigurationProvider");
                        }
                    }
                    else
                    {
                        if (configSection2.SectionInformation.IsProtected)
                        {
                            configSection2.SectionInformation.UnprotectSection();
                        }
                    }

                    configSection2.SectionInformation.ForceSave = true;
                }

                configuration.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public List<string> OpenFileDialogWin()
        {
            List<string> lstReturn = new List<string>();

            OpenFileDialog openDialog = new OpenFileDialog();

            openDialog.InitialDirectory = Environment.CurrentDirectory.Equals(Application.StartupPath) ? Environment.SpecialFolder.MyDocuments.ToString() : Environment.CurrentDirectory;
            openDialog.Filter = "실행파일 (*.exe) |*.exe";

            if (openDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string ext = openDialog.SafeFileName.Substring(openDialog.SafeFileName.LastIndexOf('.'));
                if (ext.Equals(".exe"))
                {
                    lstReturn.Add(openDialog.FileName);
                    lstReturn.Add(openDialog.SafeFileName);
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("실행파일이 아닙니다.", "경고");
                }
            }
            return lstReturn;
        }
       
        private void LoadConfigFile(string ExeFileName)
        {
            string filename = ExeFileName.Replace(".exe", ".exe.config");
            string strTempMessage = File.ReadAllText(filename);
            txtMain.Text = strTempMessage;

            DisplayPathInfo(ExeFileName, filename);
        }

        private void SaveConfigFile(string ExeFileName)
        {
            string filename = ExeFileName.Replace(".exe", ".exe.config");

            BackupConfigFile(filename);

            string strData = txtMain.Text.Replace("\n", "\r\n");

            File.WriteAllText(filename, strData, Encoding.UTF8);
        }


        private void DisplayPathInfo(string ExeFileName, string ConfigFileName)
        {
            txtPath.Text = $@" - 실행파일 경로 : {ExeFileName}
 - 설정파일 경로 : {ConfigFileName}";
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                fileList = OpenFileDialogWin();

                if (fileList.Count > 0)
                {
                    LoadConfigFile(fileList[0]);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (fileList.Count == 0) return;

                if(chkModify.Checked)
                {
                    SaveConfigFile(fileList[0]);
                }

                bool isEncrypt = false;

                if (chkIsEntrypt.Checked) isEncrypt = true;
                else isEncrypt = false;

                EncryptAppConfig(isEncrypt, fileList[0]);

                LoadConfigFile(fileList[0]);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void chkModify_CheckStateChanged(object sender, EventArgs e)
        {
            try
            {
                CheckBox control = sender as CheckBox;

                if(control.Checked)
                {
                    txtMain.ReadOnly = false; 
                }
                else
                {
                    txtMain.ReadOnly = true;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
