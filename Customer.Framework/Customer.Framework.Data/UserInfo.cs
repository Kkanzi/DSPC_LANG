
namespace Customer.Framework.Data
{
    // 사용자 정보 클래스
    public class UserInfo
    {
        // 사용자ID
        public static string UserID;
        
        // 역할ID
        public static string RoleID;

        // 사용자 이름
        public static string UserName;
        
        // 전화번호
        public static string UserPhone;

        // 핸드폰번호
        public static string UserMobile;

        // 이메일
        public static string UserEmail;

        // 부서
        public static string UserDepartment;

        // 권한
        public static string UserAuthority;

        // 사용자 지역
        public static string UserArea;

        // 최근 로드인 일시
        public static string LoginDt;

        public static string InspDivision;

        public static string FavoriteMenuID;

        private static eLanguage language = eLanguage.KOR;
        public static eLanguage UserLang { get { return language; } set { language = value; } }

    }   // end of classk

}   // end of namespace
