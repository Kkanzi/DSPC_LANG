using System;
using System.Data;
using System.Windows.Forms;
using Solva.Framework.DB;
using Customer.Framework.Data;

namespace Customer.SPC.Business
{
    // 이상조치 등록 팝업
    public partial class popSpecOut : BaseFormPop
    {
        SpcPointInfo spi = null;
        string strCheckCode = string.Empty;

        // 생성자
        public popSpecOut()
        {
            InitializeComponent();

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

        // 데이터Row 설정
        public void setDataRow(SpcPointInfo oi)
        {
            this.spi = oi;

            // 이상점 정보
            txtInspDt.Text = oi.wdate;

            txtHQ.Text = oi.HQ_Name;
            txtHQUNIT.Text = oi.HQUNIT_Name;
            txtFactory.Text = oi.FactName;
            txtLine.Text = oi.LineName;
            txtProcess.Text = oi.ProcName;
            txtGodsNAME.Text = oi.GodsName;
            txtInsp.Text = oi.InspName;
            txtLotId.Text = oi.strLotId;

            string strSpecOutType = Query.Instance.GetCodeText("SpecOutType", oi.Type);

            txtType.Text = strSpecOutType;

            string treatyn = "N";

            DataTable dtAction = Query.Instance.GetSpecOutCheckPoint(oi.strLotId, oi.HQ, oi.HQUNIT, oi.FactId, oi.LineId, oi.ProcId, oi.GodsId, oi.InspId, oi.Type);
            if (dtAction != null && dtAction.Rows.Count > 0)
            {
                strCheckCode = dtAction.Rows[0]["CHECK_POINT_CODE"].ToString();

                treatyn = dtAction.Rows[0]["TREAT_YN"].ToString();
                if (treatyn.Equals("Y")) cboTreatYN.Checked = true;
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

            oi.TreatYN = dr["TREAT_YN"].ToString();

            oi.strIsDoosanItem = dr["ISDOOSAN_ITEM"].ToString();

            oi.SpecLower = dr["SPEC_LOWER"].ToString();
            oi.SpecMid = dr["SPEC_MID"].ToString();
            oi.SpecUpper = dr["SPEC_UPPER"].ToString();

            setDataRow(oi);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cboCheckCode.Text))
            {
                MessageBox.Show(MultiLanguageInfo.Info.GetTranslatedWord("조치방안을 선택하여 주십시오."), MultiLanguageInfo.Info.GetTranslatedWord("확인"), MessageBoxButtons.OK);
                return;
            }

            string strCheckPoint = cboCheckCode.SelectedValue.ToString();

            if (cboTreatYN.Checked) spi.TreatYN = "Y";
            else spi.TreatYN = "N";

            try
            {
                Query.Instance.SaveSpecOut(spi, strCheckPoint);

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
    }   // end of class

}   // end of namespace
