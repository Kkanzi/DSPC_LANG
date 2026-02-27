using System.Windows.Forms;
using Customer.Framework.Data;
using Customer.SPC.Business;
using Customer.SPC.Setting;
using DevExpress.XtraSplashScreen;
using Solva.Framework.Data;
using Solva.Framework.DB;
using System.Diagnostics;
using System;
using System.Threading.Tasks;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Globalization;
using Solva.Framework.Comm;

namespace Customer.Framework.Main
{
    public partial class frmMain : Form, IMainForm
    {
        // DB Helper
        MsSqlHelper dbManager = null;

        DataTable dtMenuAuthority = null;

        bool _menuLoadRequested = false;

        public frmMain(MsSqlHelper dbMan)
        {
            InitializeComponent();

            this.Text = string.Format(" {0} [ver : {1}][{2}/{3}]", "HD DSPC C/S System", Application.ProductVersion, UserInfo.UserID, UserInfo.UserName);

            // DB연결
            this.dbManager = dbMan;

            // 설정
            this.setEnvironments();

            dtMenuAuthority = Query.Instance.GetMenuAuthority(UserInfo.RoleID);

            this.Shown += frmMain_Shown;
        }

        #region 설정

        // 환경설정
        private void setEnvironments()
        {
            // 사용자의 언어설정이 세팅되어 있음. (로그인 화면에서 지정하는 경우 지정 처리 필요)
            MultiLanguageInfo.CreateInstance(UserInfo.UserLang);

            // 메세지박스 의존성주입
            DxMsgBox.Translate = (s) => MultiLanguageInfo.Info.GetTranslatedWord(s);

            lblInform.AllowHtmlString = true;
            lblInform.Text = MultiLanguageInfo.Info.GetTranslatedWord("※ 표의 첫 줄 <backcolor=AliceBlue>(파란색)</backcolor> 은 검색어 필터링이 가능한 부분입니다.");

            // 메뉴읽기
            this.getMainMenu();

            // 툴바 초기 비활성화
            string[] toolbarOnOff = new string[6];
            toolbarOnOff[0] = "N";
            toolbarOnOff[1] = "N";
            toolbarOnOff[2] = "N";
            toolbarOnOff[3] = "N";
            toolbarOnOff[4] = "N";
            toolbarOnOff[5] = "N";
            this.ucToolBar1.setOnOff(toolbarOnOff);

            // TabMdiManager 폰트
            System.Drawing.Font tabFont = new System.Drawing.Font("맑은 고딕", 9F);
            this.tabMdiManager.AppearancePage.Header.Font = tabFont;

            // 2026-02-23 국외, 국내 설정에 따라 로그인 이미지 변경
            if (AppConfigHelper.readAppSetting("Nation").Equals("GLOBAL"))
            {
                picBackGround.Image = Properties.Resources.main_Re_Global;
            }
            else
            {
                picBackGround.Image = Properties.Resources.main_Re;
            }
        }

        // 메뉴읽기
        private void getMainMenu()
        {
            this.ucMenuNavigator1.setDB(this.dbManager);
        }

        #endregion

        // 메뉴 로드 시점 변경
        private void frmMain_Shown(object sender, EventArgs e)
        {
            if (_menuLoadRequested) return;
            _menuLoadRequested = true;

            BeginInvoke((MethodInvoker)delegate
            {
                this.ucMenuNavigator1.readMenu();
            });
        }

        #region 메뉴클릭, 툴버튼 클릭 및 액티베이트

        // 메뉴클릭 이벤트
        private void ucMenuNavigator1_MenuClick(object sender, MenuData md)
        {
            BaseForm childForm = null;
            bool findForm = false;

            foreach (Form frm in this.MdiChildren)
            {
                childForm = (BaseForm)frm;
                string strMenuID = childForm.MenuData.MenuID;

                if (md.MenuID == strMenuID)
                {
                    findForm = true;
                    break;
                }
            }

            if (findForm)
            {
                // 활성화
                childForm.Activate();
                childForm.BringToFront();
            }
            else
            {
                this.generateForm(md);
            }
        }

        // 툴버튼 클릭
        private void ucToolBar1_ToolButtonClick(object sender, ToolButtonType toolbuttonType)
        {
            IToolBar childForm = this.ActiveMdiChild as BaseForm;

            if (toolbuttonType == ToolButtonType.tbQuit)
            {
                this.doQuit();
            }
            else if (childForm != null)
            {
                switch (toolbuttonType)
                {
                    case ToolButtonType.tbQuery:
                        childForm.doQuery();
                        break;
                    case ToolButtonType.tbSave:
                        childForm.doSave();
                        break;
                    case ToolButtonType.tbDelete:
                        childForm.doDelete();
                        break;
                    case ToolButtonType.tbDownload:
                        childForm.doDownload();
                        break;
                    case ToolButtonType.tbUpload:
                        childForm.doUpload();
                        break;
                    case ToolButtonType.tbPrint:
                        childForm.doPrint();
                        break;
                }
            }
        }

        // 폼 종료
        private void doQuit()
        {
            DialogResult dr = MessageBox.Show("SPC 시스템을 종료하시겠습니까?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dr == System.Windows.Forms.DialogResult.Yes)
            {
                this.Close();
            }
        }

        // 폼 Activate
        private void frmMain_MdiChildActivate(object sender, System.EventArgs e)
        {
            BaseForm childForm = this.ActiveMdiChild as BaseForm;

            if (childForm != null)
            {
                //폼이름
                childForm.Text = childForm.MenuData.MenuName;
                //childForm.lblTitle.Text = string.Format("[ {0} ]", childForm.MenuData.MenuName);

                string[] toolbarOnOff = new string[6];
                toolbarOnOff[0] = childForm.MenuData.Query_Yn;
                toolbarOnOff[1] = childForm.MenuData.Save_Yn;
                toolbarOnOff[2] = childForm.MenuData.Delete_Yn;
                toolbarOnOff[3] = childForm.MenuData.Down_Yn;
                toolbarOnOff[4] = childForm.MenuData.Upload_Yn;
                toolbarOnOff[5] = childForm.MenuData.Print_Yn;

                if (childForm.MenuData.MenuID.Equals("SPC003010"))
                {
                    if (UserInfo.RoleID.Equals(DataInfo.FinalAdmin))
                    {
                        toolbarOnOff[1] = "Y";
                    }
                    else
                    {
                        toolbarOnOff[1] = "N";
                    }
                }

                this.ucToolBar1.setOnOff(toolbarOnOff);
            }
            else
            {
                string[] toolbarOnOff = new string[6];
                toolbarOnOff[0] = "N";
                toolbarOnOff[1] = "N";
                toolbarOnOff[2] = "N";
                toolbarOnOff[3] = "N";
                toolbarOnOff[4] = "N";
                toolbarOnOff[5] = "N";

                this.ucToolBar1.setOnOff(toolbarOnOff);
            }
        }

        #endregion

        #region 메인폼 인터페이스 기능

        // 2020-06-25  DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
        // 업데이트 여부 알림 추가
        public void setMainInfo(string message)
        {
            this.lblInform.Text = message;
        }

        // 메인폼 하단 상태바 메시지
        public void setStatus(string message)
        {
            this.toolStripStatusLabel1.Text = message;
        }

        // 메인폼 하단 프로그래스바 값설정
        public void setProgressBar(int value)
        {
            this.toolStripProgressBar1.Value = value;
        }

        // WaitForm 열기
        public void showWaitForm()
        {
            SplashScreenManager.ShowForm(this, typeof(frmWait), true, true, false);
        }

        // WaitForm 닫기
        public void closeWiatForm()
        {
            SplashScreenManager.CloseForm(false);
        }

        public void runTask(Task task)
        {
            if (task != null)
            {
                showWaitForm();
                task.Start();
                task.Wait();
                closeWiatForm();
            }
        }

        // 툴버튼 OnOff
        public void setToolButtonOnOff(ToolButtonType type, bool onOff)
        {
            this.ucToolBar1.setOnOff(type, onOff);
        }

        #endregion

        private bool getMenuEditableAuthority(string strMenuId)
        {
            try
            {
                DataRow[] drs = dtMenuAuthority.Select($@"MENU_ID = '{strMenuId}'");

                if (drs == null || drs.Length == 0) return true;

                return drs[0]["EDITABLE_YN"].ToString() == "N" ? false : true;
            }
            catch (Exception ex)
            {
                return true;
            }
        }

        // 메뉴의 폼생성하기
        private void generateForm(MenuData md)
        {
            bool editable = true;

            BaseForm childForm = null;

            switch (md.MenuID)
            {
                #region DATA
                case "InputMeasureData":   // DATA
                    childForm = new InputMeasureData(Handle);
                    break;

                case "InputMeasureData_SEAN":   // 계량형 Data 입력 (세안정기용)
                    childForm = new InputMeasureData_SEAN(Handle);
                    break;

                case "InputChoiceData":   // DATA
                    childForm = new InputChoiceData(Handle);
                    break;
                #endregion

                #region 기준정보

                case "SPC001010":  // 공통코드 관리
                    childForm = new SPC001010();
                    break;

                case "SPC001020":   // 메뉴 관리
                    childForm = new SPC001020();
                    break;

                case "SPC001030":   // 역할 관리
                    childForm = new SPC001030();
                    break;

                case "SPC001040":   // 사용자 관리
                    childForm = new SPC001040();
                    break;

                case "SPC001050":   // 개인정보 관리
                    childForm = new SPC001050();
                    break;

                case "SPC002005":   // 고객 정보
                    childForm = new SPC002005();
                    break;

                case "SPC002010":   // 공장 정보
                    childForm = new SPC002010();
                    break;

                case "SPC002011":   // 라인 정보
                    childForm = new SPC002011();
                    break;

                case "SPC002020":   // 품목군 관리
                    childForm = new SPC002020();
                    break;

                case "SPC002050":   // 품번 정보
                    childForm = new SPC002050();
                    break;

                case "SPC002060":   // 단위공정 관리
                    childForm = new SPC002060();
                    break;

                case "SPC002090":   // 항목 관리
                    childForm = new SPC002090();
                    break;

                case "SPC002100":   // 검사항목별 Spec 정보
                    childForm = new SPC002100();
                    break;

                case "RegisterDrawing":   // 도면 등록
                    childForm = new RegisterDrawing();
                    break;

                case "InfoSpecApprove":   // 검사항목별 Spec승인 요청
                    childForm = new InfoSpecApprove();
                    break;

                case "SPC008010":   // 이상원인설정
                    childForm = new SPC008010();
                    break;

                case "SPC008020":   // 이상원인설정
                    childForm = new SPC008020();
                    break;

                #endregion

                #region 관리도 조회

                case "SPC003010":   // 계량형 관리도
                    childForm = new SPC003010();
                    break;

                case "SPC003010_SEAN":   // 세안정기용
                    childForm = new SPC003010_SEAN();
                    break;

                case "SPC003015":   // 측정 데이타 조회
                    childForm = new SPC003015();
                    break;

                case "SPC003015_SEAN":   // 측정 데이타 조회 (세안정기용)
                    childForm = new SPC003015_SEAN();
                    break;

                case "SPC003020":   // 계수형 관리도
                    childForm = new SPC003020();
                    break;

                case "SPC003030":   // 관리도 일괄조회
                    // childForm = new SPC003030();
                    break;

                case "SPC003040":   // 관리형 적용현황
                    //childForm = new SPC003040();
                    break;

                case "SPC003050":   // OK/NG Trend
                    //childForm = new SPC003050();
                    break;

                #endregion

                #region 분석

                case "SPC004010":   // 상관회귀 분석
                    //childForm = new SPC004010();
                    break;

                #endregion

                #region 불량 List
                case "RegisterSpecOut":   // 메일알람 이력
                    childForm = new RegisterSpecOut();
                    break;
                case "RegisterSpecOut_SEAN":   // 불량 개선관리 (세안정기용)
                    childForm = new RegisterSpecOut_SEAN();
                    break;
                #endregion

                #region 공정능력

                case "SPC005010":   // 공정능력 현황
                    childForm = new SPC005010();
                    break;

                case "SPC005020":   // 공정능력 추이
                    childForm = new SPC005020();
                    break;

                #endregion

                #region 이상점

                case "SPC006010":   // 이상발생 현황
                    childForm = new SPC006010();
                    break;

                case "SPC006010_SEAN":   // 이상점 개선관리 (세안정기용)
                    childForm = new SPC006010_SEAN();
                    break;

                case "SPC006020":   // 항목별 이상유형
                    childForm = new SPC006020();
                    break;

                case "SPC006030":   // 이상조치 추이
                    childForm = new SPC006030();
                    break;

                case "SPC006040":   // OCAP 등록
                    childForm = new SPC006040();
                    break;

                    #endregion
            }

            if (childForm != null)
            {
                editable = getMenuEditableAuthority(md.MenuID);

                if (md.MenuID != "SPC007010") //자주검사일 때는 팝업으로
                {
                    childForm.MenuData = md;
                    childForm.DbHelper = this.dbManager;
                    childForm.MdiParent = this;
                    childForm.MainForm = this;

                    childForm.showWaitForm = new BaseForm.MyEventHandler(showWaitForm);
                    childForm.closeWiatForm = new BaseForm.MyEventHandler(closeWiatForm);

                    if (!editable)
                    {
                        childForm.clearContextMenu();
                        childForm.EditableMenu = false;
                        childForm.MenuData.Save_Yn = "N";
                    }
                    else
                    {
                        childForm.MenuData.Save_Yn = "Y";
                    }

                    childForm.Show();
                }
                else
                {
                    //SPC007010 popForm = new SPC007010();

                    //popForm.DbHelper = this.dbManager;
                    //popForm.Width = 1024;
                    //popForm.Height = 768;
                    //popForm.ShowDialog();
                    string fileString = AppConfigHelper.readAppSetting("INPUTPRG_FILE");
                    string path = System.IO.Directory.GetParent(Application.StartupPath).FullName;
                    string inputPrgpath = path + @"\" + fileString;

                    try
                    {
                        Process.Start(inputPrgpath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("자주검사입력파일을 실행할 수 없습니다.(") + inputPrgpath + ")");
                    }
                }
            }
        }

        // 폼 로드
        private void frmMain_Load(object sender, System.EventArgs e)
        {
            System.Globalization.CultureInfo culture = null;

            if (UserInfo.UserLang is eLanguage.KOR)
            {
                culture = new System.Globalization.CultureInfo("ko-KR");
            }
            else if (UserInfo.UserLang is eLanguage.ENG)
            {
                culture = new System.Globalization.CultureInfo("en-US");
            }
            else if (UserInfo.UserLang is eLanguage.CHN)
            {
                culture = new System.Globalization.CultureInfo("zh-CN");
            }

            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            // 하단에 로그인 시간 표시
            string strMessage = string.Format(MultiLanguageInfo.Info.GetTranslatedWord("{0}({1})님이 마지막에 로그인 한 시간은 {2} 입니다."), UserInfo.UserName, UserInfo.UserID, UserInfo.LoginDt);
            if (string.IsNullOrEmpty(UserInfo.LoginDt)) strMessage = string.Format(MultiLanguageInfo.Info.GetTranslatedWord("{0}({1})님은 처음 로그인 하셨습니다."), UserInfo.UserName, UserInfo.UserID);

            this.setStatus(strMessage);
            this.lblArrow.Tag = "open";

            showFavoriteMenu();
        }

        //2020-07-27 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
        //사용자의 권한에 따라 Favorite 메뉴를 개인정보관리 화면에서 선택하게 하고
        //시스템 가동시 자동으로 화면에 표출하게
        //TBL_COM_MEMBERS 의 FAVORITE_MENU 컬럼사용
        private void showFavoriteMenu()
        {
            if (!UserInfo.FavoriteMenuID.Trim().Equals(""))
            {
                foreach (Form frm in this.MdiChildren)
                {
                    if (frm.Name == UserInfo.FavoriteMenuID)
                    {
                        frm.Activate();
                        return;
                    }
                }

                foreach (DevExpress.XtraNavBar.NavBarItem oMenu in this.ucMenuNavigator1.navBarMenu.Items)
                {
                    if (oMenu.Name == UserInfo.FavoriteMenuID)
                    {
                        if (oMenu.Tag != null)
                        {
                            ucMenuNavigator1_MenuClick(this, (MenuData)oMenu.Tag);
                        }
                    }
                }
            }
        }

        private void showMonitoring()
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.Name == "SPC000000")
                {
                    frm.Activate();
                    return;
                }
            }

            MenuData md = new MenuData();

            md.Delete_Yn = "N";
            md.Down_Yn = "N";
            md.Print_Yn = "N";
            md.Query_Yn = "N";
            md.Save_Yn = "N";
            md.Upload_Yn = "N";

            md.MenuID = "SPC000000";
            md.MenuName = "Main Page";
            md.Order = "SPC000000";
            md.PMenuID = "SPC000000";

            BaseForm rForm = new SPC000000();
            rForm.MdiParent = this;
            rForm.MainForm = this;
            rForm.MenuData = md;
            rForm.Name = "SPC000000";
            rForm.Text = "Main Page";
            rForm.MinimizeBox = true;
            rForm.MaximizeBox = true;
            rForm.Show();
        }

        // 메뉴 열고닫기
        private void lblArrow_Click(object sender, System.EventArgs e)
        {
            if (this.lblArrow.Tag.ToString() == "open")
            {
                this.lblArrow.Tag = "close";
                this.lblArrow.Image = global::Customer.Framework.Main.Properties.Resources.arrow_open;
                this.pnlLeft.Width = 10;
            }
            else
            {
                this.lblArrow.Tag = "open";
                this.lblArrow.Image = global::Customer.Framework.Main.Properties.Resources.arrow_close;
                this.pnlLeft.Width = 190;
            }
        }

        // 배경이미지 관리
        private void tabMdiManager_PageAdded(object sender, DevExpress.XtraTabbedMdi.MdiTabPageEventArgs e)
        {
            this.picBackGround.Visible = false;
        }

        private void tabMdiManager_PageRemoved(object sender, DevExpress.XtraTabbedMdi.MdiTabPageEventArgs e)
        {
            if (this.tabMdiManager.Pages.Count < 1)
            {
                this.picBackGround.Visible = true;
            }
        }

        private void picLogo_Click(object sender, System.EventArgs e)
        {
            showFavoriteMenu();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                Query.Instance.UpdateLotOutHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        /// <summary>
        /// 현재 활성화되어있는 폼의 폼이름을 가져와서 StripStatusLabel에 보여준다.(유지보수용도로 추가)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tabMdiManager_SelectedPageChanged(object sender, EventArgs e)
        {
            try
            {
                string FormName = string.Empty;

                string strMessage = string.Format(MultiLanguageInfo.Info.GetTranslatedWord("{0}({1})님이 마지막에 로그인 한 시간은 {2} 입니다."), UserInfo.UserName, UserInfo.UserID, UserInfo.LoginDt);
                if (string.IsNullOrEmpty(UserInfo.LoginDt)) strMessage = string.Format(MultiLanguageInfo.Info.GetTranslatedWord("{0}({1})님은 처음 로그인 하셨습니다."), UserInfo.UserName, UserInfo.UserID);

                if (this.tabMdiManager.Pages.Count > 0)
                {
                    if (ActiveMdiChild != null)
                    {
                        Form NowForm = tabMdiManager.Pages[ActiveMdiChild].MdiChild;

                        FormName = NowForm.Name;

                        setStatus(string.Format(strMessage + "     [{0}]", FormName));
                    }
                    else
                    {
                        setStatus(strMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }   // end of class

}   // end of namespace
