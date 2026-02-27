using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Solva.Framework.DB;
using System.Data;

namespace Customer.Framework.Data
{
    public class CodeUtils
    {
        // DBHelper
        MsSqlHelper DbHelper = null;

        private string nameField = "NAME_K";

        public CodeUtils(MsSqlHelper Db)
        {
            DbHelper = Db;
        }

        // 코드값에 해당하는 코드 얻기
        public string getCodeValue(string strCodeGroup, string strText)
        {
            string strCode = string.Empty;

            string strQuery = string.Format("SELECT CODE FROM TBL_COM_CODEINFO WHERE GROUP_CODE = '{0}' AND {1} = '{2}' ", strCodeGroup, this.nameField, strText);
            DataTable dtTemp = DbHelper.DirectQuery(strQuery);

            if (dtTemp.Rows.Count > 0)
            {
                strCode = dtTemp.Rows[0][0].ToString();
            }

            return strCode;
        }

        // 코드에 해당하는 코드값 얻기
        public string getCodeText(string strCodeGroup, string strCode)
        {
            string strText = string.Empty;

            string strQuery = string.Format("SELECT {0} FROM TBL_COM_CODEINFO WHERE GROUP_CODE = '{1}' AND CODE = '{2}' ", this.nameField, strCodeGroup, strCode);
            DataTable dtTemp = DbHelper.DirectQuery(strQuery);

            if (dtTemp.Rows.Count > 0)
            {
                strText = dtTemp.Rows[0][0].ToString();
            }

            return strText;
        }

        // 코드그룹에 해당하는 코드테이블 얻기
        public DataTable getCodeTable(string strCodeGroup)
        {
            string strQuery = string.Format("SELECT CODE, {0} DISPLAY FROM TBL_COM_CODEINFO WHERE GROUP_CODE = '{1}' ", this.nameField, strCodeGroup);
            DataTable dtTemp = DbHelper.DirectQuery(strQuery);

            return dtTemp;
        }

    }   // end of class

}   // end of namespace
