using System;
using System.Data;
using Customer.Framework.Data;
using Solva.Framework.Data;
using System.Windows.Forms;

namespace Customer.SPC.Business
{
    // 계수형 관리도
    public partial class SPC003020 : BaseForm
    {
        // 관리항목 선택팝업
        popInspectionSelect pop = new popInspectionSelect();

        // 이상점 변동사항 체크 시점
        bool bOutlierCheck = false;
        // 생성자
        public SPC003020()
        {
            InitializeComponent();
        }

        // 폼로드
        private void SPC003020_Load(object sender, EventArgs e)
        {
            // DB Helper연결
            pop.DbHelper = this.DbHelper;

            // 화면 초기설정
            this.initControls();
        }

        // 화면 초기설정
        private void initControls()
        {
            // 탭컨트롤 naming
            this.xtraTabPage1.Text = "관리도";
            this.xtraTabPage2.Text = "데이터";

            // 이상점 콤보박스 설정
            string[] itemValues = new string[] { "1" };
            foreach (string value in itemValues)
            {
                bool bChecked = true;
                bChecked = (value == "1") ? true : false;

                this.ccbOutlier.Properties.Items.Add(value, bChecked);
            }

            ccbOutlier.EditValue = "1";

            // 이 시점 이후로 이상점 변경 체크
            this.bOutlierCheck = true;
        }

        #region 툴바버튼

        // 조회
        public override void doQuery()
        {
            // 정량인 항목만 보이도록
            pop.QuaType = QuaType.qtL;

            // 싱글 선택
            this.pop.MultiSelect = false;
            this.pop.StartPosition = FormStartPosition.CenterParent;

            if (pop.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                // 코드 유틸
                CodeUtils cu = new CodeUtils(this.DbHelper);
                
                InspectionSelectInfo info = this.pop.selectedItems[0];
                this.txtHQ.Text = info.HQ_Name;
                this.txtHQUNIT.Text = info.HQUNIT_Name;
                this.txtFact.Text = info.FactName;      // 공장명
                this.txtProc.Text = info.ProcName;      // 공정명
                this.txtChart.Text = cu.getCodeText("charttype", info.ChartCode);   // 관리도 종류
                this.txtGodsId.Text = info.GodsId;      // 품번
                this.txtGodsName.Text = info.GodsName;  // 품명
                this.txtInspName.Text = info.InspName;  // 항목
                

                // 데이터 쿼리
                DataTable dtData = Query.Instance.GetInspectChoiceData(info);

                // 데이터가 있는 경우만 처리
                if (dtData != null && dtData.Rows.Count > 0)
                {
                    // 데이터탭
                    this.gridData.DataSource = dtData;

                    gridView1.Columns["INSPECT_DT"].SortIndex = 0;
                    gridView1.Columns["INSPECT_DT"].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;

                    // P차트 지원
                    if (info.ChartCode != "p") return;

                    // 관리도탭
                    this.drawControlChart(dtData, info);
                }
                else
                {
                    MessageBox.Show("데이터가 존재하지 않습니다.", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // 관리도 그리기 (P차트)
        private void drawControlChart(DataTable dtData, InspectionSelectInfo info)
        {
            // P관리도 그리기
            this.ucChartAttributes1.ShowXAxisLabel = true;
            this.ucChartAttributes1.ShowYAxisLabel = true;
            this.ucChartAttributes1.PositionOfDeciaml = 4;
            this.ucChartAttributes1.EnableYAxisZoomAndScroll = this.chkScale.Checked;
            this.ucChartAttributes1.ShowTrendRule1 = true;
            this.ucChartAttributes1.ShowTrendRule2 = true;
            this.ucChartAttributes1.ShowTrendRule3 = true;
            this.ucChartAttributes1.ShowTrendRule4 = true;
            this.ucChartAttributes1.setDataForPChart(dtData, "LOT_ID", "PRODUCT_CNT", "BAD_CNT");
            
            // 통계량 계산하기
            double dPbar = this.ucChartAttributes1.getPbar(dtData, "PRODUCT_CNT", "BAD_CNT");
            double dTotalCount = Convert.ToDouble(dtData.Compute("Sum(PRODUCT_CNT)", ""));
            double dBadCount = Convert.ToDouble(dtData.Compute("Sum(BAD_CNT)", ""));
            double dTemp = double.NaN;

            DataRow dr = null;
            DataTable dtStatData = new DataTable();
            dtStatData.Columns.Add("Col1", typeof(string));
            dtStatData.Columns.Add("Col2", typeof(string));

            dr = dtStatData.NewRow();
            dr["Col1"] = "P Bar(CL)";
            dr["Col2"] = Math.Round(dPbar, 4);
            dtStatData.Rows.Add(dr);

            dr = dtStatData.NewRow();
            dr["Col1"] = "PPM";
            dr["Col2"] = Math.Round(dPbar * 1000000, 0);
            dtStatData.Rows.Add(dr);

            dr = dtStatData.NewRow();
            dr["Col1"] = "Pp";
            dTemp = -Solva.STAT.Basic.NormalDistributionLib.NormInv(dBadCount/dTotalCount) / 3;
            dr["Col2"] = dPbar == 0 ? "∞" : Math.Round(dTemp, DataInfo.DecimalPointCpPpk).ToString();
            dtStatData.Rows.Add(dr);

            dr = dtStatData.NewRow();
            dr["Col1"] = "PpK";
            dTemp = (-Solva.STAT.Basic.NormalDistributionLib.NormInv(dBadCount / dTotalCount) - 0.5) / 3;
            dr["Col2"] = dPbar == 0 ? "∞" : Math.Round(dTemp, DataInfo.DecimalPointCpPpk).ToString();
            dtStatData.Rows.Add(dr);

            dr = dtStatData.NewRow();
            dr["Col1"] = "Zst";
            dTemp =  -Solva.STAT.Basic.NormalDistributionLib.NormInv(dBadCount / dTotalCount);
            dr["Col2"] = dPbar == 0 ? "∞" : Math.Round(dTemp, DataInfo.DecimalPointEtcStat).ToString();
            dtStatData.Rows.Add(dr);

            dr = dtStatData.NewRow();
            dr["Col1"] = "Zlt";
            dTemp = -Solva.STAT.Basic.NormalDistributionLib.NormInv(dBadCount / dTotalCount) - 0.5;
            dr["Col2"] = dPbar == 0 ? "∞" : Math.Round(dTemp, DataInfo.DecimalPointEtcStat).ToString();
            dtStatData.Rows.Add(dr);

            this.gridStat1.DataSource = dtStatData;
        }

        #endregion

        // 스케일 조정
        private void chkScale_CheckedChanged(object sender, EventArgs e)
        {
            this.ucChartAttributes1.EnableYAxisZoomAndScroll = this.chkScale.Checked;
        }

        private void ccbOutlier_EditValueChanged(object sender, EventArgs e)
        {
            if (this.bOutlierCheck)
            {
                initChartAbnormal();
            }   // end of if
        }

        private void initChartAbnormal()
        {
            string[] outLier = this.ccbOutlier.Text.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);

            this.ucChartAttributes1.ShowTrendRule1 = false;
            
            foreach (string value in outLier)
            {
                switch (value.Trim())
                {
                    case "1":
                        this.ucChartAttributes1.ShowTrendRule1 = true;
                        this.ucChartAttributes1.ShowTrendRule1 = true;
                        break;
                }

            }   // end of foreach
        }

        private void btnShowRule_Click(object sender, EventArgs e)
        {
            popOutlierGuide pop = new popOutlierGuide(true);
            pop.StartPosition = FormStartPosition.CenterParent;
            pop.ShowDialog();
        }
    }   // end of class

}   // end of namespace
