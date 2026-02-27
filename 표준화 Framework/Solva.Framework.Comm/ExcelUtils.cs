using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace Solva.Framework.Comm
{
    public class ExcelUtils
    {
        // 그리드 뷰 엑셀로 출력
        public static void GridToExcel(DevExpress.XtraGrid.Views.Grid.GridView gw, string strfilename)
        {
            //바탕화면으로 고정요청 하여 수정
            string path = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

            System.Windows.Forms.SaveFileDialog d = new System.Windows.Forms.SaveFileDialog();

            d.Filter = "Excel 2007 Files(*.xlsx) |*.xlsx| Excel 2003 Files(*.xls) |*.xls";

            d.DefaultExt = "xlsx";
            d.InitialDirectory = path;
            d.FileName = strfilename + ".xlsx";

            if (d.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (d.FilterIndex == 1) // 1 : 2003 xls , 2 : 2007 xlsx   modify 2016.06.18 lyj
                    gw.ExportToXlsx(d.FileName);
                else
                {
                    DevExpress.XtraPrinting.XlsExportOptions op = new DevExpress.XtraPrinting.XlsExportOptions(DevExpress.XtraPrinting.TextExportMode.Text, true, false, false, false, DevExpress.XtraPrinting.WorkbookColorPaletteCompliance.AdjustColorsToDefaultPalette);//655536 넘어도 에러안나게 하는법
                    gw.ExportToXls(d.FileName);
                }
                // 파일 열기
                System.Diagnostics.Process.Start(d.FileName);
            }
        }

        // Excel을 테이블로
        public static DataTable ExceltoTable(List<string> list)
        {
            HSSFWorkbook wb;
            XSSFWorkbook wb2;
            ISheet sheet;
            DataTable dt = new DataTable();
            try
            {
                string ext = list[1].Substring(list[1].LastIndexOf('.') + 1); //openDialog.SafeFileName.Substring(openDialog.SafeFileName.LastIndexOf('.'));
                if (File.Exists(list[0]))
                {
                    if (ext == "xls")
                    {
                        using (FileStream file = new FileStream(list[0], FileMode.Open, FileAccess.Read))
                        {
                            wb = new HSSFWorkbook(file);
                        }

                        sheet = wb.GetSheetAt(0);

                    }
                    else
                    {
                        using (FileStream file = new FileStream(list[0], FileMode.Open, FileAccess.Read))
                        {
                            wb2 = new XSSFWorkbook(file);
                        }

                        sheet = wb2.GetSheetAt(0);
                    }


                    IRow headerRow = sheet.GetRow(0);
                    IEnumerator rows = sheet.GetRowEnumerator();

                    int colCount = headerRow.LastCellNum;
                    int rowCount = sheet.LastRowNum;

                    for (int c = 0; c < colCount; c++)
                        dt.Columns.Add(headerRow.GetCell(c).ToString());

                    int iRow = 0;
                    while (rows.MoveNext())
                    {
                        IRow row;
                        if (iRow != 0)
                        {
                            if (ext == "xls")
                            {
                                row = (HSSFRow)rows.Current;
                            }
                            else
                            {
                                row = (XSSFRow)rows.Current;
                            }
                            DataRow dr = dt.NewRow();

                            for (int i = 0; i < colCount; i++)
                            {
                                ICell cell = row.GetCell(i);

                                if (cell != null)
                                {
                                    if (cell.ToString() != "0")
                                    {
                                        dr[i] = cell.ToString();

                                        if (cell.CellType == CellType.Numeric)
                                        {
                                            if(DateUtil.IsCellDateFormatted(cell))
                                            {
                                                DateTime date = cell.DateCellValue;
                                                ICellStyle style = cell.CellStyle;
                                                // Excel uses lowercase m for month whereas .Net uses uppercase
                                                string format = style.GetDataFormatString().Replace('m', 'M');
                                                dr[i] = date.ToString(format);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        dr[i] = "";
                                    }
                                }
                            }
                            dt.Rows.Add(dr);
                        }

                        iRow++;
                    }
                }

            }
            catch (InvalidOperationException ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.ToString());
                throw;
            }
            catch (IOException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
            }

            return dt;
        }

        // 그리드 뷰 엑셀로 출력
        public static void NPOIGridToExcel(DevExpress.XtraGrid.Views.Grid.GridView gw, string strfilename)
        {
            //바탕화면으로 고정요청 하여 수정
            string path = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

            System.Windows.Forms.SaveFileDialog d = new System.Windows.Forms.SaveFileDialog();

            d.Filter = "Excel 2003 Files(*.xls) |*.xls| Excel 2007 Files(*.xlsx) |*.xlsx";// xml 스프레드시트(*.xml) |*.xml";

            d.DefaultExt = "xlsx";
            d.InitialDirectory = path;
            d.FileName = strfilename + ".xlsx";

            if (d.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (d.FilterIndex == 2) // 1 : 2003 xls , 2 : 2007 xlsx   modify 2016.06.18 lyj
                    gw.ExportToXlsx(d.FileName);
                else
                {
                    DevExpress.XtraPrinting.XlsExportOptions op = new DevExpress.XtraPrinting.XlsExportOptions(DevExpress.XtraPrinting.TextExportMode.Text, true, false, false, false, DevExpress.XtraPrinting.WorkbookColorPaletteCompliance.AdjustColorsToDefaultPalette);//655536 넘어도 에러안나게 하는법
                    gw.ExportToXls(d.FileName);
                }
                // 파일 열기
                System.Diagnostics.Process.Start(d.FileName);
            }
        }

        // 엑셀 업로드 
        public static List<string> OpenExcelFileDialogWin()
        {
            List<string> lstReturn = new List<string>();

            System.Windows.Forms.OpenFileDialog openDialog = new System.Windows.Forms.OpenFileDialog();
            openDialog.InitialDirectory = Environment.CurrentDirectory.Equals(System.Windows.Forms.Application.StartupPath) ? Environment.SpecialFolder.MyDocuments.ToString() : Environment.CurrentDirectory;
            openDialog.Filter = "Excel File (*.xls,*.xlsx) |*.xls;*.xlsx";

            if (openDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string ext = openDialog.SafeFileName.Substring(openDialog.SafeFileName.LastIndexOf('.'));
                if (ext.Equals(".xls") || ext.Equals(".xlsx"))
                {
                    lstReturn.Add(openDialog.FileName);
                    lstReturn.Add(openDialog.SafeFileName);
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("엑셀 파일 형식이 아닙니다.", "경고");
                }
            }
            return lstReturn;
        }

        public static DataTable NPOIExceltoTable(List<string> list)
        {
            HSSFWorkbook wb;
            XSSFWorkbook wb2;
            
            ISheet sheet;
            DataTable dt = new DataTable();
            try
            {
                string ext = list[1].Substring(list[1].LastIndexOf('.') + 1); //openDialog.SafeFileName.Substring(openDialog.SafeFileName.LastIndexOf('.'));
                if (File.Exists(list[0]))
                {
                    if (ext == "xls")
                    {
                        using (FileStream file = new FileStream(list[0], FileMode.Open, FileAccess.Read))
                        {
                            wb = new HSSFWorkbook(file);
                        }

                        sheet = wb.GetSheetAt(0);

                    }
                    else
                    {
                        using (FileStream file = new FileStream(list[0], FileMode.Open, FileAccess.Read))
                        {
                            wb2 = new XSSFWorkbook(file);
                        }

                        sheet = wb2.GetSheetAt(0);
                    }


                    IRow headerRow = sheet.GetRow(0);
                    IEnumerator rows = sheet.GetRowEnumerator();

                    int colCount = headerRow.LastCellNum;
                    int rowCount = sheet.LastRowNum;

                    for (int c = 0; c < colCount; c++)
                        dt.Columns.Add(headerRow.GetCell(c).ToString());

                    while (rows.MoveNext())
                    {
                        IRow row;

                        if (ext == "xls")
                        {
                            row = (HSSFRow)rows.Current;
                        }
                        else
                        {
                            row = (XSSFRow)rows.Current;
                        }

                        DataRow dr = dt.NewRow();

                        for (int i = 0; i < colCount; i++)
                        {
                            ICell cell = row.GetCell(i);

                            if (cell != null)
                                dr[i] = cell.ToString();
                        }
                        dt.Rows.Add(dr);
                    }
                }

            }
            catch (InvalidOperationException ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.ToString());
                throw;
            }
            finally
            {
            }
            return dt;

        }

        public static void ExcelExport(DataTable data, String fileName, bool openAfter)
        {
            //export a DataTable to Excel
            DialogResult retry = DialogResult.Retry;
            OpenFileDialog openFileDialog = new OpenFileDialog();

            while (retry == DialogResult.Retry)
            {
                try
                {
                    using (ExcelWriter writer = new ExcelWriter(fileName))
                    {
                        int rowCnt = 0;
                        int nowSheet = 1;

                        writer.WriteStartDocument();

                        // Write the worksheet contents
                        writer.WriteStartWorksheet("Sheet1");

                        //Write header row
                        writer.WriteStartRow();

                        foreach (DataColumn col in data.Columns)
                            writer.WriteExcelUnstyledCell(col.Caption);
                        writer.WriteEndRow();

                        //write data
                        foreach (DataRow row in data.Rows)
                        {
                            if (rowCnt > 65000 * nowSheet)// 시트추가
                            {
                                writer.WriteEndWorksheet();
                                writer.WriteStartWorksheet("Sheet" + (nowSheet + 1).ToString());

                                //Write header row
                                writer.WriteStartRow();

                                foreach (DataColumn col in data.Columns)
                                    writer.WriteExcelUnstyledCell(col.Caption);
                                writer.WriteEndRow();
                                //changeSheet = false; 
                                nowSheet++;
                            }

                            writer.WriteStartRow();
                            foreach (object o in row.ItemArray)
                            {
                                if (Convert.IsDBNull(o))
                                {
                                    writer.WriteExcelUnstyledCell(String.Empty);
                                }
                                else
                                {
                                    writer.WriteExcelAutoStyledCell(o);
                                }
                            }
                            writer.WriteEndRow();
                            rowCnt++;

                        }

                        // Close up the document
                        writer.WriteEndWorksheet();
                        writer.WriteEndDocument();
                        writer.Close();
                        if (openAfter)
                        {
                            openFileDialog.FileName = fileName;
                            //openFileDialog.ShowDialog();
                            openFileDialog.OpenFile();
                        }
                        retry = DialogResult.Cancel;

                    }
                }
                catch (Exception myException)
                {
                    retry = MessageBox.Show(myException.Message, "Excel Export", MessageBoxButtons.RetryCancel, MessageBoxIcon.Asterisk);
                }
            }
        }

    }   // end of class

    // 추가함 엑셀 클래스 65000건 이상 시트분할.
    public class ExcelWriter : IDisposable
    {
        private XmlWriter _writer;

        public enum CellStyle { General, Number, Currency, DateTime, ShortDate };

        public void WriteStartDocument()
        {
            if (_writer == null) throw new NotSupportedException("Cannot write after closing.");

            _writer.WriteProcessingInstruction("mso-application", "progid=\"Excel.Sheet\"");
            _writer.WriteStartElement("ss", "Workbook", "urn:schemas-microsoft-com:office:spreadsheet");
            WriteExcelStyles();
        }

        public void WriteEndDocument()
        {
            if (_writer == null) throw new NotSupportedException("Cannot write after closing.");

            _writer.WriteEndElement();
        }

        private void WriteExcelStyleElement(CellStyle style)
        {
            _writer.WriteStartElement("Style", "urn:schemas-microsoft-com:office:spreadsheet");
            _writer.WriteAttributeString("ID", "urn:schemas-microsoft-com:office:spreadsheet", style.ToString());
            _writer.WriteEndElement();
        }

        private void WriteExcelStyleElement(CellStyle style, string NumberFormat)
        {
            _writer.WriteStartElement("Style", "urn:schemas-microsoft-com:office:spreadsheet");

            _writer.WriteAttributeString("ID", "urn:schemas-microsoft-com:office:spreadsheet", style.ToString());
            _writer.WriteStartElement("NumberFormat", "urn:schemas-microsoft-com:office:spreadsheet");
            _writer.WriteAttributeString("Format", "urn:schemas-microsoft-com:office:spreadsheet", NumberFormat);
            _writer.WriteEndElement();

            _writer.WriteEndElement();

        }

        private void WriteExcelStyles()
        {
            _writer.WriteStartElement("Styles", "urn:schemas-microsoft-com:office:spreadsheet");

            WriteExcelStyleElement(CellStyle.General);
            WriteExcelStyleElement(CellStyle.Number, "General Number");
            WriteExcelStyleElement(CellStyle.DateTime, "General Date");
            WriteExcelStyleElement(CellStyle.Currency, "Currency");
            WriteExcelStyleElement(CellStyle.ShortDate, "Short Date");

            _writer.WriteEndElement();
        }

        public void WriteStartWorksheet(string name)
        {
            if (_writer == null) throw new NotSupportedException("Cannot write after closing.");

            _writer.WriteStartElement("Worksheet", "urn:schemas-microsoft-com:office:spreadsheet");
            _writer.WriteAttributeString("Name", "urn:schemas-microsoft-com:office:spreadsheet", name);
            _writer.WriteStartElement("Table", "urn:schemas-microsoft-com:office:spreadsheet");
        }

        public void WriteEndWorksheet()
        {
            if (_writer == null) throw new NotSupportedException("Cannot write after closing.");

            _writer.WriteEndElement();
            _writer.WriteEndElement();
        }

        public ExcelWriter(string outputFileName)
        {
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = true;
            _writer = XmlWriter.Create(outputFileName, settings);
        }

        public void Close()
        {
            if (_writer == null) throw new NotSupportedException("Already closed.");

            _writer.Close();
            _writer = null;
        }

        public void WriteExcelColumnDefinition(int columnWidth)
        {
            if (_writer == null) throw new NotSupportedException("Cannot write after closing.");

            _writer.WriteStartElement("Column", "urn:schemas-microsoft-com:office:spreadsheet");
            _writer.WriteStartAttribute("Width", "urn:schemas-microsoft-com:office:spreadsheet");
            _writer.WriteValue(columnWidth);
            _writer.WriteEndAttribute();
            _writer.WriteEndElement();
        }

        public void WriteExcelUnstyledCell(string value)
        {
            if (_writer == null) throw new NotSupportedException("Cannot write after closing.");

            _writer.WriteStartElement("Cell", "urn:schemas-microsoft-com:office:spreadsheet");
            _writer.WriteStartElement("Data", "urn:schemas-microsoft-com:office:spreadsheet");
            _writer.WriteAttributeString("Type", "urn:schemas-microsoft-com:office:spreadsheet", "String");
            _writer.WriteValue(value);
            _writer.WriteEndElement();
            _writer.WriteEndElement();
        }

        public void WriteStartRow()
        {
            if (_writer == null) throw new NotSupportedException("Cannot write after closing.");

            _writer.WriteStartElement("Row", "urn:schemas-microsoft-com:office:spreadsheet");
        }

        public void WriteEndRow()
        {
            if (_writer == null) throw new NotSupportedException("Cannot write after closing.");

            _writer.WriteEndElement();
        }

        public void WriteExcelStyledCell(object value, CellStyle style)
        {
            if (_writer == null) throw new NotSupportedException("Cannot write after closing.");

            _writer.WriteStartElement("Cell", "urn:schemas-microsoft-com:office:spreadsheet");
            _writer.WriteAttributeString("StyleID", "urn:schemas-microsoft-com:office:spreadsheet", style.ToString());
            _writer.WriteStartElement("Data", "urn:schemas-microsoft-com:office:spreadsheet");
            switch (style)
            {
                case CellStyle.General:
                    _writer.WriteAttributeString("Type", "urn:schemas-microsoft-com:office:spreadsheet", "String");
                    break;
                case CellStyle.Number:
                case CellStyle.Currency:
                    _writer.WriteAttributeString("Type", "urn:schemas-microsoft-com:office:spreadsheet", "Number");
                    break;
                case CellStyle.ShortDate:
                case CellStyle.DateTime:
                    _writer.WriteAttributeString("Type", "urn:schemas-microsoft-com:office:spreadsheet", "DateTime");
                    break;
            }
            _writer.WriteValue(value);
            _writer.WriteEndElement();
            _writer.WriteEndElement();
        }

        public void WriteExcelAutoStyledCell(object value)
        {
            if (_writer == null) throw new NotSupportedException("Cannot write after closing.");

            //write the <ss:Cell> and <ss:Data> tags for something
            if (value is Int16 || value is Int32 || value is Int64 || value is SByte ||
                value is UInt16 || value is UInt32 || value is UInt64 || value is Byte)
            {
                WriteExcelStyledCell(value, CellStyle.Number);
            }
            else if (value is Single || value is Double || value is Decimal) //we'll assume it's a currency
            {
                WriteExcelStyledCell(value, CellStyle.Currency);
            }
            else if (value is DateTime)
            {
                //check if there's no time information and use the appropriate style
                WriteExcelStyledCell(value, ((DateTime)value).TimeOfDay.CompareTo(new TimeSpan(0, 0, 0, 0, 0)) == 0 ? CellStyle.ShortDate : CellStyle.DateTime);
            }
            else
            {
                WriteExcelStyledCell(value, CellStyle.General);
            }
        }

        #region IDisposable Members

        public void Dispose()
        {
            if (_writer == null)
                return;

            _writer.Close();
            _writer = null;
        }

        #endregion

    }   // end of class

}   // end of namespace
