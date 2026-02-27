namespace Customer.Framework.Data
{
    // 관리항목 타입
    public enum QuaType
    {
        qtAll,  // 전체
        qtN,    // 정량
        qtL,     // 정성
        qtT
    }   // end of enum

    public enum ChoiceData
    {
        Pass,
        Fail
    }

    public enum InputGridIdx
    {
        eSpecUpper,
        eSpecMid,
        eSpecLower,
        eSpec,
        eSampleCount,
        eAverage,
        eX1,
        eX2,
        eX3,
        eX4,
        eX5,
        eX6,
        eX7,
        eX8,
        eX9,
        eX10
    }

    public enum ChartGridIdx
    {
        eWorker,
        eAverage,
        eDeviation,
        eX1,
        eX2,
        eX3,
        eX4,
        eX5,
        eX6,
        eX7,
        eX8,
        eX9,
        eX10
    }

    public enum OneSideSpec
    {
        eNone,
        eUpperNone,
        eLowerNone
    }

    public enum DataResult
    {
        eOK,
        eNoData,
        eSpecOut,
        eAbnormal
    }
    public static class SpcEnumeration
    {
        public static decimal GetChoiceData(ChoiceData cd)
        {
            decimal rtn = 0;

            switch (cd)
            {
                case ChoiceData.Pass:
                    rtn = 0.5M;
                    break;
                case ChoiceData.Fail:
                    rtn = -0.5M;
                    break;
            }

            return rtn;
        }

        public static string GetChoiceDataName(object cd)
        {
            string rtn = string.Empty;

            switch ((decimal)cd)
            {
                case 0.5M:
                    rtn = "OK";
                    break;
                case -0.5M:
                    rtn = "NG";
                    break;
            }

            return rtn;
        }
    }
    
}   // end of namespace