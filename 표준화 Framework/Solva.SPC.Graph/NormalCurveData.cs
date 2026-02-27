using System;
using System.Data;
using Solva.STAT.Basic;

namespace Solva.SPC.Graph
{
    public class NormalCurveData
    {
        public static DataTable makeData(DataTable dtData, string colData, DataTable dtHistogram)
        {
            DataTable dtNormalCurve = new DataTable();
            dtNormalCurve.Columns.Add("Z", typeof(System.Double));
            dtNormalCurve.Columns.Add("Avg", typeof(System.Double));
            dtNormalCurve.Columns.Add("Value", typeof(System.Double));

            double dStev = Formula.NorDistStdev(dtData, colData);
            double dMax = Convert.ToDouble(dtHistogram.Compute("MAX(CNT) ", "").ToString());
            double Tsum = 0;
            foreach (DataRow r in dtData.Rows)
            {
                Tsum += double.Parse(r[colData].ToString());
            }
            Tsum /= dtData.Rows.Count;
            double dAvg = Tsum;
            Random rdm = new Random(0);
            int rdmIdx = rdm.Next(dtHistogram.Rows.Count);
            int dcnt = dtHistogram.Rows[rdmIdx]["TermCenter"].ToString().Substring(dtHistogram.Rows[rdmIdx]["TermCenter"].ToString().IndexOf(".") + 1).Length;

            for (double d = -4.0; d <= 4.0; d = d + 0.1)
            {
                DataRow dr = dtNormalCurve.NewRow();

                dr[0] = d;
                dr[1] = dAvg + dStev * d;
                dr[2] = Formula.NORMDIST(Convert.ToDouble(dr[1]), dAvg, dStev, false);

                dtNormalCurve.Rows.Add(dr);
            }

            return dtNormalCurve;
        }

    }   // end of class

}   // end of namespace
