using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Solva.Framework.DB;

using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.BandedGrid;

namespace Customer.Framework.Data
{
    public partial class popUserSelect : BaseFormPop
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 데이터베이스 Helper
        private MsSqlHelper dbHelper = null;
        public MsSqlHelper DbHelper
        {
            get { return dbHelper; }
            set { dbHelper = value; }
        }
        public dynamic SelectData { get; set; }

        public string strRoleID = "";


        public popUserSelect()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            Search();
        }

        private void Search()
        {

            string strQuery = @"SELECT USER_ID, USER_NAME
                                FROM TBL_COM_MEMBERS
                                WHERE USE_YN = 'Y' ";
            strQuery = string.Format(strQuery, this.nameField);
            if (strRoleID != "") strQuery += string.Format(" AND ROLE_ID = '{0}' ", strRoleID);


            DataTable dtGoods = this.dbHelper.DirectQuery(strQuery);
            gdUser.DataSource = dtGoods;
        }

        private void gdGoods_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                SendData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SendData()
        {

            SelectData = GetGridSelectSingleRow(gvUser);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        public static DataRow GetGridSelectSingleRow(GridView grid)
        {
            int[] rows = grid.GetSelectedRows();
            DataRow dr = null;

            if (rows.Length > 0)
            {
                dr = grid.GetDataRow(rows[0]);
            }

            return dr;
        }

        private void popGoodSelect_Load(object sender, EventArgs e)
        {
            Search();
        }

        private void gdUser_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                SendData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}