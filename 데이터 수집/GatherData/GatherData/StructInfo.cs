using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Configuration;
using System.Runtime.InteropServices;

namespace GatherData
{
    public class StructInfo
    {
        //DB Connection 정보
        public static string DBConnectionString = "";


        public static int PORT_USE_CNT = int.Parse(ConfigurationManager.AppSettings["PORT_USE_CNT"]);

        public static string COMNO = ConfigurationManager.AppSettings["COMNO"];
        public static int BAUDRATE = int.Parse(ConfigurationManager.AppSettings["BAUDRATE"]);
        public static int DATABIT = int.Parse(ConfigurationManager.AppSettings["DATABIT"]);
        public static string PARITYBIT = ConfigurationManager.AppSettings["PARITYBIT"];
    }
}
