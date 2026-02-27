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
    // 공통코드 관리
    public partial class SPC001010 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 그룹코드 레포지토리
        RepositoryItemLookUpEdit reposGroupCode = new RepositoryItemLookUpEdit();

        // 생성자
        public SPC001010()
        {
            InitializeComponent();
        }

        // DB연결이 필요한 세팅은 Load에서
        private void SPC001010_Load(object sender, EventArgs e)
        {
            // 그리드 세팅
            this.initGrid();

            // 트리구조 세팅
            this.initTree();
        }

        // 그리드 세팅
        private void initGrid()
        {
            // 정보
            int idxColumnCount = 0;

            // 다국어
            this.nameField = MultiLanguageInfo.GetNameField(UserInfo.UserLang);

            #region 레포지토리 설정 
            
            // YesNo
            RepositoryItemRadioGroup reposYN = new RepositoryItemRadioGroup();
            reposYN.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("Y", "Y"),
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("N", "N")});
            reposYN.Name = "reposYN";

            // 그룹코드
            this.resetRepository();
            this.reposGroupCode.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposGroupCode_CloseUp);

            this.gridCommonCode.RepositoryItems.Add(reposYN);
            this.gridCommonCode.RepositoryItems.Add(reposGroupCode);

            #endregion

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridCommonCode, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCommonCode, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCommonCode, "GROUP_CODE", "그룹코드", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposGroupCode;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCommonCode, "GROUP_NAME", "그룹명", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCommonCode, "CODE", "코드", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCommonCode, "NAME", "코드명", true, true, false, 80, idxColumnCount++);
            
            // YesNo 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCommonCode, "USE_YN", "사용여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCommonCode, "INSERT_DT", "입력일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCommonCode, "INSERT_USERNAME", "입력자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCommonCode, "UPDATE_DT", "수정일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCommonCode, "UPDATE_USERNAME", "수정자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCommonCode, "USENCHANGED_DT", "종료일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridCommonCode, "USENCHANGED_USERNAME", "종료자", true, false, false, 80, idxColumnCount++);

            // 그리드 기본세팅
            base.InitGrid(this.gridCommonCode, "CUD_CHAR");
        }

        // 리포지토리 그룹코드 CloseUp
        void reposGroupCode_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)gridCommonCode.MainView;
            XGridUtils.lookupEditCloseUp("GROUP_CODE", "GROUP_NAME", this.gridCommonCode, gv, reposGroupCode, e);
        }

        // 그룹코드가 변경되었을 경우 리포지토리 리프레쉬
        private void resetRepository(string strGroupCode = "all")
        {
            string strQuery = "";
            if (string.IsNullOrEmpty(strGroupCode) || strGroupCode == "all")
            {
                strQuery = $"SELECT GROUP_CODE, {nameField} GROUP_NAME FROM TBL_COM_CODEGROUP ORDER BY {nameField}";
            }
            else
            {
                strQuery = $"SELECT GROUP_CODE, {nameField} GROUP_NAME FROM TBL_COM_CODEGROUP WHERE GROUP_CODE = '{strGroupCode}' ORDER BY {nameField}";
            }

            reposGroupCode.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposGroupCode.DisplayMember = "GROUP_CODE";
            reposGroupCode.ValueMember = "GROUP_CODE";
        }

        #region 툴바버튼

        // 조회
        public override void doQuery()
        {
            string strGroupCode = this.txtCodeID.Text.Trim();

            // 쿼리실행
            DataTable dtCode = Query.Instance.GetCommonCodeExt(strGroupCode);
            this.gridCommonCode.DataSource = dtCode;
            this.viewCommonCode.BestFitColumns();

            resetRepository(strGroupCode);
        }

        public override void doSave()
        {
            DataTable dtCode = this.gridCommonCode.DataSource as DataTable;
            if (dtCode != null)
            {
                bool checkValid = true;
                foreach (DataRow dr in dtCode.Rows)
                {
                    if(dr["CUD_CHAR"].ToString() == "C" || dr["CUD_CHAR"].ToString() == "U")
                    {
                        checkValid = checkValidate(dr);

                        if(!checkValid)
                        {
                            MessageBox.Show(string.Format(MultiLanguageInfo.Info.GetTranslatedWord("코드명 {0} (이)가 중복되었습니다."), $"{dr["NAME"].ToString()}"));
                            return;
                        }
                    }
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
            string strQuery = @"INSERT INTO TBL_COM_CODEINFO (
                                    CODE, GROUP_CODE, {0}, INSERT_DT, INSERT_USERID, USE_YN, IS_SENT, CRUD) 
                                VALUES (
                                    '{1}', '{2}', '{3}', getdate(), '{4}', '{5}', 'N', 'C') ";

            string strUseYn = string.IsNullOrEmpty(dr["USE_YN"].ToString()) ? "Y" : dr["USE_YN"].ToString();
            strQuery = string.Format(strQuery, 
                this.nameField, dr["CODE"].ToString(), dr["GROUP_CODE"].ToString(), dr["NAME"].ToString(), UserInfo.UserID, strUseYn);

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        // 수정
        private void doUpdate(DataRow dr)
        {
            string strQuery = $@"
DECLARE @NEWUSEYN CHAR(1)
DECLARE @CURUSEYN CHAR(1)
DECLARE @CURDATE DATETIME

SELECT @NEWUSEYN = '{dr["USE_YN"].ToString()}'

SELECT @CURUSEYN = USE_YN 
FROM TBL_COM_CODEINFO
WHERE CODE = '{dr["CODE"].ToString()}' AND GROUP_CODE = '{dr["GROUP_CODE"].ToString()}'

SELECT @CURDATE = GETDATE()

IF @NEWUSEYN = 'N' AND ISNULL(@CURUSEYN, 'N') = 'Y'
BEGIN
    UPDATE TBL_COM_CODEINFO 
    SET USENCHANGED_DT = @CURDATE
        , USENCHANGED_USERID = '{UserInfo.UserID}'
    WHERE CODE = '{dr["CODE"].ToString()}' AND GROUP_CODE = '{dr["GROUP_CODE"].ToString()}' 
END
ELSE IF @NEWUSEYN = 'Y'
BEGIN
    UPDATE TBL_COM_CODEINFO 
    SET USENCHANGED_DT = NULL
        , USENCHANGED_USERID = NULL
    WHERE CODE = '{dr["CODE"].ToString()}' AND GROUP_CODE = '{dr["GROUP_CODE"].ToString()}'
END


UPDATE TBL_COM_CODEINFO SET {this.nameField} = '{dr["NAME"].ToString()}'
    , UPDATE_DT = @CURDATE
    , UPDATE_USERID = '{UserInfo.UserID}'
    , USE_YN = '{dr["USE_YN"].ToString()}'
    , IS_SENT = 'N'
    , CRUD = CASE WHEN ISNULL(CRUD, '') = '' THEN 'U' ELSE CRUD END
WHERE CODE = '{dr["CODE"].ToString()}' AND GROUP_CODE = '{dr["GROUP_CODE"].ToString()}'
";

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public override void doDelete()
        {
            DataTable dtCode = this.gridCommonCode.DataSource as DataTable;
            if (dtCode != null)
            {
                DialogResult dResult = MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("정말로 데이터를 삭제하시겠습니까?"), this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dResult == System.Windows.Forms.DialogResult.Yes)
                {
                    foreach (DataRow dr in dtCode.Rows)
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
            string strQuery = @"DELETE FROM TBL_COM_CODEINFO WHERE CODE = '{0}' AND GROUP_CODE = '{1}' ";
            strQuery = string.Format(strQuery, dr["CODE"].ToString(), dr["GROUP_CODE"].ToString());

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private bool checkValidate(DataRow dr)
        {
            string strCodeName = dr["NAME"].ToString().Replace(" ", "");

            if (string.IsNullOrEmpty(strCodeName)) return true;

            DataTable dtCode = this.gridCommonCode.DataSource as DataTable;

            if (dtCode == null || dtCode.Rows.Count == 0) return true;

            int cnt = 0;

            string strTempValue = string.Empty;

            foreach(DataRow row in dtCode.Rows)
            {
                strTempValue = row["NAME"].ToString().Replace(" ", "");

                if(!string.IsNullOrEmpty(strTempValue) && strTempValue == strCodeName)
                {
                    cnt++;
                }
            }

            if (cnt > 1) return false;
            else return true;
        }

        // 엑셀 다운로드
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewCommonCode, this.Text);
        }

        // 엑셀 업로드
        public override void doUpload()
        {
            if ((DataTable)gridCommonCode.DataSource == null)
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

                    int rowCnt = this.viewCommonCode.RowCount;
                    if (dtFile.Columns.Count + 1 == ((GridView)gridCommonCode.MainView).Columns.Count)
                    {
                        foreach (DataRow dr in dtFile.Rows)
                        {
                            DataRow newDR = ((DataTable)gridCommonCode.DataSource).NewRow();

                            newDR["CUD_CHAR"] = "C";
                            newDR["CODE"] = dr[0];
                            newDR["GROUP_CODE"] = dr[1];
                            newDR["NAME"] = dr[3];
                            newDR["USE_YN"] = dr[4];

                            try
                            {
                                ((DataTable)gridCommonCode.DataSource).Rows.Add(newDR);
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

        // 출력
        public override void doPrint()
        {
            MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("구현되지 않았습니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region 트리뷰 관련

        // 공통코드 그룹 세팅
        private void initTree()
        {
            // 노드초기화
            this.treeCodeGroup.Nodes.Clear();

            TreeNode tnRoot = new TreeNode(MultiLanguageInfo.Info.GetTranslatedWord("전체"), 0, 0);
            tnRoot.Tag = "all";

            // 코드그룹
            string strQuery = "SELECT GROUP_CODE, {0} FROM TBL_COM_CODEGROUP ORDER BY {0} ";
            strQuery = string.Format(strQuery, this.nameField);

            DataTable dtCodeGroup = this.DbHelper.DirectQuery(strQuery);
            foreach (DataRow dr in dtCodeGroup.Rows)
            {
                TreeNode tnGroup = new TreeNode(dr[this.nameField].ToString(), 0, 0);
                tnGroup.Tag = dr["GROUP_CODE"].ToString();

                tnRoot.Nodes.Add(tnGroup);
            }

            this.treeCodeGroup.Nodes.Add(tnRoot);
            this.treeCodeGroup.ExpandAll();
        }

        // 트리 노드 클릭
        private void treeCodeGroup_AfterSelect(object sender, TreeViewEventArgs e)
        {
            // 노드 정보 출력
            this.txtCodeID.Text = e.Node.Tag.ToString();
            this.txtCodeName.Text = e.Node.Text;

            // 조회
            this.doQuery();
        }

        // 노드저장
        private void btnSave_Click(object sender, EventArgs e)
        {
            // 체크
            if (string.IsNullOrEmpty(this.txtCodeID.Text.Trim()) || string.IsNullOrEmpty(this.txtCodeName.Text.Trim()))
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("입력되지 않은 항목이 있습니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 쿼리
            string strQuery = @"IF NOT EXISTS (SELECT * FROM TBL_COM_CODEGROUP WHERE GROUP_CODE = '{1}')
	                                BEGIN
		                                INSERT INTO TBL_COM_CODEGROUP (GROUP_CODE, {0}, INSERT_DT, INSERT_USERID, IS_SENT, CRUD)
		                                VALUES ('{1}', '{2}', getdate(), '{3}', 'N', 'C' )
	                                END
                                ELSE
	                                BEGIN
                                        UPDATE TBL_COM_CODEGROUP SET {0} = '{2}', UPDATE_DT = getdate(), UPDATE_USERID = '{3}', IS_SENT = 'N', CRUD = CASE WHEN ISNULL(CRUD, '') = '' THEN 'U' ELSE CRUD END
                                        WHERE GROUP_CODE = '{1}'
	                            END ";
            strQuery = string.Format(strQuery, this.nameField, this.txtCodeID.Text, this.txtCodeName.Text.Trim(), UserInfo.UserID);

            // 실행
            this.DbHelper.DirectNonQuery(strQuery);

            // 리프레쉬
            this.initTree();
            this.resetRepository();
        }

        // 노드삭제
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 체크
            if (string.IsNullOrEmpty(this.txtCodeID.Text.Trim()))
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("코드그룹이 입력되지 않았습니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dResult = MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("그룹에 속한 데이터가 함께 삭제됩니다.") + Environment.NewLine
                                                    + MultiLanguageInfo.Info.GetTranslatedWord("정말로 데이터를 삭제하시겠습니까?"), this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dResult == System.Windows.Forms.DialogResult.Yes)
            {
                string strQuery = @"DELETE FROM TBL_COM_CODEINFO WHERE GROUP_CODE = '{0}'
                                    DELETE FROM TBL_COM_CODEGROUP WHERE GROUP_CODE = '{0}' ";
                strQuery = string.Format(strQuery, this.txtCodeID.Text.Trim());

                // 실행
                this.DbHelper.DirectNonQuery(strQuery);

                // 리프레쉬
                this.initTree();
                this.resetRepository();
            }
        }

        #endregion
    }   // end of class

}   // end of namespace
