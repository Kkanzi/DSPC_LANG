using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace Solva.Framework.DB
{
    // 로그메시지 관리자
    public class LogHelper
    {
        public static MsSqlHelper dbManager = null;
        public static string programID = string.Empty;

        // DB에 로그쌓기
        public static void writeLogOnDB(string formID, string functionID, string logMessage)
        {
            try
            {
                // 쿼리문장 작성
                string strQuery = @"Insert Into TBL_COM_LOG (PROGRAM_ID, FORM_ID, INSERT_DT, FUNCTION_ID, LOG_MESSAGE)
                                    Values ('{0}', '{1}', getdate(), '{2}', '{3}') ";
                strQuery = string.Format(strQuery, programID, formID, functionID, logMessage);

                // 쿼리실행
                dbManager.DirectNonQuery(strQuery);
            }
            catch
            {
            }
        }

        // File에 로그쌓기
        public static void writeLogOnFile(string formID, string functionID, string logMessage)
        {
            try
            {
                DateTime dtNow = DateTime.Now;
                string path = string.Format("{0}{1}Log{1}{2}{1}{3}{1}", System.Windows.Forms.Application.StartupPath, Path.DirectorySeparatorChar, dtNow.Year, dtNow.Month);
                string filename = string.Format("LogFile_{0}.txt", dtNow.ToString("yyyy-MM-dd"));
                if (Directory.Exists(path) == false) Directory.CreateDirectory(path);

                string strMessage = string.Format("[{0}][{1}][{2}] {3}\r\n", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), formID, functionID, logMessage);
                System.IO.File.AppendAllText(path + filename, strMessage);
            }
            catch
            {
            }
        }

        // DB와 File에 로그쌓기
        public static void writeLog(string formID, string functionID, string logMessage)
        {
            // DB에 쌓기
            LogHelper.writeLogOnDB(formID, functionID, logMessage);

            // File에 쌓기
            LogHelper.writeLogOnFile(formID, functionID, logMessage);
        }

    }   // end of class

}   // end of namespace
