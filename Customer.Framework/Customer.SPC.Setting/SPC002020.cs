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
    // 제품군 관리
    public partial class SPC002020 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 생성자
        public SPC002020()
        {
            InitializeComponent();
        }

        // DB연결이 필요한 세팅은 Load에서
        private void SPC002020_Load(object sender, EventArgs e)
        {
            // 조회
            this.initGrid();
            this.initTree();

            // 이벤트 연결
            this.viewProcList = this.gridProcList.MainView as GridView;
            this.viewProcList.RowCellStyle += new RowCellStyleEventHandler(viewProcList_RowCellStyle);
        }

        // RowCellStyle
        void viewProcList_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            //검색필터 로우 생상
            if (e.RowHandle == DevExpress.XtraGrid.GridControl.AutoFilterRowHandle)
            {
                e.Appearance.BackColor = System.Drawing.Color.AliceBlue;
                return;
            }

            switch (this.viewProcList.GetRowCellValue(e.RowHandle, "USE_YN").ToString())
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

            #region 레포지토리 설정

            // YesNo
            RepositoryItemRadioGroup reposYN = new RepositoryItemRadioGroup();
            reposYN.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("Y", "Y"),
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("N", "N")});
            reposYN.Name = "reposYN";

            // 추가
            this.gridProcList.RepositoryItems.Add(reposYN);

            #endregion

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridProcList, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcList, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcList, "GOODSGRP_NAME", "품번군", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcList, "PROC_ID", "공정ID", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcList, "PROC_NAME", "공정명", true, false, false, 150, idxColumnCount++);

            // YesNo 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcList, "USE_YN", "사용여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            // 그리드 기본세팅
            base.InitGrid(this.gridProcList, "CUD_CHAR");
        }

        // 아무것도 안하도록 Override (ContextMenu 안생기도록)
        public override void xGrid_Enter(object sender, EventArgs e)
        {
        }

        #region 트리뷰 관련

        // 제품군의 공정세팅
        private void initTree()
        {
            // 노드초기화
            this.treeProdGroup.Nodes.Clear();
            TreeNode tnRoot = new TreeNode("품번군", 0, 0);
            tnRoot.Tag = null;

            // 코드그룹
            string strQuery = "SELECT GODSGRP_ID, {0} GOODSGRP_NAME, USE_YN FROM TBL_COM_GOODSGROUP ORDER BY GOODSGRP_NAME ";
            strQuery = string.Format(strQuery, this.nameField);

            DataTable dtRole = this.DbHelper.DirectQuery(strQuery);
            foreach (DataRow dr in dtRole.Rows)
            {
                TreeNode tnRole;

                if (dr["USE_YN"].ToString() == "Y") tnRole = new TreeNode(dr["GOODSGRP_NAME"].ToString(), 0, 0);
                else tnRole = new TreeNode(dr["GOODSGRP_NAME"].ToString(), 1, 1);
                tnRole.Tag = dr;

                tnRoot.Nodes.Add(tnRole);
            }

            this.treeProdGroup.Nodes.Add(tnRoot);
            this.treeProdGroup.ExpandAll();
        }

        // 트리 노드 클릭
        private void treeProdGroup_AfterSelect(object sender, TreeViewEventArgs e)
        {
            // 노드 정보 출력
            if (e.Node.Tag != null)
            {
                DataRow dr = e.Node.Tag as DataRow;
                this.txtProdGroupID.Text = dr["GODSGRP_ID"].ToString();
                this.txtProdGroupName.Text = dr["GOODSGRP_NAME"].ToString();
                this.chkUseYN.Checked = dr["USE_YN"].ToString() == "Y" ? true : false;
            }
            else
            {
                this.txtProdGroupID.Text = string.Empty;
                this.txtProdGroupName.Text = string.Empty;
                this.chkUseYN.Checked = false;
            }

            // 조회
            this.doQuery();
        }

        // 노드 저장
        private void btnSave_Click(object sender, EventArgs e)
        {
            // 체크
            if (string.IsNullOrEmpty(this.txtProdGroupID.Text.Trim()) || string.IsNullOrEmpty(this.txtProdGroupName.Text.Trim()))
            {
                MessageBox.Show("입력되지 않은 항목이 있습니다.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 사용여부
            string strUseYn = this.chkUseYN.Checked ? "Y" : "N";

            // 쿼리
            string strQuery = @"IF NOT EXISTS (SELECT * FROM TBL_COM_GOODSGROUP WHERE GODSGRP_ID = '{1}')
	                                BEGIN
		                                INSERT INTO TBL_COM_GOODSGROUP (GODSGRP_ID, {0}, INSERT_DT, INSERT_USERID, USE_YN)
		                                VALUES ('{1}', '{2}', getdate(), '{3}', '{4}' )
	                                END
                                ELSE
	                                BEGIN
                                        UPDATE TBL_COM_GOODSGROUP SET {0} = '{2}', UPDATE_DT = getdate(), UPDATE_USERID = '{3}', USE_YN = '{4}'
                                        WHERE GODSGRP_ID = '{1}'
	                            END ";
            strQuery = string.Format(strQuery, this.nameField, this.txtProdGroupID.Text, this.txtProdGroupName.Text.Trim(), UserInfo.UserID, strUseYn);

            // 실행
            this.DbHelper.DirectNonQuery(strQuery);

            // 리프레쉬
            this.initTree();
        }

        // 노드 삭제
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 체크
            if (string.IsNullOrEmpty(this.txtProdGroupID.Text.Trim()))
            {
                MessageBox.Show("제품군ID가 입력되지 않았습니다.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dResult = MessageBox.Show("정말로 데이터를 삭제하시겠습니까?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dResult == System.Windows.Forms.DialogResult.Yes)
            {
                string strQuery = @"DELETE FROM TBL_COM_PROCESSFLOW WHERE GODSGRP_ID = '{0}'
                                    DELETE FROM TBL_COM_GOODSGROUP WHERE GODSGRP_ID = '{0}' ";
                strQuery = string.Format(strQuery, this.txtProdGroupID.Text.Trim());

                // 실행
                this.DbHelper.DirectNonQuery(strQuery);

                // 리프레쉬
                this.initTree();
            }
        }

        #endregion

        #region 툴바버튼

        public override void doQuery()
        {
            string strProdGroupID = this.txtProdGroupID.Text.Trim();
            string strProdGroupName = this.txtProdGroupName.Text.Trim();

            if (!string.IsNullOrEmpty(strProdGroupID))
            {
                // 쿼리
                string strQuery = @"SELECT 'U' CUD_CHAR, '{1}' GOODSGRP_NAME, P.PROC_ID, P.NAME_K PROC_NAME, 
	                                    CASE WHEN PF.PROC_ID IS NULL THEN 'N' ELSE 'Y' END USE_YN
                                    FROM TBL_COM_PROCESS P
	                                    LEFT JOIN TBL_COM_PROCESSFLOW PF ON P.PROC_ID = PF.PROC_ID AND PF.GODSGRP_ID = '{0}'
                                    WHERE P.USE_YN = 'Y'
                                    ORDER BY P.SEQ ";
                strQuery = string.Format(strQuery, strProdGroupID, strProdGroupName);

                // 실행
                DataTable dtProcessList = this.DbHelper.DirectQuery(strQuery);
                this.gridProcList.DataSource = dtProcessList;
                this.viewProcList.BestFitColumns();
            }
        }

        public override void doSave()
        {
            try
            {
                DataTable dtProcList = this.gridProcList.DataSource as DataTable;
                if (dtProcList != null)
                {
                    string strQuery = string.Empty;
                    string strProdGroupID = this.txtProdGroupID.Text.Trim();

                    foreach (DataRow dr in dtProcList.Rows)
                    {
                        // 쿼리
                        if (dr["USE_YN"].ToString() == "Y")
                        {
                            strQuery = @"IF NOT EXISTS (SELECT * FROM TBL_COM_PROCESSFLOW WHERE PROC_ID = '{0}' AND GODSGRP_ID = '{1}' )
	                                 BEGIN
		                                INSERT INTO TBL_COM_PROCESSFLOW (PROC_ID, GODSGRP_ID, INSERT_DT, INSERT_USERID)
		                                VALUES ('{0}', '{1}', getdate(), '{2}' )
	                                 END ";
                            strQuery = string.Format(strQuery, dr["PROC_ID"].ToString(), strProdGroupID, UserInfo.UserID);
                        }
                        else
                        {
                            strQuery = "DELETE FROM TBL_COM_PROCESSFLOW WHERE PROC_ID = '{0}' AND GODSGRP_ID = '{1}' ";
                            strQuery = string.Format(strQuery, dr["PROC_ID"].ToString(), strProdGroupID);
                        }

                        // 실행
                        this.DbHelper.DirectNonQuery(strQuery);
                    }

                    this.doQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public override void doDelete()
        {
            // 구현범위 아님
        }

        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewProcList, this.Text);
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

    }   // end of class

}   // end of namespace
