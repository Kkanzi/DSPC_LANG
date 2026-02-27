using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;
using Customer.Framework.Data;
using DevExpress.XtraNavBar;
using Solva.Framework.Data;
using Solva.Framework.DB;

namespace Customer.Framework.Main
{
    public partial class ucMenuNavigator : UserControl
    {
        // 메뉴 클릭 이벤트
        public event MenuClickEventHandler MenuClick;

        // DB매니져
        MsSqlHelper dbManager = null;

        bool menuLoaded = false;

        // 폰트
        private static readonly System.Drawing.Font navFontGroup = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
        private static readonly System.Drawing.Font navFontItem = new System.Drawing.Font("맑은 고딕", 9F);

        // 이미지리스트 캐시 (SmallImage에 개별 이미지 넣지 말고 인덱스로 처리)
        private readonly ImageList _smallImages = new ImageList();

        // 아이콘 인덱스
        private const int ICON_GROUP = 0;
        private const int ICON_ITEM = 1;

        bool _isLoading = false;
        bool _isLoaded = false;

        public ucMenuNavigator()
        {
            InitializeComponent();

            setApprearance();

            // 이미지리스트 준비 (리소스 → 인덱스 매핑)
            _smallImages.ColorDepth = ColorDepth.Depth32Bit;
            _smallImages.ImageSize = new System.Drawing.Size(16, 16);
            _smallImages.Images.Add(global::Customer.Framework.Main.Properties.Resources.icon_l); // 0
            _smallImages.Images.Add(global::Customer.Framework.Main.Properties.Resources.icon_s); // 1
            this.navBarMenu.SmallImages = _smallImages;

            // 환경 초기화
            this.setEnvironments();
        }

        // 환경 초기화
        private void setEnvironments()
        {
            this.navBarMenu.Items.Clear();
            this.navBarMenu.Groups.Clear();
        }

        // 색상 및 폰트 설정
        private void setApprearance()
        {
            this.navBarMenu.LookAndFeel.UseDefaultLookAndFeel = false;
            this.navBarMenu.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Skin;
            this.navBarMenu.LookAndFeel.SkinName = "Office 2010 Black";

        }

        // DB 설정
        public void setDB(MsSqlHelper db)
        {
            this.dbManager = db;
        }

        // 메뉴읽기
        public void readMenu()
        {
            if (menuLoaded) return;
            menuLoaded = true;

            if (dbManager == null) throw new Exception("DB Connectiton Error");

            navBarMenu.Visible = false;

            string strQuery = @"SELECT M.MENU_ID, M.P_MENU_ID, M.SEQ, M.NAME_K, M.NAME_E, M.NAME_J, M.NAME_C,
                               M.QRY_YN, M.SAV_YN, M.DEL_YN, M.DWN_YN, M.UPL_YN, M.PRT_YN
                        FROM TBL_COM_MENU M
                        INNER JOIN TBL_COM_ROLE_MENU RM ON M.MENU_ID = RM.MENU_ID
                        INNER JOIN TBL_COM_MEMBERS MEM ON MEM.USER_ID = '{0}' AND RM.ROLE_ID = MEM.ROLE_ID
                        WHERE M.USE_YN = 'Y'
                        ORDER BY M.SEQ ";
            strQuery = string.Format(strQuery, UserInfo.UserID);

            DataTable dtMenu = dbManager.DirectQuery(strQuery);

            var init = (ISupportInitialize)navBarMenu;
            init.BeginInit();
            navBarMenu.BeginUpdate();
            SuspendLayout();
            navBarMenu.SuspendLayout();

            try
            {
                navBarMenu.Items.Clear();
                navBarMenu.Groups.Clear();

                if (dtMenu == null || dtMenu.Rows.Count == 0) return;

                var groups = new Dictionary<string, NavBarGroup>(StringComparer.OrdinalIgnoreCase);

                foreach (DataRow dr in dtMenu.Rows)
                {
                    string pId = Convert.ToString(dr["P_MENU_ID"]).Trim();
                    if (pId.Length != 0) continue;

                    string menuId = Convert.ToString(dr["MENU_ID"]);
                    string menuName = dr[MultiLanguageInfo.GetNameField(UserInfo.UserLang)].ToString();

                    var group = new NavBarGroup(menuName)
                    {
                        Name = menuId,
                        Expanded = false,
                        SmallImageIndex = ICON_GROUP
                    };

                    group.Appearance.Font = navFontGroup;
                    group.Appearance.Options.UseFont = true;

                    navBarMenu.Groups.Add(group);
                    groups[menuId] = group;
                }

                foreach (DataRow dr in dtMenu.Rows)
                {
                    string pId = Convert.ToString(dr["P_MENU_ID"]).Trim();
                    if (pId.Length == 0) continue;
                    if (!groups.TryGetValue(pId, out var parentGroup)) continue;

                    var md = new MenuData
                    {
                        MenuID = Convert.ToString(dr["MENU_ID"]),
                        Order = Convert.ToString(dr["SEQ"]),
                        PMenuID = pId,
                        MenuName = dr[MultiLanguageInfo.GetNameField(UserInfo.UserLang)].ToString(),
                        Query_Yn = Convert.ToString(dr["QRY_YN"]),
                        Save_Yn = Convert.ToString(dr["SAV_YN"]),
                        Delete_Yn = Convert.ToString(dr["DEL_YN"]),
                        Down_Yn = Convert.ToString(dr["DWN_YN"]),
                        Upload_Yn = Convert.ToString(dr["UPL_YN"]),
                        Print_Yn = Convert.ToString(dr["PRT_YN"])
                    };

                    var item = new NavBarItem(md.MenuName)
                    {
                        Name = md.MenuID,
                        Tag = md,
                        SmallImageIndex = ICON_ITEM
                    };

                    item.Appearance.Font = navFontItem;
                    item.Appearance.Options.UseFont = true;

                    navBarMenu.Items.Add(item);
                    parentGroup.ItemLinks.Add(item);
                }

                for (int i = 0; i < navBarMenu.Groups.Count; i++)
                    navBarMenu.Groups[i].Expanded = true;

                if (navBarMenu.Groups.Count > 0)
                    navBarMenu.ActiveGroup = navBarMenu.Groups[0];
            }
            finally
            {
                navBarMenu.ResumeLayout(false);
                ResumeLayout(false);
                navBarMenu.EndUpdate();
                init.EndInit();

                // 다음 UI 턴에서 표시 (첫 페인트 비용 분리)
                BeginInvoke((MethodInvoker)(() =>
                {
                    navBarMenu.Visible = true;
                }));
            }
        }



        private void navBarMenu_LinkClicked(object sender, NavBarLinkEventArgs e)
        {
            if (this.MenuClick != null && e.Link.Item.Tag != null)
            {
                MenuClick(this, (MenuData)e.Link.Item.Tag);
            }
        }

    }   // end of class

}   // end of namespace
