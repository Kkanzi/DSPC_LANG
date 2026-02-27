using System;
using System.Data;
using System.Windows.Forms;
using Solva.Framework.DB;
using Customer.Framework.Data;
using DevExpress.XtraGrid.Views.Grid;
using System.Drawing;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraEditors.Drawing;

namespace Customer.SPC.Business
{
    // 이상조치 등록 팝업
    public partial class popOutlierActionAll : BaseFormPop
    {
        DataTable dtData;

        private bool selectAll = false;

        // 생성자
        public popOutlierActionAll(DataTable _dtData)
        {
            InitializeComponent();
            //2020-09-24 김건호 추가 검색필터 로우 색상 추가
            viewAbnormal.RowCellStyle += new RowCellStyleEventHandler(viewAbnormal_RowCellStyle);

            dtData = _dtData.Copy();

            dtData.Columns.Add("Select", typeof(string));

            gridAbnormal.DataSource = dtData;

            //다국어
            this.Text = MultiLanguageInfo.Info.GetTranslatedWord(this.Text);
        }
        void viewAbnormal_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.RowHandle == DevExpress.XtraGrid.GridControl.AutoFilterRowHandle)
            {
                e.Appearance.BackColor = Color.AliceBlue;
            }
            else
            {
                if (viewAbnormal.GetRowCellValue(e.RowHandle, "TREAT_YN").ToString() == "Y") e.Appearance.BackColor = Color.LemonChiffon;
                else e.Appearance.BackColor = Color.LavenderBlush;

            }
        }
        // 데이터Row 설정
        public void setDataRow(DataRow dr)
        {
            SpcPointInfo oi = new SpcPointInfo();

            oi.HQ = dr["HQ"].ToString();
            oi.HQ_Name = dr["HQ_NAME"].ToString();

            oi.HQUNIT = dr["HQUNIT"].ToString();
            oi.HQUNIT_Name = dr["HQUNIT_NAME"].ToString();

            oi.FactId = dr["FACT_ID"].ToString();
            oi.FactName = dr["FACT_NAME"].ToString();

            oi.LineId = dr["LINE_ID"].ToString();
            oi.LineName = dr["LINE_NAME"].ToString();

            oi.ProcId = dr["PROC_ID"].ToString();
            oi.ProcName = dr["PROC_NAME"].ToString();

            oi.GodsId = dr["GODS_ID"].ToString();
            oi.GodsName = dr["GODS_NAME"].ToString();

            oi.InspId = dr["INSP_ID"].ToString();
            oi.InspName = dr["INSP_NAME"].ToString();

            oi.strLotId = dr["LOT_ID"].ToString();

            oi.Type = dr["ABNORMAL_TYPE"].ToString();

            oi.wdate = Convert.ToDateTime(dr["INSPECT_DT"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");

            oi.GoodsInspectId = dr["GOODSINSPECT_ID"].ToString();

            oi.strIsDoosanItem = dr["ISDOOSAN_ITEM"].ToString();

            if (cboTreatYN.Checked) oi.TreatYN = "Y";
            else oi.TreatYN = "N";

            Query.Instance.SaveAbnormalAction(oi, txtCheckPoint.Text, txtCheckPoint.Tag as string, txtActionPlan.Text, txtActionPlan.Tag as string);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCheckPoint.Text))
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("원인을 입력하여 주십시오."), MultiLanguageInfo.Info.GetTranslatedWord("확인"), MessageBoxButtons.OK);
                if (txtCheckPoint.ReadOnly)
                {
                    btnCauseStep_Click(null, null);
                }
                else
                {
                    txtCheckPoint.Focus();
                }
                return;
            }

            if (string.IsNullOrEmpty(txtActionPlan.Text))
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("조치를 입력하여 주십시오."), MultiLanguageInfo.Info.GetTranslatedWord("확인"), MessageBoxButtons.OK);
                if (txtActionPlan.ReadOnly)
                {
                    btnCauseStep_Click(null, null);
                }
                else
                {
                    txtActionPlan.Focus();
                }
                return;
            }

            DataRow[] selectRows = dtData.Select($@"Select = 'Y'");
            if (selectRows.Length == 0)
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("선택한 항목이 없습니다."));
                return;
            }

            DataTable selectDt = selectRows.CopyToDataTable();

            foreach (DataRow row in selectDt.Rows)
            {
                try
                {
                    setDataRow(row);
                }
                catch (Exception ex)
                {
                    //MessageBox.Show(ex.Message);
                }
            }

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnCauseStep_Click(object sender, EventArgs e)
        {
            if (dtData == null || dtData.Rows.Count == 0)
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("데이터가 존재하지 않습니다."));
                return;
            }

            string godsinspectid = dtData.Rows[0]["GOODSINSPECT_ID"].ToString();

            int goodsInspectId = 0;
            int.TryParse(godsinspectid, out goodsInspectId);

            pop6m pop = new pop6m(goodsInspectId);

            string cause = Convert.ToString(txtCheckPoint.Tag);
            string step = Convert.ToString(txtActionPlan.Tag);

            pop.StartPosition = FormStartPosition.CenterParent;
            pop.SelectItem(cause, step);

            if (pop.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtCheckPoint.Tag = pop.CauseItem["CAUSE_CODE"] as string;
                txtCheckPoint.Text = pop.CauseItem["CAUSE_NAME"] as string;

                txtActionPlan.Tag = pop.StepItem["STEP_CODE"] as string;
                txtActionPlan.Text = pop.StepItem["STEP_NAME"] as string;

                SetDirectInput();

                if (txtActionPlan.ReadOnly)
                {

                }
                else
                {
                    txtActionPlan.Focus();
                }

                if (txtCheckPoint.ReadOnly)
                {

                }
                else
                {
                    txtCheckPoint.Focus();
                }
            }
        }

        private void SetDirectInput()
        {
            {
                string text = Query.Instance.GetSixmCodeText(txtCheckPoint.Tag as string, "CAUSE");
                txtCheckPoint.ReadOnly = text.EndsWith(MultiLanguageInfo.Info.GetTranslatedWord("(직접입력)")) == false;
                if (txtCheckPoint.ReadOnly == false)
                {
                    txtCheckPoint.Text = string.Empty;
                }
            }

            {
                string text = Query.Instance.GetSixmCodeText(txtActionPlan.Tag as string, "STEP");
                txtActionPlan.ReadOnly = text.EndsWith(MultiLanguageInfo.Info.GetTranslatedWord("(직접입력)")) == false;
                if (txtActionPlan.ReadOnly == false)
                {
                    txtActionPlan.Text = string.Empty;
                }
            }
        }

        bool firstShown = true;
        private void popOutlierAction_Shown(object sender, EventArgs e)
        {
            if (firstShown)
            {
                firstShown = false;
                if (string.IsNullOrEmpty(txtCheckPoint.Tag?.ToString()) || string.IsNullOrEmpty(txtActionPlan.Tag?.ToString()))
                {
                    btnCauseStep_Click(null, null);
                }
            }

        }

        private void popOutlierAction_FormClosed(object sender, FormClosedEventArgs e)
        {
            firstShown = true;
        }

        private void DrawCheckBox(Graphics g, Rectangle r, RepositoryItemCheckEdit checkEdit, bool isCheck)
        {
            CheckEditViewInfo info = default(CheckEditViewInfo);
            CheckEditPainter painter = default(CheckEditPainter);
            ControlGraphicsInfoArgs args = default(ControlGraphicsInfoArgs);
            info = (CheckEditViewInfo)checkEdit.CreateViewInfo();
            painter = (CheckEditPainter)checkEdit.CreatePainter();

            info.EditValue = isCheck ? 1 : 0;
            info.Bounds = r;
            info.CalcViewInfo(g);
            args = new ControlGraphicsInfoArgs(info, new DevExpress.Utils.Drawing.GraphicsCache(g), r);
            painter.Draw(args);
            args.Cache.Dispose();
        }

        private void gvInspect_CustomDrawColumnHeader(object sender, ColumnHeaderCustomDrawEventArgs e)
        {
            try
            {

                if (e.Column != colSelect) return;

                GridView view = sender as GridView;

                Rectangle rect = e.Bounds;
                rect.Inflate(-1, -1);

                e.Info.InnerElements.Clear();
                e.Painter.DrawObject(e.Info);
                DrawCheckBox(e.Graphics, rect, e.Column.ColumnEdit as RepositoryItemCheckEdit, selectAll);
                e.Handled = true;
            }
            catch (Exception ex)
            {
            }
        }

        private void gvInspect_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Left && e.Clicks == 1)
                {
                    GridView view = sender as GridView;
                    if (view != null)
                    {
                        GridHitInfo hInfo = view.CalcHitInfo(e.Location);
                        if (hInfo.HitTest == GridHitTest.Column && (hInfo.Column == colSelect) && hInfo.InRow == false && hInfo.InColumn == true)
                        {
                            selectAll = !selectAll;
                            for (int k = 0; k < view.DataRowCount; k++)
                            {
                                view.SetRowCellValue(k, "Select", selectAll ? "Y" : "N");
                            }
                        }
                    }

                    view.RefreshData();
                }
            }
            catch (Exception ex)
            {

            }
        }
    }// end of class

}   // end of namespace
