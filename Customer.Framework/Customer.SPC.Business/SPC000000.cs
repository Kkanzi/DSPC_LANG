using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using System.Drawing.Imaging;
using Solva.Framework.Data;
using System.IO;
using DevExpress.Utils;
using Customer.Framework.Data;

namespace Customer.SPC.Business
{
    public partial class SPC000000 : BaseForm
    {
        // 다국어를 대비한 네임필드
        string nameField = "NAME_K";

        private bool IsLoaded = false;

        public SPC000000()
        {
            InitializeComponent();
            datYYmm.DateTime = DateTime.Now;
        }

        #region 이벤트
        private void ucMonitoring_Load(object sender, EventArgs e)
        {
            DataTable dtFactory = Query.Instance.GetFactory();

            //DataRow dr = dtFactory.NewRow();
            //dr["FACT_ID"] = "all";
            //dr["FACT_NAME"] = "전체";
            //dtFactory.Rows.InsertAt(dr, 0);

            this.cboFactory.DisplayMember = "FACT_NAME";
            this.cboFactory.ValueMember = "FACT_ID";
            this.cboFactory.DataSource = dtFactory;


            LoadInspDivison();
            LoadData();
            IsLoaded = true;
        }

        private void chartSaupThisMonth_CustomDrawSeriesPoint(object sender, CustomDrawSeriesPointEventArgs e)
        {
            string str = e.LabelText;

            if (decimal.Parse(str) * 100 >= 5)
                e.LabelText = decimal.Round(decimal.Parse(str) * 100, 0).ToString() + "%";
            else
                e.LabelText = "";
        }

        private void ChartA_CustomDrawSeriesPoint(object sender, CustomDrawSeriesPointEventArgs e)
        {
            string str = e.LabelText;
            string SeriesNm = e.Series.Name.ToString();
            if (SeriesNm == "조치율")
            {
                if (double.Parse(str) >= 5)
                    e.LabelText = str + "%";
                else
                    e.LabelText = "";

            }
            else
                e.LabelText = str + "건";
        }

        private void cboInspDivision_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (IsLoaded) LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region  일반함수

        private void LoadInspDivison()
        {
            DataTable dtData = Query.Instance.GetInspectDivision();
            cboInspDivision.DataSource = dtData;
            cboInspDivision.ValueMember = "CODE";
            cboInspDivision.DisplayMember = "NAME";

            if (string.IsNullOrEmpty(UserInfo.InspDivision))
            {
                cboInspDivision.SelectedIndex = 0;
            }
            else
            {
                cboInspDivision.SelectedValue = UserInfo.InspDivision;
            }
        }

        private void LoadData()
        {
            DataRow row = ((DataTable)this.cboFactory.DataSource).Rows[this.cboFactory.SelectedIndex];
            string strFactory = row["FACT_ID"].ToString();

            GetPpkYearData(strFactory);
            PpkDataSet(strFactory);
            GetAbnormalYearData();
            GetBusiGrid();
        }

        private void GetPpkYearData(string strFactory)
        {
            #region chart title
            ChartC.Titles.Clear();
            ChartTitle chartTitle1 = new ChartTitle();
            chartTitle1.Text = DateTime.Now.Year.ToString() + "년 공정능력 등급현황";
            ChartC.Titles.AddRange(new ChartTitle[] { chartTitle1 });
            chartTitle1.Font = new Font("맑은 고딕", 10, FontStyle.Bold);
            #endregion

            string Qry_YY = datYYmm.DateTime.Year.ToString();

            DataTable dtData = Query.Instance.GetCPKMonth(strFactory, Qry_YY, "all", cboInspDivision.SelectedValue.ToString());

            ChartC.Series.Clear();
            if (dtData.Rows.Count > 0)
            {
                DataTable dtSeries = dtData.DefaultView.ToTable(true, new string[] { "DEPARTMENT_NAME" });

                for (int i = 0; i < dtSeries.Rows.Count; i++)
                {
                    DataTable dt = dtData.Select("DEPARTMENT_NAME= '" + dtSeries.Rows[i]["DEPARTMENT_NAME"].ToString() + "'").CopyToDataTable();

                    if (dt.Select("GRADE_PPK = 'A'").Length == 0)
                    {
                        DataRow drow = dtData.NewRow();
                        drow["DEPARTMENT_ID"] = dt.Rows[0]["DEPARTMENT_ID"].ToString();
                        drow["DEPARTMENT_NAME"] = dt.Rows[0]["DEPARTMENT_NAME"].ToString();
                        drow["CNT"] = "0";
                        drow["GRADE_PPK"] = "A";
                        dtData.Rows.Add(drow);

                    }

                    if (dt.Select("GRADE_PPK = 'B'").Length == 0)
                    {
                        DataRow drow = dtData.NewRow();
                        drow["DEPARTMENT_ID"] = dt.Rows[0]["DEPARTMENT_ID"].ToString();
                        drow["DEPARTMENT_NAME"] = dt.Rows[0]["DEPARTMENT_NAME"].ToString();
                        drow["CNT"] = "0";
                        drow["GRADE_PPK"] = "B";
                        dtData.Rows.Add(drow);

                    }

                    if (dt.Select("GRADE_PPK = 'C'").Length == 0)
                    {
                        DataRow drow = dtData.NewRow();
                        drow["DEPARTMENT_ID"] = dt.Rows[0]["DEPARTMENT_ID"].ToString();
                        drow["DEPARTMENT_NAME"] = dt.Rows[0]["DEPARTMENT_NAME"].ToString();
                        drow["CNT"] = "0";
                        drow["GRADE_PPK"] = "C";
                        dtData.Rows.Add(drow);

                    }

                    if (dt.Select("GRADE_PPK = 'D'").Length == 0)
                    {
                        DataRow drow = dtData.NewRow();
                        drow["DEPARTMENT_ID"] = dt.Rows[0]["DEPARTMENT_ID"].ToString();
                        drow["DEPARTMENT_NAME"] = dt.Rows[0]["DEPARTMENT_NAME"].ToString();
                        drow["CNT"] = "0";
                        drow["GRADE_PPK"] = "D";
                        dtData.Rows.Add(drow);

                    }

                    if (dt.Select("GRADE_PPK = 'E'").Length == 0)
                    {
                        DataRow drow = dtData.NewRow();
                        drow["DEPARTMENT_ID"] = dt.Rows[0]["DEPARTMENT_ID"].ToString();
                        drow["DEPARTMENT_NAME"] = dt.Rows[0]["DEPARTMENT_NAME"].ToString();
                        drow["CNT"] = "0";
                        drow["GRADE_PPK"] = "E";
                        dtData.Rows.Add(drow);

                    }
                }
                dtData.DefaultView.Sort = "DEPARTMENT_ID ASC, GRADE_PPK ASC";
                dtData = dtData.DefaultView.ToTable(true);
                DataTable dtDu = dtData.DefaultView.ToTable(true, new string[] { "GRADE_PPK" });

                Series[] series = new Series[dtDu.Rows.Count];

                for (int iSeries = 0; iSeries < dtDu.Rows.Count; iSeries++)
                {
                    series[iSeries] = new Series(dtDu.Rows[iSeries]["GRADE_PPK"].ToString(), ViewType.FullStackedBar);

                    DataTable dtGrade = dtData.Select("GRADE_PPK= '" + dtDu.Rows[iSeries]["GRADE_PPK"].ToString() + "'").CopyToDataTable();

                    for (int i = 0; i < dtGrade.Rows.Count; i++)
                    {
                        series[iSeries].Points.Add(new SeriesPoint(dtGrade.Rows[i]["DEPARTMENT_NAME"].ToString(), double.Parse(dtGrade.Rows[i]["CNT"].ToString())));

                        switch(dtGrade.Rows[i]["GRADE_PPK"].ToString())
                        {
                            case "A": series[iSeries].View.Color = Color.Lime;      break;
                            case "B": series[iSeries].View.Color = Color.PaleGreen; break;
                            case "C": series[iSeries].View.Color = Color.Yellow;    break;
                            case "D": series[iSeries].View.Color = Color.Orange;    break;
                            case "E": series[iSeries].View.Color = Color.Red;       break;
                        }

                        series[iSeries].ArgumentScaleType = ScaleType.Qualitative;
                        series[iSeries].Label.BackColor = Color.Transparent;
                        series[iSeries].Label.Border.Visibility = DefaultBoolean.False;
                        series[iSeries].Label.TextColor = Color.Black;
                    }

                    series[iSeries].LabelsVisibility = DefaultBoolean.True;
                }

                ChartC.Series.AddRange(series);

                ToolTipController controller = new ToolTipController();
                ChartC.ToolTipController = controller;
                controller.ShowBeak = true;

                ChartC.ToolTipOptions.ShowForPoints = true;
                ChartC.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
                ((XYDiagram)ChartC.Diagram).AxisY.Visibility = DefaultBoolean.False;

            }
        }

        private void PpkDataSet(string strFactory)
        {
            ChartC_MM.Titles.Clear();
            ChartTitle chartTitle1 = new ChartTitle();
            chartTitle1.Text = DateTime.Now.Year.ToString() + " 공정능력 추이도";// +GetString(strLang, "SPC000030"); //" 공정능력 추이도";
            ChartC_MM.Titles.AddRange(new ChartTitle[] { chartTitle1 });
            chartTitle1.Font = new Font("맑은 고딕", 10, FontStyle.Bold);

            string Qry_YY = datYYmm.DateTime.Year.ToString();
            string PrvQry_YY = (int.Parse(Qry_YY) - 1).ToString();

            DataTable dtData = Query.Instance.GetCPKTrendCompareData(strFactory, Qry_YY, PrvQry_YY, cboInspDivision.SelectedValue.ToString());

            if (dtData != null && dtData.Rows.Count > 0)
            {

                // 5. 누계 연산
                DataTable dtCopy = dtData.Copy();
                DataRow rr = dtData.NewRow();
                double ppk = 0;
                int cnt = 0;
                double tot_ppk = 1;
                int tot_cnt = 0;

                rr[0] = "ZZ";
                rr[1] = "전체계";// GetString(strLang, "SPC000047");
                for (int mm = 1; mm <= 12; mm++)
                {
                    ppk = 0;
                    cnt = 0;
                    for (int i = 0; i < dtCopy.Rows.Count; i++)
                    {
                        if (dtCopy.Rows[i]["MONTH" + mm.ToString()].ToString() != string.Empty && double.Parse(dtCopy.Rows[i]["MONTH" + mm.ToString()].ToString()) > 0)
                        {
                            if (ppk > 0)
                                ppk *= double.Parse(dtCopy.Rows[i]["MONTH" + mm.ToString()].ToString());
                            else
                                ppk = double.Parse(dtCopy.Rows[i]["MONTH" + mm.ToString()].ToString());
                            cnt++;
                        }
                    }
                    if (cnt > 0)
                        rr["MONTH" + mm.ToString()] = Math.Pow(ppk, (1.0 / Convert.ToDouble(cnt)));
                    else
                        rr["MONTH" + mm.ToString()] = 0;

                    //누계의 년평균
                    if (double.Parse(rr["MONTH" + mm.ToString()].ToString()) > 0)
                    {
                        if (tot_ppk > 0)
                            tot_ppk *= double.Parse(rr["MONTH" + mm.ToString()].ToString());
                        else
                            tot_ppk = double.Parse(rr["MONTH" + mm.ToString()].ToString());
                        tot_cnt++;
                    }
                }
                if (tot_cnt > 0)
                {
                    rr["AVERAGE"] = Math.Pow(tot_ppk, (1.0 / Convert.ToDouble(tot_cnt)));
                }
                else
                    rr["AVERAGE"] = 0;

                //전년실적에 대한 평균
                ppk = 0;
                cnt = 0;
                for (int i = 0; i < dtCopy.Rows.Count; i++)
                {
                    if (dtCopy.Rows[i]["PREV_AVERAGE"].ToString() != string.Empty && double.Parse(dtCopy.Rows[i]["PREV_AVERAGE"].ToString()) > 0)
                    {
                        if (ppk > 0)
                            ppk *= double.Parse(dtCopy.Rows[i]["PREV_AVERAGE"].ToString());
                        else
                            ppk = double.Parse(dtCopy.Rows[i]["PREV_AVERAGE"].ToString());
                        cnt++;
                    }
                }
                if (cnt > 0)
                    rr["PREV_AVERAGE"] = Math.Pow(ppk, (1.0 / Convert.ToDouble(cnt)));
                else
                    rr["PREV_AVERAGE"] = 0;
                dtData.Rows.Add(rr);
            }


            MarkerKind[] mk = { MarkerKind.Circle, MarkerKind.Cross, MarkerKind.Diamond, MarkerKind.Hexagon, MarkerKind.InvertedTriangle, MarkerKind.Pentagon, MarkerKind.Plus, MarkerKind.Square, MarkerKind.Star, MarkerKind.Triangle };
            ChartC_MM.Series.Clear();
            if (dtData.Rows.Count > 0)
            {
                Series[] tmp = new Series[dtData.Rows.Count + 1];
                for (int i = 0; i < dtData.Rows.Count; i++)
                {
                    if (dtData.Rows[i][0].ToString() != "ZZ")
                    {
                        tmp[i] = new Series(dtData.Rows[i][1].ToString(), ViewType.Line);
                        tmp[i].Points.Add(new SeriesPoint(PrvQry_YY.Substring(2, 2) + "(평균)", Math.Round(Convert.ToDouble(dtData.Rows[i]["PREV_AVERAGE"].ToString()), DataInfo.DecimalPointCpPpk)));
                        for (int mm = 0; mm < 12; mm++)
                        {
                            if (dtData.Rows[i]["MONTH" + (mm + 1).ToString()].ToString() != string.Empty && dtData.Rows[i]["MONTH" + (mm + 1).ToString()].ToString() != "0")
                                tmp[i].Points.Add(new SeriesPoint((mm + 1).ToString() + "월", Math.Round(Convert.ToDouble(dtData.Rows[i]["MONTH" + (mm + 1).ToString()].ToString()), DataInfo.DecimalPointCpPpk)));
                            else
                                tmp[i].Points.Add(new SeriesPoint((mm + 1).ToString() + "월", "0"));
                        }

                        tmp[i].Points.Add(new SeriesPoint(Qry_YY.Substring(2, 2) + "(평균)", Math.Round(Convert.ToDouble(dtData.Rows[i]["AVERAGE"].ToString()), DataInfo.DecimalPointCpPpk)));
                        tmp[i].ArgumentScaleType = ScaleType.Qualitative;
                        ((PointSeriesView)tmp[i].View).PointMarkerOptions.Kind = mk[i % 10];

                    }
                    else if (dtData.Rows[i][0].ToString() == "ZZ")
                    {
                        tmp[i + 1] = new Series("년" + dtData.Rows[i][1].ToString(), ViewType.Bar);
                        tmp[i + 1].ArgumentScaleType = ScaleType.Qualitative;
                        string strValue = dtData.Rows[i]["PREV_AVERAGE"].ToString() == "" ? "0" : dtData.Rows[i]["PREV_AVERAGE"].ToString();
                        tmp[i + 1].Points.Add(new SeriesPoint(PrvQry_YY.Substring(2, 2) + "(평균)", Math.Round(Convert.ToDouble(strValue), DataInfo.DecimalPointCpPpk)));
                        tmp[i + 1].Points.Add(new SeriesPoint(Qry_YY.Substring(2, 2) + "(평균)", Math.Round(Convert.ToDouble(dtData.Rows[i]["AVERAGE"].ToString()), DataInfo.DecimalPointCpPpk)));
                        tmp[i] = new Series("월" + dtData.Rows[i][1].ToString(), ViewType.Bar);
                        tmp[i].ArgumentScaleType = ScaleType.Qualitative;
                        for (int mm = 0; mm < 12; mm++)
                        {
                            if (dtData.Rows[i]["MONTH" + (mm + 1).ToString()].ToString() != string.Empty && dtData.Rows[i]["MONTH" + (mm + 1).ToString()].ToString() != "0")
                                tmp[i].Points.Add(new SeriesPoint((mm + 1).ToString() + "월", Math.Round(Convert.ToDouble(dtData.Rows[i]["MONTH" + (mm + 1).ToString()].ToString()), DataInfo.DecimalPointCpPpk)));
                            else
                                tmp[i].Points.Add(new SeriesPoint((mm + 1).ToString() + "월", "0"));
                        }

                    }
                }
                ((BarSeriesView)tmp[dtData.Rows.Count].View).Color = Color.LightBlue;
                ((BarSeriesView)tmp[dtData.Rows.Count].View).FillStyle.FillMode = FillMode.Solid;
                ((BarSeriesView)tmp[dtData.Rows.Count].View).Transparency = 200;

                if (dtData.Rows.Count > 1)
                {
                    ((BarSeriesView)tmp[dtData.Rows.Count - 1].View).Color = Color.Navy;
                    ((BarSeriesView)tmp[dtData.Rows.Count - 1].View).FillStyle.FillMode = FillMode.Solid;
                    ((BarSeriesView)tmp[dtData.Rows.Count - 1].View).Transparency = 200;
                }
                ChartC_MM.Series.AddRange(tmp);
            }
        }

        private void GetAbnormalYearData()
        {
            //발생율 : 이상원인 발생건수/관리항목수*타점수 조치율 : 조치건수/이상원인 발생건수 
            string strYY = datYYmm.DateTime.Year.ToString();

            DataTable dtData = Query.Instance.GetAbnormalYearData(strYY, cboInspDivision.SelectedValue.ToString());

            if (UserInfo.RoleID.Equals(DataInfo.Auditor))
            {
                dtData.Rows.Clear();
            }

            #region chart title
            ChartA.Titles.Clear();
            ChartTitle chartTitle1 = new ChartTitle();
            chartTitle1.Text = strYY + " 누적(이상조치)";
            ChartA.Titles.AddRange(new ChartTitle[] { chartTitle1 });
            chartTitle1.Font = new Font("맑은 고딕", 10, FontStyle.Bold);
            #endregion

            ChartA.Series.Clear();

            if (dtData.Rows.Count > 0)
            {
                Series s1 = new Series("발생건수", ViewType.Bar);
                Series s2 = new Series("조치율", ViewType.Point);

                foreach (DataRow dr in dtData.Rows)
                {
                    s1.Points.Add(new SeriesPoint(dr["FACT_NAME"].ToString(), dr["OCCUR_RULE"].ToString()));
                    s2.Points.Add(new SeriesPoint(dr["FACT_NAME"].ToString(), Math.Round(Convert.ToDouble(dr["ACTION_RULE"].ToString()), DataInfo.DecimalPointEtcStat)));
                }
                s1.ArgumentScaleType = ScaleType.Qualitative;
                s2.ArgumentScaleType = ScaleType.Qualitative;

                ChartA.Series.AddRange(new Series[] { s1, s2 });
                s1.LabelsVisibility = DefaultBoolean.True;
                s2.LabelsVisibility = DefaultBoolean.True;
                ((PointSeriesView)s2.View).PointMarkerOptions.Kind = MarkerKind.Cross;
                ((PointSeriesView)s2.View).PointMarkerOptions.Size = 15;

                ChartA.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
                ChartA.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Left;
                ChartA.Legend.AlignmentVertical = LegendAlignmentVertical.TopOutside;

                ChartA.Legend.Direction = LegendDirection.LeftToRight;//.BottomToTop;

                ((XYDiagram)ChartA.Diagram).AxisY.Visibility = DefaultBoolean.False;
            }
            else
            {
                Series s1 = new Series("발생건수", ViewType.Bar);
                Series s2 = new Series("조치율", ViewType.Point);

                s1.ArgumentScaleType = ScaleType.Qualitative;
                s2.ArgumentScaleType = ScaleType.Qualitative;

                ChartA.Series.AddRange(new Series[] { s1, s2 });
                s1.LabelsVisibility = DefaultBoolean.True;
                s2.LabelsVisibility = DefaultBoolean.True;
                ((PointSeriesView)s2.View).PointMarkerOptions.Kind = MarkerKind.Cross;
                ((PointSeriesView)s2.View).PointMarkerOptions.Size = 15;

                ChartA.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
                ChartA.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Left;
                ChartA.Legend.AlignmentVertical = LegendAlignmentVertical.TopOutside;

                ChartA.Legend.Direction = LegendDirection.LeftToRight;

                ((XYDiagram)ChartA.Diagram).AxisY.Visibility = DefaultBoolean.False;
            }
        }

        private void GetBusiGrid()
        {
            string strYY = datYYmm.DateTime.Year.ToString();
            DataTable dtData = Query.Instance.GetAbnormalMonthData(strYY, cboInspDivision.SelectedValue.ToString());
            MarkerKind[] mk = { MarkerKind.Circle, MarkerKind.Cross, MarkerKind.Diamond, MarkerKind.Hexagon, MarkerKind.InvertedTriangle, MarkerKind.Pentagon, MarkerKind.Plus, MarkerKind.Square, MarkerKind.Star, MarkerKind.Triangle };
            ChartA_MM.Series.Clear();

            if (UserInfo.RoleID.Equals(DataInfo.Auditor))
            {
                dtData.Rows.Clear();
            }

            if (dtData.Rows.Count > 0)
            {
                Series[] tmp = new Series[dtData.Rows.Count];
                for (int i = 0; i < dtData.Rows.Count; i++)
                {
                    tmp[i] = new Series(dtData.Rows[i][1].ToString(), ViewType.Line);
                    for (int mm = 0; mm < 12; mm++)
                    {
                        if (dtData.Rows[i]["MONTH" + (mm + 1).ToString()].ToString() != string.Empty)
                            tmp[i].Points.Add(new SeriesPoint((mm + 1).ToString() + "월", Math.Round(Convert.ToDouble(dtData.Rows[i]["MONTH" + (mm + 1).ToString()].ToString()), DataInfo.DecimalPointEtcStat)));
                        else
                            tmp[i].Points.Add(new SeriesPoint((mm + 1).ToString() + "월", "0"));
                    }

                    tmp[i].ArgumentScaleType = ScaleType.Qualitative;
                    ((PointSeriesView)tmp[i].View).PointMarkerOptions.Kind = mk[i % 10];
                }
                ChartA_MM.Series.AddRange(tmp);

            }
            else
            {
                Series tmp = new Series();
                tmp = new Series("", ViewType.Line);
                tmp.ArgumentScaleType = ScaleType.Qualitative;
                ((PointSeriesView)tmp.View).PointMarkerOptions.Kind = MarkerKind.Circle;
                ChartA_MM.Series.Add(tmp);
            }
            ChartA_MM.Titles.Clear();
            ChartTitle chartTitle1 = new ChartTitle();
            chartTitle1.Text = strYY + " 이상발생조치율 추이도";
            ChartA_MM.Titles.AddRange(new ChartTitle[] { chartTitle1 });
            chartTitle1.Font = new Font("맑은 고딕", 10, FontStyle.Bold);
        }
        #endregion
        
        #region 기타 함수(차트 이미지 저장 관련)
        private void SaveImage(string filename, DevExpress.XtraCharts.ChartControl chart)
        {
            saveFileDialog1.CreatePrompt = false;
            saveFileDialog1.OverwritePrompt = true;
            saveFileDialog1.FileName = filename;
            saveFileDialog1.DefaultExt = "jpg";
            saveFileDialog1.Filter = "JPEG (*.jpg)|*.jpg|Bitmap (*.bmp)|*.bmp|GIF (*.gif)|*.gif|All Files (*.*)|*.*";
            saveFileDialog1.FilterIndex = 0;
            //기본 저장폴더 설정
            saveFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

            DialogResult result = saveFileDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                System.IO.FileStream fs = (System.IO.FileStream)saveFileDialog1.OpenFile();

                //이미지 사이즈 수정시
                ChartControl imgchart = (ChartControl)chart.Clone();
                imgchart.Size = new Size(chart.Width, chart.Height);

                imgchart.ExportToImage(fs, ImageFormat.Jpeg);

                fs.Close();
            }
        }

        private void saveImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string strFileNm = string.Format("{0}-{1}", DateTime.Now.ToShortDateString(), "차트");
            SaveImage(strFileNm, ChartC);
        }

        private void copyChartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            xChartToChipboard(ChartC);
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string strFileNm = string.Format("{0}-{1}", DateTime.Now.ToShortDateString(), "차트");
            SaveImage(strFileNm, ChartC_MM);
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            xChartToChipboard(ChartC_MM);
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string strFileNm = string.Format("{0}-{1}", DateTime.Now.ToShortDateString(), "차트");
            SaveImage(strFileNm, ChartA);
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            xChartToChipboard(ChartA);
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            string strFileNm = string.Format("{0}-{1}", DateTime.Now.ToShortDateString(), "차트");
            SaveImage(strFileNm, ChartA_MM);
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            xChartToChipboard(ChartA_MM);
        }

        public void xChartToChipboard(DevExpress.XtraCharts.ChartControl chart)
        {
            using (Stream ms = new MemoryStream())
            {
                try
                {
                    chart.ExportToImage(ms, System.Drawing.Imaging.ImageFormat.Png);
                    ms.Seek(0, SeekOrigin.Begin);
                    Bitmap mf = new Bitmap(ms);
                    Clipboard.SetImage(mf);

                }
                catch (Exception)
                {

                }
                finally
                {
                    ms.Close();
                }


            }
        }
        #endregion
    }
}
