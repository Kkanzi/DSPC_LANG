using DevExpress.XtraGrid.Views.Grid;
using RawInput_dll;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Customer.Framework.Data
{
    public class clsVirualDiviceInput
    {
        public System.Collections.Concurrent.ConcurrentQueue<String> _barCodeQueue = new System.Collections.Concurrent.ConcurrentQueue<string>();
        public List<char> _barcode = new List<char>(10);
        private Dictionary<int, Dictionary<string, object>> gridData = new Dictionary<int, Dictionary<string, object>>();

        public bool GetDeviceData(GridView view, int VKey)
        {
            bool useDevice = false;

            int tmpVkey = myWin32.GetCVal((char)VKey);
            Debug.WriteLine($@"(GetCasQcMng) 0) KeyValue : {tmpVkey}");

            //char data = (char)e.KeyPressEvent.VKey;
            char data = (char)myWin32.MapVirtualKey((uint)tmpVkey, 2);

            Debug.WriteLine($@"(GetCasQcMng) 1) data : {data}, KeyValue : {tmpVkey}");

            //Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "OnKeyPressed", $@"1) data : {data}, KeyValue : {e.KeyPressEvent.VKey}");

            if (tmpVkey == (int)Keys.Enter || tmpVkey == (int)Keys.Tab)
            {
                if (_barcode.Count > 1)
                {
                    string strBarcodeData = new string(_barcode.ToArray());

                    //Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "OnKeyPressed", $@"2) strBarcodeData : {strBarcodeData}");
                    Debug.WriteLine($@"(GetCasQcMng) 2) strBarcodeData : {strBarcodeData}");
                    _barCodeQueue.Enqueue(strBarcodeData);

                    string barCode = string.Empty;
                    if (_barCodeQueue.TryDequeue(out barCode))
                    {
                        string[] tmpTata = barCode.Split(new char[] { '\r' });

                        string strData1 = tmpTata[0].ToString().ToUpper();

                        //Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "InputMeasureData_KeyPress(3)", $@"strData1 : {strData1}");
                        Debug.WriteLine($@"(GetCasQcMng) 3) strData1 : {strData1}");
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

                        //Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "InputMeasureData_KeyPress(4)", $@"strData : {strData}");
                        Debug.WriteLine($@"(GetCasQcMng) 4) strData : {strData}");
                        if (!string.IsNullOrEmpty(strData))
                        {
                            if (strData.Contains("★"))
                            {
                                strData = strData.Replace("★", "");
                            }
                            //Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "InputMeasureData_KeyPress(5)", $@"strData : {strData}");
                            Debug.WriteLine($@"(GetCasQcMng) 5) strData : {strData}");
                            double value = 0;
                            bool result = double.TryParse(strData, out value);
                            if (result)
                            {
                                view.SetFocusedValue(value.ToString());
                                AddToDictionary(view.FocusedRowHandle, view.FocusedColumn.FieldName, value);
                                //Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "OnKeyPressed", $@"3) value : {value}");
                                Debug.WriteLine($@"(GetCasQcMng) 6) value : {value}");

                                // 계측기에서 할당된 값인지아닌지 체크하기위함
                                // 계수형 데이터 입력의 경우 계측기에 의한 입력데이터는 스펙상하한의 값과 비교하여 
                                // 합/불 판정을 해야하기때문에.
                                useDevice = true;
                            }
                        }
                    }
                }

                _barcode.Clear();
            }
            else
            {
                _barcode.Add(data);
            }

            // 모든 메서드가 정상종료되고나서 return되야하기때문에 제일마지막구문에 추가
            return useDevice;
        }

        private void AddToDictionary(int rowHandle, string columnName, object value)
        {
            // 행이 Dictionary에 없으면 새로운 Dictionary를 생성합니다.
            if (!gridData.ContainsKey(rowHandle))
            {
                gridData[rowHandle] = new Dictionary<string, object>();
            }

            // 열과 값을 Dictionary에 추가 또는 업데이트합니다.
            if (gridData[rowHandle].ContainsKey(columnName))
            {
                // 중복된 rowHandle 및 columnName이 있으면 업데이트합니다.
                gridData[rowHandle][columnName] = value;
            }
            else
            {
                // 중복된 rowHandle 및 columnName이 없으면 추가합니다.
                gridData[rowHandle].Add(columnName, value);
            }
        }

        public object GetValueFromDictionary(int rowHandle, string columnName)
        {
            try
            {
                if (gridData.ContainsKey(rowHandle) && gridData[rowHandle].ContainsKey(columnName))
                {
                    return gridData[rowHandle][columnName];
                }
            }
            catch
            {
                return null;
            }

            return null;
        }

        public void RemoveValueFromDictionary(int rowHandle, string columnName)
        {
            if (gridData.ContainsKey(rowHandle) && gridData[rowHandle].ContainsKey(columnName))
            {
                gridData[rowHandle].Remove(columnName);
            }
        }

        public object AllRemoveValueFromDictionary(string columnName)
        {
            try
            {
                foreach (var item in gridData.Values)
                {
                    // 키가 존재하면 제거
                    if (item.ContainsKey(columnName))
                    {
                        item.Remove(columnName);
                    }
                }
            }
            catch
            {
                return null;
            }

            return null;
        }

        public void ClearDictionary()
        {
            gridData.Clear();
        }

        public void AddValue(char data)
        {
            _barcode.Add(data);
        }

        public void ClearValue()
        {
            _barcode.Clear();
        }
    }
}
