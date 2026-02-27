using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;

namespace Customer.Framework.Data
{
    public class clsRabbitMQ
    { 
        #region 변수

        private string encryptBusinessNo = string.Empty;

        private string serverUrl = string.Empty;
        private string businessNo = string.Empty;
        private string serverHostNm = string.Empty;
        private int serverPort = 0;
        private string userName = string.Empty;
        private string passWord = string.Empty;
        private string companyId = string.Empty;
        private string dbInstanceNm = string.Empty;

        public string ServerUrl { get; set; }
        public string ServerHostNm { get; set; }

        public string ServerPort { get; set; }

        public string UserName { get; set; }

        public string PassWord { get; set; }


        public string BusinessNo { get; set; }
        public string CompanyId { get; set; }
        public string DbInstanceNm { get; set; }
         
        //기준정보
        public const string RoutingPatternBasicInfo = "spc.data.standard";
        public const string RoutingKeyBasicInfo = "spc.data.standard";
        public const string QueuesBasicInfo = "queue.spc.data.standard";


        //측정 데이터
        //public const string RoutingPatternMeasure = "spc.data.partner.measure.*";
        //public const string RoutingKeyMeasureOne = "spc.data.partner.measure.one";
        //public const string QueuesMeasureOne = "queue.spc.data.partner.measure.one";

        public const string RoutingPatternMeasure = "spc.data.partner.measure.one.*";
        public const string RoutingKeyMeasureOne = "spc.data.partner.measure.one.interface";
        public const string QueuesMeasureOne = "queue.spc.data.partner.measure.one";

        public const string RoutingKeyMeasureTwo = "spc.data.partner.measure.two";
        public const string QueuesMeasureTwo = "queue.spc.data.partner.measure.two";

        public const string RoutingKeyMeasureThree = "spc.data.partner.measure.three";
        public const string QueuesMeasureThree = "queue.spc.data.partner.measure.three";

        //통계데이터
        public const string RoutingPatternStat = "spc.data.partner.stat.one.*";
        public const string RoutingKeyStatOne = "spc.data.partner.stat.one.interface";
        public const string QueuesStatOne = "queue.spc.data.partner.stat.one";

        public const string RoutingKeyStatTwo = "spc.data.partner.stat.two";
        public const string QueuesStatTwo = "queue.spc.data.partner.stat.two";

        public const string RoutingKeyStatThree = "spc.data.partner.stat.three";
        public const string QueuesStatThree = "queue.spc.data.partner.stat.three";

        //기타 정보
        public const string RoutingPatternLegacy = "spc.data.partner.legacy.*";
        public const string RoutingKeyLegacy = "spc.data.partner.legacy.etc";
        public const string QueuesLegacy = "queue.spc.data.partner.legacy";

        public const string AuthKey = "4cb8014a67f76cc5";

        public string macAddress = string.Empty;
        public string Token = string.Empty;
        public string _token = string.Empty;

        //하루 한 번
        private string strSectionInitial = "MQInitialCert";
        private string strKeyDateInitial = "MQInitialDate";
        private string strKeyTokenInitial = "MQInitialToken";
        private string strKeyInstanceInitial = "MQInitialInstance";

        //15분 마다
        private string strSectionPeriod = "MQPeriodCert";
        private string strKeyDatePeriod = "MQPeriodDate";
        private string strKeyTokenPeriod = "MQPeriodToken";

        private clsCryptReadWrite cryptConfig = new clsCryptReadWrite();

        private int chkPeriodTokenTime = 14;
        

        #endregion

        public clsRabbitMQ(string _serverUrl, string _serverHostNm, string _serverPort, string _userName, string _password)
        {
            serverUrl = _serverUrl;

            if(string.IsNullOrEmpty( Query.Instance.VendorCode))
            {
                Query.Instance.LoadVendorCode();
            }

            businessNo = Query.Instance.VendorCode;

            serverHostNm = _serverHostNm;
            int.TryParse(_serverPort, out serverPort);
            userName = _userName;
            passWord = _password;

            macAddress = GetMacAddress();

            bool result = chkDayInitialToken();
            if (!result)
            {
                string strrCode = "";
                string strrMsg = "";
                if(GetMethodAgentMqBasicInfo(ref strrCode, ref strrMsg))
                {

                }
            }
        }
        //2020-06-30 
        //김성남 부장님 지시
        //사용자 처리 인증 실패시 메시지 표출
        //서버프로그램 3개 모두 수정해야해서 보류 됨
        public bool Init(ref string rCode, ref string rMsg)
        {
            rCode = "";
            rMsg = "";
            bool result = chkDayInitialToken();
            if (!result)
            {
                string strrCode = "";
                string strrMsg = "";
                result = GetMethodAgentMqBasicInfo(ref strrCode, ref strrMsg);
                rCode = strrCode;
                rMsg = strrMsg;
            }
            return result;
        }


        #region Json 파싱

        public string DataRowToJson(DataRow drRow)
        {
            if (drRow == null) return "";
            return new JObject(drRow.Table.Columns.Cast<DataColumn>().Select(c => new JProperty(c.ColumnName, JToken.FromObject(drRow[c])))).ToString(Formatting.None);
        }

        public string DataTableToJson(DataTable dtData)
        {
            return JsonConvert.SerializeObject(dtData);
        }

        public DataTable JsonToDataTable(string jsonSting)
        {
            DataTable dtData = (DataTable)JsonConvert.DeserializeObject(jsonSting, (typeof(DataTable)));
            return dtData;
        }

        #endregion

        #region rabbit MQ 관련

        /*
        public void GetMethodAgentMqBasicInfo()
        {
            try
            {
                StringBuilder dataParams = new StringBuilder();

                dataParams.Append("businessNo=" + businessNo);
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(serverUrl + dataParams);

                request.Method = "GET";

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                Stream stReadData = response.GetResponseStream();
                StreamReader srReadData = new StreamReader(stReadData, Encoding.GetEncoding("utf-8"), true);

                string strResult;
                using (var sr = new StreamReader(response.GetResponseStream(), Encoding.GetEncoding("utf-8"), true))
                {
                    strResult = sr.ReadToEnd();
                }

                if (strResult != "")
                {
                    JObject obj = JObject.Parse(strResult);

                    if (obj["company_id"].ToString() != "")
                    {
                        companyId = obj["company_id"].ToString();
                        dbInstanceNm = obj["db_instance_nm"].ToString();
                    }
                }
            }
            catch (WebException webEx)
            {
                string errorMsg = webEx.ToString();
            }
            catch (JsonReaderException jsonEx)
            {
                string errorMsg = jsonEx.ToString();
            }
        }

        public void PostMethodAgentMqBasicInfo()
        {
            string _json = "";

            try
            {
                StringBuilder dataParams = new StringBuilder();

                _json = $@"
{{
    ""business_no"": ""{businessNo}""
}}";

                dataParams.Append(_json);

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(serverUrl);
                request.ContentType = "application/json;charset=UTF-8";
                request.Method = "POST";

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(_json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                Stream stReadData = response.GetResponseStream();
                StreamReader srReadData = new StreamReader(stReadData, Encoding.GetEncoding("utf-8"), true);

                string strResult;
                using (var sr = new StreamReader(response.GetResponseStream(), Encoding.GetEncoding("utf-8"), true))
                {
                    strResult = sr.ReadToEnd();
                }

                if (strResult != "")
                {
                    JObject obj = JObject.Parse(strResult);

                    if (obj["company_id"].ToString() != "")
                    {
                        companyId = obj["company_id"].ToString();
                        dbInstanceNm = obj["db_instance_nm"].ToString();
                    }
                }
            }
            catch (WebException webEx)
            {
                string errorMsg = webEx.ToString();
            }
            catch (JsonReaderException jsonEx)
            {
                string errorMsg = jsonEx.ToString();
            }
        }
        */

        public void GetMethodAgentMqBasicInfoOld()
        {
            try
            {
                StringBuilder dataParams = new StringBuilder();

                dataParams.Append("businessNo=" + businessNo);
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(serverUrl + dataParams);

                request.Method = "GET";
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                Stream stReadData = response.GetResponseStream();
                StreamReader srReadData = new StreamReader(stReadData, Encoding.GetEncoding("utf-8"), true);

                string strResult;

                using (var sr = new StreamReader(response.GetResponseStream(), Encoding.GetEncoding("utf-8"), true))
                {
                    strResult = sr.ReadToEnd();
                }

                if (!string.IsNullOrEmpty(strResult))
                {
                    JObject obj = JObject.Parse(strResult);

                    if (!string.IsNullOrEmpty(obj["data"].ToString()))
                    {
                        companyId = obj["data"]["company_id"].ToString();
                        dbInstanceNm = obj["data"]["db_instance_nm"].ToString();
                    }
                }
            }
            catch (WebException webEx)
            {
                string errorMsg = webEx.ToString();
            }
            catch (JsonReaderException jsonEx)
            {
                string errorMsg = jsonEx.ToString();
            }
        }

        public bool GetMethodAgentMqBasicInfo(ref string rCode , ref string rMsg)
        {
            string _json = string.Empty;

            string code = string.Empty;
            string message = string.Empty;

            bool result = false;

            try
            {
                StringBuilder dataParams = new StringBuilder();

                string encryptCompanyId = Encrypt(businessNo, AuthKey);
                string encryptMacAdresss = Encrypt(macAddress, AuthKey);

                _json = $@"

{{
    ""company_id"": ""{encryptCompanyId}"",
    ""mac_address"": ""{encryptMacAdresss}"",
    ""token"": ""N/A""
}}";

                dataParams.Append(_json);

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(serverUrl);
                request.ContentType = "application/json;charset=UTF-8";
                request.Method = "POST";

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(_json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                Stream stReadData = response.GetResponseStream();
                StreamReader srReadData = new StreamReader(stReadData, Encoding.GetEncoding("utf-8"), true);

                string strResult = "";

                using (var sr = new StreamReader(response.GetResponseStream(), Encoding.GetEncoding("utf-8"), true))
                {
                    strResult = sr.ReadToEnd();
                }

                Token = "";

                if (!string.IsNullOrEmpty(strResult))
                {
                    JObject obj = JObject.Parse(strResult);

                    if (!string.IsNullOrEmpty(obj["code"].ToString()))
                    {
                        code = obj["code"].ToString();
                        message = obj["message"].ToString();
                        rCode = code;
                        rMsg = message;

                        if (code == "201")
                        {
                            Token = obj["token"].ToString();
                            dbInstanceNm = obj["dbInstanceNm"].ToString();
                            saveDayInitialToken(Token, dbInstanceNm);
                            return true;
                        }
                        else
                        {
                            Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "GetMethodAgentMqBasicInfo", $@"code : {code}, message : {message}");
                            Token = "";
                            return result;
                        }
                    }
                }
            }
            catch (WebException webEx)
            {
                Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "GetMethodAgentMqBasicInfo", $@"{webEx.ToString()}");
                return result;
            }
            catch (JsonReaderException jsonEx)
            {
                Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "GetMethodAgentMqBasicInfo", $@"{jsonEx.ToString()}");
                Solva.Framework.DB.LogHelper.writeLogOnFile("파라미터", "GetMethodAgentMqBasicInfo", $@"serverUrl:{serverUrl},businessNo:{businessNo},macAddress:{macAddress}");
                return result;
            }
            return result;
        }

        public bool sendToken()
        {
            if (string.IsNullOrEmpty(Token))
            {
                Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "sendToken", $@"토큰이 인증되지 않았습니다.\r\nMQ전송을 중단합니다.");
                return false;
            }

            StringBuilder dataParams = new StringBuilder();
            string _json = string.Empty;

            string code = string.Empty;
            string message = string.Empty;

            bool result = false;

            try
            {
                _json = $@"
{{
    ""token"": ""{Token}""
}}";

                dataParams.Append(_json);

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(serverUrl);
                request.ContentType = "application/json;charset=UTF-8";
                request.Method = "POST";

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(_json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                Stream stReadData = response.GetResponseStream();
                StreamReader srReadData = new StreamReader(stReadData, Encoding.GetEncoding("utf-8"), true);

                string strResult;

                using (var sr = new StreamReader(response.GetResponseStream(), Encoding.GetEncoding("utf-8"), true))
                {
                    strResult = sr.ReadToEnd();
                }

                if (!string.IsNullOrEmpty(strResult))
                {
                    JObject obj = JObject.Parse(strResult);

                    if (!string.IsNullOrEmpty(obj["code"].ToString()))
                    {
                        code = obj["code"].ToString();
                        message = obj["message"].ToString();

                        if (code == "200")
                        {
                            _token = obj["token"].ToString();
                            savePeriodToken(_token);
                            result = true;
                        }
                        else
                        {
                            Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "sendToken", $@"code : {code}, message : {message}");
                            _token = "";
                            result = false;
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "sendToken", $@"{ex.ToString()}");
            }

            return result;
        }

        public bool chkDayInitialToken()
        {
            try
            {
                DateTime dtCurrent = DateTime.Now;

                Token = cryptConfig.GetValue(strSectionInitial, strKeyTokenInitial);

                if (string.IsNullOrEmpty(Token)) return false;

                string strValueDate = cryptConfig.GetValue(strSectionInitial, strKeyDateInitial);

                //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
                //1회 / 1일 인증을 하는데
                //두번재는 인증을 하지 않아 instance 명이 누락이 되는 현상 발생
                //--> config 파일에 instance name 관리 추가
                dbInstanceNm = cryptConfig.GetValue(strSectionInitial, strKeyInstanceInitial);

                if (dtCurrent.ToString("yyyy-MM-dd").Equals(strValueDate) && !dbInstanceNm.Trim().Equals(""))
                {
                    return true;
                }
                else return false;
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        public bool chkPeriodToken()
        {
            try
            {
                DateTime dtCurrent = DateTime.Now;

                Token = cryptConfig.GetValue(strSectionPeriod, strKeyTokenPeriod);

                if (string.IsNullOrEmpty(Token)) return false;

                string strValueDate = cryptConfig.GetValue(strSectionPeriod, strKeyDatePeriod);

                DateTime chkTime = Convert.ToDateTime(strValueDate);

                TimeSpan dateDiff = dtCurrent - chkTime;

                if (dateDiff.Minutes < chkPeriodTokenTime) return true;
                else return false;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private void saveDayInitialToken(string dayInitialToken, string dbInstanceNm)
        {
            DateTime dtCurrent = DateTime.Now;
            string strInitialDate = dtCurrent.ToString("yyyy-MM-dd");

            cryptConfig.SetValue(strSectionInitial, strKeyDateInitial, strInitialDate);
            cryptConfig.SetValue(strSectionInitial, strKeyTokenInitial, dayInitialToken);
            //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
            //1회 / 1일 인증을 하는데
            //두번재는 인증을 하지 않아 instance 명이 누락이 되는 현상 발생
            //--> config 파일에 instance name 관리 추가
            cryptConfig.SetValue(strSectionInitial, strKeyInstanceInitial, dbInstanceNm);
        }

        private void savePeriodToken(string periodToken)
        {
            DateTime dtCurrent = DateTime.Now;
            string strPeriodDate = dtCurrent.ToString("yyyy-MM-dd HH:mm:ss");

            cryptConfig.SetValue(strSectionPeriod, strKeyDatePeriod, strPeriodDate);
            cryptConfig.SetValue(strSectionPeriod, strKeyTokenPeriod, periodToken);
        }

        public static void WriteLog(string str)
        {
            try
            {
                DateTime dtNow = DateTime.Now;
                StringBuilder sb = new StringBuilder();
                string path = string.Format("{0}{1}Log{1}{2}{1}{3}{1}", System.Windows.Forms.Application.StartupPath, Path.DirectorySeparatorChar, dtNow.Year, dtNow.Month);
                string filename = string.Format("LogFile_{0}.txt", dtNow.ToString("yyyy-MM-dd"));
                if (Directory.Exists(path) == false) Directory.CreateDirectory(path);

                sb.Clear();
                sb.AppendFormat("[{0}] {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), str);

                using (StreamWriter sw = File.AppendText(path + filename))
                {
                    sw.WriteLine(sb);
                    sw.Close();
                }

            }
            catch (Exception ex)
            {
            }
        }

        private bool sendTopicMq(string routingPattern, string routingKey, string queueName, string strMessage)
        {
            //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
            //Data 전송 시도 후
            //send_YN 이 Y 로 변경이 되는데
            //전송이 실패되면   send_YN 을 N 로 유지 
            // bool return 되게 수정
            try
            {
                bool result = sendToken();
                if (!result) return false;

                var factory = new ConnectionFactory() { HostName = serverHostNm, Port = serverPort, UserName = userName, Password = passWord };
                using (var connection = factory.CreateConnection())
                using (var channel = connection.CreateModel())
                {
                    string exchangeName = "spc-topic";

                    channel.ExchangeDeclare(exchange: exchangeName, type: "topic");
                    channel.QueueDeclare(queue: queueName, durable: true, exclusive: false, autoDelete: false, arguments: null);
                    channel.QueueBind(queueName, exchangeName, routingPattern);

                    var body = Encoding.UTF8.GetBytes(strMessage);
                    channel.BasicPublish(exchange: exchangeName, routingKey: routingKey, basicProperties: null, body: body);
                    //Console.WriteLine(" [x] Sent Topic'{0}':'{1}'", routingKey, strMessage);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool SendTopicMq(string routingPattern, string routingKey, string queueName, DataTable dtData, string strTableNm)
        {
            //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
            //Data 전송 시도 후
            //send_YN 이 Y 로 변경이 되는데
            //전송이 실패되면   send_YN 을 N 로 유지 
            // bool return 되게 수정
            if (dtData == null || dtData.Rows.Count == 0) return false;

            string strData = DataTableToJson(dtData);

            int mqRecvCount = dtData.Rows.Count;

            string strMessage = $@"
{{
    ""companyId"": ""{businessNo}"",
    ""dbInstanceNm"": ""{dbInstanceNm}"",
    ""tblName"": ""{strTableNm}"",
    ""data"": {strData},
    ""mqRecvCount"": ""{mqRecvCount}""
}}";
            Solva.Framework.DB.LogHelper.writeLogOnFile("입력", "SendTopicMq", $@"strMessage : {strMessage}");
            return sendTopicMq(routingPattern, routingKey, queueName, strMessage);
        }

        public bool SendTopicMqBasicInfo(DataTable dtData, string strTableNm)
        {
            //2020-06-30 협력사SPC 시스템 화면정의서에 의한 수정/개발
            //Data 전송 시도 후
            //send_YN 이 Y 로 변경이 되는데
            //전송이 실패되면   send_YN 을 N 로 유지 
            // bool return 되게 수정
            return SendTopicMq(RoutingPatternBasicInfo, RoutingKeyBasicInfo, QueuesBasicInfo, dtData, strTableNm); 
        }

        public void SendTopicMqMeasure(DataTable dtData, string strTableNm)
        {
            SendTopicMq(RoutingPatternMeasure, RoutingKeyMeasureOne, QueuesMeasureOne, dtData, strTableNm);
        }

        public void SendTopicMqStat(DataTable dtData, string strTableNm)
        {
            SendTopicMq(RoutingPatternStat, RoutingKeyStatOne, QueuesStatOne, dtData, strTableNm);
        }

        public void SendTopicMqAbnormalSpecOut(DataTable dtData, string strTableNm)
        {
            SendTopicMq(RoutingPatternStat, RoutingKeyStatTwo, QueuesStatTwo, dtData, strTableNm);
        }

        #endregion

        private string Encrypt(string s, string key)
        {
            StringBuilder sbResult = new StringBuilder();

            byte[] KeyArray = UTF8Encoding.UTF8.GetBytes(key);
            byte[] EncryptArray = UTF8Encoding.UTF8.GetBytes(s);

            RijndaelManaged Rdel = new RijndaelManaged();
            Rdel.Mode = CipherMode.ECB;
            Rdel.Padding = PaddingMode.Zeros;
            Rdel.Key = KeyArray;

            ICryptoTransform CtransForm = Rdel.CreateEncryptor();
            byte[] ResultArray = CtransForm.TransformFinalBlock(EncryptArray, 0, EncryptArray.Length);

            foreach (byte b in ResultArray)
            {
                sbResult.AppendFormat("{0:x2}", b);
            }

            return sbResult.ToString();
        }

        private string GetMacAddress()
        {
            // 현재 활성화된 네트워크
            var netlist = NetworkInterface.GetAllNetworkInterfaces();
            string mac = netlist.FirstOrDefault(x => x.NetworkInterfaceType != NetworkInterfaceType.Loopback
                    && x.NetworkInterfaceType != NetworkInterfaceType.Tunnel
                    && x.OperationalStatus == OperationalStatus.Up
                    && x.Name.StartsWith("vEthernet") == false)?.GetPhysicalAddress().ToString();
            if (mac == null && netlist.Length > 0) mac = netlist[0].GetPhysicalAddress().ToString();

            return mac;
        }
    }
}
