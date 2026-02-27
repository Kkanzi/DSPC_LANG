using System;
using System.Data;
using System.Windows.Forms;
using Customer.Framework.Data;
using Solva.Framework.Data;

namespace Customer.SPC.Setting
{
    public partial class SPC001050 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 생성자
        public SPC001050()
        {
            InitializeComponent();
        }

        private void SPC001050_Load(object sender, EventArgs e)
        {
            // 다국어
            this.nameField = MultiLanguageInfo.GetNameField(UserInfo.UserLang);

            // 타이틀
            this.lblInfo.Text = string.Format(MultiLanguageInfo.Info.GetTranslatedWord("{0} 님의 정보"), UserInfo.UserID);
            
            // 이름
            this.txtName.Text = UserInfo.UserName;
            
            // 전화
            this.txtPhone.Text = UserInfo.UserPhone;
            
            // 모바일
            this.txtMobile.Text = "trds";
            
            // 이메일
            this.txtEmail.Text = UserInfo.UserEmail;
            
            // 부서
            string strQuery = string.Format("SELECT CODE DEPARTMENT_CODE, {0} DEPARTMENT_NAME FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'department' AND USE_YN = 'Y' ORDER BY 1 ", this.nameField);
            DataTable dtDepartment = this.DbHelper.DirectQuery(strQuery);
            DataRow dr = dtDepartment.NewRow();
            dr["DEPARTMENT_CODE"] = "None";
            dr["DEPARTMENT_NAME"] = MultiLanguageInfo.Info.GetTranslatedWord("선택");
            dtDepartment.Rows.InsertAt(dr, 0);
            this.cboDepartment.DataSource = dtDepartment;
            this.cboDepartment.DisplayMember = "DEPARTMENT_NAME";
            this.cboDepartment.ValueMember = "DEPARTMENT_CODE";
            this.selectComboBox(this.cboDepartment, "DEPARTMENT_CODE", UserInfo.UserDepartment);

            //2020-06-22 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
            //협력업체(기준정보) > 기준정보(개인정보관리)(SPC001050)
            //->부서, 지역 Admin은 수정가능, User는 수정 불가
            // UserInfo.UserID = dtUser.Rows[0]["USER_ID"].ToString();
            //UserInfo.RoleID = dtUser.Rows[0]["ROLE_ID"].ToString();
            if (UserInfo.RoleID != "admin") this.cboDepartment.Enabled = false;


            // 지역
            strQuery = string.Format("SELECT CODE AREA_CODE, {0} AREA_NAME FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'area' AND USE_YN = 'Y' ORDER BY 1 ", this.nameField);
            DataTable dtArea = this.DbHelper.DirectQuery(strQuery);
            dr = dtArea.NewRow();
            dr["AREA_CODE"] = "None";
            dr["AREA_NAME"] = MultiLanguageInfo.Info.GetTranslatedWord("선택");
            dtArea.Rows.InsertAt(dr, 0);
            this.cboArea.DataSource = dtArea;
            this.cboArea.DisplayMember = "AREA_NAME";
            this.cboArea.ValueMember = "AREA_CODE";
            this.selectComboBox(this.cboArea, "AREA_CODE", UserInfo.UserArea);

            //2020-06-22 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
            //협력업체(기준정보) > 기준정보(개인정보관리)(SPC001050)
            //->부서, 지역 Admin은 수정가능, User는 수정 불가
            // UserInfo.UserID = dtUser.Rows[0]["USER_ID"].ToString();
            //UserInfo.RoleID = dtUser.Rows[0]["ROLE_ID"].ToString();
            if (UserInfo.RoleID != "admin") this.cboArea.Enabled = false;

            //2020-07-27 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
            //사용자의 권한에 따라 Favorite 메뉴를 개인정보관리 화면에서 선택하게 하고
            //시스템 가동시 자동으로 화면에 표출하게
            //TBL_COM_MEMBERS 의 FAVORITE_MENU 컬럼사용
            // Favorite Menu 
            strQuery = @"SELECT M.MENU_ID , M.{0} AS MENU_NAME
                                    FROM TBL_COM_MENU M
	                                    INNER JOIN TBL_COM_ROLE_MENU RM ON M.MENU_ID = RM.MENU_ID
	                                    INNER JOIN TBL_COM_MEMBERS MEM ON MEM.USER_ID = '{1}' AND RM.ROLE_ID = MEM.ROLE_ID
                                    WHERE M.USE_YN = 'Y' AND ISNULL(P_MENU_ID,'') <> ''
                                    ORDER BY M.SEQ ";
            strQuery = string.Format(strQuery, this.nameField, UserInfo.UserID);
            DataTable dtMenu = this.DbHelper.DirectQuery(strQuery);
            dr = dtMenu.NewRow();
            dr["MENU_ID"] = "None";
            dr["MENU_NAME"] = MultiLanguageInfo.Info.GetTranslatedWord("없음");
            dtMenu.Rows.InsertAt(dr, 0);
            this.cboFavorite.DataSource = dtMenu;
            this.cboFavorite.DisplayMember = "MENU_NAME";
            this.cboFavorite.ValueMember = "MENU_ID";
            this.selectComboBox(this.cboFavorite, "MENU_ID", UserInfo.FavoriteMenuID);
            
        }
        
        // 콤보박스 선택하기
        private void selectComboBox(ComboBox cb, string valueColumn, string value)
        {
            DataTable dtCode = cb.DataSource as DataTable;
            for(int i=0; i<dtCode.Rows.Count; i++)
            {
                string codeValue = dtCode.Rows[i][valueColumn].ToString();
                if (codeValue == value)
                {
                    cb.SelectedIndex = i;
                    break;
                }
            }
        }

        //2020-09-25 김건호 암호 한글입력 안되게 변경, 체크박스 통해 암호 확인 가능
        private void chkPw_CheckedChanged(object sender, EventArgs e)
        {
            txtVisiblePw.Text = txtPw.Text;
            if (chkPw.Checked == true)
            {
                txtVisiblePw.Visible = true;
            }
            else
            {
                txtVisiblePw.Visible = false;
            }
        }

        private void chkPwConfirm_CheckedChanged(object sender, EventArgs e)
        {
            txtVisiblePwConfirm.Text = txtPwConfirm.Text;
            if (chkPwConfirm.Checked == true)
            {
                txtVisiblePwConfirm.Visible = true;
            }
            else
            {
                txtVisiblePwConfirm.Visible = false;
            }
        }

        // 암호 변경
        private void btnChangePw_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPw.Text.Trim()) || txtPw.Text.Trim() != txtPwConfirm.Text.Trim())
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("입력한 두 암호가 같지 않습니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string encriptPW = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(this.txtPw.Text.Trim(), "SHA1");
                string strQuery = "Update TBL_COM_MEMBERS Set USER_PW = '{0}' Where USER_ID = '{1}' ";
                strQuery = string.Format(strQuery, encriptPW, UserInfo.UserID);

                if (this.DbHelper.DirectNonQuery(strQuery) > 0)
                {
                    MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("암호가 정상적으로 변경되었습니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("암호변경에 문제가 있습니다.") + Environment.NewLine + MultiLanguageInfo.Info.GetTranslatedWord("관리자에게 문의하시기 바랍니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 정보 변경
        private void btnChangeInfo_Click(object sender, EventArgs e)
        {
            string strName = "'" + txtName.Text.Trim() + "'";
            string strPhone = "'" + txtPhone.Text.Trim() + "'";
            string strMobile = "'" + txtMobile.Text.Trim() + "'";
            string strEmail = "'" + txtEmail.Text.Trim() + "'";
            string strDepartment = this.cboDepartment.SelectedValue.ToString();
            if (strDepartment == "None") strDepartment = "Null";
            else strDepartment = "'" + strDepartment + "'";

            string strArea = this.cboArea.SelectedValue.ToString();
            if (strArea == "None") strArea = "Null";
            else strArea = "'" + strArea + "'";

            string strFavoriteMenu = this.cboFavorite.SelectedValue.ToString();
            if (strFavoriteMenu == "None") strFavoriteMenu = "Null";
            else strFavoriteMenu = "'" + strFavoriteMenu + "'";

            //2020-07-27 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
            //사용자의 권한에 따라 Favorite 메뉴를 개인정보관리 화면에서 선택하게 하고
            //시스템 가동시 자동으로 화면에 표출하게
            //TBL_COM_MEMBERS 의 FAVORITE_MENU 컬럼사용
            string strQuery = @"Update TBL_COM_MEMBERS Set USER_NAME = {0}, USER_PHONE = {1}, USER_MOBILE = {2}, USER_EMAIL = {3},
                                USER_DEPARTMENT = {4}, USER_AREA = {5} , FAVORITE_MENU = {6} Where USER_ID = '{7}' ";
            strQuery = string.Format(strQuery, strName, strPhone, strMobile, strEmail, strDepartment, strArea, strFavoriteMenu, UserInfo.UserID);
            if (this.DbHelper.DirectNonQuery(strQuery) > 0)
            {
                UserInfo.UserName = txtName.Text.Trim();
                UserInfo.UserPhone = txtPhone.Text.Trim();
                UserInfo.UserMobile = txtMobile.Text.Trim();
                UserInfo.UserEmail = txtEmail.Text.Trim();
                UserInfo.UserDepartment = this.cboDepartment.SelectedValue.ToString();
                UserInfo.UserArea = this.cboArea.SelectedValue.ToString();
                UserInfo.FavoriteMenuID = this.cboFavorite.SelectedValue.ToString();

                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("정보가 정상적으로 변경되었습니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("정보변경에 문제가 있습니다.") + Environment.NewLine + MultiLanguageInfo.Info.GetTranslatedWord("관리자에게 문의하시기 바랍니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }   // end of class

}   // end of namespace
