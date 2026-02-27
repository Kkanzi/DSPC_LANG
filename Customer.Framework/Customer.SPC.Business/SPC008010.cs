using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;
using Customer.Framework.Data;
using Solva.Framework.Comm;
using Solva.Framework.Data;
using System.Data.SqlClient;

namespace Customer.SPC.Business
{
    public partial class SPC008010 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        DataTable dtData = new DataTable();

        public SPC008010()
        {
            InitializeComponent();
        }

        // 폼로드
        private void SPC006050_Load(object sender, EventArgs e)
        {
            LoadAbnormalSetup();
        }

        private void LoadAbnormalSetup()
        {
            dtData = Query.Instance.GetAbnormalSetup();

            lblSeq1.Text = dtData.Rows[0]["ABNO_SEQ"].ToString();
            lblSeq2.Text = dtData.Rows[1]["ABNO_SEQ"].ToString();
            lblSeq3.Text = dtData.Rows[2]["ABNO_SEQ"].ToString();
            lblSeq4.Text = dtData.Rows[3]["ABNO_SEQ"].ToString();
            lblSeq5.Text = dtData.Rows[4]["ABNO_SEQ"].ToString();
            lblSeq6.Text = dtData.Rows[5]["ABNO_SEQ"].ToString();
            lblSeq7.Text = dtData.Rows[6]["ABNO_SEQ"].ToString();
            lblSeq8.Text = dtData.Rows[7]["ABNO_SEQ"].ToString();


            txt1.Text = dtData.Rows[0]["ABNO_STANDARD"].ToString();
            txt2.Text = dtData.Rows[1]["ABNO_STANDARD"].ToString();
            txt3.Text = dtData.Rows[2]["ABNO_STANDARD"].ToString();
            txt4.Text = dtData.Rows[3]["ABNO_STANDARD"].ToString();
            txt5.Text = dtData.Rows[4]["ABNO_STANDARD"].ToString();
            txt6.Text = dtData.Rows[5]["ABNO_STANDARD"].ToString();
            txt7.Text = dtData.Rows[6]["ABNO_STANDARD"].ToString();
            txt8.Text = dtData.Rows[7]["ABNO_STANDARD"].ToString();


            checkEdit1.Checked = dtData.Rows[0]["ABNO_USEYN"].ToString().Equals("Y");
            checkEdit2.Checked = dtData.Rows[1]["ABNO_USEYN"].ToString().Equals("Y");
            checkEdit3.Checked = dtData.Rows[2]["ABNO_USEYN"].ToString().Equals("Y");
            checkEdit4.Checked = dtData.Rows[3]["ABNO_USEYN"].ToString().Equals("Y");
            checkEdit5.Checked = dtData.Rows[4]["ABNO_USEYN"].ToString().Equals("Y");
            checkEdit6.Checked = dtData.Rows[5]["ABNO_USEYN"].ToString().Equals("Y");
            checkEdit7.Checked = dtData.Rows[6]["ABNO_USEYN"].ToString().Equals("Y");
            checkEdit8.Checked = dtData.Rows[7]["ABNO_USEYN"].ToString().Equals("Y");
        }
        
        private void SaveAbnormalSetup()
        {
            string abnoSeq = string.Empty;
            string abnoStandard = string.Empty;
            string abnoYn = string.Empty;

            abnoSeq = lblSeq1.Text;
            abnoStandard = txt1.Text;
            abnoYn = (checkEdit1.Checked) ? "Y" : "N";
            Query.Instance.SaveAbnormalSetup(abnoSeq, abnoStandard, abnoYn);

            abnoSeq = lblSeq2.Text;
            abnoStandard = txt2.Text;
            abnoYn = (checkEdit2.Checked) ? "Y" : "N";
            Query.Instance.SaveAbnormalSetup(abnoSeq, abnoStandard, abnoYn);

            abnoSeq = lblSeq3.Text;
            abnoStandard = txt3.Text;
            abnoYn = (checkEdit3.Checked) ? "Y" : "N";
            Query.Instance.SaveAbnormalSetup(abnoSeq, abnoStandard, abnoYn);

            abnoSeq = lblSeq4.Text;
            abnoStandard = txt4.Text;
            abnoYn = (checkEdit4.Checked) ? "Y" : "N";
            Query.Instance.SaveAbnormalSetup(abnoSeq, abnoStandard, abnoYn);

            abnoSeq = lblSeq5.Text;
            abnoStandard = txt5.Text;
            abnoYn = (checkEdit5.Checked) ? "Y" : "N";
            Query.Instance.SaveAbnormalSetup(abnoSeq, abnoStandard, abnoYn);

            abnoSeq = lblSeq6.Text;
            abnoStandard = txt6.Text;
            abnoYn = (checkEdit6.Checked) ? "Y" : "N";
            Query.Instance.SaveAbnormalSetup(abnoSeq, abnoStandard, abnoYn);

            abnoSeq = lblSeq7.Text;
            abnoStandard = txt7.Text;
            abnoYn = (checkEdit7.Checked) ? "Y" : "N";
            Query.Instance.SaveAbnormalSetup(abnoSeq, abnoStandard, abnoYn);

            abnoSeq = lblSeq8.Text;
            abnoStandard = txt8.Text;
            abnoYn = (checkEdit8.Checked) ? "Y" : "N";
            Query.Instance.SaveAbnormalSetup(abnoSeq, abnoStandard, abnoYn);
        }

        // 저장
        public override void doSave()
        {
            SaveAbnormalSetup();
        }

        // 엑셀저장
        public override void doDownload()
        {
            
        }
    }
}
