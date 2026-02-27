using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Solva.STAT.Basic
{
    public class Formula
    {
        public static double NorDistStdev(DataTable dtData, string colData)
        {
            double dRe = 0;
            List<double> list = new List<double>();
            foreach (DataRow dr in dtData.Rows)
            {
                if (string.IsNullOrEmpty(dr[colData].ToString()))
                {
                    continue;
                }
                if (dr[colData].ToString().Length > 5)
                {
                    list.Add(Convert.ToDouble(dr[colData].ToString().Substring(0, 5)));
                }
                else
                {
                    list.Add(Convert.ToDouble(dr[colData].ToString()));
                }
            }

            double dbASum = 0;
            double testSum = 0;
            double testSum1 = 0;
            for (int i = 0; i < list.Count; i++)
            {
                dbASum += list[i] * list[i];
                testSum += Math.Pow(list[i], 2.0);
                testSum1 += Math.Pow(list[i], 2);
            }

            double dbSS = dbASum - (Math.Pow(list.Sum(), 2) / Convert.ToDouble(list.Count));
            int ipoint = list[0].ToString().Length - list[0].ToString().IndexOf('.') - 1;
            dRe = Math.Round(Math.Sqrt(dbSS / (list.Count - 1)), ipoint + 3);
            if (dRe.ToString() == "NaN") dRe = 0;

            return dRe;
        }

        public static double SCORE(double z)
        {
            double y, x, w;
            double Z_MAX = 6;
            if (z == 0.0)
            {
                x = 0.0;
            }
            else
            {
                y = 0.5 * Math.Abs(z);
                if (y > (Z_MAX * 0.5))
                {
                    x = 1.0;
                }
                else if (y < 1.0)
                {
                    w = y * y;
                    x = ((((((((0.000124818987 * w
                        - 0.001075204047) * w + 0.005198775019) * w
                        - 0.019198292004) * w + 0.059054035642) * w
                        - 0.151968751364) * w + 0.319152932694) * w
                        - 0.531923007300) * w + 0.797884560593) * y * 2.0;
                }
                else
                {
                    y -= 2.0;
                    x = (((((((((((((-0.000045255659 * y
                        + 0.000152529290) * y - 0.000019538132) * y
                        - 0.000676904986) * y + 0.001390604284) * y
                        - 0.000794620820) * y - 0.002034254874) * y
                        + 0.006549791214) * y - 0.010557625006) * y
                        + 0.011630447319) * y - 0.009279453341) * y
                        + 0.005353579108) * y - 0.002141268741) * y
                        + 0.000535310849) * y + 0.999936657524;
                }
            }

            return z > 0.0 ? ((x + 1.0) * 0.5) : ((1.0 - x) * 0.5);
        }

        public static double NORMDIST(double x, double mean, double stdev)
        {
            double below = 0;
            double y = 0;
            double z = 0;
            if (mean < x)
            {
                y = x - mean;
                z = y / stdev;
                below = Math.Round(SCORE(z) * 10000, 9) / 10000;
            }
            else if (mean == x)
            {
                below = 0.5;
            }
            else if (mean > x)
            {
                y = mean - x;
                z = y / stdev;
                below = Math.Round(SCORE(z) * 10000) / 10000;
            }

            return below;
        }

        public static double NORMDISTUPPER(double x, double mean, double stdev)
        {
            double below = 0;
            double z = 0;
            if (x < 0)
            {
                return 0;
            }
            else
            {
                z = x;
                below = Math.Round(SCORE(z) * 10000, 3) / 10000;
            }
            return below;
        }

        public static double NORMDISTLOW(double x, double mean, double stdev)
        {
            double below = 0;
            double z = 0;

            if (x < 0)
            {
                return 0;
            }
            else
            {
                z = Math.Abs(x);
                below = Math.Round(SCORE(z) * 10000, 3) / 10000;
            }

            return below;
        }

        public static double NormalDist(double x, double mean, double stdev)
        {
            double fact = stdev * Math.Sqrt(2.0 * Math.PI);
            double expo = (x - mean) * (x - mean) / (2.0 * stdev * stdev);
            return Math.Exp(-expo) / fact;
        }

        public static double NORMDIST(double x, double mean, double stdev, bool cumulative)
        {
            const double parts = 50000.0;

            double lowBound = 0.0;
            if (cumulative)
            {
                double width = (x - lowBound) / (parts - 1.0);
                double integral = 0.0;
                for (int i = 1; i < parts - 1; i++)
                {
                    integral += 0.5 * width * (NormalDist(lowBound + width * i, mean, stdev) +
                        (NormalDist(lowBound + width * (i + 1), mean, stdev)));
                }
                return integral;
            }
            else
            {
                return NormalDist(x, mean, stdev);
            }
        }

        public static double FormulaAverage(DataTable dt, string strCol)
        {
            double dRe = 0;

            double osum = Convert.ToDouble(dt.Compute("SUM(" + strCol + ")", ""));
            double ocnt = Convert.ToDouble(dt.Compute("COUNT(" + strCol + ")", ""));

            dRe = Math.Round((double)osum / (double)ocnt, 3);

            return dRe;
        }

        public static double FormulaRange(DataTable dt, string strCol)
        {
            double dRe = 0;

            double dMax = Convert.ToDouble(dt.Compute("Max(" + strCol + ")", ""));
            double dMin = Convert.ToDouble(dt.Compute("Min(" + strCol + ")", ""));

            dRe = dMax - dMin;

            return dRe;
        }
        
        public static double FormulaZ(double dbSpec, double dbAvg, double dbStev)
        {
            double dRe = 0;
            dRe = Math.Round(Math.Abs(dbSpec - dbAvg) / dbStev, 3);
            return dRe;
        }

        public static double FormulaZLower(double dbLowerSpec, double dbAvg, double dbStev)
        {
            double dRe = 0;
            dRe = Math.Round((dbAvg - dbLowerSpec) / dbStev, 3);
            return dRe;
        }

        public static double FormulaP(double dbz)
        {
            double dRe = 0.000000000;
            dRe = 1 - NORMDIST(dbz, 0, 1);
            return dRe;
        }

        public static double FormulaP(double dbz, string gbn)
        {
            if (gbn.Equals("U"))
            {
                double dRe = 0.000000000;
                dRe = 1 - NORMDISTUPPER(dbz, 0, 1);
                return dRe;
            }
            else
            {
                double dRe = 0.000000000;
                dRe = 1 - NORMDISTLOW(dbz, 0, 1);
                return dRe;
            }
        }

        public static double FormulaP(double dbz, double dAvg, double stdev, string gbn)
        {
            if (gbn.Equals("U"))
            {
                double dRe = 0.000000000;
                dRe = 1 - NORMDISTUPPER(dbz, dAvg, stdev);
                return dRe;
            }
            else
            {
                double dRe = 0.000000000;
                dRe = 1 - NORMDISTLOW(dbz, dAvg, stdev);
                return dRe;
            }
        }

        public static double FormulaPtotal(double dbpusl, double dbplsl)
        {
            double dRe = 0;

            dRe = dbpusl + dbplsl;

            return dRe;
        }

        public static double FormulaZbench(double dbptotal)
        {
            double dRe = 0;
            try
            {
                double normsinv;
                double[] aval = new double[] { -3.969683028665376e+01, 2.209460984245205e+02, -2.759285104469687e+02, 1.383577518672690e+02, -3.066479806614716e+01, 2.506628277459239e+00 };
                double[] bval = new double[] { -5.447609879822406e+01, 1.615858368580409e+02, -1.556989798598866e+02, 6.680131188771972e+01, -1.328068155288572e+01 };
                double[] cval = new double[] { -7.784894002430293e-03, -3.223964580411365e-01, -2.400758277161838e+00, -2.549732539343734e+00, 4.374664141464968e+00, 2.938163982698783e+00 };
                double[] dval = new double[] { 7.784695709041462e-03, 3.224671290700398e-01, 2.445134137142996e+00, 3.754408661907416e+00 };

                double pvallow = 0.02425;
                double pvalhigh = 1 - pvallow;

                if (dbptotal < pvallow)
                {
                    double qval = Math.Sqrt(-2 * Math.Log(dbptotal));

                    if (double.IsInfinity(qval))
                    {
                        return qval;
                    }

                    normsinv = (((((cval[0] * qval + cval[1]) * qval + cval[2]) * qval + cval[3]) * qval + cval[4]) * qval + cval[5]) / ((((dval[0] * qval + dval[1]) * qval + dval[2]) * qval + dval[3]) * qval + 1);
                }
                else if (pvalhigh < dbptotal)
                {
                    double qval = Math.Sqrt(-2 * Math.Log(1 - dbptotal));
                    if (double.IsInfinity(qval))
                    {
                        return qval;
                    }
                    normsinv = -(((((cval[0] * qval + cval[1]) * qval + cval[2]) * qval + cval[3]) * qval + cval[4]) * qval + cval[5]) / ((((dval[0] * qval + dval[1]) * qval + dval[2]) * qval + dval[3]) * qval + 1);
                }
                else
                {
                    var qval = dbptotal - 0.5;
                    var rval = qval * qval;
                    normsinv = (((((aval[0] * rval + aval[1]) * rval + aval[2]) * rval + aval[3]) * rval + aval[4]) * rval + aval[5]) * qval / (((((bval[0] * rval + bval[1]) * rval + bval[2]) * rval + bval[3]) * rval + bval[4]) * rval + 1);
                }

                dRe = Math.Abs(Math.Round(normsinv * 1000) / 1000);

            }
            catch (Exception)
            {
                dRe = 0.0;
            }
            return dRe;
        }

        public static double FormulaCp(double dbz)
        {
            double dRe = 0;

            dRe = Math.Round(dbz / 3, 3);

            return dRe;
        }

        public static double FormulaCp(double dspec, double davg, double dbstev, string sgbn)
        {
            double dRe = 0;
            if (sgbn.Equals("U"))
            {
                dRe = (dspec - davg) / (3 * dbstev);
            }
            else
            {
                dRe = (davg - dspec) / (3 * dbstev);
            }

            return dRe;
        }

        public static double FormulaPotentialCp(double dcpu, double dcpl)
        {
            double dRe = 0;

            dRe = (Math.Abs(dcpu) + Math.Abs(dcpl)) / 2;

            return dRe;
        }

        public static double FormulaPotentialCp(double dusl, double dlsl, double dstev)
        {
            double dRe = 0;
            dRe = Math.Abs((dusl - dlsl) / (6 * dstev));
            return dRe;
        }

        public static double FormulaCpk(double dbcpu, double dbcpl)
        {
            double dRe = 0;
            dRe = Math.Min(dbcpu, dbcpl);
            return dRe;
        }

        public static double FormulaCpbench(double dbzbench)
        {
            double dRe = 0;

            dRe = Math.Round(Math.Abs(dbzbench) / 3, 2);

            return dRe;
        }

        public static double FormulaSigma(double dbcpbench)
        {
            double dRe = 0;

            dRe = Math.Round(dbcpbench * 3, 2);

            return dRe;
        }

        public static double FormulaK(double dMs, double dCl, double dUSL, double dLSL)
        {
            double dRe = 0;
            dRe = (dMs - dCl) / ((dUSL - dLSL) / 2);
            return dRe;
        }

        public static int FormulaPointCheck(DataTable dt, string sCol)
        {
            return FormulaPointCheck(dt, sCol, 0);
        }

        public static int FormulaPointCheck(DataTable dt, string sCol, int iCnt)
        {
            Random rdm = new Random(0);
            int rdmIdx = rdm.Next(dt.Rows.Count);
            return dt.Rows[rdmIdx][sCol].ToString().Substring(dt.Rows[rdmIdx][sCol].ToString().IndexOf(".") + 1).Length + iCnt;
        }

    }   // end of class

}   // end of namespace
