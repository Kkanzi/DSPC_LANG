using System;
using System.Windows.Forms;
using System.Data;
using Customer.Framework.Data;
using Solva.Framework.DB;
using Solva.Framework.Comm;
using Solva.Framework.Data;
using System.Linq;
using System.Collections.Generic;
using System.Net;

namespace Customer.Server.UploadBasicInfo
{
    // 서버 프로그램 템플렛
    public partial class frmMain : BaseFormPop
    {
        delegate void MsgList(string strForm, string strFunction, string strLog);

        // DB Helper 클래스
        MsSqlHelper dbManager = null;

        // 스케줄러에 의한 실행여부
        bool bBySchedule = false;

        clsRabbitMQ rabbitMq;

        // 생성자
        public frmMain(string[] args)
        {
            InitializeComponent();

            this.writeLog("PROGRAM", "START", "");

            foreach (string strTemp in args)
            {
                this.writeLog("PROGRAM", "ARGS : ", strTemp);

                if (strTemp == "-s") this.bBySchedule = true;
            }

            LoadCommonInfo();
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
            this.lblStartTime.Text = string.Format("프로그램 시작시간 : {0}", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));

            // DB 연결
            //string connString = clsCommonFunction.GetConnectionString("StandardSpc");

            // config파일에서 접속정보 부분 자체를 RSA방식으로 암호화된문자열로 저장
            string strEncryptConnString = AppConfigHelper.getConnectionString("StandardSpc");
            string connString = clsCrypt.RSADecrypt(strEncryptConnString);
            dbManager = new MsSqlHelper(connString);

            // 로그설정
            LogHelper.programID = "Server.Info";
            LogHelper.dbManager = dbManager;
            UserInfo.RoleID = "admin";
            UserInfo.UserID = "ServerProgram";

            // BackGroundWorker 설정
            this.bWorker.WorkerReportsProgress = true;
            this.bWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(bWorker_DoWork);
            this.bWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(bWorker_ProgressChanged);
            this.bWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(bWorker_RunWorkerCompleted);

            if (this.bBySchedule)
            {
                this.writeLog("PROGRAM", "SCHEDULE", "스케쥴에 의한 시작");

                this.btnAction_Click(null, null);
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
            if (this.Disposing || this.IsDisposed) return;

            int i = 0;
            int totalCount = 11; // 인터페이스 기준정보 종류 수
            int iProgress = 0;

            this.writeLog("MQ SEND", "Process Start ", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));

            //syncMemberInfo();
            //iProgress = ((i++ + 1) * 100) / totalCount;
            //bWorker.ReportProgress(iProgress);


            syncDepartmentInfo();
            iProgress = (++i * 100) / totalCount;
            bWorker.ReportProgress(iProgress);

            syncFactoryInfo();
            iProgress = (++i * 100) / totalCount;
            bWorker.ReportProgress(iProgress);

            syncProcessInfo();
            iProgress = (++i * 100) / totalCount;
            bWorker.ReportProgress(iProgress);

            syncLineInfo();
            iProgress = (++i * 100) / totalCount;
            bWorker.ReportProgress(iProgress);

            syncGoods();
            iProgress = (++i * 100) / totalCount;
            bWorker.ReportProgress(iProgress);

            syncInspect();
            iProgress = (++i * 100) / totalCount;
            bWorker.ReportProgress(iProgress);

            //HQ, HQUNIT 회사본부 개념추가
            syncGoodsInspect();
            iProgress = (++i * 100) / totalCount;
            bWorker.ReportProgress(iProgress);
            
            syncOCAPMaster();
            iProgress = (++i * 100) / totalCount;
            bWorker.ReportProgress(iProgress);

            syncSpecOutActionMaster();
            iProgress = (++i * 100) / totalCount;
            bWorker.ReportProgress(iProgress);

            syncSpecOutFinalPoint();
            iProgress = (++i * 100) / totalCount;
            bWorker.ReportProgress(iProgress);

            syncSpecOutName();
            iProgress = (++i * 100) / totalCount;
            bWorker.ReportProgress(iProgress);

            this.writeLog("MQ SEND", "Process End ", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
        }

        private void LoadCommonInfo()
        {
            this.writeLog("MQ INIT", "", "MQ 전송 초기화");

            rabbitMq = new clsRabbitMQ
            (
            //_serverUrl      : AppConfigHelper.readAppSetting("ServerUrl")
            //, _serverHostNm : AppConfigHelper.readAppSetting("ServerHostName")
            //, _serverPort   : AppConfigHelper.readAppSetting("ServerPort")
            //, _userName     : AppConfigHelper.readAppSetting("UserName")
            //, _password     : AppConfigHelper.readAppSetting("Password")

                _serverUrl: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("ServerUrl"))
            , _serverHostNm: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("ServerHostName"))
            , _serverPort: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("ServerPort"))
            , _userName: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("UserName"))
            , _password: clsCrypt.RSADecrypt(AppConfigHelper.readAppSetting("Password"))
            );

            this.writeLog("MQ INIT", "", "ServerUrl : " + AppConfigHelper.readAppSetting("ServerUrl"));
            this.writeLog("MQ INIT", "", "ServerHostName : " + AppConfigHelper.readAppSetting("ServerHostName"));
            this.writeLog("MQ INIT", "", "ServerPort : " + AppConfigHelper.readAppSetting("ServerPort"));
            this.writeLog("MQ INIT", "", "UserID : " + AppConfigHelper.readAppSetting("UserName"));
        }

        public void syncMemberInfo()
        {
            try
            {
                DataTable dtData = Query.Instance.GetMQMemberList();

                if (dtData == null || dtData.Rows.Count == 0) return;

                rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_com_members");

                string strColumnName = "idxKey";
                string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
                if (!string.IsNullOrEmpty(result))
                {
                    Query.Instance.ResetMQMemberList(result);
                }
            }
            catch (Exception ex)
            {
                this.writeLog("ERROR", "syncMemberInfo", ex.ToString());
            }
        }

        //2020-06-23 DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
        //부서코드 MQ 추가  
        public void syncDepartmentInfo()
        {
            try
            {
                this.writeLog("MQ SEND", "", "-------------------------------------------------------------------");
                this.writeLog("MQ SEND", "Department Info", "");

                DataTable dtData = Query.Instance.GetMQDepartmentList();

                if (dtData == null || dtData.Rows.Count == 0)
                {
                    this.writeLog("MQ SEND", "Department Info", "Data Count : 0" );
                    return;
                }else
                    this.writeLog("MQ SEND", "Department Info", "Data Count : " + dtData.Rows.Count.ToString());

                //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //Data 전송 시도 후
                //send_YN 이 Y 로 변경이 되는데
                //전송이 실패되면   send_YN 을 N 로 유지
                if (rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_com_dept"))
                {
                    this.writeLog("MQ SEND", "Department Info", "MQ Send Compleate");

                    string strColumnName = "idxKey";
                    string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
                    if (!string.IsNullOrEmpty(result))
                    {
                        Query.Instance.ResetMQDepartmentList(result);

                        this.writeLog("MQ SEND", "Department Info", "Update Flag [table : tbl_com_dept]");
                    }
                }else
                {
                this.writeLog("MQ SEND", "Department Info", "MQ Send Failed");
                }
            }
            catch (Exception ex)
            {
                this.writeLog("ERROR", "syncDepartmentInfo", ex.ToString());
            }
        }


        public void syncFactoryInfo()
        {
            try
            {
                this.writeLog("MQ SEND", "", "-------------------------------------------------------------------");
                this.writeLog("MQ SEND", "Factory Info", "");

                DataTable dtData = Query.Instance.GetMQFactoryList();

                if (dtData == null || dtData.Rows.Count == 0)
                {
                    this.writeLog("MQ SEND", "Factory Info", "Data Count : 0");
                    return;
                }
                else
                    this.writeLog("MQ SEND", "Factory Info", "Data Count : " + dtData.Rows.Count.ToString());
                //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_com_factory");
                //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //Data 전송 시도 후
                //send_YN 이 Y 로 변경이 되는데
                //전송이 실패되면   send_YN 을 N 로 유지
                if (rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_com_factory"))
                { 
                    this.writeLog("MQ SEND", "Factory Info", "MQ Send Compleate");

                    string strColumnName = "idxKey";
                    string result = clsCommonFunction.GetWhereInString(dtData, strColumnName,false);
                    if(!string.IsNullOrEmpty(result))
                    {
                         Query.Instance.ResetMQFactoryList(result);

                        this.writeLog("MQ SEND", "Factory Info", "Update Flag [table : tbl_com_factory]");
                    }
                }
                else
                {
                    this.writeLog("MQ SEND", "Factory Info", "MQ Send Failed");
                }
            }
            catch (Exception ex)
            {
                this.writeLog("ERROR", "syncFactoryInfo", ex.ToString());
            }
        }

        public void syncProcessInfo()
        {
            try
            {
                this.writeLog("MQ SEND", "", "-------------------------------------------------------------------");
                this.writeLog("MQ SEND", "Process Info", "");

                DataTable dtData = Query.Instance.GetMQProcessList();

                if (dtData == null || dtData.Rows.Count == 0)
                {
                    this.writeLog("MQ SEND", "Process Info", "Data Count : 0");
                    return;
                }
                else
                    this.writeLog("MQ SEND", "Process Info", "Data Count : " + dtData.Rows.Count.ToString());

                //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_com_process");
                //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //Data 전송 시도 후
                //send_YN 이 Y 로 변경이 되는데
                //전송이 실패되면   send_YN 을 N 로 유지
                if (rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_com_process"))
                { 
                    this.writeLog("MQ SEND", "Process Info", "MQ Send Compleate");

                    string strColumnName = "idxKey";
                    string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
                    if (!string.IsNullOrEmpty(result))
                    {
                        Query.Instance.ResetMQProcessList(result);

                        this.writeLog("MQ SEND", "Process Info", "Update Flag [table : tbl_com_process]");
                    }
                }
                else
                {
                    this.writeLog("MQ SEND", "Inspect Info", "MQ Send Failed");
                }
            }
            catch (Exception ex)
            {
                this.writeLog("ERROR", "syncProcessInfo", ex.ToString());
            }
        }

        public void syncLineInfo()
        {
            try
            {
                this.writeLog("MQ SEND", "", "-------------------------------------------------------------------");
                this.writeLog("MQ SEND", "Line Info", "");

                DataTable dtData = Query.Instance.GetMQLineList();

                if (dtData == null || dtData.Rows.Count == 0)
                {
                    this.writeLog("MQ SEND", "Line Info", "Data Count : 0");
                    return;
                }
                else
                    this.writeLog("MQ SEND", "Line Info", "Data Count : " + dtData.Rows.Count.ToString());

                //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_com_line");
                //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //Data 전송 시도 후
                //send_YN 이 Y 로 변경이 되는데
                //전송이 실패되면   send_YN 을 N 로 유지
                if (rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_com_line"))
                { 
                    this.writeLog("MQ SEND", "Line Info", "MQ Send Compleate");
                    string strColumnName = "idxKey";
                    string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
                    if (!string.IsNullOrEmpty(result))
                    {
                        Query.Instance.ResetMQLineList(result);

                        this.writeLog("MQ SEND", "Line Info", "Update Flag [table : tbl_com_line]");
                    }
                }
                else
                {
                    this.writeLog("MQ SEND", "Line Info", "MQ Send Failed");
                }
            }
            catch (Exception ex)
            {
                this.writeLog("ERROR", "syncLineInfo", ex.ToString());
            }
        }

        public void syncGoods()
        {
            try
            {
                this.writeLog("MQ SEND", "", "-------------------------------------------------------------------");
                this.writeLog("MQ SEND", "Goods Info", "");

                DataTable dtData = Query.Instance.GetMQGoodsList();

                if (dtData == null || dtData.Rows.Count == 0)
                {
                    this.writeLog("MQ SEND", "Goods Info", "Data Count : 0");
                    return;
                }
                else
                    this.writeLog("MQ SEND", "Goods Info", "Data Count : " + dtData.Rows.Count.ToString());

                //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_com_goods");
                //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //Data 전송 시도 후
                //send_YN 이 Y 로 변경이 되는데
                //전송이 실패되면   send_YN 을 N 로 유지
                if (rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_com_goods")) { 
                    this.writeLog("MQ SEND", "Goods Info", "MQ Send Compleate");

                    string strColumnName = "idxKey";
                    string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
                    if (!string.IsNullOrEmpty(result))
                    {
                        Query.Instance.ResetMQGoodsList(result);

                        this.writeLog("MQ SEND", "Goods Info", "Update Flag [table : tbl_com_goods]");
                    }
                }
                else
                {
                    this.writeLog("MQ SEND", "Goods Info", "MQ Send Failed");
                }
            }
            catch (Exception ex)
            {
                this.writeLog("ERROR", "syncGoods", ex.ToString());
            }
        }

        public void syncInspect()
        {
            try
            {
                this.writeLog("MQ SEND", "", "-------------------------------------------------------------------");
                this.writeLog("MQ SEND", "Inspect Info", "");

                DataTable dtData = Query.Instance.GetMQInspectList();

                if (dtData == null || dtData.Rows.Count == 0)
                {
                    this.writeLog("MQ SEND", "Inspect Info", "Data Count : 0");
                    return;
                }
                else
                    this.writeLog("MQ SEND", "Inspect Info", "Data Count : " + dtData.Rows.Count.ToString());

                //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_spc_inspect");
                //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //Data 전송 시도 후
                //send_YN 이 Y 로 변경이 되는데
                //전송이 실패되면   send_YN 을 N 로 유지
                if (rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_spc_inspect"))
                {
                    this.writeLog("MQ SEND", "Inspect Info", "MQ Send Compleate");

                    string strColumnName = "idxKey";
                    string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
                    if (!string.IsNullOrEmpty(result))
                    {
                        Query.Instance.ResetMQInspectList(result);

                        this.writeLog("MQ SEND", "Inspect Info", "Update Flag [table : tbl_spc_inspect]");
                    }
                }else
                {
                    this.writeLog("MQ SEND", "Inspect Info", "MQ Send Failed");
                }
            }
            catch (Exception ex)
            {
                this.writeLog("ERROR", "syncInspect", ex.ToString());
            }
        }

        public void syncGoodsInspect()
        {
            try
            {
                this.writeLog("MQ SEND", "", "-------------------------------------------------------------------");
                this.writeLog("MQ SEND", "GoodsInspect Info", "");

                DataTable dtData = Query.Instance.GetMQGoodsInspectList();

                if (dtData == null || dtData.Rows.Count == 0)
                {
                    this.writeLog("MQ SEND", "GoodsInspect Info", "Data Count : 0");
                    return;
                }
                else
                    this.writeLog("MQ SEND", "GoodsInspect Info", "Data Count : " + dtData.Rows.Count.ToString());

                //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_spc_goodsinspect");
                //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //Data 전송 시도 후
                //send_YN 이 Y 로 변경이 되는데
                //전송이 실패되면   send_YN 을 N 로 유지
                if (rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_spc_goodsinspect")) { 
                    this.writeLog("MQ SEND", "GoodsInspect Info", "MQ Send Compleate");

                    string strColumnName = "idxKey";
                    string result = clsCommonFunction.GetWhereInString(dtData, strColumnName, false);
                    if (!string.IsNullOrEmpty(result))
                    {
                        Query.Instance.ResetMQGoodsInspectList(result);

                        this.writeLog("MQ SEND", "GoodsInspect Info", "Update Flag [table : tbl_spc_goodsinspect]");
                    }
                }
                else
                {
                    this.writeLog("MQ SEND", "GoodsInspect Info", "MQ Send Failed");
                }
            }
            catch (Exception ex)
            {
                this.writeLog("ERROR", "syncGoodsInspect", ex.ToString());
            }
        }

        public void syncOCAPMaster()
        {
            try
            {
                this.writeLog("MQ SEND", "", "-------------------------------------------------------------------");
                this.writeLog("MQ SEND", "OCAPMaster Info", "");

                DataTable dtData = Query.Instance.GetMQOCAPMasterList();

                if (dtData == null || dtData.Rows.Count == 0)
                {
                    this.writeLog("MQ SEND", "OCAPMaster Info", "Data Count : 0");
                    return;
                }
                else
                    this.writeLog("MQ SEND", "OCAPMaster Info", "Data Count : " + dtData.Rows.Count.ToString());

                //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_com_ocapinfo");
                //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //Data 전송 시도 후
                //send_YN 이 Y 로 변경이 되는데
                //전송이 실패되면   send_YN 을 N 로 유지
                if (rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_com_ocapinfo")) { 
                    this.writeLog("MQ SEND", "OCAPMaster Info", "MQ Send Compleate");

                    string resultGroupcode = clsCommonFunction.GetWhereInString(dtData, "groupCode");
                    string resultCode = clsCommonFunction.GetWhereInString(dtData, "idxKey", false);
                    if (!string.IsNullOrEmpty(resultGroupcode) || !string.IsNullOrEmpty(resultCode))
                    {
                        Query.Instance.ResetMQOCAPMasterList(resultGroupcode, resultCode);

                        this.writeLog("MQ SEND", "OCAPMaster Info", "Update Flag [table : tbl_com_ocapinfo]");
                    }
                }
                else
                {
                    this.writeLog("MQ SEND", "OCAPMaster Info", "MQ Send Failed");
                }
            }
            catch (Exception ex)
            {
                this.writeLog("ERROR", "syncOCAPMaster", ex.ToString());
            }
        }

        public void syncSpecOutActionMaster()
        {
            try
            {
                this.writeLog("MQ SEND", "", "-------------------------------------------------------------------");
                this.writeLog("MQ SEND", "OutActionMaster Info", "");

                DataTable dtData = Query.Instance.GetMSpecOutActionList();

                if (dtData == null || dtData.Rows.Count == 0)
                {
                    this.writeLog("MQ SEND", "OutActionMaster Info", "Data Count : 0");
                    return;
                }
                else
                    this.writeLog("MQ SEND", "OutActionMaster Info", "Data Count : " + dtData.Rows.Count.ToString());

                //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_com_ocapinfo");
                //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //Data 전송 시도 후
                //send_YN 이 Y 로 변경이 되는데
                //전송이 실패되면   send_YN 을 N 로 유지
                if (rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_com_badaction")) { 
                    this.writeLog("MQ SEND", "OutActionMaster Info", "MQ Send Compleate");

                    string resultGroupcode = clsCommonFunction.GetWhereInString(dtData, "groupCode");
                    string resultCode = clsCommonFunction.GetWhereInString(dtData, "idxKey", false);
                    if (!string.IsNullOrEmpty(resultGroupcode) || !string.IsNullOrEmpty(resultCode))
                    {
                        Query.Instance.ResetMQOCAPMasterList(resultGroupcode, resultCode);

                        this.writeLog("MQ SEND", "OutActionMaster Info", "Update Flag [table : tbl_com_badaction]");
                    }
                }
                else
                {
                    this.writeLog("MQ SEND", "OutActionMaster Info", "MQ Send Failed");
                }
            }
            catch (Exception ex)
            {
                this.writeLog("ERROR", "syncSpecOutActionMaster", ex.ToString());
            }
        }

        public void syncSpecOutFinalPoint()
        {
            try
            {
                this.writeLog("MQ SEND", "", "-------------------------------------------------------------------");
                this.writeLog("MQ SEND", "SpecOutFinalPoint Info", "");

                DataTable dtData = Query.Instance.GetMQSpecOutFinalPointList();

                if (dtData == null || dtData.Rows.Count == 0)
                {
                    this.writeLog("MQ SEND", "SpecOutFinalPoint Info", "Data Count : 0");
                    return;
                }
                else
                    this.writeLog("MQ SEND", "SpecOutFinalPoint Info", "Data Count : " + dtData.Rows.Count.ToString());

                //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_com_ocapinfo");
                //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //Data 전송 시도 후
                //send_YN 이 Y 로 변경이 되는데
                //전송이 실패되면   send_YN 을 N 로 유지
                if (rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_com_badfinalpoint")) { 
                    this.writeLog("MQ SEND", "SpecOutFinalPoint Info", "MQ Send Compleate");

                    string resultGroupcode = clsCommonFunction.GetWhereInString(dtData, "groupCode");
                    string resultCode = clsCommonFunction.GetWhereInString(dtData, "idxKey", false);
                    if (!string.IsNullOrEmpty(resultGroupcode) || !string.IsNullOrEmpty(resultCode))
                    {
                        Query.Instance.ResetMQOCAPMasterList(resultGroupcode, resultCode);

                        this.writeLog("MQ SEND", "SpecOutFinalPoint Info", "Update Flag [table : tbl_com_badfinalpoint]");
                    }
                }
                else
                {
                    this.writeLog("MQ SEND", "SpecOutFinalPoint Info", "MQ Send Failed");
                }
            }
            catch (Exception ex)
            {
                this.writeLog("ERROR", "syncSpecOutFinalPoint", ex.ToString());
            }
        }

        public void syncSpecOutName()
        {
            try
            {
                this.writeLog("MQ SEND", "", "-------------------------------------------------------------------");
                this.writeLog("MQ SEND", "SpecOutName Info", "");

                DataTable dtData = Query.Instance.GetMQSpecNameList();

                if (dtData == null || dtData.Rows.Count == 0)
                {
                    this.writeLog("MQ SEND", "SpecOutName Info", "Data Count : 0");
                    return;
                }
                else
                    this.writeLog("MQ SEND", "SpecOutName Info", "Data Count : " + dtData.Rows.Count.ToString());

                //rabbitMq.SendTopicMq(DataInfo.RoutingPatternBasicInfo, DataInfo.RoutingKeyBasicInfo, DataInfo.QueuesBasicInfo, dtData, "tbl_com_ocapinfo");
                //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //Data 전송 시도 후
                //send_YN 이 Y 로 변경이 되는데
                //전송이 실패되면   send_YN 을 N 로 유지
                if (rabbitMq.SendTopicMqBasicInfo(dtData, "tbl_com_badname")) { 
                    this.writeLog("MQ SEND", "SpecOutName Info", "MQ Send Compleate");

                    string resultGroupcode = clsCommonFunction.GetWhereInString(dtData, "groupCode");
                    string resultCode = clsCommonFunction.GetWhereInString(dtData, "idxKey", false);
                    if (!string.IsNullOrEmpty(resultGroupcode) || !string.IsNullOrEmpty(resultCode))
                    {
                        Query.Instance.ResetMQOCAPMasterList(resultGroupcode, resultCode);

                        this.writeLog("MQ SEND", "SpecOutName Info", "Update Flag [table : tbl_com_badname]");
                    }
                }
                else
                {
                    this.writeLog("MQ SEND", "SpecOutName Info", "MQ Send Failed");
                }
            }
            catch (Exception ex)
            {
                this.writeLog("ERROR", "syncSpecOutActionMaster", ex.ToString());
            }
        }

        // 폼닫기
        private void frmServer_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 종료로그
            this.writeLog("PROGRAM", "Finish", "프로그램 종료");
        }

        private void writeLog(string strForm, string strFunction, string strLog)
        {

            if (this.InvokeRequired)
            {
                this.Invoke(new MsgList(
                    delegate (string innerValue1, string innerValue2, string innerValue3)
                    {
                        this.writeLog(innerValue1, innerValue2, innerValue3);
                    }), strForm, strFunction, strLog);
            }
            else
            {
                string addLog = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] [" + strForm + "]     " + strFunction + " " + strLog;

                lstMessages.BeginUpdate();
                lstMessages.Items.Add( addLog);
                if (lstMessages.Items.Count > 100)
                    lstMessages.Items.RemoveAt(0);

                lstMessages.SelectedIndex = lstMessages.Items.Count - 1;

                lstMessages.EndUpdate();

                LogHelper.writeLogOnFile(strForm, strFunction, strLog);

                //Application.DoEvents(); => 스케줄러 동작 후 bWorker 완료이벤트 동작하지 않아 제거(2022-07-08)
            }
        }

        // 실행
        private void btnAction_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkClearSent.Checked)
                {
                    if(chkCrud.Checked) Query.Instance.ClearMQSentBasic('U');
                    else Query.Instance.ClearMQSentBasic('C');
                }
            }
            catch(Exception ex)
            {
                this.writeLog("ERROR", "btnAction_Click", ex.ToString());
            }

            // 비동기로 실행
            this.bWorker.RunWorkerAsync();
        }

        private void chkCrud_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                CheckBox control = sender as CheckBox;
                if(control.Checked)
                {
                    control.Text = "수정(체크 시)";
                }
                else
                {
                    control.Text = "추가(체크 해제시)";
                }
            }
            catch(Exception ex)
            {
            }
        }
    }   // end of class

}   // end of namespace
