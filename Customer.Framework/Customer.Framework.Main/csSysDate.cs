using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.Runtime.InteropServices;

namespace Customer.Framework.Main
{
    public class cSysDate
    {
        [DllImport("Kernel32.dll")]
        public static extern void SetSystemTime([In] SystemTime st);

        public cSysDate()
        {

        }

        public bool msSysDate(String sDateTime)
        {
            try
            {
                SystemTime st = new SystemTime();
                st.year = Convert.ToUInt16(sDateTime.Substring(0, 4));
                st.month = Convert.ToUInt16(sDateTime.Substring(4, 2));
                st.day = Convert.ToUInt16(sDateTime.Substring(6, 2));
                st.hour = Convert.ToUInt16(sDateTime.Substring(8, 2));
                st.minute = Convert.ToUInt16(sDateTime.Substring(10, 2));
                st.second = Convert.ToUInt16(sDateTime.Substring(12, 2));

                DateTime dt = new DateTime(st.year, st.month, st.day, st.hour, st.minute, st.second);

                dt = dt.AddHours(-9);

                st.year = Convert.ToUInt16(dt.Year);
                st.month = Convert.ToUInt16(dt.Month);
                st.day = Convert.ToUInt16(dt.Day);
                st.hour = Convert.ToUInt16(dt.Hour);
                st.minute = Convert.ToUInt16(dt.Minute);
                st.second = Convert.ToUInt16(dt.Second);

                SetSystemTime(st);

                return true;
            }
            catch 
            {
                return false;
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public class SystemTime
    {
        public ushort year;
        public ushort month;
        public ushort dayofweek;
        public ushort day;
        public ushort hour;
        public ushort minute;
        public ushort second;
        public ushort milliseconds;
    }
}
