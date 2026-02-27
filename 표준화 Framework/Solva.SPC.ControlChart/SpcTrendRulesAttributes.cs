using System;
using System.Collections.Generic;
using System.Data;

namespace Solva.SPC.ControlChart
{
    public class SpcTrendRulesAttributes
    {
        // Rule 1 : 1개의 점이 3시그마 밖에 있음
        int rule1 = 1;
        public int Rule1
        {
            get { return rule1; }
            set { rule1 = value; }
        }

        // Rule 2 : 9개 이상의 점이 CL기준 한쪽에 있음
        int rule2 = 9;
        public int Rule2
        {
            get { return rule2; }
            set { rule2 = value; }
        }

        // Rule 3 : 연속된 6개 이상의 점이 증가하거나 감소함
        int rule3 = 6;
        public int Rule3
        {
            get { return rule3; }
            set { rule3 = value; }
        }

        // Rule 4 : 연속된 14개 이상의 점이 반복적으로 증감함
        int rule4 = 14;
        public int Rule4
        {
            get { return rule4; }
            set { rule4 = value; }
        }

        // 룰체크 테이블
        DataTable dtRuleCheck;

        // 타점별 RuleCheck 결과를 저장하는 자료구조
        List<string> ruleResult = new List<string>();
        public List<string> RuleResult
        {
            get { return ruleResult; }
        }

        // 생성자
        public SpcTrendRulesAttributes()
        {
            this.dtRuleCheck = this.makeRuleCheckTable();
        }

        // 룰을 체크하기 위한 테이블 생성
        private DataTable makeRuleCheckTable()
        {
            DataTable dtRuleCheck = new DataTable();
            dtRuleCheck.Columns.Add("Value", typeof(string));               // 타점 값
            dtRuleCheck.Columns.Add("Out3Sigma", typeof(string));           // T, F for rule1
            dtRuleCheck.Columns.Add("UpSideCnt", typeof(string));           // 연속된 위쪽 사이드 숫자 for rule2
            dtRuleCheck.Columns.Add("DownSideCnt", typeof(string));         // 연속된 아래쪽 사이드 숫자 for rule2
            dtRuleCheck.Columns.Add("UpGrowingCnt", typeof(string));        // 연속된 증가 숫자 for rule3
            dtRuleCheck.Columns.Add("DownGrowingCnt", typeof(string));      // 연속된 하향 숫자 for rule3
            dtRuleCheck.Columns.Add("UpDownTrend", typeof(string));         // N(no), U(up), D(down) for rule4
            dtRuleCheck.Columns.Add("UpDownCnt", typeof(string));           // 연속된 업.다운 숫자 for rule4

            return dtRuleCheck;
        }

        // 값 추가
        public string addPointValue(double pointValue, double dLcl, double dCl, double dUcl)
        {
            decimal tempValue = (decimal)pointValue;
            decimal tempLcl = (decimal)dLcl;
            decimal tempCl = (decimal)dCl;
            decimal tempUcl = (decimal)dUcl;
            return this.addPointValue(tempValue, tempLcl, tempCl, tempUcl);
        }

        // 값 추가
        public string addPointValue(decimal pointValue, decimal dLcl, decimal dCl, decimal dUcl)
        {
            // 처음 데이터인지 체크
            bool isFirstData = this.dtRuleCheck.Rows.Count < 1 ? true : false;
            
            // 전 데이터의 행위치
            int formerLocation = dtRuleCheck.Rows.Count - 1;

            // 룰 결과
            string strResult = string.Empty;

            // 새로운 테이블 행
            DataRow dr = this.dtRuleCheck.NewRow();

            // 전 타점 값
            decimal formerValue = 0;
            if (!isFirstData)
            {
                formerValue = Convert.ToDecimal(dtRuleCheck.Rows[formerLocation]["Value"]);
            }

            // 타점 값
            dr["Value"] = pointValue.ToString();

            /////////////////////////////////////////////////////
            // check Rule1
            //if (pointValue > dUcl || pointValue < dLcl)
            if (pointValue > dUcl)
            {
                dr["Out3Sigma"] = "T";
                strResult += "1,";
            }
            else
            {
                dr["Out3Sigma"] = "F";
            }

            /////////////////////////////////////////////////////
            // check Rule2
            if (pointValue > dCl)
            {
                int formerCnt = 1;
                if (!isFirstData)
                {
                    formerCnt = Convert.ToInt32(dtRuleCheck.Rows[formerLocation]["UpSideCnt"].ToString()) + 1;
                }

                dr["UpSideCnt"] = formerCnt.ToString();

                if (formerCnt >= this.rule2)
                {
                    strResult += "2,";
                }
            }
            else
            {
                dr["UpSideCnt"] = "0";
            }

            // check Rule2
            if (pointValue < dCl)
            {
                int formerCnt = 1;
                if (!isFirstData)
                {
                    formerCnt = Convert.ToInt32(dtRuleCheck.Rows[formerLocation]["DownSideCnt"].ToString()) + 1;
                }

                dr["DownSideCnt"] = formerCnt.ToString();
                
                if (formerCnt >= this.rule2)
                {
                    strResult += "2,";
                }
            }
            else
            {
                dr["DownSideCnt"] = "0";
            }

            /////////////////////////////////////////////////////
            // check Rule3
            if (isFirstData || pointValue == formerValue)
            {
                dr["UpGrowingCnt"] = "0";
                dr["DownGrowingCnt"] = "0";
            }
            else
            {
                if (pointValue > formerValue)
                {
                    int cnt = Convert.ToInt32(dtRuleCheck.Rows[formerLocation]["UpGrowingCnt"].ToString()) + 1;
                    dr["UpGrowingCnt"] = cnt.ToString();
                    dr["DownGrowingCnt"] = "0";

                    if (cnt >= this.rule3)
                    {
                        strResult += "3,";
                    }
                }
                else if (pointValue < formerValue)
                {
                    int cnt = Convert.ToInt32(dtRuleCheck.Rows[formerLocation]["DownGrowingCnt"].ToString()) + 1;
                    dr["DownGrowingCnt"] = cnt.ToString();
                    dr["UpGrowingCnt"] = "0";

                    if (cnt >= this.rule3)
                    {
                        strResult += "3,";
                    }
                }
            }

            /////////////////////////////////////////////////////
            // check Rule4
            if (isFirstData || pointValue == formerValue)
            {
                dr["UpDownTrend"] = "N";
                dr["UpDownCnt"] = "1";
            }
            else
            {
                string formerTrend = dtRuleCheck.Rows[formerLocation]["UpDownTrend"].ToString();
                int formerCnt = Convert.ToInt32(dtRuleCheck.Rows[formerLocation]["UpDownCnt"].ToString());
                string curTrend = string.Empty;

                if (pointValue > formerValue)
                {
                    curTrend = "U";
                }
                else if (pointValue < formerValue)
                {
                    curTrend = "D";
                }
                dr["UpDownTrend"] = curTrend;

                if (formerCnt == 1)
                {
                    dr["UpDownCnt"] = "2";
                }
                else
                {
                    if (string.Compare(curTrend, formerTrend) != 0)
                    {
                        int curCnt = formerCnt + 1;
                        dr["UpDownCnt"] = Convert.ToString(curCnt);

                        if (curCnt >= this.rule4)
                        {
                            strResult += "4,";
                        }
                    }
                    else
                    {
                        dr["UpDownCnt"] = "1";
                    }
                }
            }

            /////////////////////////////////////////////////////
            // 룰 체크 데이터 저장
            this.dtRuleCheck.Rows.Add(dr);

            // 결과에서 마지막 콤마제거
            if (!string.IsNullOrEmpty(strResult)) strResult = strResult.Substring(0, strResult.Length - 1);

            // 결과를 자료구조에 저장
            this.ruleResult.Add(strResult);

            // 결과 반환
            return strResult;
        }

    }   // end of class

}   // end of namespace
