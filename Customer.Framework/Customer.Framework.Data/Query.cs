using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Solva.Framework.DB;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Sockets;

namespace Customer.Framework.Data
{
    public class Query
    {
        private static Query m_Instance = new Query();
        public static Query Instance
        {
            get
            {
                return m_Instance;
            }
        }

        //string connStringMsSQL = clsCommonFunction.GetConnectionString("StandardSpc");
        //string connStringMsSQL = AppConfigHelper.getConnectionString("StandardSpc");

        // config파일에서 접속정보 부분 자체를 RSA방식으로 암호화된문자열로 저장
        string connStringMsSQL = clsCrypt.RSADecrypt(AppConfigHelper.getConnectionString("StandardSpc"));
        MsSqlHelper dbManagerMsSQL;

        string nameField = "NAME_K";

        public string strLogInCode = string.Empty;

        public string VendorCode = string.Empty;

        private Query()
        {
            if (dbManagerMsSQL == null)
            {
                dbManagerMsSQL = new MsSqlHelper(connStringMsSQL);
            }
        }

        #region 기초정보

        public DataTable getMultiLanguage(string Namefield)
        {
            string strQuery = $"SELECT ID, {Namefield} NAME FROM TBL_COM_MULTILANGUAGE";

            return dbManagerMsSQL.DirectQuery(strQuery);
        }

        public string GetImageURL(string strFactory, string strLineId, string strProcId, string strGodsId, string strInspId)
        {
            string strUrl = string.Empty;

            string strQuery = string.Format(@"
SELECT PATH
FROM TBL_COM_ASSEMBLY_DIAGRAM 
WHERE FACT_ID = '{0}' AND PROC_ID = '{1}' AND LINE_ID = '{2}' AND GODS_ID = '{3}' AND INSP_ID = '{4}'
", strFactory, strLineId, strProcId, strGodsId, strInspId);
            DataTable dtTemp = this.dbManagerMsSQL.DirectQuery(strQuery);

            if (dtTemp.Rows.Count > 0)
            {
                strUrl = dtTemp.Rows[0][0].ToString();
            }

            return strUrl;
        }

        public string GetCodeText(string strCodeGroup, string strCode)
        {
            string strText = string.Empty;

            string strQuery = string.Format(@"
SELECT {0} 
FROM TBL_COM_CODEINFO 
WHERE GROUP_CODE = '{1}' AND CODE = '{2}'
", MultiLanguageInfo.GetNameField(UserInfo.UserLang), strCodeGroup, strCode);
            DataTable dtTemp = this.dbManagerMsSQL.DirectQuery(strQuery);

            if (dtTemp.Rows.Count > 0)
            {
                strText = dtTemp.Rows[0][0].ToString();
            }

            return strText;
        }

        public bool GetIsCasInput()
        {
            string strValue = GetCodeText("DataInput", "dtIsCasInput");

            if (strValue == "1") return true;
            else return false;
        }

        public string GetSixmCodeText(string strCode, string type)
        {
            string strText = string.Empty;

            string strQuery = string.Format(@"
SELECT {0} 
FROM TBL_COM_CODEINFO 
WHERE GROUP_CODE LIKE 'sixm_%_{1}' AND CODE = '{2}'
", this.nameField, type, strCode);
            DataTable dtTemp = this.dbManagerMsSQL.DirectQuery(strQuery);

            if (dtTemp.Rows.Count > 0)
            {
                strText = dtTemp.Rows[0][0].ToString();
            }

            return strText;
        }

        public DataTable GetMenuAuthority(string roleId)
        {
            string sb = $@"SELECT MENU_ID, ISNULL(EDITABLE_YN, 'Y') EDITABLE_YN FROM TBL_COM_ROLE_MENU WHERE ROLE_ID = '{roleId}'";

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb);
            return dtData;
        }
        public DataTable GetSpecOutCheckPoint()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT [CODE], {0} NAME
FROM [dbo].[TBL_COM_CODEINFO]
WHERE USE_YN = 'Y' AND GROUP_CODE = 'SpecOutCheckPoint'
", MultiLanguageInfo.GetNameField(UserInfo.UserLang));

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());

            return dtData;
        }

        public DataTable GetServerInfo()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT [CODE], {0}
FROM [dbo].[TBL_COM_CODEINFO]
WHERE USE_YN = 'Y' AND GROUP_CODE = 'server_info'
", MultiLanguageInfo.GetNameField(UserInfo.UserLang));

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());

            return dtData;
        }

        public DataTable GetInspectDivision()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT [CODE], {0} NAME
FROM [dbo].[TBL_COM_CODEINFO]
WHERE USE_YN = 'Y' AND GROUP_CODE = 'InspDivision'
", nameField);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());

            return dtData;
        }

        public DataTable GetCommonCodeExt(string strGroupCode = "all")
        {
            string multiLang = MultiLanguageInfo.GetNameField(UserInfo.UserLang);

            string query = $@"
SELECT '' CUD_CHAR
    , C.CODE
    , C.GROUP_CODE
    , P.{multiLang} GROUP_NAME
    , C.{multiLang} NAME
    , C.USE_YN
    , C.INSERT_DT
    , C.UPDATE_DT
    , C.INSERT_USERID
    , B2.USER_NAME INSERT_USERNAME
    , C.UPDATE_USERID
    , C2.USER_NAME UPDATE_USERNAME
    , C.USENCHANGED_DT
    , C.USENCHANGED_USERID
    , D2.USER_NAME USENCHANGED_USERNAME
FROM TBL_COM_CODEINFO C
INNER JOIN TBL_COM_CODEGROUP P ON P.GROUP_CODE = C.GROUP_CODE
LEFT JOIN TBL_COM_MEMBERS B2 ON C.INSERT_USERID = B2.USER_ID
LEFT JOIN TBL_COM_MEMBERS C2 ON C.UPDATE_USERID = C2.USER_ID
LEFT JOIN TBL_COM_MEMBERS D2 ON C.USENCHANGED_USERID = D2.USER_ID
WHERE C.GROUP_CODE = CASE WHEN ISNULL('{strGroupCode}', 'all') = 'all' THEN C.GROUP_CODE ELSE '{strGroupCode}' END
ORDER BY C.GROUP_CODE, C.CODE ";

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(query);
            return dtData;
        }

        public DataTable GetUserExt()
        {
            string LangField = MultiLanguageInfo.GetNameField(UserInfo.UserLang);

            string query = $@"
SELECT	'' CUD_CHAR
    , M.USER_ID
    , M.USER_PW
    , M.USER_NAME
    , M.ROLE_ID
    , R.{LangField} ROLE_NAME
    , M.USER_PHONE
    , M.USER_MOBILE
    , M.USER_EMAIL
    , M.USER_DEPARTMENT
    , DEPART.{LangField} DEPARTMENT_NAME
    , M.USER_AREA
    , AREA.{LangField} AREA_NAME
    , M.USE_YN
    , M.INSP_DIVISION INSP_DIVISION_ID
    , ID.{LangField} INSP_DIVISION_NAME

    , M.INDEX_KEY
    , M.IS_SENT

    , M.INSERT_DT
    , M.UPDATE_DT
    , M.INSERT_USERID
    , B.USER_NAME INSERT_USERNAME
    , M.UPDATE_USERID
    , C.USER_NAME UPDATE_USERNAME
    , M.USENCHANGED_DT
    , M.USENCHANGED_USERID
    , D.USER_NAME USENCHANGED_USERNAME

FROM TBL_COM_MEMBERS M
LEFT JOIN TBL_COM_ROLE R ON M.ROLE_ID = R.ROLE_ID
LEFT JOIN TBL_COM_CODEINFO DEPART ON DEPART.GROUP_CODE = 'department' AND USER_DEPARTMENT = DEPART.CODE
LEFT JOIN TBL_COM_CODEINFO AREA ON AREA.GROUP_CODE = 'area' AND USER_AREA = AREA.CODE
LEFT JOIN TBL_COM_CODEINFO ID ON M.INSP_DIVISION = ID.CODE AND ID.GROUP_CODE = 'InspDivision' AND ID.USE_YN = 'Y'
LEFT JOIN TBL_COM_MEMBERS B ON M.INSERT_USERID = B.USER_ID
LEFT JOIN TBL_COM_MEMBERS C ON M.UPDATE_USERID = C.USER_ID
LEFT JOIN TBL_COM_MEMBERS D ON M.USENCHANGED_USERID = D.USER_ID
ORDER BY USER_ID 
";

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(query);
            return dtData;
        }

        public DataTable GetFactory()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT FACT_ID, {0} FACT_NAME
FROM TBL_COM_FACTORY
WHERE USE_YN = 'Y'
ORDER BY {0} 
", MultiLanguageInfo.GetNameField(UserInfo.UserLang));

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        /// <summary>
        /// 다국어
        /// </summary>
        /// <returns></returns>
        public DataTable GetFactory(string strLang)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT FACT_ID, {0} FACT_NAME
FROM TBL_COM_FACTORY
WHERE USE_YN = 'Y'
ORDER BY {0} 
", strLang);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetInputFactory(string qua)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"

SELECT F.FACT_ID, F.{0} FACT_NAME
FROM TBL_COM_FACTORY F
INNER JOIN TBL_SPC_GOODSINSPECT GI ON F.FACT_ID = GI.FACT_ID AND GI.QUA_TYPE = '{1}'
WHERE F.USE_YN = 'Y'
GROUP BY F.FACT_ID, F.{0}
ORDER BY F.{0}

", nameField, qua);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetFactory(string strHQ, string strHQUNIT)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.FACT_ID, MAX(F.{0}) FACT_NAME
FROM [dbo].[TBL_SPC_GOODSINSPECT] GI
INNER JOIN TBL_COM_FACTORY F ON GI.FACT_ID = F.FACT_ID AND F.USE_YN = 'Y'
WHERE 1=1 AND GI.USE_YN = 'Y'
", MultiLanguageInfo.GetNameField(UserInfo.UserLang));

            if (strHQ != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQ = '{0}'
", strHQ);
            }

            if (strHQUNIT != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQUNIT = '{0}'
", strHQUNIT);
            }

            sb.AppendFormat(@"
            GROUP BY GI.FACT_ID
ORDER BY MAX(F.{0})
", MultiLanguageInfo.GetNameField(UserInfo.UserLang));

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetFactoryExt()
        {
            string query = $@"
SELECT	'' CUD_CHAR
    , A.FACT_ID
    , A.NAME_K
	, A.NAME_E
	, A.NAME_C
    , A.USE_YN
    , A.ISDOOSAN_ITEM
    , A.INDEX_KEY
    , A.IS_SENT
    , A.INSERT_DT
    , A.UPDATE_DT
    , A.INSERT_USERID
    , B.USER_NAME INSERT_USERNAME
    , A.UPDATE_USERID
    , C.USER_NAME UPDATE_USERNAME
    , A.USENCHANGED_DT
    , A.USENCHANGED_USERID
    , D.USER_NAME USENCHANGED_USERNAME
FROM TBL_COM_FACTORY A
LEFT JOIN TBL_COM_MEMBERS B ON A.INSERT_USERID = B.USER_ID
LEFT JOIN TBL_COM_MEMBERS C ON A.UPDATE_USERID = C.USER_ID
LEFT JOIN TBL_COM_MEMBERS D ON A.USENCHANGED_USERID = D.USER_ID
ORDER BY FACT_ID 
";

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(query);
            return dtData;
        }

        public DataTable GetProcessExt()
        {
            string query = $@"
SELECT	'' CUD_CHAR
    , A.PROC_ID
    , A.NAME_K
    , A.NAME_E
    , A.NAME_C
    , A.SEQ
    , A.P_PROC_ID
    , A.LEAF_YN
    , A.INFORMATION
    , A.EXCELUPLOAD_YN
    , A.USE_YN
    , A.ISDOOSAN_ITEM
    , A.INDEX_KEY
    , A.IS_SENT
    , A.INSERT_DT
    , A.UPDATE_DT
    , A.INSERT_USERID
    , B.USER_NAME INSERT_USERNAME
    , A.UPDATE_USERID
    , C.USER_NAME UPDATE_USERNAME
    , A.USENCHANGED_DT
    , A.USENCHANGED_USERID
    , D.USER_NAME USENCHANGED_USERNAME
FROM TBL_COM_PROCESS A
LEFT JOIN TBL_COM_MEMBERS B ON A.INSERT_USERID = B.USER_ID
LEFT JOIN TBL_COM_MEMBERS C ON A.UPDATE_USERID = C.USER_ID
LEFT JOIN TBL_COM_MEMBERS D ON A.USENCHANGED_USERID = D.USER_ID
ORDER BY PROC_ID 
";

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(query);
            return dtData;
        }

        public DataTable GetLineExt()
        {
            string query = $@"
SELECT	'' CUD_CHAR
    , A.LINE_ID
    , A.NAME_K
    , A.NAME_E
    , A.NAME_C
    , A.USE_YN
    , A.ISDOOSAN_ITEM
    , A.INDEX_KEY
    , A.IS_SENT
    , A.INSERT_DT
    , A.UPDATE_DT
    , A.INSERT_USERID
    , B.USER_NAME INSERT_USERNAME
    , A.UPDATE_USERID
    , C.USER_NAME UPDATE_USERNAME
    , A.USENCHANGED_DT
    , A.USENCHANGED_USERID
    , D.USER_NAME USENCHANGED_USERNAME
FROM TBL_COM_LINE A
LEFT JOIN TBL_COM_MEMBERS B ON A.INSERT_USERID = B.USER_ID
LEFT JOIN TBL_COM_MEMBERS C ON A.UPDATE_USERID = C.USER_ID
LEFT JOIN TBL_COM_MEMBERS D ON A.USENCHANGED_USERID = D.USER_ID
ORDER BY LINE_ID 
";

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(query);
            return dtData;
        }

        public DataTable GetInspectExt()
        {
            string query = $@"
SELECT	'' CUD_CHAR
    , A.INSP_ID
    , A.NAME_K
    , A.NAME_E
    , A.NAME_C
    , A.USE_YN
    , A.ISDOOSAN_ITEM
    , A.INDEX_KEY
    , A.IS_SENT
    , A.INSERT_DT
    , A.UPDATE_DT
    , A.INSERT_USERID
    , B.USER_NAME INSERT_USERNAME
    , A.UPDATE_USERID
    , C.USER_NAME UPDATE_USERNAME
    , A.USENCHANGED_DT
    , A.USENCHANGED_USERID
    , D.USER_NAME USENCHANGED_USERNAME
FROM TBL_SPC_INSPECT A
LEFT JOIN TBL_COM_MEMBERS B ON A.INSERT_USERID = B.USER_ID
LEFT JOIN TBL_COM_MEMBERS C ON A.UPDATE_USERID = C.USER_ID
LEFT JOIN TBL_COM_MEMBERS D ON A.USENCHANGED_USERID = D.USER_ID
ORDER BY INSP_ID 
";

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(query);
            return dtData;
        }

        public DataTable GetProcId(string strFactory)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.FACT_ID
    , GI.PROC_ID
    , MAX({0}) PROC_NAME
FROM TBL_SPC_GOODSINSPECT GI
	LEFT JOIN TBL_COM_PROCESS P ON GI.PROC_ID = P.PROC_ID
WHERE GI.FACT_ID = '{1}' AND GI.USE_YN = 'Y' AND P.USE_YN = 'Y'
GROUP BY GI.FACT_ID, GI.PROC_ID
ORDER BY MAX({0}) 
", nameField, strFactory);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetProcId()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT PROC_ID
    , {0} PROC_NAME
FROM TBL_COM_PROCESS
WHERE USE_YN = 'Y'
ORDER BY {0}
", nameField);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetInputProcId(string qua)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
                SELECT P.PROC_ID
                    , P.{0} PROC_NAME
                FROM TBL_COM_PROCESS P
                INNER JOIN TBL_SPC_GOODSINSPECT GI ON P.PROC_ID = GI.PROC_ID AND GI.QUA_TYPE = '{1}'
                WHERE P.USE_YN = 'Y'
                GROUP BY P.PROC_ID, P.{0}
                ORDER BY P.{0}
            ", nameField, qua);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetDepartment(string strFactory)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.[DEPARTMENT_ID], MAX(B.{0}) DEPARTMENT_NAME
FROM [dbo].[TBL_SPC_GOODSINSPECT] GI
INNER JOIN TBL_COM_CODEINFO B ON GI.DEPARTMENT_ID = B.CODE AND B.GROUP_CODE = 'department' AND B.USE_YN = 'Y'
WHERE GI.USE_YN = 'Y'
", nameField);

            if (strFactory != "all")
            {
                sb.AppendFormat(@"
            AND GI.FACT_ID = '{0}'
", strFactory);
            }

            sb.AppendFormat(@"
            GROUP BY GI.DEPARTMENT_ID
ORDER BY MAX(B.{0})
", nameField);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetLine(string strFactory)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.LINE_ID, MAX(B.{0}) LINE_NAME
FROM [dbo].[TBL_SPC_GOODSINSPECT] GI
INNER JOIN TBL_COM_LINE B ON GI.LINE_ID = B.LINE_ID AND B.USE_YN = 'Y'
WHERE 1=1 AND GI.USE_YN = 'Y'
", nameField);

            if (strFactory != "all")
            {
                sb.AppendFormat(@"
            AND GI.FACT_ID = '{0}'
", strFactory);
            }

            sb.AppendFormat(@"
            GROUP BY GI.LINE_ID
ORDER BY MAX(B.{0})
", nameField);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetLine(string strHQ, string strHQUNIT, string strFactory)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.LINE_ID, MAX(B.{0}) LINE_NAME
FROM [dbo].[TBL_SPC_GOODSINSPECT] GI
INNER JOIN TBL_COM_LINE B ON GI.LINE_ID = B.LINE_ID AND B.USE_YN = 'Y'
WHERE 1=1 AND GI.USE_YN = 'Y'
", nameField);

            if (strFactory != "all")
            {
                sb.AppendFormat(@"
            AND GI.FACT_ID = '{0}'
", strFactory);
            }

            if (strHQ != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQ = '{0}'
", strHQ);
            }

            if (strHQUNIT != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQUNIT = '{0}'
", strHQUNIT);
            }

            sb.AppendFormat(@"
            GROUP BY GI.LINE_ID
ORDER BY MAX(B.{0})
", nameField);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetLine(string strHQ, string strHQUNIT, string strFactory, string strLang)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.LINE_ID, MAX(B.{0}) LINE_NAME
FROM [dbo].[TBL_SPC_GOODSINSPECT] GI
INNER JOIN TBL_COM_LINE B ON GI.LINE_ID = B.LINE_ID AND B.USE_YN = 'Y'
WHERE 1=1 AND GI.USE_YN = 'Y'
", strLang);

            if (strFactory != "all")
            {
                sb.AppendFormat(@"
            AND GI.FACT_ID = '{0}'
", strFactory);
            }

            if (strHQ != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQ = '{0}'
", strHQ);
            }

            if (strHQUNIT != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQUNIT = '{0}'
", strHQUNIT);
            }

            sb.AppendFormat(@"
            GROUP BY GI.LINE_ID
ORDER BY MAX(B.{0})
", strLang);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetLine()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT LINE_ID, {0} LINE_NAME
FROM TBL_COM_LINE GI
WHERE USE_YN = 'Y'
ORDER BY {0}
", nameField);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetInputLine(string qua)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
                SELECT L.LINE_ID, L.{0} LINE_NAME
                FROM TBL_COM_LINE L
                INNER JOIN TBL_SPC_GOODSINSPECT GI ON L.LINE_ID = GI.LINE_ID AND GI.QUA_TYPE = '{1}'
                WHERE L.USE_YN = 'Y'
                GROUP BY L.LINE_ID, L.{0}
                ORDER BY L.{0}
            ", nameField, qua);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetProcess(string strFactory, string strLine)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.PROC_ID, MAX(B.{0}) PROC_NAME, MAX(B.EXCELUPLOAD_YN) EXCELUPLOAD_YN
FROM [dbo].[TBL_SPC_GOODSINSPECT] GI
INNER JOIN TBL_COM_PROCESS B ON GI.PROC_ID = B.PROC_ID AND B.USE_YN = 'Y'
WHERE 1=1 AND GI.USE_YN = 'Y'
", nameField);

            if (strFactory != "all")
            {
                sb.AppendFormat(@"
            AND GI.FACT_ID = '{0}'
", strFactory);
            }

            if (strLine != "all")
            {
                sb.AppendFormat(@"
            AND GI.LINE_ID = '{0}'
", strLine);
            }

            sb.AppendFormat(@"
GROUP BY GI.PROC_ID
ORDER BY GI.PROC_ID
", nameField);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetProcess(string strHQ, string strHQUNIT, string strFactory, string strLine)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.PROC_ID, MAX(B.{0}) PROC_NAME, MAX(B.EXCELUPLOAD_YN) EXCELUPLOAD_YN
FROM [dbo].[TBL_SPC_GOODSINSPECT] GI
INNER JOIN TBL_COM_PROCESS B ON GI.PROC_ID = B.PROC_ID AND B.USE_YN = 'Y'
WHERE 1=1 AND GI.USE_YN = 'Y'
", nameField);

            if (strFactory != "all")
            {
                sb.AppendFormat(@"
            AND GI.FACT_ID = '{0}'
", strFactory);
            }

            if (strLine != "all")
            {
                sb.AppendFormat(@"
            AND GI.LINE_ID = '{0}'
", strLine);
            }

            if (strHQ != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQ = '{0}'
", strHQ);
            }

            if (strHQUNIT != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQUNIT = '{0}'
", strHQUNIT);
            }

            sb.AppendFormat(@"
GROUP BY GI.PROC_ID
ORDER BY GI.PROC_ID
", nameField);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetProcess(string strHQ, string strHQUNIT, string strFactory, string strLine, string strLang)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.PROC_ID, MAX(B.{0}) PROC_NAME, MAX(B.EXCELUPLOAD_YN) EXCELUPLOAD_YN
FROM [dbo].[TBL_SPC_GOODSINSPECT] GI
INNER JOIN TBL_COM_PROCESS B ON GI.PROC_ID = B.PROC_ID AND B.USE_YN = 'Y'
WHERE 1=1 AND GI.USE_YN = 'Y'
", strLang);

            if (strFactory != "all")
            {
                sb.AppendFormat(@"
            AND GI.FACT_ID = '{0}'
", strFactory);
            }

            if (strLine != "all")
            {
                sb.AppendFormat(@"
            AND GI.LINE_ID = '{0}'
", strLine);
            }

            if (strHQ != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQ = '{0}'
", strHQ);
            }

            if (strHQUNIT != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQUNIT = '{0}'
", strHQUNIT);
            }

            sb.AppendFormat(@"
GROUP BY GI.PROC_ID
ORDER BY GI.PROC_ID
", strLang);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetGoods(string strHQ, string strHQUNIT, string strFactory, string strProcId, string strLine)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.HQ, GI.HQUNIT, GI.FACT_ID, GI.LINE_ID, GI.PROC_ID, GI.GODS_ID, MAX(B.{0}) GODS_NAME
FROM [dbo].[TBL_SPC_GOODSINSPECT] GI
INNER JOIN TBL_COM_GOODS B ON GI.GODS_ID = B.GODS_ID
WHERE 1=1 AND GI.USE_YN = 'Y' AND B.USE_YN = 'Y'
", nameField);

            if (strFactory != "all")
            {
                sb.AppendFormat(@"
            AND GI.FACT_ID = '{0}'
", strFactory);
            }

            if (strProcId != "all")
            {
                sb.AppendFormat(@"
            AND GI.PROC_ID = '{0}'
", strProcId);
            }

            if (strLine != "all")
            {
                sb.AppendFormat(@"
            AND GI.LINE_ID = '{0}'
", strLine);
            }

            if (strHQ != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQ = '{0}'
", strHQ);
            }

            if (strHQUNIT != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQUNIT = '{0}'
", strHQUNIT);
            }

            sb.AppendFormat(@"
GROUP BY GI.HQ, GI.HQUNIT, GI.FACT_ID, GI.PROC_ID, GI.GODS_ID, GI.LINE_ID
ORDER BY GI.GODS_ID
", nameField);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetGoods(string strHQ, string strHQUNIT, string strFactory, string strProcId, string strLine, string strLang)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.HQ, GI.HQUNIT, GI.FACT_ID, GI.LINE_ID, GI.PROC_ID, GI.GODS_ID, MAX(B.{0}) GODS_NAME
FROM [dbo].[TBL_SPC_GOODSINSPECT] GI
INNER JOIN TBL_COM_GOODS B ON GI.GODS_ID = B.GODS_ID
WHERE 1=1 AND GI.USE_YN = 'Y' AND B.USE_YN = 'Y'
", strLang);

            if (strFactory != "all")
            {
                sb.AppendFormat(@"
            AND GI.FACT_ID = '{0}'
", strFactory);
            }

            if (strProcId != "all")
            {
                sb.AppendFormat(@"
            AND GI.PROC_ID = '{0}'
", strProcId);
            }

            if (strLine != "all")
            {
                sb.AppendFormat(@"
            AND GI.LINE_ID = '{0}'
", strLine);
            }

            if (strHQ != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQ = '{0}'
", strHQ);
            }

            if (strHQUNIT != "all")
            {
                sb.AppendFormat(@"
            AND GI.HQUNIT = '{0}'
", strHQUNIT);
            }

            sb.AppendFormat(@"
GROUP BY GI.HQ, GI.HQUNIT, GI.FACT_ID, GI.PROC_ID, GI.GODS_ID, GI.LINE_ID
ORDER BY GI.GODS_ID
", strLang);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetGodsId(string strFactory, string strProcId, string strLineId)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.GODS_ID
	, MAX(G.{0}) GODS_NAME
FROM TBL_SPC_GOODSINSPECT GI
INNER JOIN TBL_COM_GOODS G ON GI.GODS_ID = G.GODS_ID
WHERE GI.FACT_ID = '{1}' AND GI.PROC_ID = '{2}' AND GI.LINE_ID = '{3}' AND GI.USE_YN = 'Y' AND G.USE_YN = 'Y'
GROUP BY GI.FACT_ID, GI.LINE_ID, GI.PROC_ID, GI.GODS_ID
ORDER BY MAX(G.{0}) 
", nameField, strFactory, strProcId, strLineId);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetGodsId(string strHQ, string strHQUNIT, string strFactory, string strProcId, string strLineId, string strQUA_TYPE)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.GODS_ID
	, MAX(G.{0}) GODS_NAME
FROM TBL_SPC_GOODSINSPECT GI
INNER JOIN TBL_COM_GOODS G ON GI.GODS_ID = G.GODS_ID
WHERE GI.HQ = '{5}' AND GI.HQUNIT = '{6}' AND GI.FACT_ID = '{1}' AND GI.PROC_ID = '{2}' AND GI.LINE_ID = '{3}' AND GI.USE_YN = 'Y' AND G.USE_YN = 'Y'
AND GI.QUA_TYPE = '{4}'
GROUP BY GI.FACT_ID, GI.LINE_ID, GI.PROC_ID, GI.GODS_ID
ORDER BY MAX(G.{0}) 
", nameField, strFactory, strProcId, strLineId, strQUA_TYPE, strHQ, strHQUNIT);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetHogis(string strFactory, string strProcId, string strLineId, string strHogi)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT GI.FACT_ID, GI.LINE_ID, GI.PROC_ID, GI.GODS_ID, GI.HOGI FROM TBL_SPC_INSPECT_DATA_SEAN GI
WHERE GI.FACT_ID = '{1}' AND GI.PROC_ID = '{2}' AND GI.LINE_ID = '{3}' AND GI.HOGI = '{4}'
GROUP BY GI.FACT_ID, GI.LINE_ID, GI.PROC_ID, GI.GODS_ID, GI.HOGI
", nameField, strFactory, strProcId, strLineId, strHogi);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetGoodsList(string strLang = "K")
        {
            DataTable dtData = new DataTable();

            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_GOODS_LIST");
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang.Substring(strLang.Length - 1));

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetUserList()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"SELECT USER_ID, USER_NAME FROM TBL_COM_MEMBERS WHERE USE_YN = 'Y'");

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetHQList()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
                SELECT CODE AS HQ
                    , {0} HQ_NAME
                FROM TBL_COM_CODEINFO
                WHERE USE_YN = 'Y'
                AND GROUP_CODE = 'HQ'
                ORDER BY {0}
                ", MultiLanguageInfo.GetNameField(UserInfo.UserLang));

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        /// <summary>
        /// 다국어
        /// </summary>
        /// <returns></returns>
        public DataTable GetHQList(string strLang)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
                SELECT CODE AS HQ
                    , {0} HQ_NAME
                FROM TBL_COM_CODEINFO
                WHERE USE_YN = 'Y'
                AND GROUP_CODE = 'HQ'
                ORDER BY {0}
                ", strLang);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetInputHQList(string qua)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
                SELECT HQ.CODE AS HQ
                    , HQ.{0} HQ_NAME
                FROM TBL_COM_CODEINFO HQ
                INNER JOIN TBL_SPC_GOODSINSPECT GI ON HQ.CODE = GI.HQ AND GI.QUA_TYPE = '{1}'
                WHERE HQ.USE_YN = 'Y'
                AND HQ.GROUP_CODE = 'HQ'
                GROUP BY HQ.CODE, HQ.{0} 
                ORDER BY HQ.{0}
                ", nameField, qua);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetHQUnitList()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
                SELECT CODE AS HQUNIT
                    , {0} HQUNIT_NAME
                FROM TBL_COM_CODEINFO
                WHERE USE_YN = 'Y'
                AND GROUP_CODE = 'HQUNIT'
                ORDER BY {0}
                ", MultiLanguageInfo.GetNameField(UserInfo.UserLang));

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetInputHQUnitList(string qua)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
                
                SELECT HQU.CODE AS HQUNIT
                    , HQU.{0} HQUNIT_NAME
                FROM TBL_COM_CODEINFO HQU
                INNER JOIN TBL_SPC_GOODSINSPECT GI ON HQU.CODE = GI.HQUNIT AND GI.QUA_TYPE = '{1}'
                WHERE HQU.USE_YN = 'Y'
                AND HQU.GROUP_CODE = 'HQUNIT'
                GROUP BY HQU.CODE, HQU.{0} 
                ORDER BY HQU.{0}
                ", nameField, qua);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetHQUnitList(string strHQ)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
                SELECT CODE AS HQUNIT
                    , {0} HQUNIT_NAME
                FROM TBL_COM_CODEINFO
                WHERE USE_YN = 'Y'
                AND GROUP_CODE = 'HQUNIT'
                AND REFCODE = '{1}'
                ORDER BY {0}
                ", MultiLanguageInfo.GetNameField(UserInfo.UserLang), strHQ);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        /// <summary>
        /// 다국어
        /// </summary>
        /// <param name="strHQ"></param>
        /// <returns></returns>
        public DataTable GetHQUnitList(string strHQ, string strLang)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
                SELECT CODE AS HQUNIT
                    , {0} HQUNIT_NAME
                FROM TBL_COM_CODEINFO
                WHERE USE_YN = 'Y'
                AND GROUP_CODE = 'HQUNIT'
                AND REFCODE = '{1}'
                ORDER BY {0}
                ", strLang, strHQ);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetGoodsInspect(InspectionSelectInfo info)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"
SELECT *
FROM TBL_SPC_GOODSINSPECT
WHERE FACT_ID = '{0}'
	AND LINE_ID = '{1}'
	AND PROC_ID = '{2}'
	AND GODS_ID = '{3}'
	AND INSP_ID = '{4}'
", info.FactId
, info.LineId
, info.ProcId
, info.GodsId
, info.InspId);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());

            return dtData;
        }
        public DataTable GetTrendChart()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"
SELECT 'OK' VALUE
UNION ALL
SELECT 'NG' VALUE
");

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }
        //2020-06-22 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
        //협력업체 ( 기준정보 )  > 기준정보(품번) 
        //-. 사업부 : Heavy / Engine 추가
        // 공통코드의 : Division 사용   Default : Heavy  
        // MQ 전송
        public void InsertGoods(DataRow dr)
        {
            string strQuery = string.Format(@"
INSERT INTO TBL_COM_GOODS 
(
    GODS_ID, NAME_K, NAME_E, NAME_C, DIVISION, INSERT_USERID, INSERT_DT, USE_YN, ISDOOSAN_ITEM, IS_SENT, CRUD
)
VALUES
(
    '{0}', '{1}', '{2}', '{3}', '{4}', '{5}', GETDATE(), '{6}', '{7}', 'N', 'C'
)"
, dr["GODS_ID"].ToString() //0
, dr["NAME_K"].ToString() //1
, dr["NAME_E"].ToString() //2
, dr["NAME_C"].ToString() //3
, "Heavy" //4
, UserInfo.UserID //5
, dr["USE_YN"].ToString() //6
, dr["ISDOOSAN_ITEM"].ToString() //7

);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        //2020-06-22 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
        //협력업체 ( 기준정보 )  > 기준정보(품번) 
        //-. 사업부 : Heavy / Engine 추가
        // 공통코드의 : Division 사용   Default : Heavy  
        // MQ 전송
        public void UpdateGoods(DataRow dr)
        {
            string strQuery = $@"
DECLARE @NEWUSEYN CHAR(1)
DECLARE @CURUSEYN CHAR(1)
DECLARE @CURDATE DATETIME

SELECT @NEWUSEYN = '{dr["USE_YN"].ToString()}'

SELECT @CURUSEYN = USE_YN 
FROM TBL_COM_GOODS
WHERE GODS_ID = '{dr["GODS_ID"].ToString()}'

SELECT @CURDATE = GETDATE()

IF @NEWUSEYN = 'N' AND ISNULL(@CURUSEYN, 'N') = 'Y'
BEGIN
    UPDATE TBL_COM_GOODS 
    SET USENCHANGED_DT = @CURDATE
        , USENCHANGED_USERID = '{UserInfo.UserID}'
    WHERE GODS_ID = '{dr["GODS_ID"].ToString()}' 
END
ELSE IF @NEWUSEYN = 'Y'
BEGIN
    UPDATE TBL_COM_GOODS 
    SET USENCHANGED_DT = NULL
        , USENCHANGED_USERID = NULL
    WHERE GODS_ID = '{dr["GODS_ID"].ToString()}' 
END

UPDATE TBL_COM_GOODS SET NAME_K = '{dr["NAME_K"].ToString()}'
, NAME_E = '{dr["NAME_E"].ToString()}'
, NAME_C = '{dr["NAME_C"].ToString()}'
, DIVISION ='Heavy'
    , UPDATE_DT = @CURDATE
    , UPDATE_USERID = '{UserInfo.UserID}'
    , USE_YN ='{dr["USE_YN"].ToString()}'
    , ISDOOSAN_ITEM = '{dr["ISDOOSAN_ITEM"].ToString()}'
    , IS_SENT = 'N'
    , CRUD = CASE WHEN ISNULL(CRUD, '') = '' THEN 'U' ELSE CRUD END
WHERE GODS_ID = '{dr["GODS_ID"].ToString()}'";
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public void DeleteGoods(DataRow dr)
        {
            string strQuery = string.Format(@"
DELETE FROM TBL_COM_GOODS WHERE GODS_ID = '{0}' ", dr["GODS_ID"].ToString()//2
);//9
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }
        //2020-06-22 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
        //협력업체 ( 기준정보 )  > 기준정보( Spec 정보) (SPC002100)  -. Cp / Cpk 수정 저장이 되도록
        //-> 공통코드의 : Cp_Cpk_Use 사용   Default : Cpk
        public void InsertGoodsInspect(DataRow dr)
        {
            string strSeq = string.IsNullOrEmpty(dr["SEQ"].ToString()) ? "000" : dr["SEQ"].ToString();
            string strSampleSize = string.IsNullOrEmpty(dr["SAMPLESIZE"].ToString()) ? "1" : dr["SAMPLESIZE"].ToString();
            string strSpecLower = string.IsNullOrEmpty(dr["SPEC_LOWER"].ToString()) ? "null" : dr["SPEC_LOWER"].ToString();
            string strSpecMid = string.IsNullOrEmpty(dr["SPEC_MID"].ToString()) ? "null" : dr["SPEC_MID"].ToString();
            string strSpecUpper = string.IsNullOrEmpty(dr["SPEC_UPPER"].ToString()) ? "null" : dr["SPEC_UPPER"].ToString();

            string strCutLower = string.IsNullOrEmpty(dr["CUT_LOWER"].ToString()) ? "null" : dr["CUT_LOWER"].ToString();
            string strCutUpper = string.IsNullOrEmpty(dr["CUT_UPPER"].ToString()) ? "null" : dr["CUT_UPPER"].ToString();


            string strLOPL = string.IsNullOrEmpty(dr["LOPL"].ToString()) ? "null" : dr["LOPL"].ToString();
            string strOPL = string.IsNullOrEmpty(dr["OPL"].ToString()) ? "null" : dr["OPL"].ToString();
            string strUOPL = string.IsNullOrEmpty(dr["UOPL"].ToString()) ? "null" : dr["UOPL"].ToString();
            string strRLOPL = string.IsNullOrEmpty(dr["RLOPL"].ToString()) ? "null" : dr["RLOPL"].ToString();
            string strROPL = string.IsNullOrEmpty(dr["ROPL"].ToString()) ? "null" : dr["ROPL"].ToString();
            string strRUOPL = string.IsNullOrEmpty(dr["RUOPL"].ToString()) ? "null" : dr["RUOPL"].ToString();

            string strCPCPK = string.IsNullOrEmpty(dr["Cp_Cpk_Use"].ToString()) ? "null" : dr["Cp_Cpk_Use"].ToString();

            string strOPLYn = string.IsNullOrEmpty(dr["OPL_YN"].ToString()) ? "N" : dr["OPL_YN"].ToString();

            string strAutoChangeYn = string.IsNullOrEmpty(dr["AUTOCHANGE_YN"].ToString()) ? "Y" : dr["AUTOCHANGE_YN"].ToString();
            string strUseYn = string.IsNullOrEmpty(dr["USE_YN"].ToString()) ? "Y" : dr["USE_YN"].ToString();

            string strDepartment = string.IsNullOrEmpty(dr["DEPARTMENT_ID"].ToString()) ? "" : dr["DEPARTMENT_ID"].ToString();

            string strUNIT = string.IsNullOrEmpty(dr["UNIT"].ToString()) ? "" : dr["UNIT"].ToString();

            string strDataType = string.IsNullOrEmpty(dr["DATA_TYPE_ID"].ToString()) ? "" : dr["DATA_TYPE_ID"].ToString();//20190730 U1

            string strAutoGetYn = string.IsNullOrEmpty(dr["AUTOGET_YN"].ToString()) ? "Y" : dr["AUTOGET_YN"].ToString();

            string strQuery = $@"
INSERT INTO TBL_SPC_GOODSINSPECT 
(
	HQ, HQUNIT, FACT_ID, PROC_ID, GODS_ID, INSP_ID, LINE_ID, SAMPLESIZE, CHARTCODE
    , SPEC_LOWER, SPEC_MID, SPEC_UPPER
    , LOPL, OPL, UOPL, RLOPL, ROPL, RUOPL, Cp_Cpk_Use
    , OPL_YN, AUTOCHANGE_YN, USE_YN, INSERT_DT, INSERT_USERID, SPEC
    , QUA_TYPE, INSP_DIVISION, DEPARTMENT_ID, UNIT
    , ISDOOSAN_ITEM, IS_SENT, CRUD, DATA_TYPE, AUTOGET_YN
    , CUT_LOWER, CUT_UPPER
)
VALUES 
(
	'{dr["HQ"].ToString()}', '{dr["HQUNIT"].ToString()}', '{dr["FACT_ID"].ToString()}', '{dr["PROC_ID"].ToString()}', '{dr["GODS_ID"].ToString()}', '{dr["INSP_ID"].ToString()}', '{dr["LINE_ID"].ToString()}', '{strSampleSize}', '{dr["CHARTCODE"].ToString()}'
    , {strSpecLower}, {strSpecMid}, {strSpecUpper}
    , {strLOPL}, {strOPL}, {strUOPL}, {strRLOPL}, {strROPL}, {strRUOPL}, '{strCPCPK}'
    , '{dr["OPL_YN"].ToString()}', '{strAutoChangeYn}', '{strUseYn}', GETDATE(), '{UserInfo.UserID}', '{dr["SPEC"].ToString()}'
    , '{dr["QUA_TYPE"].ToString()}', '{dr["INSP_DIVISION_ID"].ToString()}', '{strDepartment}', '{strUNIT}'
    , '{dr["ISDOOSAN_ITEM"].ToString()}', 'N', 'C', '{strDataType}', '{strAutoGetYn}'
    , {strCutLower}, {strCutUpper}
) ";
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }
        //2020-06-22 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
        //협력업체 ( 기준정보 )  > 기준정보( Spec 정보) (SPC002100)  -. Cp / Cpk 수정 저장이 되도록
        //-> 공통코드의 : Cp_Cpk_Use 사용   Default : Cpk
        public void UpdateGoodsInspect(DataRow dr)
        {
            string strSampleSize = string.IsNullOrEmpty(dr["SAMPLESIZE"].ToString()) ? "1" : dr["SAMPLESIZE"].ToString();
            string strSpecLower = string.IsNullOrEmpty(dr["SPEC_LOWER"].ToString()) ? "null" : dr["SPEC_LOWER"].ToString();
            string strSpecMid = string.IsNullOrEmpty(dr["SPEC_MID"].ToString()) ? "null" : dr["SPEC_MID"].ToString();
            string strSpecUpper = string.IsNullOrEmpty(dr["SPEC_UPPER"].ToString()) ? "null" : dr["SPEC_UPPER"].ToString();

            string strCutLower = string.IsNullOrEmpty(dr["CUT_LOWER"].ToString()) ? "null" : dr["CUT_LOWER"].ToString();
            string strCutUpper = string.IsNullOrEmpty(dr["CUT_UPPER"].ToString()) ? "null" : dr["CUT_UPPER"].ToString();

            string strLOPL = string.IsNullOrEmpty(dr["LOPL"].ToString()) ? "null" : dr["LOPL"].ToString();
            string strOPL = string.IsNullOrEmpty(dr["OPL"].ToString()) ? "null" : dr["OPL"].ToString();
            string strUOPL = string.IsNullOrEmpty(dr["UOPL"].ToString()) ? "null" : dr["UOPL"].ToString();
            string strRLOPL = string.IsNullOrEmpty(dr["RLOPL"].ToString()) ? "null" : dr["RLOPL"].ToString();
            string strROPL = string.IsNullOrEmpty(dr["ROPL"].ToString()) ? "null" : dr["ROPL"].ToString();
            string strRUOPL = string.IsNullOrEmpty(dr["RUOPL"].ToString()) ? "null" : dr["RUOPL"].ToString();

            string strCPCPK = string.IsNullOrEmpty(dr["Cp_Cpk_Use"].ToString()) ? "null" : dr["Cp_Cpk_Use"].ToString();

            string strOPLYn = string.IsNullOrEmpty(dr["OPL_YN"].ToString()) ? "Y" : dr["OPL_YN"].ToString();

            string strAutoChangeYn = string.IsNullOrEmpty(dr["AUTOCHANGE_YN"].ToString()) ? "Y" : dr["AUTOCHANGE_YN"].ToString();
            string strUseYn = string.IsNullOrEmpty(dr["USE_YN"].ToString()) ? "Y" : dr["USE_YN"].ToString();

            string strDepartment = string.IsNullOrEmpty(dr["DEPARTMENT_ID"].ToString()) ? "" : dr["DEPARTMENT_ID"].ToString();

            string strUNIT = string.IsNullOrEmpty(dr["UNIT"].ToString()) ? "" : dr["UNIT"].ToString();

            string strDataType = string.IsNullOrEmpty(dr["DATA_TYPE_ID"].ToString()) ? "" : dr["DATA_TYPE_ID"].ToString();//20190730 U1

            string strAutoGetYn = string.IsNullOrEmpty(dr["AUTOGET_YN"].ToString()) ? "Y" : dr["AUTOGET_YN"].ToString();

            string strQuery = $@"
DECLARE @NEWUSEYN CHAR(1)
DECLARE @CURUSEYN CHAR(1)
DECLARE @CURDATE DATETIME

SELECT @NEWUSEYN = '{dr["USE_YN"].ToString()}'

SELECT @CURUSEYN = USE_YN 
FROM TBL_SPC_GOODSINSPECT
WHERE HQ = '{dr["HQ"].ToString()}'
    AND HQUNIT = '{dr["HQUNIT"].ToString()}'
    AND FACT_ID = '{dr["FACT_ID"].ToString()}'
    AND LINE_ID = '{dr["LINE_ID"].ToString()}'
    AND PROC_ID = '{dr["PROC_ID"].ToString()}' 
    AND GODS_ID = '{dr["GODS_ID"].ToString()}' 
    AND INSP_ID = '{dr["INSP_ID"].ToString()}'

SELECT @CURDATE = GETDATE()

IF @NEWUSEYN = 'N' AND ISNULL(@CURUSEYN, 'N') = 'Y'
BEGIN
    UPDATE TBL_SPC_GOODSINSPECT 
    SET USENCHANGED_DT = @CURDATE
        , USENCHANGED_USERID = '{UserInfo.UserID}'
    WHERE HQ = '{dr["HQ"].ToString()}'
        AND HQUNIT = '{dr["HQUNIT"].ToString()}'
        AND FACT_ID = '{dr["FACT_ID"].ToString()}'
        AND LINE_ID = '{dr["LINE_ID"].ToString()}'
        AND PROC_ID = '{dr["PROC_ID"].ToString()}' 
        AND GODS_ID = '{dr["GODS_ID"].ToString()}' 
        AND INSP_ID = '{dr["INSP_ID"].ToString()}'
END
ELSE IF @NEWUSEYN = 'Y'
BEGIN
    UPDATE TBL_SPC_GOODSINSPECT 
    SET USENCHANGED_DT = NULL
        , USENCHANGED_USERID = NULL
    WHERE HQ = '{dr["HQ"].ToString()}'
        AND HQUNIT = '{dr["HQUNIT"].ToString()}'
        AND FACT_ID = '{dr["FACT_ID"].ToString()}'
        AND LINE_ID = '{dr["LINE_ID"].ToString()}'
        AND PROC_ID = '{dr["PROC_ID"].ToString()}' 
        AND GODS_ID = '{dr["GODS_ID"].ToString()}' 
        AND INSP_ID = '{dr["INSP_ID"].ToString()}'
END

UPDATE TBL_SPC_GOODSINSPECT SET 
    SAMPLESIZE = {strSampleSize}
    , CHARTCODE = '{dr["CHARTCODE"].ToString()}'
    , SPEC_LOWER = {strSpecLower}
    , SPEC_MID = {strSpecMid}
    , SPEC_UPPER = {strSpecUpper}

    , CUT_LOWER = {strCutLower}
    , CUT_UPPER = {strCutUpper}

    , LOPL = {strLOPL}
    , OPL = {strOPL}
    , UOPL = {strUOPL}
    , RLOPL = {strRLOPL}
    , ROPL = {strROPL}
    , RUOPL = {strRUOPL}
    , Cp_Cpk_Use = '{strCPCPK}'
    , OPL_YN = '{dr["OPL_YN"].ToString()}'
    , AUTOCHANGE_YN = '{strAutoChangeYn}'
    , USE_YN = '{strUseYn}'
    , UPDATE_DT = @CURDATE
    , UPDATE_USERID = '{UserInfo.UserID}'
    , SPEC = '{dr["SPEC"].ToString()}'
    , QUA_TYPE = '{dr["QUA_TYPE"].ToString()}'
    , INSP_DIVISION = '{dr["INSP_DIVISION_ID"].ToString()}'
    , DEPARTMENT_ID = '{strDepartment}'
    , UNIT = '{strUNIT}'
    , ISDOOSAN_ITEM = '{dr["ISDOOSAN_ITEM"].ToString()}'
    , IS_SENT = 'N'
    , CRUD = CASE WHEN ISNULL(CRUD, '') = '' THEN 'U' ELSE CRUD END
    , DATA_TYPE = '{strDataType}'
    , AUTOGET_YN = '{strAutoGetYn}'
WHERE HQ = '{dr["HQ"].ToString()}'
    AND HQUNIT = '{dr["HQUNIT"].ToString()}'
    AND FACT_ID = '{dr["FACT_ID"].ToString()}'
    AND LINE_ID = '{dr["LINE_ID"].ToString()}'
    AND PROC_ID = '{dr["PROC_ID"].ToString()}' 
    AND GODS_ID = '{dr["GODS_ID"].ToString()}' 
    AND INSP_ID = '{dr["INSP_ID"].ToString()}'
";
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public void DeleteGoodsInspect(DataRow dr)
        {
            string strQuery = string.Format(@"
DELETE FROM TBL_SPC_GOODSINSPECT WHERE HQ = '{5}' AND HQUNIT = '{6}' FACT_ID = '{0}' AND PROC_ID = '{1}' AND GODS_ID = '{2}' AND INSP_ID = '{3}' AND LINE_ID = '{4}' "
, dr["FACT_ID"].ToString()//0
, dr["PROC_ID"].ToString()//1
, dr["GODS_ID"].ToString()//2
, dr["INSP_ID"].ToString()//3
, dr["LINE_ID"].ToString()//4
, dr["HQ"].ToString()//5
, dr["HQUNIT"].ToString()//6
);//9
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public DataTable GetGoodsInspectList(string strHQ = "all", string strHQUNIT = "all", string strFactory = "all", string strProcId = "all", string strGodsId = "all", string strLineId = "all", string strQuaType = "all", string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_GOODSINSPECT_LIST");
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, strHQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, strHQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactory);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, strProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, strGodsId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, strLineId);
            dbManagerMsSQL.AddInParameter(sc, "@QUA_TYPE", SqlDbType.VarChar, strQuaType);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang.Substring(strLang.Length - 1));

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetData(string strHQ, string strHQUNIT, string strFactory, string strProcId, string strGodsId, string strLineId, string strQua_type)
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_DATA");
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, strHQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, strHQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactory);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, strProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, strGodsId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, strLineId);
            dbManagerMsSQL.AddInParameter(sc, "@QUA_TYPE", SqlDbType.VarChar, strQua_type);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetAssemblyDiagramList(string strLang = "K")
        {

            string query = $@"
DECLARE @SRC TABLE 
(
	[HQ]	  [varchar](20) NOT NULL,
	[HQUNIT]  [varchar](100) NOT NULL,
	[FACT_ID] [varchar](20) NOT NULL,
	[PROC_ID] [varchar](20) NOT NULL,
	[LINE_ID] [varchar](20) NOT NULL,
	[GODS_ID] [varchar](50) NOT NULL
)

INSERT INTO @SRC
(
	[HQ],
	[HQUNIT],
	[FACT_ID],
	[PROC_ID],
	[LINE_ID],
	[GODS_ID]
)
SELECT HQ
	, HQUNIT
	, FACT_ID
	, PROC_ID
	, LINE_ID
	, GODS_ID
FROM TBL_SPC_GOODSINSPECT
WHERE USE_YN = 'Y'
GROUP BY HQ, HQUNIT, FACT_ID, PROC_ID, LINE_ID, GODS_ID

SELECT CASE WHEN GI.INDEX_KEY IS NULL THEN 'C' ELSE '' END CUD_CHAR
	, BASE.HQ
	, CASE '{strLang}' 
		WHEN 'E' THEN HQ.NAME_E
		WHEN 'J' THEN HQ.NAME_J
		WHEN 'C' THEN HQ.NAME_C 
		ELSE HQ.NAME_K
	END HQ_NAME
	, BASE.HQUNIT
	, CASE '{strLang}' 
		WHEN 'E' THEN HQU.NAME_E
		WHEN 'J' THEN HQU.NAME_J
		WHEN 'C' THEN HQU.NAME_C 
		ELSE HQU.NAME_K
	END HQUNIT_NAME
	, BASE.FACT_ID
	, CASE '{strLang}' 
		WHEN 'E' THEN F.NAME_E
		WHEN 'J' THEN F.NAME_J
		WHEN 'C' THEN F.NAME_C 
		ELSE F.NAME_K
	END FACT_NAME
	
	, BASE.PROC_ID
	, CASE '{strLang}' 
		WHEN 'E' THEN P.NAME_E
		WHEN 'J' THEN P.NAME_J
		WHEN 'C' THEN P.NAME_C 
		ELSE P.NAME_K
	END PROC_NAME

	, BASE.GODS_ID
	, CASE '{strLang}'
		WHEN 'E' THEN G.NAME_E
		WHEN 'J' THEN G.NAME_J
		WHEN 'C' THEN G.NAME_C 
		ELSE G.NAME_K
	END GODS_NAME

	, BASE.LINE_ID
	, CASE '{strLang}' 
		WHEN 'E' THEN L.NAME_E
		WHEN 'J' THEN L.NAME_J
		WHEN 'C' THEN L.NAME_C 
		ELSE L.NAME_K
	END LINE_NAME

	, CASE WHEN ISNULL(GI.PATH, '') = '' THEN 'N' ELSE 'Y' END REGISTER_STATUS
	, '' REGISTER
	, GI.PATH
	, FILENAME
	, GI.DEL
	, '' LOCAL_PATH
	, '' SERVER_PATH
	, GI.INDEX_KEY
	, '' SHOW_DIAGRAM__FORCED_BUTTON__
FROM @SRC BASE
	LEFT JOIN TBL_COM_GOODS G ON BASE.GODS_ID = G.GODS_ID AND G.USE_YN = 'Y'
	LEFT JOIN TBL_COM_FACTORY F ON BASE.FACT_ID = F.FACT_ID AND F.USE_YN = 'Y'
	LEFT JOIN TBL_COM_PROCESS P ON BASE.PROC_ID = P.PROC_ID AND P.USE_YN = 'Y'
	LEFT JOIN TBL_COM_LINE L ON BASE.LINE_ID = L.LINE_ID AND L.USE_YN = 'Y'
	LEFT JOIN TBL_COM_CODEINFO HQ ON BASE.HQ = HQ.CODE AND HQ.GROUP_CODE = 'HQ'
	LEFT JOIN TBL_COM_CODEINFO HQU ON BASE.HQUNIT = HQU.CODE AND HQU.GROUP_CODE = 'HQUNIT'
	LEFT JOIN 
	(
		SELECT *
		FROM TBL_COM_ASSEMBLY_DIAGRAM 
		WHERE DEL <> 'Y'
	) GI ON BASE.HQ = GI.HQ
		AND BASE.HQUNIT = GI.HQUNIT
		AND BASE.FACT_ID = GI.FACT_ID
		AND BASE.PROC_ID = GI.PROC_ID
		AND BASE.LINE_ID = GI.LINE_ID
		AND BASE.GODS_ID = GI.GODS_ID
";

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(query);

            return dtData;
        }

        #endregion

        #region 측정데이터

        /// <summary>
        /// 프로시저 USP_GET_TEMP_REAL_DATA를 사용하여
        /// TBL_TEMP_REAL_DATA에 있는 Status가 'N'인 데이터를 가져옵니다.
        /// </summary>
        /// <param name="procId">가져올 데이터의 공정ID</param>
        /// <param name="lineId">가져올 데이터의 설비ID</param>
        /// <param name="colParam">가져올 데이터의 Column을 설정합니다 ex)INS0001,INS0002</param>
        /// <returns></returns>
        public DataTable GetTempRealData(string procId, string lineId, string colParam)
        {
            string procedureName = "USP_GET_TEMP_REAL_DATA";

            SqlCommand command = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            this.dbManagerMsSQL.AddInParameter(command, "@PROC_ID", SqlDbType.VarChar, procId);
            this.dbManagerMsSQL.AddInParameter(command, "@LINE_ID", SqlDbType.VarChar, lineId);
            this.dbManagerMsSQL.AddInParameter(command, "@COL_PARAM", SqlDbType.VarChar, colParam);

            return dbManagerMsSQL.LoadDataTable(command, "dataTable");
        }

        public int GetLotCount(string strInspectDt)
        {
            int leftCount = 6; //190826 + 0001
            string strText = string.Empty;

            string strQuery = $@"
DECLARE @TMPCOUNT INT

SELECT @TMPCOUNT = 0

SELECT @TMPCOUNT = COUNT(*)
FROM TBL_SPC_INSPECT_DATA_HEADER
WHERE LOT_ID LIKE '{strInspectDt}%'
GROUP BY LEFT(LOT_ID, {leftCount})

SELECT @TMPCOUNT
";
            DataTable dtTemp = this.dbManagerMsSQL.DirectQuery(strQuery);

            if (dtTemp.Rows.Count > 0)
            {
                strText = dtTemp.Rows[0][0].ToString();
            }

            bool result = false;
            int lotCount = 1;

            result = int.TryParse(strText, out lotCount);

            return lotCount;
        }

        public void SaveInspectData(InspectionSelectInfo selectInfo, string strLotId, string strInspDate, string strResult, DataTable dtData, string strUserId, string clc, string strLang = "K")
        {
            string procedureName = "USP_SAVE_INSP_DATA";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dbManagerMsSQL.AddInParameter(sc, "@LOT_ID", SqlDbType.VarChar, strLotId);
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, selectInfo.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, selectInfo.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, selectInfo.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, selectInfo.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, selectInfo.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, selectInfo.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, selectInfo.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@SAMPLE_CNT", SqlDbType.VarChar, selectInfo.SampleSize);
            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, strUserId);
            dbManagerMsSQL.AddInParameter(sc, "@INSPECT_DT", SqlDbType.DateTime, strInspDate);
            dbManagerMsSQL.AddInParameter(sc, "@TREND_RESULT", SqlDbType.Decimal, strResult);
            dbManagerMsSQL.AddInParameter(sc, "@dtData1", SqlDbType.Structured, dtData);
            dbManagerMsSQL.AddInParameter(sc, "@SEQ", SqlDbType.VarChar, clc); //20190730 U1

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        public void SaveInspectData_SEAN(InspectionSelectInfo selectInfo, string strLotId, string strInspDate, string strResult, DataTable dtData, string strUserId, string clc, string strLang = "K")
        {
            string procedureName = "USP_SAVE_INSP_DATA_SEAN";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dbManagerMsSQL.AddInParameter(sc, "@LOT_ID", SqlDbType.VarChar, strLotId);
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, selectInfo.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, selectInfo.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, selectInfo.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, selectInfo.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, selectInfo.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, selectInfo.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, selectInfo.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@SAMPLE_CNT", SqlDbType.VarChar, selectInfo.SampleSize);
            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, strUserId);
            dbManagerMsSQL.AddInParameter(sc, "@INSPECT_DT", SqlDbType.DateTime, strInspDate);
            dbManagerMsSQL.AddInParameter(sc, "@TREND_RESULT", SqlDbType.Decimal, strResult);
            dbManagerMsSQL.AddInParameter(sc, "@dtData1", SqlDbType.Structured, dtData);
            dbManagerMsSQL.AddInParameter(sc, "@SEQ", SqlDbType.VarChar, clc); //20190730 U1
            dbManagerMsSQL.AddInParameter(sc, "@HOGI", SqlDbType.VarChar, selectInfo.Hogi);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        /// <summary>
        /// 프로시저 USP_SAVE_TEMP_REAL_DATA를 활용하여
        /// TBL_TEMP_REAL_DATA에서 읽어온 데이터의 Status를 'S'로 변경합니다.
        /// </summary>
        /// <param name="selectInfo"></param>
        /// <param name="dtInsert"></param>
        /// <param name="dtTime"></param>
        /// <param name="rowIndex"></param>
        public void SaveTempData(InspectionSelectInfo selectInfo, DataTable dtInsert, DataTable dtTime, int rowIndex)
        {
            string procedureName = "USP_SAVE_TEMP_REAL_DATA";

            foreach (DataRow insertRow in dtInsert.Rows)
            {
                SqlCommand command = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
                dbManagerMsSQL.AddInParameter(command, "@PROC_ID", SqlDbType.VarChar, selectInfo.ProcId);
                dbManagerMsSQL.AddInParameter(command, "@LINE_ID", SqlDbType.VarChar, selectInfo.LineId);
                dbManagerMsSQL.AddInParameter(command, "@REAL_DATA", SqlDbType.Decimal, insertRow["XValue"]);
                dbManagerMsSQL.AddInParameter(command, "@InputDt", SqlDbType.DateTime, dtTime.Rows[rowIndex++]["InputDt"]);
                dbManagerMsSQL.ExecuteNonQuery(command);
            }

        }

        public void ClearMeasureInfo(string strMeasure_no)
        {
            string strQuery = string.Format(@"
UPDATE TBL_COM_MEASURE_INFO
SET X1 = '', X2 = ''
    , X3 = '', X4 = ''
    , X5 = '', X6 = ''
    , X7 = '', X8 = ''
    , X9 = '', X10 = ''
WHERE MEASURE_NO = '{0}'"
            , strMeasure_no);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        //        public void ClearMeasureData(string strMeasure_no, string strColumn)
        //        {
        //            string strQuery = string.Format(@"
        //UPDATE TBL_COM_MEASURE_INFO
        //SET {1} = ''
        //WHERE MEASURE_NO = '{0}'"
        //            , strMeasure_no, strColumn);
        //            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        //        }

        public DataTable GetInspectData(InspectionSelectInfo selectInfo, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            string procedureName = "USP_GET_INSPECT_DATA";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, selectInfo.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, selectInfo.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, selectInfo.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, selectInfo.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, selectInfo.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, selectInfo.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, selectInfo.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, selectInfo.DateFrom);
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, selectInfo.DateTo);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang.Substring(strLang.Length - 1));

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetInspectData_SEAN(InspectionSelectInfo selectInfo, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            string procedureName = "USP_GET_INSPECT_DATA_SEAN";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, selectInfo.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, selectInfo.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, selectInfo.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, selectInfo.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, selectInfo.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, selectInfo.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, selectInfo.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, selectInfo.DateFrom);
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, selectInfo.DateTo);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang.Substring(strLang.Length - 1));

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetInspectData(string strHQ, string strHQUNIT, string strFact_id, string strLine_id, string strProc_id, string strGods_id, string strInsp_id, string strStart_dt, string strEnd_dt, string strQua_type, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT '' CUD_CHAR
		, A.LOT_ID
		, A.LOT_ID LOT_NO
		, A.HQ
		, CASE '{2}' 
			WHEN 'E' THEN HQ.NAME_E
			WHEN 'J' THEN HQ.NAME_J
			WHEN 'C' THEN HQ.NAME_C 
			ELSE HQ.NAME_K
		END HQ_NAME
		, A.HQUNIT
		, CASE '{2}' 
			WHEN 'E' THEN HQU.NAME_E
			WHEN 'J' THEN HQU.NAME_J
			WHEN 'C' THEN HQU.NAME_C 
			ELSE HQU.NAME_K
		END HQUNIT_NAME
		, A.FACT_ID
		, CASE '{2}' 
			WHEN 'E' THEN F.NAME_E
			WHEN 'J' THEN F.NAME_J
			WHEN 'C' THEN F.NAME_C 
			ELSE F.NAME_K
		END FACT_NAME
		, A.LINE_ID
		, CASE '{2}'
			WHEN 'E' THEN L.NAME_E
			WHEN 'J' THEN L.NAME_J
			WHEN 'C' THEN L.NAME_C 
			ELSE L.NAME_K
		END LINE_NAME
		, A.PROC_ID
		, CASE '{2}' 
			WHEN 'E' THEN P.NAME_E
			WHEN 'J' THEN P.NAME_J
			WHEN 'C' THEN P.NAME_C 
			ELSE P.NAME_K
		END PROC_NAME
		, A.GODS_ID
		, CASE '{2}' 
			WHEN 'E' THEN G.NAME_E
			WHEN 'J' THEN G.NAME_J
			WHEN 'C' THEN G.NAME_C 
			ELSE G.NAME_K
		END GODS_NAME
		, A.INSP_ID
		, CASE '{2}'
			WHEN 'E' THEN I.NAME_E
			WHEN 'J' THEN I.NAME_J
			WHEN 'C' THEN I.NAME_C 
			ELSE I.NAME_K
		END INSP_NAME
		, A.SEQ
		, A.INSP_DATA
		, A.EQUI_ID
		, A.INSPECT_DT
        , GI.QUA_TYPE
		, SALES_ORDER
		, CHO_GUBUN
    FROM [dbo].[TBL_SPC_INSPECT_DATA] A
        INNER JOIN TBL_SPC_GOODSINSPECT GI ON A.HQ = GI.HQ AND A.HQUNIT = GI.HQUNIT AND A.FACT_ID = GI.FACT_ID AND A.GODS_ID = GI.GODS_ID AND A.PROC_ID = GI.PROC_ID AND A.INSP_ID = GI.INSP_ID AND A.LINE_ID = GI.LINE_ID AND GI.USE_YN = 'Y'
		LEFT JOIN TBL_COM_GOODS G ON A.GODS_ID = G.GODS_ID AND G.USE_YN = 'Y'
		LEFT JOIN TBL_COM_FACTORY F ON A.FACT_ID = F.FACT_ID AND F.USE_YN = 'Y'
		LEFT JOIN TBL_COM_PROCESS P ON A.PROC_ID = P.PROC_ID AND P.USE_YN = 'Y'
		LEFT JOIN TBL_SPC_INSPECT I ON A.INSP_ID = I.INSP_ID AND I.USE_YN = 'Y'
		LEFT JOIN TBL_COM_LINE L ON A.LINE_ID = L.LINE_ID AND L.USE_YN = 'Y'
        LEFT JOIN TBL_COM_CODEINFO HQ ON A.HQ = HQ.CODE AND HQ.GROUP_CODE = 'HQ'
		LEFT JOIN TBL_COM_CODEINFO HQU ON A.HQUNIT = HQU.CODE AND HQU.GROUP_CODE = 'HQUNIT'
    WHERE INSPECT_DT >= CONVERT(VARCHAR(23), '{0}', 21) AND INSPECT_DT < DATEADD(DD, 1, CONVERT(VARCHAR(23), '{1}', 21))
", strStart_dt, strEnd_dt, strLang.Substring(strLang.Length - 1));

            if (strHQ != "all")
            {
                sb.AppendFormat(@"
            AND A.HQ = '{0}'
", strHQ);
            }

            if (strHQUNIT != "all")
            {
                sb.AppendFormat(@"
            AND A.HQUNIT = '{0}'
", strHQUNIT);
            }

            if (strFact_id != "all")
            {
                sb.AppendFormat(@"
            AND A.FACT_ID = '{0}'
", strFact_id);
            }

            if (strLine_id != "all")
            {
                sb.AppendFormat(@"
            AND A.LINE_ID = '{0}'
", strLine_id);
            }

            if (strProc_id != "all")
            {
                sb.AppendFormat(@"
            AND A.PROC_ID = '{0}'
", strProc_id);
            }

            if (strGods_id != "all")
            {
                sb.AppendFormat(@"
            AND A.GODS_ID = '{0}'
", strGods_id);
            }

            if (strInsp_id != "all")
            {
                sb.AppendFormat(@"
            AND A.INSP_ID = '{0}'
", strInsp_id);
            }

            if (strQua_type != "all")
            {
                sb.AppendFormat(@"
            AND GI.QUA_TYPE = '{0}'
", strQua_type);
            }

            sb.AppendFormat(@"
ORDER BY LOT_ID, SEQ
");

            dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetInspectData_SEAN(string strHQ, string strHQUNIT, string strFact_id, string strLine_id, string strProc_id, string strGods_id, string strInsp_id, string strStart_dt, string strEnd_dt, string strQua_type, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT '' CUD_CHAR
		, A.LOT_ID
		, A.LOT_ID LOT_NO
		, A.HQ
		, CASE '{2}' 
			WHEN 'E' THEN HQ.NAME_E
			WHEN 'J' THEN HQ.NAME_J
			WHEN 'C' THEN HQ.NAME_C 
			ELSE HQ.NAME_K
		END HQ_NAME
		, A.HQUNIT
		, CASE '{2}' 
			WHEN 'E' THEN HQU.NAME_E
			WHEN 'J' THEN HQU.NAME_J
			WHEN 'C' THEN HQU.NAME_C 
			ELSE HQU.NAME_K
		END HQUNIT_NAME
		, A.FACT_ID
		, CASE '{2}' 
			WHEN 'E' THEN F.NAME_E
			WHEN 'J' THEN F.NAME_J
			WHEN 'C' THEN F.NAME_C 
			ELSE F.NAME_K
		END FACT_NAME
		, A.LINE_ID
		, CASE '{2}'
			WHEN 'E' THEN L.NAME_E
			WHEN 'J' THEN L.NAME_J
			WHEN 'C' THEN L.NAME_C 
			ELSE L.NAME_K
		END LINE_NAME
		, A.PROC_ID
		, CASE '{2}' 
			WHEN 'E' THEN P.NAME_E
			WHEN 'J' THEN P.NAME_J
			WHEN 'C' THEN P.NAME_C 
			ELSE P.NAME_K
		END PROC_NAME
		, A.GODS_ID
		, CASE '{2}' 
			WHEN 'E' THEN G.NAME_E
			WHEN 'J' THEN G.NAME_J
			WHEN 'C' THEN G.NAME_C 
			ELSE G.NAME_K
		END GODS_NAME
		, A.INSP_ID
		, CASE '{2}'
			WHEN 'E' THEN I.NAME_E
			WHEN 'J' THEN I.NAME_J
			WHEN 'C' THEN I.NAME_C 
			ELSE I.NAME_K
		END INSP_NAME
		, A.SEQ
		, A.INSP_DATA
		, A.EQUI_ID
		, A.INSPECT_DT
        , GI.QUA_TYPE
		, A.SALES_ORDER
		, A.CHO_GUBUN
        , B.HOGI
    FROM [dbo].[TBL_SPC_INSPECT_DATA_SEAN] A
        LEFT OUTER JOIN TBL_SPC_INSPECT_DATA_SEAN B ON B.LOT_ID = A.LOT_ID AND B.HQ = A.HQ AND B.HQUNIT = A.HQUNIT AND B.FACT_ID = A.FACT_ID AND B.PROC_ID = A.PROC_ID AND B.LINE_ID = A.LINE_ID AND B.GODS_ID = A.GODS_ID AND B.INSP_ID = A.INSP_ID AND B.SEQ = A.SEQ
        INNER JOIN TBL_SPC_GOODSINSPECT GI ON A.HQ = GI.HQ AND A.HQUNIT = GI.HQUNIT AND A.FACT_ID = GI.FACT_ID AND A.GODS_ID = GI.GODS_ID AND A.PROC_ID = GI.PROC_ID AND A.INSP_ID = GI.INSP_ID AND A.LINE_ID = GI.LINE_ID AND GI.USE_YN = 'Y'
		LEFT JOIN TBL_COM_GOODS G ON A.GODS_ID = G.GODS_ID AND G.USE_YN = 'Y'
		LEFT JOIN TBL_COM_FACTORY F ON A.FACT_ID = F.FACT_ID AND F.USE_YN = 'Y'
		LEFT JOIN TBL_COM_PROCESS P ON A.PROC_ID = P.PROC_ID AND P.USE_YN = 'Y'
		LEFT JOIN TBL_SPC_INSPECT I ON A.INSP_ID = I.INSP_ID AND I.USE_YN = 'Y'
		LEFT JOIN TBL_COM_LINE L ON A.LINE_ID = L.LINE_ID AND L.USE_YN = 'Y'
        LEFT JOIN TBL_COM_CODEINFO HQ ON A.HQ = HQ.CODE AND HQ.GROUP_CODE = 'HQ'
		LEFT JOIN TBL_COM_CODEINFO HQU ON A.HQUNIT = HQU.CODE AND HQU.GROUP_CODE = 'HQUNIT'
    WHERE A.INSPECT_DT >= CONVERT(VARCHAR(23), '{0}', 21) AND A.INSPECT_DT < DATEADD(DD, 1, CONVERT(VARCHAR(23), '{1}', 21))
", strStart_dt, strEnd_dt, strLang);

            if (strHQ != "all")
            {
                sb.AppendFormat(@"
            AND A.HQ = '{0}'
", strHQ);
            }

            if (strHQUNIT != "all")
            {
                sb.AppendFormat(@"
            AND A.HQUNIT = '{0}'
", strHQUNIT);
            }

            if (strFact_id != "all")
            {
                sb.AppendFormat(@"
            AND A.FACT_ID = '{0}'
", strFact_id);
            }

            if (strLine_id != "all")
            {
                sb.AppendFormat(@"
            AND A.LINE_ID = '{0}'
", strLine_id);
            }

            if (strProc_id != "all")
            {
                sb.AppendFormat(@"
            AND A.PROC_ID = '{0}'
", strProc_id);
            }

            if (strGods_id != "all")
            {
                sb.AppendFormat(@"
            AND A.GODS_ID = '{0}'
", strGods_id);
            }

            if (strInsp_id != "all")
            {
                sb.AppendFormat(@"
            AND A.INSP_ID = '{0}'
", strInsp_id);
            }

            if (strQua_type != "all")
            {
                sb.AppendFormat(@"
            AND GI.QUA_TYPE = '{0}'
", strQua_type);
            }

            sb.AppendFormat(@"
ORDER BY A.LOT_ID, A.SEQ
");

            dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetInspectDataTOPN(InspectionSelectInfo selectInfo, int LotCount, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            string procedureName = "USP_GET_INSPECT_DATA_TOPN";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, selectInfo.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, selectInfo.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, selectInfo.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, selectInfo.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, selectInfo.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, selectInfo.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, selectInfo.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@TOPN", SqlDbType.Int, LotCount);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetInspectDisceteData(InspectionSelectInfo selectInfo, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_INSPECT_DISCRETE_DATA");
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, selectInfo.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, selectInfo.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, selectInfo.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, selectInfo.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, selectInfo.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, selectInfo.DateFrom);
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, selectInfo.DateTo);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }


        /// <summary>
        /// 계수형에서 이상점을 계산하기위한 날짜별 생산수량, 불량수량, 불량률 리스트
        /// </summary>
        /// <param name="selectInfo"></param>
        /// <param name="strLang"></param>
        /// <returns></returns>
        public DataTable GetInspectChoiceData(InspectionSelectInfo selectInfo, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_INSPECT_CHOICE_DATA");
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, selectInfo.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, selectInfo.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, selectInfo.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, selectInfo.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, selectInfo.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, selectInfo.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, selectInfo.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, selectInfo.DateFrom);
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, selectInfo.DateTo);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        /// <summary>
        /// 계수형에서 스펙아웃을 계산하기위한 정성DATA의 LOT리스트
        /// </summary>
        /// <param name="selectInfo"></param>
        /// <param name="strLang"></param>
        /// <returns></returns>
        public DataTable GetInspectChoiceLotData(InspectionSelectInfo selectInfo, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_INSPECT_CHOICE_LOT_DATA");
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, selectInfo.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, selectInfo.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, selectInfo.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, selectInfo.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, selectInfo.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, selectInfo.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, selectInfo.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, selectInfo.DateFrom);
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, selectInfo.DateTo);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        #endregion

        #region 측정데이터
        public DataTable GetMonInspectTodayList(string strLang = "K")
        {
            DataTable dtData = new DataTable();

            string procedureName = "USP_GET_MON_INSPECT_TODAY_LIST";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMonInspectTodayAbnomalCnt(DateTime startDt, DateTime endDt, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            string procedureName = "USP_GET_MON_INSPECT_TODAY_BAD_ABNORMAL_CNT";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, startDt);
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, endDt);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);


            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMonInspectData(InspectionSelectInfo selectInfo, string strCnt = "10", string strLang = "K")
        {
            DataTable dtData = new DataTable();

            string procedureName = "USP_GET_MON_INSPECT_DATA";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, selectInfo.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, selectInfo.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, selectInfo.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, selectInfo.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, selectInfo.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, selectInfo.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, selectInfo.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, selectInfo.DateFrom);
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, selectInfo.DateTo);
            dbManagerMsSQL.AddInParameter(sc, "@DATACNT", SqlDbType.VarChar, strCnt);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        #endregion

        #region 관리선 관련
        public DataTable GetControlLine(InspectionSelectInfo selectInfo)
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GetControlLine");
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, selectInfo.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, selectInfo.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, selectInfo.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, selectInfo.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, selectInfo.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, selectInfo.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, selectInfo.InspId);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetInterpretControlLine(InspectionSelectInfo selectInfo)
        {
            DataTable dtData = new DataTable();
            dtData.Columns.Add("ControlLineDate", typeof(DateTime));
            dtData.Columns.Add("INSP_SEQ", typeof(int));
            dtData.Columns.Add("LclMain", typeof(double));
            dtData.Columns.Add("ClMain", typeof(double));
            dtData.Columns.Add("UclMain", typeof(double));
            dtData.Columns.Add("LclSub", typeof(double));
            dtData.Columns.Add("ClSub", typeof(double));
            dtData.Columns.Add("UclSub", typeof(double));
            dtData.Columns.Add("LOPL", typeof(double));
            dtData.Columns.Add("OPL", typeof(double));
            dtData.Columns.Add("UOPL", typeof(double));
            dtData.Columns.Add("RLOPL", typeof(double));
            dtData.Columns.Add("ROPL", typeof(double));
            dtData.Columns.Add("RUOPL", typeof(double));
            dtData.Columns.Add("MANAGECHART_YN", typeof(char));
            dtData.Columns.Add("OPL_YN", typeof(char));
            dtData.Columns.Add("TCHARTCODE", typeof(string));
            dtData.Columns.Add("SpecDate", typeof(DateTime));
            dtData.Columns.Add("USL", typeof(double));
            dtData.Columns.Add("LSL", typeof(double));

            DataRow row = dtData.NewRow();

            row["ControlLineDate"] = "2000-01-01";
            row["INSP_SEQ"] = "0";
            row["MANAGECHART_YN"] = "N";
            row["OPL_YN"] = "N";
            row["TCHARTCODE"] = selectInfo.ChartCode;

            row["SpecDate"] = "2000-01-01";
            row["USL"] = selectInfo.SpecUpper;
            row["LSL"] = selectInfo.SpecLower;

            dtData.Rows.Add(row);

            return dtData;
        }

        public DataTable GetSpecHistory(InspectionSelectInfo selectInfo)
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_SPEC_HISTORY");
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, selectInfo.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, selectInfo.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, selectInfo.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, selectInfo.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, selectInfo.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.VarChar, selectInfo.DateTo);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetManageChartHistory(string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_MANAGECHART_HISOTRY");
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }
        #endregion

        #region 공정능력현황 및 메인화면
        public DataTable GetPPKTrendChart(string strFactory, string strYear, string inspectDivision = "all")
        {
            StringBuilder sb = new StringBuilder();
            string strTblMaster = string.Empty;
            string strTblDetail = string.Empty;

            strTblMaster = "TBL_SPC_PROCESSINDEX_MASTER";
            strTblDetail = "TBL_SPC_PROCESSINDEX_DETAIL";



            sb.AppendFormat(@"
SELECT M.DEPARTMENT_ID
	, MAX(DP.{2}) DEPARTMENT_NAME
	, CASE 
		WHEN D.PROCESSINDEX_MONTH = '13' THEN '연평균' 
		ELSE D.PROCESSINDEX_MONTH 
	END MONTH
	, AVG(D.PROCESSINDEX_PPK) PROCESSINDEX_PPK
FROM {0} M
INNER JOIN {1} D ON M.PROCESSINDEX_ID = D.PROCESSINDEX_ID
INNER JOIN TBL_COM_CODEINFO DP ON M.DEPARTMENT_ID = DP.CODE AND DP.GROUP_CODE = 'department' AND DP.USE_YN = 'Y'
", strTblMaster, strTblDetail, nameField);

            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON M.FACT_ID = GI.FACT_ID 
	AND M.LINE_ID = GI.LINE_ID 
	AND M.PROC_ID = GI.PROC_ID 
	AND M.GODS_ID = GI.GODS_ID 
	AND M.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
WHERE M.FACT_ID = '{1}' AND D.PROCESSINDEX_YEAR = '{0}' AND D.PROCESSINDEX_DAY = '*'
GROUP BY M.DEPARTMENT_ID, CASE WHEN D.PROCESSINDEX_MONTH = '13' THEN '연평균' ELSE D.PROCESSINDEX_MONTH END
ORDER BY 2, 1 DESC
", strYear, strFactory);

            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetCPKTrendChart(string strFactory, string strYear, string inspectDivision = "all")
        {
            StringBuilder sb = new StringBuilder();
            string strTblMaster = string.Empty;
            string strTblDetail = string.Empty;

            strTblMaster = "TBL_SPC_PROCESSINDEX_MASTER";
            strTblDetail = "TBL_SPC_PROCESSINDEX_DETAIL";



            sb.AppendFormat(@"
SELECT M.DEPARTMENT_ID
	, MAX(DP.{2}) DEPARTMENT_NAME
	, CASE 
		WHEN D.PROCESSINDEX_MONTH = '13' THEN '연평균' 
		ELSE D.PROCESSINDEX_MONTH 
	END MONTH
	, AVG(D.PROCESSINDEX_CPK) PROCESSINDEX_PPK
FROM {0} M
INNER JOIN {1} D ON M.PROCESSINDEX_ID = D.PROCESSINDEX_ID
INNER JOIN TBL_COM_CODEINFO DP ON M.DEPARTMENT_ID = DP.CODE AND DP.GROUP_CODE = 'department' AND DP.USE_YN = 'Y'
", strTblMaster, strTblDetail, nameField);

            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON M.FACT_ID = GI.FACT_ID 
	AND M.LINE_ID = GI.LINE_ID 
	AND M.PROC_ID = GI.PROC_ID 
	AND M.GODS_ID = GI.GODS_ID 
	AND M.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
WHERE M.FACT_ID = '{1}' AND D.PROCESSINDEX_YEAR = '{0}' AND D.PROCESSINDEX_DAY = '*'
GROUP BY M.DEPARTMENT_ID, CASE WHEN D.PROCESSINDEX_MONTH = '13' THEN '연평균' ELSE D.PROCESSINDEX_MONTH END
ORDER BY 2, 1 DESC
", strYear, strFactory);

            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetPPKMonth(string strFactory, string strYear, string strMonth, string inspectDivision = "all")
        {
            string strMon = string.Empty;
            if (strMonth == "all") strMon = "D.PROCESSINDEX_MONTH <> '13' ";
            else strMon = string.Format("D.PROCESSINDEX_MONTH = '{0}' ", strMonth);

            string strTblMaster = string.Empty;
            string strTblDetail = string.Empty;

            strTblMaster = "TBL_SPC_PROCESSINDEX_MASTER";
            strTblDetail = "TBL_SPC_PROCESSINDEX_DETAIL";


            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT M.DEPARTMENT_ID
	, MAX(DP.{2}) DEPARTMENT_NAME
	, COUNT(D.PROCESSINDEX_PPK) CNT
	, CASE 
		WHEN D.PROCESSINDEX_PPK >= 1.67 THEN 'A'
		WHEN D.PROCESSINDEX_PPK >= 1.33 THEN 'B' 
		WHEN D.PROCESSINDEX_PPK >= 1.0 THEN 'C' 
		WHEN D.PROCESSINDEX_PPK >= 0.67 THEN 'D' 
		ELSE 'E' 
	END AS GRADE_PPK  
FROM {0} M
	INNER JOIN {1} D ON M.PROCESSINDEX_ID = D.PROCESSINDEX_ID
	INNER JOIN TBL_COM_CODEINFO DP ON M.DEPARTMENT_ID = DP.CODE AND DP.GROUP_CODE = 'department' AND DP.USE_YN = 'Y'
", strTblMaster, strTblDetail, nameField);

            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON M.FACT_ID = GI.FACT_ID 
	AND M.LINE_ID = GI.LINE_ID 
	AND M.PROC_ID = GI.PROC_ID 
	AND M.GODS_ID = GI.GODS_ID 
	AND M.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
WHERE M.FACT_ID = '{4}' AND D.PROCESSINDEX_YEAR = '{0}' AND PROCESSINDEX_DAY = '*'AND {1}
GROUP BY M.DEPARTMENT_ID, CASE WHEN D.PROCESSINDEX_PPK >= 1.67 THEN 'A' WHEN D.PROCESSINDEX_PPK >= 1.33 THEN 'B' WHEN D.PROCESSINDEX_PPK >= 1.0 THEN 'C' WHEN D.PROCESSINDEX_PPK >= 0.67 THEN 'D' ELSE 'E' END
UNION ALL
SELECT	''
	, '전체'
	, COUNT(D.PROCESSINDEX_PPK) CNT
	, CASE 
		WHEN D.PROCESSINDEX_PPK >= 1.67 THEN 'A' 
		WHEN D.PROCESSINDEX_PPK >= 1.33 THEN 'B' 
		WHEN D.PROCESSINDEX_PPK >= 1.0 THEN 'C' 
		WHEN D.PROCESSINDEX_PPK >= 0.67 THEN 'D' 
		ELSE 'E' 
	END AS GRADE_PPK  
FROM {2} M
	INNER JOIN {3} D ON M.PROCESSINDEX_ID = D.PROCESSINDEX_ID
", strYear, strMon, strTblMaster, strTblDetail, strFactory);

            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON M.FACT_ID = GI.FACT_ID 
	AND M.LINE_ID = GI.LINE_ID 
	AND M.PROC_ID = GI.PROC_ID 
	AND M.GODS_ID = GI.GODS_ID 
	AND M.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
WHERE M.FACT_ID = '{2}' AND D.PROCESSINDEX_YEAR = '{0}' AND PROCESSINDEX_DAY = '*'AND {1}
GROUP BY CASE WHEN D.PROCESSINDEX_PPK >= 1.67 THEN 'A' WHEN D.PROCESSINDEX_PPK >= 1.33 THEN 'B' WHEN D.PROCESSINDEX_PPK >= 1.0 THEN 'C' WHEN D.PROCESSINDEX_PPK >= 0.67 THEN 'D' ELSE 'E' END
ORDER BY 1, 4
", strYear, strMon, strFactory);

            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetCPKMonth(string strFactory, string strYear, string strMonth, string inspectDivision = "all")
        {
            string strMon = string.Empty;
            if (strMonth == "all") strMon = "D.PROCESSINDEX_MONTH <> '13' ";
            else strMon = string.Format("D.PROCESSINDEX_MONTH = '{0}' ", strMonth);

            string strTblMaster = string.Empty;
            string strTblDetail = string.Empty;

            strTblMaster = "TBL_SPC_PROCESSINDEX_MASTER";
            strTblDetail = "TBL_SPC_PROCESSINDEX_DETAIL";

            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT M.DEPARTMENT_ID
	, MAX(DP.{2}) DEPARTMENT_NAME
	, COUNT(D.PROCESSINDEX_CPK) CNT
	, CASE 
		WHEN D.PROCESSINDEX_CPK >= 1.67 THEN 'A'
		WHEN D.PROCESSINDEX_CPK >= 1.33 THEN 'B' 
		WHEN D.PROCESSINDEX_CPK >= 1.0 THEN 'C' 
		WHEN D.PROCESSINDEX_CPK >= 0.67 THEN 'D' 
		ELSE 'E' 
	END AS GRADE_PPK  
FROM {0} M
	INNER JOIN {1} D ON M.PROCESSINDEX_ID = D.PROCESSINDEX_ID
	INNER JOIN TBL_COM_CODEINFO DP ON M.DEPARTMENT_ID = DP.CODE AND DP.GROUP_CODE = 'department' AND DP.USE_YN = 'Y'
", strTblMaster, strTblDetail, nameField);

            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON M.FACT_ID = GI.FACT_ID 
	AND M.LINE_ID = GI.LINE_ID 
	AND M.PROC_ID = GI.PROC_ID 
	AND M.GODS_ID = GI.GODS_ID 
	AND M.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
WHERE M.FACT_ID = '{4}' AND D.PROCESSINDEX_YEAR = '{0}' AND PROCESSINDEX_DAY = '*'AND {1}
GROUP BY M.DEPARTMENT_ID, CASE WHEN D.PROCESSINDEX_CPK >= 1.67 THEN 'A' WHEN D.PROCESSINDEX_CPK >= 1.33 THEN 'B' WHEN D.PROCESSINDEX_CPK >= 1.0 THEN 'C' WHEN D.PROCESSINDEX_CPK >= 0.67 THEN 'D' ELSE 'E' END
UNION ALL
SELECT	''
	, '전체'
	, COUNT(D.PROCESSINDEX_CPK) CNT
	, CASE 
		WHEN D.PROCESSINDEX_CPK >= 1.67 THEN 'A' 
		WHEN D.PROCESSINDEX_CPK >= 1.33 THEN 'B' 
		WHEN D.PROCESSINDEX_CPK >= 1.0 THEN 'C' 
		WHEN D.PROCESSINDEX_CPK >= 0.67 THEN 'D' 
		ELSE 'E' 
	END AS GRADE_PPK  
FROM {2} M
	INNER JOIN {3} D ON M.PROCESSINDEX_ID = D.PROCESSINDEX_ID
", strYear, strMon, strTblMaster, strTblDetail, strFactory);

            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON M.FACT_ID = GI.FACT_ID 
	AND M.LINE_ID = GI.LINE_ID 
	AND M.PROC_ID = GI.PROC_ID 
	AND M.GODS_ID = GI.GODS_ID 
	AND M.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
WHERE M.FACT_ID = '{2}' AND D.PROCESSINDEX_YEAR = '{0}' AND PROCESSINDEX_DAY = '*'AND {1}
GROUP BY CASE WHEN D.PROCESSINDEX_CPK >= 1.67 THEN 'A' WHEN D.PROCESSINDEX_CPK >= 1.33 THEN 'B' WHEN D.PROCESSINDEX_CPK >= 1.0 THEN 'C' WHEN D.PROCESSINDEX_CPK >= 0.67 THEN 'D' ELSE 'E' END
ORDER BY 1, 4
", strYear, strMon, strFactory);

            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetPPKTrendData(string strFactory, string strYear, string inspectDivision = "all")
        {
            string strTblMaster = string.Empty;
            string strTblDetail = string.Empty;

            strTblMaster = "TBL_SPC_PROCESSINDEX_MASTER";
            strTblDetail = "TBL_SPC_PROCESSINDEX_DETAIL";

            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT M.DEPARTMENT_ID
	, MAX(DP.{2}) DEPARTMENT_NAME
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '01' THEN D.PROCESSINDEX_PPK END) MONTH1
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '02' THEN D.PROCESSINDEX_PPK END) MONTH2
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '03' THEN D.PROCESSINDEX_PPK END) MONTH3
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '04' THEN D.PROCESSINDEX_PPK END) MONTH4
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '05' THEN D.PROCESSINDEX_PPK END) MONTH5
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '06' THEN D.PROCESSINDEX_PPK END) MONTH6
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '07' THEN D.PROCESSINDEX_PPK END) MONTH7
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '08' THEN D.PROCESSINDEX_PPK END) MONTH8
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '09' THEN D.PROCESSINDEX_PPK END) MONTH9
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '10' THEN D.PROCESSINDEX_PPK END) MONTH10
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '11' THEN D.PROCESSINDEX_PPK END) MONTH11
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '12' THEN D.PROCESSINDEX_PPK END) MONTH12
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '13' THEN D.PROCESSINDEX_PPK END) AVERAGE
FROM {0} M
INNER JOIN {1} D ON M.PROCESSINDEX_ID = D.PROCESSINDEX_ID
INNER JOIN TBL_COM_CODEINFO DP ON M.DEPARTMENT_ID = DP.CODE AND DP.GROUP_CODE = 'department' AND DP.USE_YN = 'Y'
", strTblMaster, strTblDetail, nameField);

            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON M.FACT_ID = GI.FACT_ID 
	AND M.LINE_ID = GI.LINE_ID 
	AND M.PROC_ID = GI.PROC_ID 
	AND M.GODS_ID = GI.GODS_ID 
	AND M.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
WHERE M.FACT_ID = '{1}' AND D.PROCESSINDEX_YEAR = '{0}' AND D.PROCESSINDEX_DAY = '*'
GROUP BY M.DEPARTMENT_ID
", strYear, strFactory);

            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetCPKTrendData(string strFactory, string strYear, string inspectDivision = "all")
        {
            string strTblMaster = string.Empty;
            string strTblDetail = string.Empty;

            strTblMaster = "TBL_SPC_PROCESSINDEX_MASTER";
            strTblDetail = "TBL_SPC_PROCESSINDEX_DETAIL";

            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT M.DEPARTMENT_ID
	, MAX(DP.{2}) DEPARTMENT_NAME
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '01' THEN D.PROCESSINDEX_CPK END) MONTH1
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '02' THEN D.PROCESSINDEX_CPK END) MONTH2
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '03' THEN D.PROCESSINDEX_CPK END) MONTH3
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '04' THEN D.PROCESSINDEX_CPK END) MONTH4
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '05' THEN D.PROCESSINDEX_CPK END) MONTH5
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '06' THEN D.PROCESSINDEX_CPK END) MONTH6
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '07' THEN D.PROCESSINDEX_CPK END) MONTH7
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '08' THEN D.PROCESSINDEX_CPK END) MONTH8
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '09' THEN D.PROCESSINDEX_CPK END) MONTH9
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '10' THEN D.PROCESSINDEX_CPK END) MONTH10
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '11' THEN D.PROCESSINDEX_CPK END) MONTH11
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '12' THEN D.PROCESSINDEX_CPK END) MONTH12
	, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '13' THEN D.PROCESSINDEX_CPK END) AVERAGE
FROM {0} M
INNER JOIN {1} D ON M.PROCESSINDEX_ID = D.PROCESSINDEX_ID
INNER JOIN TBL_COM_CODEINFO DP ON M.DEPARTMENT_ID = DP.CODE AND DP.GROUP_CODE = 'department' AND DP.USE_YN = 'Y'
", strTblMaster, strTblDetail, nameField);

            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON M.FACT_ID = GI.FACT_ID 
	AND M.LINE_ID = GI.LINE_ID 
	AND M.PROC_ID = GI.PROC_ID 
	AND M.GODS_ID = GI.GODS_ID 
	AND M.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
WHERE M.FACT_ID = '{1}' AND D.PROCESSINDEX_YEAR = '{0}' AND D.PROCESSINDEX_DAY = '*'
GROUP BY M.DEPARTMENT_ID
", strYear, strFactory);

            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetPPKTrendCompareData(string strFactory, string strYear, string strPrevYear, string inspectDivision = "all")
        {
            string strTblMaster = string.Empty;
            string strTblDetail = string.Empty;

            strTblMaster = "TBL_SPC_PROCESSINDEX_MASTER";
            strTblDetail = "TBL_SPC_PROCESSINDEX_DETAIL";

            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT *
	, ISNULL(B.AVERAGE,0) PREV_AVERAGE
FROM
(
	SELECT M.DEPARTMENT_ID
	    , MAX(DP.{2}) DEPARTMENT_NAME
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '01' THEN D.PROCESSINDEX_PPK END) MONTH1
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '02' THEN D.PROCESSINDEX_PPK END) MONTH2
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '03' THEN D.PROCESSINDEX_PPK END) MONTH3
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '04' THEN D.PROCESSINDEX_PPK END) MONTH4
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '05' THEN D.PROCESSINDEX_PPK END) MONTH5
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '06' THEN D.PROCESSINDEX_PPK END) MONTH6
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '07' THEN D.PROCESSINDEX_PPK END) MONTH7
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '08' THEN D.PROCESSINDEX_PPK END) MONTH8
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '09' THEN D.PROCESSINDEX_PPK END) MONTH9
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '10' THEN D.PROCESSINDEX_PPK END) MONTH10
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '11' THEN D.PROCESSINDEX_PPK END) MONTH11
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '12' THEN D.PROCESSINDEX_PPK END) MONTH12
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '13' THEN D.PROCESSINDEX_PPK END) AVERAGE
	FROM {0} M
	INNER JOIN {1} D ON M.PROCESSINDEX_ID = D.PROCESSINDEX_ID
	INNER JOIN TBL_COM_CODEINFO DP ON M.DEPARTMENT_ID = DP.CODE AND DP.GROUP_CODE = 'department' AND DP.USE_YN = 'Y'
", strTblMaster, strTblDetail, nameField);

            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON M.FACT_ID = GI.FACT_ID 
	AND M.LINE_ID = GI.LINE_ID 
	AND M.PROC_ID = GI.PROC_ID 
	AND M.GODS_ID = GI.GODS_ID 
	AND M.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
	WHERE D.PROCESSINDEX_YEAR = '{0}' AND D.PROCESSINDEX_DAY = '*'
	GROUP BY M.DEPARTMENT_ID
) A
LEFT JOIN
(
	SELECT M.DEPARTMENT_ID
	    , MAX(DP.{4}) DEPARTMENT_NAME
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '01' THEN D.PROCESSINDEX_PPK END) MONTH1
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '02' THEN D.PROCESSINDEX_PPK END) MONTH2
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '03' THEN D.PROCESSINDEX_PPK END) MONTH3
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '04' THEN D.PROCESSINDEX_PPK END) MONTH4
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '05' THEN D.PROCESSINDEX_PPK END) MONTH5
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '06' THEN D.PROCESSINDEX_PPK END) MONTH6
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '07' THEN D.PROCESSINDEX_PPK END) MONTH7
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '08' THEN D.PROCESSINDEX_PPK END) MONTH8
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '09' THEN D.PROCESSINDEX_PPK END) MONTH9
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '10' THEN D.PROCESSINDEX_PPK END) MONTH10
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '11' THEN D.PROCESSINDEX_PPK END) MONTH11
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '12' THEN D.PROCESSINDEX_PPK END) MONTH12
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '13' THEN D.PROCESSINDEX_PPK END) AVERAGE
	FROM {2} M
	INNER JOIN {3} D ON M.PROCESSINDEX_ID = D.PROCESSINDEX_ID
	INNER JOIN TBL_COM_CODEINFO DP ON M.DEPARTMENT_ID = DP.CODE AND DP.GROUP_CODE = 'department' AND DP.USE_YN = 'Y'
", strYear, strPrevYear, strTblMaster, strTblDetail, nameField);

            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
    INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON M.FACT_ID = GI.FACT_ID 
	AND M.LINE_ID = GI.LINE_ID 
	AND M.PROC_ID = GI.PROC_ID 
	AND M.GODS_ID = GI.GODS_ID 
	AND M.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
	WHERE M.FACT_ID = '{2}' AND D.PROCESSINDEX_YEAR = '{1}' AND D.PROCESSINDEX_DAY = '*'
	GROUP BY M.DEPARTMENT_ID
) B ON A.DEPARTMENT_ID = B.DEPARTMENT_ID
", strYear, strPrevYear, strFactory);

            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetCPKTrendCompareData(string strFactory, string strYear, string strPrevYear, string inspectDivision = "all")
        {
            string strTblMaster = string.Empty;
            string strTblDetail = string.Empty;

            strTblMaster = "TBL_SPC_PROCESSINDEX_MASTER";
            strTblDetail = "TBL_SPC_PROCESSINDEX_DETAIL";

            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT *
	, ISNULL(B.AVERAGE,0) PREV_AVERAGE
FROM
(
	SELECT M.DEPARTMENT_ID
	    , MAX(DP.{2}) DEPARTMENT_NAME
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '01' THEN D.PROCESSINDEX_CPK END) MONTH1
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '02' THEN D.PROCESSINDEX_CPK END) MONTH2
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '03' THEN D.PROCESSINDEX_CPK END) MONTH3
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '04' THEN D.PROCESSINDEX_CPK END) MONTH4
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '05' THEN D.PROCESSINDEX_CPK END) MONTH5
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '06' THEN D.PROCESSINDEX_CPK END) MONTH6
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '07' THEN D.PROCESSINDEX_CPK END) MONTH7
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '08' THEN D.PROCESSINDEX_CPK END) MONTH8
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '09' THEN D.PROCESSINDEX_CPK END) MONTH9
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '10' THEN D.PROCESSINDEX_CPK END) MONTH10
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '11' THEN D.PROCESSINDEX_CPK END) MONTH11
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '12' THEN D.PROCESSINDEX_CPK END) MONTH12
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '13' THEN D.PROCESSINDEX_CPK END) AVERAGE
	FROM {0} M
	INNER JOIN {1} D ON M.PROCESSINDEX_ID = D.PROCESSINDEX_ID
	INNER JOIN TBL_COM_CODEINFO DP ON M.DEPARTMENT_ID = DP.CODE AND DP.GROUP_CODE = 'department' AND DP.USE_YN = 'Y'
", strTblMaster, strTblDetail, nameField);

            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON M.FACT_ID = GI.FACT_ID 
	AND M.LINE_ID = GI.LINE_ID 
	AND M.PROC_ID = GI.PROC_ID 
	AND M.GODS_ID = GI.GODS_ID 
	AND M.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
	WHERE D.PROCESSINDEX_YEAR = '{0}' AND D.PROCESSINDEX_DAY = '*'
	GROUP BY M.DEPARTMENT_ID
) A
LEFT JOIN
(
	SELECT M.DEPARTMENT_ID
	    , MAX(DP.{4}) DEPARTMENT_NAME
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '01' THEN D.PROCESSINDEX_CPK END) MONTH1
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '02' THEN D.PROCESSINDEX_CPK END) MONTH2
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '03' THEN D.PROCESSINDEX_CPK END) MONTH3
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '04' THEN D.PROCESSINDEX_CPK END) MONTH4
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '05' THEN D.PROCESSINDEX_CPK END) MONTH5
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '06' THEN D.PROCESSINDEX_CPK END) MONTH6
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '07' THEN D.PROCESSINDEX_CPK END) MONTH7
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '08' THEN D.PROCESSINDEX_CPK END) MONTH8
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '09' THEN D.PROCESSINDEX_CPK END) MONTH9
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '10' THEN D.PROCESSINDEX_CPK END) MONTH10
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '11' THEN D.PROCESSINDEX_CPK END) MONTH11
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '12' THEN D.PROCESSINDEX_CPK END) MONTH12
		, AVG(CASE WHEN D.PROCESSINDEX_MONTH = '13' THEN D.PROCESSINDEX_CPK END) AVERAGE
	FROM {2} M
	INNER JOIN {3} D ON M.PROCESSINDEX_ID = D.PROCESSINDEX_ID
	INNER JOIN TBL_COM_CODEINFO DP ON M.DEPARTMENT_ID = DP.CODE AND DP.GROUP_CODE = 'department' AND DP.USE_YN = 'Y'
", strYear, strPrevYear, strTblMaster, strTblDetail, nameField);

            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
    INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON M.FACT_ID = GI.FACT_ID 
	AND M.LINE_ID = GI.LINE_ID 
	AND M.PROC_ID = GI.PROC_ID 
	AND M.GODS_ID = GI.GODS_ID 
	AND M.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
	WHERE M.FACT_ID = '{2}' AND D.PROCESSINDEX_YEAR = '{1}' AND D.PROCESSINDEX_DAY = '*'
	GROUP BY M.DEPARTMENT_ID
) B ON A.DEPARTMENT_ID = B.DEPARTMENT_ID
", strYear, strPrevYear, strFactory);

            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetAbnormalYearData(string strYear, string inspectDivision = "all")
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT A.FACT_ID
	, A.FACT_NAME
	, A.ABNO OCCUR_RULE
	, (ISNULL(CNT,0) / A.ABNO * 100) ACTION_RULE
FROM
(
	SELECT A.FACT_ID
		, MAX(F.NAME_K) FACT_NAME
		, SUM(1.0) ABNO
		, SUM(CASE WHEN A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT 
	FROM TBL_SPC_ABNORMAL_RESULT A WITH(NOLOCK) 
	INNER JOIN TBL_COM_FACTORY F WITH(NOLOCK)  ON A.FACT_ID = F.FACT_ID AND F.USE_YN = 'Y'
");
            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON A.FACT_ID = GI.FACT_ID 
	AND A.LINE_ID = GI.LINE_ID 
	AND A.PROC_ID = GI.PROC_ID 
	AND A.GODS_ID = GI.GODS_ID 
	AND A.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
	WHERE YEAR(A.INSPECT_DT) = '{0}' 
	GROUP BY  A.FACT_ID
) A
", strYear);

            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetAbnormalMonthData(string strYear, string inspectDivision = "all")
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT A.FACT_ID
	, A.FACT_NAME
	, A.ABNO1 OCCUR_RULE1
	, CASE WHEN A.ABNO1 = 0 THEN 0 ELSE (ISNULL(CNT1,0) / A.ABNO1 * 100) END MONTH1
	, A.ABNO2 OCCUR_RULE2
	, CASE WHEN A.ABNO2 = 0 THEN 0 ELSE (ISNULL(CNT2,0) / A.ABNO2 * 100) END MONTH2
	, A.ABNO3 OCCUR_RULE3
	, CASE WHEN A.ABNO3 = 0 THEN 0 ELSE (ISNULL(CNT3,0) / A.ABNO3 * 100) END MONTH3
	, A.ABNO4 OCCUR_RULE4
	, CASE WHEN A.ABNO4 = 0 THEN 0 ELSE (ISNULL(CNT4,0) / A.ABNO4 * 100) END MONTH4
	, A.ABNO5 OCCUR_RULE5
	, CASE WHEN A.ABNO5 = 0 THEN 0 ELSE (ISNULL(CNT5,0) / A.ABNO5 * 100) END MONTH5
	, A.ABNO6 OCCUR_RULE6
	, CASE WHEN A.ABNO6 = 0 THEN 0 ELSE (ISNULL(CNT6,0) / A.ABNO6 * 100) END MONTH6
	, A.ABNO7 OCCUR_RULE7
	, CASE WHEN A.ABNO7 = 0 THEN 0 ELSE (ISNULL(CNT7,0) / A.ABNO7 * 100) END MONTH7
	, A.ABNO8 OCCUR_RULE8
	, CASE WHEN A.ABNO8 = 0 THEN 0 ELSE (ISNULL(CNT8,0) / A.ABNO8 * 100) END MONTH8
	, A.ABNO9 OCCUR_RULE9
	, CASE WHEN A.ABNO9 = 0 THEN 0 ELSE (ISNULL(CNT9,0) / A.ABNO9 * 100) END MONTH9
	, A.ABNO10 OCCUR_RULE10
	, CASE WHEN A.ABNO10 = 0 THEN 0 ELSE (ISNULL(CNT10,0) / A.ABNO10 * 100) END MONTH10
	, A.ABNO11 OCCUR_RULE11
	, CASE WHEN A.ABNO11 = 0 THEN 0 ELSE (ISNULL(CNT11,0) / A.ABNO11 * 100) END MONTH11
	, A.ABNO12 OCCUR_RULE12
	, CASE WHEN A.ABNO12 = 0 THEN 0 ELSE (ISNULL(CNT12,0) / A.ABNO12 * 100) END MONTH12
	, A.ABNO OCCUR_RULE,CASE WHEN A.ABNO1 = 0 THEN 0 ELSE (ISNULL(CNT,0) / A.ABNO * 100) END AVERAGE 
FROM 
(
	SELECT A.FACT_ID
	, MAX(F.NAME_K) FACT_NAME
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  1 THEN 1.0 ELSE 0.0 END) ABNO1
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  2 THEN 1.0 ELSE 0.0 END) ABNO2
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  3 THEN 1.0 ELSE 0.0 END) ABNO3
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  4 THEN 1.0 ELSE 0.0 END) ABNO4
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  5 THEN 1.0 ELSE 0.0 END) ABNO5
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  6 THEN 1.0 ELSE 0.0 END) ABNO6
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  7 THEN 1.0 ELSE 0.0 END) ABNO7
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  8 THEN 1.0 ELSE 0.0 END) ABNO8
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  9 THEN 1.0 ELSE 0.0 END) ABNO9
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) = 10 THEN 1.0 ELSE 0.0 END) ABNO10
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) = 11 THEN 1.0 ELSE 0.0 END) ABNO11
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) = 12 THEN 1.0 ELSE 0.0 END) ABNO12
	, SUM(1.0) ABNO
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  1 AND A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT1
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  2 AND A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT2
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  3 AND A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT3
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  4 AND A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT4
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  5 AND A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT5
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  6 AND A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT6
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  7 AND A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT7
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  8 AND A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT8
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) =  9 AND A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT9
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) = 10 AND A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT10
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) = 11 AND A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT11
	, SUM(CASE WHEN MONTH(A.INSPECT_DT) = 12 AND A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT12
	, SUM(CASE WHEN A.TREAT_YN = 'Y' THEN 1.0 ELSE 0.0 END) CNT
	FROM TBL_SPC_ABNORMAL_RESULT A WITH(NOLOCK)  
	INNER JOIN TBL_COM_FACTORY F WITH(NOLOCK)  ON A.FACT_ID = F.FACT_ID AND F.USE_YN = 'Y'
");
            if (!inspectDivision.Equals("all"))
            {
                sb.AppendFormat(@"
INNER JOIN [dbo].[TBL_SPC_GOODSINSPECT] GI ON A.FACT_ID = GI.FACT_ID 
	AND A.LINE_ID = GI.LINE_ID 
	AND A.PROC_ID = GI.PROC_ID 
	AND A.GODS_ID = GI.GODS_ID 
	AND A.INSP_ID = GI.INSP_ID 
	AND GI.INSP_DIVISION = '{0}'
", inspectDivision);
            }

            sb.AppendFormat(@"
	WHERE YEAR(A.INSPECT_DT) = '{0}'
	GROUP BY  A.FACT_ID
) A  
", strYear);

            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetCPKTotalList(string strYear, string strLang)
        {
            string strTbl = string.Empty;

            strTbl = "USP_TRENDS_CPK";

            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(strTbl);
            dbManagerMsSQL.AddInParameter(sc, "@pYear", SqlDbType.Int, strYear);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.VarChar, strLang.Substring(strLang.Length - 1));

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }


        public DataTable GetCPKDayList(string strYear
                                        , string strMonth
                                        , string strHQ
                                        , string strHQUNIT
                                        , string strFact
                                        , string strLine
                                        , string strProc
                                        , string strGoods
                                        , string strInsp)

        {
            string strTbl = string.Empty;

            strTbl = "USP_TRENDS_DAY_CPK";

            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(strTbl);
            dbManagerMsSQL.AddInParameter(sc, "@pYear", SqlDbType.Int, strYear);
            dbManagerMsSQL.AddInParameter(sc, "@pMonth", SqlDbType.Int, strMonth);
            dbManagerMsSQL.AddInParameter(sc, "@pHQ", SqlDbType.VarChar, strHQ);
            dbManagerMsSQL.AddInParameter(sc, "@pHQUNIT", SqlDbType.VarChar, strHQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@pFact", SqlDbType.VarChar, strFact);
            dbManagerMsSQL.AddInParameter(sc, "@pLine", SqlDbType.VarChar, strLine);
            dbManagerMsSQL.AddInParameter(sc, "@pproc", SqlDbType.VarChar, strProc);
            dbManagerMsSQL.AddInParameter(sc, "@pGoods", SqlDbType.VarChar, strGoods);
            dbManagerMsSQL.AddInParameter(sc, "@pInsp", SqlDbType.VarChar, strInsp);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        #endregion

        #region 이상점 관련
        public DataTable GetAbnormalList(string strHQ, string strHQUNIT, string strFactory, DateTime startDt, DateTime endDt, int notTreat, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_ABNORMAL_RESULT");
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, strHQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, strHQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactory);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, startDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, endDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@NotTreat", SqlDbType.Int, notTreat);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetAbnormalList_SEAN(string strHQ, string strHQUNIT, string strFactory, DateTime startDt, DateTime endDt, int notTreat, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_ABNORMAL_RESULT_SEAN");
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, strHQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, strHQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactory);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, startDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, endDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@NotTreat", SqlDbType.Int, notTreat);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetAbnormalList(string strFactID, string strLineID, string strProcID, string strGodID, string strInspID, string strLotID, string strType, DateTime startDt, DateTime endDt, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_ABNORMAL_RESULT");
            dbManagerMsSQL.AddInParameter(sc, "@LOT_ID", SqlDbType.VarChar, strLotID);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactID);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, strLineID);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, strProcID);
            dbManagerMsSQL.AddInParameter(sc, "@GOD_ID", SqlDbType.VarChar, strGodID);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, strInspID);
            dbManagerMsSQL.AddInParameter(sc, "@ABNORMAL_TYPE", SqlDbType.VarChar, strType);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, startDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, endDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetAbnormalRuleList(string strFactory, DateTime startDt, DateTime endDt, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_ABNORMAL_RESULT_RULE");
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactory);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, startDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, endDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetAbnormalTrend(string strFactory, DateTime startDt, DateTime endDt, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_ABNORMAL_RESULT_TREND");
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactory);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, startDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, endDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetAbnormalMonthlyTrend(string strFactory, DateTime startDt, DateTime endDt, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_ABNORMAL_RESULT_MONTHLY_TREND");
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactory);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, startDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, endDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetAbnormalTotalTrend(string strFactory, DateTime startDt, DateTime endDt, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_ABNORMAL_TOTAL_TREND");
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactory);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, startDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, endDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetAbnormalAction(string strLotId, string strHQ, string strHQUNIT, string strFactory, string strLineId, string strProcId, string strGodsId, string strInspId, string strAbnormalType)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT *
FROM TBL_SPC_ABNORMAL_RESULT
WHERE HQ = '{7}' AND HQUNIT = '{8}' AND LOT_ID = '{0}' AND FACT_ID = '{1}' AND LINE_ID = '{6}' AND PROC_ID = '{2}' AND GODS_ID = '{3}' AND INSP_ID = '{4}' AND ABNORMAL_TYPE = '{5}'
", strLotId, strFactory, strProcId, strGodsId, strInspId, strAbnormalType, strLineId, strHQ, strHQUNIT);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public void SaveAbnormalAction(SpcPointInfo spi, string checkPointText, string checkPointCode, string actionPlanText, string actionPlanCode)
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_SAVE_ABNORMAL_ACTION");
            dbManagerMsSQL.AddInParameter(sc, "@LOT_ID", SqlDbType.VarChar, spi.strLotId);
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, spi.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, spi.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, spi.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, spi.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, spi.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, spi.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, spi.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@INSPECT_DT", SqlDbType.DateTime, spi.wdate);
            dbManagerMsSQL.AddInParameter(sc, "@ABNORMAL_TYPE", SqlDbType.VarChar, spi.Type);
            dbManagerMsSQL.AddInParameter(sc, "@ABNORMAL_ACTION", SqlDbType.Text, actionPlanText);
            dbManagerMsSQL.AddInParameter(sc, "@ABNORMAL_ACTION_CODE", SqlDbType.VarChar, actionPlanCode);
            dbManagerMsSQL.AddInParameter(sc, "@CHECK_POINT", SqlDbType.Text, checkPointText);
            dbManagerMsSQL.AddInParameter(sc, "@CHECK_POINT_CODE", SqlDbType.VarChar, checkPointCode);
            dbManagerMsSQL.AddInParameter(sc, "@TREAT_YN", SqlDbType.Char, spi.TreatYN);
            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, UserInfo.UserID);
            dbManagerMsSQL.AddInParameter(sc, "@LOT_NO", SqlDbType.VarChar, spi.strLotNo);
            dbManagerMsSQL.AddInParameter(sc, "@ISDOOSAN_ITEM", SqlDbType.Char, spi.strIsDoosanItem);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        #endregion

        #region OCAP 관련
        public DataTable GetOCAPList(string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_OCAP_LIST");
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public void SaveOCAP(DataRow dr)
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_SAVE_OCAP");
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, dr["FACT_ID"].ToString());
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, dr["LINE_ID"].ToString());
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, dr["PROC_ID"].ToString());
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, dr["GODS_ID"].ToString());
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, dr["INSP_ID"].ToString());
            dbManagerMsSQL.AddInParameter(sc, "@CHECKPOINT", SqlDbType.Text, dr["CHECK_POINT"].ToString());
            dbManagerMsSQL.AddInParameter(sc, "@ACTIONPLAN", SqlDbType.Text, dr["ACTION_PLAN"].ToString());
            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.NVarChar, UserInfo.UserID);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        public DataTable GetOCAPActionPlant(string strLotId, string strFactory, string strLineId, string strProcId, string strGodsId, string strInspId, string strAbnormalType)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT ABNORMAL_ACTION
FROM TBL_SPC_ABNORMAL_RESULT
WHERE LOT_ID = '{0}' AND FACT_ID = '{1}' AND LINE_ID = '{6}' AND PROC_ID = '{2}' AND GODS_ID = '{3}' AND INSP_ID = '{4}' AND ABNORMAL_TYPE = '{5}'
", strLotId, strFactory, strProcId, strGodsId, strInspId, strAbnormalType, strLineId);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetOCAPAction(string strHQ, string strHQUNIT, string strFactory, string strLineId, string strProcId, string strGodsId, string strInspId)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT CHECK_POINT, ACTION_PLAN  
FROM TBL_SPC_OCAP
WHERE HQ = '{5}' AND HQUNIT = '{6}' FACT_ID = '{0}' AND LINE_ID = '{4}' AND PROC_ID = '{1}' AND GODS_ID = '{2}' AND INSP_ID = '{3}' 
", strFactory, strProcId, strGodsId, strInspId, strLineId);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        #endregion

        #region 이상원인 설정 관련
        #endregion

        public DataTable GetAbnormalSetup()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT ABNO_SEQ
    , ABNO_STANDARD
    , ABNO_USEYN 
FROM TBL_SPC_ABNORMAL_SETUP
ORDER BY ABNO_SEQ
");

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public void SaveAbnormalSetup(string abnoSeq, string abnoStandard, string abnoYn)
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_SAVE_ABNORMAL_SETUP");
            dbManagerMsSQL.AddInParameter(sc, "@ABNO_SEQ", SqlDbType.Int, abnoSeq);
            dbManagerMsSQL.AddInParameter(sc, "@ABNO_STANDARD", SqlDbType.Float, abnoStandard);
            dbManagerMsSQL.AddInParameter(sc, "@ABNO_USEYN", SqlDbType.Char, abnoYn);
            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, UserInfo.UserID);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        #region 서버 프로그램
        public DataTable SaveCalcProcessCapability(InspectionSelectInfo info, string strYear, string strWeek, string strMonth, string strDay, StatisticsInfo statInfo)
        {
            StringBuilder sb = new StringBuilder();

            string procedureName = "USP_SAVE_PROCESS_CAPABILITY";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dbManagerMsSQL.AddInParameter(sc, "@YEAR", SqlDbType.Char, strYear);
            dbManagerMsSQL.AddInParameter(sc, "@WEEK", SqlDbType.Char, strWeek);
            dbManagerMsSQL.AddInParameter(sc, "@MONTH", SqlDbType.Char, strMonth);
            dbManagerMsSQL.AddInParameter(sc, "@DAY", SqlDbType.Char, strDay);
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, info.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, info.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, info.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@DEPARTMENT_ID", SqlDbType.VarChar, info.DepartmentId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, info.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, info.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, info.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, info.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@EQUI_ID", SqlDbType.VarChar, "*");

            if (!string.IsNullOrEmpty(info.SpecLower)) dbManagerMsSQL.AddInParameter(sc, "@SPEC_LOWER", SqlDbType.Decimal, info.SpecLower);
            if (!string.IsNullOrEmpty(info.SpecMid)) dbManagerMsSQL.AddInParameter(sc, "@SPEC_MID", SqlDbType.Decimal, info.SpecMid);
            if (!string.IsNullOrEmpty(info.SpecUpper)) dbManagerMsSQL.AddInParameter(sc, "@SPEC_UPPER", SqlDbType.Decimal, info.SpecUpper);

            if (!string.IsNullOrEmpty(statInfo.ControllimitLower)) dbManagerMsSQL.AddInParameter(sc, "@CONTROLLIMIT_LOWER", SqlDbType.Decimal, statInfo.ControllimitLower);
            if (!string.IsNullOrEmpty(statInfo.ControllimitMid)) dbManagerMsSQL.AddInParameter(sc, "@CONTROLLIMIT_MID", SqlDbType.Decimal, statInfo.ControllimitMid);
            if (!string.IsNullOrEmpty(statInfo.ControllimitUpper)) dbManagerMsSQL.AddInParameter(sc, "@CONTROLLIMIT_UPPER", SqlDbType.Decimal, statInfo.ControllimitUpper);
            if (!string.IsNullOrEmpty(statInfo.SubControllimitLower)) dbManagerMsSQL.AddInParameter(sc, "@SUB_CONTROLLIMIT_LOWER", SqlDbType.Decimal, statInfo.SubControllimitLower);
            if (!string.IsNullOrEmpty(statInfo.SubControllimitMid)) dbManagerMsSQL.AddInParameter(sc, "@SUB_CONTROLLIMIT_MID", SqlDbType.Decimal, statInfo.SubControllimitMid);
            if (!string.IsNullOrEmpty(statInfo.SubControllimitUpper)) dbManagerMsSQL.AddInParameter(sc, "@SUB_CONTROLLIMIT_UPPER", SqlDbType.Decimal, statInfo.SubControllimitUpper);

            dbManagerMsSQL.AddInParameter(sc, "@OPL_YN", SqlDbType.Char, statInfo.OplYn);
            dbManagerMsSQL.AddInParameter(sc, "@DATA_COUNT", SqlDbType.Int, statInfo.DataCount);
            dbManagerMsSQL.AddInParameter(sc, "@CP", SqlDbType.Decimal, Convert.ToDecimal(Math.Round(statInfo.Cp, DataInfo.DecimalPointCpPpk)));
            dbManagerMsSQL.AddInParameter(sc, "@CPK", SqlDbType.Decimal, Convert.ToDecimal(Math.Round(statInfo.Cpk, DataInfo.DecimalPointCpPpk)));
            dbManagerMsSQL.AddInParameter(sc, "@PP", SqlDbType.Decimal, Convert.ToDecimal(Math.Round(statInfo.Pp, DataInfo.DecimalPointCpPpk)));
            dbManagerMsSQL.AddInParameter(sc, "@PPK", SqlDbType.Decimal, Convert.ToDecimal(Math.Round(statInfo.Ppk, DataInfo.DecimalPointCpPpk)));
            dbManagerMsSQL.AddInParameter(sc, "@SAMPLESIZE", SqlDbType.Int, statInfo.SampleSize);
            dbManagerMsSQL.AddInParameter(sc, "@AVERAGE", SqlDbType.Decimal, Convert.ToDecimal(Math.Round(statInfo.Average, DataInfo.DecimalPointAvgStdVar)));
            dbManagerMsSQL.AddInParameter(sc, "@STDDEV", SqlDbType.Decimal, Convert.ToDecimal(Math.Round(statInfo.Stddev, DataInfo.DecimalPointAvgStdVar)));
            dbManagerMsSQL.AddInParameter(sc, "@VARIANCE", SqlDbType.Decimal, Convert.ToDecimal(Math.Round(statInfo.Variance, DataInfo.DecimalPointAvgStdVar)));

            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, "SPC SERVER");

            DataTable dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");

            return dtData;
        }

        public DataTable GetMQCalcProcessCapability(InspectionSelectInfo info, string strYear, string strMonth, string strDay)
        {
            string query = $@"
DECLARE @INDEX_ID varchar(50) = ''
	
SELECT @INDEX_ID = PROCESSINDEX_ID
FROM TBL_SPC_PROCESSINDEX_MASTER
WHERE HQ = '{info.HQ}'
AND HQUNIT = '{info.HQUNIT}'
AND FACT_ID = '{info.FactId}' 
AND LINE_ID = '{info.LineId}' 
AND PROC_ID = '{info.ProcId}' 
AND GODS_ID = '{info.GodsId}'  
AND INSP_ID = '{info.InspId}' 

SELECT A.PROCESSINDEX_YEAR          piY 
	, A.PROCESSINDEX_MONTH	        piM
	, A.PROCESSINDEX_WEEK	        piW
	, A.PROCESSINDEX_DAY	        piD
    , B.HQ                          HQ
    , B.HQUNIT                      HQUNIT
	, B.FACT_ID                     factId
	, B.PROC_ID                     procId
	, B.LINE_ID                     lineId
	, B.GODS_ID                     godsId
	, B.INSP_ID                     inspId
	, A.SPEC_LOWER					specLower
	, A.SPEC_MID					specMid
	, A.SPEC_UPPER					specUpper
	, A.CONTROLLIMIT_LOWER			lcl
	, A.CONTROLLIMIT_MID			cl
	, A.CONTROLLIMIT_UPPER			ucl
	, A.SUB_CONTROLLIMIT_MID		rcl
	, A.SUB_CONTROLLIMIT_UPPER		rucl  
	, A.OPL_YN						oplYn
	, A.PROCESSINDEX_CP		        piCp
	, A.PROCESSINDEX_CPK	        piCpk
	, A.PROCESSINDEX_PP		        piPp
	, A.PROCESSINDEX_PPK	        piPpk
	, A.SAMPLESIZE			        samplesize
	, A.AVERAGE				        average
	, A.STDDEV				        stddev
	, A.VARIANCE			        variance
	, A.CRUD				        crud
	, A.INDEX_KEY			        idxKey
	, A.RAWNUM                      rawNumber
FROM TBL_SPC_PROCESSINDEX_DETAIL A
INNER JOIN TBL_SPC_PROCESSINDEX_MASTER B ON A.PROCESSINDEX_ID = B.PROCESSINDEX_ID
INNER JOIN TBL_COM_FACTORY FAC ON B.FACT_ID = FAC.FACT_ID AND FAC.ISDOOSAN_ITEM = 'Y'
INNER JOIN TBL_COM_PROCESS PRC ON B.PROC_ID = PRC.PROC_ID AND PRC.ISDOOSAN_ITEM = 'Y'
INNER JOIN TBL_COM_LINE LIN ON B.LINE_ID = LIN.LINE_ID AND LIN.ISDOOSAN_ITEM = 'Y'
INNER JOIN TBL_COM_GOODS GOD ON B.GODS_ID = GOD.GODS_ID AND GOD.ISDOOSAN_ITEM = 'Y'
INNER JOIN TBL_SPC_INSPECT INS ON B.INSP_ID = INS.INSP_ID AND INS.ISDOOSAN_ITEM = 'Y'
INNER JOIN TBL_SPC_GOODSINSPECT GI ON B.HQ = GI.HQ
    AND B.HQUNIT = GI.HQUNIT
    AND B.FACT_ID = GI.FACT_ID 
    AND B.PROC_ID = GI.PROC_ID
 	 AND B.LINE_ID = GI.LINE_ID
 	 AND B.GODS_ID = GI.GODS_ID
 	 AND B.INSP_ID = GI.INSP_ID
WHERE A.PROCESSINDEX_ID = @INDEX_ID 
    AND A.PROCESSINDEX_YEAR = '{strYear}' 
    AND A.PROCESSINDEX_MONTH = '{strMonth}'  
    AND A.PROCESSINDEX_DAY = '{strDay}' 
    AND GI.ISDOOSAN_ITEM = 'Y'  
    AND GI.USE_YN = 'Y'  /*   2020-08-18   ADD    AND GI.USE_YN = 'Y'  */
    AND ISNULL(A.IS_SENT, 'N') <> 'Y'
";

            DataTable dtData = this.dbManagerMsSQL.DirectQuery(query);

            return dtData;
        }

        #region 관리선 계산
        public bool UpdateManageChartHistory(DataRow rowData, string ManageChartRSN, string ControlYn)
        {
            StringBuilder sb = new StringBuilder();

            try
            {
                SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_SAVE_MANAGECHART_HISTORY");

                dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, rowData["FACT_ID"].ToString());
                dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, rowData["LINE_ID"].ToString());
                dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, rowData["PROC_ID"].ToString());
                dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, rowData["GODS_ID"].ToString());
                dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, rowData["INSP_ID"].ToString());
                dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, "spcadmin");
                dbManagerMsSQL.AddInParameter(sc, "@MANAGECHART_RSN", SqlDbType.VarChar, ManageChartRSN);
                dbManagerMsSQL.AddInParameter(sc, "@CONTROLYN", SqlDbType.VarChar, ControlYn);

                int iResult = this.dbManagerMsSQL.ExecuteNonQuery(sc);
                if (iResult > 0) return true;
                else return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public void SaveAbnormalList(InspectionSelectInfo info, string LotId, string LotNo, string AbnormalType, DateTime inspetDt)
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_Save_Abnormal");
            dbManagerMsSQL.AddInParameter(sc, "@LOT_ID", SqlDbType.VarChar, LotId);
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, info.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, info.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, info.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, info.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, info.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, info.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, info.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@ABNORMAL_TYPE", SqlDbType.VarChar, AbnormalType);
            dbManagerMsSQL.AddInParameter(sc, "@ISDOOSAN_ITEM", SqlDbType.Char, info.IsDoosanItem);
            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, "spcadmin");
            dbManagerMsSQL.AddInParameter(sc, "@INSPECT_DT", SqlDbType.DateTime, inspetDt);
            dbManagerMsSQL.AddInParameter(sc, "@LOT_NO", SqlDbType.VarChar, LotNo);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }
        #endregion

        #endregion


        #region 자주검사 입력 메뉴
        public DataTable GetAngleMapping(string strAngleId, decimal insp_data)
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_ANGLE_MAPPING");
            dbManagerMsSQL.AddInParameter(sc, "@ANGLE_ID", SqlDbType.VarChar, strAngleId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_DATA", SqlDbType.Decimal, insp_data);
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }
        #endregion

        #region 자주검사 설정 메뉴
        public DataTable GetMeasureInfoList()
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_MEASUREINFO_LIST");
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetStepInfo(string strFactory, string strLineId, string strProcId, string strGodsId, string strInspId)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT [STEP_A], [STEP_B] 
FROM TBL_SPC_GOODSINSPECT
WHERE FACT_ID = '{0}' AND LINE_ID = '{4}' AND PROC_ID = '{1}' AND GODS_ID = '{2}' AND INSP_ID = '{3}' 
", strFactory, strProcId, strGodsId, strInspId, strLineId);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetAngleID(string strFactory, string strLineId, string strProcId, string strGodsId, string strInspId)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT ANGLE_ID
FROM TBL_SPC_GOODSINSPECT
WHERE FACT_ID = '{0}' AND LINE_ID = '{4}' AND PROC_ID = '{1}' AND GODS_ID = '{2}' AND INSP_ID = '{3}' 
", strFactory, strProcId, strGodsId, strInspId, strLineId);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public DataTable GetInspectDataLot(string strFactory, string strLineId, string strProcId, string strGodsId, string strInspId, string strLotId)
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_INSPECT_DATA_LOT");

            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactory);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, strLineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, strProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, strGodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, strInspId);
            dbManagerMsSQL.AddInParameter(sc, "@LOT_ID", SqlDbType.VarChar, strLotId);

            DataTable dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public void ModifyInspectDataLot(string strFactory, string strLineId, string strProcId, string strGodsId, string strInspId, string strLotId, string userId, string strChoGubun)
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_UPDATE_INSP_DATA_LOT");
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactory);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, strLineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, strProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, strGodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, strInspId);
            dbManagerMsSQL.AddInParameter(sc, "@LOT_ID", SqlDbType.VarChar, strLotId);
            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, userId);
            dbManagerMsSQL.AddInParameter(sc, "@CHO_GUBUN", SqlDbType.VarChar, strChoGubun);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        public void ModifyInspectDataLotValue(string strHQ, string strHQUNIT, string strFactory, string strLineId, string strProcId, string strGodsId, string strInspId, string strLotId, string strSeq, string value, DateTime? updateDt = null)
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_UPDATE_INSP_DATA_LOT_VALUE");
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, strHQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, strHQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactory);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, strLineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, strProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, strGodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, strInspId);
            dbManagerMsSQL.AddInParameter(sc, "@LOT_ID", SqlDbType.VarChar, strLotId);
            dbManagerMsSQL.AddInParameter(sc, "@SEQ", SqlDbType.Int, strSeq);
            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, UserInfo.UserID);
            dbManagerMsSQL.AddInParameter(sc, "@VALUE", SqlDbType.Decimal, value);
            dbManagerMsSQL.AddInParameter(sc, "@INSPECT_DT", SqlDbType.DateTime, updateDt);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }


        public void SaveInterface(DataRow dr)
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_SAVE_INTERFACE");
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, dr["FACT_ID"].ToString());
            dbManagerMsSQL.AddInParameter(sc, "@DEPART_ID", SqlDbType.VarChar, dr["DEPARTMENT_ID"].ToString());
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, dr["LINE_ID"].ToString());
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, dr["PROC_ID"].ToString());
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, dr["INSP_ID"].ToString());
            dbManagerMsSQL.AddInParameter(sc, "@MEASURE_NO", SqlDbType.VarChar, dr["MEASURE_NO"].ToString());

            string strUseYn = string.IsNullOrEmpty(dr["USE_YN"].ToString()) ? "Y" : dr["USE_YN"].ToString();
            dbManagerMsSQL.AddInParameter(sc, "@USE_YN", SqlDbType.VarChar, strUseYn);
            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, UserInfo.UserID);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        public void DeleteInterface(DataRow dr)
        {
            string strQuery = string.Format(@"
DELETE FROM TBL_SPC_INTERFACE
WHERE FACT_ID = '{0}'
AND DEPARTMENT_ID = '{1}'
AND LINE_ID = '{2}'
AND PROC_ID = '{3}'
AND INSP_ID = '{4}'
AND MEASURE_NO = '{5}'
", dr["FACT_ID"].ToString()
, dr["DEPARTMENT_ID"].ToString()
, dr["LINE_ID"].ToString()
, dr["PROC_ID"].ToString()
, dr["INSP_ID"].ToString()
, dr["MEASURE_NO"].ToString()
);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public DataTable GetInterface(string strLang = "K")
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_INTERFACE");

            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            DataTable dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetTargetMeasureInfo(string FactId, string DepartmentId, string LineId, string ProcId, string InspId)
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_TARGET_MEASUREINFO");

            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, FactId);
            dbManagerMsSQL.AddInParameter(sc, "@DEPART_ID", SqlDbType.VarChar, DepartmentId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, LineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, InspId);

            DataTable dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        #endregion

        public bool doLogin(string strUserID)
        {
            string strQuery = @"SELECT USER_ID, ROLE_ID, USER_NAME, USER_PHONE, USER_MOBILE, USER_EMAIL, USER_DEPARTMENT, USER_AUTHORITY, USER_AREA, convert(varchar(16), LOGIN_DT, 121) LOGIN_DT, INSP_DIVISION, FAVORITE_MENU
                                FROM TBL_COM_MEMBERS
                                WHERE USER_ID = '{0}' AND USE_YN = 'Y' ";
            strQuery = string.Format(strQuery, strUserID);

            DataTable dtUser = this.dbManagerMsSQL.DirectQuery(strQuery);

            if (dtUser != null && dtUser.Rows.Count > 0)
            {
                // 사용자정보
                UserInfo.UserID = dtUser.Rows[0]["USER_ID"].ToString();
                UserInfo.RoleID = dtUser.Rows[0]["ROLE_ID"].ToString();
                UserInfo.UserName = dtUser.Rows[0]["USER_NAME"].ToString();
                UserInfo.UserPhone = dtUser.Rows[0]["USER_PHONE"].ToString();
                UserInfo.UserMobile = dtUser.Rows[0]["USER_MOBILE"].ToString();
                UserInfo.UserEmail = dtUser.Rows[0]["USER_EMAIL"].ToString();
                UserInfo.UserDepartment = dtUser.Rows[0]["USER_DEPARTMENT"].ToString();
                UserInfo.UserAuthority = dtUser.Rows[0]["USER_AUTHORITY"].ToString();
                UserInfo.UserArea = dtUser.Rows[0]["USER_AREA"].ToString();
                UserInfo.LoginDt = dtUser.Rows[0]["LOGIN_DT"].ToString();
                UserInfo.InspDivision = dtUser.Rows[0]["INSP_DIVISION"].ToString();
                //2020-07-27 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //사용자의 권한에 따라 Favorite 메뉴를 개인정보관리 화면에서 선택하게 하고
                //시스템 가동시 자동으로 화면에 표출하게
                //TBL_COM_MEMBERS 의 FAVORITE_MENU 컬럼사용
                UserInfo.FavoriteMenuID = dtUser.Rows[0]["FAVORITE_MENU"].ToString();

                // 로그인 시간저장
                strQuery = string.Format("UPDATE TBL_COM_MEMBERS SET LOGIN_DT = getdate() WHERE USER_ID = '{0}' ", UserInfo.UserID);
                this.dbManagerMsSQL.DirectNonQuery(strQuery);
                return true;
            }
            else
            {
                return false;
            }
        }

        public DataTable GetCompanyId()
        {
            string strQuery = @"SELECT TOP 1 INFORMATION FROM TBL_COM_CUSTOMER WHERE CUSTOMER_ID = '1000'";
            return this.dbManagerMsSQL.DirectQuery(strQuery);
        }
        public void SaveLogInHistory()
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_COM_ACCESSLOG_INS");
            dbManagerMsSQL.AddInParameter(sc, "@ip", SqlDbType.VarChar, GetCurrentIP());
            dbManagerMsSQL.AddInParameter(sc, "@USERID", SqlDbType.VarChar, UserInfo.UserID);

            DataTable dtData = dbManagerMsSQL.LoadDataTable(sc, "dtData");

            if (dtData != null && dtData.Rows.Count > 0)
            {
                strLogInCode = dtData.Rows[0][0].ToString();
            }
        }

        private string GetCurrentIP()
        {
            IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());
            string ClientIP = string.Empty;
            for (int i = 0; i < host.AddressList.Length; i++)
            {
                if (host.AddressList[i].AddressFamily == AddressFamily.InterNetwork)
                {
                    ClientIP = host.AddressList[i].ToString();
                    break;
                }
            }
            return ClientIP;
        }

        public void UpdateLotOutHistory()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("UPDATE TBL_COM_ACCESSLOG SET LOGOUTDATE = GETDATE() WHERE CODE = '{0}'", strLogInCode);
            dbManagerMsSQL.DirectNonQuery(sb.ToString());
        }

        public DataTable GetLogInHistory(DateTime FromDay, DateTime ToDay)
        {
            StringBuilder sb = new StringBuilder();
            string strFromDay = FromDay.ToString("yyyy-MM-dd");
            string strToDay = ToDay.AddDays(1).ToString("yyyy-MM-dd");

            sb.AppendFormat(@"
SELECT A.LOGINDATE
	, A.LOGOUTDATE
	, A.IP
	, A.USERID
	, B.USER_NAME
	, B.USER_DEPARTMENT
    , C.{0} DEPARTMENT_NAME
FROM TBL_COM_ACCESSLOG A
INNER JOIN TBL_COM_MEMBERS B ON A.USERID = B.USER_ID
LEFT JOIN TBL_COM_CODEINFO C ON B.USER_DEPARTMENT = C.CODE AND C.GROUP_CODE = 'department' AND C.USE_YN = 'Y'
WHERE A.LOGINDATE >= '{1}' AND A.LOGINDATE < '{2}' AND PROGRAMTYPE = 'SPC'
ORDER BY A.LOGINDATE DESC
", nameField, strFromDay, strToDay);

            DataTable dtData = dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public int GetGoodsInspectId(SpcPointInfo spi)
        {
            string strQuery = $"SELECT GOODSINSPECT_ID FROM TBL_SPC_GOODSINSPECT WHERE FACT_ID='{spi.FactId}' AND PROC_ID='{spi.ProcId}' AND GODS_ID='{spi.GodsId}' AND INSP_ID='{spi.InspId}' AND LINE_ID='{spi.LineId}'";
            SqlCommand sc = dbManagerMsSQL.GetSqlQueryCommand(strQuery);
            return (int)dbManagerMsSQL.ExecuteScalar(sc);
        }

        #region 환경설정

        #endregion


        public void InsertDiagram(string strHQ, string strHQUNIT, string strFactID, string strProcID, string strGodID, string strLineID, string strPath, string strFileName)
        {
            string procedureName = "USP_INSERT_DIAGRAM";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, strHQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, strHQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactID);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, strProcID);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, strGodID);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, strLineID);
            dbManagerMsSQL.AddInParameter(sc, "@PATH", SqlDbType.VarChar, strPath);
            dbManagerMsSQL.AddInParameter(sc, "@FILENAME", SqlDbType.VarChar, strFileName);
            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, UserInfo.UserID);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        public void InsertSpecApproval(string strHQ, string strHQUNIT, string strFactID, string strProcID, string strGodID, string strLineID, string strInspId, string strType)
        {
            string procedureName = "USP_SAVE_SPEC_APPROVAL";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, strHQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, strHQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactID);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, strProcID);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, strGodID);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, strLineID);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, strInspId);
            dbManagerMsSQL.AddInParameter(sc, "@TYPE", SqlDbType.Char, strType);
            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, UserInfo.UserID);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        public void UpdateDiagram(string strFactID, string strProcID, string strGodID, string strLineID, string path, string strUseYn)
        {
            string procedureName = "USP_UPDATE_DIAGRAM";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactID);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, strProcID);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, strGodID);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, strLineID);
            dbManagerMsSQL.AddInParameter(sc, "@PATH", SqlDbType.VarChar, path);
            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, UserInfo.UserID);
            dbManagerMsSQL.AddInParameter(sc, "@USE_YN", SqlDbType.VarChar, strUseYn);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        public DataTable GetSpecOutList(string strHQ, string strHQUNIT, string strFactory, DateTime startDt, DateTime endDt, int notTreat, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_SPECOUT_RESULT");
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, strHQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, strHQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactory);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, startDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, endDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@NotTreat", SqlDbType.Int, notTreat);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetSpecOutList_SEAN(string strHQ, string strHQUNIT, string strFactory, DateTime startDt, DateTime endDt, int notTreat, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_SPECOUT_RESULT_SEAN");
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, strHQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, strHQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, strFactory);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, startDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, endDt.ToString("yyyy-MM-dd HH:mm:ss"));
            dbManagerMsSQL.AddInParameter(sc, "@NotTreat", SqlDbType.Int, notTreat);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetSpecOutCheckPoint(string strLotId, string strHQ, string strHQUNIT, string strFactory, string strLineId, string strProcId, string strGodsId, string strInspId, string strSpecOutType)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT *
FROM TBL_SPC_SPECOUT_RESULT
WHERE LOT_ID = '{0}' AND HQ = '{7}' AND HQUNIT = '{8}' AND FACT_ID = '{1}' AND LINE_ID = '{6}' AND PROC_ID = '{2}' AND GODS_ID = '{3}' AND INSP_ID = '{4}' AND SPECOUT_TYPE = '{5}'
", strLotId, strFactory, strProcId, strGodsId, strInspId, strSpecOutType, strLineId, strHQ, strHQUNIT);

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public void SaveSpecOut(SpcPointInfo spi, string checkPointCode, string insertOnly = "N")
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_SAVE_SPECOUT");
            dbManagerMsSQL.AddInParameter(sc, "@LOT_ID", SqlDbType.VarChar, spi.strLotId);
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, spi.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, spi.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, spi.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, spi.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, spi.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, spi.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, spi.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@INSPECT_DT", SqlDbType.DateTime, spi.wdate);
            dbManagerMsSQL.AddInParameter(sc, "@SPECOUT_TYPE", SqlDbType.VarChar, spi.Type);
            dbManagerMsSQL.AddInParameter(sc, "@CHECK_POINT_CODE", SqlDbType.VarChar, checkPointCode);
            dbManagerMsSQL.AddInParameter(sc, "@TREAT_YN", SqlDbType.Char, spi.TreatYN);
            dbManagerMsSQL.AddInParameter(sc, "@INSERT_ONLY", SqlDbType.Char, insertOnly);
            dbManagerMsSQL.AddInParameter(sc, "@USER_ID", SqlDbType.VarChar, (string.IsNullOrEmpty(UserInfo.UserID) ? "spcadmin" : UserInfo.UserID));
            dbManagerMsSQL.AddInParameter(sc, "@LOT_NO", SqlDbType.VarChar, spi.strLotNo);
            dbManagerMsSQL.AddInParameter(sc, "@ISDOOSAN_ITEM", SqlDbType.Char, spi.strIsDoosanItem);

            if (!string.IsNullOrEmpty(spi.SpecLower)) dbManagerMsSQL.AddInParameter(sc, "@SPEC_LOWER", SqlDbType.Decimal, spi.SpecLower);
            if (!string.IsNullOrEmpty(spi.SpecLower)) dbManagerMsSQL.AddInParameter(sc, "@SPEC_MID", SqlDbType.Decimal, spi.SpecMid);
            if (!string.IsNullOrEmpty(spi.SpecLower)) dbManagerMsSQL.AddInParameter(sc, "@SPEC_UPPER", SqlDbType.Decimal, spi.SpecUpper);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        #region rabbitMQ 관련
        public void LoadVendorCode()
        {
            VendorCode = GetVenderCodeForHDMq();
        }

        public string GetVenderCodeForHDMq()
        {
            string strUrl = string.Empty;

            string customerId = AppConfigHelper.readAppSetting("HDCustomerID");
            if (string.IsNullOrEmpty(customerId))
            {
                customerId = "1000";
            }

            string strQuery = $@"SELECT	INFORMATION FROM TBL_COM_CUSTOMER WHERE CUSTOMER_ID = '{customerId}'";
            DataTable dtTemp = this.dbManagerMsSQL.DirectQuery(strQuery);

            if (dtTemp.Rows.Count > 0)
            {
                strUrl = dtTemp.Rows[0][0].ToString();
            }

            return strUrl;
        }

        //2020-06-23 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
        //공통코드 MQ 추가 용 
        public DataTable GetMQDepartmentList()
        {
            DataTable dtData = new DataTable();
            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_MQ_DEPARTMENT_LIST");
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMQMemberList()
        {
            DataTable dtData = new DataTable();
            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_MQ_MEMBER_LIST");
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMQFactoryList()
        {
            DataTable dtData = new DataTable();
            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_MQ_FACTORY_LIST");
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }


        public DataTable GetMQProcessList()
        {
            DataTable dtData = new DataTable();
            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_MQ_PROCESS_LIST");
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMQLineList()
        {
            DataTable dtData = new DataTable();
            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_MQ_LINE_LIST");
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMQGoodsList()
        {
            DataTable dtData = new DataTable();
            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_MQ_GOODS_LIST");
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMQInspectList()
        {
            DataTable dtData = new DataTable();
            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_MQ_INSPECT_LIST");
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMQGoodsInspectList()
        {
            DataTable dtData = new DataTable();
            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_MQ_GOODSINSPECT_LIST");
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMQInspectData(InspectionSelectInfo selectInfo, string strLang = "K")
        {
            DataTable dtData = new DataTable();

            string procedureName = "USP_GET_MQ_INSPECT_DATA";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dbManagerMsSQL.AddInParameter(sc, "@HQ", SqlDbType.VarChar, selectInfo.HQ);
            dbManagerMsSQL.AddInParameter(sc, "@HQUNIT", SqlDbType.VarChar, selectInfo.HQUNIT);
            dbManagerMsSQL.AddInParameter(sc, "@FACT_ID", SqlDbType.VarChar, selectInfo.FactId);
            dbManagerMsSQL.AddInParameter(sc, "@PROC_ID", SqlDbType.VarChar, selectInfo.ProcId);
            dbManagerMsSQL.AddInParameter(sc, "@GODS_ID", SqlDbType.VarChar, selectInfo.GodsId);
            dbManagerMsSQL.AddInParameter(sc, "@INSP_ID", SqlDbType.VarChar, selectInfo.InspId);
            dbManagerMsSQL.AddInParameter(sc, "@LINE_ID", SqlDbType.VarChar, selectInfo.LineId);
            dbManagerMsSQL.AddInParameter(sc, "@START_DT", SqlDbType.DateTime, selectInfo.DateFrom);
            dbManagerMsSQL.AddInParameter(sc, "@END_DT", SqlDbType.DateTime, selectInfo.DateTo);
            dbManagerMsSQL.AddInParameter(sc, "@LANG", SqlDbType.Char, strLang);

            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMQOCAPMasterList()
        {
            DataTable dtData = new DataTable();

            string procedureName = "USP_GET_MQ_OCAPMASTER_LIST";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMSpecOutActionList()
        {
            DataTable dtData = new DataTable();
            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_GET_MQ_SPECOUTACTION_LIST");
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMQSpecOutList()
        {
            DataTable dtData = new DataTable();

            string procedureName = "USP_GET_MQ_SPECOUT_RESULT";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMQSpecOutFinalPointList()
        {
            DataTable dtData = new DataTable();

            string procedureName = "USP_GET_MQ_SPECOUTFINALPOINT_LIST";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMQSpecNameList()
        {
            DataTable dtData = new DataTable();

            string procedureName = "USP_GET_MQ_SPECOUTNAME_LIST";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public DataTable GetMQAbnormalList()
        {
            DataTable dtData = new DataTable();

            string procedureName = "USP_GET_MQ_ABNORMAL_RESULT";

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand(procedureName);
            dtData = this.dbManagerMsSQL.LoadDataTable(sc, "dtData");
            return dtData;
        }

        public void ClearMQSentBasic(char charCRUD)
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_CLEAR_MQ_BASIC_SENT");
            dbManagerMsSQL.AddInParameter(sc, "@CRUD", SqlDbType.Char, charCRUD);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        public void ClearMQSentAbnormalSpecOut(char charCRUD)
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_CLEAR_MQ_ABNORMALSPECOUT_SENT");
            dbManagerMsSQL.AddInParameter(sc, "@CRUD", SqlDbType.Char, charCRUD);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        public void ClearMQSentStat(char charCRUD)
        {
            StringBuilder sb = new StringBuilder();

            SqlCommand sc = this.dbManagerMsSQL.GetStoreProcedureCommand("USP_CLEAR_MQ_STAT_SENT");
            dbManagerMsSQL.AddInParameter(sc, "@CRUD", SqlDbType.Char, charCRUD);

            this.dbManagerMsSQL.ExecuteNonQuery(sc);
        }

        //2020-06-23 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
        //공통코드 MQ 추가 용 
        public void ResetMQDepartmentList(string strIndexKey)
        {
            string strQuery = string.Format(@"
UPDATE TBL_COM_CODEINFO SET IS_SENT = 'Y', CRUD = ''
WHERE GROUP_CODE = 'department' AND INDEX_KEY IN ({0})
", strIndexKey
);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }
        public void ResetMQMemberList(string strIndexKey)
        {
            string strQuery = string.Format(@"
UPDATE TBL_COM_MEMBERS SET IS_SENT = 'Y', CRUD = ''
WHERE INDEX_KEY IN ({0})
", strIndexKey
);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public void ResetMQFactoryList(string strIndexKey)
        {
            string strQuery = string.Format(@"
UPDATE TBL_COM_FACTORY SET IS_SENT = 'Y', CRUD = ''
WHERE INDEX_KEY IN ({0})
", strIndexKey
);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public void ResetMQProcessList(string strIndexKey)
        {
            string strQuery = string.Format(@"
UPDATE TBL_COM_PROCESS SET IS_SENT = 'Y', CRUD = ''
WHERE INDEX_KEY IN ({0})
", strIndexKey
);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }


        public void ResetMQLineList(string strIndexKey)
        {
            string strQuery = string.Format(@"
UPDATE TBL_COM_LINE SET IS_SENT = 'Y', CRUD = ''
WHERE INDEX_KEY IN ({0})
", strIndexKey
);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public void ResetMQGoodsList(string strIndexKey)
        {
            string strQuery = string.Format(@"
UPDATE TBL_COM_GOODS SET IS_SENT = 'Y', CRUD = ''
WHERE INDEX_KEY IN ({0})
", strIndexKey
);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public void ResetMQInspectList(string strIndexKey)
        {
            string strQuery = string.Format(@"
UPDATE TBL_SPC_INSPECT SET IS_SENT = 'Y', CRUD = ''
WHERE INDEX_KEY IN ({0})
", strIndexKey
);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public void ResetMQGoodsInspectList(string stridxKeys)
        {
            string strQuery = string.Format(@"
UPDATE TBL_SPC_GOODSINSPECT SET IS_SENT = 'Y', CRUD = ''
WHERE GOODSINSPECT_ID IN ({0})
", stridxKeys
);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public void ResetMQInspectDataList(string stridxKeys)
        {
            string strQuery = string.Format(@"
UPDATE TBL_SPC_INSPECT_DATA SET IS_SENT = 'Y', CRUD = ''
WHERE INDEX_KEY IN ({0})
", stridxKeys
);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public void ResetMQOCAPMasterList(string groupCodes, string stridxKeys)
        {
            StringBuilder sb = new StringBuilder();

            if (!string.IsNullOrEmpty(groupCodes))
            {
                sb.AppendFormat(@"
UPDATE TBL_COM_CODEGROUP SET IS_SENT = 'Y', CRUD = ''
WHERE GROUP_CODE IN ({0})
", groupCodes);
            }

            if (!string.IsNullOrEmpty(stridxKeys))
            {
                sb.AppendFormat(@"
UPDATE TBL_COM_CODEINFO SET IS_SENT = 'Y', CRUD = ''
WHERE INDEX_KEY IN ({0})
", stridxKeys);
            }

            this.dbManagerMsSQL.DirectNonQuery(sb.ToString());
        }

        public void ResetMQProcessIndexDetailDataList(string stridxKeys)
        {
            string strQuery = string.Format(@"
UPDATE TBL_SPC_PROCESSINDEX_DETAIL SET IS_SENT = 'Y', CRUD = ''
WHERE INDEX_KEY IN ({0})
", stridxKeys
);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public void ResetMQSpecOutList(string stridxKeys)
        {
            string strQuery = string.Format(@"
UPDATE TBL_SPC_SPECOUT_RESULT SET IS_SENT = 'Y', CRUD = ''
WHERE INDEX_KEY IN ({0})
", stridxKeys
);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public void ResetMQAbnormalList(string stridxKeys)
        {
            string strQuery = string.Format(@"
UPDATE TBL_SPC_ABNORMAL_RESULT SET IS_SENT = 'Y', CRUD = ''
WHERE INDEX_KEY IN ({0})
", stridxKeys
);
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        #endregion


        #region 계측기 정보 관련
        public DataTable GetDeviceList()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendFormat(@"
SELECT INDEX_KEY
    , DeviceName
    , DeviceType
    , DeviceTypeName
    , '' CUD_CHAR 
FROM TBL_COM_DEVICE
ORDER BY INDEX_KEY
");

            // 쿼리실행
            DataTable dtData = this.dbManagerMsSQL.DirectQuery(sb.ToString());
            return dtData;
        }

        public void InsertDevice(string DeviceName, string DeviceType, string DeviceTypeName)
        {
            string strQuery = $@"
IF NOT EXISTS(SELECT 'X' FROM TBL_COM_DEVICE WHERE DeviceName = '{DeviceName}')
BEGIN
    INSERT INTO TBL_COM_DEVICE
    (
        DeviceName, DeviceType, DeviceTypeName
    )
    VALUES('{DeviceName}', '{DeviceType}', '{DeviceTypeName}')
END
";
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }

        public void DeleteDevice(DataRow dr)
        {
            string strQuery = $@"
DELETE FROM TBL_COM_DEVICE
WHERE INDEX_KEY = {dr["INDEX_KEY"].ToString()}"
;
            this.dbManagerMsSQL.DirectNonQuery(strQuery);
        }
        #endregion
    }
}

