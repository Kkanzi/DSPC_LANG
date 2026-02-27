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
    // 역할관리
    public partial class SPC001030 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 생성자
        public SPC001030()
        {
            InitializeComponent();
        }

        // DB연결이 필요한 세팅은 Load에서
        private void SPC001030_Load(object sender, EventArgs e)
        {
            // 조회
            this.initGrid();
            this.initTree();

            // 이벤트 연결
            this.viewRoleMenu = this.gridRoleMenu.MainView as GridView;
            viewRoleMenu.RowCellStyle += new RowCellStyleEventHandler(viewRoleMenu_RowCellStyle);
        }

        // RowCellStyle
        void viewRoleMenu_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            //검색필터 로우 생상
            if (e.RowHandle == DevExpress.XtraGrid.GridControl.AutoFilterRowHandle)
            {
                e.Appearance.BackColor = System.Drawing.Color.AliceBlue;
                return;
            }

            switch (this.viewRoleMenu.GetRowCellValue(e.RowHandle, "USE_YN").ToString())
            {
                case "Y":
                        e.Appearance.BackColor = System.Drawing.Color.White;
                        break;
                case "N":
                        e.Appearance.BackColor = System.Drawing.Color.LavenderBlush;
                        break;
            }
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

            // 추가
            this.gridRoleMenu.RepositoryItems.Add(reposYN);
            
            #endregion

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridRoleMenu, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridRoleMenu, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridRoleMenu, "ROLE_NAME", "권한명", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridRoleMenu, "MENU_ID", "메뉴ID", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridRoleMenu, "MENU_NAME", "메뉴명", true, false, false, 150, idxColumnCount++);

            // YesNo 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridRoleMenu, "USE_YN", "사용여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridRoleMenu, "EDITABLE_YN", "편집가능", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            // 그리드 기본세팅
            base.InitGrid(this.gridRoleMenu, "CUD_CHAR");
        }

        // 아무것도 안하도록 Override (ContextMenu 안생기도록)
        public override void xGrid_Enter(object sender, EventArgs e)
        {
        }

        #region 툴바버튼

        public override void doQuery()
        {
            string strRoleName = this.txtRoleName.Text.Trim();
            string strRoleID = this.txtRoleID.Text.Trim();

            if (!string.IsNullOrEmpty(strRoleID))
            {
                // 쿼리
                string strQuery = @"SELECT 'U' CUD_CHAR, '{1}' ROLE_NAME, M.MENU_ID, M.{2} MENU_NAME, 
	                                   CASE WHEN RM.MENU_ID IS NULL THEN 'N' ELSE 'Y' END USE_YN, RM.EDITABLE_YN
                                FROM TBL_COM_MENU M
	                                LEFT JOIN TBL_COM_ROLE_MENU RM ON M.MENU_ID = RM.MENU_ID AND RM.ROLE_ID = '{0}' 
                                ORDER BY M.MENU_ID ";
                strQuery = string.Format(strQuery, strRoleID, strRoleName, this.nameField);

                // 실행
                DataTable dtRoleMenu = this.DbHelper.DirectQuery(strQuery);
                this.gridRoleMenu.DataSource = dtRoleMenu;
                this.viewRoleMenu.BestFitColumns();
            }
        }

        public override void doSave()
        {
            DataTable dtRoleMenu = this.gridRoleMenu.DataSource as DataTable;
            if (dtRoleMenu != null)
            {
                string strQuery = string.Empty;
                string strRoleID = this.txtRoleID.Text.Trim();

                foreach (DataRow dr in dtRoleMenu.Rows)
                {
                    // 쿼리
                    if (dr["USE_YN"].ToString() == "Y")
                    {
                        strQuery = $@"
IF NOT EXISTS (SELECT 'X' FROM TBL_COM_ROLE_MENU WHERE ROLE_ID = '{strRoleID}' AND MENU_ID = '{dr["MENU_ID"].ToString()}' )
BEGIN
    INSERT INTO TBL_COM_ROLE_MENU (ROLE_ID, MENU_ID, INSERT_DT, INSERT_USERID, EDITABLE_YN)
    VALUES ('{strRoleID}', '{dr["MENU_ID"].ToString()}', getdate(), '{UserInfo.UserID}', '{dr["EDITABLE_YN"].ToString()}' )
END
ELSE
BEGIN
    UPDATE TBL_COM_ROLE_MENU SET EDITABLE_YN = '{dr["EDITABLE_YN"].ToString()}' WHERE ROLE_ID = '{strRoleID}' AND MENU_ID = '{dr["MENU_ID"].ToString()}'
END
";
                    }
                    else
                    {
                        strQuery = $"DELETE FROM TBL_COM_ROLE_MENU WHERE ROLE_ID = '{strRoleID}' AND MENU_ID = '{dr["MENU_ID"].ToString()}'";
                    }

                    // 실행
                    this.DbHelper.DirectNonQuery(strQuery);
                }

                this.doQuery();
            }
        }

        public override void doDelete()
        {
            // 구현범위 아님
        }

        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewRoleMenu, this.Text);
        }

        public override void doUpload()
        {
            // 구현범위 아님
        }

        public override void doPrint()
        {
            // 구현범위 아님
        }

        #endregion

        #region 트리뷰 관련

        // 공통코드 그룹 세팅
        private void initTree()
        {
            // 노드초기화
            this.treeRole.Nodes.Clear();
            TreeNode tnRoot = new TreeNode(MultiLanguageInfo.Info.GetTranslatedWord("권한"), 0, 0);
            tnRoot.Tag = null;

            // 코드그룹
            string strQuery = "SELECT ROLE_ID, {0} ROLE_NAME, USE_YN FROM TBL_COM_ROLE ORDER BY ROLE_NAME ";
            strQuery = string.Format(strQuery, this.nameField);

            DataTable dtRole = this.DbHelper.DirectQuery(strQuery);
            foreach (DataRow dr in dtRole.Rows)
            {
                TreeNode tnRole;
                
                if(dr["USE_YN"].ToString() == "Y") tnRole = new TreeNode(dr["ROLE_NAME"].ToString(), 0, 0);
                else tnRole = new TreeNode(dr["ROLE_NAME"].ToString(), 1, 1);
                tnRole.Tag = dr;

                tnRoot.Nodes.Add(tnRole);
            }

            this.treeRole.Nodes.Add(tnRoot);
            this.treeRole.ExpandAll();
        }

        // 트리 노드 클릭
        private void treeRole_AfterSelect(object sender, TreeViewEventArgs e)
        {
            // 노드 정보 출력
            if (e.Node.Tag != null)
            {
                DataRow dr = e.Node.Tag as DataRow;
                this.txtRoleID.Text = dr["ROLE_ID"].ToString();
                this.txtRoleName.Text = dr["ROLE_NAME"].ToString();
                this.chkUseYN.Checked = dr["USE_YN"].ToString() == "Y" ? true : false;
            }
            else
            {
                this.txtRoleID.Text = string.Empty;
                this.txtRoleName.Text = string.Empty;
                this.chkUseYN.Checked = false;
            }

            // 조회
            this.doQuery();
        }

        // 노드 저장
        private void btnSave_Click(object sender, EventArgs e)
        {
            // 체크
            if (string.IsNullOrEmpty(this.txtRoleID.Text.Trim()) || string.IsNullOrEmpty(this.txtRoleName.Text.Trim()))
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("입력되지 않은 항목이 있습니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 사용여부
            string strUseYn = this.chkUseYN.Checked ? "Y" : "N";

            // 쿼리
            string strQuery = @"IF NOT EXISTS (SELECT * FROM TBL_COM_ROLE WHERE ROLE_ID = '{1}')
	                                BEGIN
		                                INSERT INTO TBL_COM_ROLE (ROLE_ID, {0}, INSERT_DT, INSERT_USERID, USE_YN)
		                                VALUES ('{1}', '{2}', getdate(), '{3}', '{4}' )
	                                END
                                ELSE
	                                BEGIN
                                        UPDATE TBL_COM_ROLE SET {0} = '{2}', UPDATE_DT = getdate(), UPDATE_USERID = '{3}', USE_YN = '{4}'
                                        WHERE ROLE_ID = '{1}'
	                            END ";
            strQuery = string.Format(strQuery, this.nameField, this.txtRoleID.Text, this.txtRoleName.Text.Trim(), UserInfo.UserID, strUseYn);

            // 실행
            this.DbHelper.DirectNonQuery(strQuery);

            // 리프레쉬
            this.initTree();
        }

        // 노드 삭제
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 체크
            if (string.IsNullOrEmpty(this.txtRoleID.Text.Trim()))
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("권한ID가 입력되지 않았습니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dResult = MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("정말로 데이터를 삭제하시겠습니까?"), this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dResult == System.Windows.Forms.DialogResult.Yes)
            {
                string strQuery = @"DELETE FROM TBL_COM_ROLE_MENU WHERE ROLE_ID = '{0}'
                                    DELETE FROM TBL_COM_ROLE WHERE ROLE_ID = '{0}' ";
                strQuery = string.Format(strQuery, this.txtRoleID.Text.Trim());

                // 실행
                this.DbHelper.DirectNonQuery(strQuery);

                // 리프레쉬
                this.initTree();
            }
        }

        #endregion

    }   // end of class

}   // end of namespace
