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
    // 단위공정 관리
    public partial class SPC002060 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        //clsRabbitMQ rabbitMq;

        // 생성자
        public SPC002060()
        {
            InitializeComponent();
            this.initGrid();
        }

        // DB연결이 필요한 세팅은 Load에서
        private void SPC002060_Load(object sender, EventArgs e)
        {
            initInform();

            LoadCommonInfo();

            // 쿼리
            this.doQuery();
        }
        private void initInform()
        {
            lblInform.Text = @"※ 해당 공정 ID는 P로 시작되는 코드입니다. 추가시, 자동채번됩니다.";
        }

        private void initGrid()
        {
            // 정보
            int idxColumnCount = 0;

            // 리포지토리 설정
            RepositoryItemRadioGroup reposYN = new RepositoryItemRadioGroup();
            reposYN.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("Y", "Y"),
                        new DevExpress.XtraEditors.Controls.RadioGroupItem("N", "N")});
            reposYN.Name = "reposYN";
            this.gridProcess.RepositoryItems.Add(reposYN);

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridProcess, null);

            // 텍스트 컬럼
            //2020-07-17 김성남 부장님 지시
            //공정 ID 수정가능하게 변경
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "PROC_ID", "공정ID", true, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "SEQ", "공정순서", false, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "P_PROC_ID", "상위공정", false, true, false, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "NAME_K", "공정명_한국어", true, true, false, 150, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "NAME_E", "공정명_영어", true, true, false, 150, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "NAME_C", "공정명_중국어", true, true, false, 150, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "LEAF_YN", "단말공정 여부", false, true, false, 100, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "INFORMATION", "비고", true, true, false, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "EXCELUPLOAD_YN", "엑셀업로드 여부", false, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "ISDOOSAN_ITEM", "HD항목", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;


            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "USE_YN", "사용 여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "INDEX_KEY", "인덱스키", false, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "IS_SENT", "전송결과", false, true, false, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "INSERT_DT", "입력일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "INSERT_USERNAME", "입력자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "UPDATE_DT", "수정일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "UPDATE_USERNAME", "수정자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "USENCHANGED_DT", "종료일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridProcess, "USENCHANGED_USERNAME", "종료자", true, false, false, 80, idxColumnCount++);

            // 그리드 기본세팅
            base.InitGrid(this.gridProcess, "CUD_CHAR", true);
            this.viewProcess = (GridView)this.gridProcess.MainView;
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
                        case "PROC_ID":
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
            DataTable dtProcess = Query.Instance.GetProcessExt();

            this.gridProcess.DataSource = dtProcess;
            this.viewProcess.BestFitColumns();
        }

        // 저장
        public override void doSave()
        {
            DataTable dtProcess = this.gridProcess.DataSource as DataTable;
            if (dtProcess != null)
            {
                foreach (DataRow dr in dtProcess.Rows)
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
            //if (string.IsNullOrEmpty(dr["PROC_ID"].ToString())) return;
            string strUseYn = string.IsNullOrEmpty(dr["USE_YN"].ToString()) ? "Y" : dr["USE_YN"].ToString();
            string strExcelUploadYn = string.IsNullOrEmpty(dr["EXCELUPLOAD_YN"].ToString()) ? "N" : dr["EXCELUPLOAD_YN"].ToString();

            string strQuery = $@"
DECLARE @PROC_ID VARCHAR(20)
DECLARE @CNT INT

DECLARE @SUBSTR VARCHAR(20)

SELECT @CNT = (COUNT(*) + 1) FROM TBL_COM_PROCESS

SELECT @SUBSTR = CONVERT(VARCHAR, @CNT)

SELECT @PROC_ID = 'P' + REPLICATE('0', 3 - LEN(@SUBSTR)) + @SUBSTR

INSERT INTO TBL_COM_PROCESS 
(
    PROC_ID, SEQ, P_PROC_ID, NAME_K, NAME_E, NAME_C, LEAF_YN, 
    INFORMATION, INSERT_DT, INSERT_USERID, USE_YN, EXCELUPLOAD_YN, ISDOOSAN_ITEM, IS_SENT, CRUD
)
VALUES 
(
	@PROC_ID, '1', '', '{dr["NAME_K"].ToString()}', '{dr["NAME_E"].ToString()}', '{dr["NAME_C"].ToString()}', 'Y',
    '{dr["INFORMATION"].ToString()}', GETDATE(), '{UserInfo.UserID}', '{strUseYn}', '{strExcelUploadYn}', '{dr["ISDOOSAN_ITEM"].ToString()}', 'N', 'C'
) ";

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
            string strQuery = $@"
DECLARE @NEWUSEYN CHAR(1)
DECLARE @CURUSEYN CHAR(1)
DECLARE @CURDATE DATETIME

SELECT @NEWUSEYN = '{dr["USE_YN"].ToString()}'

SELECT @CURUSEYN = USE_YN 
FROM TBL_COM_PROCESS
WHERE PROC_ID = '{dr["PROC_ID"].ToString()}'

SELECT @CURDATE = GETDATE()

IF @NEWUSEYN = 'N' AND ISNULL(@CURUSEYN, 'N') = 'Y'
BEGIN
    UPDATE TBL_COM_PROCESS 
    SET USENCHANGED_DT = @CURDATE
        , USENCHANGED_USERID = '{UserInfo.UserID}'
    WHERE PROC_ID = '{dr["PROC_ID"].ToString()}' 
END
ELSE IF @NEWUSEYN = 'Y'
BEGIN
    UPDATE TBL_COM_PROCESS 
    SET USENCHANGED_DT = NULL
        , USENCHANGED_USERID = NULL
    WHERE PROC_ID = '{dr["PROC_ID"].ToString()}' 
END

UPDATE TBL_COM_PROCESS 
SET SEQ = '{dr["SEQ"].ToString()}'
    , P_PROC_ID = '{dr["P_PROC_ID"].ToString()}'
    , NAME_K = '{dr["NAME_K"].ToString()}'
    , NAME_E = '{dr["NAME_E"].ToString()}'
    , NAME_C = '{dr["NAME_C"].ToString()}'
    , LEAF_YN = 'Y'
    , INFORMATION = '{dr["INFORMATION"].ToString()}'
    , USE_YN = '{dr["USE_YN"].ToString()}'
    , UPDATE_DT = @CURDATE
    , UPDATE_USERID = '{UserInfo.UserID}'
    , EXCELUPLOAD_YN = '{dr["EXCELUPLOAD_YN"].ToString()}'
    , ISDOOSAN_ITEM = '{dr["ISDOOSAN_ITEM"].ToString()}'
    , IS_SENT = 'N'
    , CRUD = CASE WHEN ISNULL(CRUD, '') = '' THEN 'U' ELSE CRUD END
WHERE PROC_ID = '{dr["PROC_ID"].ToString()}' 
";

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        // 삭제
        public override void doDelete()
        {
            DataTable dtProcess = this.gridProcess.DataSource as DataTable;
            if (dtProcess != null)
            {
                DialogResult dResult = MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("정말로 데이터를 삭제하시겠습니까?"), this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dResult == System.Windows.Forms.DialogResult.Yes)
                {
                    syncProcessInfo();

                    foreach (DataRow dr in dtProcess.Rows)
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
            string strQuery = string.Format(@"
DELETE FROM TBL_COM_PROCESSFLOW WHERE PROC_ID = '{0}'
DELETE FROM TBL_COM_PROCESS WHERE PROC_ID = '{0}'
", dr["PROC_ID"].ToString());

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        // 엑셀다운로드
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewProcess, this.Text);
        }

        // 엑셀업로드
        public override void doUpload()
        {
            if ((DataTable)this.gridProcess.DataSource == null)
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

                    foreach (DataRow dr in dtFile.Rows)
                    {
                        if (string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("공정ID")].ToString()))
                        {
                            continue;
                        }

                        DataRow newDR;

                        try
                        {
                            DataRow[] drs = ((DataTable)gridProcess.DataSource).Select($@"PROC_ID = '{dr[MultiLanguageInfo.Info.GetTranslatedWord("공정ID")].ToString()}'");
                            if (drs.Length > 0)
                            {
                                newDR = drs[0];
                                newDR["CUD_CHAR"] = "U";
                                newDR["NAME_K"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("공정명_한국어")].ToString();
                                newDR["NAME_E"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("공정명_영어")].ToString();
                                newDR["NAME_C"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("공정명_중국어")].ToString();
                                newDR["INFORMATION"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("비고")].ToString();
                                newDR["ISDOOSAN_ITEM"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("HD항목")].ToString();
                                newDR["USE_YN"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("사용 여부")].ToString();
                            }
                            else
                            {
                                newDR = ((DataTable)gridProcess.DataSource).NewRow();

                                newDR["CUD_CHAR"] = "C";
                                newDR["PROC_ID"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("공정ID")].ToString();
                                newDR["NAME_K"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("공정명_한국어")].ToString();
                                newDR["NAME_E"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("공정명_영어")].ToString();
                                newDR["NAME_C"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("공정명_중국어")].ToString();
                                newDR["LEAF_YN"] = "Y";
                                newDR["INFORMATION"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("비고")].ToString();
                                newDR["ISDOOSAN_ITEM"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("HD항목")].ToString();
                                newDR["USE_YN"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("사용 여부")].ToString();

                                ((DataTable)gridProcess.DataSource).Rows.Add(newDR);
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
            DataTable dtProcess = this.gridProcess.DataSource as DataTable;

            DataTable resultDtData = new DataTable();

            try
            {
                DataRow[] drs = dtProcess.Select("ISDOOSAN_ITEM = 'Y' AND CUD_CHAR = 'D' AND ISNULL(IS_SENT, 'N') <> 'Y'");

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

        private void syncProcessInfo()
        {
            //DataTable dtData = GetDeleteTableForMQ();

            //if (dtData == null || dtData.Rows.Count == 0) return;

            //try
            //{
            //    //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_com_process");
            //    rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_com_process");

            //    string strColumnName = "idxKey";
            //    string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
            //    if (!string.IsNullOrEmpty(result))
            //    {
            //        Query.Instance.ResetMQProcessList(result);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }
        #endregion
    }   // end of class

}   // end of namesapce
