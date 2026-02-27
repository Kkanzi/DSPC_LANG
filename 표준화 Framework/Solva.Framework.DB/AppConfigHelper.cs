using System.Configuration;

namespace Solva.Framework.DB
{
    public class AppConfigHelper
    {
        public static string getConnectionString(string connectionName)
        {
            string sRtn = string.IsNullOrEmpty(connectionName) ?
                ConfigurationManager.ConnectionStrings[1].ConnectionString :
                ConfigurationManager.ConnectionStrings[connectionName].ConnectionString;

            return sRtn;
        }

        // config 파일에서 읽기
        public static string readAppSetting(string keyName)
        {
            string strReturn = string.Empty;
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            foreach (string key in currentConfig.AppSettings.Settings.AllKeys)
            {
                if (key.StartsWith(keyName))
                {
                    strReturn = currentConfig.AppSettings.Settings[keyName].Value;
                    break;
                }
            }
            
            return strReturn;
        }

        // config 파일에 쓰기
        public static bool writeAppSettng(string keyName, string value)
        {
            Configuration currentConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            if (currentConfig.AppSettings.Settings.Count != 0)
            {
                bool bIsKey = false;
                foreach (string key in currentConfig.AppSettings.Settings.AllKeys)
                {
                    if (key.StartsWith(keyName))
                    {
                        currentConfig.AppSettings.Settings[keyName].Value = value;
                        bIsKey = true;
                        break;
                    }
                }
                if (bIsKey == false)
                {
                    currentConfig.AppSettings.Settings.Add(keyName, value);
                }
            }
            else
            {
                currentConfig.AppSettings.Settings.Add(keyName, value);
            }

            currentConfig.Save();
            ConfigurationManager.RefreshSection("appSettings"); // 내용갱신

            return true;
        }

        public static string GetConnectionString(string exeFileName, string key)
        {
            string filename = exeFileName.Replace(".exe", ".exe.config");

            ExeConfigurationFileMap configFileMap = new ExeConfigurationFileMap();
            configFileMap.ExeConfigFilename = filename;

            // Get the mapped configuration file.
            Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);

            return config.ConnectionStrings.ConnectionStrings[key].ConnectionString;
        }

        public static string GetAppSettings(string exeFileName, string key)
        {
            string filename = exeFileName.Replace(".exe", ".exe.config");

            ExeConfigurationFileMap configFileMap = new ExeConfigurationFileMap();
            configFileMap.ExeConfigFilename = filename;

            // Get the mapped configuration file.
            Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);

            string strReturn = string.Empty;

            foreach (string currkey in config.AppSettings.Settings.AllKeys)
            {
                if (currkey.StartsWith(key))
                {
                    strReturn = config.AppSettings.Settings[key].Value;
                    break;
                }
            }

            return strReturn;
        }
    }   // end of class
}   // end of namespace