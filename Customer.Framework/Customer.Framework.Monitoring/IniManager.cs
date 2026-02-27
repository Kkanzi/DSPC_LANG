using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.IO;
//using LibraryGlobalization;

namespace Customer.Framework.Monitoring
{
    public class IniManager
    {
        #region Define API

        /// <summary>
        /// INI 파일에 섹션과 키로 검색하여 값을 저장합니다.
        /// </summary>
        /// <param name="lpAppname">섹션명입니다.</param>
        /// <param name="lpKeyName">키값명입니다.</param>
        /// <param name="lpString">저장 할 문자열입니다.</param>
        /// <param name="lpFileName">파일 이름입니다.</param>
        /// <returns>처리 여부입니다.</returns>
        [DllImport("kernel32.dll")]
        public static extern bool WritePrivateProfileString(string lpAppName, string lpKeyName, string lpString, string lpFileName);

        /// <summary>
        /// INI 파일에 섹션을 저장합니다.
        /// </summary>
        /// <param name="lpAppname">섹션명입니다.</param>
        /// <param name="lpString">키=값으로 되어 있는 문자열 데이터입니다.</param>
        /// <param name="lpFileName">파일 이름입니다.</param>
        /// <returns>처리 여부입니다.</returns>
        [DllImport("kernel32.dll")]
        public static extern bool WritePrivateProfileSection(string lpAppName, string lpString, string lpFileName);

        /// <summary>
        /// INI 파일에 섹션과 키로 검색하여 값을 Integer형으로 읽어 옵니다.
        /// </summary>
        /// <param name="lpAppname">섹션명입니다.</param>
        /// <param name="lpKeyName">키값명입니다.</param>
        /// <param name="nDefalut">기본값입니다.</param>
        /// <param name="lpFileName">파일 이름입니다.</param>
        /// <returns>입력된 값입니다. 만약 해당 키로 검색 실패시 기본 값으로 대체 됩니다.</returns>
        [DllImport("kernel32.dll")]
        public static extern uint GetPrivateProfileInt(string lpAppName, string lpKeyName, int nDefault, string lpFileName);

        /// <summary>
        /// INI 파일에 섹션과 키로 검색하여 값을 문자열형으로 읽어 옵니다.
        /// </summary>
        /// <param name="lpAppname">섹션명입니다.</param>
        /// <param name="lpKeyName">키값명입니다.</param>
        /// <param name="lpDefault">기본 문자열입니다.</param>
        /// <param name="lpReturnedString">가져온 문자열입니다.</param>
        /// <param name="nSize">문자열 버퍼의 크기입니다.</param>
        /// <param name="lpFileName">파일 이름입니다.</param>
        /// <returns>가져온 문자열 크기입니다.</returns>
        [DllImport("kernel32.dll")]
        public static extern uint GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, StringBuilder lpReturnedString, uint nSize, string lpFileName);
        /// <summary>
        /// INI 파일에 섹션으로 검색하여 키와 값을 Pair형태로 가져옵니다.
        /// </summary>
        /// <param name="lpAppName">섹션명입니다.</param>
        /// <param name="lpPairVaules">Pair한 키와 값을 담을 배열입니다.</param>
        /// <param name="nSize">배열의 크기입니다.</param>
        /// <param name="lpFileName">파일 이름입니다.</param>
        /// <returns>읽어온 바이트 수 입니다.</returns>
        [DllImport("kernel32.dll")]
        public static extern uint GetPrivateProfileSection(string lpAppName, byte[] lpPairVaules, uint nSize, string lpFileName);

        /// <summary>
        /// INI 파일의 섹션을 가져옵니다.
        /// </summary>
        /// <param name="lpSections">섹션의 리스트를 직렬화하여 담을 배열입니다.</param>
        /// <param name="nSize">배열의 크기입니다.</param>
        /// <param name="lpFileName">파일 이름입니다.</param>
        /// <returns>읽어온 바이트 수 입니다.</returns>
        [DllImport("kernel32.dll")]
        public static extern uint GetPrivateProfileSectionNames(byte[] lpSections, uint nSize, string lpFileName);

        #endregion

        /// <summary>
        /// 섹션을 읽는 버퍼의 크기입니다.
        /// </summary>
        public static readonly uint SectionBufferSize = 1024;
        /// <summary>
        /// 키와 값의 Pair를 읽는 버퍼의 크기입니다. 
        /// </summary>
        public static readonly uint PairBufferSize = 16384;
       
        protected string _szFileName = null;

        protected IniManager() { }
        public IniManager(string szFileName)
        {
            _szFileName = szFileName;
        }

        /// <summary>
        /// 섹션 리스트를 가져옵니다.
        /// </summary>
        /// <returns>섹션 문자열 배열입니다.</returns>
        public string[] GetSectionNames()
        {
            if (!System.IO.File.Exists(_szFileName)) throw new FileNotFoundException();

            byte[] bSection = new byte[SectionBufferSize];
            if (GetPrivateProfileSectionNames(bSection, SectionBufferSize, _szFileName) <= 0)
            {
                return null;
            }
            return System.Text.Encoding.Default.GetString(bSection).Split(new char[1] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
        }
        /// <summary>
        /// 섹션을 이용해 키와 값의 Pair 배열을 가져 옵니다.
        /// </summary>
        /// <param name="szSection">섹션 문자열입니다.</param>
        /// <returns>키와 값의 Pair 배열입니다. 하나의 Pair는 '키=값'의 형식으로 가져오게 됩니다.</returns>
        public string[] GetPairsBySection(string szSection)
        {
            if (!System.IO.File.Exists(_szFileName)) throw new FileNotFoundException();

            byte[] bPair = new byte[PairBufferSize];
            if (GetPrivateProfileSection(szSection, bPair, PairBufferSize, _szFileName) <= 0)
            {
                return null;
            }
            return System.Text.Encoding.Default.GetString(bPair).Split(new char[1] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
        }

        /// <summary>
        /// 섹션과 키를 이용해서 Pair 값을 가져 옵니다.
        /// </summary>
        /// <param name="szSection">섹션 문자열입니다.</param>
        /// <param name="szKey">키 문자열입니다.</param>
        /// <returns>키와 값의 Pair 입니다.</returns>
        public string GetPairByKey(string szSection, string szKey)
        {
            if (!System.IO.File.Exists(_szFileName)) throw new FileNotFoundException();

            StringBuilder temp = new StringBuilder(255);
            if (GetPrivateProfileString(szSection, szKey, "", temp, 255, _szFileName) <= 0)
            {
                return null;
            }
            return temp.ToString();
        }

        /// <summary>
        /// 섹션을 삭제합니다.
        /// </summary>
        /// <param name="szSection">삭제 할 섹션명입니다.</param>
        public void DeleteSection(string szSection)
        {
            WritePrivateProfileSection(szSection, null, _szFileName);
        }
        /// <summary>
        /// 섹션명 밑에 있는 키를 삭제 합니다.
        /// </summary>
        /// <param name="szSection">섹션명입니다.</param>
        /// <param name="szKey">삭제할 키입니다.</param>
        /// <returns>처리 여부입니다.</returns>
        public bool DeleteKey(string szSection, string szKey)
        {
            return WritePrivateProfileString(szSection, szKey, null, _szFileName);
        }
        /// <summary>
        /// 섹션명 밑에 키와 값을 파일에 씁니다.
        /// </summary>
        /// <param name="szSection">섹션명입니다.</param>
        /// <param name="szKey">키입니다.</param>
        /// <param name="szValue">값입니다.</param>
        /// <returns>처리 여부입니다.</returns>
        public bool WritePair(string szSection, string szKey, string szValue)
        {
            return WritePrivateProfileString(szSection, szKey, szValue, _szFileName);
        }
        /// <summary>
        /// '키=값'형태의 문자열을 키와 값으로 분리합니다.
        /// </summary>
        /// <param name="szSource">'키=값'의 형태로 이루어진 소스 문자열입니다.</param>
        /// <param name="szKey">키를 담을 String 변수입니다.</param>
        /// <param name="szValue">값을 담을 String 변수입니다.</param>
        public static string[] SplitPair(string szSource)
        {
            string[] szTemp = szSource.Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries);

            if (szTemp.Length > 2 || szTemp.Length <= 0)
                throw new ArgumentOutOfRangeException
                (szSource, "'키=값'으로 된 문자열 형태가 아닙니다."); //"'키=값'으로 된 문자열 형태가 아닙니다."
            return szTemp;

        }
        /// <summary>
        /// 키와 값을 '키=값'의 형태인 단일문자열로 저장합니다.
        /// </summary>
        /// <param name="szKey">키입니다.</param>
        /// <param name="szValue">값입니다.</param>
        /// <returns>Pair 문자열입니다.</returns>
        public static string MergePair(string szKey, string szValue)
        {
            return szKey + "=" + szValue;
        }

    }   // end of class

}   // end of namesapce