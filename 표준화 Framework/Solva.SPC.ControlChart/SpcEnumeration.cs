
using Customer.Framework.Data;

namespace Solva.SPC.ControlChart
{
    // 관리도 종류
    public enum SpcChart
    {
        scXBarR,
        scXbarS,
        scXRs,
        scP,
        scNP,
        scC,
        scU,
        scXBarsNew,
        scXRsNew
    }   // end of enum

    // 관리도 타입
    public enum ChartKind
    {
        none,
        chartManagement,    // 관리용 관리도 (관리선을 일점쇄선으로 그린다)
        chartInterpret,      // 해석용 관리도 (관리선을 점선으로 그린다)
        chartOpl //고정성 관리선
    }

    // 데이터요약 방법
    public enum SpcSummaryMehtod
    {
        ssmSampleSize,  // 샘플 사이즈 별로
        ssmLotGroup     // 특정 군 별로

    }   // end of enum

    // 샘플사이즈가 안맞는 경우 처리방법
    public enum SpcMissingMethod
    {
        smmAverage,     // Missing 수 만큼 평균으로 대체
        ssmRemove       // 제외

    }   // end of enum


    public static class SpcEnumerationExtension
    {
        public static string GetChartName(this InspectionSelectInfo info, ChartKind kind)
        {
            string name;

            switch (kind)
            {
                case ChartKind.chartOpl:
                    name = string.Format("{0}(고정성)", Query.Instance.GetCodeText("charttype", info.ChartCode));
                    break;
                case ChartKind.chartManagement:
                    name = string.Format("{0}(관리용)", Query.Instance.GetCodeText("charttype", info.ChartCode));
                    break;
                case ChartKind.chartInterpret:
                    name = string.Format("{0}(해석용)", Query.Instance.GetCodeText("charttype", info.ChartCode));
                    break;

                default:
                    name = string.Format("{0}", Query.Instance.GetCodeText("charttype", info.ChartCode));
                    break;
            }

            return name;
        }
    }

}   // end of namespace
