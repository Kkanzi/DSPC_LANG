using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.IO;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace LibraryGlobalization
{
    public class SolvaDB
    {
        // Properties.Settings.Default.IP, Properties.Settings.Default.User, Properties.Settings.Default.Password, , Convert.ToInt32()
        string db_info = "Data Source=121.78.112.141;Initial Catalog=DSSPC;User ID=solvatech;Password=thfqk21+-*/";
        //string db_info = "data source = " + Properties.Settings.Default.IP + "," + Properties.Settings.Default.Port + " ; initial Catalog = " + Properties.Settings.Default.Dbname + " ; user id = " + Properties.Settings.Default.User + " ;PASSWORD = " + Properties.Settings.Default.Password;
        //INISetting ini = INISetting.GetSetting();
        private SqlDataAdapter sqlData = new SqlDataAdapter();
        public SqlCommand sqlCmd = new SqlCommand();

        public SolvaDB()
        {

        }
        /// <summary>
        /// Sql Script / Stored Procedure Name
        /// </summary>
        public string CmdText
        {
            set
            {
                sqlCmd.CommandText = value;
            }
        }

        /// <summary>
        /// CommandType = CommandType....
        /// </summary>
        public CommandType cmdType
        {

            set { sqlCmd.CommandType = value; }
        }

        /// <summary>
        /// DataSet 요청
        /// </summary>
        /// <returns>DataSet</returns>
        public DataSet sqlCommandQuery()
        {
            //
            DataSet ds = new DataSet();
            try
            {
                sqlData.SelectCommand = sqlCmd;
                sqlCmd.Connection = new SqlConnection(db_info);

                sqlData.Fill(ds);

                return ds;
            }
            catch (Exception ex)
            {
                //Transaction.Rollback
                return null;
                //throw new Exception("Source : " + ex.Source + "\nMethod : " + ex.TargetSite + "\nMessage : " + ex.Message + "\n관리자에게 문의 하세요");

            }
            finally
            {
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int sqlExcuteNonQuery()
        {
            return sqlExcuteNonQuery(0);
        }

        public int sqlConnOpen(int Trns)
        {

            sqlData.SelectCommand = sqlCmd;
            sqlCmd.Connection = new SqlConnection(db_info);
            sqlCmd.Connection.Open();
            if (Trns > 0)
                sqlCmd.Transaction = sqlCmd.Connection.BeginTransaction(IsolationLevel.ReadCommitted);

            return 0;
        }

        public int sqlConnExecute()
        {
            return sqlCmd.ExecuteNonQuery();
        }

        public int sqlConnClose(int Trns)
        {
            if (Trns > 0)
                sqlCmd.Transaction.Commit();
            sqlCmd.Connection.Close();

            return 0;
        }

        public int sqlConnRollback()
        {
            sqlCmd.Transaction.Rollback();

            return 0;
        }


        public int sqlConnection()
        {
            sqlData.SelectCommand = sqlCmd;
            sqlCmd.Connection = new SqlConnection(db_info);
            sqlCmd.Connection.Open();
            return 0;
        }

        public int sqlConnection(string dbinfo)
        {
            sqlData.SelectCommand = sqlCmd;
            sqlCmd.Connection = new SqlConnection(dbinfo);
            sqlCmd.Connection.Open();
            return 0;
        }

        public void sqlClose()
        {
            sqlCmd.Connection.Close();
        }

        public void sqlBeginTrans()
        {
            sqlCmd.Transaction = sqlCmd.Connection.BeginTransaction(IsolationLevel.ReadCommitted);
        }

        public void sqlCommitTrans()
        {
            if (sqlCmd.Transaction != null)
                sqlCmd.Transaction.Commit();
        }

        public void sqlRollbackTrans()
        {
            if (sqlCmd.Transaction != null)
                sqlCmd.Transaction.Rollback();
        }

        public int sqlOpenedExcuteNonQuery()
        {
            return sqlCmd.ExecuteNonQuery();
        }
        /// <summary>
        /// Sql Excute Command
        /// Transaction: 1 begin transaction
        /// Transaction: 0 No transaction
        /// </summary>
        /// <param name="Transaction">Transaction= 1 Or 0</param>
        /// <returns>Return Effective Rows</returns>
        public int sqlExcuteNonQuery(int Transaction)
        {
            try
            {
                sqlData.SelectCommand = sqlCmd;
                sqlCmd.Connection = new SqlConnection(db_info);
                sqlCmd.Connection.Open();
                if (Transaction > 0)
                    sqlCmd.Transaction = sqlCmd.Connection.BeginTransaction(IsolationLevel.ReadCommitted);

                int rtn = sqlCmd.ExecuteNonQuery();

                if (Transaction > 0)
                    sqlCmd.Transaction.Commit();
                sqlCmd.Connection.Close();

                return rtn;
            }
            catch (Exception ex)
            {
                if (Transaction > 0)
                    sqlCmd.Transaction.Rollback();
                
                return -1;
                //throw new Exception("Source : " + ex.Source + "\nMethod : " + ex.TargetSite + "\nMessage : " + ex.Message + "\n관리자에게 문의 하세요");

            }
            finally
            {
            }
        }

        /// <summary>
        /// 직접 쿼리결과를 가져오는 함수
        /// </summary>
        /// <param name="sSelect"></param>
        /// <param name="sFrom"></param>
        /// <param name="sWhere"></param>
        /// <param name="sGroupBy"></param>
        /// <param name="sOrderBy"></param>
        /// <returns>DataSet</returns>
        public static DataSet StringQuery(string sSelect, string sFrom, string sWhere, string sGroupBy, string sOrderBy)
        {
            //
            string sQuery = "Select " + sSelect + " From " + sFrom + " Where " + sWhere + (string.IsNullOrEmpty(sGroupBy) ? "" : " Order By " + sOrderBy) + " Order By " + sOrderBy;
            return StringQuery(sQuery);
        }

        /// <summary>
        /// 직접 쿼리결과를 가져오는 함수
        /// </summary>
        /// <param name="sSelect"></param>
        /// <param name="sFrom"></param>
        /// <param name="sWhere"></param>
        /// <returns>DataSet</returns>
        public static DataSet StringQuery(string sSelect, string sFrom, string sWhere)
        {
            //
            string sQuery = "Select " + sSelect + " From " + sFrom + " Where " + sWhere;
            return StringQuery(sQuery);
        }

        /// <summary>
        /// 직접 쿼리결과를 가져오는 함수
        /// </summary>
        /// <param name="sQuery"></param>
        /// <returns></returns>
        public static DataSet StringQuery(string sQuery)
        {
            return new SolvaDB()._StringQuery(sQuery);
        }

        /// <summary>
        /// 내부사용 쿼리 명령 실행기
        /// </summary>
        /// <param name="sQuery"></param>
        /// <returns></returns>
        private DataSet _StringQuery(string sQuery)
        {
            //
            DataSet ds = new DataSet();

            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = sQuery;
            sqlCmd.Connection = new SqlConnection(db_info);
            try
            {
                sqlData.SelectCommand = sqlCmd;
                sqlCmd.Connection.Open();

                sqlData.Fill(ds);

                sqlCmd.Connection.Close();
                sqlCmd.Dispose();

                return ds;
            }
            catch (Exception ex)
            {
                //Transaction.Rollback();
                
                return null;
                //throw new Exception("Source : " + ex.Source + "\nMethod : " + ex.TargetSite + "\nMessage : " + ex.Message + "\n관리자에게 문의 하세요");

            }
            finally
            {
                //
            }
        }

        public static Boolean GetPopupDataTable(DataSet ds, out DataTable dt)
        {
            if (ds != null && ds.Tables[0].Rows.Count > 0 && ds.Tables[0].GetChanges() != null && ds.Tables[0].GetChanges().Rows.Count > 0)
            {
                dt = ds.Tables[0].GetChanges();
                return true;
            }
            dt = null;
            return false;
        }

        /// <summary>
        /// 쿼리명령어(Update/Insert/Delete)등 실행
        /// </summary>
        /// <param name="sQuery"></param>
        /// <returns>Return 1(Success) / 0(Fail)</returns>
        public static int StringNonQuery(string sQuery)
        {
            return new SolvaDB()._StringNonQuery(sQuery, 0);
        }


        /// <summary>
        /// 쿼리명령어(Update/Insert/Delete)등 실행
        /// </summary>
        /// <param name="sQuery"></param>
        /// <param name="Transaction">Transaction= 1 Or 0</param>
        /// <returns>Return 1(Success) / 0(Fail)</returns>
        public static int StringNonQuery(string sQuery, int Transaction)
        {
            return new SolvaDB()._StringNonQuery(sQuery, Transaction);
        }

        /// <summary>
        /// Transaction: 1 begin transaction
        /// Transaction: 0 No transaction
        /// </summary>
        /// </summary>
        /// <param name="sQuery"></param>
        /// <param name="Transaction"></param>
        /// <returns>Return : 1 Success   -1 Fail</returns>
        private int _StringNonQuery(string sQuery, int Transaction)
        {
            //
            DataSet ds = new DataSet();

            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = sQuery;
            sqlCmd.Connection = new SqlConnection(db_info);
            try
            {
                sqlData.SelectCommand = sqlCmd;
                sqlCmd.Connection.Open();
                if (Transaction > 0)
                    sqlCmd.Transaction = sqlCmd.Transaction = sqlCmd.Connection.BeginTransaction(IsolationLevel.ReadCommitted);

                int rtn = sqlCmd.ExecuteNonQuery();

                if (Transaction > 0)
                    sqlCmd.Transaction.Commit();
                sqlCmd.Connection.Close();
                sqlCmd.Dispose();

                return rtn;
            }
            catch (Exception ex)
            {
                if (Transaction > 0)
                    sqlCmd.Transaction.Rollback();
               
                return -1;
                //throw new Exception("Source : " + ex.Source + "\nMethod : " + ex.TargetSite + "\nMessage : " + ex.Message + "\n관리자에게 문의 하세요");

            }
            finally
            {
                //
            }
        }

        /// <summary>
        /// Store_Param(iSql, "@prc", SqlDbType.VarChar,"C");
        /// </summary>
        /// <param name="Param"></param>
        /// <param name="Db_Type"></param>
        /// <param name="values"></param>
        public void Store_Param(string Param, SqlDbType Db_Type, object values)
        {
            SqlParameter param1 = new SqlParameter(Param, Db_Type);
            param1.Value = values;
            sqlCmd.Parameters.Add(param1);
        }

        /// <summary>
        /// Store_Param(iSql, "@MSG_CD", SqlDbType.VarChar, "", ParameterDirection.Output);
        /// </summary>
        /// <param name="Param"></param>
        /// <param name="Db_Type"></param>
        /// <param name="values"></param>
        /// <param name="Param_io"></param>
        public void Store_Param(string Param, SqlDbType Db_Type, object values, ParameterDirection Param_io)
        {
            SqlParameter param1 = new SqlParameter(Param, Db_Type);
            if (Param_io == ParameterDirection.Input || Param_io == ParameterDirection.InputOutput)
                param1.Value = values;
            param1.Direction = Param_io;
            sqlCmd.Parameters.Add(param1);
        }

        /// <summary>
        /// Store_Param(iSql, "return_value", SqlDbType.Int , "", ParameterDirection.ReturnValue , 5); ---- return문
        /// Store_Param(iSql, "@MSG_TEXT", SqlDbType.VarChar, "", ParameterDirection.Output, 100);
        /// </summary>
        /// <param name="Param"></param>
        /// <param name="Db_Type"></param>
        /// <param name="values"></param>
        /// <param name="Param_io"></param>
        /// <param name="nSize"></param>
        public void Store_Param(string Param, SqlDbType Db_Type, object values, ParameterDirection Param_io, int nSize)
        {
            SqlParameter param1 = new SqlParameter(Param, Db_Type);
            if (Param_io == ParameterDirection.Input || Param_io == ParameterDirection.InputOutput)
                param1.Value = values;
            param1.Direction = Param_io;
            param1.Size = nSize;
            sqlCmd.Parameters.Add(param1);
        }

        /// <summary>
        /// sp의 OUTPUT 파라미터 값 읽기
        /// int(string) return = (int/string)Return_Param("@return");
        /// </summary>
        /// <param name="param">"@param"</param>
        /// <returns>object</returns>
        public object Return_Param(string param)
        {
            return sqlCmd.Parameters[param].Value;
        }
    }
}
