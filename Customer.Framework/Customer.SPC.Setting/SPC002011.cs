using System.Data;
using System.Windows.Forms;
using Customer.Framework.Data;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Solva.Framework.Comm;
using Solva.Framework.Data;
using System;
using System.Collections.Generic;
using Solva.Framework.DB;

namespace Customer.SPC.Setting
{
    public partial class SPC002011 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        //clsRabbitMQ rabbitMq;

        // 생성자
        public SPC002011()
        {
            InitializeComponent();
        }

        // DB연결이 필요한 세팅은 Load에서
        private void SPC002010_Load(object sender, EventArgs e)
        {
            initInform();

            LoadCommonInfo();

            // 그리드 세팅
            this.initGrid();

            // 쿼리
            this.doQuery();
        }

        #region 그리드 세팅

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

            this.gridFactory.RepositoryItems.Add(reposYN);

            #endregion

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridFactory, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "LINE_ID", "설비", true, true, false, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "NAME_K", "설비명_한국어", true, true, false, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "NAME_E", "설비명_영어", true, true, false, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "NAME_C", "설비명_중국어", true, true, false, 200, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "ISDOOSAN_ITEM", "HD항목", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            // YesNo 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "USE_YN", "사용여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "INDEX_KEY", "인덱스키", false, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "IS_SENT", "전송결과", false, true, false, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "INSERT_DT", "입력일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "INSERT_USERNAME", "입력자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "UPDATE_DT", "수정일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "UPDATE_USERNAME", "수정자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "USENCHANGED_DT", "종료일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridFactory, "USENCHANGED_USERNAME", "종료자", true, false, false, 80, idxColumnCount++);

            // 그리드 기본세팅
            base.InitGrid(this.gridFactory, "CUD_CHAR", true);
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
                        case "LINE_ID":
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

        #endregion

        #region 툴바버튼

        // 조회
        public override void doQuery()
        {
            // 쿼리실행
            DataTable dtFactory = Query.Instance.GetLineExt();
            this.gridFactory.DataSource = dtFactory;
            ((GridView)this.gridFactory.MainView).BestFitColumns();
        }

        // 저장
        public override void doSave()
        {
            DataTable dtFactory = this.gridFactory.DataSource as DataTable;
            if (dtFactory != null)
            {
                foreach (DataRow dr in dtFactory.Rows)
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
            // 키값이 빈공간이면 처리하지 않는다.
            if (string.IsNullOrEmpty(dr["LINE_ID"].ToString().Trim())) return;

            string strQuery = @"
INSERT INTO TBL_COM_LINE 
(
    LINE_ID, NAME_K, NAME_E, NAME_C, INSERT_DT, INSERT_USERID, USE_YN, ISDOOSAN_ITEM, IS_SENT, CRUD
) 
VALUES ('{0}', '{1}', '{2}', '{3}', getdate(), '{4}', '{5}', '{6}', 'N', 'C')
";

            string strUseYn = string.IsNullOrEmpty(dr["USE_YN"].ToString()) ? "Y" : dr["USE_YN"].ToString();

            strQuery = string.Format(strQuery, dr["LINE_ID"].ToString(), dr["NAME_K"].ToString(), dr["NAME_E"].ToString(), dr["NAME_C"].ToString(), 
                UserInfo.UserID, strUseYn, dr["ISDOOSAN_ITEM"].ToString());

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
FROM TBL_COM_LINE
WHERE LINE_ID = '{dr["LINE_ID"].ToString()}'

SELECT @CURDATE = GETDATE()

IF @NEWUSEYN = 'N' AND ISNULL(@CURUSEYN, 'N') = 'Y'
BEGIN
    UPDATE TBL_COM_LINE 
    SET USENCHANGED_DT = @CURDATE
        , USENCHANGED_USERID = '{UserInfo.UserID}'
    WHERE LINE_ID = '{dr["LINE_ID"].ToString()}' 
END
ELSE IF @NEWUSEYN = 'Y'
BEGIN
    UPDATE TBL_COM_LINE 
    SET USENCHANGED_DT = NULL
        , USENCHANGED_USERID = NULL
    WHERE LINE_ID = '{dr["LINE_ID"].ToString()}' 
END

UPDATE TBL_COM_LINE 
SET NAME_K = '{dr["NAME_K"].ToString()}'
    , NAME_E = '{dr["NAME_E"].ToString()}'
    , NAME_C = '{dr["NAME_C"].ToString()}'
    , UPDATE_DT = @CURDATE
    , UPDATE_USERID = '{UserInfo.UserID}'
    , USE_YN = '{dr["USE_YN"].ToString()}'
    , ISDOOSAN_ITEM = '{dr["ISDOOSAN_ITEM"].ToString()}'
    , IS_SENT = 'N'
    , CRUD = CASE WHEN ISNULL(CRUD, '') = '' THEN 'U' ELSE CRUD END
WHERE LINE_ID = '{dr["LINE_ID"].ToString()}' 
";

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);

                // 변경내용 조회
                this.doQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        // 삭제
        public override void doDelete()
        {
            DataTable dtFactory = this.gridFactory.DataSource as DataTable;
            if (dtFactory != null)
            {
                DialogResult dResult = MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("정말로 데이터를 삭제하시겠습니까?"), this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dResult == System.Windows.Forms.DialogResult.Yes)
                {
                    syncLineInfo();

                    foreach (DataRow dr in dtFactory.Rows)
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
DELETE FROM TBL_COM_LINE WHERE LINE_ID = '{0}'"
, dr["LINE_ID"].ToString());

            try
            {
                int iResult = this.DbHelper.DirectNonQuery(strQuery);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        // 엑셀 다운로드
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewFactory, this.Text);
        }

        // 엑셀업로드
        public override void doUpload()
        {
            if ((DataTable)gridFactory.DataSource == null)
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
                        if (string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("설비")].ToString()))
                        {
                            continue;
                        }

                        DataRow newDR;

                        try
                        {
                            DataRow[] drs = ((DataTable)gridFactory.DataSource).Select($@"LINE_ID = '{dr[MultiLanguageInfo.Info.GetTranslatedWord("설비")].ToString()}'");
                            if (drs.Length > 0)
                            {
                                newDR = drs[0];
                                newDR["CUD_CHAR"] = "U";
                                newDR["NAME_K"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("설비명_한국어")].ToString();
                                newDR["NAME_E"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("설비명_영어")].ToString();
                                newDR["NAME_C"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("설비명_중국어")].ToString();
                                newDR["ISDOOSAN_ITEM"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("HD항목")].ToString();
                                newDR["USE_YN"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")].ToString();
                            }
                            else
                            {
                                newDR = ((DataTable)gridFactory.DataSource).NewRow();

                                newDR["CUD_CHAR"] = "C";
                                newDR["LINE_ID"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("설비")].ToString();
                                newDR["NAME_K"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("설비명_한국어")].ToString();
                                newDR["NAME_E"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("설비명_영어")].ToString();
                                newDR["NAME_C"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("설비명_중국어")].ToString();
                                newDR["ISDOOSAN_ITEM"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("HD항목")].ToString();
                                newDR["USE_YN"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")].ToString();

                                ((DataTable)gridFactory.DataSource).Rows.Add(newDR);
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
        private void initInform()
        {
            /*
            ※ 해당 설비 ID는 M을 기재 하고 뒤에 해당 설비 코드로 기재바랍니다. 만약 없을 시, M으로 시작하는 코드로 뒷자리는 숫자 4자리로 진행합니다.
            [example]
            1) 설비 코드(machine01인 경우) 있을 시, "Mmachine01"
            2) 없는 경우 자동채번이 아닌 수동입력 "M0001"
             */
            lblInform.Text = @"SPC002011 설명";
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
            DataTable dtFactory = this.gridFactory.DataSource as DataTable;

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

        private void syncLineInfo()
        {
            //DataTable dtData = GetDeleteTableForMQ();

            //if (dtData == null || dtData.Rows.Count == 0) return;

            //try
            //{
            //    //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_com_line");
            //    rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_com_line");

            //    string strColumnName = "idxKey";
            //    string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
            //    if (!string.IsNullOrEmpty(result))
            //    {
            //        Query.Instance.ResetMQLineList(result);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }
        #endregion
    }
}
