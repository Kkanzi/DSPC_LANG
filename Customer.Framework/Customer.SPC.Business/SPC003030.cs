using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Customer.Framework.Data;
using Solva.Framework.Data;

namespace Customer.SPC.Business
{
    // 관리도 일괄조회
    public partial class SPC003030 : BaseForm
    {
        // 관리항목 선택팝업
        popInspectionSelect pop = new popInspectionSelect();

        // 유져컨트롤 리스트
        List<Control> liChart = new List<Control>();
 
        // 생성자
        public SPC003030()
        {
            InitializeComponent();
        }

        // 폼로드
        private void SPC003030_Load(object sender, EventArgs e)
        {
            // DB Helper연결
            pop.DbHelper = this.DbHelper;

            // 화면 초기설정
            this.initControls();
        }

        // 화면 초기설정
        private void initControls()
        {    
        }

         #region 툴바버튼
        
        // 초기화
        private void doClear()
        {
            for (int i = 0; i < liChart.Count; i++)
            {
                int idxPage = i / 4;

                if (idxPage > 0)
                {
                    this.xtabControlChart.TabPages[idxPage].PageVisible = false;
                }

                TableLayoutPanel tablePanel = null;

                switch (idxPage)
                {
                    case 0:
                        tablePanel = this.tableLayoutPanel1;
                        break;
                    case 1:
                        tablePanel = this.tableLayoutPanel2;
                        break;
                    case 2:
                        tablePanel = this.tableLayoutPanel3;
                        break;
                    case 3:
                        tablePanel = this.tableLayoutPanel4;
                        break;
                    case 4:
                        tablePanel = this.tableLayoutPanel5;
                        break;
                    case 5:
                        tablePanel = this.tableLayoutPanel6;
                        break;
                    default:
                        break;
                }

                tablePanel.Controls.Remove(liChart[i]);
            }

            this.liChart.Clear();
        }

        // 조회
        public override void doQuery()
        {
            // 정량인 항목만 보이도록
            pop.QuaType = QuaType.qtAll;

            // 멀티선택
            this.pop.MultiSelect = true;

            if (pop.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                // 초기화
                this.doClear();

                List<InspectionSelectInfo> items = pop.selectedItems;

                this.txtFact.Text = items[0].FactName;      // 공장명
                this.txtLine.Text = items[0].LineName;
                this.txtProc.Text = items[0].ProcName;      // 공정명
                this.txtGodsId.Text = items[0].GodsId;      // 품번
                this.txtGodsName.Text = items[0].GodsName;  // 품명

                for (int i = 0; i < items.Count; i++)
                {
                    int idxPage = i / 4;
                    int idxPosition = i % 4; ;

                    if (idxPage > 0)
                    {
                        this.xtabControlChart.TabPages[idxPage].PageVisible = true;
                    }

                    TableLayoutPanel tablePanel = null;
                    
                    switch (idxPage)
                    {
                        case 0:
                            tablePanel = this.tableLayoutPanel1;
                            break;
                        case 1:
                            tablePanel = this.tableLayoutPanel2;
                            break;
                        case 2:
                            tablePanel = this.tableLayoutPanel3;
                            break;
                        case 3:
                            tablePanel = this.tableLayoutPanel4;
                            break;
                        case 4:
                            tablePanel = this.tableLayoutPanel5;
                            break;
                        case 5:
                            tablePanel = this.tableLayoutPanel6;
                            break;
                        default :
                            break;
                    }


                    InspectionSelectInfo info = items[i];

                    if (info.QuaType == "N")    // 정량
                    {
                        ucContinuosChart chart = new ucContinuosChart();
                        this.liChart.Add(chart);
                        tablePanel.Controls.Add(chart);
                        chart.Dock = DockStyle.Fill;

                        // 데이터 설정
                        chart.setData(info, this.DbHelper);
                    }
                    else if (info.QuaType == "T")
                    {

                    }
                    else                        // 정성
                    {
                        ucDiscreteChart chart = new ucDiscreteChart();
                        this.liChart.Add(chart);
                        tablePanel.Controls.Add(chart);
                        chart.Dock = DockStyle.Fill;

                        // 데이터 설정
                        chart.setData(info, this.DbHelper);
                    }

                }   // end of for

            }   // end of if
        }

        #endregion

    }   // end of class

}   // end of namespace
