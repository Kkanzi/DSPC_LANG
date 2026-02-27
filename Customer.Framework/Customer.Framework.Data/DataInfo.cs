using System.Drawing;

namespace Customer.Framework.Data
{
    // 기타 데이터 정보
    public class DataInfo
    {
        // 소수점 자리수
        public static int DecimalPointControlLine = 4;
        public static int DecimalPointCpPpk = 2;
        public static int DecimalPointAvgStdVar = 4;
        public static int DecimalPointEtcStat = 2;
        public static int DecimalPointData = 4;

        public static string Auditor = "auditor";

        public static string TrendChartCode = "trend";

        public static string TrendChartOK = "OK";

        public static string TrendChartNG = "NG";

        public static string TrendChartValueOK = "0";

        public static string TrendChartValueNG = "1";

        public static string DataTypeStep = "단차";

        public static string DataTypeAngle = "각도";

        public static string DataTypeAbs = "절대값";

        public static string DataTypeFlat = "dtFlat"; //20190730 U1;

        public static string DataTypeKNewton = "KNewton";

        public static string DataTypeMinMax = "dtMinmax";

        public static string DataTypeMinMax4 = "dtMinmax4";

        public static string DataTypeMinMax6 = "dtMinmax6";

        public static string DataTypeSelect = "dtSelect";

        public static string DataTypeChoice = "dtChoice";

        public static string FinalAdmin = "finaladmin";

        public static string RoleAdmin = "admin";

        public static string DiagramSubFolder = "Diagrams";

        /// <summary>
        /// 데이터 읽기 기능을 위한 DataType
        /// </summary>
        public static string DataTypeDatabase = "dtDatabase";

        // PPK 등급 계산
        public static string getPpkGrade(double value)
        {
            string strGrade = "A";

            if (value >= 1.67) strGrade = "A";
            else if (value >= 1.33) strGrade = "B";
            else if (value >= 1.0) strGrade = "C";
            else if (value >= 0.67) strGrade = "D";
            else strGrade = "E";

            return strGrade;
        }

        // PPK 등급 계산
        public static Color getPpkColor(double value)
        {
            Color colGrade = Color.Lime;

            if (value >= 1.67) colGrade = Color.Lime;
            else if (value >= 1.33) colGrade = Color.PaleGreen;
            else if (value >= 1.0) colGrade = Color.Yellow;
            else if (value >= 0.67) colGrade = Color.Orange;
            else colGrade = Color.Red;

            return colGrade;
        }


    }   // end of class

}   // end of namespace
