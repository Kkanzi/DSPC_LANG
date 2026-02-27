using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Customer.Framework.Data
{
    public class SpcPointInfo
    {
        public string strLotId;

        // 회사 정보
        public string HQ;
        public string HQ_Name;
        // 본부 정보
        public string HQUNIT;
        public string HQUNIT_Name;
        // 공장 정보
        public string FactId;
        public string FactName;

        public string DepartmentId;
        public string DepartmentName;

        public string LineId;
        public string LineName;

        // 공정 정보
        public string ProcId;
        public string ProcName;

        // 품번 정보
        public string GodsId;
        public string GodsName;

        // 항목 정보
        public string InspId;
        public string InspName;

        public string wdate;
        public string ABNO_DETAILDATA;

        public string TreatYN;

        public string Type;

        public string strLotNo;

        public string GoodsInspectId;

        public string strIsDoosanItem;

        // 스펙하한
        public string SpecLower;

        // 스펙중앙
        public string SpecMid;

        // 스펙상한
        public string SpecUpper;
    }
}
