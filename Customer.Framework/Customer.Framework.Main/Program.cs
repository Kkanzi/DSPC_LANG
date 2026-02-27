using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Solva.Framework.DB;
using System.Threading;
using Customer.Framework.Data;

namespace Customer.Framework.Main
{
    static class Program
    {
        /// <summary>
        /// 해당 응용 프로그램의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            string mtxName = "HD.DSPC";
            bool isNew = true;
            Mutex mutex = new Mutex(true, mtxName, out isNew);

            if (isNew == false)
            {
                MessageBox.Show("이미 실행중 입니다.");
                return;
            }
            else
            {
                // 실행
                mutex.ReleaseMutex();
            }

            // DB 연결
            MsSqlHelper dbManager = null;
            //string connString = AppConfigHelper.getConnectionString("StandardSpc");
            // config파일에서 접속정보 부분 자체를 RSA방식으로 암호화된문자열로 저장
            string strEncryptConnString = AppConfigHelper.getConnectionString("StandardSpc");
            string connString = clsCrypt.RSADecrypt(strEncryptConnString);
            dbManager = new MsSqlHelper(connString);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 폰트설정
            DevExpress.Utils.AppearanceObject.DefaultFont = new System.Drawing.Font("굴림", 9F);

            // 로그인 창
            frmLogin loginForm = new frmLogin(dbManager);
            DialogResult dr = loginForm.ShowDialog();

            if (dr == DialogResult.Yes)
            {
                Application.Run(new frmMain(dbManager));
            }
        }

    }   // end of class

}   // end of namespce
