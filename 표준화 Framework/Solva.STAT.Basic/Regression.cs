using System;
using System.Data;
using Meta.Numerics.Statistics;

namespace Solva.STAT.Basic
{
    // 회귀분석
    public class Regression
    {
        // Y절편
        double intercept = double.NaN;
        public double Intercept
        {
            get { return intercept; }
        }

        // X 계수
        double coefficientOfX = double.NaN;
        public double CoefficientOfX
        {
            get { return coefficientOfX; }
        }

        // X^2 계수
        double coefficientOfX2 = double.NaN;
        public double CoefficientOfX2
        {
            get { return coefficientOfX2; }
        }

        // 외부 통계 계산 모듈
        BivariateSample bs = new BivariateSample("x", "y");

        // 데이터 설정
        public void addData(DataTable dtData, String colX, String colY)
        {
            // 초기화
            bs.Clear();

            // 데이터 입력
            foreach (DataRow dr in dtData.Rows)
            {
                try
                {
                    double xValue = Convert.ToDouble(dr[colX].ToString());
                    double yValue = Convert.ToDouble(dr[colY].ToString());

                    bs.Add(xValue, yValue);
                }
                catch
                {
                    continue;
                }
            }
        }

        // 1차 회귀분석
        public void analysisLinear()
        {
            FitResult fs = bs.LinearRegression();
            this.intercept = fs.Parameter(0).Value;
            this.coefficientOfX = fs.Parameter(1).Value;
        }

        // 2차 회귀분석
        public void analysisPolynomial()
        {
            FitResult fs = bs.PolynomialRegression(2);
            this.intercept = fs.Parameter(0).Value;
            this.coefficientOfX = fs.Parameter(1).Value;
            this.coefficientOfX2 = fs.Parameter(2).Value;
        }

    }   // end of class

}   // end of namespace
