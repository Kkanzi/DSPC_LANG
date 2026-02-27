using Customer.Framework.Data;
using System;
using System.Collections.Generic;
using System.Data;

namespace Solva.SPC.ControlChart
{
    public class SpcTrendRules
    {
        bool rule1Yn = false;
        public bool Rule1Yn
        {
            get { return rule1Yn; }
            set { rule1Yn = value; }
        }

        bool rule2Yn = false;
        public bool Rule2Yn
        {
            get { return rule2Yn; }
            set { rule2Yn = value; }
        }

        bool rule3Yn = false;
        public bool Rule3Yn
        {
            get { return rule3Yn; }
            set { rule3Yn = value; }
        }

        bool rule4Yn = false;
        public bool Rule4Yn
        {
            get { return rule4Yn; }
            set { rule4Yn = value; }
        }

        bool rule5Yn = false;
        public bool Rule5Yn
        {
            get { return rule5Yn; }
            set { rule5Yn = value; }
        }

        bool rule6Yn = false;
        public bool Rule6Yn
        {
            get { return rule6Yn; }
            set { rule6Yn = value; }
        }

        bool rule7Yn = false;
        public bool Rule7Yn
        {
            get { return rule7Yn; }
            set { rule7Yn = value; }
        }

        bool rule8Yn = false;
        public bool Rule8Yn
        {
            get { return rule8Yn; }
            set { rule8Yn = value; }
        }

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

        // Rule 5 : 연속된 3개점 중 2점 이상이 2시그마 밖에 있음
        int rule5 = 2;
        public int Rule5
        {
            get { return rule5; }
            set { rule5 = value; }
        }

        // Rule 6 : 연속된 5개점 중 4점 이상이 1시그마 밖에 있음
        int rule6 = 4;
        public int Rule6
        {
            get { return rule6; }
            set { rule6 = value; }
        }

        // Rule 7 : 연속된 15개점이 양쪽 1시그마 안에 있음
        int rule7 = 15;
        public int Rule7
        {
            get { return rule7; }
            set { rule7 = value; }
        }

        // Rule 8 : 연속된 8개점이 양쪽 1시그마 밖에 있음
        int rule8 = 8;
        public int Rule8
        {
            get { return rule8; }
            set { rule8 = value; }
        }

        // 관리선 (UCL, LCL)
        decimal dCL;
        decimal uSigma1;
        decimal uSigma2;
        decimal uSigma3;
        decimal dSigma1;
        decimal dSigma2;
        decimal dSigma3;

        // 룰체크 테이블
        DataTable dtRuleCheck;
        public DataTable DtRuleCheck
        {
            get { return dtRuleCheck; }
        }

        // 타점별 RuleCheck 결과를 저장하는 자료구조
        List<string> ruleResult = new List<string>();
        public List<string> RuleResult
        {
            get { return ruleResult; }
        }

        // 생성자
        public SpcTrendRules(decimal ucl, decimal cl, decimal lcl)
        {
            this.setSigmaValues(ucl, cl, lcl);
        }

        public SpcTrendRules(double ucl, double cl, double lcl)
        {
            decimal tempUcl = (decimal)ucl;
            decimal tempCl = (decimal)cl;
            decimal tempLcl = (decimal)lcl;

            this.setSigmaValues(tempUcl, tempCl, tempLcl);
        }

        // 룰체크의 기준이되는 값 설정
        private void setSigmaValues(decimal ucl, decimal cl, decimal lcl)
        {
            this.uSigma3 = ucl;
            this.dSigma3 = lcl;
            this.dCL = cl;

            decimal sigmaWidthU = (ucl - dCL) / 3;
            decimal sigmaWidthL = (dCL - lcl) / 3;

            this.uSigma1 = Math.Round(dCL + sigmaWidthU, 15);
            this.uSigma2 = Math.Round(dCL + sigmaWidthU * 2, 15);
            this.uSigma3 = Math.Round(dCL + sigmaWidthU * 3, 15);

            this.dSigma1 = Math.Round(dCL - sigmaWidthL, 15);
            this.dSigma2 = Math.Round(dCL - sigmaWidthL * 2, 15);
            this.dSigma3 = Math.Round(dCL - sigmaWidthL * 3, 15);

            bool bResult = false;
            int iResult = -1;

            try
            {
                DataTable dtData = Query.Instance.GetAbnormalSetup();

                if (dtData != null && dtData.Rows.Count >= 8)
                {
                    DataRow[] drs1 = dtData.Select(string.Format(@"ABNO_SEQ = {0}", 1));
                    if (drs1 != null && drs1.Length > 0)
                    {
                        bResult = int.TryParse(drs1[0]["ABNO_STANDARD"].ToString(), out iResult);

                        if (bResult)
                        {
                            rule1 = iResult;
                        }

                        if(drs1[0]["ABNO_USEYN"].ToString().ToUpper().Equals("Y"))
                        {
                            rule1Yn = true;
                        }
                        else
                        {
                            rule1Yn = false;
                        }
                    }

                    DataRow[] drs2 = dtData.Select(string.Format(@"ABNO_SEQ = {0}", 2));
                    if (drs2 != null && drs2.Length > 0)
                    {
                        bResult = int.TryParse(drs2[0]["ABNO_STANDARD"].ToString(), out iResult);

                        if (bResult)
                        {
                            rule2 = iResult;
                        }

                        if (drs2[0]["ABNO_USEYN"].ToString().ToUpper().Equals("Y"))
                        {
                            rule2Yn = true;
                        }
                        else
                        {
                            rule2Yn = false;
                        }
                    }

                    DataRow[] drs3 = dtData.Select(string.Format(@"ABNO_SEQ = {0}", 3));
                    if (drs3 != null && drs3.Length > 0)
                    {
                        bResult = int.TryParse(drs3[0]["ABNO_STANDARD"].ToString(), out iResult);

                        if (bResult)
                        {
                            rule3 = iResult;
                        }

                        if (drs3[0]["ABNO_USEYN"].ToString().ToUpper().Equals("Y"))
                        {
                            rule3Yn = true;
                        }
                        else
                        {
                            rule3Yn = false;
                        }
                    }

                    DataRow[] drs4 = dtData.Select(string.Format(@"ABNO_SEQ = {0}", 4));
                    if (drs4 != null && drs4.Length > 0)
                    {
                        bResult = int.TryParse(drs4[0]["ABNO_STANDARD"].ToString(), out iResult);

                        if (bResult)
                        {
                            rule4 = iResult;
                        }

                        if (drs4[0]["ABNO_USEYN"].ToString().ToUpper().Equals("Y"))
                        {
                            rule4Yn = true;
                        }
                        else
                        {
                            rule4Yn = false;
                        }
                    }

                    DataRow[] drs5 = dtData.Select(string.Format(@"ABNO_SEQ = {0}", 5));
                    if (drs5 != null && drs5.Length > 0)
                    {
                        bResult = int.TryParse(drs5[0]["ABNO_STANDARD"].ToString(), out iResult);

                        if (bResult)
                        {
                            rule5 = iResult;
                        }

                        if (drs5[0]["ABNO_USEYN"].ToString().ToUpper().Equals("Y"))
                        {
                            rule5Yn = true;
                        }
                        else
                        {
                            rule5Yn = false;
                        }
                    }

                    DataRow[] drs6 = dtData.Select(string.Format(@"ABNO_SEQ = {0}", 6));
                    if (drs6 != null && drs6.Length > 0)
                    {
                        bResult = int.TryParse(drs6[0]["ABNO_STANDARD"].ToString(), out iResult);

                        if (bResult)
                        {
                            rule6 = iResult;
                        }

                        if (drs6[0]["ABNO_USEYN"].ToString().ToUpper().Equals("Y"))
                        {
                            rule6Yn = true;
                        }
                        else
                        {
                            rule6Yn = false;
                        }
                    }

                    DataRow[] drs7 = dtData.Select(string.Format(@"ABNO_SEQ = {0}", 7));
                    if (drs7 != null && drs7.Length > 0)
                    {
                        bResult = int.TryParse(drs7[0]["ABNO_STANDARD"].ToString(), out iResult);

                        if (bResult)
                        {
                            rule7 = iResult;
                        }

                        if (drs7[0]["ABNO_USEYN"].ToString().ToUpper().Equals("Y"))
                        {
                            rule7Yn = true;
                        }
                        else
                        {
                            rule7Yn = false;
                        }
                    }

                    DataRow[] drs8 = dtData.Select(string.Format(@"ABNO_SEQ = {0}", 8));
                    if (drs8 != null && drs8.Length > 0)
                    {
                        bResult = int.TryParse(drs8[0]["ABNO_STANDARD"].ToString(), out iResult);

                        if (bResult)
                        {
                            rule8 = iResult;
                        }

                        if (drs8[0]["ABNO_USEYN"].ToString().ToUpper().Equals("Y"))
                        {
                            rule8Yn = true;
                        }
                        else
                        {
                            rule8Yn = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                rule1 = 1;
                rule2 = 9;
                rule3 = 6;
                rule4 = 14;
                rule5 = 2;
                rule6 = 4;
                rule7 = 15;
                rule8 = 8;
            }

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
            dtRuleCheck.Columns.Add("OutUp2SigmaCnt", typeof(string));      // 연속된 업.다운 숫자 for rule5
            dtRuleCheck.Columns.Add("OutDown2SigmaCnt", typeof(string));    // 연속된 업.다운 숫자 for rule5
            dtRuleCheck.Columns.Add("OutUp1SigmaCnt", typeof(string));      // 연속된 업.다운 숫자 for rule6
            dtRuleCheck.Columns.Add("OutDown1SigmaCnt", typeof(string));    // 연속된 업.다운 숫자 for rule6
            dtRuleCheck.Columns.Add("Within1SigmaCnt", typeof(string));     // 연속된 1시그마 안쪽 숫자 for rule7
            dtRuleCheck.Columns.Add("Out1SigmaCnt", typeof(string));        // 연속된 1시그마 바깥쪽 숫자 for rule8

            return dtRuleCheck;
        }

        // 값 추가
        public List<string> addPointValue(DataTable dtSummary, SpcChart spcChart, OneSideSpec oneSideSpec)
        {
            string strColName = string.Empty;

            switch (spcChart)
            {
                case SpcChart.scXBarR:
                case SpcChart.scXbarS:
                    strColName = "XBar";
                    break;
                case SpcChart.scXRs:
                    strColName = "X";
                    break;
                case SpcChart.scC:
                case SpcChart.scNP:
                case SpcChart.scP:
                case SpcChart.scU:
                    return null;
            }

            foreach (DataRow dr in dtSummary.Rows)
            {
                decimal value = Convert.ToDecimal(dr[strColName]);
                this.addPointValue(value, oneSideSpec);
            }

            return this.ruleResult;
        }

        // 값 추가
        public string addPointValue(double pointValue, OneSideSpec oneSideSpec)
        {
            decimal temp = (decimal)pointValue;
            return this.addPointValue(temp, oneSideSpec);
        }

        // 값 추가
        public string addPointValue(decimal pointValue, OneSideSpec oneSideSpec)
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
            if(oneSideSpec == OneSideSpec.eLowerNone)
            {
                if (pointValue > this.uSigma3)
                {
                    dr["Out3Sigma"] = "T";
                    strResult += "1,";
                }
                else
                {
                    dr["Out3Sigma"] = "F";
                }
            }
            else if (oneSideSpec == OneSideSpec.eUpperNone)
            {
                if (pointValue < this.dSigma3)
                {
                    dr["Out3Sigma"] = "T";
                    strResult += "1,";
                }
                else
                {
                    dr["Out3Sigma"] = "F";
                }
            }
            else
            {
                if (pointValue > this.uSigma3 || pointValue < this.dSigma3)
                {
                    dr["Out3Sigma"] = "T";
                    strResult += "1,";
                }
                else
                {
                    dr["Out3Sigma"] = "F";
                }
            }

            /////////////////////////////////////////////////////
            // check Rule2
            if (oneSideSpec == OneSideSpec.eNone)
            {
                if (pointValue > dCL)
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
                if (pointValue < dCL)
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

            if (oneSideSpec == OneSideSpec.eNone)
            {
                /////////////////////////////////////////////////////
                // check Rule5
                if (pointValue > this.uSigma2)
                {
                    int formerCnt = 0;
                    if (!isFirstData)
                    {
                        formerCnt = Convert.ToInt32(dtRuleCheck.Rows[formerLocation]["OutUp2SigmaCnt"].ToString());
                    }
                    int cnt = formerCnt + 1;
                    dr["OutUp2SigmaCnt"] = cnt.ToString();

                    if (cnt >= this.rule5)
                    {
                        strResult += "5,";
                    }
                }
                else
                {
                    dr["OutUp2SigmaCnt"] = "0";
                }

                // check Rule5
                if (pointValue < this.dSigma2)
                {
                    int formerCnt = 0;
                    if (!isFirstData)
                    {
                        formerCnt = Convert.ToInt32(dtRuleCheck.Rows[formerLocation]["OutDown2SigmaCnt"].ToString());
                    }
                    int cnt = formerCnt + 1;
                    dr["OutDown2SigmaCnt"] = cnt.ToString();

                    if (cnt >= this.rule5)
                    {
                        strResult += "5,";
                    }
                }
                else
                {
                    dr["OutDown2SigmaCnt"] = "0";
                }

                /////////////////////////////////////////////////////
                // check Rule6
                if (pointValue > this.uSigma1)
                {
                    int formerCnt = 0;
                    if (!isFirstData)
                    {
                        formerCnt = Convert.ToInt32(dtRuleCheck.Rows[formerLocation]["OutUp1SigmaCnt"].ToString());
                    }
                    int cnt = formerCnt + 1;
                    dr["OutUp1SigmaCnt"] = cnt.ToString();

                    if (cnt >= this.rule6)
                    {
                        strResult += "6,";
                    }
                }
                else
                {
                    dr["OutUp1SigmaCnt"] = "0";
                }

                // check Rule6
                if (pointValue < this.dSigma1)
                {
                    int formerCnt = 0;
                    if (!isFirstData)
                    {
                        formerCnt = Convert.ToInt32(dtRuleCheck.Rows[formerLocation]["OutUp1SigmaCnt"].ToString());
                    }
                    int cnt = formerCnt + 1;
                    dr["OutDown1SigmaCnt"] = cnt.ToString();

                    if (cnt >= this.rule6)
                    {
                        strResult += "6,";
                    }
                }
                else
                {
                    dr["OutDown1SigmaCnt"] = "0";
                }

                /////////////////////////////////////////////////////
                // check Rule7
                if (pointValue < this.uSigma1 && pointValue > this.dSigma1)
                {
                    int formerCnt = 0;
                    if (!isFirstData)
                    {
                        formerCnt = Convert.ToInt32(dtRuleCheck.Rows[formerLocation]["Within1SigmaCnt"].ToString());
                    }
                    int cnt = formerCnt + 1;
                    dr["Within1SigmaCnt"] = cnt.ToString();

                    if (cnt >= this.rule7)
                    {
                        strResult += "7,";
                    }
                }
                else
                {
                    dr["Within1SigmaCnt"] = "0";
                }

                /////////////////////////////////////////////////////
                // check Rule8
                if (pointValue > this.uSigma1 || pointValue < this.dSigma1)
                {
                    int formerCnt = 0;
                    if (!isFirstData)
                    {
                        formerCnt = Convert.ToInt32(dtRuleCheck.Rows[formerLocation]["Out1SigmaCnt"].ToString());
                    }
                    int cnt = formerCnt + 1;
                    dr["Out1SigmaCnt"] = cnt.ToString();

                    if (cnt >= this.rule8)
                    {
                        strResult += "8,";
                    }
                }
                else
                {
                    dr["Out1SigmaCnt"] = "0";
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
