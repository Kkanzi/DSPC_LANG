using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Solva.Framework.DB;

namespace Customer.Framework.Data
{
    // 툴바버튼 클릭 이벤트핸들러
    public delegate void ProcessTreeNodeClickEventHandler(object sender, TreeViewEventArgs e, string strProcList);

    // 공정 트리
    public partial class ucProcessTree : UserControl
    {
        // 메뉴 클릭 이벤트
        public event ProcessTreeNodeClickEventHandler AfterSelect;

        // 제품군 코드
        private string prodGroupID = string.Empty;
        public string ProdGroupID
        {
            get { return prodGroupID; }
            set { prodGroupID = value; }
        }

        // 데이터베이스 Helper
        private MsSqlHelper dbHelper = null;
        public MsSqlHelper DbHelper
        {
            get { return dbHelper; }
            set { dbHelper = value; }
        }

        // 단말공정에 대해서 상위 부모 경로를 다 가져오는 테이블
        private DataTable dtProcessPath;
        public DataTable DtProcessPath
        {
            get { return dtProcessPath; }
            set { dtProcessPath = value; }
        }

        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 부모노드를 기억하기 위한 임시노드
        TreeNode tnParent;

        // 하위노드의 PROC_ID를 저장하는 리스트
        List<string> liProcID = new List<string>();
        public string strCondition = string.Empty;

        // 생성자
        public ucProcessTree()
        {
            InitializeComponent();
        }

        // 트리그리기
        public void drawProcessTree()
        {
            // 레포지토리 테이블
            this.makeTable();

            // 노드초기화
            this.treeProcess.Nodes.Clear();
            TreeNode tnRoot = new TreeNode("전체", 0, 0);
            tnRoot.Tag = null;

            // 초기 부모노드
            string strProcName = string.Empty;

            // 코드그룹
            string strQueryByAll = @"SELECT PROC_ID, P_PROC_ID, {0} PROC_NAME, LEAF_YN
                                FROM TBL_COM_PROCESS
                                WHERE USE_YN = 'Y'
                                ORDER BY SEQ ";

            string strQueryByProdGroup = @" SELECT P.PROC_ID, P_PROC_ID, P.{0} PROC_NAME, P.LEAF_YN
                                            FROM TBL_COM_PROCESS P
	                                            INNER JOIN TBL_COM_PROCESSFLOW PF ON PF.PROC_ID = P.PROC_ID AND PF.PRODGROUP_ID = '{1}'
                                            WHERE P.USE_YN = 'Y'
                                            ORDER BY P.SEQ ";

            string strQuery;
            if (string.IsNullOrEmpty(this.ProdGroupID))
                strQuery = string.Format(strQueryByAll, this.nameField);
            else
                strQuery = string.Format(strQueryByProdGroup, this.nameField, this.ProdGroupID);

            DataTable dtProcess = this.DbHelper.DirectQuery(strQuery);
            foreach (DataRow dr in dtProcess.Rows)
            {
                TreeNode tnProcess;
                tnProcess = new TreeNode(dr["PROC_NAME"].ToString(), 0, 0);
                tnProcess.Tag = dr;

                if (string.IsNullOrEmpty(dr["P_PROC_ID"].ToString()))
                {
                    tnRoot.Nodes.Add(tnProcess);
                    tnParent = tnProcess;
                    strProcName = dr["PROC_NAME"].ToString();

                    if (dr["LEAF_YN"].ToString() == "Y")
                    {
                        DataRow drProcessPath = dtProcessPath.NewRow();
                        drProcessPath["PROC_NAME"] = strProcName + "-" + dr["PROC_NAME"].ToString();
                        drProcessPath["PROC_ID"] = dr["PROC_ID"].ToString();

                        dtProcessPath.Rows.Add(drProcessPath);
                    }
                }
                else
                {
                    if (dr["LEAF_YN"].ToString() == "N")
                    {
                        tnParent.Nodes.Add(tnProcess);
                        this.tnParent = tnProcess;
                        strProcName = strProcName + "-" + dr["PROC_NAME"].ToString();
                    }
                    else
                    {
                        tnParent.Nodes.Add(tnProcess);

                        DataRow drProcessPath = dtProcessPath.NewRow();
                        drProcessPath["PROC_NAME"] = strProcName + "-" + dr["PROC_NAME"].ToString();
                        drProcessPath["PROC_ID"] = dr["PROC_ID"].ToString();

                        dtProcessPath.Rows.Add(drProcessPath);
                    }
                }
            }

            this.treeProcess.Nodes.Add(tnRoot);
            this.treeProcess.ExpandAll();
        }

        // 공정정보 레포지토리를 위한 테이블 생성
        private void makeTable()
        {
            this.dtProcessPath = new DataTable();
            dtProcessPath.Columns.Add("PROC_ID", typeof(string));
            dtProcessPath.Columns.Add("PROC_NAME", typeof(string));
        }

        // 노드 클릭
        private void treeProcess_AfterSelect(object sender, TreeViewEventArgs e)
        {
            this.liProcID.Clear();
            this.searchNode(e.Node);

            strCondition = " ('" + string.Join("', '", this.liProcID.ToArray()) + "') ";

            if (this.AfterSelect != null)
            {
                this.AfterSelect(this, e, this.strCondition);
            }
        }

        // 최종노드의 PROC_ID들을 가져오는 재귀함수
        private void searchNode(TreeNode tn)
        {
            DataRow dr = tn.Tag as DataRow;

            // 최종노드
            if (tn.Nodes.Count < 1)
            {
                this.liProcID.Add(dr["PROC_ID"].ToString());
            }
            else
            {
                foreach (TreeNode node in tn.Nodes)
                {
                    this.searchNode(node);
                }
            }
        }

    }   // end of class

}   // end of namespace
