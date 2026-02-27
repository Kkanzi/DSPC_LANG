using System;
using System.Threading;
using System.Windows.Forms;

namespace Customer.Server.CalculateStatistics
{
    static class Program
    {
        /// <summary>
        /// 해당 응용 프로그램의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            bool bNew;
            string mutexName = "Customer.Server.CalculateStatistics";
            Mutex mutexServer = new Mutex(true, mutexName, out bNew);

            if (bNew)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new frmMain(args));
            }
            else
            {
                string strMessage = "{0}가 이미 실행중입니다.";
                //MessageBox.Show(string.Format(strMessage, mutexName), "[알림]", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }   // end of class

}   // end of namespace
