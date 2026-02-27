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
using Solva.Framework.DB;

namespace Customer.SPC.Setting
{
    // 항목관리
    public partial class SPC002090 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        //clsRabbitMQ rabbitMq;

        // 생성자
        public SPC002090()
        {
            InitializeComponent();
        }

        // DB연결이 필요한 세팅은 Load에서
        private void SPC002090_Load(object sender, EventArgs e)
        {
            initInform();

            LoadCommonInfo();

            // 조회
            this.initGrid();

            // 뷰설정
            this.viewInspect = this.gridInspect.MainView as GridView;

            // 조회
            this.doQuery();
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

            this.gridInspect.RepositoryItems.Add(reposYN);

            #endregion

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridInspect, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "INSP_ID", "항목ID", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "NAME_K", "항목명_한국어", true, true, false, 150, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "NAME_E", "항목명_영어", true, true, false, 150, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "NAME_C", "항목명_중국어", true, true, false, 150, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "ISDOOSAN_ITEM", "HD항목", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            // YesNo 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "USE_YN", "사용여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "INDEX_KEY", "인덱스키", false, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "IS_SENT", "전송결과", false, true, false, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "INSERT_DT", "입력일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "INSERT_USERNAME", "입력자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "UPDATE_DT", "수정일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "UPDATE_USERNAME", "수정자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "USENCHANGED_DT", "종료일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridInspect, "USENCHANGED_USERNAME", "종료자", true, false, false, 80, idxColumnCount++);

            // 그리드 기본세팅
            base.InitGrid(this.gridInspect, "CUD_CHAR", true);
        }
        public override void gView_ShowingEditor(object sender, System.ComponentModel.CancelEventArgs e)
        {
            base.gView_ShowingEditor(sender, e);

            GridView gView = (GridView)sender;
            string sCud_Char = gView.GetFocusedRowCellValue("CUD_CHAR").ToString();

            string filedName = "";

            try
            {
                filedName = gView.FocusedColumn.FieldName;
                if (sCud_Char.Equals("U"))
                {
                    switch (filedName)
                    {
                        case "INSP_ID":
                            MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("수정불가 항목 입니다."));
                            e.Cancel = true;
                            break;
                    }
                }
                else if (sCud_Char.Equals("C"))
                {
                    //switch (filedName)
                    //{
                    //    case "SAMPLESIZE":
                    //        MessageBox.Show("수정불가 항목 입니다.");
                    //        e.Cancel = true;
                    //        break;
                    //}
                }
            }
            catch (Exception ex)
            {

            }

        }

        #region 툴바버튼

        // 조회
        public override void doQuery()
        {
            DataTable dtInspect = Query.Instance.GetInspectExt();

            this.gridInspect.DataSource = dtInspect;
            this.viewInspect.BestFitColumns();
        }

        // 저장
        public override void doSave()
        {
            DataTable dtInspect = this.gridInspect.DataSource as DataTable;
            if (dtInspect != null)
            {
                foreach (DataRow dr in dtInspect.Rows)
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
            // ID가 비어있으면 입력할 수 없도록
            //if (string.IsNullOrEmpty(dr["INSP_ID"].ToString())) return;
            string InspID = dr["INSP_ID"].ToString();
            string strQuery = "";

            if (InspID == "")
            { 
                    strQuery = $@"
                    DECLARE @INSP_ID VARCHAR(20)
                    DECLARE @CNT INT

                    DECLARE @SUBSTR VARCHAR(20)

                    SELECT @CNT = (COUNT(*) + 1) FROM TBL_SPC_INSPECT

                    SELECT @SUBSTR = CONVERT(VARCHAR, @CNT)

                    SELECT @INSP_ID = 'INS' + REPLICATE('0', 4 - LEN(@SUBSTR)) + @SUBSTR


                    INSERT INTO TBL_SPC_INSPECT 
                    (
                        INSP_ID, NAME_K, NAME_E, NAME_C, INSERT_DT, INSERT_USERID, USE_YN, ISDOOSAN_ITEM, IS_SENT, CRUD
                    )
                    VALUES 
                    (
	                    @INSP_ID, '{dr["NAME_K"].ToString()}', '{dr["NAME_E"].ToString()}', '{dr["NAME_C"].ToString()}', GETDATE(), '{UserInfo.UserID}', '{dr["USE_YN"].ToString()}', '{dr["ISDOOSAN_ITEM"].ToString()}', 'N', 'C'
                    ) 
                    ";
            }
            else
            {
                strQuery = $@"
                INSERT INTO TBL_SPC_INSPECT
                (
                    INSP_ID, NAME_K, NAME_E, NAME_C, INSERT_DT, INSERT_USERID, USE_YN, ISDOOSAN_ITEM, IS_SENT, CRUD
                    )
                    VALUES
                    (
                        '{InspID}', '{dr["NAME_K"].ToString()}', '{dr["NAME_E"].ToString()}', '{dr["NAME_C"].ToString()}', GETDATE(), '{UserInfo.UserID}', '{dr["USE_YN"].ToString()}', '{dr["ISDOOSAN_ITEM"].ToString()}', 'N', 'C'
                    )
                    ";
            }
        
            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch
            {
            }
        }

        // 수정
        private void doUpdate(DataRow dr)
        {
            string strUseYn = string.IsNullOrEmpty(dr["USE_YN"].ToString()) ? "Y" : dr["USE_YN"].ToString();

            string strQuery = $@"
DECLARE @NEWUSEYN CHAR(1)
DECLARE @CURUSEYN CHAR(1)
DECLARE @CURDATE DATETIME

SELECT @NEWUSEYN = '{dr["USE_YN"].ToString()}'

SELECT @CURUSEYN = USE_YN 
FROM TBL_SPC_INSPECT
WHERE INSP_ID = '{dr["INSP_ID"].ToString()}'

SELECT @CURDATE = GETDATE()

IF @NEWUSEYN = 'N' AND ISNULL(@CURUSEYN, 'N') = 'Y'
BEGIN
    UPDATE TBL_SPC_INSPECT 
    SET USENCHANGED_DT = @CURDATE
        , USENCHANGED_USERID = '{UserInfo.UserID}'
    WHERE INSP_ID = '{dr["INSP_ID"].ToString()}' 
END
ELSE IF @NEWUSEYN = 'Y'
BEGIN
    UPDATE TBL_SPC_INSPECT 
    SET USENCHANGED_DT = NULL
        , USENCHANGED_USERID = NULL
    WHERE INSP_ID = '{dr["INSP_ID"].ToString()}' 
END

UPDATE TBL_SPC_INSPECT 
SET NAME_K = '{dr["NAME_K"].ToString()}'
, NAME_E = '{dr["NAME_E"].ToString()}'
, NAME_C = '{dr["NAME_C"].ToString()}'
    , UPDATE_DT = @CURDATE
    , UPDATE_USERID = '{UserInfo.UserID}'
    , USE_YN = '{strUseYn}'
    , ISDOOSAN_ITEM = '{dr["ISDOOSAN_ITEM"].ToString()}'
    , IS_SENT = 'N'
    , CRUD = CASE WHEN ISNULL(CRUD, '') = '' THEN 'U' ELSE CRUD END
WHERE INSP_ID = '{dr["INSP_ID"].ToString()}' 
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

        // 삭제
        public override void doDelete()
        {
            DataTable dtInspect = this.gridInspect.DataSource as DataTable;
            if (dtInspect != null)
            {
                DialogResult dResult = MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("정말로 데이터를 삭제하시겠습니까?"), this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dResult == System.Windows.Forms.DialogResult.Yes)
                {
                    syncInspect();

                    foreach (DataRow dr in dtInspect.Rows)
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
            string strQuery = @"DELETE FROM TBL_SPC_INSPECT WHERE INSP_ID = '{0}' ";

            strQuery = string.Format(strQuery, dr["INSP_ID"].ToString());

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch
            {
            }
        }

        // 엑셀다운로드
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewInspect, this.Text);
        }

        // 엑셀업로드
        public override void doUpload()
        {
            if ((DataTable)this.gridInspect.DataSource == null)
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("먼저 조회를 한 후에 업로드를 해야합니다."), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 코드값 변환
            CodeUtils cu = new CodeUtils(this.DbHelper);

            List<string> xlsFile = ExcelUtils.OpenExcelFileDialogWin();

            if (xlsFile.Count > 0)
            {
                try
                {
                    DataTable dtFile = ExcelUtils.ExceltoTable(xlsFile);
                    if (dtFile.Rows.Count < 1) return;

                    foreach (DataRow dr in dtFile.Rows)
                    {
                        if (string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("항목ID")].ToString()))
                        {
                            continue;
                        }

                        DataRow newDR;

                        try
                        {
                            DataRow[] drs = ((DataTable)gridInspect.DataSource).Select($@"INSP_ID = '{dr[MultiLanguageInfo.Info.GetTranslatedWord("항목ID")].ToString()}'");
                            if (drs.Length > 0)
                            {
                                newDR = drs[0];
                                newDR["CUD_CHAR"] = "U";
                                newDR["NAME_K"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("항목명_한국어")];
                                newDR["NAME_E"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("항목명_영어")];
                                newDR["NAME_C"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("항목명_중국어")];
                                newDR["ISDOOSAN_ITEM"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("HD항목")];
                                newDR["USE_YN"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")];
                            }
                            else
                            {
                                newDR = ((DataTable)gridInspect.DataSource).NewRow();

                                newDR["CUD_CHAR"] = "C";
                                newDR["INSP_ID"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("항목ID")];
                                newDR["NAME_K"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("항목명_한국어")];
                                newDR["NAME_E"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("항목명_영어")];
                                newDR["NAME_C"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("항목명_중국어")];
                                newDR["ISDOOSAN_ITEM"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("HD항목")];
                                newDR["USE_YN"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")];

                                ((DataTable)gridInspect.DataSource).Rows.Add(newDR);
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

        // 프린트
        public override void doPrint()
        {
            // 구현범위 아님
        }

        #endregion

        #region 일반함수

        private void initInform()
        {
            lblInform.Text = @"※ 해당 항목 ID는 INS로 시작되는 코드입니다. 추가시, 자동채번됩니다.";
        }


        private void LoadCommonInfo()
        {
            //rabbitMq = new clsRabbitMQ
            //(
            //    _serverUrl: AppConfigHelper.readAppSetting("ServerUrl")
            //    , _businessNo: AppConfigHelper.readAppSetting("BusinessNo")
            //    , _serverHostNm: AppConfigHelper.readAppSetting("ServerHostName")
            //    , _serverPort: AppConfigHelper.readAppSetting("ServerPort")
            //    , _userName: AppConfigHelper.readAppSetting("UserName")
            //    , _password: AppConfigHelper.readAppSetting("Password")
            //);
        }

        private DataTable GetDeleteTableForMQ()
        {
            DataTable dtFactory = this.gridInspect.DataSource as DataTable;

            DataTable resultDtData = new DataTable();

            try
            {
                DataRow[] drs = dtFactory.Select("ISDOOSAN_ITEM = 'Y' AND CUD_CHAR = 'D' AND ISNULL(IS_SENT, 'N') <> 'Y'");

                if (drs == null || drs.Length == 0) return null;

                DataTable dtData = drs.CopyToDataTable();

                resultDtData = clsCommonFunction.GetDeleteTableForMQ(dtData, "INDEX_KEY", "idxKey", "D");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            return resultDtData;
        }

        private void syncInspect()
        {
            //DataTable dtData = GetDeleteTableForMQ();

            //if (dtData == null || dtData.Rows.Count == 0) return;

            //try
            //{
            //    //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_spc_inspect");
            //    rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_spc_inspect");

            //    string strColumnName = "idxKey";
            //    string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
            //    if (!string.IsNullOrEmpty(result))
            //    {
            //        Query.Instance.ResetMQInspectList(result);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }
        #endregion
    }   // end of class

}   // end of namespace
