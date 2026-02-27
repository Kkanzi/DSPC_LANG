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
    // 사용자 관리
    public partial class SPC001040 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // Role 레포지토리
        RepositoryItemLookUpEdit reposRole = new RepositoryItemLookUpEdit();
        RepositoryItemLookUpEdit reposDepartment = new RepositoryItemLookUpEdit();
        RepositoryItemLookUpEdit reposArea = new RepositoryItemLookUpEdit();
        RepositoryItemLookUpEdit reposInspDivision;

        RepositoryItemTextEdit reposPassword = new RepositoryItemTextEdit();

        DataTable dtDataOrg = new DataTable();

        // 생성자
        public SPC001040()
        {
            InitializeComponent();
        }

        // DB연결이 필요한 세팅은 Load에서
        private void SPC001040_Load(object sender, EventArgs e)
        {
            // 그리드 세팅
            this.initGrid();

            // 쿼리
            this.doQuery();

            // 뷰세팅
            this.viewMember = (GridView)this.gridMember.MainView;
        }

        #region 그리드 세팅

        private void initGrid()
        {
            // 정보
            int idxColumnCount = 0;

            #region 레포지토리 설정

            // 다국어
            this.nameField = MultiLanguageInfo.GetNameField(UserInfo.UserLang);

            // YesNo
            RepositoryItemRadioGroup reposYN = new RepositoryItemRadioGroup();
            reposYN.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("Y", "Y"),
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("N", "N")});
            reposYN.Name = "reposYN";

            // 역할
            reposRole = new RepositoryItemLookUpEdit();
            string strQuery = string.Format("SELECT ROLE_ID, {0} ROLE_NAME FROM TBL_COM_ROLE WHERE USE_YN = 'Y' ORDER BY ROLE_NAME ", this.nameField);
            reposRole.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposRole.DisplayMember = "ROLE_ID";
            reposRole.ValueMember = "ROLE_ID";
            reposRole.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposRole_CloseUp);

            // 부서
            reposDepartment = new RepositoryItemLookUpEdit();
            strQuery = string.Format("SELECT CODE USER_DEPARTMENT, {0} DEPARTMENT_NAME FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'department' AND USE_YN = 'Y' ORDER BY 1 ", this.nameField);
            reposDepartment.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposDepartment.DisplayMember = "USER_DEPARTMENT";
            reposDepartment.ValueMember = "USER_DEPARTMENT";
            reposDepartment.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposDepartment_CloseUp);

            // 지역
            reposArea = new RepositoryItemLookUpEdit();
            strQuery = string.Format("SELECT CODE USER_AREA, {0} AREA_NAME FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'area' AND USE_YN = 'Y' ORDER BY 1 ", this.nameField);
            reposArea.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposArea.DisplayMember = "USER_AREA";
            reposArea.ValueMember = "USER_AREA";
            reposArea.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposArea_CloseUp);


            //검사자(품질, 생산)
            reposInspDivision = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT CODE INSP_DIVISION_ID, {0} INSP_DIVISION_NAME
                            FROM TBL_COM_CODEINFO
                            WHERE GROUP_CODE = 'InspDivision' AND USE_YN = 'Y'";
            strQuery = string.Format(strQuery, this.nameField);
            reposInspDivision.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposInspDivision.DisplayMember = "INSP_DIVISION_NAME";
            reposInspDivision.ValueMember = "INSP_DIVISION_ID";

            reposPassword = new RepositoryItemTextEdit();
            reposPassword.UseSystemPasswordChar = true;


            this.gridMember.RepositoryItems.Add(reposYN);
            this.gridMember.RepositoryItems.Add(reposRole);
            this.gridMember.RepositoryItems.Add(reposDepartment);
            this.gridMember.RepositoryItems.Add(reposArea);
            this.gridMember.RepositoryItems.Add(reposInspDivision);
            this.gridMember.RepositoryItems.Add(reposPassword);

            #endregion

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridMember, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "USER_ID", "사용자ID", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "USER_NAME", "사용자명", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "USER_PW", "비밀번호", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposPassword;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "ROLE_ID", "권한ID", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposRole;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "ROLE_NAME", "권한명", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "USER_PHONE", "전화", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "USER_MOBILE", "핸드폰", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "USER_EMAIL", "이메일", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "USER_DEPARTMENT", "부서코드", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposDepartment;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "DEPARTMENT_NAME", "부서명", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "USER_AREA", "지역코드", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposArea;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "AREA_NAME", "지역명", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "INSP_DIVISION_ID", "검사자", false, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposInspDivision;
            // YesNo 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "USE_YN", "사용여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "INDEX_KEY", "인덱스키", false, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "IS_SENT", "전송여부", false, true, false, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "INSERT_DT", "입력일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "INSERT_USERNAME", "입력자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "UPDATE_DT", "수정일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "UPDATE_USERNAME", "수정자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "USENCHANGED_DT", "종료일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridMember, "USENCHANGED_USERNAME", "종료자", true, false, false, 80, idxColumnCount++);

            // 그리드 기본세팅
            base.InitGrid(this.gridMember, "CUD_CHAR", true);
        }

        // 리포지토리 지역 CloseUp
        void reposArea_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)gridMember.MainView;
            XGridUtils.lookupEditCloseUp("USER_AREA", "AREA_NAME", this.gridMember, gv, reposArea, e);
        }

        // 리포지토리 부서 CloseUp
        void reposDepartment_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)gridMember.MainView;
            XGridUtils.lookupEditCloseUp("USER_DEPARTMENT", "DEPARTMENT_NAME", this.gridMember, gv, reposDepartment, e);
        }

        // 리포지토리 멤버 CloseUp
        void reposRole_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)gridMember.MainView;
            XGridUtils.lookupEditCloseUp("ROLE_ID", "ROLE_NAME", this.gridMember, gv, reposRole, e);
        }

        #endregion

        #region 툴바버튼

        // 조회
        public override void doQuery()
        {
            // 쿼리실행
            DataTable dtMember = Query.Instance.GetUserExt();
            dtDataOrg = dtMember.Copy();
            this.gridMember.DataSource = dtMember;
            ((GridView)this.gridMember.MainView).BestFitColumns();
        }

        public override void doSave()
        {
            DataTable dtMember = this.gridMember.DataSource as DataTable;
            if (dtMember != null)
            {
                foreach (DataRow dr in dtMember.Rows)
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
            string strQuery = @"INSERT INTO TBL_COM_MEMBERS (
                                    USER_ID, ROLE_ID, USER_PW, USER_NAME, USER_PHONE, 
                                    USER_MOBILE, USER_EMAIL, USER_DEPARTMENT, USER_AUTHORITY, USER_AREA,
                                    INSERT_DT, INSERT_USERID, USE_YN, INSP_DIVISION, IS_SENT, CRUD) 
                                VALUES (
                                    '{0}', '{1}', '{2}', '{3}', '{4}', 
                                    '{5}', '{6}', '{7}', '{8}', '{9}', 
                                    getdate(), '{10}', '{11}', '{12}', 'N', 'C' ) ";

            string strUseYn = string.IsNullOrEmpty(dr["USE_YN"].ToString()) ? "Y" : dr["USE_YN"].ToString();
            string encriptPW = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(dr["USER_PW"].ToString(), "SHA1");

            strQuery = string.Format(strQuery,
                dr["USER_ID"].ToString(), dr["ROLE_ID"].ToString(), encriptPW, dr["USER_NAME"].ToString(), dr["USER_PHONE"].ToString(),
                dr["USER_MOBILE"].ToString(), dr["USER_EMAIL"].ToString(), dr["USER_DEPARTMENT"].ToString(), "", dr["USER_AREA"].ToString(),
                UserInfo.UserID, strUseYn, dr["INSP_DIVISION_ID"].ToString());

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
            string encriptPW = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(dr["USER_PW"].ToString(), "SHA1");

            DataRow[] drs = null;

            if(dtDataOrg != null && dtDataOrg.Rows.Count > 0)
            {
                drs = dtDataOrg.Select($@"USER_ID = '{dr["USER_ID"].ToString()}'");
                if(drs != null && drs.Length > 0)
                {
                    if(drs[0]["USER_PW"].ToString().Equals(dr["USER_PW"].ToString()))
                    {
                        encriptPW = drs[0]["USER_PW"].ToString();
                    }
                }
            }

            string strQuery = $@"
DECLARE @NEWUSEYN CHAR(1)
DECLARE @CURUSEYN CHAR(1)
DECLARE @CURDATE DATETIME

SELECT @NEWUSEYN = '{dr["USE_YN"].ToString()}'

SELECT @CURUSEYN = USE_YN 
FROM TBL_COM_MEMBERS
WHERE USER_ID = '{dr["USER_ID"].ToString()}'

SELECT @CURDATE = GETDATE()

IF @NEWUSEYN = 'N' AND ISNULL(@CURUSEYN, 'N') = 'Y'
BEGIN
    UPDATE TBL_COM_MEMBERS 
    SET USENCHANGED_DT = @CURDATE
        , USENCHANGED_USERID = '{UserInfo.UserID}'
    WHERE USER_ID = '{dr["USER_ID"].ToString()}' 
END
ELSE IF @NEWUSEYN = 'Y'
BEGIN
    UPDATE TBL_COM_MEMBERS 
    SET USENCHANGED_DT = NULL
        , USENCHANGED_USERID = NULL
    WHERE USER_ID = '{dr["USER_ID"].ToString()}' 
END

UPDATE TBL_COM_MEMBERS
  SET ROLE_ID = '{dr["ROLE_ID"].ToString()}'
    , USER_NAME = '{dr["USER_NAME"].ToString()}'
    , USER_PHONE = '{dr["USER_PHONE"].ToString()}'
    , USER_MOBILE = '{dr["USER_MOBILE"].ToString()}'
    , USER_EMAIL = '{dr["USER_EMAIL"].ToString()}'
    , USER_DEPARTMENT = '{dr["USER_DEPARTMENT"].ToString()}'
    , USER_AUTHORITY = ''
    , USER_AREA = '{dr["USER_AREA"].ToString()}'
    , UPDATE_DT = @CURDATE
    , UPDATE_USERID = '{UserInfo.UserID}'
    , USE_YN = '{dr["USE_YN"].ToString()}'
    , INSP_DIVISION = '{dr["INSP_DIVISION_ID"].ToString()}'
    , IS_SENT = 'N'
    , USER_PW = '{encriptPW}'
    , CRUD = CASE WHEN ISNULL(CRUD, '') = '' THEN 'U' ELSE CRUD END
WHERE USER_ID = '{dr["USER_ID"].ToString()}' 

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
            DataTable dtMember = this.gridMember.DataSource as DataTable;
            if (dtMember != null)
            {
                DialogResult dResult = MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("정말로 데이터를 삭제하시겠습니까?"), this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dResult == System.Windows.Forms.DialogResult.Yes)
                {
                    foreach (DataRow dr in dtMember.Rows)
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
            string strQuery = @"DELETE FROM TBL_COM_MEMBERS WHERE USER_ID = '{0}' ";
            strQuery = string.Format(strQuery, dr["USER_ID"].ToString());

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
            ExcelUtils.GridToExcel(this.viewMember, this.Text);
        }

        // 엑셀 업로드
        public override void doUpload()
        {
            if ((DataTable)gridMember.DataSource == null)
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

                    GridView gv = (GridView)gridMember.MainView;

                    foreach (DataRow dr in dtFile.Rows)
                    {
                        if (string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("사용자ID")].ToString()))
                        {
                            continue;
                        }

                        DataRow newDR;

                        try
                        {
                            DataRow[] drs = ((DataTable)gridMember.DataSource).Select($@"USER_ID = '{dr[MultiLanguageInfo.Info.GetTranslatedWord("사용자ID")].ToString()}'");
                            if (drs.Length > 0)
                            {
                                newDR = drs[0];
                                newDR["CUD_CHAR"] = "U";
                                newDR["ROLE_ID"] = string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("권한ID")].ToString()) ? "user" : dr[MultiLanguageInfo.Info.GetTranslatedWord("권한ID")].ToString();
                                newDR["USER_NAME"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("사용자명")];
                                newDR["USER_PHONE"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("전화")];
                                newDR["USER_MOBILE"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("핸드폰")];
                                newDR["USER_EMAIL"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("이메일")];
                                newDR["USE_YN"] = string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")].ToString()) ? "Y" : dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")].ToString();
                            }
                            else
                            {
                                newDR = ((DataTable)gridMember.DataSource).NewRow();
                                newDR["CUD_CHAR"] = "C";
                                newDR["USER_ID"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("사용자ID")];
                                newDR["ROLE_ID"] = string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("권한ID")].ToString()) ? "user" : dr[MultiLanguageInfo.Info.GetTranslatedWord("권한ID")].ToString();
                                newDR["USER_PW"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("비밀번호")];
                                newDR["USER_NAME"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("사용자명")];
                                newDR["USER_PHONE"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("전화")];
                                newDR["USER_MOBILE"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("핸드폰")];
                                newDR["USER_EMAIL"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("이메일")];
                                newDR["USE_YN"] = string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")].ToString()) ? "Y" : dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")].ToString();

                                ((DataTable)gridMember.DataSource).Rows.Add(newDR);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // 출력
        public override void doPrint()
        {
            // 구현범위 제외
        }

        #endregion

    }   // end of class

}   // end of namespace
