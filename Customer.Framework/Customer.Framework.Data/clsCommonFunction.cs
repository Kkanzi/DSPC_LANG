using Solva.Framework.DB;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Customer.Framework.Data
{
    public static class clsCommonFunction
    {
        public static string GetConnectionString(string strConnectionString)
        {
            //string connString = AppConfigHelper.getConnectionString("StandardSpc");
            //string connString = clsCrypt.RSADecrypt(tmpString);
            // config파일에서 접속정보 부분 자체를 RSA방식으로 암호화된문자열로 저장
            string strEncryptConnString = AppConfigHelper.getConnectionString("StandardSpc");
            string connString = clsCrypt.RSADecrypt(strEncryptConnString);

            return connString;
        }

        public static string GetWhereInString(DataTable dtData, string fieldName, bool isString = true)
        {
            string result = string.Empty;

            for (int i = 0; i < dtData.Rows.Count; i++)
            {
                if (isString)
                {
                    result += "'" + dtData.Rows[i][fieldName].ToString() + "'";
                }
                else
                {
                    result += dtData.Rows[i][fieldName].ToString();
                }

                if (i < (dtData.Rows.Count - 1))
                {
                    result += ", ";
                }
            }

            return result;
        }

        public static DataTable GetDeleteTableForMQ(DataTable dtData, string strIndexKeyDBColName, string strIndexKeyMQColName, string strCrud)
        {
            DataTable resultDtData = new DataTable();

            try
            {
                resultDtData = dtData.DefaultView.ToTable(true, strIndexKeyDBColName);

                resultDtData.Columns[strIndexKeyDBColName].ColumnName = strIndexKeyMQColName;

                resultDtData.Columns.Add("crud");

                foreach (DataRow dr in resultDtData.Rows)
                {
                    dr["crud"] = strCrud;
                }

                resultDtData.AcceptChanges();
            }
            catch (Exception ex)
            {
                return null;
            }
            return resultDtData;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="form"></param>
        public static void SetBackGroundImgByCompany(Form form)
        {
            string formName = form.Name;
            DataTable compInfo = Query.Instance.GetCompanyId();

            if (compInfo != null && compInfo.Rows.Count > 0)
            {
                string companyId = compInfo.Rows[0]["INFORMATION"].ToString();

                // 2021-02-24 대경기업일 경우 배경화면 변경.
                if (companyId.Equals(CommonConst.SPC_DKC_COMPANYID))
                {
                    switch (formName)
                    {
                        case CommonConst.FRM_LOGIN:
                            form.BackgroundImage = Properties.Resources.W400_bg02_10005162;
                            break;
                        case CommonConst.FRM_MAIN:
                            form.BackgroundImage = Properties.Resources.main_10005162;
                            break;
                    }
                }
            }
        }

        public static Bitmap SetBitmapImgByCompany(Form form)
        {
            Bitmap img;

            string formName = form.Name;

            if (AppConfigHelper.readAppSetting("Nation").Equals("GLOBAL"))
            {
                img = new Bitmap(global::Customer.Framework.Data.Properties.Resources.noimage_Eng);
            }
            else
            {
                img = new Bitmap(global::Customer.Framework.Data.Properties.Resources.noimage);
            }

            //DataTable compInfo = Query.Instance.GetCompanyId();

            //if (compInfo != null && compInfo.Rows.Count > 0)
            //{
            //    string companyId = compInfo.Rows[0]["INFORMATION"].ToString();

            //    // 2021-02-24 대경기업일 경우 배경화면 변경.
            //    if (companyId.Equals(CommonConst.SPC_DKC_COMPANYID))
            //    {
            //        switch (formName)
            //        {
            //            case CommonConst.INPUT_MEASURE_DATA:
            //                img = new Bitmap(global::Customer.Framework.Data.Properties.Resources.noimage_10005162);
            //                break;
            //        }
            //    }
            //}
            return img;
        }

        public static Image SetImgByCompany(Form form)
        {
            string formName = form.Name;
            Image img = global::Customer.Framework.Data.Properties.Resources.main;
            //DataTable compInfo = Query.Instance.GetCompanyId();

            //if (compInfo != null && compInfo.Rows.Count > 0)
            //{
            //    string companyId = compInfo.Rows[0]["INFORMATION"].ToString();

            //    // 2021-02-24 대경기업일 경우 이미지 변경.
            //    if (companyId.Equals(CommonConst.SPC_DKC_COMPANYID))
            //    {
            //        switch (formName)
            //        {
            //            case CommonConst.FRM_MAIN:
            //                img = Properties.Resources.main_10005162;
            //                break;
            //        }
            //    }
            //}
            return img;
        }
    }
}
