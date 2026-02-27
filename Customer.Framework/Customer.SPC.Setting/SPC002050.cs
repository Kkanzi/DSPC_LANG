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
    // 품번 관리
    public partial class SPC002050 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 레포지토리
        RepositoryItemLookUpEdit reposGoodsDiv;

        //clsRabbitMQ rabbitMq;

        // 생성자
        public SPC002050()
        {
            InitializeComponent();
        }

        // DB연결이 필요한 세팅은 Load에서
        private void SPC002050_Load(object sender, EventArgs e)
        {
            initInform();

            //LoadCommonInfo();

            // 그리드 세팅
            this.initGrid();

            // 쿼리
            this.doQuery();

            // 뷰세팅
            this.viewGoods = this.gridGoods.MainView as GridView;
        }

        #region 그리드 세팅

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
            reposYN.Name = "reposYN";

            //2020-06-22 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
            //협력업체 ( 기준정보 )  > 기준정보(품번) 
            //-. 사업부 : Heavy / Engine 추가
            // 공통코드의 : Division 사용   Default : Heavy  
            // MQ 전송
            reposGoodsDiv = new RepositoryItemLookUpEdit();
            strQuery = "SELECT CODE DIVISION, {0} DIVISION_NAME FROM TBL_COM_CODEINFO WHERE GROUP_CODE = 'division' ";
            strQuery = string.Format(strQuery, MultiLanguageInfo.GetNameField(UserInfo.UserLang));
            reposGoodsDiv.DataSource = this.DbHelper.DirectQuery(strQuery);
            reposGoodsDiv.DisplayMember = "DIVISION_NAME";
            reposGoodsDiv.ValueMember = "DIVISION";


            this.gridGoods.RepositoryItems.Add(reposYN);


            #endregion

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gridGoods, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);
           
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "GODS_ID", "품번", true, true, false, 100, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "NAME_K", "품명_한국어", true, true, false, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "NAME_E", "품명_영어", true, true, false, 200, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "NAME_C", "품명_중국어", true, true, false, 200, idxColumnCount++);
            //2020-06-22 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
            //협력업체 ( 기준정보 )  > 기준정보(품번) 
            //-. 사업부 : Heavy / Engine 추가
            // 공통코드의 : Division 사용   Default : Heavy  
            // MQ 전송
            // 20250923 회사, 본부 PK 추가로 인해 해당필드 사용안함. 저장 수정시 항상 "Heavy"로 저장되게 변경
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "DIVISION", "사업부", false, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposGoodsDiv;
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "ISDOOSAN_ITEM", "HD항목", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            // YesNo 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "USE_YN", "사용여부", true, true, false, 80, idxColumnCount++);
            gridCol.ColumnEdit = reposYN;

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "INDEX_KEY", "인덱스키", false, true, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "IS_SENT", "전송결과", false, true, false, 80, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "INSERT_DT", "입력일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "INSERT_USERNAME", "입력자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "UPDATE_DT", "수정일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "UPDATE_USERNAME", "수정자", true, false, false, 80, idxColumnCount++);
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "USENCHANGED_DT", "종료일", true, false, false, true, true, 130, idxColumnCount++, DevExpress.Utils.FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gridGoods, "USENCHANGED_USERNAME", "종료자", true, false, false, 80, idxColumnCount++);

            // 그리드 기본세팅
            base.InitGrid(this.gridGoods, "CUD_CHAR", true);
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
                        case "GODS_ID":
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
            DataTable dtGoods = Query.Instance.GetGoodsList(MultiLanguageInfo.GetNameField(UserInfo.UserLang));
            this.gridGoods.DataSource = dtGoods;
            ((GridView)this.gridGoods.MainView).BestFitColumns();
        }

        public override void doSave()
        {
            DataTable dtGoods = this.gridGoods.DataSource as DataTable;
            if (dtGoods != null)
            {
                foreach (DataRow dr in dtGoods.Rows)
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
            if (string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("GODS_ID")].ToString())) return;

            //if (string.IsNullOrEmpty(dr["DIVISION"].ToString()))
            //{
            //    MessageBox.Show("사업부는 필수항목입니다.");
            //    return;
            //}

            try
            {
                Query.Instance.InsertGoods(dr);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 수정
        private void doUpdate(DataRow dr)
        {
            //if (string.IsNullOrEmpty(dr["DIVISION"].ToString()))
            //{
            //    MessageBox.Show("사업부는 필수항목입니다.");
            //    return;
            //}

            try
            {
                Query.Instance.UpdateGoods(dr);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public override void doDelete()
        {
            DataTable dtEquip = this.gridGoods.DataSource as DataTable;

            if (dtEquip != null)
            {
                DialogResult dResult = MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("정말로 데이터를 삭제하시겠습니까?"), this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dResult == System.Windows.Forms.DialogResult.Yes)
                {
                    syncGoods();

                    foreach (DataRow dr in dtEquip.Rows)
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
                Query.Instance.DeleteGoods(dr);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 엑셀 다운로드
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewGoods, this.Text);
        }

        // 엑셀 업로드
        public override void doUpload()
        {
            if ((DataTable)this.gridGoods.DataSource == null)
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
                        if (string.IsNullOrEmpty(dr[MultiLanguageInfo.Info.GetTranslatedWord("품번")].ToString()))
                        {
                            continue;
                        }

                        //if (string.IsNullOrEmpty(dr["사업부"].ToString()))
                        //{
                        //    continue;
                        //}

                        DataRow newDR;

                        try
                        {
                            DataRow[] drs = ((DataTable)gridGoods.DataSource).Select($@"GODS_ID = '{dr[MultiLanguageInfo.Info.GetTranslatedWord("품번")].ToString()}'");
                            if (drs.Length > 0)
                            {
                                newDR = drs[0];
                                newDR["CUD_CHAR"] = "U";
                                newDR["NAME_K"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("품명_한국어")];
                                newDR["NAME_E"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("품명_영어")];
                                newDR["NAME_C"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("품명_중국어")];

                                //2021-01-21 김성남 부장님 지시
                                //품번 : SPC002050 : Divion 추가
                                //spec 정보 : SPC002100: Cp / Cpk 추가
                                //Excel Upload 에서 추가 요청 드립니다.
                                //newDR["DIVISION"] = dr["사업부"];
                                newDR["ISDOOSAN_ITEM"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("HD항목")];
                                newDR["USE_YN"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")];
                            }
                            else
                            {
                                newDR = ((DataTable)gridGoods.DataSource).NewRow();

                                newDR["CUD_CHAR"] = "C";
                                newDR["GODS_ID"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("품번")];
                                newDR["NAME_K"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("품명_한국어")];
                                newDR["NAME_E"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("품명_영어")];
                                newDR["NAME_C"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("품명_중국어")];

                                //2021-01-21 김성남 부장님 지시
                                //품번 : SPC002050 : Divion 추가
                                //spec 정보 : SPC002100: Cp / Cpk 추가
                                //Excel Upload 에서 추가 요청 드립니다.
                                //newDR["DIVISION"] = dr["사업부"];
                                newDR["ISDOOSAN_ITEM"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("HD항목")];
                                newDR["USE_YN"] = dr[MultiLanguageInfo.Info.GetTranslatedWord("사용여부")];

                                ((DataTable)gridGoods.DataSource).Rows.Add(newDR);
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
            lblInform.Text = @"※ 도면 기준 품명을 기재바랍니다.";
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
            DataTable dtFactory = this.gridGoods.DataSource as DataTable;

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

        private void syncGoods()
        {
            //DataTable dtData = GetDeleteTableForMQ();

            //if (dtData == null || dtData.Rows.Count == 0) return;

            //try
            //{
            //    //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_com_goods");
            //    rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_com_goods");

            //    string strColumnName = "idxKey";
            //    string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
            //    if (!string.IsNullOrEmpty(result))
            //    {
            //        Query.Instance.ResetMQGoodsList(result);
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
