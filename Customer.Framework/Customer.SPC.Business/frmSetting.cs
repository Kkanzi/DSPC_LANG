using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors.Controls;
using Customer.Framework.Data;
using Solva.Framework.DB;
using DevExpress.XtraEditors;

namespace Customer.SPC.Business
{
    public partial class frmSetting : Form
    {
        // 선택된 항목정보
        private List<string> selectedItems = new List<string>();

        // 저장된 항목 파일
        private string spcConfigFile = System.IO.Path.Combine(Application.StartupPath, "spcConfig.ini");

        // 생성자
        public frmSetting()
        {
            InitializeComponent();
        }

        // 폼로드
        private void frmSetting_Load(object sender, EventArgs e)
        {
            // 공장 로딩
            LoadFactId();

            // 저장된 설정 읽기
            if (System.IO.File.Exists(spcConfigFile))
            {
                loadItems(spcConfigFile);
            }
        }

        // 사업부
        private void LoadFactId()
        {
            DataTable dtPlant = Query.Instance.GetFactory();
            listPlant.DataSource = dtPlant;
            listPlant.DisplayMember = "FACT_NAME";
            listPlant.ValueMember = "FACT_ID";
            listPlant.SelectedIndex = -1;
            listPlant.SelectedIndex = 0;
        }

        // 고객정보
        private void LoadProcId(string factId)
        {
            DataTable dtProcess = Query.Instance.GetProcId(factId);
            gdProcess.DataSource = dtProcess;

            textEdit5.Text = "공정" + " / " + listProcess.DataRowCount.ToString() + " (개)";
        }

        private void LoadGoods()
        {
            if (listPlant.SelectedValue == null || gdProcess.DataSource == null || listProcess.DataRowCount == 0) return;
            DataRow datarow = listProcess.GetFocusedDataRow();
            string factId = datarow["FACT_ID"].ToString();
            string Line = datarow["LINE_ID"].ToString();
            string procId = datarow["PROC_ID"].ToString();
            DataTable dtData = Query.Instance.GetGodsId(factId, procId, Line);
            listGods.DataSource = dtData;
            listGods.DisplayMember = "GODS_ID";
            listGods.ValueMember = "GODS_ID";
        }

        // 항목 선택
        private void btnChoose_Click(object sender, EventArgs e)
        {
            if (listGods.CheckedItems.Count < 1)
            {
                MessageBox.Show("선택된 항목이 없습니다.", "확인", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataRow datarow = listProcess.GetFocusedDataRow();
            string factId = datarow["FACT_ID"].ToString();
            string procId = datarow["PROC_ID"].ToString();

            foreach (System.Data.DataRowView item in listGods.CheckedItems)
            {
                string selectedItem = factId + "@" + procId + "@" + item.Row["GODS_ID"].ToString();
                if (!this.selectedItems.Contains(selectedItem))
                {
                    this.selectedItems.Add(selectedItem);
                }
            }

            // 항목 표시
            this.showItems();
        }

        // 항목 제거
        private void btnRemove_Click(object sender, EventArgs e)
        {
            foreach (CheckedListBoxItem item in listSelected.CheckedItems)
            {
                string itemCode = item.Value.ToString();
                this.selectedItems.Remove(itemCode);
            }

            // 항목 표시
            this.showItems();
        }

        // 저장 및 닫기
        private void btnSave_Click(object sender, EventArgs e)
        {
            this.saveItems(spcConfigFile);
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        // 항목 저장
        private void saveItems(string strPath)
        {
            IniHelper iniManager = new IniHelper(strPath);
            iniManager.DeleteSection("Items");

            for (int i = 0; i < this.selectedItems.Count; i++)
            {
                iniManager.WritePair("Items", i.ToString(), this.selectedItems[i]);
            }
        }

        // 항목 읽기
        private void loadItems(string strPath)
        {
            IniHelper iniManager = new IniHelper(strPath);

            // 초기화
            this.selectedItems.Clear();
            string[] items = iniManager.GetPairsBySection("Items");

            if (items != null)
            {
                foreach (string item in items)
                {
                    string[] arrString = item.Split(new string[] { "=" }, StringSplitOptions.RemoveEmptyEntries);
                    this.selectedItems.Add(arrString[1]);
                }
            }

            // 항목 표시
            this.showItems();
        }

        // 선택된 항목표시
        private void showItems()
        {
            // 초기화
            this.listSelected.Items.Clear();

            StringBuilder sb = new StringBuilder();

            foreach (string strItem in this.selectedItems)
            {
                string[] arrItem = strItem.Split(new string[] { "@" }, StringSplitOptions.RemoveEmptyEntries);
                string factId = arrItem[0].Trim();
                string procId = arrItem[1].Trim();
                string godsid = arrItem[2].Trim();

                CheckedListBoxItem clb = new CheckedListBoxItem();
                clb.Description = string.Format("{0}, {1}, {2}", factId, procId, godsid);
                clb.Value = string.Format("{0}@{1}@{2}", factId, procId, godsid);

                this.listSelected.Items.Add(clb);
            }
        }

        private void listProcess_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            try
            {
                listGods.DataSource = null;
                LoadGoods();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void listPlant_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                gdProcess.DataSource = null;
                ListBoxControl control = sender as ListBoxControl;
                string factId = string.Empty;
                if (control.SelectedValue != null)
                {
                    factId = control.SelectedValue.ToString();
                    LoadProcId(factId);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}