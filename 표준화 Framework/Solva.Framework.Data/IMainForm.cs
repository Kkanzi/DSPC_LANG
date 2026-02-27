
using System.Threading.Tasks;

namespace Solva.Framework.Data
{
    public interface IMainForm
    {
        //2020-06-25  DI 협력사SPC 시스템 화면정의서에 의한 수정/개발
        //업데이트 여부 알림 추가

        // 메인창 상단의 정보세팅
        void setMainInfo(string message);

        // 메인창 하단의 정보세팅
        void setStatus(string message);
        void setProgressBar(int value);

        // 스플레시폼(WaitForm)관련
        void showWaitForm();
        void closeWiatForm();

        // 툴버튼 onOff
        void setToolButtonOnOff(ToolButtonType type, bool onOff);

        //작업 실행
        void runTask(Task task);

    }   // end of interface

}   // end of namespace
