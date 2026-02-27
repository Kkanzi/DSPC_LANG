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
using System.Text.RegularExpressions;

namespace Customer.SPC.Setting
{
    // 스펙관리
    public partial class InfoSpecApprove : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 레포지토리
        RepositoryItemLookUpEdit reposGoods;
        RepositoryItemLookUpEdit reposInspect;
        RepositoryItemLookUpEdit reposQuaType;
        RepositoryItemLookUpEdit reposLine;
        RepositoryItemLookUpEdit reposInspDivision;
        RepositoryItemLookUpEdit reposDepartment;
        RepositoryItemLookUpEdit reposDataType;
        RepositoryItemLookUpEdit reposProcess;
        RepositoryItemLookUpEdit reposAngle;
        RepositoryItemLookUpEdit reposFactory;
        RepositoryItemLookUpEdit reposUnit;


        // 트리뷰 선택시 procList
        string strCondition = string.Empty;

        // 생성자
        public InfoSpecApprove()
        {
            InitializeComponent();
        }

        // DB연결이 필요한 세팅은 Load에서
        private void SPC002100_Load(object sender, EventArgs e)
        {
            // 설정
            this.ucProcessTree1.DbHelper = this.DbHelper;
            this.initLeftPanel();
            this.initGrid();
            this.viewGodsInsp = this.gridGodsInsp.MainView as GridView;

            // 쿼리
            this.doQuery();
        }

        #region 왼쪽 판넬부 설정

        private void initLeftPanel()
        {
            this.ucProcessTree1.ProdGroupID = string.Empty;
            this.ucProcessTree1.drawProcessTree();
        }

        // 공정노드 선택 이벤트
        private void ucProcessTree1_AfterSelect(object sender, TreeViewEventArgs e, string strProcList)
        {
            strCondition = strProcList;
            this.doQuery();
        }

        #endregion

        // 그리드 세팅
        private void initGrid()
        {
            // 정보
            int idxColumnCount = 0;

            #region 레포지토리 설정
            string strQuery;

            // YesNo
            RepositoryItemRadioGroup reposYN = new RepositoryItemRadioGroup();
            reposYN.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("Y", "Y"),
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("N", "N")});

            reposFactory = new RepositoryItemLookUpEdit();
            reposFactory.DataSource = Query.Instance.GetFactory();
            reposFactory.DisplayMember = "FACT_ID";
            reposFactory.ValueMember = "FACT_ID";
            reposFactory.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposFactory_CloseUp);
            reposFactory.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;

            // 품목 레포지토리
            reposGoods = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT G.GODS_ID, G.{0} GODS_NAME 
                            FROM TBL_COM_GOODS G
                            WHERE G.USE_YN = 'Y' ";
            strQuery = string.Format(strQuery, this.nameField);
            reposGoods.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposGoods.DisplayMember = "GODS_ID";
            reposGoods.ValueMember = "GODS_ID";
            reposGoods.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposGoods_CloseUp);
            //reposGoods.EditValueChanged += new System.EventHandler(this.reposGoods_EditValueChanged);
            reposGoods.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;

            // 항목 레포지토리
            reposInspect = new RepositoryItemLookUpEdit();
            strQuery = "SELECT INSP_ID, {0} INSP_NAME FROM TBL_SPC_INSPECT WHERE USE_YN = 'Y' ";
            strQuery = string.Format(strQuery, this.nameField);
            reposInspect.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposInspect.DisplayMember = "INSP_ID";
            reposInspect.ValueMember = "INSP_ID";
            reposInspect.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposInspect_CloseUp);

            // 정성/정량 레포지토리
            reposQuaType = new RepositoryItemLookUpEdit();
            strQuery = "SELECT CODE, {0} QUA_TYPE FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'qua' ";
            strQuery = string.Format(strQuery, this.nameField);
            reposQuaType.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposQuaType.DisplayMember = "QUA_TYPE";
            reposQuaType.ValueMember = "CODE";

            // 차트종류
            RepositoryItemLookUpEdit reposChart = new RepositoryItemLookUpEdit();
            strQuery = "SELECT CODE, {0} CHARTNAME FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'charttype' ";
            strQuery = string.Format(strQuery, this.nameField);
            reposChart.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposChart.DisplayMember = "CHARTNAME";
            reposChart.ValueMember = "CODE";

            // 라인
            reposLine = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT LINE_ID, {0} LINE_NAME
                            FROM TBL_COM_LINE
                            WHERE USE_YN = 'Y'";
            strQuery = string.Format(strQuery, this.nameField);
            reposLine.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposLine.DisplayMember = "LINE_ID";
            reposLine.ValueMember = "LINE_ID";


            reposProcess = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT PROC_ID, {0} PROC_NAME
                            FROM TBL_COM_PROCESS
                            WHERE USE_YN = 'Y'";
            strQuery = string.Format(strQuery, this.nameField);
            reposProcess.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposProcess.DisplayMember = "PROC_ID";
            reposProcess.ValueMember = "PROC_ID";


            reposUnit = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT CODE UNIT, {0} UNIT_NAME FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'unit' AND USE_YN = 'Y' ";
            strQuery = string.Format(strQuery, this.nameField);
            reposUnit.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposUnit.DisplayMember = "UNIT";
            reposUnit.ValueMember = "UNIT";
            reposUnit.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposUnit_CloseUp);

            //reposAngle
            reposAngle = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT CODE ANGLE_ID, {0} ANGLE_NAME FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'angle' AND USE_YN = 'Y'";
            strQuery = string.Format(strQuery, this.nameField);
            reposAngle.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposAngle.DisplayMember = "ANGLE_ID";
            reposAngle.ValueMember = "ANGLE_ID";

            reposDepartment = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT CODE DEPARTMENT_ID, {0} DEPARTMENT_NAME FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'department' ";
            strQuery = string.Format(strQuery, this.nameField);
            reposDepartment.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposDepartment.DisplayMember = "DEPARTMENT_ID";
            reposDepartment.ValueMember = "DEPARTMENT_ID";
            reposDepartment.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposDepartment_CloseUp);

            //검사자(품질, 생산)
            reposInspDivision = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT CODE INSP_DIVISION_ID, {0} INSP_DIVISION_NAME
                            FROM TBL_COM_CODEINFO
                            WHERE GROUP_CODE = 'InspDivision' AND USE_YN = 'Y'";
            strQuery = string.Format(strQuery, this.nameField);
            reposInspDivision.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposInspDivision.DisplayMember = "INSP_DIVISION_NAME";
            reposInspDivision.ValueMember = "INSP_DIVISION_ID";

            // 검사타입
            reposDataType = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT CODE DATA_TYPE, {0} DATA_TYPE_NAME
                            FROM TBL_COM_CODEINFO
                            WHERE GROUP_CODE = 'dataType' AND USE_YN = 'Y'";
            strQuery = string.Format(strQuery, this.nameField);
            reposDataType.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposDataType.DisplayMember = "DATA_TYPE_NAME";
            reposDataType.ValueMember = "DATA_TYPE";
            reposDataType.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposDataType_CloseUp);

            this.gridGodsInsp.RepositoryItems.Add(reposYN);
            this.gridGodsInsp.RepositoryItems.Add(reposGoods);
            this.gridGodsInsp.RepositoryItems.Add(reposInspect);
            this.gridGodsInsp.RepositoryItems.Add(reposQuaType);
            this.gridGodsInsp.RepositoryItems.Add(reposChart);
            this.gridGodsInsp.RepositoryItems.Add(reposLine);
            this.gridGodsInsp.RepositoryItems.Add(reposInspDivision);
            this.gridGodsInsp.RepositoryItems.Add(reposDepartment);
            this.gridGodsInsp.RepositoryItems.Add(reposDataType);

            #endregion

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridGodsInsp, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);
            
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "FACT_ID", "공장ID", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposFactory;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "FACT_NAME", "공장명", true, false, true, 150, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "DEPARTMENT_ID", "부서ID", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = this.reposDepartment;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "DEPARTMENT_NAME", "부서명", true, false, true, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "LINE_ID", "설비ID", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = this.reposLine;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "LINE_NAME", "라인명", true, false, true, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "PROC_ID", "공정ID", true, true, false, 100, idxColumnCount++);
            gridCol.ColumnEdit = this.reposProcess;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "PROC_NAME", "공정", true, false, true, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "GODS_ID", "품번", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposGoods;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "GODS_NAME", "품명", true, false, true, 150, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "INSP_ID", "항목ID", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposInspect;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "INSP_NAME", "항목명", true, false, true, 80, idxColumnCount++);

            
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "QUA_TYPE", "정성/정량", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposQuaType;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "INSP_DIVISION_ID", "검사자", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposInspDivision;

            

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SAMPLESIZE", "샘플사이즈", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CHARTCODE", "차트종류", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposChart;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "TCHARTCODE", "경계형 차트 타입", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposChart;
            // gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SPEC", "규격", true, true, false, 200, idxColumnCount++);
            
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SPEC_LOWER", "스펙하한", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SPEC_MID", "스펙중앙", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SPEC_UPPER", "스펙상한", true, true, false, 100, idxColumnCount++);

            

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "AUTOCHANGE_YN", "관리용 자동변환", true, true, false, 100, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "UNMANAGED_YN", "비관리항목", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "USE_YN", "사용여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "UNIT", "단위ID", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposUnit;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "UNIT_NAME", "단위명", true, false, true, 80, idxColumnCount++);


            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "DATA_TYPE", "데이터타입ID", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposDataType;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "DATA_TYPE_NAME", "데이터타입명", true, false, true, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "STEP_A", "단차(α)", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "STEP_B", "단차(β)", true, true, false, 80, idxColumnCount++);


            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "DATAABS_YN", "절대값", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "DATAKNEWTON_YN", "KNEWTON(/1000)", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "DATAMILLINEWTON_YN", "X1000", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;


            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "ANGLE_ID", "각도ID", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposAngle;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SEQ", "리비전", true, true, false, 100, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CPK_Expectation", "CPK 기대값", true, true, false, 100, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CONTROLLIMIT_LOWER", "관리하한", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CONTROLLIMIT_MID", "관리중앙", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CONTROLLIMIT_UPPER", "관리상한", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CUT_LOWER", "제한하한", false, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CUT_UPPER", "제한상한", false, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SUB_CONTROLLIMIT_LOWER", "SUB 관리하한", true, false, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SUB_CONTROLLIMIT_MID", "SUB 관리중앙", true, false, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SUB_CONTROLLIMIT_UPPER", "SUB 관리상한", true, false, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "MANAGECHART_YN", "관리용 여부", true, true, false, 100, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "LOPL", "고정성 관리하한", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "OPL", "고정성 관리중앙", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "UOPL", "고정성 관리상한", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "RLOPL", "고정성 SUB 관리하한", true, true, false, 130, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "ROPL", "고정성 SUB 관리중앙", true, true, false, 130, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "RUOPL", "고정성 SUB 관리상한", true, true, false, 130, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "OPL_YN", "고정성 관리선 여부", true, true, false, 120, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "modMainLCL", "경계 관리하한", true, false, true, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "modMainCL", "경계 관리중앙", true, false, true, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "modMainUCL", "경계 관리상한", true, false, true, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "modSubLCL", "경계 SUB 관리하한", true, false, true, 130, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "modSubCL", "경계 SUB 관리중앙", true, false, true, 130, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "modSubUCL", "경계 SUB 관리상한", true, false, true, 130, idxColumnCount++);

            // 그리드 기본세팅
            base.InitGrid(this.gridGodsInsp, "CUD_CHAR");
        }

        private void reposGoods_EditValueChanged(object sender, EventArgs e)
        {
            DevExpress.XtraEditors.LookUpEdit control = sender as DevExpress.XtraEditors.LookUpEdit;
            DataRowView rowView = (DataRowView)control.GetSelectedDataRow();

            string godsId = rowView["GODS_ID"].ToString();
            string godsNm = rowView["GODS_NAME"].ToString();
            string factId = rowView["FACT_ID"].ToString();
            string factNm = rowView["FACT_NAME"].ToString();
            string procId = rowView["PROC_ID"].ToString();
            string procNm = rowView["PROC_NAME"].ToString();
            string lineId = rowView["LINE_ID"].ToString();
            string lineNm = rowView["LINE_NAME"].ToString();

            GridView gv = (GridView)this.gridGodsInsp.MainView;

            gv.SetFocusedRowCellValue("GODS_NAME", godsNm);
            gv.SetFocusedRowCellValue("FACT_ID", factId);
            gv.SetFocusedRowCellValue("FACT_NAME", factNm);
            gv.SetFocusedRowCellValue("PROC_ID", procId);
            gv.SetFocusedRowCellValue("PROC_NAME", procNm);
            gv.SetFocusedRowCellValue("LINE_ID", lineId);
            gv.SetFocusedRowCellValue("LINE_NAME", lineNm);
        }

        private void reposFactory_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("FACT_ID", "FACT_NAME", this.gridGodsInsp, gv, reposFactory, e);
        }

        private void reposLine_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("LINE_ID", "LINE_NAME", this.gridGodsInsp, gv, reposLine, e);
        }

        private void reposProcess_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("PROC_ID", "PROC_NAME", this.gridGodsInsp, gv, reposProcess, e);
        }

        private void reposGoods_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("GODS_ID", "GODS_NAME", this.gridGodsInsp, gv, reposGoods, e);
        }


        private void reposInspect_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("INSP_ID", "INSP_NAME", this.gridGodsInsp, gv, reposInspect, e);
        }

        private void reposDepartment_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("DEPARTMENT_ID", "DEPARTMENT_NAME", this.gridGodsInsp, gv, reposDepartment, e);
        }

        private void reposDataType_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("DATA_TYPE", "DATA_TYPE_NAME", this.gridGodsInsp, gv, reposDataType, e);
        }

        private void reposUnit_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("UNIT", "UNIT_NAME", this.gridGodsInsp, gv, reposUnit, e);
        }

        #region 툴바버튼

        private bool checkRevNo(string Revno)
        {
            Regex regex = new Regex(@"[0-9][0-9][0-9]");

            return regex.IsMatch(Revno);
        }

        private void updateRevNo(DataRow row)
        {
            string Revno = row["SEQ"].ToString();
            string updatedRevNo = addRevNo(Revno);
            row["SEQ"] = updatedRevNo;
        }

        private string addRevNo(string Revno)
        {
            int revno = 0;
            int.TryParse(Revno, out revno);
            revno++;

            return string.Format("{0:D3}", revno);
        }

        // 조회
        public override void doQuery()
        {
            DataTable dtGodsInsp = Query.Instance.GetGoodsInspectList();
            this.gridGodsInsp.DataSource = dtGodsInsp;
            this.viewGodsInsp.BestFitColumns();
        }

        // 저장
        public override void doSave()
        {
            DataTable dtGodsInsp = this.gridGodsInsp.DataSource as DataTable;
            if (dtGodsInsp != null)
            {
                string msg = string.Empty;

                foreach (DataRow dr in dtGodsInsp.Rows)
                {
                    switch (dr["CUD_CHAR"].ToString())
                    {
                        case "C":
                            if(!checkRevNo(dr["SEQ"].ToString()))
                            {
                                //msg = string.Format("다음 항목의 리버전을 세자리 숫자로 입력해주세요(000 ~ 999)\r\n[공장:{0}][라인:{1}][공정:{2}][품번:{3}][항목:{4}]"
                                //    , dr["FACT_NAME"].ToString()
                                //    , dr["LINE_NAME"].ToString()
                                //    , dr["PROC_NAME"].ToString()
                                //    , dr["GODS_NAME"].ToString()
                                //    , dr["INSP_NAME"].ToString()
                                //    );
                                //MessageBox.Show(msg, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                //return;
                                dr["SEQ"] = "000";
                            }
                            this.doInsert(dr);
                            break;
                        case "U":
                            if (!checkRevNo(dr["SEQ"].ToString()))
                            {
                                msg = string.Format("다음 항목의 리버전을 세자리의 숫자형식으로 입력해주세요(000 ~ 999)\r\n[공장:{0}][라인:{1}][공정:{2}][품번:{3}][항목:{4}]"
                                    , dr["FACT_NAME"].ToString()
                                    , dr["LINE_NAME"].ToString()
                                    , dr["PROC_NAME"].ToString()
                                    , dr["GODS_NAME"].ToString()
                                    , dr["INSP_NAME"].ToString()
                                    );
                                MessageBox.Show(msg, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            else
                            {
                                string beforeLSL = dr[dtGodsInsp.Columns["SPEC_LOWER"], DataRowVersion.Original].ToString();
                                string afterLSL = dr[dtGodsInsp.Columns["SPEC_LOWER"], DataRowVersion.Current].ToString();

                                string beforeSL = dr[dtGodsInsp.Columns["SPEC_MID"], DataRowVersion.Original].ToString();
                                string afterSL = dr[dtGodsInsp.Columns["SPEC_MID"], DataRowVersion.Current].ToString();

                                string beforeUSL = dr[dtGodsInsp.Columns["SPEC_UPPER"], DataRowVersion.Original].ToString();
                                string afterUSL = dr[dtGodsInsp.Columns["SPEC_UPPER"], DataRowVersion.Current].ToString();

                                if (!beforeLSL.Equals(afterLSL) || !beforeSL.Equals(afterSL) || !beforeUSL.Equals(afterUSL))
                                {
                                    if(dr["OPL_YN"].ToString().Equals("Y"))
                                    {
                                        DialogResult result = MessageBox.Show("스펙 정보가 수정되었습니다. 고정성 관리선을 수정하시겠습니까?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                                        if (result == DialogResult.Yes) return;
                                    }
                                    else if (dr["MANAGECHART_YN"].ToString().Equals("Y"))
                                    {
                                        dr["MANAGECHART_YN"] = "N";
                                    }
                                }

                                this.doUpdate(dr);
                            }
                            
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
            // ID가 비어있으면 입력할 수 없도록
            if (string.IsNullOrEmpty(dr["FACT_ID"].ToString()) 
                || string.IsNullOrEmpty(dr["LINE_ID"].ToString())
                || string.IsNullOrEmpty(dr["GODS_ID"].ToString())
                || string.IsNullOrEmpty(dr["PROC_ID"].ToString()) 
                || string.IsNullOrEmpty(dr["INSP_ID"].ToString())) return;

            try
            {
                Query.Instance.InsertGoodsInspect(dr);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 수정
        private void doUpdate(DataRow dr)
        {
            try
            {
                Query.Instance.UpdateGoodsInspect(dr);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 삭제
        public override void doDelete()
        {
            DataTable dtGodsInsp = this.gridGodsInsp.DataSource as DataTable;
            if (dtGodsInsp != null)
            {
                DialogResult dResult = MessageBox.Show("정말로 데이터를 삭제하시겠습니까?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dResult == System.Windows.Forms.DialogResult.Yes)
                {
                    foreach (DataRow dr in dtGodsInsp.Rows)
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
            try
            {
                Query.Instance.DeleteGoodsInspect(dr);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 엑셀다운로드
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewGodsInsp, this.Text);
        }

        // 엑셀업로드
        public override void doUpload()
        {
            if ((DataTable)this.gridGodsInsp.DataSource == null)
            {
                MessageBox.Show("먼저 조회를 한 후에 업로드를 해야합니다.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 코드값 변환
            CodeUtils cu = new CodeUtils(this.DbHelper);

            List<string> xlsFile = ExcelUtils.OpenExcelFileDialogWin();
            bool isDouble = false;
            double tmpValue = 0;

            if (xlsFile.Count > 0)
            {
                try
                {
                    DataTable dtFile = ExcelUtils.ExceltoTable(xlsFile);
                    if (dtFile.Rows.Count < 1) return;

                    int rowCnt = this.viewGodsInsp.RowCount;
                   
                    foreach (DataRow dr in dtFile.Rows)
                    {
                        if (string.IsNullOrEmpty(dr["공장ID"].ToString()) || string.IsNullOrEmpty(dr["설비ID"].ToString()) || string.IsNullOrEmpty(dr["공정ID"].ToString()) || string.IsNullOrEmpty(dr["품번"].ToString()) || string.IsNullOrEmpty(dr["항목ID"].ToString()))
                        {
                            continue;
                        }

                        DataRow newDR;
                        DataRow[] drs = ((DataTable)gridGodsInsp.DataSource).Select(string.Format(@"FACT_ID = '{0}' AND LINE_ID = '{1}' AND PROC_ID = '{2}' AND GODS_ID = '{3}' AND INSP_ID = '{4}'", dr["공장ID"].ToString(), dr["설비ID"].ToString(), dr["공정ID"].ToString(), dr["품번"].ToString(), dr["항목ID"].ToString()));
                        if (drs.Length > 0)
                        {
                            newDR = drs[0];
                            newDR["CUD_CHAR"] = "U";
                        }
                        else
                        {
                            newDR = ((DataTable)gridGodsInsp.DataSource).NewRow();
                            newDR["CUD_CHAR"] = "C";
                            newDR["FACT_ID"] = dr["공장ID"];
                            newDR["LINE_ID"] = dr["설비ID"];
                            newDR["PROC_ID"] = dr["공정ID"];
                            newDR["GODS_ID"] = dr["품번"];
                            newDR["INSP_ID"] = dr["항목ID"];
                            newDR["DEPARTMENT_ID"] = cu.getCodeValue("department", dr["생산부서"].ToString().Trim());
                        }
                        
                        if(dr["정성/정량"].ToString().Equals("1") || dr["항목명"].ToString().Replace(" ", "").Equals("외관검사"))
                        {
                            newDR["QUA_TYPE"] = "L";//정성
                            newDR["CHARTCODE"] = "p";
                        }
                        else
                        {
                            newDR["QUA_TYPE"] = "N";//정량
                            newDR["SAMPLESIZE"] = string.IsNullOrEmpty(dr["샘플사이즈"].ToString()) ? DBNull.Value : dr["샘플사이즈"];

                            int samplesize = 0;
                            int.TryParse(dr["샘플사이즈"].ToString(), out samplesize);

                            if (samplesize > 1)
                            {
                                newDR["CHARTCODE"] = "xbars";
                            }
                            else if (samplesize == 1)
                            {
                                newDR["CHARTCODE"] = "xrs";
                            }
                        }
                        
                        newDR["INSP_DIVISION_ID"] = string.IsNullOrEmpty(dr["검사자"].ToString()) ? "DivQuality" : cu.getCodeValue("InspDivision", dr["검사자"].ToString().Trim());
                        newDR["SEQ"] = string.IsNullOrEmpty(dr["리비전"].ToString()) ? "000" : dr["리비전"].ToString();

                        isDouble = double.TryParse(dr["스펙하한"].ToString(), out tmpValue);
                        if (isDouble)
                        {
                            newDR["SPEC_LOWER"] = tmpValue;
                        }
                        else
                        {
                            newDR["SPEC_LOWER"] = DBNull.Value;
                        }

                        isDouble = double.TryParse(dr["스펙중앙"].ToString(), out tmpValue);
                        if (isDouble)
                        {
                            newDR["SPEC_MID"] = tmpValue;
                        }
                        else
                        {
                            newDR["SPEC_MID"] = DBNull.Value;
                        }

                        isDouble = double.TryParse(dr["스펙상한"].ToString(), out tmpValue);
                        if (isDouble)
                        {
                            newDR["SPEC_UPPER"] = tmpValue;
                        }
                        else
                        {
                            newDR["SPEC_UPPER"] = DBNull.Value;
                        }

                        //newDR["SPEC_LOWER"] = string.IsNullOrEmpty(dr[12].ToString()) ? DBNull.Value : dr[12];
                        //newDR["SPEC_MID"] = string.IsNullOrEmpty(dr[13].ToString()) ? DBNull.Value : dr[13];
                        //newDR["SPEC_UPPER"] = string.IsNullOrEmpty(dr[14].ToString()) ? DBNull.Value : dr[14];
                        //newDR["LOPL"] = string.IsNullOrEmpty(dr[22].ToString()) ? DBNull.Value : dr[22];
                        //newDR["OPL"] = string.IsNullOrEmpty(dr[23].ToString()) ? DBNull.Value : dr[23];
                        //newDR["UOPL"] = string.IsNullOrEmpty(dr[24].ToString()) ? DBNull.Value : dr[24];
                        //newDR["RLOPL"] = string.IsNullOrEmpty(dr[25].ToString()) ? DBNull.Value : dr[25];
                        //newDR["ROPL"] = string.IsNullOrEmpty(dr[26].ToString()) ? DBNull.Value : dr[26];
                        //newDR["RUOPL"] = string.IsNullOrEmpty(dr[27].ToString()) ? DBNull.Value : dr[27];
                        //newDR["OPL_YN"] = dr[28];
                        newDR["AUTOCHANGE_YN"] = "Y";
                        newDR["USE_YN"] = string.IsNullOrEmpty(dr["사용여부"].ToString()) ?"Y" : dr["사용여부"].ToString();

                        try
                        {
                            if (!newDR["CUD_CHAR"].ToString().Equals("U"))
                            {
                               ((DataTable)gridGodsInsp.DataSource).Rows.Add(newDR);
                            }
                        }
                        catch (Exception ex)
                        {
                            //MessageBox.Show("2) fact : " + newDR["FACT_ID"].ToString() + ", line : " + newDR["LINE_ID"].ToString() + ", proc : " + newDR["PROC_ID"].ToString() + ", gods : " + newDR["GODS_ID"].ToString() + ", insp : " + newDR["INSP_ID"].ToString());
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

        #endregion


    }   // end of class

}   // end of namespace
