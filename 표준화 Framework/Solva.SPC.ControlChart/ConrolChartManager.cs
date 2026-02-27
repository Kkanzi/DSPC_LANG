using System;
using System.Data;

using Solva.STAT.Basic;
using Customer.Framework.Data;

namespace Solva.SPC.ControlChart
{
    public class ConrolChartManager
    {
        public static DataTable summaryData(DataTable dtSource, string colLabel, string colDate, string colValue, int sampleSize, SpcSummaryMehtod ssm, SpcMissingMethod smm)
        {
            return summaryData(dtSource, colLabel, colDate, null, colValue, sampleSize, ssm, smm);
        }

        public static DataTable summaryData(DataView dvSource, string colLabel, string colDate, string colValue, int sampleSize, SpcSummaryMehtod ssm, SpcMissingMethod smm)
        {
            return summaryData(dvSource, colLabel, colDate, null, colValue, sampleSize, ssm, smm);
        }

        public static DataTable summaryData(DataTable dtSource, string colLabel, string colDate, string colLot, string colValue, int sampleSize, SpcSummaryMehtod ssm, SpcMissingMethod smm)
        {
            
            return summaryData(new DataView(dtSource), colLabel, colDate, colLot, colValue, sampleSize, ssm, smm);
        }



        public static DataTable summaryData(DataView dvSource, string colLabel, string colDate, string colLot, string colValue, int sampleSize, SpcSummaryMehtod ssm, SpcMissingMethod smm)
        {
            
            // 샘플사이즈가 1보다 작은 경우
            if (sampleSize < 1)
            {
                throw new Exception("Parameter Setting Eror : Sample Size");
            }

            // 파라메터 테이블에 컬럼이 없는 경우
            if (string.IsNullOrEmpty(colValue) && !dvSource.Table.Columns.Contains(colValue))
            {
                throw new Exception("Parameter Setting Eror : DataTable Column");
            }

            // 데이터가 없는 경우
            if (dvSource == null || dvSource.Count < 1)
            {
                throw new Exception("Parameter Setting Eror : DataTable Null");
            }

            DataTable dtSummary = null;
            try
            {
                // 원래 데이터에 대한 Summary
                dtSummary = new DataTable();
                dtSummary.Columns.Add("No", typeof(System.Int32));
                dtSummary.Columns.Add("XLabel", typeof(System.String));
                dtSummary.Columns.Add("XLot", typeof(System.String));
                dtSummary.Columns.Add("XDate", typeof(System.String));
                dtSummary.Columns.Add("X", typeof(System.Decimal));
                dtSummary.Columns.Add("Rs", typeof(System.Decimal));
                dtSummary.Columns.Add("XBar", typeof(System.Decimal));
                dtSummary.Columns.Add("R", typeof(System.Decimal));
                dtSummary.Columns.Add("S", typeof(System.Decimal));
                dtSummary.Columns.Add("Sum", typeof(System.Decimal));
                dtSummary.Columns.Add("Min", typeof(System.Decimal));
                dtSummary.Columns.Add("Max", typeof(System.Decimal));
                dtSummary.Columns.Add("Count", typeof(System.Int32));

                int iNo = 1;
                DataRow drNew;

                if (sampleSize == 1) // X-Rs
                {
                    Decimal dValue = 0;
                    Decimal dFormerValue = 0;
                    int iCount = 0;

                    foreach (DataRowView dr in dvSource)
                    {
                        try
                        {
                            dValue = Convert.ToDecimal(dr[colValue].ToString());
                        }
                        catch
                        {
                            continue;
                        }

                        // X값, Rs값 계산
                        drNew = dtSummary.NewRow();
                        drNew["No"] = iNo;
                        drNew["XLabel"] = string.IsNullOrEmpty(colLabel) ? iNo.ToString() : dr[colLabel];
                        if (!string.IsNullOrEmpty(colDate)) drNew["XDate"] = dr[colDate];
                        if (!string.IsNullOrEmpty(colLot)) drNew["XLot"] = dr[colLot];
                        drNew["X"] = dValue;

                        if (iCount > 0)
                        {
                            drNew["Rs"] = Math.Abs(dValue - dFormerValue);
                        }

                        dFormerValue = dValue;
                        dtSummary.Rows.Add(drNew);

                        iCount++;
                        iNo++;
                    }
                }
                else // Sample Size가 2이상인 경우 (XBar-R, XBar-S)
                {
                    BasicStat bs = new BasicStat();
                    Decimal dValue = 0;
                    string strColLabel = string.Empty;
                    string strColDate = string.Empty;
                    string strColLot = string.Empty;

                    if (ssm == SpcSummaryMehtod.ssmSampleSize)  // Data를 샘플사이즈 별로 잘라서 계산
                    {
                        int iCount = 0;
                        int iCnt = 0;

                        foreach (DataRowView dr in dvSource)
                        {
                            try
                            {
                                dValue = Convert.ToDecimal(dr[colValue].ToString());
                            }
                            catch
                            {
                                continue;
                            }

                            // 통계클래스에 데이터 저장
                            bs.addData(dValue);

                            if ((iCount + 1) % sampleSize == 0)
                            {
                                // 값증가
                                iCnt++;

                                // XBar값, R,S값 계산
                                drNew = dtSummary.NewRow();
                                drNew["No"] = iCount + 1;
                                drNew["XLabel"] = string.IsNullOrEmpty(colLabel) ? (iCnt).ToString() : dr[colLabel];
                                if (!string.IsNullOrEmpty(colDate)) drNew["XDate"] = dr[colDate];
                                if (!string.IsNullOrEmpty(colLot)) drNew["XLot"] = dr[colLot];
                                drNew["XBar"] = bs.getAverage();
                                drNew["R"] = bs.getRange();
                                drNew["S"] = bs.getStandardDeviation();
                                drNew["Sum"] = bs.getSum();
                                drNew["Min"] = bs.getMin();
                                drNew["Max"] = bs.getMax();
                                drNew["Count"] = bs.getCount();

                                dtSummary.Rows.Add(drNew);
                                bs.clearData();

                            }

                            // 마지막 서머리를 위한 값
                            strColLabel = string.IsNullOrEmpty(colLabel) ? (iCnt).ToString() : dr[colLabel].ToString();
                            if (!string.IsNullOrEmpty(colDate)) strColDate = dr[colDate].ToString();
                            if (!string.IsNullOrEmpty(colLot)) strColLot = dr[colLot].ToString();

                            // 유효 데이터 인덱스 증가
                            iCount++;

                            // 행 index 증가
                            iNo++;
                        }

                        //////////////////////////////////////////////////
                        // 샘플사이즈별로 계산하고 남는 데이터에 대한 처리

                        // 남는 데이터가 없는 경우
                        if (iCount % sampleSize == 0) return dtSummary;
                        else
                        {
                            // 남는 데이터가 있을 경우 무시한다.
                            if (smm == SpcMissingMethod.ssmRemove)
                            {
                                return dtSummary;
                            }
                            // 남는 데이터가 있을 경우 평균값으로 대치한다.
                            else if (smm == SpcMissingMethod.smmAverage)
                            {
                                decimal tempValue = bs.getAverage();
                                int missingCount = sampleSize - bs.getCount();

                                for (int i = 0; i < missingCount; i++)
                                {
                                    bs.addData(tempValue);
                                }

                                // XBar값, R,S값 계산
                                drNew = dtSummary.NewRow();
                                drNew["No"] = iCount + 1;
                                drNew["XLabel"] = strColLabel;
                                if (!string.IsNullOrEmpty(colDate)) drNew["XDate"] = strColDate;
                                if (!string.IsNullOrEmpty(colLot)) drNew["XLot"] = strColLot;
                                drNew["XBar"] = bs.getAverage();
                                drNew["R"] = bs.getRange();
                                drNew["S"] = bs.getStandardDeviation();
                                drNew["Sum"] = bs.getSum();
                                drNew["Min"] = bs.getMin();
                                drNew["Max"] = bs.getMax();
                                drNew["Count"] = bs.getCount();

                                dtSummary.Rows.Add(drNew);
                                bs.clearData();
                            }
                        }
                    }
                    else // Data를 Label별로 잘라서 계산한다.
                    {
                        string strLabel = string.Empty;
                        string strFormerLabel = string.Empty;
                        string strFormerDate = string.Empty;
                        string strFormerLot = string.Empty;
                        int iCount = 0;

                        foreach (DataRowView dr in dvSource)
                        {
                            // 라벨
                            strLabel = dr[colLabel].ToString().Trim();
                            strColDate = dr[colDate].ToString();
                            strColLot = dr[colLot].ToString();

                            // 군이 바뀌면 써머리
                            if (string.Compare(strLabel, strFormerLabel) != 0 && iCount > 0)
                            {
                                if (iCount < sampleSize)
                                {
                                    if (smm == SpcMissingMethod.ssmRemove)
                                    {
                                        strFormerLabel = strLabel;
                                        strFormerDate = strColDate;
                                        strFormerLot = strColLot;
                                        bs.clearData();
                                        iCount = 0;
                                        continue;
                                    }
                                    else if (smm == SpcMissingMethod.smmAverage)
                                    {
                                        decimal tempValue = bs.getAverage();
                                        for (int i = 0; i < (sampleSize - iCount); i++)
                                        {
                                            bs.addData(tempValue);
                                        }
                                    }
                                }

                                // XBar값, R,S값 계산
                                drNew = dtSummary.NewRow();
                                drNew["No"] = iNo;
                                drNew["XLabel"] = strFormerLabel;
                                if (!string.IsNullOrEmpty(colDate)) drNew["XDate"] = strFormerDate;
                                if (!string.IsNullOrEmpty(colLot)) drNew["xLot"] = strFormerLot;
                                drNew["XBar"] = bs.getAverage();
                                drNew["R"] = bs.getRange();
                                drNew["S"] = bs.getStandardDeviation();
                                drNew["Sum"] = bs.getSum();
                                drNew["Min"] = bs.getMin();
                                drNew["Max"] = bs.getMax();
                                drNew["Count"] = bs.getCount();

                                dtSummary.Rows.Add(drNew);
                                bs.clearData();
                                iCount = 0;
                            }

                            // 넘치는 데이터는 패스한다.
                            if (iCount >= sampleSize) continue;

                            try
                            {
                                dValue = Convert.ToDecimal(dr[colValue].ToString());
                            }
                            catch
                            {
                                continue;
                            }

                            // 통계클래스에 데이터 저장
                            bs.addData(dValue);

                            // 전 행의 Label
                            strFormerLabel = strLabel;
                            strFormerDate = strColDate;
                            strFormerLot = strColLot;

                            // 유효 데이터 인덱스 증가
                            iCount++;

                            // 행 index 증가분
                            iNo++;
                        }

                        //////////////////////////////////////////////////
                        // 마지막 군에 대한 처리
                        if (iCount < sampleSize)
                        {
                            if (smm == SpcMissingMethod.ssmRemove)
                            {
                                return dtSummary;
                            }
                            else if (smm == SpcMissingMethod.smmAverage)
                            {
                                decimal tempValue = bs.getAverage();
                                for (int i = 0; i < (sampleSize - iCount); i++)
                                {
                                    bs.addData(tempValue);
                                }
                            }
                        }

                        // XBar값, R,S값 계산
                        drNew = dtSummary.NewRow();
                        drNew["No"] = iNo;
                        drNew["XLabel"] = strFormerLabel;
                        if (!string.IsNullOrEmpty(colDate)) drNew["XDate"] = strFormerDate;
                        if (!string.IsNullOrEmpty(colLot)) drNew["XLot"] = strFormerLot;
                        drNew["XBar"] = bs.getAverage();
                        drNew["R"] = bs.getRange();
                        drNew["S"] = bs.getStandardDeviation();
                        drNew["Sum"] = bs.getSum();
                        drNew["Min"] = bs.getMin();
                        drNew["Max"] = bs.getMax();
                        drNew["Count"] = bs.getCount();

                        dtSummary.Rows.Add(drNew);
                        bs.clearData();
                        iCount = 0;
                    }   // end of if
                }

                //return dtSummary;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dtSummary;
        }

        public static ControlLine GetLastControlLine(DataTable dtSummary, DataTable dtLine, InspectionSelectInfo info)
        {
            ControlLine cl = new ControlLine();
            DataRow[] drControlLine = dtLine.Select("", "ControlLineDate desc, INSP_SEQ DESC");

            SpcChart spcChart = new SpcChart();
            switch (info.ChartCode)
            {
                case "xbarr": spcChart = SpcChart.scXBarR; break;
                case "xbars": spcChart = SpcChart.scXbarS; break;
                case "xrs": spcChart = SpcChart.scXRs; break;
                case "xbarsnew": spcChart = SpcChart.scXBarsNew; break;
                case "xrsnew": spcChart = SpcChart.scXRsNew; break;
            }

            cl.calcuateControlLine(spcChart, dtSummary, info);

            if (drControlLine != null && drControlLine.Length > 0)
            {
                if (drControlLine[0]["OPL_YN"].ToString().Equals("Y"))
                {
                    cl.MainLCL = (drControlLine[0]["LOPL"] == null || string.IsNullOrEmpty(drControlLine[0]["LOPL"].ToString())) ? 0 : Convert.ToDouble(drControlLine[0]["LOPL"]);
                    cl.MainCL = (drControlLine[0]["OPL"] == null || string.IsNullOrEmpty(drControlLine[0]["OPL"].ToString())) ? 0 : Convert.ToDouble(drControlLine[0]["OPL"]);
                    cl.MainUCL = (drControlLine[0]["UOPL"] == null || string.IsNullOrEmpty(drControlLine[0]["UOPL"].ToString())) ? 0 : Convert.ToDouble(drControlLine[0]["UOPL"]);
                    cl.SubLCL = (drControlLine[0]["RLOPL"] == null || string.IsNullOrEmpty(drControlLine[0]["RLOPL"].ToString())) ? 0 : Convert.ToDouble(drControlLine[0]["RLOPL"]);
                    cl.SubCL = (drControlLine[0]["ROPL"] == null || string.IsNullOrEmpty(drControlLine[0]["ROPL"].ToString())) ? 0 : Convert.ToDouble(drControlLine[0]["ROPL"]);
                    cl.SubUCL = (drControlLine[0]["RUOPL"] == null || string.IsNullOrEmpty(drControlLine[0]["RUOPL"].ToString())) ? 0 : Convert.ToDouble(drControlLine[0]["RUOPL"]);

                    cl.ChartKind = ChartKind.chartOpl;
                }
                else if (drControlLine[0]["MANAGECHART_YN"].ToString().Equals("Y"))
                {
                    cl.MainLCL = (drControlLine[0]["LclMain"] == null || string.IsNullOrEmpty(drControlLine[0]["LclMain"].ToString())) ? 0 : Convert.ToDouble(drControlLine[0]["LclMain"]);
                    cl.MainCL = (drControlLine[0]["ClMain"] == null || string.IsNullOrEmpty(drControlLine[0]["ClMain"].ToString())) ? 0 : Convert.ToDouble(drControlLine[0]["ClMain"]);
                    cl.MainUCL = (drControlLine[0]["UclMain"] == null || string.IsNullOrEmpty(drControlLine[0]["UclMain"].ToString())) ? 0 : Convert.ToDouble(drControlLine[0]["UclMain"]);
                    cl.SubLCL = (drControlLine[0]["LclSub"] == null || string.IsNullOrEmpty(drControlLine[0]["LclSub"].ToString())) ? 0 : Convert.ToDouble(drControlLine[0]["LclSub"]);
                    cl.SubCL = (drControlLine[0]["ClSub"] == null || string.IsNullOrEmpty(drControlLine[0]["ClSub"].ToString())) ? 0 : Convert.ToDouble(drControlLine[0]["ClSub"]);
                    cl.SubUCL = (drControlLine[0]["UclSub"] == null || string.IsNullOrEmpty(drControlLine[0]["UclSub"].ToString())) ? 0 : Convert.ToDouble(drControlLine[0]["UclSub"]);

                    cl.ChartKind = ChartKind.chartManagement;
                }
                else
                {
                    cl.ChartKind = ChartKind.chartInterpret;
                }
            }
            else
            {
                cl.ChartKind = ChartKind.chartInterpret;
            }

            return cl;
        }
    }   // end of class

}   // end of namespace
