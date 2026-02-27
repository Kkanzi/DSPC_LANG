using System;
using System.Data;
using System.Windows.Forms;
using Solva.Framework.DB;
using Customer.Framework.Data;
using System.Drawing;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

namespace Customer.SPC.Business
{
    // 이상조치 등록 팝업
    public partial class popSpecOutAll : BaseFormPop
    {
        string strCheckCode = string.Empty;

        DataTable dtData;

        private bool selectAll = false;

        // 생성자
        public popSpecOutAll(DataTable _dtData)
        {
            InitializeComponent();

            dtData = _dtData.Copy();

            dtData.Columns.Add("Select", typeof(string));

            gridSpecOut.DataSource = dtData;

            //다국어
            this.Text = MultiLanguageInfo.Info.GetTranslatedWord(this.Text);
        }

        private void LoadSpecOutCheckPoint()
        {
            DataTable dtAction = Query.Instance.GetSpecOutCheckPoint();
            if (dtAction != null && dtAction.Rows.Count > 0)
            {
                cboCheckCode.DataSource = dtAction;
                cboCheckCode.DisplayMember = "NAME";
                cboCheckCode.ValueMember = "CODE";
                cboCheckCode.SelectedValue = strCheckCode;
            }
        }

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

            oi.Type = dr["SPECOUT_TYPE"].ToString();

            oi.wdate = Convert.ToDateTime(dr["INSPECT_DT"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");

            oi.strIsDoosanItem = dr["ISDOOSAN_ITEM"].ToString();

            oi.SpecLower = dr["SPEC_LOWER"].ToString();
            oi.SpecMid = dr["SPEC_MID"].ToString();
            oi.SpecUpper = dr["SPEC_UPPER"].ToString();

            string strCheckPoint = cboCheckCode.SelectedValue.ToString();

            if (cboTreatYN.Checked) oi.TreatYN = "Y";
            else oi.TreatYN = "N";

            Query.Instance.SaveSpecOut(oi, strCheckPoint);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cboCheckCode.Text))
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("조치방안을 입력하여 주십시오."), MultiLanguageInfo.Info.GetTranslatedWord("확인"), MessageBoxButtons.OK);
                return;
            }

            if(dtData == null || dtData.Rows.Count == 0)
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("데이터가존재하지 않습니다."));
                return;
            }

            DataRow[] selectRows = dtData.Select($@"Select = 'Y'");
            if(selectRows.Length == 0)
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

        private void popSpecOut_Load(object sender, EventArgs e)
        {
            try
            {
                LoadSpecOutCheckPoint();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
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
    }   // end of class

}   // end of namespace
