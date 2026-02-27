
namespace Solva.Framework.Data
{
    public class ComboItem
    {
        // 코드
        private string code;

        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        // 텍스트 값
        private string text;

        public string Text
        {
            get { return text; }
            set { text = value; }
        }

        // ToString 오버라이드
        public override string ToString()
        {
            return this.text;
        }

    }   // end of class

}   // end of namespace
