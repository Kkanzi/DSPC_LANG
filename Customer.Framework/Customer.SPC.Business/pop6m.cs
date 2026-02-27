using Customer.Framework.Data;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraSplashScreen;
using Solva.Framework.Data;
using Solva.Framework.DB;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Customer.SPC.Business
{
    public partial class pop6m : Form
    {
        int goodsInspectId;

        //string connString = AppConfigHelper.getConnectionString("StandardSpc");
        // config파일에서 접속정보 부분 자체를 RSA방식으로 암호화된문자열로 저장
        string connString = clsCrypt.RSADecrypt(AppConfigHelper.getConnectionString("StandardSpc"));
        MsSqlHelper dbManager = null;
        public Task UpdateTask { protected set; get; }
        bool edit;
        // 생성자
        public pop6m(int id, bool edit = false)
        {
            goodsInspectId = id;
            this.edit = edit;

            InitializeComponent();

            dbManager = new MsSqlHelper(connString);
            if (edit)
            {
                
                //btnClose.Text = "저 장";
            }
            else
            {
                gridColumnCauseUse.Visible = false;
                gridColumnStepUse.Visible = false;

                this.gridView1.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.gridView1_RowCellClick);
                this.gridView1.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(this.gridView1_CustomDrawCell);
                this.gridView1.RowCellStyle += new DevExpress.XtraGrid.Views.Grid.RowCellStyleEventHandler(this.gridView1_RowCellStyle);
            }

            MultiLanguage();
        }

        
        // 폼로드
        private void popOutlierGuide_Load(object sender, EventArgs e)
        {
            string strQuery = $"USP_GET_SIXM_CODE '{goodsInspectId}','{(edit ? "" : "Y")}', {MultiLanguageInfo.GetNameFieldSuffix(UserInfo.UserLang)}";
            var dt = this.dbManager.DirectQuery(strQuery);
            if (edit == false)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    var dr = dt.Rows[i];
                    if (dr["CAUSE_USE"] as string == "N")
                    {
                        dr["CAUSE_CODE"] = null;
                        dr["CAUSE_NAME"] = null;
                        dr["CAUSE_USE"] = null;
                    }

                    if (dr["STEP_USE"] as string == "N")
                    {
                        dr["STEP_CODE"] = null;
                        dr["STEP_NAME"] = null;
                        dr["STEP_USE"] = null;
                    }

                    if (cause != null && dr["CAUSE_CODE"] as string == cause)
                    {
                        CauseItem = dr;
                        rowHandleCause = i;
                    }

                    if (step != null && dr["STEP_CODE"] as string == step)
                    {
                        StepItem = dr;
                        rowHandleStep = i;
                    }
                }

                //gridView1.InvalidateRow(rowHandleCause);
                //gridView1.InvalidateRow(rowHandleStep);
            }
            this.gridRule.DataSource = dt;

        }

        // 확인버튼
        private void btnClose_Click(object sender, EventArgs e)
        {
            // 작동안됨 소스잘못만들어진듯 250923
            //if (edit)
            //{
            //    var scm = dbManager.GetSqlQueryCommand("SELECT * FROM TBL_SPC_GOODSINSPECT_SIXM WHERE GOODSINSPECT_ID=@GOODSINSPECT_ID");
            //    scm.Parameters.AddWithValue("@GOODSINSPECT_ID", goodsInspectId);
            //    System.Data.SqlClient.SqlDataAdapter sda = new System.Data.SqlClient.SqlDataAdapter(scm);
            //    new System.Data.SqlClient.SqlCommandBuilder(sda);
            //    DataSet ds = new DataSet();
            //    sda.Fill(ds);

            //    DataTable dtSource = (DataTable)gridRule.DataSource;
            //    var dt = ds.Tables[0];


            //    Action<DataRow, string> update = (dr, type) =>
            //    {
            //        if (dr[type + "_CODE"] is DBNull == false)
            //        {
            //            var exists = dt.Select($"SIXM_CODE='{dr[type + "_CODE"]}' AND TYPE='{type}'");
            //            DataRow ndr;
            //            if (exists.Length == 0)
            //            {
            //                ndr = dt.NewRow();
            //                ndr["GOODSINSPECT_ID"] = goodsInspectId;
            //                ndr["SIXM_CODE"] = dr[type + "_CODE"];
            //                ndr["TYPE"] = type;
            //                dt.Rows.Add(ndr);
            //            }
            //            else
            //            {
            //                ndr = exists[0];
            //            }

            //            ndr["SIXM_USE"] = dr[type + "_USE"];
            //        }
            //    };

            //    foreach (DataRow dr in dtSource.Rows)
            //    {
            //        update(dr, "CAUSE");
            //        update(dr, "STEP");
            //    }

            //    foreach (DataRow dr in dt.Rows)
            //    {
            //        if (dr.RowState == DataRowState.Added || dr.RowState == DataRowState.Modified) continue;

            //        //기존 저장된 내용이 있으나 현재 해당 코드가 삭제된 경우는 지워줌
            //        string type = dr["TYPE"] as string;
            //        var exists = dtSource.Select($"SIXM_CODE='{dr[type + "_CODE"]}' AND TYPE='{type}'");
            //        if (exists.Length == 0) dr.Delete();
            //    }

            //    int count = 0;
            //    foreach (DataRow dr in dt.Rows)
            //    {
            //        if (dr.RowState == DataRowState.Added || dr.RowState == DataRowState.Modified || dr.RowState == DataRowState.Deleted) count++;
            //    }

            //    if (count > 0)
            //    {

            //    }

            //    UpdateTask = new Task(() =>
            //    {
            //        sda.Update(dt);
            //        UpdateTask = null;
            //    });

            //    if (count < 5)
            //    {
            //        UpdateTask.RunSynchronously();
            //    }
            //}
            //else
            //{
            //    if (CauseItem == null)
            //    {
            //        MessageBox.Show("원인 항목을 선택하여 주십시오.", "확인", MessageBoxButtons.OK);
            //        return;
            //    }

            //    if (StepItem == null)
            //    {
            //        MessageBox.Show("조치 항목을 선택하여 주십시오.", "확인", MessageBoxButtons.OK);
            //        return;
            //    }
            //}
            
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        string cause;
        string step;
        public void SelectItem(string cause, string step)
        {
            this.cause = cause;
            this.step = step;
        }

        // 취소버튼
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        int rowHandleCause = -1;
        int rowHandleStep = -1;


        public DataRow CauseItem { protected set; get; }
        public DataRow StepItem { protected set; get; }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            int temp = rowHandleCause;
            int handle = e.RowHandle;

            if (e.Column==gridColumnCauseCode || e.Column == gridColumnCauseName)
            {
                var dr = gridView1.GetDataRow(handle);
                if (dr["CAUSE_CODE"] != null)
                {
                    CauseItem = dr;
                    rowHandleCause = handle;
                }   
                
            }
            if (e.Column == gridColumnStepCode || e.Column == gridColumnStepName)
            {
                var dr = gridView1.GetDataRow(handle);
                if (dr["STEP_CODE"] != null)
                {
                    StepItem = dr;
                    rowHandleStep = handle;
                }
            }

            gridView1.InvalidateRow(temp);
            gridView1.InvalidateRow(handle);

        }

        private void gridView1_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
            //Console.WriteLine(rowHandle + ":" + e.RowHandle + ":" + e.Column.ToString());
            //if (e.Column == gridColumnCauseUse)
            //{
            //    if (rowHandle == e.RowHandle)
            //    {
            //        e.Appearance.BackColor = System.Drawing.Color.Blue;
            //    }
            //    else
            //    {
            //        e.Appearance.BackColor = System.Drawing.Color.White;
            //    }
            //}
            
        }

        private void gridView1_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            //Console.WriteLine(rowHandle + ":" + e.RowHandle + ":" + e.Column.ToString());
            System.Drawing.Color background= System.Drawing.Color.White;
            
            if (rowHandleCause == e.RowHandle)
            {
                if (e.Column == gridColumnCauseCode || e.Column == gridColumnCauseName)
                {
                    background = System.Drawing.Color.Aqua;
                }
            }
            if (rowHandleStep == e.RowHandle)
            {
                if (e.Column == gridColumnStepCode || e.Column == gridColumnStepName)
                {
                    background = System.Drawing.Color.Aqua;
                }
            }

            e.Appearance.BackColor = background;
            
        }

        private void gridView1_MouseMove(object sender, MouseEventArgs e)
        {
        }

        private void MultiLanguage()
        {
            this.Text = MultiLanguageInfo.Info.GetTranslatedWord(this.Text);
            this.lblTitle.Text = MultiLanguageInfo.Info.GetTranslatedWord(this.lblTitle.Text);
            this.btnCancel.Text = MultiLanguageInfo.Info.GetTranslatedWord(this.btnCancel.Text);
            this.btnClose.Text = MultiLanguageInfo.Info.GetTranslatedWord(this.btnClose.Text);

            foreach (GridColumn col in this.gridView1.Columns)
            {
                if (string.IsNullOrEmpty(col.Caption))
                {
                    col.Caption = MultiLanguageInfo.Info.GetTranslatedWord(col.FieldName);
                }
                else
                {
                    col.Caption = MultiLanguageInfo.Info.GetTranslatedWord(col.Caption);
                }
            }
        }
    }   // end of class

}   // end of namespace
