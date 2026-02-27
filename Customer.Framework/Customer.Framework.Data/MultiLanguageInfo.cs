using Solva.Framework.DB;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Framework.Data
{
    public enum eLanguage
    {
        /// <summary>
        /// Default
        /// </summary>
        DEFAULT,
        /// <summary>
        /// 한국어(K)
        /// </summary>
        KOR,
        /// <summary>
        /// 영어(E)
        /// </summary>
        ENG,
        /// <summary>
        /// 일어(J)
        /// </summary>
        JPN,
        /// <summary>
        /// 헝가리어(H)
        /// </summary>
        HUN,
        /// <summary>
        /// 중국어(C)
        /// </summary>
        CHN
    }

    public class MultiLanguageInfo
    {
        private eLanguage language;
        private Dictionary<string, string> wordDictionary;

        public eLanguage Language { get { return language; } }

        private static MultiLanguageInfo multilanguage = null;
        public static MultiLanguageInfo Info
        {
            get
            {
                if (multilanguage == null)
                {
                    CreateInstance(eLanguage.KOR);
                }

                return multilanguage;
            }
        }

        /// <summary>
        ///  테이블의 언어설정별 이름 필드 반환
        /// </summary>
        /// <param name="language"></param>
        /// <returns></returns>
        public static string GetNameField(eLanguage language)
        {
            return $"NAME_{GetNameFieldSuffix(language)}";
        }
        /// <summary>
        /// 테이블의 언어설정별 이름 필드 접미사
        /// </summary>
        /// <param name="language"></param>
        /// <returns></returns>
        public static string GetNameFieldSuffix(eLanguage language)
        {
            return language == eLanguage.ENG ? "E" :
                   language == eLanguage.JPN ? "J" :
                   language == eLanguage.CHN ? "C" :
                   language == eLanguage.HUN ? "H" :
                   "K"; // eLanguage.KOR
        }

        /// <summary>
        ///  테이블의 언어설정별 이름 필드 반환
        /// </summary>
        /// <param name="language"></param>
        /// <returns></returns>
        public static eLanguage GetEnumLanguage(string lang)
        {
            return lang == eLanguage.ENG.ToString() ? eLanguage.ENG :
                   lang == eLanguage.JPN.ToString() ? eLanguage.JPN :
                   lang == eLanguage.CHN.ToString() ? eLanguage.CHN :
                   lang == eLanguage.HUN.ToString() ? eLanguage.HUN :
                   eLanguage.KOR; // eLanguage.KOR
        }
        /// <summary>
        /// 언어사전 정적 클래스 생성
        /// </summary>
        /// <param name="language"></param>
        public static void CreateInstance(eLanguage language)
        {
            multilanguage = new MultiLanguageInfo(language);
            multilanguage.loadDictionary();
        }

        // 클래스 생성자
        private MultiLanguageInfo(eLanguage language)
        {
            this.language = language;
        }
        // 언어사전 로드
        private void loadDictionary()
        {
            // 단어
            try
            {
                DataTable table = Query.Instance.getMultiLanguage(GetNameField(this.language));
                // 문자 언어사전
                wordDictionary = new Dictionary<string, string>();
                foreach (DataRow row in table.Rows)
                {
                    wordDictionary[row["ID"].ToString().Replace(" ", "").ToUpper()] = row["NAME"].ToString();
                }
            }
            catch (Exception ex)
            {
                wordDictionary = null;
            }
        }
        // 언어사전의 키ID를 위한 문자로 재처리하여 반환(대문자+공백제거)
        private string makeKEYID(string keyvalue)
        {
            // 공백문자 제외, 대문자변환하여 매핑
            return keyvalue.Replace(" ", "").ToUpper();
        }

        /// <summary>
        /// 단어 변환
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public string GetTranslatedWord(string text)
        {
            string id = makeKEYID(text);
            return (wordDictionary == null || !wordDictionary.ContainsKey(id)) ? text : wordDictionary[id];
        }

        public string[] GetTranslatedWord(string[] texts)
        {
            string[] ids = new string[texts.Length];

            for (int i = 0; i < texts.Length; i++)
            {
                string language = makeKEYID(texts[i]);
                // 언어가 Dictionary에 있는지 확인하고 해당하는 아이디 가져오기
                if (wordDictionary.ContainsKey(language))
                {
                    ids[i] = wordDictionary[language];
                }
                else
                {
                    // Dictionary에 해당 언어가 없을 경우 처리 (예: 기본값 또는 예외 처리)
                    ids[i] = language;
                }
            }

            return ids;
        }
    }
}
