using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Solva.STAT.Basic
{
    // 기초통계
    public class BasicStat
    {
        List<decimal> dList = new List<decimal>();
        List<double> doubleList = new List<double>();
        List<double> singleList = new List<double>(); //2018-01-03 doubleList 왜 데이터를 복사해서 두배로 하는지 모르겠다.

        // 데이터 입력
        public void addData(decimal dValue)
        {
            dList.Add(dValue);
            doubleList.Add(Convert.ToDouble(dValue));
            singleList.Add(Convert.ToDouble(dValue));
        }

        public void addData(double dValue)
        {
            decimal d = (decimal)dValue;
            this.addData(d);
            doubleList.Add(dValue);
            singleList.Add(dValue);
        }

        public List<double> getDataList()
        {
            //return this.doubleList;
            return singleList;
        }

        public void addData(DataTable dtData, String colData)
        {
            addData(new DataView(dtData), colData);
        }

        public void addData(DataView dtData, String colData)
        {
            decimal dValue = 0;

            foreach (DataRowView dr in dtData)
            {
                try
                {
                    dValue = Convert.ToDecimal(dr[colData].ToString());
                    this.addData(dValue);
                    doubleList.Add(Convert.ToDouble(dValue));
                }
                catch
                {
                    continue;
                }
            }
        }

        // 데이터 초기화
        public void clearData()
        {
            dList.Clear();
        }

        // 갯수
        public int getCount()
        {
            return dList.Count();
        }

        // 합
        public decimal getSum()
        {
            return dList.Sum();
        }

        // 평균
        public decimal getAverage()
        {
            return dList.Average();
        }

        // 최대
        public decimal getMax()
        {
            return dList.Max();
        }

        // 최소
        public decimal getMin()
        {
            return dList.Min();
        }

        // 범위
        public decimal getRange()
        {
            return (dList.Max() - dList.Min());
        }

        // 분산
        public decimal getVariation()
        {
            try
            {
                decimal sum = dList.Sum();

                decimal sumOfDerivation = 0;
                foreach (decimal value in dList)
                {
                    sumOfDerivation += (value) * (value);
                }

                decimal dVariation = sumOfDerivation - ((sum * sum) / dList.Count);
                return dVariation / (dList.Count - 1);
            }
            catch
            {
                return 0;
            }
        }

        // 표준편차
        public decimal getStandardDeviation()
        {
            double variation = (double) this.getVariation();
            decimal standardDeviation = (decimal) Math.Sqrt(variation);
            return standardDeviation;
        }


    }   // end of class

}   // end of namespace
