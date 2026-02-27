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
    public partial class popGoodSelect : BaseFormPop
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

        public string strFactID = "";

        public string strLineID = "";

        public string strProcID = "";

        public popGoodSelect()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            Search();
        }

        private void Search()
        {

            string strQuery = @"SELECT FACT_ID, LINE_ID, PROC_ID, GODS_ID, {0} GODS_NAME
                                FROM TBL_COM_GOODS
                                WHERE GODS_ID IS NOT NULL AND {0} IS NOT NULL AND USE_YN = 'Y' ";
            strQuery = string.Format(strQuery, this.nameField);
            if (strFactID != "") strQuery += string.Format(" AND FACT_ID = '{0}' ", strFactID);
            if (strLineID != "") strQuery += string.Format(" AND LINE_ID = '{0}' ", strLineID);
            if (!strProcID.Equals("")) strQuery += string.Format(" AND PROC_ID = '{0}' ", strProcID);

            DataTable dtGoods = this.dbHelper.DirectQuery(strQuery);
            gdGoods.DataSource = dtGoods;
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
            
            SelectData = GetGridSelectSingleRow(gvGoods);
            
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

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
