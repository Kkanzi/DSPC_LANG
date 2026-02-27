using System;
using System.Data;
using System.Windows.Forms;
using Solva.Framework.DB;
using Customer.Framework.Data;

namespace Customer.SPC.Business
{
    // 이상조치 등록 팝업
    public partial class popOutlierAction : BaseFormPop
    {
        SpcPointInfo spi = null;

        // 생성자
        public popOutlierAction()
        {
            InitializeComponent();
        }

        DataRow drAction;
        // 데이터Row 설정
        public void setDataRow(SpcPointInfo oi)
        {
            this.spi = oi;

            // 이상점 정보
            txtDate.Text = oi.wdate;

            txtHQ.Text = oi.HQ_Name;
            txtHQUNIT.Text = oi.HQUNIT_Name;
            txtFactory.Text = oi.FactName;
            txtLine.Text = oi.LineName;
            txtProcess.Text = oi.ProcName;
            txtGodsName.Text = oi.GodsName;

            txtInsp.Text = oi.InspName;
            txtLotId.Text = oi.strLotId;

            txtType.Text = oi.Type;
            string treatyn = "N";

            DataTable dtAction = Query.Instance.GetAbnormalAction(oi.strLotId, oi.HQ, oi.HQUNIT, oi.FactId, oi.LineId, oi.ProcId, oi.GodsId, oi.InspId, oi.Type);
            if (dtAction != null && dtAction.Rows.Count > 0)
            {
                drAction = dtAction.Rows[0];
                this.txtCheckPoint.Text = drAction["CHECK_POINT"].ToString();
                this.txtCheckPoint.Tag = drAction["CHECK_POINT_CODE"].ToString();

                this.txtActionPlan.Text = drAction["ABNORMAL_ACTION"].ToString();
                this.txtActionPlan.Tag = drAction["ABNORMAL_ACTION_CODE"].ToString();
                treatyn = drAction["TREAT_YN"].ToString();
                if (treatyn.Equals("Y")) cboTreatYN.Checked = true;
                SetDirectInput();
                //this.txtTreatment.Text = dtAction.Rows[0][0].ToString();
            }
            //this.showOCAP();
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

            oi.Type = dr["ABNORMAL_TYPE"].ToString();

            oi.wdate = Convert.ToDateTime(dr["INSPECT_DT"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");

            oi.GoodsInspectId = dr["GOODSINSPECT_ID"].ToString();

            oi.TreatYN = dr["TREAT_YN"].ToString();

            oi.strIsDoosanItem = dr["ISDOOSAN_ITEM"].ToString();

            setDataRow(oi);
        }

        // 이상조치 절차 보여주기
        private void showOCAP()
        {
            DataTable dtOcap = Query.Instance.GetOCAPAction(spi.HQ, spi.HQUNIT, spi.FactId, spi.LineId, spi.ProcId, spi.GodsId, spi.InspId);

            if (dtOcap != null && dtOcap.Rows.Count > 0)
            {
                this.txtCheckPoint.Text = dtOcap.Rows[0]["CHECK_POINT"].ToString();
                this.txtActionPlan.Text = dtOcap.Rows[0]["ACTION_PLAN"].ToString();
            }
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
            
            if (cboTreatYN.Checked) spi.TreatYN = "Y";
            else spi.TreatYN = "N";

            try
            {
                Query.Instance.SaveAbnormalAction(spi, txtCheckPoint.Text, txtCheckPoint.Tag as string, txtActionPlan.Text, txtActionPlan.Tag as string);

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                this.DialogResult = System.Windows.Forms.DialogResult.No;
                this.Close();
            }
        }

        private void btnCauseStep_Click(object sender, EventArgs e)
        {
            int goodsInspectId = 0;
            int.TryParse(spi.GoodsInspectId, out goodsInspectId);

            pop6m pop = new pop6m(goodsInspectId);

            string cause = Convert.ToString(txtCheckPoint.Tag);
            string step = Convert.ToString(txtActionPlan.Tag);

            pop.StartPosition = FormStartPosition.CenterParent;
            pop.SelectItem(cause, step);

            if (pop.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtCheckPoint.Tag= pop.CauseItem["CAUSE_CODE"] as string;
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
                txtCheckPoint.ReadOnly = text.EndsWith("(직접입력)") == false;
                if (txtCheckPoint.ReadOnly == false)
                {
                    txtCheckPoint.Text = string.Empty;
                }
            }

            {
                string text = Query.Instance.GetSixmCodeText(txtActionPlan.Tag as string, "STEP");
                txtActionPlan.ReadOnly = text.EndsWith("(직접입력)") == false;
                if (txtActionPlan.ReadOnly == false)
                {
                    txtActionPlan.Text = string.Empty;
                }
            }
        }
    }   // end of class

}   // end of namespace
