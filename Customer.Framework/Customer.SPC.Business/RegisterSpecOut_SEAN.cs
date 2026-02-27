using System;
using System.Data;
using System.Drawing;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using Solva.Framework.Data;
using Customer.Framework.Data;
using Solva.Framework.Comm;
using System.Windows.Forms;
using Solva.Framework.DB;

namespace Customer.SPC.Business
{
    // 불량등록
    public partial class RegisterSpecOut_SEAN : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        // 그리드버튼
        RepositoryItemButtonEdit rbtnRegister = new RepositoryItemButtonEdit();

        DataTable dtSpecOutList;

        // 생성자
        public RegisterSpecOut_SEAN()
        {
            InitializeComponent();
            LoadUnDoneOption();
        }

        // 폼 로드
        private void SPC006010_Load(object sender, EventArgs e)
        {
            //////////////////////////////////////////////////////////////////////////////////////////////
            // 회사 콤보박스 설정
            DataTable dtHQ = Query.Instance.GetHQList();

            this.cboHQ.DisplayMember = "HQ_NAME";
            this.cboHQ.ValueMember = "HQ";
            this.cboHQ.DataSource = dtHQ;

            //////////////////////////////////////////////////////////////////////////////////////////////
            // 공장 콤보박스 설정
            DataTable dtHQUNIT = Query.Instance.GetHQUnitList(cboHQ.SelectedValue.ToString());
            
            this.cboHQUNIT.DisplayMember = "HQUNIT_NAME";
            this.cboHQUNIT.ValueMember = "HQUNIT";
            this.cboHQUNIT.DataSource = dtHQUNIT;

            //////////////////////////////////////////////////////////////////////////////////////////////
            // 공장 콤보박스 설정
            DataTable dtFactory = Query.Instance.GetFactory();

            this.cboFactory.DisplayMember = "FACT_NAME";
            this.cboFactory.ValueMember = "FACT_ID";
            this.cboFactory.DataSource = dtFactory;

            //////////////////////////////////////////////////////////////////////////////////////////////
            // 일자선택 콤보박스 설정
            this.cboDate.Items.Add(MultiLanguageInfo.Info.GetTranslatedWord("당월"));
            this.cboDate.Items.Add(MultiLanguageInfo.Info.GetTranslatedWord("전월"));
            this.cboDate.Items.Add(MultiLanguageInfo.Info.GetTranslatedWord("삼개월"));
            this.cboDate.SelectedIndex = 0;

            //////////////////////////////////////////////////////////////////////////////////////////////
            // 등록버튼 설정
            rbtnRegister.Buttons[0].Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph;
            rbtnRegister.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat;
            rbtnRegister.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            rbtnRegister.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(rbtnRegister_ButtonClick);

            gridSpecOut.RepositoryItems.Add(rbtnRegister);
            viewSpecOut.Columns["REGISTER"].ColumnEdit = rbtnRegister;

            // 셀 Draw
            viewSpecOut.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(viewAbnormal_CustomDrawCell);
            viewSpecOut.RowCellStyle += new RowCellStyleEventHandler(viewAbnormal_RowCellStyle);
        }

        /// <summary>
        /// 2020-10-08 김건호 미처리 체크박스 Config파일로 관리
        /// UNTREATED_SPECOUT 옵션이 1일 경우 미처리 항목만 조회 0일경우 전체항목 조회
        /// </summary>        
        #region App.Config Or ini Config 셋팅
        private void LoadUnDoneOption()
        {
            string strPath = System.IO.Path.Combine(Application.StartupPath, "spcConfig.ini");
            IniHelper iniManager = new IniHelper(strPath);

            string value = iniManager.GetPairByKey("UNTREATED_OPTION", "UNTREATED_SPECOUT");
            if (!string.IsNullOrEmpty(value) && value.Equals("1")) chkUnDone.Checked = true;
            else chkUnDone.Checked = false;
        }

        private void SaveUnDoneOption()
        {
            string strPath = System.IO.Path.Combine(Application.StartupPath, "spcConfig.ini");
            IniHelper iniManager = new IniHelper(strPath);

            if (chkUnDone.Checked) iniManager.WritePair("UNTREATED_OPTION", "UNTREATED_SPECOUT", "1");
            else iniManager.WritePair("UNTREATED_OPTION", "UNTREATED_SPECOUT", "0");
        }
        #endregion

        void viewAbnormal_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.RowHandle == DevExpress.XtraGrid.GridControl.AutoFilterRowHandle)
            {
                e.Appearance.BackColor = Color.AliceBlue;
            }
            else
            {
                if (viewSpecOut.GetRowCellValue(e.RowHandle, "TREAT_YN").ToString() == "Y") e.Appearance.BackColor = Color.LemonChiffon;
                else e.Appearance.BackColor = Color.LavenderBlush;

            }
        }

        void viewAbnormal_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.FieldName == "REGISTER" && e.RowHandle != DevExpress.XtraGrid.GridControl.AutoFilterRowHandle)
            {
                ButtonEditViewInfo editInfo = (ButtonEditViewInfo)((DevExpress.XtraGrid.Views.Grid.ViewInfo.GridCellInfo)e.Cell).ViewInfo;
                editInfo.RightButtons[0].Button.Caption = MultiLanguageInfo.Info.GetTranslatedWord("등록");
            }
        }

        void rbtnRegister_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            //2020-09-25 김건호 불량 등록 후 재등록 불가하게
            DataRow dr = this.viewSpecOut.GetDataRow(viewSpecOut.FocusedRowHandle);
            if (dr["TREAT_YN"].ToString() == "Y")
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("이미 조치완료 되어 변경이 불가능 합니다."));
                return;
            }
            popSpecOut pop = new popSpecOut();
            pop.StartPosition = FormStartPosition.CenterParent;
            pop.setDataRow(dr);
            if (pop.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                this.doQuery();
            }

            //DataRow dr = this.viewSpecOut.GetDataRow(viewSpecOut.FocusedRowHandle);
            //popSpecOut pop = new popSpecOut();
            //pop.setDataRow(dr);
            //if (pop.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            //{
            //    this.doQuery();
            //}
        }

        // 일자 콤보박스 변경
        private void cboDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dtTemp = DateTime.Now;

            switch (this.cboDate.SelectedIndex)
            {
                case 0: // 당월 (1일 ~ 현재)
                    dtpFrom.EditValue = Convert.ToDateTime(DateTime.Now.Year.ToString() + "-" + DateTime.Now.ToString("MM") + "-" + "01");
                    dtpTo.EditValue = DateTime.Now;
                    break;
                case 1: // 전월 (전월1일 ~ 전월말일)
                    dtTemp = dtTemp.AddMonths(-1);
                    dtpFrom.EditValue = Convert.ToDateTime(dtTemp.Year.ToString() + "-" + dtTemp.ToString("MM") + "-" + "01");
                    dtTemp = Convert.ToDateTime(DateTime.Now.Year.ToString() + "-" + DateTime.Now.ToString("MM") + "-" + "01");
                    dtpTo.EditValue = dtTemp.AddDays(-1);
                    break;
                case 2: // 삼개월 (-90일 ~ 현재)
                    dtpFrom.EditValue = DateTime.Now.AddDays(-90);
                    dtpTo.EditValue = DateTime.Now;
                    break;
            }
        }

        // 쿼리
        public override void doQuery()
        {
            string strFactory = cboFactory.SelectedValue?.ToString();
            string strHQ = cboHQ.SelectedValue?.ToString();
            string strHQUNIT = cboHQUNIT.SelectedValue?.ToString();

            dtSpecOutList = Query.Instance.GetSpecOutList_SEAN(strHQ, strHQUNIT, strFactory, dtpFrom.DateTime, dtpTo.DateTime, (chkUnDone.Checked ? 1 : 0), MultiLanguageInfo.GetNameFieldSuffix(UserInfo.UserLang));

            this.gridSpecOut.DataSource = dtSpecOutList;
            this.viewSpecOut.BestFitColumns();
        }

        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewSpecOut, this.Text);
        }

        private void btnRegisterAll_Click(object sender, EventArgs e)
        {
            string strFactory = cboFactory.SelectedValue?.ToString();
            string strHQ = cboHQ.SelectedValue?.ToString();
            string strHQUNIT = cboHQUNIT.SelectedValue?.ToString();

            DataTable dtUnDoneSpecOutList = Query.Instance.GetSpecOutList(strHQ, strHQUNIT, strFactory, dtpFrom.DateTime, dtpTo.DateTime, 1, MultiLanguageInfo.GetNameFieldSuffix(UserInfo.UserLang));

            try
            {
                if (dtUnDoneSpecOutList == null || dtUnDoneSpecOutList.Rows.Count == 0)
                {
                    MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("데이터가 존재하지 않습니다."));
                    return;
                }
                popSpecOutAll popspecall = new popSpecOutAll(dtUnDoneSpecOutList);
                popspecall.StartPosition = FormStartPosition.CenterParent;
                popspecall.ShowDialog();
                doQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            //try
            //{
            //    if (dtSpecOutList == null || dtSpecOutList.Rows.Count == 0)
            //    {
            //        MessageBox.Show("데이터가 존재하지 않습니다.");
            //        return;
            //    }
            //    popSpecOutAll popspecall = new popSpecOutAll(dtSpecOutList);
            //    popspecall.ShowDialog();
            //    doQuery();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }
                
        private void chkUnDone_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                SaveUnDoneOption();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboHQ_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string strHQ = cboHQ.SelectedValue.ToString();
                
                DataTable dtHQUNIT = Query.Instance.GetHQUnitList(strHQ);

                this.cboHQUNIT.DataSource = dtHQUNIT;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cboHQUNIT_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string strHQ = cboHQ.SelectedValue?.ToString() ?? "all";
                string strHQUNIT = cboHQUNIT.SelectedValue?.ToString() ?? "all";

                DataTable dtFactory = Query.Instance.GetFactory(strHQ, strHQUNIT);

                this.cboFactory.DataSource = dtFactory;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }   // end of class

}   // end of namespace
