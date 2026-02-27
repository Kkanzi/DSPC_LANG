using System;
using RawInput_dll;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Forms;
using System.Collections.Generic;
using DevExpress.XtraGrid.Columns;
using Solva.Framework.Data;
using System.Data;
using Customer.Framework.Data;

namespace Keyboard
{
    public partial class Keyboard : BaseForm
    {
        private readonly RawInput _rawinput;
        
        const bool CaptureOnlyInForeground = true;

        private System.Collections.Concurrent.ConcurrentQueue<String> _barCodeQueue = new System.Collections.Concurrent.ConcurrentQueue<string>();
        List<char> _barcode = new List<char>(10);

        DataTable dtDevice = new DataTable();

        public Keyboard()
        {
            InitializeComponent();

            //doQuery();

            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            _rawinput = new RawInput(Handle, CaptureOnlyInForeground, dtDevice, true);
            _rawinput.AddMessageFilter();   // Adding a message filter will cause keypresses to be handled
            _rawinput.KeyPressed += OnKeyPressed;

            cMenuDelete();
            initGrid();
            doQuery();
        }

        private void initGrid()
        {
            // 정보
            int idxColumnCount = 0;

            // 컬럼설정
            GridColumn gridCol = null;
            XGridUtils.InitDevGrid(this.gdDevice, null);

            // 텍스트 컬럼
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gdDevice, "CUD_CHAR", "CRUD", false, false, false, 40, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gdDevice, "INDEX_KEY", "코드", true, true, false, 80, idxColumnCount++);
           
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gdDevice, "DeviceName", "계측기 코드", true, false, true, 500, idxColumnCount++);

            gridCol = XGridUtils.DevGrid_Add_Cell(this.gdDevice, "DeviceType", "계측기 타입", true, true, false, 80, idxColumnCount++);
   
            gridCol = XGridUtils.DevGrid_Add_Cell(this.gdDevice, "DeviceTypeName", "계측기 타입 이름", true, false, true, 150, idxColumnCount++);
           
            // 그리드 기본세팅
            base.InitGrid(this.gdDevice, "CUD_CHAR", true);
        }

        public override void doQuery()
        {
            dtDevice = Query.Instance.GetDeviceList();
            this.gdDevice.DataSource = dtDevice;
            this.gvDevice.BestFitColumns();
        }

        public override void doDelete()
        {
            DataTable dtData = this.gdDevice.DataSource as DataTable;
            if (dtData != null)
            {
                DialogResult dResult = MessageBox.Show("정말로 데이터를 삭제하시겠습니까?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dResult == System.Windows.Forms.DialogResult.Yes)
                {
                    foreach (DataRow dr in dtData.Rows)
                    {
                        switch (dr["CUD_CHAR"].ToString())
                        {
                            case "D":
                                Query.Instance.DeleteDevice(dr);
                                break;
                        }
                    }

                    // 변경내용 조회
                    this.doQuery();
                }
            }
        }

        private void OnKeyPressed(object sender, RawInputEventArg e)
        {
            if (e.KeyPressEvent.Message != myWin32.WM_KEYDOWN) return;

            lbHandle.Text = e.KeyPressEvent.DeviceHandle.ToString();
            lbType.Text = e.KeyPressEvent.DeviceType;
            txtName.Text = e.KeyPressEvent.DeviceName;
            lbDescription.Text = e.KeyPressEvent.Name;
            lbKey.Text = e.KeyPressEvent.VKey.ToString(CultureInfo.InvariantCulture);
            lbNumKeyboards.Text = _rawinput.NumberOfKeyboards.ToString(CultureInfo.InvariantCulture);
            lbVKey.Text = e.KeyPressEvent.VKeyName;
            lbSource.Text = e.KeyPressEvent.Source;
            lbKeyPressState.Text = e.KeyPressEvent.KeyPressState;
            lbMessage.Text = string.Format("0x{0:X4} ({0})", e.KeyPressEvent.Message);

            char data = (char)myWin32.MapVirtualKey((uint)e.KeyPressEvent.VKey, 2);

            if (data == (char)Keys.Enter || data == (char)Keys.Tab)
            {
                if (_barcode.Count > 1)
                {
                    string strBarcodeData = new string(_barcode.ToArray());

                    _barCodeQueue.Enqueue(strBarcodeData);

                    string barCode = string.Empty;
                    if (_barCodeQueue.TryDequeue(out barCode))
                    {
                        string[] tmpdata = barCode.Split(new char[] { '\r' });

                        string strData1 = tmpdata[0].ToString().ToUpper();

                        string[] strData2 = strData1.Split(' ');

                        string strData = string.Empty;

                        int strlenth = strData2.Length;
                        if (strlenth > 0)
                        {
                            strData = strData2[(strlenth - 1)];
                        }
                        else
                        {
                            strData = strData2[0];
                        }

                        if (!string.IsNullOrEmpty(strData))
                        {
                            if (strData.Contains("★"))
                            {
                                strData = strData.Replace("★", "");
                            }

                            textBox1.Text = strData;

                            if (!string.IsNullOrEmpty(e.KeyPressEvent.DeviceName))
                            {
                                if (dtDevice != null && dtDevice.Rows.Count > 0)
                                {
                                    DataRow[] drs = dtDevice.Select($@"DeviceName = '{e.KeyPressEvent.DeviceName}'");
                                    if (drs == null || drs.Length == 0)
                                    {
                                        Query.Instance.InsertDevice(e.KeyPressEvent.DeviceName, e.KeyPressEvent.DeviceType, e.KeyPressEvent.Name);
                                        doQuery();
                                    }
                                }
                                else
                                {
                                    Query.Instance.InsertDevice(e.KeyPressEvent.DeviceName, e.KeyPressEvent.DeviceType, e.KeyPressEvent.Name);
                                    doQuery();
                                }
                            }
                        }
                    }
                }

                _barcode.Clear();
            }
            else if (data != (char)Keys.Down && data != (char)Keys.Up && data != (char)Keys.Left && data != (char)Keys.Right && data != (char)Keys.Back)
            {
                _barcode.Add(data);
            }
        }

        private void Keyboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            _rawinput.KeyPressed -= OnKeyPressed;
        }

        private static void CurrentDomain_UnhandledException(Object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;

            if (null == ex) return;

            Debug.WriteLine("Unhandled Exception: " + ex.Message);
            Debug.WriteLine("Unhandled Exception: " + ex);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                doDelete();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
