using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Customer.Framework.Data;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using Solva.Framework.Comm;
using Solva.Framework.Data;

namespace Customer.SPC.Business
{
    // 공정능력 추이
    public partial class SPC005020 : BaseForm
    {
        // 그리드버튼
        RepositoryItemButtonEdit rbtnTrendView = new RepositoryItemButtonEdit();

        private bool IsLoaded = false;

        // 생성자
        public SPC005020()
        {
            InitializeComponent();
        }

        // 폼로드
        private void SPC005020_Load(object sender, EventArgs e)
        {
            // 연도
            int iYear = DateTime.Now.Year;
            for (int i = 0; i < 5; i++)
            {
                this.cboYearSelect.Items.Add(iYear);
                iYear--;
            }
            this.cboYearSelect.SelectedIndex = 0;

            // 추이도보기 버튼
            rbtnTrendView.Buttons[0].Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph;
            rbtnTrendView.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat;
            rbtnTrendView.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            rbtnTrendView.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(rbtnTrendView_ButtonClick);

            gridCapabilityIndex.RepositoryItems.Add(rbtnTrendView);
            viewCapabilityIndex.Columns["TREND_VIEW"].ColumnEdit = rbtnTrendView;

            // 셀Draw
            viewCapabilityIndex.CustomDrawCell +=new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(viewCapabilityIndex_CustomDrawCell);

            IsLoaded = true;
        }

        // 추이도보기 버튼클릭
        void rbtnTrendView_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            DataRow dr = this.viewCapabilityIndex.GetDataRow(viewCapabilityIndex.FocusedRowHandle);
            popTrendsPpk pop = new popTrendsPpk(dr);
            pop.StartPosition = FormStartPosition.CenterParent;
            pop.ShowDialog();
        }


        // 엑셀다운로드
        public override void doDownload()
        {
            ExcelUtils.GridToExcel(this.viewCapabilityIndex, this.Text);
        }

        // 조회
        public override void doQuery()
        {
            string strYear = this.cboYearSelect.SelectedItem.ToString().Trim();

            // 데이터조회
            DataTable dtTrendsPpk = Query.Instance.GetCPKTotalList(strYear, MultiLanguageInfo.GetNameField(UserInfo.UserLang));

            // 평균처리 : 산술평균
            foreach (DataRow dr in dtTrendsPpk.Rows)
            {
                //////////////////////////////////////////////////
                // 각 행의 산술평균 처리
                int cntOfDataCol = 0;
                double sumValueCol = 0;

                for (int i = 1; i <= 12; i++)
                {
                    string colName = "MONTH" + i.ToString();
                    string colValue = dr[colName].ToString();

                    if (!string.IsNullOrWhiteSpace(colValue) &&
                        double.TryParse(colValue, out double dVal))
                    {
                        sumValueCol += dVal;
                        cntOfDataCol++;
                    }
                }

                if (cntOfDataCol > 0)
                {
                    double avg = sumValueCol / cntOfDataCol;
                    dr["AVERAGE"] = Math.Round(avg, DataInfo.DecimalPointCpPpk).ToString();
                }
                else
                {
                    // 유효한 값이 하나도 없으면 빈값 or 0 등 정책에 맞게
                    dr["AVERAGE"] = "";
                }
            }

            // 바인딩
            this.gridCapabilityIndex.DataSource = dtTrendsPpk;
            this.viewCapabilityIndex.BestFitColumns();
        }

        // 셀Draw
        private void viewCapabilityIndex_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.FieldName == "TREND_VIEW" && e.RowHandle != DevExpress.XtraGrid.GridControl.AutoFilterRowHandle)
            {
                ButtonEditViewInfo editInfo = (ButtonEditViewInfo)((DevExpress.XtraGrid.Views.Grid.ViewInfo.GridCellInfo)e.Cell).ViewInfo;
                editInfo.RightButtons[0].Button.Caption = MultiLanguageInfo.Info.GetTranslatedWord("추이도 보기");
            }
        }

        // Row 셀 스타일
        private void viewCapabilityIndex_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.RowHandle >= 0 &&
            (e.Column.FieldName.StartsWith("MONTH") ||
            e.Column.FieldName.StartsWith("AVERAGE")))
            {
                object cellValue = viewCapabilityIndex.GetRowCellValue(e.RowHandle, e.Column);

                if (cellValue != null &&
                    cellValue != DBNull.Value &&
                    double.TryParse(cellValue.ToString(), out double dValue))
                {
                    if (dValue < 0.67)
                    {
                        e.Appearance.ForeColor = Color.White;
                        e.Appearance.BackColor = Color.Red;
                    }
                    else if (dValue < 1)
                    {
                        e.Appearance.BackColor = Color.Orange;
                    }
                    else if (dValue < 1.33)
                    {
                        e.Appearance.BackColor = Color.Yellow;
                    }
                }
            }

        }

        private void cboInspDivision_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (IsLoaded) doQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void viewCapabilityIndex_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            try
            {

                if (e.Column.FieldName.StartsWith("MONTH"))
                {
                    string strYear = this.cboYearSelect.SelectedItem.ToString().Trim();

                    DataRow dr = this.viewCapabilityIndex.GetDataRow(viewCapabilityIndex.FocusedRowHandle);
                    string strHQ = dr["HQ"].ToString();
                    string strHQUNIT = dr["HQUNIT"].ToString();
                    string strFact = dr["FACT_ID"].ToString();
                    string strLine = dr["LINE_ID"].ToString();
                    string strProc = dr["PROC_ID"].ToString();
                    string strGoods = dr["GODS_ID"].ToString();
                    string strInsp = dr["INSP_ID"].ToString();

                    DataTable dtTrendsPpkDay = Query.Instance.GetCPKDayList(strYear
                                                                            , e.Column.FieldName.Replace("MONTH", "")
                                                                            , strHQ
                                                                            , strHQUNIT
                                                                            , strFact
                                                                            , strLine
                                                                            , strProc
                                                                            , strGoods
                                                                            , strInsp
                                                                            );
                    //2020-06-15 김성남 부장님 지시
                    //공정능력 추이(SPC005020)화면 일별 데이타 팝업에서 월 데이타가 없어도 팝업 표시
                    if (dtTrendsPpkDay != null)
                    {
                        if (dtTrendsPpkDay.Rows.Count <= 0)
                        {
                            DataRow Emptydr = dtTrendsPpkDay.NewRow();
                            dtTrendsPpkDay.Rows.Add(Emptydr);
                        }
                    }


                    popDayTrends pop = new popDayTrends(dtTrendsPpkDay);
                    pop.StartPosition = FormStartPosition.CenterParent;
                    pop.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }   // end of class

}   // end of namespace
