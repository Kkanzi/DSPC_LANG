using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Customer.Framework.Data;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Solva.Framework.Comm;
using Solva.Framework.Data;

namespace Customer.SPC.Setting
{
    // 공장 정보
    public partial class SPC002005 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 생성자
        public SPC002005()
        {
            InitializeComponent();
        }

        // DB연결이 필요한 세팅은 Load에서
        private void SPC002005_Load(object sender, EventArgs e)
        {
            // 그리드 세팅
            this.initGrid();

            // 쿼리
            this.doQuery();
        }

        #region 그리드 세팅

        private void initGrid()
        {
            // 정보
            int idxColumnCount = 0;

            #region 레포지토리 설정

            // YesNo
            RepositoryItemRadioGroup reposYN = new RepositoryItemRadioGroup();
            reposYN.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("Y", "Y"),
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("N", "N")});
            reposYN.Name = "reposYN";

            this.gridCustomer.RepositoryItems.Add(reposYN);

            #endregion

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridCustomer, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCustomer, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCustomer, "CUSTOMER_ID", "고객ID", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCustomer, "NAME_K", "고객명_한국어", true, true, false, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCustomer, "NAME_E", "고객명_영어", true, true, false, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCustomer, "NAME_C", "고객명_중국어", true, true, false, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCustomer, "INFORMATION", "협력사코드", true, true, false, 300, idxColumnCount++);//이곳에 MQ에서 사용하는 vender code가 저장된다.
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCustomer, "ISDOOSAN_ITEM", "HD항목", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            // YesNo 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCustomer, "USE_YN", "사용여부",true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCustomer, "INDEX_KEY", "인덱스키", false, true, false, 80, idxColumnCount++);

            // 그리드 기본세팅
            base.InitGrid(this.gridCustomer, "CUD_CHAR");
        }

        #endregion

        #region 툴바버튼

        // 조회
        public override void doQuery()
        {
            string strQuery = @"SELECT	'' CUD_CHAR, CUSTOMER_ID, NAME_K, NAME_E, NAME_C, INFORMATION, USE_YN, ISDOOSAN_ITEM, INDEX_KEY
                                FROM TBL_COM_CUSTOMER
                                ORDER BY CUSTOMER_ID ";

            strQuery = string.Format(strQuery);

            // 쿼리실행
            DataTable dtCustomer = this.DbHelper.DirectQuery(strQuery);
            this.gridCustomer.DataSource = dtCustomer;
            ((GridView)this.gridCustomer.MainView).BestFitColumns();
        }

        // 저장
        public override void doSave()
        {
            DataTable dtCustomer = this.gridCustomer.DataSource as DataTable;
            if (dtCustomer != null)
            {
                foreach (DataRow dr in dtCustomer.Rows)
                {
                    switch (dr["CUD_CHAR"].ToString())
                    {
                        case "C":
                            this.doInsert(dr);
                            break;
                        case "U":
                            this.doUpdate(dr);
                            break;
                    }
                }

                // 변경내용 조회
                this.doQuery();
            }
        }

        // 입력
        private void doInsert(DataRow dr)
        {
            // 키값이 빈공간이면 처리하지 않는다.
            if (string.IsNullOrEmpty(dr["CUSTOMER_ID"].ToString().Trim())) return;

            string strQuery = @"INSERT INTO TBL_COM_CUSTOMER (
                                    CUSTOMER_ID, NAME_K, NAME_E, NAME_C, INFORMATION, 
                                    INSERT_DT, INSERT_USERID, USE_YN, ISDOOSAN_ITEM, IS_SENT, CRUD) 
                                VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', getdate(), '{5}', '{6}', '{7}', 'N', 'C') ";

            string strUseYn = string.IsNullOrEmpty(dr["USE_YN"].ToString()) ? "Y" : dr["USE_YN"].ToString();

            strQuery = string.Format(strQuery, dr["CUSTOMER_ID"].ToString(), dr["NAME_K"].ToString(), dr["NAME_E"].ToString(), dr["NAME_C"].ToString(), dr["INFORMATION"].ToString(),
                                        UserInfo.UserID, strUseYn, dr["ISDOOSAN_ITEM"].ToString());

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        // 수정
        private void doUpdate(DataRow dr)
        {

            string strQuery = @"
UPDATE TBL_COM_CUSTOMER SET 
    NAME_K = '{0}'
    , NAME_E = '{1}'
    , NAME_C = '{2}'
    , INFORMATION = '{3}'
    , UPDATE_DT = getdate()
    , UPDATE_USERID = '{4}'
    , USE_YN = '{5}'
    , ISDOOSAN_ITEM = '{7}'
    , IS_SENT = 'N'
    , CRUD = 'U'
WHERE CUSTOMER_ID = '{6}' 
";

            strQuery = string.Format(strQuery, dr["NAME_K"].ToString(), dr["NAME_E"].ToString(), dr["NAME_C"].ToString(),
                                               dr["INFORMATION"].ToString(), UserInfo.UserID, dr["USE_YN"].ToString(), dr["CUSTOMER_ID"].ToString(), dr["ISDOOSAN_ITEM"].ToString());

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        // 삭제
        public override void doDelete()
        {
            DataTable dtCustomer = this.gridCustomer.DataSource as DataTable;
            if (dtCustomer != null)
            {
                DialogResult dResult = MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("정말로 데이터를 삭제하시겠습니까?"), this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dResult == System.Windows.Forms.DialogResult.Yes)
                {
                    foreach (DataRow dr in dtCustomer.Rows)
                    {
                        switch (dr["CUD_CHAR"].ToString())
                        {
                            case "D":
                                this.doDelete(dr);
                                break;
                        }
                    }

                    // 변경내용 조회
                    this.doQuery();
                }
            }
        }

        // 삭제
        private void doDelete(DataRow dr)
        {
            string strQuery = @"DELETE FROM TBL_COM_CUSTOMER WHERE CUSTOMER_ID = '{0}' ";

            strQuery = string.Format(strQuery, dr["CUSTOMER_ID"].ToString());

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch
            {
            }
        }

        // 엑셀 다운로드
        public override void doDownload()
        { 
            ExcelUtils.GridToExcel(this.viewCustomer, this.Text);
        }

        // 엑셀업로드
        public override void doUpload()
        {
            if ((DataTable)gridCustomer.DataSource == null)
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("먼저 조회를 한 후에 업로드를 해야합니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<string> xlsFile = ExcelUtils.OpenExcelFileDialogWin();

            if (xlsFile.Count > 0)
            {
                try
                {
                    DataTable dtFile = ExcelUtils.ExceltoTable(xlsFile);
                    if (dtFile.Rows.Count < 1) return;

                    foreach (DataRow dr in dtFile.Rows)
                    {
                        if (string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("고객ID")].ToString()))
                        {
                            continue;
                        }

                        DataRow newDR;

                        try
                        {
                            DataRow[] drs = ((DataTable)gridCustomer.DataSource).Select($@"CUSTOMER_ID = '{dr[MultiLanguageInfo.Info.GetTranslatedWord("고객ID")].ToString()}'");
                            if (drs.Length > 0)
                            {
                                newDR = drs[0];
                                newDR["CUD_CHAR"] = "U";
                                newDR["NAME_K"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("고객명_한국어")].ToString();
                                newDR["NAME_E"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("고객명_영어")].ToString();
                                newDR["NAME_C"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("고객명_중국어")].ToString();
                                newDR["INFORMATION"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("협력사코드")].ToString();
                                newDR["ISDOOSAN_ITEM"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("HD항목")].ToString();
                                newDR["USE_YN"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")].ToString();
                            }
                            else
                            {
                                newDR = ((DataTable)gridCustomer.DataSource).NewRow();

                                newDR["CUD_CHAR"] = "C";
                                newDR["CUSTOMER_ID"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("고객ID")].ToString();
                                newDR["NAME_K"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("고객명_한국어")].ToString();
                                newDR["NAME_E"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("고객명_영어")].ToString();
                                newDR["NAME_C"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("고객명_중국어")].ToString();
                                newDR["INFORMATION"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("협력사코드")].ToString();
                                newDR["ISDOOSAN_ITEM"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("HD항목")].ToString();
                                newDR["USE_YN"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")].ToString();

                                ((DataTable)gridCustomer.DataSource).Rows.Add(newDR);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                    }
                }
                catch
                {
                    MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("파일이 열려있습니다.\r\n닫고 다시 시도해주세요."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        #endregion

    }   // end of class

}   // end of namespace
