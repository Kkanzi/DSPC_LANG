using System;
using System.Windows.Forms;
using System.Data;
using Customer.Framework.Data;
using Solva.Framework.DB;
using Solva.SPC.ControlChart;
using Solva.STAT.Basic;
using System.Globalization;
using Solva.Framework.Comm;
using System.Net;

namespace Customer.Server.CalculateStatistics
{
    // 서버 프로그램 템플렛
    public partial class frmMain : BaseFormPop
    {
        // 스케줄러에 의한 실행여부
        bool bBySchedule = false;

        clsRabbitMQ rabbitMq;

        DateTime dtCurrTime = new DateTime();

        // 생성자
        public frmMain(string[] args)
        {
            InitializeComponent();

            foreach (string strTemp in args)
            {
                if (strTemp == "-s")
                {
                    bBySchedule = true;
                }
                    
            }
            //bBySchedule = true;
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

        // 폼로드
        private void frmServer_Load(object sender, EventArgs e)
        {
            SetTls();

            // 프로그램 시작시간
            lblStartTime.Text = string.Format("프로그램 시작시간 : {0}", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            dtpDate.Value = DateTime.Now;

            // 로그설정
            LogHelper.programID = "Customer.Server.CalculateStatistics";

            UserInfo.RoleID = "admin";
            UserInfo.UserID = "ServerProgram";

            // 시작로그
            //LogHelper.writeLog("Load", "start", "프로그램 시작");

            // BackGroundWorker 설정
            bWorker.WorkerReportsProgress = true;
            bWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(bWorker_DoWork);
            bWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(bWorker_ProgressChanged);
            bWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(bWorker_RunWorkerCompleted);

            LoadCommonInfo();

            if (bBySchedule)
            {
                bWorker.RunWorkerAsync();
                //btnAction.PerformClick();
            }
        }

        void bWorker_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
            if (bBySchedule)
            {
                Application.ExitThread();
            }
        }

        private void bWorker_ProgressChanged(object sender, System.ComponentModel.ProgressChangedEventArgs e)
        {
            if (this.Disposing || this.IsDisposed) return;

            if (progressBar.InvokeRequired)
            {
                Invoke(new Action(delegate () { progressBar.Value = e.ProgressPercentage; }));
            }
            else
            {
                progressBar.Value = (e.ProgressPercentage > 100) ? 100 : e.ProgressPercentage;
            }
        }

        private void bWorker_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            if (this.Disposing || this.IsDisposed) return;

            CalcProcCapabilityMain();
        }

        private void CalcProcCapabilityMain()
        {
            try
            {
                writeLog("bWorker_DoWork", "Start", "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] 통계 계산 시작");

                DataTable dtList = GetTotalList();

                if (dtList == null || dtList.Rows.Count == 0) return;
                int totalCount = dtList.Rows.Count;
                for (int i = 0; i < totalCount; i++)
                {
                    int iProgress = ((i + 1) * 100) / totalCount;
                    bWorker.ReportProgress(iProgress);

                    DataRow dr = dtList.Rows[i];

                    ProcessIndex(dr);

                    string msg = string.Format("[{0} % : {1} / {2}]", ((i + 1) * 100) / totalCount, i + 1, totalCount);
                    writeLog("bWorker_DoWork(ProcessIndex)", "For", msg);
                }

                writeLog("bWorker_DoWork", "End", "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] 공정능력 계산 종료");
            }
            catch (Exception ex)
            {
                writeLog("Error", "exception", ex.Message);
            }
            
        }

        private void LoadCommonInfo()
        {
            rabbitMq = new clsRabbitMQ
            (
             //_serverUrl: AppConfigHelper.readAppSetting("ServerUrl")
             //, _serverHostNm: AppConfigHelper.readAppSetting("ServerHostName")
             //, _serverPort: AppConfigHelper.readAppSetting("ServerPort")
             //, _userName: AppConfigHelper.readAppSetting("UserName")
             //, _password: AppConfigHelper.readAppSetting("Password")

             _serverUrl: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("ServerUrl"))
            , _serverHostNm: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("ServerHostName"))
            , _serverPort: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("ServerPort"))
            , _userName: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("UserName"))
            , _password: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("Password"))
            );
        }

        private DataTable GetTotalList()
        {
            DataTable tmpData = Query.Instance.GetGoodsInspectList();
            return tmpData.Select(string.Format(@"USE_YN = 'Y'")).CopyToDataTable();
        }

        private void ProcessIndex(DataRow dRow)
        {
            InspectionSelectInfo info = new InspectionSelectInfo(dRow);

            dtCurrTime = Convert.ToDateTime(dtpDate.Value.ToString("yyyy-MM-01"));

            string old_dt = dtpDate.Value.ToString("yyyy-MM");
            // 수동&일괄등록시 당월만 계산 (ex. 선택날짜가 2023년9월13일이면 9월1일~9월30일까지(for문30번반복) 해당 월만 계산)
            // (9월~12월을 계산해야하면 각각 9월, 10월, 11월, 12월 4번돌려야함)
            while (dtCurrTime.ToString("yyyy-MM") == old_dt)
            {
                info.DateFrom = dtpDate.Value.ToString("yyyy-MM-01");
                info.DateTo = dtCurrTime.ToString("yyyy-MM-dd");

                _ProcessIndex(dRow, info);

                dtCurrTime = dtCurrTime.AddDays(1);
            }

            // 항상일괄등록으로 동작하도록 변경

            //if(!bBySchedule && chkAll.Checked)
            //{
            //    dtCurrTime = Convert.ToDateTime(dtpDate.Value.ToString("yyyy-MM-01"));

            //    string old_dt = dtpDate.Value.ToString("yyyy-MM");
            //    // 수동&일괄등록시 당월만 계산 (ex. 선택날짜가 2023년9월13일이면 9월1일~9월30일까지(for문30번반복) 해당 월만 계산)
            //    // (9월~12월을 계산해야하면 각각 9월, 10월, 11월, 12월 4번돌려야함)
            //    while (dtCurrTime.ToString("yyyy-MM") == old_dt)
            //    {
            //        info.DateFrom = dtpDate.Value.ToString("yyyy-MM-01");
            //        info.DateTo = dtCurrTime.ToString("yyyy-MM-dd");

            //        _ProcessIndex(dRow, info);

            //        dtCurrTime = dtCurrTime.AddDays(1);
            //    }
            //}
            //else
            //{
            //    // 자동등록시 당월 1일부터~현재날짜까지의 데이터로 1번 반복
            //    dtCurrTime = dtpDate.Value;
            //    info.DateFrom = dtCurrTime.ToString("yyyy-MM-01");
            //    info.DateTo = dtCurrTime.ToString("yyyy-MM-dd");

            //    _ProcessIndex(dRow, info);
            //}
        }

        private void _ProcessIndex(DataRow dRow, InspectionSelectInfo info)
        {
            //LOT별 측정값
            DataTable dtData = Query.Instance.GetMQInspectData(info);
            
            if (info.QuaType.Equals("N"))
            {
                if (dtData != null && dtData.Rows.Count > 0)
                {
                    // 가장 마지막날 생산일자 day1
                    string maxInspDt = Convert.ToDateTime(dtData.Compute("MAX(idt)", string.Empty)).ToString("dd");

                    int day1 = 0;

                    int.TryParse(maxInspDt, out day1);

                    string curDate = dtCurrTime.ToString("dd");

                    int day2 = 0;

                    int.TryParse(curDate, out day2);

                    // 조회기간 내 (수동일때는 당월1일~당월의 금일날짜, 자동일때는 금일날짜) 매일매일 체크해서
                    // 통계데이터에 cpk or ppk 합산

                    writeLog("_ProcessIndex", "day1", day1.ToString());
                    writeLog("_ProcessIndex", "day2", day2.ToString());

                    if (day1 == day2)
                    {
                        calculateProcessIndex(dtData, info);
                    }

                    if (info.IsDoosanItem == "Y")
                    {
                        string strYear = dtCurrTime.ToString("yyyy");
                        string strMonth = dtCurrTime.ToString("MM");
                        string strDay = dtCurrTime.ToString("dd");

                        DataTable dtResult = Query.Instance.GetMQCalcProcessCapability(info, strYear, strMonth, strDay);
                        syncInspectData(dtData, info, dtResult);
                    }
                }
            }
            else if (info.QuaType.Equals("L"))
            {
                //일자별 측정값(불량률)
                DataTable dtChoiceData = Query.Instance.GetInspectChoiceData(info);

                if (dtChoiceData != null && dtChoiceData.Rows.Count > 0)
                {
                    // 가장 마지막날 생산일자 day1
                    string maxInspDt = Convert.ToDateTime(dtChoiceData.Compute("MAX(INSPECT_DT)", string.Empty)).ToString("dd");

                    int day1 = 0;

                    int.TryParse(maxInspDt, out day1);

                    string curDate = dtCurrTime.ToString("dd");

                    int day2 = 0;

                    int.TryParse(curDate, out day2);

                    // 조회기간 내 (수동일때는 당월1일~당월의 금일날짜, 자동일때는 금일날짜) 매일매일 체크해서
                    // 통계데이터에 cpk or ppk 합산
                    if (day1 == day2)
                    {
                        calculateProcessIndex_L(dtChoiceData, info);
                    }

                    if (info.IsDoosanItem == "Y")
                    {
                        string strYear = dtCurrTime.ToString("yyyy");
                        string strMonth = dtCurrTime.ToString("MM");
                        string strDay = dtCurrTime.ToString("dd");

                        DataTable dtResult = Query.Instance.GetMQCalcProcessCapability(info, strYear, strMonth, strDay);
                        syncInspectData(dtData, info, dtResult);
                    }
                }
            }
        }

        private void syncInspectData(DataTable dtData, InspectionSelectInfo info, DataTable dtResult)
        {
            try
            {
                DataRow[] notSents = dtData.Select(string.Format(@"ISNULL(IS_SENT, 'N') <> 'Y'"));
                if(notSents != null && notSents.Length > 0)
                {
                    DataTable notSentTable = notSents.CopyToDataTable();

                    notSentTable.Columns.Remove("IS_SENT");
                    
                    rabbitMq.SendTopicMqMeasure(notSentTable, "tbl_spc_inspect_data");

                    string strColumnName = "idxKey";
                    string result = clsCommonFunction.GetWhereInString(notSentTable, strColumnName, false);
                    if (!string.IsNullOrEmpty(result))
                    {
                        Query.Instance.ResetMQInspectDataList(result);
                    }
                }

                if (dtResult != null && dtResult.Rows.Count > 0)
                {
                    syncStatData(dtResult, info);
                }
            }
            catch (Exception ex)
            {
                // 로그
                string msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [Failure:msg{5}][MQ]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId, ex.Message);
                this.writeLog("syncInspectData", "Error", msg + " ==> " + ex.GetBaseException());
            }
        }


        private void syncStatData(DataTable dtData, InspectionSelectInfo info)
        {
            try
            {
                if (dtData == null || dtData.Rows.Count == 0) return;

                //rabbitMq.SendTopicMq(DataInfo.RoutingPatternStat, DataInfo.RoutingKeyStatOne, DataInfo.QueuesStatOne, dtData, "tbl_spc_date_statistics");

                rabbitMq.SendTopicMqStat(dtData, "tbl_spc_date_statistics");

                string strColumnName = "idxKey";
                string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
                if (!string.IsNullOrEmpty(result))
                {
                    Query.Instance.ResetMQProcessIndexDetailDataList(result);
                }
            }
            catch (Exception ex)
            {
                // 로그
                string msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [Failure:msg{5}][MQ]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId, ex.Message);
                this.writeLog("syncInspectData", "Error", msg + " ==> " + ex.GetBaseException());
            }
        }

        private string GetWeek(DateTime curDate)
        {
            CultureInfo myCI = new CultureInfo("ko-KR");
            Calendar myCal = myCI.Calendar;

            // Gets the DTFI properties required by GetWeekOfYear.
            CalendarWeekRule myCWR = myCI.DateTimeFormat.CalendarWeekRule;
            DayOfWeek myFirstDOW = myCI.DateTimeFormat.FirstDayOfWeek;

            string resultWeek = string.Format("{0:D2}", myCal.GetWeekOfYear(curDate, myCWR, myFirstDOW));

            return resultWeek;
        }

        // P, NP관리도에서 CL 계산에 이용
        private double getPbar(DataTable dtData, String colGroupCount, String colOccurCount)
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

        private void calculateProcessIndex_L(DataTable dtData, InspectionSelectInfo info)
        {
            int sampleSize = Int32.Parse(info.SampleSize);
            double dUsl = string.IsNullOrEmpty(info.SpecUpper) ? double.NaN : Double.Parse(info.SpecUpper);
            double dLsl = string.IsNullOrEmpty(info.SpecLower) ? double.NaN : Double.Parse(info.SpecLower);
            string msg = "";

            if (dtData != null && dtData.Rows.Count > 0)
            {
                try
                {
                    // 통계량 계산하기
                    double dPbar = getPbar(dtData, "PRODUCT_CNT", "BAD_CNT");
                    double dTotalCount = Convert.ToDouble(dtData.Compute("Sum(PRODUCT_CNT)", ""));
                    double dBadCount = Convert.ToDouble(dtData.Compute("Sum(BAD_CNT)", ""));
                    double dPp = double.NaN;
                    double dPpk = double.NaN;
                    double dCp = double.NaN;
                    double dCpk = double.NaN;

                    // 계수형에서 Cp와 Cpk는 구하지않는다. 99.99할당
                    dCp = 99.99;
                    dCpk = 99.99;

                    if (dPbar == 0)
                    {
                        dPp = 99.99;
                        dPpk = 99.99;
                    }
                    else
                    {
                        dPp = -Solva.STAT.Basic.NormalDistributionLib.NormInv(dBadCount / dTotalCount) / 3;
                        dPpk = (-Solva.STAT.Basic.NormalDistributionLib.NormInv(dBadCount / dTotalCount) - 0.5) / 3;

                        if (Double.IsNaN(dPp))
                        {
                            dPp = 99.99;
                        }
                        if (Double.IsInfinity(dPp))
                        {
                            dPp = 99.99;
                        }

                        if (Double.IsNaN(dPpk))
                        {
                            dPpk = 99.99;
                        }
                        if (Double.IsInfinity(dPpk))
                        {
                            dPpk = 99.99;
                        }
                    }

                    string strYear = dtCurrTime.ToString("yyyy");
                    string strMonth = dtCurrTime.ToString("MM");
                    string strWeek = GetWeek(dtCurrTime);
                    string strDay = dtCurrTime.ToString("dd");

                    StatisticsInfo statInfo = new StatisticsInfo();

                    statInfo.OplYn = info.OplYn;
                    statInfo.DataCount = dtData.Rows.Count;
                    statInfo.Cp = Math.Round(dCp, DataInfo.DecimalPointCpPpk);
                    statInfo.Cpk = Math.Round(dCpk, DataInfo.DecimalPointCpPpk);
                    statInfo.Pp = Math.Round(dPp, DataInfo.DecimalPointCpPpk);
                    statInfo.Ppk = Math.Round(dPpk, DataInfo.DecimalPointCpPpk);
                    statInfo.SampleSize = info.SampleSize;
                    statInfo.Average = dPbar;
                    
                    Query.Instance.SaveCalcProcessCapability(info, strYear, strWeek, strMonth, strDay, statInfo);

                    // 로그
                    msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [Complete]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId);
                    writeLog("calculateProcessIndex", "DB", msg);
                }
                catch (Exception ex)
                {
                    // 로그
                    msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [Failure:msg{5}]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId, ex.Message);
                    this.writeLog("calculateProcessIndex", "Error", msg + " ==> " + ex.GetBaseException());
                }
            }
            else
            {
                // 로그
                msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [No Data]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId);
                this.writeLog("calculateProcessIndex", "No Data", msg);
            }
        }

        private void calculateProcessIndex(DataTable dtData, InspectionSelectInfo info)
        {
            int sampleSize = Int32.Parse(info.SampleSize);
            double dUsl = string.IsNullOrEmpty(info.SpecUpper) ? double.NaN : Double.Parse(info.SpecUpper);
            double dLsl = string.IsNullOrEmpty(info.SpecLower) ? double.NaN : Double.Parse(info.SpecLower);
            string msg = "";

            if (dtData != null && dtData.Rows.Count >= sampleSize)
            {
                try
                {
                    // 통계량 계산
                    DataTable dtSummary = ConrolChartManager.summaryData(dtData, "lotID", "idt", "idata", sampleSize, SpcSummaryMehtod.ssmSampleSize, SpcMissingMethod.ssmRemove);
                    ControlLine cl = new ControlLine();

                    if (dtSummary == null || (sampleSize > 1 && dtSummary.Rows.Count == 0) || (sampleSize == 1 && dtSummary.Rows.Count < 2))
                    {
                        msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [수량부족]({5})", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId, dtSummary.Rows.Count);
                        writeLog("calculateProcessIndex", "DB", msg);
                        return;
                    }

                    SpcChart spcChart = new SpcChart();
                    switch (info.ChartCode)
                    {
                        case "xbarr": spcChart = SpcChart.scXBarR; break;
                        case "xbars": spcChart = SpcChart.scXbarS; break;
                        case "xrs": spcChart = SpcChart.scXRs; break;
                    }
                    cl.calcuateControlLine(spcChart, dtSummary, info);

                    BasicStat bs = new BasicStat();
                    bs.addData(dtData, "idata");
                    CapabilityStat cs = new CapabilityStat(dUsl, dLsl, Convert.ToDouble(bs.getAverage()), Convert.ToDouble(bs.getStandardDeviation()), cl.WithinStandardDeviation);

                    if (Double.IsNaN(cs.CP))
                    {
                        cs.CP = 99.99;
                    }
                    if (Double.IsNaN(cs.Pp))
                    {
                        cs.Pp = 99.99;
                    }
                    if (Double.IsInfinity(cs.CP))
                    {
                        cs.CP = 99.99;
                    }
                    if (Double.IsInfinity(cs.Pp))
                    {
                        cs.Pp = 99.99;
                    }

                    if (Double.IsNaN(cs.CPK))
                    {
                        cs.CPK = 99.99;
                    }
                    if (Double.IsNaN(cs.PPK))
                    {
                        cs.PPK = 99.99;
                    }
                    if (Double.IsInfinity(cs.CPK))
                    {
                        cs.CPK = 99.99;
                    }
                    if (Double.IsInfinity(cs.PPK))
                    {
                        cs.PPK = 99.99;
                    }


                    string strYear = dtCurrTime.ToString("yyyy");
                    string strMonth = dtCurrTime.ToString("MM");
                    string strWeek = GetWeek(dtCurrTime);
                    string strDay = dtCurrTime.ToString("dd");

                    StatisticsInfo statInfo = new StatisticsInfo();

                    if (info.OplYn == "Y")
                    {
                        statInfo.ControllimitLower = info.LOpl;
                        statInfo.ControllimitMid = info.Opl;
                        statInfo.ControllimitUpper = info.UOpl;
                        statInfo.SubControllimitLower = info.RLOpl;
                        statInfo.SubControllimitMid = info.ROpl;
                        statInfo.SubControllimitUpper = info.RUOpl;
                    }
                    else
                    {
                        statInfo.ControllimitLower = Math.Round(cl.MainLCL, DataInfo.DecimalPointControlLine).ToString();
                        statInfo.ControllimitMid = Math.Round(cl.MainCL, DataInfo.DecimalPointControlLine).ToString();
                        statInfo.ControllimitUpper = Math.Round(cl.MainUCL, DataInfo.DecimalPointControlLine).ToString();
                        statInfo.SubControllimitLower = Math.Round(cl.SubLCL, DataInfo.DecimalPointControlLine).ToString();
                        statInfo.SubControllimitMid = Math.Round(cl.SubCL, DataInfo.DecimalPointControlLine).ToString();
                        statInfo.SubControllimitUpper = Math.Round(cl.SubUCL, DataInfo.DecimalPointControlLine).ToString();
                    }

                    statInfo.OplYn = info.OplYn;
                    statInfo.DataCount = dtData.Rows.Count;
                    statInfo.Cp = Math.Round(cs.CP, DataInfo.DecimalPointCpPpk);
                    statInfo.Cpk = Math.Round(cs.CPK, DataInfo.DecimalPointCpPpk);
                    statInfo.Pp = Math.Round(cs.Pp, DataInfo.DecimalPointCpPpk);
                    statInfo.Ppk = Math.Round(cs.PPK, DataInfo.DecimalPointCpPpk);
                    statInfo.SampleSize = info.SampleSize;
                    statInfo.Average = Math.Round(cl.MainCL, DataInfo.DecimalPointAvgStdVar);
                    statInfo.Stddev = Math.Round(bs.getStandardDeviation(), DataInfo.DecimalPointAvgStdVar);
                    statInfo.Variance = Math.Round(bs.getVariation(), DataInfo.DecimalPointAvgStdVar);

                    Query.Instance.SaveCalcProcessCapability(info, strYear, strWeek, strMonth, strDay, statInfo);

                    //if (info.IsDoosanItem == "Y")
                    //{
                    //    syncInspectData(dtData, info, dtResult);
                    //    //syncStatData(dtResult, info);
                    //}

                    // 로그
                    msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [Complete]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId);
                    writeLog("calculateProcessIndex", "DB", msg);
                    //}
                    //else
                    //{
                    //    string msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [CPK OR PPK is IsInfinity or IsNaN]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId);
                    //    writeLog("calculateProcessIndex", "DB", msg);
                    //}
                }
                catch (Exception ex)
                {
                    // 로그
                    msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [Failure:msg{5}]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId, ex.Message);
                    this.writeLog("calculateProcessIndex", "Error", msg + " ==> " + ex.GetBaseException());
                }
            }
            else
            {
                // 로그
                msg = string.Format("[FACT_ID:{0}][Line_ID:{1}][PROC_ID:{2}][GODS_ID:{3}][INSP_ID:{4}] [No Data]", info.FactId, info.LineId, info.ProcId, info.GodsId, info.InspId);
                this.writeLog("calculateProcessIndex", "No Data", msg);
            }
        }

        private void writeLog(string strForm, string strFunction, string strLog)
        {
            addMessage(strLog);
            LogHelper.writeLogOnFile(strForm, strFunction, strLog);
        }

        // 폼닫기
        private void frmServer_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 종료로그
            //LogHelper.writeLog("Closed", "finish", "프로그램 종료");
        }

        // 화면 로그 쓰기
        private void addMessage(string strMessage)
        {
            if (this.txtMessage.InvokeRequired)
            {
                txtMessage.Invoke(new MethodInvoker(delegate() { txtMessage.Text += strMessage + "\r\n"; }));
            }
            else
            {
                txtMessage.Text += strMessage + "\r\n";
            }
        }

        // 실행
        private void btnAction_Click(object sender, EventArgs e)
        {
            try
            {
                //if (chkClearSent.Checked)
                //{
                //    Query.Instance.ClearMQSentStat('U');
                //}
            }
            catch (Exception ex)
            {
                this.writeLog("Loop", "btnAction_Click", ex.ToString());
            }

            // 비동기로 실행
            this.bWorker.RunWorkerAsync();
        }

    }   // end of class

}   // end of namespace
