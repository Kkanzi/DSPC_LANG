using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Threading;

namespace GatherData
{
    static class Program
    {
        /// <summary>
        /// 해당 응용 프로그램의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool flag = true;
            bool USE_WATCHDOG_GATHER = true;

            Mutex watchdog;

            if (USE_WATCHDOG_GATHER)
            {
                watchdog = new Mutex(true, "VMU_WATCHDOG_GATHER", out flag);

                if (flag)
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new MainForm());

                    watchdog.ReleaseMutex();
                }
                else
                {
                    MessageBox.Show("프로그램이 이미 실행중입니다.", "계근데이터 수집기", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
        }
    }
}
