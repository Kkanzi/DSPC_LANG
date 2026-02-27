using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Mail;

using Solva.Framework.DB;
using Solva.SPC.ControlChart;
using Solva.Framework.Comm;
using Customer.Framework.Data;
using System.Net;

namespace Customer.Server.Abnormal
{
    public partial class frmMain : BaseFormPop
    {
        //메일 정보
        //string mailIP   = "121.152.74.112";       //포스코대우 메일서버
        string mailIP   = "smtp.gmail.com";         //gmail 메일서버
        string fromMail = "spc@poscotmc.com";
        string strBody  = "관리선 이탈 건이 발생했습니다.";

        // DB Helper 클래스
        MsSqlHelper dbManager = null;

        private bool bBySchedule = false;
        private int positionOfDeciaml = 3;
        string curr_dt = string.Empty;

        clsRabbitMQ rabbitMq;

        public frmMain(string[] args)
        {
            InitializeComponent();

            SetTls();

            dateEdit1.DateTime = DateTime.Now;
            foreach (string strTemp in args)
            {
                if (strTemp == "-s") this.bBySchedule = true;
            }
            
            // 로그설정
            LogHelper.programID = "Customer.Server.Abnormal";

            UserInfo.RoleID = "ServerProgram";
            UserInfo.UserID = "ServerProgram";

            curr_dt = "B";

            LoadCommonInfo();

            // BackGroundWorker 설정 - 이상점 체크
            this.bWorker.WorkerReportsProgress = true;
            this.bWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(bWorker_DoWork);
            this.bWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(bWorker_ProgressChanged);
            this.bWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(bWorker_RunWorkerCompleted);

            // bWorkerMailSend 설정 - 이상발생 메일 발송
            //this.bWorkerMailSend.WorkerReportsProgress = true;
            //this.bWorkerMailSend.DoWork += new System.ComponentModel.DoWorkEventHandler(bWorkerMailSend_DoWork);
            //this.bWorkerMailSend.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(bWorkerMailSend_ProgressChanged);
            //this.bWorkerMailSend.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(bWorkerMailSend_RunWorkerCompleted);

            if (bBySchedule)
            {
                //curr_dt = dateEdit1.DateTime.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss");

                //this.simpleButton1_Click(null, null);

                this.bWorker.RunWorkerAsync();
            }
            //else
            //{
            //    timerMain.Enabled = true;
            //}
        }

        public void SetTls()
        {
            bool platformSupportsTls12 = false;
            foreach (SecurityProtocolType protocol in Enum.GetValues(typeof(SecurityProtocolType)))
            {
                if (protocol.GetHashCode() == 3072)
                {
                    platformSupportsTls12 = true;
                }
            }

            // enable Tls12, if possible
            if (!ServicePointManager.SecurityProtocol.HasFlag((SecurityProtocolType)3072))
            {
                if (platformSupportsTls12)
                {
                    ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;
                }
            }
        }

        void bWorker_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
            if (this.bBySchedule)
            {
                Application.ExitThread();
            }
        }

        void bWorker_ProgressChanged(object sender, System.ComponentModel.ProgressChangedEventArgs e)
        {
            //if (this == null || !this.IsAccessible || this.Disposing || this.IsDisposed) return;
            if (this.Disposing || this.IsDisposed) return;

            if (this.progressBar.InvokeRequired)
            {
                this.Invoke(new Action(delegate() { this.progressBar.Value = e.ProgressPercentage; }));
            }
            else
            {
                this.progressBar.Value = (e.ProgressPercentage > 100) ? 100 : e.ProgressPercentage;
            }
        }

        void bWorker_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            //if (this == null || !this.IsAccessible || this.Disposing || this.IsDisposed) return;
            if (this.Disposing || this.IsDisposed) return;

            dateEdit1.DateTime = DateTime.Now;

            //**** 231214 KJH
            //**** CalcAbnormalMain()은 관리용 스펙으로 스펙아웃, 이상점판단 로직이 들어있다.
            //**** CalcSpecOutMain()은 해석용 스펙으로 스펙아웃 로직만 들어있다.
            //**** 사실상 두 메서드의 차이는 메서드 이름과 달리 관리용이냐 해석용이냐의 차이지
            //**** 스펙아웃과 이상점의 차이는 아님(이름누가지었노)

            CalcAbnormalMain();
            CalcSpecOutMain();
            syncAbnormalList();
            syncSpecOutList();
            //AbnormalMail();
        }

        private DateTime Delay(int MS)
        {
            DateTime ThisMoment = DateTime.Now;
            TimeSpan duration = new TimeSpan(0, 0, 0, 0, MS);
            DateTime AfterWards = ThisMoment.Add(duration);

            while (AfterWards >= ThisMoment)
            {
                System.Windows.Forms.Application.DoEvents();
                ThisMoment = DateTime.Now;
            }

            return DateTime.Now;
        }

        #region 관리용 항목이거나 비관리 항목인 것
        private void LoadCommonInfo()
        {
            rabbitMq = new clsRabbitMQ
            (
             //_serverUrl: AppConfigHelper.readAppSetting("ServerUrl")
            // , _serverHostNm: AppConfigHelper.readAppSetting("ServerHostName")
            // , _serverPort: AppConfigHelper.readAppSetting("ServerPort")
            // , _userName: AppConfigHelper.readAppSetting("UserName")
            // , _password: AppConfigHelper.readAppSetting("Password")

             _serverUrl: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("ServerUrl"))
            , _serverHostNm: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("ServerHostName"))
            , _serverPort: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("ServerPort"))
            , _userName: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("UserName"))
            , _password: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("Password"))
            );
        }

        private void syncAbnormalList()
        {
            try
            {
                DataTable dtData = Query.Instance.GetMQAbnormalList();

                if (dtData == null || dtData.Rows.Count == 0) return;

                dtData.Columns.Remove("IS_SENT");

                //rabbitMq.SendTopicMq(DataInfo.RoutingPatternStat, DataInfo.RoutingKeyStatTwo, DataInfo.QueuesStatTwo, dtData, "tbl_spc_abnormal_result");
                rabbitMq.SendTopicMqAbnormalSpecOut(dtData, "tbl_spc_abnormal_result");

                string strColumnName = "idxKey";
                string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
                if (!string.IsNullOrEmpty(result))
                {
                    Query.Instance.ResetMQAbnormalList(result);
                }
            }
            catch (Exception ex)
            {
                this.writeLog("Loop", "syncAbnormalList", ex.ToString());
            }
        }

        private void syncSpecOutList()
        {
            try
            {
                DataTable dtData = Query.Instance.GetMQSpecOutList();

                if (dtData == null || dtData.Rows.Count == 0) return;

                dtData.Columns.Remove("IS_SENT");

                //rabbitMq.SendTopicMq(DataInfo.RoutingPatternStat, DataInfo.RoutingKeyStatTwo, DataInfo.QueuesStatTwo, dtData, "tbl_spc_bad_result");
                rabbitMq.SendTopicMqAbnormalSpecOut(dtData, "tbl_spc_bad_result");

                string strColumnName = "idxKey";
                string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
                if (!string.IsNullOrEmpty(result))
                {
                    Query.Instance.ResetMQSpecOutList(result);
                }
            }
            catch (Exception ex)
            {
                this.writeLog("Loop", "syncSpecOutList", ex.ToString());
            }
        }

        private void CalcAbnormalMain()
        {
            // OPL_YN = 'Y'(고정성관리선 = Y인 관리용관리선)인 스펙으로 
            // 이상점, 스펙아웃모두체크함
            DataTable dtList = GetTotalList();

            if (dtList != null && dtList.Rows.Count > 0)
            {
                int totalCount = dtList.Rows.Count;
                for (int i = 0; i < totalCount; i++)
                {
                    DataRow dr = dtList.Rows[i];

                    ProcessIndex(dr);
                }
            }

            // 사실상 스펙아웃은 모든 스펙에 대해, 
            // 이상점은 관리용 스펙에 대해서만 I/F 함.
        }

        private DataTable GetTotalList()
        {
            DataTable dtData = new DataTable();

            DataTable tmpDtData = Query.Instance.GetGoodsInspectList();

            DataRow[] drs = tmpDtData.Select(string.Format(@"USE_YN = 'Y' AND ISNULL(OPL_YN, 'N') = 'Y'"));

            if (drs == null || drs.Length == 0) return null;

            dtData = drs.CopyToDataTable();

            return dtData;
        }

        private void ProcessIndex(DataRow dRow)
        {
            if (dRow["QUA_TYPE"].ToString().Equals("N"))   //정량이면
            {
                InspectionSelectInfo info = new InspectionSelectInfo(dRow);

                info.DateFrom = dateEdit1.DateTime.AddMonths(-1).ToString("yyyy-MM-dd");
                info.DateTo = dateEdit1.DateTime.ToString("yyyy-MM-dd");

                DataTable dtData = Query.Instance.GetInspectDataTOPN(info, 15);
                if (dtData != null && dtData.Rows.Count > 0)
                {
                    calculateProcessIndex(dtData, info);
                }
            }
            else if (dRow["QUA_TYPE"].ToString().Equals("L"))  // 정성이면
            {
                InspectionSelectInfo infoAbno = new InspectionSelectInfo(dRow);
                // 계수형(이상점)은 today - 1 까지의 데이터로 계산한다. (당일 불량율과 전체불량율로 관리선을 구하기때문에 금일까지체크하면 관리기준선이 계속 달라짐)
                infoAbno.DateFrom = dateEdit1.DateTime.AddMonths(-1).ToString("yyyy-MM-dd");
                infoAbno.DateTo = dateEdit1.DateTime.AddDays(-1).ToString("yyyy-MM-dd");

                InspectionSelectInfo infoSpec = new InspectionSelectInfo(dRow);
                // 계수형(불량)은 today 까지의 데이터로 계산한다. (당일 불량율과 전체불량율로 관리선을 구하기때문에 금일까지체크하면 관리기준선이 계속 달라짐)
                infoSpec.DateFrom = dateEdit1.DateTime.AddMonths(-1).ToString("yyyy-MM-dd");
                infoSpec.DateTo = dateEdit1.DateTime.AddDays(0).ToString("yyyy-MM-dd");

                // 이상점과 스펙아웃의 조회기준일자가 다름.
                DataTable dtData = Query.Instance.GetInspectChoiceData(infoAbno);
                DataTable dtLot = Query.Instance.GetInspectChoiceLotData(infoSpec);
                if ((dtData != null && dtData.Rows.Count > 0)
                    || (dtLot != null && dtLot.Rows.Count > 0))
                {
                    calculateProcessIndex_L(dtData, dtLot, infoAbno, infoSpec);
                }
            }
            
        }

        // P, NP관리도에서 CL 계산에 이용
        public double getPbar(DataTable dtData, String colGroupCount, String colOccurCount)
        {
            double pBar = double.NaN;

            int sumOfInspect = 0;
            int sumOfDefect = 0;

            foreach (DataRow dr in dtData.Rows)
            {
                try
                {
                    sumOfInspect += Convert.ToInt32(dr[colGroupCount]);
                    sumOfDefect += Convert.ToInt32(dr[colOccurCount]);
                }
                catch
                {
                    continue;
                }
            }

            pBar = sumOfDefect / (double)sumOfInspect;

            return pBar;
        }

        ///// <summary>
        ///// 이상점 처리로직(정성)
        ///// </summary>
        ///// <param name="dtData">이상점체크용 데이터(일별)</param>
        ///// <param name="dtLot">스펙아웃체크용 데이터(LOT별)</param>
        ///// <param name="info"></param>
        ///// 

        /// <summary>
        /// 이상점 처리로직(정성)
        /// </summary>
        /// <param name="dtAbno">이상점체크용 데이터(일별)</param>
        /// <param name="dtSpec">스펙아웃체크용 데이터(LOT별)</param>
        /// <param name="infoAbno">이상점체크용 스펙</param>
        /// <param name="infoSpec">스펙아웃체크용 스펙</param>
        private void calculateProcessIndex_L(DataTable dtAbno, DataTable dtSpec, InspectionSelectInfo infoAbno, InspectionSelectInfo infoSpec)
        {
            // 타점 인덱스
            int pointIndex = 0;
            int pointSpecIndex = 0;
            int pointSpecNGIndex = 0;

            string colGroupCount = "PRODUCT_CNT";
            string colOccurCount = "BAD_CNT";

            // 검사수, 결점수, 불량률
            int countOfInspect = 0;
            int countOfDefect = 0;
            double dValue = double.NaN;

            // 8 Trend Rule
            SpcTrendRulesAttributes trendRule = new SpcTrendRulesAttributes();

            // 관리선 값(dCL이 P BAR값이다)
            double dUCL = double.NaN, dCL = double.NaN, dLCL = double.NaN;
            double dUSL = double.NaN, dLSL = double.NaN;

            dCL = getPbar(dtAbno, colGroupCount, colOccurCount);

            dUSL = string.IsNullOrEmpty(infoAbno.SpecUpper) ? double.NaN : Double.Parse(infoAbno.SpecUpper);
            dLSL = string.IsNullOrEmpty(infoAbno.SpecLower) ? double.NaN : Double.Parse(infoAbno.SpecLower);

            DataTable dss = dtSpec.Select("OK_NG = 'NG'").CopyToDataTable();

            ///////////////////////////////////////////////////////////////////////
            // 스펙아웃 데이터 계산
            foreach (DataRow dr in dtSpec.Rows)
            {
                // 계수형의 경우 스펙선으로의 비교를 하지않아도 명확하게 합/불 판정이되어있기때문에
                // 조회기간에 해당하는 LOT의 리스트에서 NG판정(value : -0.5)인것을 전부 불합격으로 보고
                // 스펙아웃 대상으로 판별한다. (P관리도는)
                string TmpValue = string.Empty;
                double TmpDValue = 0;
                string strSpecOutType = string.Empty;
                string strDate = Convert.ToDateTime(dr["INSPECT_DT"]).ToString("yyyy-MM-dd HH:mm:ss");

                if (dr["OK_NG"].ToString().Equals("NG"))
                {
                    TmpValue = dr["INSP_DATA"].ToString();
                    if (!string.IsNullOrEmpty(TmpValue))
                    {
                        double.TryParse(TmpValue, out TmpDValue);

                        if (!(dLSL is double.NaN))
                        {
                            if (TmpDValue < dLSL)
                            {
                                strSpecOutType = "spuOut";
                            }
                        }

                        if (!(dUSL is double.NaN))
                        {
                            if (TmpDValue > dUSL)
                            {
                                strSpecOutType = "spuOut";
                            }
                        }
                    }
                    string LOT = dr["LOT_ID"].ToString();
                    pointSpecNGIndex++;
                    saveSpecOutQuery(dr, infoSpec, strSpecOutType, LOT, LOT, strDate);
                }

                pointSpecIndex++;

            }

            ///////////////////////////////////////////////////////////////////////
            // 이상점 데이터 계산
            foreach (DataRow dr in dtAbno.Rows)
            {
                // 측정값
                try
                {
                    if (!String.IsNullOrEmpty(colGroupCount))
                    {
                        countOfInspect = Convert.ToInt32(dr[colGroupCount]);
                    }

                    countOfDefect = Convert.ToInt32(dr[colOccurCount]);
                }
                catch
                {
                    continue;
                }

                // UCL, LCL계산
                dUCL = dCL + 3 * Math.Sqrt(dCL * (1 - dCL) / countOfInspect);
                dLCL = dCL - 3 * Math.Sqrt(dCL * (1 - dCL) / countOfInspect);
                dValue = Math.Round((double)countOfDefect / countOfInspect, positionOfDeciaml);
                

                // 4 TrendRule 체크
                string ruleResult = trendRule.addPointValue(dValue, dLCL, dCL, dUCL);
                if (ruleResult.Contains("1"))
                {
                    //이상점 발생일자에 해당하는 LOT번호 중 가장 MAX값의 LOT를 대표로 이상발생처리하여 저장한다.
                    string LOT = dr["MAX_LOT_ID"].ToString();
                    Query.Instance.SaveAbnormalList(infoAbno, LOT, LOT, "1", Convert.ToDateTime(dr["INSPECT_DT"]));
                }

                // 타점 인덱스 증가
                pointIndex++;
            }
        }


        /// <summary>
        /// 이상점 처리로직(정량)
        /// </summary>
        /// <param name="dtData"></param>
        /// <param name="info"></param>
        private void calculateProcessIndex(DataTable dtData, InspectionSelectInfo info)
        {
            int sampleSize = Int32.Parse(info.SampleSize);

            double dUsl = string.IsNullOrEmpty(info.SpecUpper) ? double.NaN : Double.Parse(info.SpecUpper);
            double dLsl = string.IsNullOrEmpty(info.SpecLower) ? double.NaN : Double.Parse(info.SpecLower);

            double dValue = 0;

            bool specout = false;

            string TmpValue = string.Empty;
            double TmpDValue = 0;
            bool TmpbValue = false;

            // 관리선 값
            double dUCL = double.NaN, dCL = double.NaN, dLCL = double.NaN;
            double dFormerUCL = 0, dFormerCL = 0, dFormerLCL = 0;
            ChartKind sCurrType = ChartKind.chartInterpret;
            ChartKind sFormerType = ChartKind.chartInterpret;

            string tmpChartCode = string.Empty;
            string tmpFormerChartCode = string.Empty;

            DataTable controlLineData = Query.Instance.GetControlLine(info);

            SpcTrendRules trendRule = null;

            string strLotId = string.Empty;

            if (dtData != null && dtData.Rows.Count >= sampleSize)
            {
                try
                {
                    // 통계량 계산
                    DataTable dtOrg = ConrolChartManager.summaryData(dtData, "LOT_ID", "INSPECT_DT", "INSP_DATA", sampleSize, SpcSummaryMehtod.ssmSampleSize, SpcMissingMethod.ssmRemove);
                    if (dtOrg == null || (sampleSize > 1 && dtOrg.Rows.Count == 0) || (sampleSize == 1 && dtOrg.Rows.Count < 2))
                    {
                        //string msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [수량부족]({5})", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId, dtOrg.Rows.Count);
                        //writeLog("calculateProcessIndex", "DB", msg);
                        return;
                    }

                    DataTable dtSummary = dtOrg.AsEnumerable().Take(15).CopyToDataTable().Select().OrderBy(u => u["XLabel"]).CopyToDataTable();

                    SpcChart spcChart = new SpcChart();
                    switch (info.ChartCode)
                    {
                        case "xbarr": spcChart = SpcChart.scXBarR; break;
                        case "xbars": spcChart = SpcChart.scXbarS; break;
                        case "xrs": spcChart = SpcChart.scXRs; break;
                    }

                    string abnormal_type = string.Empty;
                    string strSpecOutType = string.Empty; //20190801 U1

                    foreach (DataRow dr in dtSummary.Rows)
                    {
                        string strDate = Convert.ToDateTime(dr["XDATE"]).ToString("yyyy-MM-dd HH:mm:ss");
                        DataRow[] drSpec = controlLineData.Select("SpecDate <= '" + strDate + "'", "SpecDate desc");
                        DataRow[] drControlLine = controlLineData.Select("ControlLineDate <= '" + strDate + "'", "ControlLineDate desc");

                        // 스펙/관리선이 하나도 없으면 이 포인트는 판단 대상에서 제외
                        if (drSpec == null || drSpec.Length == 0 ||
                            drControlLine == null || drControlLine.Length == 0)
                        {
                            writeLog("calculateProcessIndex", "SkipNoSpec",
                                $"[FACT:{info.FactId}][LINE:{info.LineId}][PROC:{info.ProcId}][GODS:{info.GodsId}][INSP:{info.InspId}] " +
                                $"Spec/ControlLine 없음, XDATE={strDate}");
                            continue;
                        }

                        tmpChartCode = "";
                        if (drSpec != null && drSpec.Length > 0)
                        {
                            double.TryParse(drSpec[0]["Lsl"].ToString(), out dLsl);
                            double.TryParse(drSpec[0]["Usl"].ToString(), out dUsl);
                        }

                        switch (spcChart)
                        {
                            case SpcChart.scXBarR:
                            case SpcChart.scXbarS:
                                dValue = Convert.ToDouble(dr["XBar"]);
                                break;
                            case SpcChart.scXRs:
                                dValue = Convert.ToDouble(dr["X"]);
                                break;
                            default:
                                dValue = 0;
                                break;
                        }

                        
                        if (drControlLine[0]["OPL_YN"].ToString().Equals("Y"))
                        {
                            double.TryParse(drControlLine[0]["UOPL"].ToString(), out dUCL);
                            double.TryParse(drControlLine[0]["OPL"].ToString(), out dCL);
                            double.TryParse(drControlLine[0]["LOPL"].ToString(), out dLCL);

                            sCurrType = ChartKind.chartOpl;
                        }
                        else if (drControlLine[0]["MANAGECHART_YN"].ToString().Equals("Y"))
                        {
                            double.TryParse(drControlLine[0]["UclMain"].ToString(), out dUCL);
                            double.TryParse(drControlLine[0]["ClMain"].ToString(), out dCL);
                            double.TryParse(drControlLine[0]["LclMain"].ToString(), out dLCL);

                            sCurrType = ChartKind.chartManagement;
                        }
                        else
                        {
                            sCurrType = ChartKind.chartInterpret;

                            dFormerUCL = 0;
                            dFormerCL = 0;
                            dFormerLCL = 0;
                            sFormerType = sCurrType;

                            continue;
                        }

                        OneSideSpec opensideSpec = new OneSideSpec();
                        opensideSpec = OneSideSpec.eNone;

                        if (drSpec.Length > 0)
                        {
                            if ((drSpec[0]["Usl"] == DBNull.Value || drSpec[0]["Usl"].ToString() == "") && (drSpec[0]["Lsl"] != DBNull.Value && drSpec[0]["Lsl"].ToString() != ""))
                            {
                                opensideSpec = OneSideSpec.eUpperNone;
                            }
                            else if ((drSpec[0]["Usl"] != DBNull.Value && drSpec[0]["Usl"].ToString() != "") && (drSpec[0]["Lsl"] == DBNull.Value || drSpec[0]["Lsl"].ToString() == ""))
                            {
                                opensideSpec = OneSideSpec.eLowerNone;
                            }
                        }

                        DataRow[] drs = dtData.Select(string.Format("LOT_ID = '{0}'", dr["XLabel"].ToString()));

                        if ((dUCL != dFormerUCL || dCL != dFormerCL || dLCL != dFormerLCL || sCurrType != sFormerType || trendRule == null))
                        {
                            trendRule = new SpcTrendRules(dUCL, dCL, dLCL);
                        }

                        specout = false;

                        foreach (DataRow drow in drs)
                        {
                            TmpValue = drow["INSP_DATA"].ToString();
                            if (!string.IsNullOrEmpty(TmpValue))
                            {
                                TmpbValue = double.TryParse(TmpValue, out TmpDValue);

                                if (!TmpbValue) continue;

                                if (drSpec[0]["Lsl"] != DBNull.Value)
                                {
                                    if (TmpDValue < dLsl)
                                    {
                                        specout = true;
                                        strSpecOutType = "spuLower";

                                        break;
                                    }
                                }

                                if (drSpec[0]["Usl"] != DBNull.Value)
                                {
                                    if (TmpDValue > dUsl)
                                    {
                                        specout = true;
                                        strSpecOutType = "spuUpper";

                                        break;
                                    }
                                }
                            }
                        }

                        // 8 TrendRule 체크
                        abnormal_type = string.Empty;

                        if (specout)
                        {
                            abnormal_type = "0";
                        }
                        else if (sCurrType != ChartKind.chartInterpret)
                        {
                            string ruleResult = trendRule.addPointValue(dValue, opensideSpec);

                            if (trendRule.Rule1Yn && ruleResult.Contains("1")) abnormal_type = "1";
                            else if (trendRule.Rule2Yn && ruleResult.Contains("2")) abnormal_type = "2";
                            else if (trendRule.Rule3Yn && ruleResult.Contains("3")) abnormal_type = "3";
                            else if (trendRule.Rule4Yn && ruleResult.Contains("4")) abnormal_type = "4";
                            else if (trendRule.Rule5Yn && ruleResult.Contains("5")) abnormal_type = "5";
                            else if (trendRule.Rule6Yn && ruleResult.Contains("6")) abnormal_type = "6";
                            else if (trendRule.Rule7Yn && ruleResult.Contains("7")) abnormal_type = "7";
                            else if (trendRule.Rule8Yn && ruleResult.Contains("8")) abnormal_type = "8";
                        }

                        if (!string.IsNullOrEmpty(abnormal_type))
                        {
                            if (abnormal_type.Equals("0")) //스펙아웃
                            {
                                string msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [Abnormal:{5}]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId, abnormal_type);
                                addMessage(msg);
                                saveSpecOutQuery(dr, info, strSpecOutType, drs[0]["LOT_ID"].ToString(), drs[0]["LOT_NO"].ToString(), dr["XDATE"].ToString());//20190801 U1
                            }
                            else //이상점 발생 저장용 
                            {
                                if (drs != null && drs.Length > 0)
                                {
                                    string msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [Abnormal:{5}]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId, abnormal_type);
                                    addMessage(msg);
                                    Query.Instance.SaveAbnormalList(info, drs[0]["LOT_ID"].ToString(), drs[0]["LOT_NO"].ToString(), abnormal_type, Convert.ToDateTime(dr["XDATE"]));
                                }
                            }
                        }

                        // 관리선 저장
                        dFormerUCL = dUCL;
                        dFormerCL = dCL;
                        dFormerLCL = dLCL;
                        sFormerType = sCurrType;

                        tmpFormerChartCode = tmpChartCode;
                    }
                }
                catch (Exception ex)
                {
                    // 로그
                    string msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [Failure:msg{5}]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId, ex.Message);
                    this.writeLog("calculateProcessIndex", "Error", msg + " ==> " + ex.GetBaseException());
                }
            }
            else
            {
                // 로그
                //string msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [No Data]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId);
                //this.writeLog("calculateProcessIndex", "No Data", msg);
            }
        }
        #endregion
        
        #region 해석용이면서 비관리 항목이 아닌 것
        private void CalcSpecOutMain()
        {
            // OPL_YN <> 'Y'(고정성관리선 = N인 해석용)인 스펙으로
            // 스펙아웃만 체크

            DataTable dtList = GetTotalListSpecOut();

            if (dtList == null || dtList.Rows.Count == 0) return;
            int totalCount = dtList.Rows.Count;
            for (int i = 0; i < totalCount; i++)
            {
                DataRow dr = dtList.Rows[i];

                ProcessIndexSpecOut(dr);
            }

            // 사실상 스펙아웃은 모든 스펙에 대해, 
            // 이상점은 관리용 스펙에 대해서만 I/F 함.
        }

        private DataTable GetTotalListSpecOut()
        {
            DataTable dtData = new DataTable();

            DataTable tmpDtData = Query.Instance.GetGoodsInspectList();

            DataRow[] drs = tmpDtData.Select(string.Format(@"USE_YN = 'Y' AND ISNULL(OPL_YN, 'N') <> 'Y'"));

            if (drs == null || drs.Length == 0) return null;
            dtData = drs.CopyToDataTable();

            return dtData;
        }

        private void ProcessIndexSpecOut(DataRow dRow)
        {
            InspectionSelectInfo info = new InspectionSelectInfo(dRow);

            if (info.QuaType.Equals("N"))
            {
                info.DateFrom = dateEdit1.DateTime.ToString("yyyy-MM-01");
                info.DateTo = dateEdit1.DateTime.ToString("yyyy-MM-dd");
                DataTable dtData = Query.Instance.GetInspectData(info);
                if (dtData != null && dtData.Rows.Count > 0)
                {
                    calculateProcessIndexSpecOut(dtData, info);
                }
            }
            else if (info.QuaType.Equals("L"))
            {
                // 계수형은 today - 1 까지의 데이터로 계산한다. (당일 불량율과 전체불량율로 관리선을 구하기때문에 금일까지체크하면 관리기준선이 계속 달라짐)
                info.DateFrom = dateEdit1.DateTime.AddMonths(-1).ToString("yyyy-MM-dd");
                info.DateTo = dateEdit1.DateTime.AddDays(-1).ToString("yyyy-MM-dd");

                DataTable dtLot = Query.Instance.GetInspectChoiceLotData(info);
                if (dtLot != null && dtLot.Rows.Count > 0)
                {
                    calculateProcessIndexSpecOut_L(dtLot, info);
                }
            }
        }
        /// <summary>
        /// 스펙아웃처리로직(정성)
        /// </summary>
        /// <param name="dtData"></param>
        /// <param name="info"></param>
        private void calculateProcessIndexSpecOut_L(DataTable dtLot, InspectionSelectInfo info)
        {
            // 타점 인덱스
            int pointSpecIndex = 0;

            // 검사수, 결점수, 불량률
            double dUSL = double.NaN, dLSL = double.NaN;

            dUSL = string.IsNullOrEmpty(info.SpecUpper) ? double.NaN : Double.Parse(info.SpecUpper);
            dLSL = string.IsNullOrEmpty(info.SpecLower) ? double.NaN : Double.Parse(info.SpecLower);

            ///////////////////////////////////////////////////////////////////////
            // 스펙아웃 데이터 계산
            foreach (DataRow dr in dtLot.Rows)
            {
                // 계수형의 경우 스펙선으로의 비교를 하지않아도 명확하게 합/불 판정이되어있기때문에
                // 조회기간에 해당하는 LOT의 리스트에서 NG판정(value : -0.5)인것을 전부 불합격으로 보고
                // 스펙아웃 대상으로 판별한다. (P관리도는)
                string TmpValue = string.Empty;
                double TmpDValue = 0;
                string strSpecOutType = string.Empty;
                string strDate = Convert.ToDateTime(dr["INSPECT_DT"]).ToString("yyyy-MM-dd HH:mm:ss");

                if (dr["OK_NG"].ToString().Equals("NG"))
                {
                    TmpValue = dr["INSP_DATA"].ToString();
                    if (!string.IsNullOrEmpty(TmpValue))
                    {
                        double.TryParse(TmpValue, out TmpDValue);

                        if (!(dLSL is double.NaN))
                        {
                            if (TmpDValue < dLSL)
                            {
                                strSpecOutType = "spuOut";
                                break;
                            }
                        }

                        if (!(dUSL is double.NaN))
                        {
                            if (TmpDValue > dUSL)
                            {
                                strSpecOutType = "spuOut";
                                break;
                            }
                        }
                    }

                    string LOT = dr["LOT_ID"].ToString();
                    saveSpecOutQuery(dr, info, strSpecOutType, LOT, LOT, strDate);
                }

                pointSpecIndex++;
            }
        }

        /// <summary>
        /// 스펙아웃 처리로직(정량)
        /// </summary>
        /// <param name="dtData"></param>
        /// <param name="info"></param>
        private void calculateProcessIndexSpecOut(DataTable dtData, InspectionSelectInfo info)
        {
            int sampleSize = Int32.Parse(info.SampleSize);

            double dUsl = string.IsNullOrEmpty(info.SpecUpper) ? double.NaN : Double.Parse(info.SpecUpper);
            double dLsl = string.IsNullOrEmpty(info.SpecLower) ? double.NaN : Double.Parse(info.SpecLower);

            DataTable controlLineData = Query.Instance.GetControlLine(info);

            string TmpValue = string.Empty;
            double TmpDValue = 0;
            bool TmpbValue = false;

            bool specout = false;

            if (dtData != null && dtData.Rows.Count >= sampleSize)
            {
                try
                {
                    // 통계량 계산
                    DataTable dtSummary = ConrolChartManager.summaryData(dtData, "LOT_ID", "INSPECT_DT", "INSP_DATA", sampleSize, SpcSummaryMehtod.ssmSampleSize, SpcMissingMethod.ssmRemove);
                    if (dtSummary == null || (sampleSize > 1 && dtSummary.Rows.Count == 0) || (sampleSize == 1 && dtSummary.Rows.Count < 2))
                    {
                        return;
                    }

                    string strSpecOutType = string.Empty;//20190801 U1

                    foreach (DataRow dr in dtSummary.Rows)
                    {
                        string strDate = Convert.ToDateTime(dr["XDATE"]).ToString("yyyy-MM-dd HH:mm:ss");
                        DataRow[] drControlLine = controlLineData.Select("ControlLineDate <= '" + strDate + "'", "ControlLineDate desc");
                        DataRow[] drSpec = controlLineData.Select("SpecDate <= '" + strDate + "'", "SpecDate desc");

                        // 스펙/관리선이 하나도 없으면 이 포인트는 판단 대상에서 제외
                        if (drSpec == null || drSpec.Length == 0 ||
                            drControlLine == null || drControlLine.Length == 0)
                        {
                            writeLog("calculateProcessIndex", "SkipNoSpec",
                                $"[FACT:{info.FactId}][LINE:{info.LineId}][PROC:{info.ProcId}][GODS:{info.GodsId}][INSP:{info.InspId}] " +
                                $"Spec/ControlLine 없음, XDATE={strDate}");
                            continue;
                        }

                        if (drSpec != null && drSpec.Length > 0)
                        {
                            double.TryParse(drSpec[0]["Lsl"].ToString(), out dLsl);
                            double.TryParse(drSpec[0]["Usl"].ToString(), out dUsl);
                        }

                        DataRow[] drs = dtData.Select(string.Format("LOT_ID = '{0}'", dr["XLabel"].ToString()));
                        specout = false;
                        foreach (DataRow drow in drs)
                        {
                            TmpValue = drow["INSP_DATA"].ToString();
                            if (!string.IsNullOrEmpty(TmpValue))
                            {
                                TmpbValue = double.TryParse(TmpValue, out TmpDValue);

                                if (!TmpbValue) continue;

                                if (drSpec[0]["Lsl"] != DBNull.Value)
                                {
                                    if (TmpDValue < dLsl)
                                    {
                                        specout = true;
                                        strSpecOutType = "spuLower";//20190801 U1

                                        break;
                                    }
                                }

                                if (drSpec[0]["Usl"] != DBNull.Value)
                                {
                                    if (TmpDValue > dUsl)
                                    {
                                        specout = true;
                                        strSpecOutType = "spuUpper";//20190801 U1

                                        break;
                                    }
                                }
                            }
                        }
                        
                        if (specout)
                        {
                            
                            if (drs != null && drs.Length > 0)
                            {
                                string msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [Abnormal:{5}] [SPEC_OUT]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId, "0");
                                addMessage(msg);

                                saveSpecOutQuery(dr, info, strSpecOutType, drs[0]["LOT_ID"].ToString(), drs[0]["LOT_NO"].ToString(), dr["XDATE"].ToString());//20190801 U1
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // 로그
                    string msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [Failure:msg{5}]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId, ex.Message);
                    this.writeLog("calculateProcessIndex", "Error", msg + " ==> " + ex.GetBaseException());
                }
            }
            else
            {
                // 로그
                //string msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [No Data]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId);
                //this.writeLog("calculateProcessIndex", "No Data", msg);
            }
        }
        #endregion

        private void saveSpecOutQuery(DataRow dr, InspectionSelectInfo info, string strSpecOutType, string strLOT_ID, string strLOT_NO, string strINSPECT_DT) //20190801 U1
        {
            string chkPointCode = string.Empty;

            SpcPointInfo sPI = new SpcPointInfo();

            sPI.strLotId = strLOT_ID;
            sPI.HQ = info.HQ;
            sPI.HQUNIT = info.HQUNIT;
            sPI.FactId = info.FactId;
            sPI.LineId = info.LineId;
            sPI.ProcId = info.ProcId;
            sPI.GodsId = info.GodsId;
            sPI.InspId = info.InspId;
            sPI.wdate = strINSPECT_DT;
            sPI.Type = strSpecOutType; 
            sPI.TreatYN = "N"; 
            sPI.strLotNo = strLOT_NO;
            sPI.strIsDoosanItem = info.IsDoosanItem;
            sPI.SpecLower = info.SpecLower;
            sPI.SpecMid = info.SpecMid;
            sPI.SpecUpper = info.SpecUpper;

            Query.Instance.SaveSpecOut(sPI, chkPointCode, "Y");
        }

        void bWorkerMailSend_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
            if (this.bBySchedule)
            {
                Application.ExitThread();
            }
        }

        void bWorkerMailSend_ProgressChanged(object sender, System.ComponentModel.ProgressChangedEventArgs e)
        {
            if (this.progressBar.InvokeRequired)
            {
                this.Invoke(new Action(delegate() { this.progressBar.Value = e.ProgressPercentage; }));
            }
            else
            {
                this.progressBar.Value = e.ProgressPercentage;
            }
        }

        void bWorkerMailSend_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            sb.Clear();
            sb.AppendLine("SELECT TRANSACTION_ID, SUBJECT, BODY, TO_MAIL, FROM_MAIL, A.FACT_ID, B.NAME_K FACT_NAME, A.GODS_ID, C.NAME_K GODS_NAME, ");
            sb.AppendLine("       A.INSP_ID, D.NAME_K INSP_NAME, INSPECT_GROUP, ");
            sb.AppendLine("       CASE INSPECT_GROUP WHEN '1'  THEN '셋업검사' WHEN '2' THEN '자주검사' WHEN '3' THEN '최종검사' ELSE '' END INSPECT_NAME, ");
	        sb.AppendLine("       CAVITY, REM");
            sb.AppendLine("FROM   TBL_SPC_ABNORMAL_MAIL A, TBL_COM_FACTORY B, TBL_COM_GOODS C, TBL_SPC_INSPECT D ");
            sb.AppendLine("WHERE  A.FACT_ID = B.FACT_ID ");
            sb.AppendLine("AND    B.FACT_ID = C.FACT_ID ");
            sb.AppendLine("AND    A.GODS_ID = C.GODS_ID ");
            sb.AppendLine("AND    A.INSP_ID = D.INSP_ID ");
            sb.AppendLine("AND    A.FIRE_CHK = '' ");
            sb.AppendLine("AND    B.USE_YN = 'Y' ");
            sb.AppendLine("AND    C.USE_YN = 'Y' ");
            sb.AppendLine("AND    D.USE_YN = 'Y' ");
            this.writeLog("Send Mail", "bWorkerMailSend_DoWork", sb.ToString());
            DataTable dtData = this.dbManager.DirectQuery(sb.ToString());

            int totalCount = dtData.Rows.Count;
            if (dtData != null && dtData.Rows.Count > 0)
            {
                this.writeLog("Send Mail", "bWorkerMailSend_DoWork", "Send Mail Start");
                for (int i = 0; i < totalCount; i++)
                {
                    int iProgress = ((i + 1) * 100) / totalCount;
                    //bWorkerMailSend.ReportProgress(iProgress);

                    DataRow r = dtData.Rows[i];
                    sb.Clear();
                    sb.AppendLine(r["BODY"].ToString());
                    sb.AppendLine("공장명 : " + r["FACT_NAME"].ToString());
                    sb.AppendLine("품  명 : " + r["GODS_NAME"].ToString());
                    sb.AppendLine("항  목 : " + r["INSP_NAME"].ToString());
                    sb.AppendLine("검사명 : " + r["INSPECT_NAME"].ToString());
                    sb.AppendLine("CAVITY : " + r["CAVITY"].ToString());

                    SmtpClient client = null;
                    MailMessage mail  = null;
                    try
                    {
                        mail = new MailMessage();

                        mail.From = new MailAddress(r["FROM_MAIL"].ToString());
                        mail.To.Add(new MailAddress(r["TO_MAIL"].ToString()));
                        mail.Subject = r["subject"].ToString();
                        mail.Body = sb.ToString();

                        mail.SubjectEncoding = Encoding.UTF8;
                        mail.BodyEncoding = Encoding.UTF8;
                        client = new SmtpClient(mailIP);
                        client.Send(mail);
                        this.writeLog("Send Mail", "bWorkerMailSend_DoWork", "[메일발송성공] To Mail : " + r["TO_MAIL"].ToString());

                        sb.Clear();
                        sb.Append("UPDATE TBL_COM_ABNORMAL_MAIL SET FIRE_CHK = 'Y', SENT_DATE = GETDATE() WHERE IDX = '" + r["idx"].ToString() + "' ");
                        dbManager.DirectQuery(sb.ToString());
                    }
                    catch (Exception ex)
                    {
                        this.writeLog("Send Mail", "bWorkerMailSend_DoWork", "Send Mail Error : " + ex.GetBaseException());
                    }
                    finally
                    {
                        if (client != null) client.Dispose();
                        if (mail != null)   mail.Dispose();
                    }
                }
                this.writeLog("Send Mail", "bWorkerMailSend_DoWork", "Send Mail End");
            }
        }

        // 로그 쌓기
        private void writeLog(string strForm, string strFunction, string strLog)
        {
            addMessage(strLog);
            LogHelper.writeLogOnFile(strForm, strFunction, strLog);
        }

        // 화면 로그 쓰기
        private void addMessage(string strMessage)
        {
            //if (this == null || !this.IsAccessible || this.Disposing || this.IsDisposed) return;
            if (this == null || this.Disposing || this.IsDisposed) return;

            if (this.textBox1.InvokeRequired)
            {
                textBox1.Invoke(new MethodInvoker(delegate() { textBox1.Text = strMessage + "\r\n" + textBox1.Text; }));
            }
            else
            {
                textBox1.Text = strMessage + "\r\n" + textBox1.Text;
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkClearSent.Checked)
                {
                    Query.Instance.ClearMQSentAbnormalSpecOut('U');
                }
            }
            catch (Exception ex)
            {
                this.writeLog("Loop", "simpleButton1_Click", ex.ToString());
            }

            // 비동기로 실행
            CalcAbnormalMain();
            CalcSpecOutMain();
            syncAbnormalList();
            syncSpecOutList();
        }

        private void timerMain_Tick(object sender, EventArgs e)
        {
            // 타이머 미사용
            //dateEdit1.DateTime = DateTime.Now;
            //CalcAbnormalMain();
            //syncAbnormalList();
            //syncSpecOutList();
        }
    }
}