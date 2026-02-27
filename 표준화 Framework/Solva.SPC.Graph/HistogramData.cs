using System;
using System.Data;
using Solva.STAT.Basic;

namespace Solva.SPC.Graph
{
    public class HistogramData
    {
        // 히스토그램의 막대 수 계산
        private static int calcGroupCount(int dataCount)
        {
            int groupCount = 0;

            if (dataCount <= 10) groupCount = Convert.ToInt32(Math.Round(Math.Sqrt(dataCount), 2, MidpointRounding.ToEven)) + 1;
            else groupCount = Convert.ToInt32(Math.Round(Math.Sqrt(dataCount), 2, MidpointRounding.ToEven));

            if (groupCount * groupCount < dataCount) groupCount = groupCount + 1;
            if (groupCount >= 12) groupCount = 12;

            return groupCount;
        }

        // 히스토그램의 막대 너비 계산
        private static double calcWidthOfGroup(int countOfGroup, double rangeValue, double dAvalableDecimal, bool hasDecimalPoint, int lengthOfDecimal)
        {
            double widthOfGroup = 0;

            Int32 iRCnt = 10000;
            double dTmp = rangeValue / countOfGroup;
            if (dTmp <= dAvalableDecimal * 1)
            {
                return dAvalableDecimal * 1;
            }
            else
            {
                if (iRCnt * dAvalableDecimal < dTmp)
                {
                    Int32 j = iRCnt;
                    for (int i = 1; i < 1000; i++)
                    {
                        iRCnt += j;
                        if (iRCnt * dAvalableDecimal > dTmp)
                            break;
                    }
                }

                for (Int32 i = 2; i <= iRCnt; i++)
                {
                    if (dAvalableDecimal * i <= dTmp)
                    {
                        continue;
                    }
                    else
                    {
                        widthOfGroup = dAvalableDecimal * i;
                        break;
                    }
                }
            }

            return widthOfGroup;
        }

        // Low Limit 값 계산
        public static double calcLowLimit(double minValue, double widthOfGroup, bool hasDecimalPoint, double countOfData)
        {
            double lowLimit = 0;

            double dDouble = 0;
            if (countOfData <= 10)
            {
                dDouble = 1;
            }
            else
            {
                dDouble = 2;
            }
            lowLimit = hasDecimalPoint ? (minValue - (widthOfGroup / 2.0)) : Convert.ToInt32((minValue - (widthOfGroup * dDouble) / 2.0));

            return lowLimit;
        }

        // Upper Limit 값 계산
        public static double calcUpperLimit(double dLowLimit, double widthOfGroup, bool hasDecimalPoint)
        {
            double upperLimit = 0;
            upperLimit = hasDecimalPoint ? dLowLimit + widthOfGroup : Convert.ToInt32(dLowLimit + widthOfGroup);

            return upperLimit;
        }

        public static DataTable makeData(DataTable dtData, String colData)
        {
            // 히스토그램 데이터테이블 생성
            DataTable dtHistoData = new DataTable();
            dtHistoData.Columns.Add("No", typeof(System.Int32));
            dtHistoData.Columns.Add("TermLow", typeof(System.String));
            dtHistoData.Columns.Add("TermUpper", typeof(System.String));
            dtHistoData.Columns.Add("TermCenter", typeof(System.String));
            dtHistoData.Columns.Add("Cnt", typeof(System.String));
            dtHistoData.Columns.Add("TermH", typeof(System.Double));

            // 데이터에 대한 통계량 계산
            BasicStat bs = new BasicStat();
            bs.addData(dtData, colData);

            int countOfData = bs.getCount();
            decimal minValue = bs.getMin();
            decimal maxValue = bs.getMax();
            decimal rangeValue = bs.getRange();
            int countOfGroup = calcGroupCount(countOfData);

            bool hasDecimalPoint = false;
            double dAvalableDecimal = 0;
            int lengthOfDecimal = 0;

            if (maxValue.ToString().IndexOf(".") > 0 || minValue.ToString().IndexOf(".") > 0)
            {
                hasDecimalPoint = true;
                int iMaxCnt = maxValue.ToString().IndexOf(".") + 1;
                int iMinCnt = minValue.ToString().IndexOf(".") + 1;
                int iMaxLen = maxValue.ToString().Length - iMaxCnt;
                int iMinLen = minValue.ToString().Length - iMinCnt;

                if (maxValue.ToString().Substring(iMaxCnt, iMaxLen).Length > minValue.ToString().Substring(iMinCnt, iMinLen).Length)
                {
                    lengthOfDecimal = maxValue.ToString().Substring(iMaxCnt, iMaxLen).Length;
                }
                else if (maxValue.ToString().Substring(iMaxCnt, iMaxLen).Length < minValue.ToString().Substring(iMinCnt, iMinLen).Length)
                {
                    lengthOfDecimal = minValue.ToString().Substring(iMinCnt, iMinLen).Length;
                }
                else
                {
                    lengthOfDecimal = maxValue.ToString().Substring(iMaxCnt, iMaxLen).Length;
                }

                switch (lengthOfDecimal)
                {
                    case 1:
                        dAvalableDecimal = 0.1;
                        break;
                    case 2:
                        dAvalableDecimal = 0.01;
                        break;
                    case 3:
                        dAvalableDecimal = 0.001;
                        break;
                    case 4:
                        dAvalableDecimal = 0.0001;
                        break;
                    default:
                        dAvalableDecimal = 0.01;
                        break;
                }
            }
            else
            {
                hasDecimalPoint = false;
                dAvalableDecimal = 1;
            }
            
            
            double widthOfGroup = calcWidthOfGroup(countOfGroup, Convert.ToDouble(rangeValue), dAvalableDecimal, hasDecimalPoint, lengthOfDecimal);
            double dLowLimit = calcLowLimit(Convert.ToDouble(minValue), widthOfGroup, hasDecimalPoint, countOfData);
            double dUpperLimit = calcUpperLimit(dLowLimit, widthOfGroup, hasDecimalPoint);

            double upperlimitT = 0;
            for (int i = 1; i <= countOfGroup; i++)
            {
                DataRow ddr = dtHistoData.NewRow();

                if (i.Equals(1))
                {
                    ddr["No"] = i.ToString();
                    ddr["TermLow"] = dLowLimit.ToString();
                    ddr["TermUpper"] = dUpperLimit.ToString();
                    ddr["TermCenter"] = (dLowLimit + dUpperLimit) / 2;
                }
                else
                {
                    ddr["No"] = i.ToString();
                    ddr["TermLow"] = upperlimitT.ToString();
                    if (i.Equals(countOfGroup))
                    {
                        ddr["TermUpper"] = maxValue.ToString();
                    }
                    else
                    {
                        ddr["TermUpper"] = (upperlimitT + widthOfGroup).ToString();
                    }

                    ddr["TermCenter"] = (Convert.ToDouble(ddr["TermLow"]) + Convert.ToDouble(ddr["TermUpper"])) / 2;
                }

                upperlimitT = Convert.ToDouble(ddr["TermUpper"].ToString());
                ddr["TermH"] = widthOfGroup;
                dtHistoData.Rows.Add(ddr);
            }

            DataRow drTmp = dtHistoData.NewRow();
            drTmp[0] = (countOfGroup + 1).ToString();
            drTmp[1] = (double.Parse(dtHistoData.Rows[dtHistoData.Rows.Count - 1][1].ToString()) + widthOfGroup).ToString();
            drTmp[2] = (double.Parse(drTmp[1].ToString()) + widthOfGroup).ToString();
            drTmp[3] = (Convert.ToDouble(drTmp[1]) + Convert.ToDouble(drTmp[2])) / 2;
            drTmp[5] = widthOfGroup;
            dtHistoData.Rows.Add(drTmp);

            int iTot = dtData.Rows.Count;
            int iCTot = 0;

            foreach (DataRow dr1 in dtHistoData.Rows)
            {
                int ii = 1;
                foreach (DataRow dr in dtData.Rows)
                {
                    if (string.IsNullOrEmpty(dr[colData].ToString()))
                    {
                        continue;
                    }
                    if (Convert.ToDouble(dr1["TermLow"]) < Convert.ToDouble(dr[colData]) && Convert.ToDouble(dr[colData]) <= Convert.ToDouble(dr1["TermUpper"]))
                    {
                        dr1["Cnt"] = ii++;

                        iCTot++;
                    }
                }
            }

            if (iTot != iCTot)
            {
                int iTmp = iTot - iCTot;
                Int32 iCnt = 0;
                string sCnt = dtHistoData.Rows[dtHistoData.Rows.Count - 1]["Cnt"].ToString();
                Int32.TryParse(sCnt, out iCnt);

                dtHistoData.Rows[dtHistoData.Rows.Count - 1]["Cnt"] = iCnt + iTmp;
            }

            return dtHistoData;
        }

    }   // end of class

}   // end of namespace
