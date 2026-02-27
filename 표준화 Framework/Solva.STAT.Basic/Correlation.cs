using System;
using System.Data;

namespace Solva.STAT.Basic
{
    // 상관분석
    public class Correlation
    {
        // R Value
        double rValue = double.NaN;
        public double RValue
        {
            get { return rValue; }
        }

        // P Value
        double pValue = double.NaN;
        public double PValue
        {
            get { return pValue; }
        }

        // 상관분석 데이터 설정
        public void analysisData(DataTable dtData, String colX, String colY)
        {
            double xSum = 0;
            double ySum = 0;
            double xSumOfSquare = 0;
            double ySumOfSquare = 0;
            double xySumOfSquare = 0;
            int countOfData = 0;

            // 제곱합
            foreach (DataRow dr in dtData.Rows)
            {
                try
                {
                    double xValue = Convert.ToDouble(dr[colX].ToString());
                    double yValue = Convert.ToDouble(dr[colY].ToString());

                    xSum += xValue;
                    ySum += yValue;
                    xSumOfSquare += Math.Pow(xValue, 2);
                    ySumOfSquare += Math.Pow(yValue, 2);
                    xySumOfSquare += xValue * yValue;
                    countOfData++;
                }
                catch
                {
                    continue;
                }
            }

            double sumOfXY = (countOfData * xySumOfSquare) - (xSum * ySum);
            double sumOfXX = (countOfData * xSumOfSquare) - Math.Pow(xSum, 2);
            double sumOfYY = (countOfData * ySumOfSquare) - Math.Pow(ySum, 2);

            // 상관계수
            this.rValue = sumOfXY / (Math.Sqrt(sumOfXX) * Math.Sqrt(sumOfYY));

            // P Value
            double tDistValue = rValue / Math.Sqrt((1 - Math.Pow(this.rValue, 2)) / (countOfData - 2));
            double result = MathNet.Numerics.ExcelFunctions.TInv(0.05, countOfData - 2);

            if (result < 0)
            {
                this.pValue = 1 - MathNet.Numerics.ExcelFunctions.TDist(tDistValue, countOfData - 2, 1);
            }
            else
            {
                this.pValue = MathNet.Numerics.ExcelFunctions.TDist(tDistValue, countOfData - 2, 1);
            }
        }

    }   // end of class

}   // end of namespace
