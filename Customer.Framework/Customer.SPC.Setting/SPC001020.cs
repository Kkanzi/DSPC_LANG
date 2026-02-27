using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

using Customer.Framework.Data;
using Solva.Framework.Comm;
using Solva.Framework.Data;

namespace Customer.SPC.Setting
{
    // 메뉴 관리
    public partial class SPC001020 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 생성자
        public SPC001020()
        {
            InitializeComponent();
            this.initGrid();
        }

        // DB연결이 필요한 세팅은 Load에서
        private void SPC001020_Load(object sender, EventArgs e)
        {
            // 쿼리
            this.doQuery();
        }

        #region 툴바버튼

        // 조회
        public override void doQuery()
        {
            string strQuery = "SELECT '' CUD_CHAR, * FROM TBL_COM_MENU ORDER BY SEQ ";
            DataTable dtMenu = this.DbHelper.DirectQuery(strQuery);

            this.gridMenu.DataSource = dtMenu;
            this.viewMenu.BestFitColumns();
        }

        // 저장
        public override void doSave()
        {
            DataTable dtMenu = this.gridMenu.DataSource as DataTable;
            if (dtMenu != null)
            {
                foreach (DataRow dr in dtMenu.Rows)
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
            string strQuery = @"INSERT INTO TBL_COM_MENU (
                                    MENU_ID, SEQ, P_MENU_ID, {12}, QRY_YN, 
                                    SAV_YN, DEL_YN, DWN_YN, UPL_YN, PRT_YN, 
                                    INSERT_DT, INSERT_USERID, USE_YN) 
                                VALUES (
                                    '{0}', '{1}', '{2}', '{3}', '{4}', 
                                    '{5}', '{6}', '{7}', '{8}', '{9}', 
                                    getdate(), '{10}', '{11}' ) ";

            string strUseYn = string.IsNullOrEmpty(dr["USE_YN"].ToString()) ? "Y" : dr["USE_YN"].ToString();
            strQuery = string.Format(strQuery, dr["MENU_ID"].ToString(), dr["SEQ"].ToString(), dr["P_MENU_ID"].ToString(), dr[this.nameField].ToString(), dr["QRY_YN"].ToString(),
                                               dr["SAV_YN"].ToString(), dr["DEL_YN"].ToString(), dr["DWN_YN"].ToString(), dr["UPL_YN"].ToString(), dr["PRT_YN"].ToString(),
                                               UserInfo.UserID, strUseYn, this.nameField);

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch
            {
            }
        }

        // 수정
        private void doUpdate(DataRow dr)
        {
            string strQuery = @"UPDATE TBL_COM_MENU SET SEQ = '{1}', P_MENU_ID = '{2}', {12} = '{3}', QRY_YN = '{4}', SAV_YN = '{5}',
                                DEL_YN = '{6}', DWN_YN = '{7}', UPL_YN = '{8}', PRT_YN = '{9}', UPDATE_DT = getdate(),
                                UPDATE_USERID = '{10}', USE_YN = '{11}'
                                WHERE MENU_ID = '{0}' ";

            strQuery = string.Format(strQuery, dr["MENU_ID"].ToString(),
                                               dr["SEQ"].ToString(), dr["P_MENU_ID"].ToString(), dr[this.nameField].ToString(), dr["QRY_YN"].ToString(), dr["SAV_YN"].ToString(),
                                               dr["DEL_YN"].ToString(), dr["DWN_YN"].ToString(), dr["UPL_YN"].ToString(), dr["PRT_YN"].ToString(),
                                               UserInfo.UserID, dr["USE_YN"].ToString(), this.nameField);

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch
            {
            }
        }

        // 삭제
        public override void doDelete()
        {
            DataTable dtMenu = this.gridMenu.DataSource as DataTable;
            if (dtMenu != null)
            {
                DialogResult dResult = MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("정말로 데이터를 삭제하시겠습니까?"), this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dResult == System.Windows.Forms.DialogResult.Yes)
                {
                    foreach (DataRow dr in dtMenu.Rows)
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
            string strQuery = @"DELETE FROM TBL_COM_MENU WHERE MENU_ID = '{0}' ";

            strQuery = string.Format(strQuery, dr["MENU_ID"].ToString());

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch
            {
            }
        }

        // 엑셀다운로드
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewMenu, this.Text);
        }

        // 엑셀업로드
        public override void doUpload()
        {
            if ((DataTable)gridMenu.DataSource == null)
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

                    int rowCnt = viewMenu.RowCount;
                    if (dtFile.Columns.Count + 1 == ((GridView)gridMenu.MainView).Columns.Count)
                    {
                        foreach (DataRow dr in dtFile.Rows)
                        {
                            DataRow newDR = ((DataTable)gridMenu.DataSource).NewRow();

                            newDR["CUD_CHAR"] = "C";
                            newDR["MENU_ID"] = dr[0];
                            newDR["SEQ"] = dr[1];
                            newDR["P_MENU_ID"] = dr[2];
                            newDR[nameField] = dr[3];
                            newDR["QRY_YN"] = dr[4];
                            newDR["SAV_YN"] = dr[5];
                            newDR["DEL_YN"] = dr[6];
                            newDR["DWN_YN"] = dr[7];
                            newDR["UPL_YN"] = dr[8];
                            newDR["PRT_YN"] = dr[9];
                            newDR["USE_YN"] = dr[10];

                            try
                            {
                                ((DataTable)gridMenu.DataSource).Rows.Add(newDR);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.ToString());
                            }
                        }
                    }
                }
                catch
                {
                    MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("파일이 열려있습니다.") + Environment.NewLine + MultiLanguageInfo.Info.GetTranslatedWord("닫고 다시 시도해주세요."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // 프린트
        public override void doPrint()
        {
            MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("구현되지 않았습니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        private void initGrid()
        {
            // 정보
            int idxColumnCount = 0;

            // 다국어
            this.nameField = MultiLanguageInfo.GetNameField(UserInfo.UserLang);

            // 리포지토리 설정
            RepositoryItemRadioGroup reposYN = new RepositoryItemRadioGroup();
            reposYN.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("Y", "Y"),
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("N", "N")});
            reposYN.Name = "reposYN";
            this.gridMenu.RepositoryItems.Add(reposYN);

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridMenu, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMenu, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMenu, "MENU_ID", "메뉴ID", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMenu, "SEQ", "메뉴순서", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMenu, "P_MENU_ID", "상위메뉴", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMenu, this.nameField, "메뉴명", true, true, false, 150, idxColumnCount++);

            // YesNo 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMenu, "QRY_YN", "조회여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMenu, "SAV_YN", "저장여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMenu, "DEL_YN", "삭제여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMenu, "DWN_YN", "다운여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMenu, "UPL_YN", "업로드여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMenu, "PRT_YN", "프린트여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMenu, "USE_YN", "사용여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            // 그리드 기본세팅
            base.InitGrid(this.gridMenu, "CUD_CHAR");
        }

    }   // end of class

}   // end of namespace
