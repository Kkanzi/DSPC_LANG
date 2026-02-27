using System;
using System.Collections.Generic;
using System.Text;
using System.Resources;
using System.Globalization;
using System.Threading;
using System.Reflection;
using System.Collections;
using System.Xml;
using System.Net;
using System.Data;

using LibraryGlobalization.Properties;

namespace LibraryGlobalization
{
    public class LangLib
    {
        public static string GetString(string strCode, string strLanguage)
        {
            string strString = string.Empty;
            Assembly localisationAssembly = Assembly.Load("LibraryGlobalization");

            CultureInfo ciLang = new CultureInfo(strLanguage);
            Resources.Culture = ciLang;
            ResourceManager rm = Resources.ResourceManager;
            strString = Resources.GetString(strCode);
            //strString = rm.GetString(strCode);
            return strString;
        }


        public static void SetResource()
        {
            string[] arrpath ={
                @"D:\Projects\LibraryGlobalization\Properties\Resources.ko-KR.resx"
                ,@"D:\Projects\LibraryGlobalization\Properties\Resources.en-US.resx"
                ,@"D:\Projects\LibraryGlobalization\Properties\Resources.zh-CN.resx"
                ,@"D:\Projects\LibraryGlobalization\Properties\Resources.es-ES.resx"
            };


            DataTable dt = new DataTable();

            string sql = "SELECT KEYCODE, TEXT_KOR, TEXT_ENG, TEXT_CHN, TEXT_ESP FROM TBL_COM_LANGUAGE ";

            dt = SolvaDB.StringQuery(sql).Tables[0];

            for (int iRes = 0; iRes < arrpath.Length; iRes++)
            {
                string path = arrpath[iRes].ToString();

                DeleteXmlNode(path, "data");

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string strKeyCode = dt.Rows[i]["KEYCODE"].ToString();
                    string strKeyText = string.Empty;

                    if (path.IndexOf("ko-KR") != -1)
                    {
                        strKeyText = dt.Rows[i]["TEXT_KOR"].ToString();
                    }
                    else if (path.IndexOf("en-US") != -1)
                    {
                        strKeyText = dt.Rows[i]["TEXT_ENG"].ToString();
                    }
                    else if (path.IndexOf("zh-CN") != -1)
                    {
                        strKeyText = dt.Rows[i]["TEXT_CHN"].ToString();
                    }
                    else if (path.IndexOf("es-ES") != -1)
                    {
                        strKeyText = dt.Rows[i]["TEXT_ESP"].ToString();
                    }

                    AddXmlNode(path, "root", "data", strKeyCode, strKeyText);
                }
            }

            /*XmlDocument loResource = new XmlDocument();
            loResource.Load(path);

            
            XmlNode loRoot = loResource.SelectSingleNode("root/data[@name='Test3']/value");
            XmlNode inputRoot = loResource.SelectSingleNode("root/data");

            if (loRoot != null)
            {
                loRoot.InnerText = "test";
                loResource.Save(path);
            }
            else
            {
                
            }*/

        }

        public static void DeleteXmlNode(String sXmlFilePath, String sNode)
        {
            XmlDocument xmlDoc;

            xmlDoc = new XmlDocument();
            xmlDoc.Load(sXmlFilePath); // XML문서 로딩
            XmlNode FirstNode = xmlDoc.DocumentElement;

            XmlNodeList deleteNodeLit = FirstNode.SelectNodes(sNode); // Delete할 부모 Node 찾기
            
            for(int i = 0 ; i < deleteNodeLit.Count;i++)
            {
                FirstNode.RemoveChild(deleteNodeLit[i]);
            }

            xmlDoc.Save(sXmlFilePath); // XML문서 저장..
        }

        public static void AddXmlNode(String sXmlFilePath, String sNode, String sDataNode, String sTypeAttrib, String strValue)
        {
            XmlDocument xmlDoc;
            XmlElement xmlEle;
            XmlElement xmlEleValue;
            XmlAttribute xmlAtb;
            XmlNode newNode;
            XmlAttribute xmlAtb2;
            
            xmlDoc = new XmlDocument();
            xmlDoc.Load(sXmlFilePath); // XML문서 로딩

            newNode = xmlDoc.SelectSingleNode(sNode); // 추가할 부모 Node 찾기

            xmlEle = xmlDoc.CreateElement(sDataNode); // 추가할 Node 생성
            
            xmlAtb = xmlDoc.CreateAttribute("name"); // 추가할 Node의 속성 생성
            xmlAtb.Value = sTypeAttrib; // 추가할 Node의 속성에 값 넣기
            xmlEle.SetAttributeNode(xmlAtb); // 추가할 Node에 위에서 생성한 속성 붙이고...

            xmlAtb2 = xmlDoc.CreateAttribute("xml:space"); // 추가할 Node의 속성 생성
            xmlAtb2.Value = "preserve"; // 추가할 Node의 속성에 값 넣기
            xmlEle.SetAttributeNode(xmlAtb2); // 추가할 Node에 위에서 생성한 속성 붙이고..

            xmlEleValue = xmlDoc.CreateElement("value"); // 추가할 Node 생성
            xmlEleValue.InnerText = strValue;
            xmlEle.AppendChild(xmlEleValue);

            newNode.AppendChild(xmlEle); // 위에서 찾은 부모 Node에 자식 노드로 추가..

            xmlDoc.Save(sXmlFilePath); // XML문서 저장..

            xmlDoc = null;

        }

    }
}
