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
using Solva.Framework.DB;
using DevExpress.XtraEditors;
using System.ComponentModel;

namespace Customer.SPC.Setting
{
    // 품번+항목 스펙관리
    public partial class SPC002100 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        //clsRabbitMQ rabbitMq;

        // 레포지토리
        RepositoryItemLookUpEdit reposGoods;
        RepositoryItemLookUpEdit reposInspect;
        RepositoryItemLookUpEdit reposQuaType;
        RepositoryItemLookUpEdit reposLine;
        RepositoryItemLookUpEdit reposInspDivision;
        RepositoryItemLookUpEdit reposDepartment;
        RepositoryItemLookUpEdit reposProcess;
        RepositoryItemLookUpEdit reposFactory;
        RepositoryItemLookUpEdit reposUnit;
        RepositoryItemLookUpEdit reposChart;
        RepositoryItemLookUpEdit reposCpCpk;

        RepositoryItemLookUpEdit reposHQ;
        RepositoryItemLookUpEdit reposHQUNIT;

        RepositoryItemLookUpEdit reposDataType; //20190730 U1

        // 트리뷰 선택시 procList
        string strCondition = string.Empty;

        // 생성자
        public SPC002100()
        {
            InitializeComponent();
        }

        // DB연결이 필요한 세팅은 Load에서
        private void SPC002100_Load(object sender, EventArgs e)
        {
            // 설정
            this.ucProcessTree1.DbHelper = this.DbHelper;
            this.initLeftPanel();
            this.viewGodsInsp = this.gridGodsInsp.MainView as GridView;
            this.initGrid();
            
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
            // 관리/해석
            RepositoryItemRadioGroup reposGH = new RepositoryItemRadioGroup();
            reposGH.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("Y", "관리용"),
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("N", "해석용")});

            reposHQ = new RepositoryItemLookUpEdit();
            reposHQ.DataSource = Query.Instance.GetHQList();
            reposHQ.DisplayMember = "HQ";
            reposHQ.ValueMember = "HQ";
            reposHQ.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposHQ_CloseUp);
            reposHQ.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;

            reposHQUNIT = new RepositoryItemLookUpEdit();
            reposHQUNIT.DataSource = Query.Instance.GetHQUnitList();
            reposHQUNIT.DisplayMember = "HQUNIT";
            reposHQUNIT.ValueMember = "HQUNIT";
            reposHQUNIT.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposHQUNIT_CloseUp);
            reposHQUNIT.QueryPopUp += reposHQUNIT_QueryPopUp;
            reposHQUNIT.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;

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
            strQuery = "SELECT CODE, {0} QUA_TYPE FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'qua' AND USE_YN = 'Y'";
            strQuery = string.Format(strQuery, this.nameField);
            reposQuaType.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposQuaType.DisplayMember = "QUA_TYPE";
            reposQuaType.ValueMember = "CODE";

            // 차트종류
            reposChart = new RepositoryItemLookUpEdit();
            strQuery = "SELECT CODE, {0} CHARTNAME FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'charttype' AND USE_YN = 'Y' ";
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
            reposLine.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposLine_CloseUp);


            reposProcess = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT PROC_ID, {0} PROC_NAME
                            FROM TBL_COM_PROCESS
                            WHERE USE_YN = 'Y'";
            strQuery = string.Format(strQuery, this.nameField);
            reposProcess.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposProcess.DisplayMember = "PROC_ID";
            reposProcess.ValueMember = "PROC_ID";
            reposProcess.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposProcess_CloseUp);


            //2020-06-22 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
            //협력업체 ( 기준정보 )  > 기준정보( Spec 정보) (SPC002100)  -. Cp / Cpk 수정 저장이 되도록
            //-> 공통코드의 : Cp_Cpk_Use 사용   Default : Cpk
            reposCpCpk = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT CODE AS CP_CPK_USE, {0} AS CPCPK_NAME FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'CP_CPK_USE' AND USE_YN = 'Y'";
            strQuery = string.Format(strQuery, this.nameField);
            reposCpCpk.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposCpCpk.DisplayMember = "CPCPK_NAME";
            reposCpCpk.ValueMember = "CP_CPK_USE";
            reposCpCpk.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposCpCpk_CloseUp);

            reposDepartment = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT CODE DEPARTMENT_ID, {0} DEPARTMENT_NAME FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'department' AND USE_YN = 'Y'";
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


            reposUnit = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT CODE UNIT, {0} UNIT_NAME FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'unit' AND USE_YN = 'Y' ";
            strQuery = string.Format(strQuery, this.nameField);
            reposUnit.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposUnit.DisplayMember = "UNIT";
            reposUnit.ValueMember = "UNIT";
            reposUnit.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposUnit_CloseUp);

            //20190730 U1 데이터타입
            reposDataType = new RepositoryItemLookUpEdit();
            strQuery = @"SELECT CODE DATA_TYPE_ID, {0} DATA_TYPE_NAME
                            FROM TBL_COM_CODEINFO
                            WHERE GROUP_CODE = 'dataType' AND USE_YN = 'Y'";
            strQuery = string.Format(strQuery, this.nameField);
            reposDataType.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposDataType.DisplayMember = "DATA_TYPE_ID";
            reposDataType.ValueMember = "DATA_TYPE_ID";
            reposDataType.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(reposDataType_CloseUp);

            this.gridGodsInsp.RepositoryItems.Add(reposHQ);
            this.gridGodsInsp.RepositoryItems.Add(reposHQUNIT);
            this.gridGodsInsp.RepositoryItems.Add(reposYN);
            this.gridGodsInsp.RepositoryItems.Add(reposGoods);
            this.gridGodsInsp.RepositoryItems.Add(reposInspect);
            this.gridGodsInsp.RepositoryItems.Add(reposQuaType);
            this.gridGodsInsp.RepositoryItems.Add(reposChart);
            this.gridGodsInsp.RepositoryItems.Add(reposLine);
            this.gridGodsInsp.RepositoryItems.Add(reposInspDivision);
            this.gridGodsInsp.RepositoryItems.Add(reposDepartment);
            this.gridGodsInsp.RepositoryItems.Add(reposDataType); //20190730 U1
            this.gridGodsInsp.RepositoryItems.Add(reposCpCpk);

            #endregion

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridGodsInsp, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "HQ", "회사", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposHQ;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "HQ_NAME", "회사명", true, false, true, 150, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "HQUNIT", "본부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposHQUNIT;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "HQUNIT_NAME", "본부명", true, false, true, 150, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "FACT_ID", "공장ID", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposFactory;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "FACT_NAME", "공장명", true, false, true, 150, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "LINE_ID", "설비ID", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = this.reposLine;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "LINE_NAME", "설비명", true, false, true, 80, idxColumnCount++);

            //gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "DEPARTMENT_ID", "부서ID", true, true, false, 80, idxColumnCount++);
            //gridCol.ColumnEdit = this.reposDepartment;
            //gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "DEPARTMENT_NAME", "부서명", true, false, true, 80, idxColumnCount++);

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
           
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CHARTCODE", "차트종류", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposChart;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CP_CPK_USE", "공정능력 코드", true, true, false, 100, idxColumnCount++);
            gridCol.ColumnEdit = reposCpCpk;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SAMPLESIZE", "샘플사이즈", true, true, false, 80, idxColumnCount++);
            //2020-06-22 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
            //협력업체 ( 기준정보 )  > 기준정보( Spec 정보) (SPC002100)  -. Cp / Cpk 수정 저장이 되도록
            //-> 공통코드의 : Cp_Cpk_Use 사용   Default : Cpk
            //2020-07-01 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
            // SPEC 정보 (SPC002100)  CP/CPK  --> Cp/Cpk ( 국제 표준 용어)
            //2023-12-08 Pp/Ppk 추가로인해 공정능력으로 명칭변경
            
            //gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CPCPK_NAME", "공정능력", true, false, true, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "UNIT", "단위ID", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposUnit;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "UNIT_NAME", "단위명", true, false, true, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SPEC", "검사규격", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SPEC_LOWER", "스펙하한", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SPEC_MID", "스펙중앙", true, true, false, 100, idxColumnCount++ );
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "SPEC_UPPER", "스펙상한", true, true, false, 100, idxColumnCount++ );

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CUT_LOWER", "최소(선택입력)", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "CUT_UPPER", "최대(선택입력)", true, true, false, 100, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "OPL_YN", "고정성 관리선 여부", true, true, false, 120, idxColumnCount++);
            gridCol.ColumnEdit = reposGH;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "LOPL", "고정성 관리하한", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "OPL", "고정성 관리중앙", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "UOPL", "고정성 관리상한", true, true, false, 100, idxColumnCount++);

            //gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "RLOPL", "고정성 SUB 관리하한", true, true, false, 130, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "ROPL", "고정성 SUB 관리중앙", true, true, false, 130, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "RUOPL", "고정성 SUB 관리상한", true, true, false, 130, idxColumnCount++);

            //gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "APPROVAL_TYPE", "승인여부", false, false, true, 80, idxColumnCount++);
            //gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "DATA_TYPE_ID", "데이터타입 ID", true, true, false, 100, idxColumnCount++); //20190730 U1
            gridCol.ColumnEdit = reposDataType;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "DATA_TYPE_NAME", "데이터타입 명", true, false, false, 100, idxColumnCount++); //20190730 U1
            
            //2020-06-26 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
            //SPEC 정보 (SPC002100)리스트 컬럼 삭제
            //gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "AUTOGET_YN", "자동여부", true, true, false, 80, idxColumnCount++);
            //gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "ISDOOSAN_ITEM", "HD항목", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "USE_YN", "사용여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "GOODSINSPECT_ID", "인덱스키", false, true, false, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "IS_SENT", "전송결과", false, true, false, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "INSERT_DT", "입력일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "INSERT_USERNAME", "입력자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "UPDATE_DT", "수정일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "UPDATE_USERNAME", "수정자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "USENCHANGED_DT", "종료일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGodsInsp, "USENCHANGED_USERNAME", "종료자", true, false, false, 80, idxColumnCount++);

            // 그리드 기본세팅
            base.InitGrid(this.gridGodsInsp, "CUD_CHAR", true);
        }
        /// <summary>
        /// 정성/정량 구분 변경시 자동 Default값 설정하기위한 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public override void gView_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            base.gView_CellValueChanging(sender, e);

            if (e.RowHandle != DevExpress.XtraGrid.GridControl.AutoFilterRowHandle)
            {
                GridView gView = sender as GridView;

                string sCud_Char = gView.GetFocusedRowCellValue("CUD_CHAR").ToString();
                string IsDoosan = gView.GetFocusedRowCellValue("ISDOOSAN_ITEM").ToString();
                string quaType = gView.GetFocusedRowCellValue("QUA_TYPE").ToString();
                // L : 정성, N : 정량
                if (e.RowHandle >= 0 && e.Column.FieldName == "QUA_TYPE")
                {
                    if (e.Value.ToString().Trim().Equals("L"))
                    {
                        MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord(" 정성 스펙의 차트종류는 P차트 \r\n 데이터타입은 합불판정으로 고정됩니다."));
                        gView.SetRowCellValue(e.RowHandle, "CHARTCODE", "p");
                        gView.SetRowCellValue(e.RowHandle, "DATA_TYPE_ID", "dtChoice");
                        gView.SetRowCellValue(e.RowHandle, "OPL_YN", "N");
                        gView.SetRowCellValue(e.RowHandle, "CP_CPK_USE", "Ppk");
                        gView.SetRowCellValue(e.RowHandle, "SAMPLESIZE", "1");

                        gView.SetRowCellValue(e.RowHandle, "SPEC", MultiLanguageInfo.Info.GetTranslatedWord("정성스펙 기본값 (0~1)"));
                        gView.SetRowCellValue(e.RowHandle, "SPEC_LOWER", "0");
                        gView.SetRowCellValue(e.RowHandle, "SPEC_MID", "0.5");
                        gView.SetRowCellValue(e.RowHandle, "SPEC_UPPER", "1");
                    }
                    else if (e.Value.ToString().Trim().Equals("N"))
                    {
                        MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord(" 정량 스펙의 차트종류는 xrs차트로 고정됩니다."));
                        gView.SetRowCellValue(e.RowHandle, "CHARTCODE", "xrs");
                        gView.SetRowCellValue(e.RowHandle, "DATA_TYPE_ID", "dtNormal");
                        gView.SetRowCellValue(e.RowHandle, "OPL_YN", "N");
                        gView.SetRowCellValue(e.RowHandle, "CP_CPK_USE", "Cpk");
                        gView.SetRowCellValue(e.RowHandle, "SAMPLESIZE", "1");

                        gView.SetRowCellValue(e.RowHandle, "SPEC", null);
                        gView.SetRowCellValue(e.RowHandle, "SPEC_LOWER", null);
                        gView.SetRowCellValue(e.RowHandle, "SPEC_MID", null);
                        gView.SetRowCellValue(e.RowHandle, "SPEC_UPPER", null);
                    }

                    gView.RefreshData();
                    gView.UpdateCurrentRow();

                    //string ss = gView.GetRowCellValue(e.RowHandle, "CP_CPK_USE").ToString();
                }
            }
        }

        // 특정 셀에 대해서 수정불가 기능 추가
        public override void gView_ShowingEditor(object sender, System.ComponentModel.CancelEventArgs e)
        {
            base.gView_ShowingEditor(sender, e);

            GridView gView = (GridView)sender;
            string sCud_Char = gView.GetFocusedRowCellValue("CUD_CHAR").ToString();
            string IsDoosan = gView.GetFocusedRowCellValue("ISDOOSAN_ITEM").ToString();
            string quaType = gView.GetFocusedRowCellValue("QUA_TYPE").ToString();
            
            string filedName = "";

            try
            {
                filedName = gView.FocusedColumn.FieldName;
                if (sCud_Char.Equals("U") || sCud_Char.Equals("C"))
                {
                    switch (filedName)
                    {
                        //case "QUA_TYPE":
                        case "CHARTCODE":
                            if (quaType.Equals("N"))
                            {
                                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord(" 정량일때 차트종류는 xrs차트 고정으로 수정불가 항목 입니다."));
                                GridColumnValue("CHARTCODE", "xrs");
                                GridColumnValue("DATA_TYPE_ID", "dtNormal");
                                e.Cancel = true;
                            }
                            else if (quaType.Equals("L"))
                            {
                                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord(" 정성일때 차트종류는 p차트 고정으로 수정불가 항목 입니다."));
                                GridColumnValue("CHARTCODE", "p");
                                GridColumnValue("DATA_TYPE_ID", "dtChoice");
                                e.Cancel = true;
                            }
                            break;

                        case "SAMPLESIZE":
                            MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord(" SAMPLE SIZE : 1 고정으로 수정불가 항목 입니다."));
                            GridColumnValue("SAMPLESIZE", "1");
                            e.Cancel = true;

                            break;

                        case "DATA_TYPE_ID":
                            if (quaType.Equals("L"))
                            {
                                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord(" 정성일때 데이터타입은 합불판정 고정으로 수정불가 항목 입니다."));
                                GridColumnValue("DATA_TYPE_ID", "dtChoice");
                                e.Cancel = true;
                            }
                            break;
                        //case "CP_CPK_USE":
                        //    if (quaType.Equals("L"))
                        //    {
                        //        MessageBox.Show(" 정성일때 공정능력은 Ppk 고정으로 수정불가 항목 입니다.");
                        //        GridColumnValue("CP_CPK_USE", "Ppk");
                        //        e.Cancel = true;
                        //    }
                        //    else if (quaType.Equals("N"))
                        //    {
                        //        MessageBox.Show(" 정량일때 공정능력은 Cpk 고정으로 수정불가 항목 입니다.");
                        //        GridColumnValue("CP_CPK_USE", "Cpk");
                        //        e.Cancel = true;
                        //    }
                        //    break;
                        case "ISDOOSAN_ITEM":
                            GridColumnValue("SAMPLESIZE", "1");

                            if (quaType.Equals("N"))
                            {
                                GridColumnValue("CHARTCODE", "xrs");
                                GridColumnValue("DATA_TYPE_ID", "dtNormal");
                            }
                            else if (quaType.Equals("L"))
                            {
                                GridColumnValue("CHARTCODE", "p");
                                GridColumnValue("DATA_TYPE_ID", "dtChoice");
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {

            }

        }

        public override void mnuInsertRows_Click(object sender, EventArgs e)
        {
            base.mnuInsertRows_Click(sender, e);
            GridColumnValue("SAMPLESIZE", "1");
        }

        public override void mnuInsertRow_Click(object sender, EventArgs e)
        {
            base.mnuInsertRow_Click(sender, e);
            GridColumnValue("SAMPLESIZE", "1");
        }

        public override void mnuAddRows_Click(object sender, EventArgs e)
        {
            base.mnuAddRows_Click(sender, e);
            GridColumnValue("SAMPLESIZE", "1");
        }

        public override void mnuAddRow_Click(object sender, EventArgs e)
        {
            base.mnuAddRow_Click(sender, e);
            GridColumnValue("SAMPLESIZE", "1");
        }

        // 20200205 그리드가 추가 되었을 때 입력상태값이 C인 행은 특정컬럼에 특정디폴트 값을 넣기 위해 추가
        private void GridColumnValue(string strColumn, object value)
        {
            DataTable dtGrid = (DataTable)gridGodsInsp.DataSource;

            foreach (DataRow dr in dtGrid.Rows)
            {
                if(dr["CUD_CHAR"].ToString() == "C" || dr["CUD_CHAR"].ToString() == "U")
                {
                    dr[strColumn] = value;
                }
            }
        }

        private void reposHQ_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("HQ", "HQ_NAME", this.gridGodsInsp, gv, reposHQ, e);

            if (e.AcceptValue)
            {
                // HQ 바뀌면 HQUNIT 초기화
                gv.SetFocusedRowCellValue("HQUNIT", null);
                gv.SetFocusedRowCellValue("HQUNIT_NAME", null);

                gv.CloseEditor();
                gv.UpdateCurrentRow();
            }
        }

        private void reposHQUNIT_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("HQUNIT", "HQUNIT_NAME", this.gridGodsInsp, gv, reposHQUNIT, e);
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
        
        private void reposCpCpk_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("CP_CPK_USE", "CPCPK_NAME", this.gridGodsInsp, gv, reposCpCpk, e);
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

        private void reposUnit_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("UNIT", "UNIT_NAME", this.gridGodsInsp, gv, reposUnit, e);
        }

        private void reposDataType_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e) //20190730 U1
        {
            GridView gv = (GridView)this.gridGodsInsp.MainView;
            XGridUtils.lookupEditCloseUp("DATA_TYPE_ID", "DATA_TYPE_NAME", this.gridGodsInsp, gv, reposDataType, e);
        }

        #region 툴바버튼
        // 조회
        public override void doQuery()
        {
            DataTable dtGodsInsp = Query.Instance.GetGoodsInspectList(strLang: MultiLanguageInfo.GetNameField(UserInfo.UserLang));
            this.gridGodsInsp.DataSource = dtGodsInsp;
            this.viewGodsInsp.BestFitColumns();
        }

        private int checkSelectInput(DataRow row)
        {
            try
            {
                string datatype = row["DATA_TYPE_ID"].ToString();

                if (!datatype.Equals(DataInfo.DataTypeSelect)) return 1;

                string strSpecLower = row["SPEC_LOWER"].ToString();
                string strSpecUpper = row["SPEC_UPPER"].ToString();

                string strLowerCut = row["CUT_LOWER"].ToString();
                string strUpperCut = row["CUT_UPPER"].ToString();

                double dSpecLower = 0;
                double dSpecUpper = 0;
                double dLowerCut = 0;
                double dUpperCut = 0;

                //double limit = 0.1;
                double limitS = 0.045;
                double limitE = 0.1;

                if (!string.IsNullOrEmpty(strSpecLower) && !string.IsNullOrEmpty(strLowerCut))
                {
                    double.TryParse(strSpecLower, out dSpecLower);
                    double.TryParse(strLowerCut, out dLowerCut);

                    double diff = Math.Abs(dLowerCut - dSpecLower);

                    //if (diff > (dSpecLower * limit))
                    //{
                    //    return -1;
                    //}

                    if (diff > (dSpecLower * limitE))
                    {
                        return -1;
                    }

                    if(diff < (dSpecLower * limitS))
                    {
                        return -1;
                    }
                }

                if (!string.IsNullOrEmpty(strSpecUpper) && !string.IsNullOrEmpty(strUpperCut))
                {
                    double.TryParse(strSpecUpper, out dSpecUpper);
                    double.TryParse(strUpperCut, out dUpperCut);

                    double diff = Math.Abs(dUpperCut - dSpecUpper);

                    //if (diff > (dSpecUpper * limit))
                    //{
                    //    return -2;
                    //}

                    if (diff > (dSpecUpper * limitE))
                    {
                        return -2;
                    }

                    if (diff < (dSpecUpper * limitS))
                    {
                        return -2;
                    }
                }

                return 1;
            }
            catch(Exception ex)
            {
                return 1;
            }
        }

        // 저장
        public override void doSave()
        {
            DataTable dtGodsInsp = this.gridGodsInsp.DataSource as DataTable;
            if (dtGodsInsp != null)
            {
                string msg = string.Empty;

                int rst = 1;

                foreach (DataRow dr in dtGodsInsp.Rows)
                {
                    switch (dr["CUD_CHAR"].ToString())
                    {
                        case "C":

                            // 데이터타입이 dtSelect인 경우에만 발생
                            // 그외에는 return 1
                            rst = checkSelectInput(dr);

                            if (rst < 0)
                            {
                                //MessageBox.Show("선택 입력의 경우, 최소(선택입력) 또는 최대(선택입력)의 값을 스펙의 10% 이내로 설정해 주세요.");
                                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("선택 입력의 경우, 최소(선택입력) 또는 최대(선택입력)의 값을 스펙의 4.5% ~ 10% 이내로 설정해 주세요."));
                                return;
                            }

                            //2020-07-06 
                            //"DATA_TYPE_ID", "데이터타입" 컬럼을 LUKUP 표시,  기본값 dtNormal
                            if (dr["DATA_TYPE_ID"].ToString().Trim().Equals(""))
                                dr["DATA_TYPE_ID"] = "dtNormal";

                            // N : 정량 , L : 정성
                            if (dr["QUA_TYPE"].ToString().Trim().Equals("N"))
                            {
                                if (dr["ISDOOSAN_ITEM"].ToString().Trim().Equals("Y"))
                                {
                                    dr["SAMPLESIZE"] = "1";
                                    dr["CHARTCODE"] = "xrs";
                                    dr["CP_CPK_USE"] = "Cpk";
                                }
                            }
                            else if (dr["QUA_TYPE"].ToString().Trim().Equals("L"))
                            {
                                dr["SAMPLESIZE"] = "1";
                                dr["CHARTCODE"] = "p";
                                dr["CP_CPK_USE"] = "Ppk";
                                dr["DATA_TYPE_ID"] = "dtChoice";

                                if (string.IsNullOrEmpty(dr["SPEC_LOWER"].ToString()))
                                {
                                    dr["SPEC_LOWER"] = "0";
                                }

                                if (string.IsNullOrEmpty(dr["SPEC_MID"].ToString()))
                                {
                                    dr["SPEC_MID"] = "0.5";
                                }

                                if (string.IsNullOrEmpty(dr["SPEC_UPPER"].ToString()))
                                {
                                    dr["SPEC_UPPER"] = "1";
                                }
                            }

                            this.doInsert(dr);
                            SaveSpecApproval(dr, "SPEC");
                            break;

                        case "U":

                            // 데이터타입이 dtSelect인 경우에만 발생
                            // 그외에는 return 1
                            rst = checkSelectInput(dr);

                            if (rst < 0)
                            {
                                //MessageBox.Show("선택 입력의 경우, 최소(선택입력) 또는 최대(선택입력)의 값을 스펙의 10% 이내로 설정해 주세요.");
                                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("선택 입력의 경우, 최소(선택입력) 또는 최대(선택입력)의 값을 스펙의 4.5% ~ 10% 이내로 설정해 주세요."));
                                return;
                            }

                            //2020-07-06 
                            //"DATA_TYPE_ID", "데이터타입" 컬럼을 LUKUP 표시,  기본값 dtNormal
                            if (dr["DATA_TYPE_ID"].ToString().Trim().Equals(""))
                                dr["DATA_TYPE_ID"] = "dtNormal";

                            // N : 정량 , L : 정성
                            if (dr["QUA_TYPE"].ToString().Trim().Equals("N"))
                            {
                                if (dr["ISDOOSAN_ITEM"].ToString().Trim().Equals("Y"))
                                {
                                    dr["SAMPLESIZE"] = "1";
                                    dr["CHARTCODE"] = "xrs";
                                    dr["CP_CPK_USE"] = "Cpk";
                                }
                            }
                            else if (dr["QUA_TYPE"].ToString().Trim().Equals("L"))
                            {
                                dr["SAMPLESIZE"] = "1";
                                dr["CHARTCODE"] = "p";
                                dr["CP_CPK_USE"] = "Ppk";
                                dr["DATA_TYPE_ID"] = "dtChoice";

                                if (string.IsNullOrEmpty(dr["SPEC_LOWER"].ToString()))
                                {
                                    dr["SPEC_LOWER"] = "0";
                                }

                                if (string.IsNullOrEmpty(dr["SPEC_MID"].ToString()))
                                {
                                    dr["SPEC_MID"] = "0.5";
                                }

                                if (string.IsNullOrEmpty(dr["SPEC_UPPER"].ToString()))
                                {
                                    dr["SPEC_UPPER"] = "1";
                                }
                            }
                            string beforeLSL = dr[dtGodsInsp.Columns["SPEC_LOWER"], DataRowVersion.Original].ToString();
                            string afterLSL = dr[dtGodsInsp.Columns["SPEC_LOWER"], DataRowVersion.Current].ToString();

                            string beforeSL = dr[dtGodsInsp.Columns["SPEC_MID"], DataRowVersion.Original].ToString();
                            string afterSL = dr[dtGodsInsp.Columns["SPEC_MID"], DataRowVersion.Current].ToString();

                            string beforeUSL = dr[dtGodsInsp.Columns["SPEC_UPPER"], DataRowVersion.Original].ToString();
                            string afterUSL = dr[dtGodsInsp.Columns["SPEC_UPPER"], DataRowVersion.Current].ToString();

                            //2020-12-08
                            //Excel upload시 메세지 지속적인 출력으로 제외함
                            //if (!beforeLSL.Equals(afterLSL) || !beforeSL.Equals(afterSL) || !beforeUSL.Equals(afterUSL))
                            //{
                            //    if(dr["OPL_YN"].ToString().Equals("Y"))
                            //    {
                            //        DialogResult result = MessageBox.Show("스펙 정보가 수정되었습니다. 고정성 관리선을 수정하시겠습니까?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                            //        if (result == DialogResult.No) return;
                            //    }
                            //}

                            this.doUpdate(dr);
                            SaveSpecApproval(dr, "SPEC");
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
                DialogResult dResult = MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("정말로 데이터를 삭제하시겠습니까?"), this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("먼저 조회를 한 후에 업로드를 해야합니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        if (string.IsNullOrEmpty(dr["회사"].ToString()) || string.IsNullOrEmpty(dr["본부"].ToString()) || string.IsNullOrEmpty(dr["공장ID"].ToString()) || string.IsNullOrEmpty(dr["설비ID"].ToString()) || string.IsNullOrEmpty(dr["공정ID"].ToString()) || string.IsNullOrEmpty(dr["품번"].ToString()) || string.IsNullOrEmpty(dr["항목ID"].ToString()))
                        {
                            continue;
                        }

                        DataRow newDR;

                        try
                        {
                            DataRow[] drs = ((DataTable)gridGodsInsp.DataSource).Select(string.Format(@"HQ = '{5}' AND HQUNIT = '{6}' AND FACT_ID = '{0}' AND LINE_ID = '{1}' AND PROC_ID = '{2}' AND GODS_ID = '{3}' AND INSP_ID = '{4}'", dr["공장ID"].ToString(), dr["설비ID"].ToString(), dr["공정ID"].ToString(), dr["품번"].ToString(), dr["항목ID"].ToString(), dr["회사"].ToString(), dr["본부"].ToString()));
                            if (drs.Length > 0)
                            {
                                newDR = drs[0];
                                newDR["CUD_CHAR"] = "U";
                            }
                            else
                            {
                                newDR = ((DataTable)gridGodsInsp.DataSource).NewRow();
                                newDR["CUD_CHAR"] = "C";
                                newDR["HQ"] = dr["회사"];
                                newDR["HQUNIT"] = dr["본부"];
                                newDR["FACT_ID"] = dr["공장ID"];
                                newDR["LINE_ID"] = dr["설비ID"];
                                newDR["PROC_ID"] = dr["공정ID"];
                                newDR["GODS_ID"] = dr["품번"];
                                newDR["INSP_ID"] = dr["항목ID"];
                            }

                            if (dr["정성/정량"].ToString().Equals("정성") || dr["항목명"].ToString().Replace(" ", "").Equals("외관검사"))
                            {
                                newDR["QUA_TYPE"] = "L";//정성
                                newDR["CHARTCODE"] = "p";
                                newDR["CP_CPK_USE"] = "Ppk";
                                newDR["DATA_TYPE_ID"] = "dtChoice";
                            }
                            else
                            {
                                newDR["QUA_TYPE"] = "N";//정량
                                newDR["SAMPLESIZE"] = string.IsNullOrEmpty(dr["샘플사이즈"].ToString()) ? DBNull.Value : dr["샘플사이즈"];
                                newDR["CP_CPK_USE"] = "Cpk";

                                if (!string.IsNullOrEmpty(dr["데이터타입 ID"].ToString()))
                                {
                                    newDR["DATA_TYPE_ID"] = dr["데이터타입 ID"].ToString();
                                }
                                else
                                {
                                    newDR["DATA_TYPE_ID"] = "dtNormal";
                                }

                                int samplesize = 0;
                                int.TryParse(dr["샘플사이즈"].ToString(), out samplesize);

                                if (samplesize > 1)
                                {
                                    newDR["CHARTCODE"] = "xbarr";
                                }
                                else if (samplesize == 1)
                                {
                                    newDR["CHARTCODE"] = "xrs";
                                }
                            }

                            //2021-01-21 김성남 부장님 지시
                            //품번 : SPC002050 : Divion 추가
                            //spec 정보 : SPC002100: Cp / Cpk 추가
                            //Excel Upload 에서 추가 요청 드립니다.

                            //if (!string.IsNullOrEmpty(dr["공정능력 코드"].ToString()))
                            //{
                            //    newDR["CP_CPK_USE"] = dr["공정능력 코드"];

                            //    //if (string.IsNullOrEmpty(dr["공정능력"].ToString()))
                            //    //{
                            //    //    object strCpCpkName = reposCpCpk.GetDisplayValueByKeyValue(dr["공정능력 코드"].ToString());
                            //    //    if (strCpCpkName != null)
                            //    //        newDR["CPCPK_NAME"] = strCpCpkName.ToString();
                            //    //}
                            //}

                            //2021-01-21 김성남 부장님 지시
                            //품번 : SPC002050 : Divion 추가
                            //spec 정보 : SPC002100: Cp / Cpk 추가
                            //Excel Upload 에서 추가 요청 드립니다.
                            //if (!string.IsNullOrEmpty(dr["공정능력"].ToString()))
                            //{
                            //    newDR["CPCPK_NAME"] = dr["공정능력"];

                            //    if (string.IsNullOrEmpty(dr["공정능력 코드"].ToString()))
                            //    {
                            //        object strCpCpkName = reposCpCpk.GetKeyValueByDisplayText(dr["공정능력"].ToString());
                            //        if (strCpCpkName != null)
                            //            newDR["CP_CPK_USE"] = strCpCpkName.ToString();
                            //    }
                            //}

                            if (!string.IsNullOrEmpty(dr["단위ID"].ToString()))
                            {
                                newDR["UNIT"] = dr["단위ID"].ToString();
                            }

                            if (!string.IsNullOrEmpty(dr["검사규격"].ToString()))
                            {
                                newDR["SPEC"] = dr["검사규격"].ToString();
                            }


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

                            newDR["AUTOCHANGE_YN"] = "Y";
                            newDR["USE_YN"] = string.IsNullOrEmpty(dr["사용여부"].ToString()) ? "Y" : dr["사용여부"].ToString();

                            newDR["ISDOOSAN_ITEM"] = dr["HD항목"].ToString();

                            newDR["OPL_YN"] = string.IsNullOrEmpty(dr["고정성 관리선 여부"].ToString()) ? "N" : dr["고정성 관리선 여부"].ToString();

                            isDouble = double.TryParse(dr["고정성 관리하한"].ToString(), out tmpValue);
                            if (isDouble)
                            {
                                newDR["LOPL"] = tmpValue;
                            }
                            else
                            {
                                newDR["LOPL"] = DBNull.Value;
                            }

                            isDouble = double.TryParse(dr["고정성 관리중앙"].ToString(), out tmpValue);
                            if (isDouble)
                            {
                                newDR["OPL"] = tmpValue;
                            }
                            else
                            {
                                newDR["OPL"] = DBNull.Value;
                            }

                            isDouble = double.TryParse(dr["고정성 관리상한"].ToString(), out tmpValue);
                            if (isDouble)
                            {
                                newDR["UOPL"] = tmpValue;
                            }
                            else
                            {
                                newDR["UOPL"] = DBNull.Value;
                            }

                            try  // 전부 추가 
                            {
                                isDouble = double.TryParse(dr["고정성 SUB 관리하한"].ToString(), out tmpValue);
                                if (isDouble)
                                {
                                    newDR["RLOPL"] = tmpValue;
                                }
                                else
                                {
                                    newDR["RLOPL"] = DBNull.Value;
                                }
                            } catch
                            {
                                newDR["RLOPL"] = DBNull.Value;
                            }

                            isDouble = double.TryParse(dr["고정성 SUB 관리중앙"].ToString(), out tmpValue);
                            if (isDouble)
                            {
                                newDR["ROPL"] = tmpValue;
                            }
                            else
                            {
                                newDR["ROPL"] = DBNull.Value;
                            }

                            isDouble = double.TryParse(dr["고정성 SUB 관리상한"].ToString(), out tmpValue);
                            if (isDouble)
                            {
                                newDR["RUOPL"] = tmpValue;
                            }
                            else
                            {
                                newDR["RUOPL"] = DBNull.Value;
                            }

                            //2020-12-08 추가
                            isDouble = double.TryParse(dr["최소(선택입력)"].ToString(), out tmpValue);
                            if (isDouble)
                            {
                                newDR["CUT_LOWER"] = tmpValue;
                            }
                            else
                            {
                                newDR["CUT_LOWER"] = DBNull.Value;
                            }

                            //2020-12-08 추가
                            isDouble = double.TryParse(dr["최대(선택입력)"].ToString(), out tmpValue);
                            if (isDouble)
                            {
                                newDR["CUT_UPPER"] = tmpValue;
                            }
                            else
                            {
                                newDR["CUT_UPPER"] = DBNull.Value;
                            }


                            

                            if (!newDR["CUD_CHAR"].ToString().Equals("U"))
                            {
                                ((DataTable)gridGodsInsp.DataSource).Rows.Add(newDR);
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

        #endregion

        #region 일반함수
        private void SaveSpecApproval(DataRow dr, string strType)
        {
            string strHQ = dr["HQ"].ToString();
            string strHQUNIT = dr["HQUNIT"].ToString();
            string strFactId = dr["FACT_ID"].ToString();
            string strProcId = dr["PROC_ID"].ToString();
            string strLineId = dr["LINE_ID"].ToString();
            string strGodsId = dr["GODS_ID"].ToString();
            string strInspId = dr["INSP_ID"].ToString();

            try
            {
                Query.Instance.InsertSpecApproval(strHQ, strHQUNIT, strFactId, strProcId, strGodsId, strLineId, strInspId, strType);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        #endregion

        private void reposHQUNIT_QueryPopUp(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var gv = gridGodsInsp.MainView as GridView;
            if (gv == null) return;

            var editor = sender as LookUpEdit;
            if (editor == null) return;

            var hq = gv.GetFocusedRowCellValue("HQ")?.ToString();

            // HQ 기준 HQUNIT 목록 (필요시 전체 받아와서 DataView.Filter 도 가능)
            var dt = Query.Instance.GetHQUnitList(hq); // HQ별 조회 메서드 하나 추가

            editor.Properties.DataSource = dt;
            editor.Properties.DisplayMember = "HQUNIT";
            editor.Properties.ValueMember = "HQUNIT";
            editor.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
        }
        //
    }   // end of class

}   // end of namespace
