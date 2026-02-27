using System;
using System.Data;

namespace Customer.Framework.Data
{
    // 항목선택 정보 클래스
    public class InspectionSelectInfo
    {
        // 시작일, 종료일
        public string DateFrom;
        public string DateTo;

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

        // 공정 정보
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

        // 고객사 정보
        public string CustomerId;
        public string CustomerName;

        // 품번그룹 정보
        public string GodsGrpId;
        public string GodsGrpName;

        // 샘플사이즈
        public string SampleSize;

        // 차트코드
        public string ChartCode;

        // 스펙하한
        public string SpecLower;

        // 스펙중앙
        public string SpecMid;

        // 스펙상한
        public string SpecUpper;
        

        //고정성 관리선
        public string UOpl;
        public string Opl;
        public string LOpl;
        public string RUOpl;
        public string ROpl;
        public string RLOpl;

        //고정성 관리선 사용 여부
        public string OplYn;

        // 관리형 여부
        public string ManageChartYn;

        public string ForcedManageChartYn;

        // 정성/정량 여부
        public string QuaType;

        // 자동수집 여부
        public string AutoGetYn;

        // 관리형자동변경 여부
        public string AutoChangeYn;

        // 항목타입
        public string InspType;

        public string GoodsInspectId;

        public string IsDoosanItem;

        //2020 - 06 - 30 협력사SPC 시스템 화면정의서에 의한 수정 / 개발
        //계량형 관리도(SPC003010)에서 Cp/ Cpk 구분값을 보여준다.
        //수정 불가이며, 현재정의된 데이터를 보여줌
        public string CpCpk;
        public string CpCpkName;

        public string Hogi;

        // 항목 초기화
        public void clear()
        {
            // 시작일, 종료일
            this.DateFrom = string.Empty;
            this.DateTo = string.Empty;

            // 회사 정보
            this.HQ = string.Empty;
            this.HQ_Name = string.Empty;

            // 본부 정보
            this.HQUNIT = string.Empty;
            this.HQUNIT_Name = string.Empty;

            // 공장 정보
            this.FactId = string.Empty;
            this.FactName = string.Empty;

            DepartmentId = string.Empty;

            // 품번 정보
            this.GodsId = string.Empty;
            this.GodsName = string.Empty;

            // 항목 정보
            this.InspId = string.Empty;
            this.InspName = string.Empty;

            // 고객사 정보
            this.CustomerId = string.Empty;
            this.CustomerName = string.Empty;

            // 품번그룹 정보
            this.GodsGrpId = string.Empty;
            this.GodsGrpName = string.Empty;

            // 공정 정보
            this.ProcId = string.Empty;
            this.ProcName = string.Empty;

            this.LineId = string.Empty;
            this.LineName = string.Empty;

            // 샘플사이즈
            this.SampleSize = string.Empty;

            // 차트코드
            this.ChartCode = string.Empty;

            // 스펙하한
            this.SpecLower = string.Empty;

            // 스펙중앙
            this.SpecMid = string.Empty;

            // 스펙상한
            this.SpecUpper = string.Empty;

            //고정성 관리선
            UOpl = string.Empty;
            Opl = string.Empty;
            LOpl = string.Empty;
            RUOpl = string.Empty;
            ROpl = string.Empty;
            RLOpl = string.Empty;

            //고정성 관리선 사용 여부
            OplYn = string.Empty;

            // 관리형 여부
            this.ManageChartYn = string.Empty;

            this.ForcedManageChartYn = string.Empty;

            // 정성/정량 여부
            this.QuaType = string.Empty;

            // 자동수집 여부
            this.AutoGetYn = string.Empty;

            // 관리형자동변경 여부
            this.AutoChangeYn = string.Empty;

            // 항목타입
            this.InspType = string.Empty;

            this.GoodsInspectId = string.Empty;

            this.CpCpk = string.Empty;
            this.CpCpkName = string.Empty;

            // 차대번호
            this.Hogi = string.Empty;
        }

        // ToString 오버라이드
        public override string ToString()
        {
            return this.InspName;
        }

        public InspectionSelectInfo() { }

        public InspectionSelectInfo(DataRow dRow)
        {
            clear();
            HQ = dRow["HQ"].ToString();
            HQ_Name = dRow["HQ_NAME"].ToString();
            HQUNIT = dRow["HQUNIT"].ToString();
            HQUNIT_Name = dRow["HQUNIT_NAME"].ToString();
            FactId = dRow["FACT_ID"].ToString();
            FactName = dRow["FACT_NAME"].ToString();
            DepartmentId = dRow["DEPARTMENT_ID"].ToString();
            CustomerId = dRow["CUSTOMER_ID"].ToString();
            CustomerName = dRow["CUSTOMER_NAME"].ToString();
            GodsId = dRow["GODS_ID"].ToString();
            GodsName = dRow["GODS_NAME"].ToString();
            GodsGrpId = dRow["GODSGRP_ID"].ToString();
            GodsGrpName = dRow["GODSGRP_NAME"].ToString();
            ProcId = dRow["PROC_ID"].ToString();
            ProcName = dRow["PROC_NAME"].ToString();
            LineId = dRow["LINE_ID"].ToString();
            LineName = dRow["LINE_NAME"].ToString();

            InspId = dRow["INSP_ID"].ToString();
            InspName = dRow["INSP_NAME"].ToString();
            QuaType = dRow["QUA_TYPE"].ToString();
            SampleSize = dRow["SAMPLESIZE"].ToString();
            ChartCode = dRow["CHARTCODE"].ToString();
            SpecLower = dRow["SPEC_LOWER"].ToString();
            SpecMid = dRow["SPEC_MID"].ToString();
            SpecUpper = dRow["SPEC_UPPER"].ToString();
         
            LOpl = dRow["LOPL"].ToString();
            Opl = dRow["OPL"].ToString();
            UOpl = dRow["UOPL"].ToString();
            RLOpl = dRow["RLOPL"].ToString();
            ROpl = dRow["ROPL"].ToString();
            RUOpl = dRow["RUOPL"].ToString();

            OplYn = dRow["OPL_YN"].ToString();

            ManageChartYn = dRow["MANAGECHART_YN"].ToString();
            AutoGetYn = dRow["AUTOGET_YN"].ToString();
            AutoChangeYn = dRow["AUTOCHANGE_YN"].ToString();
            InspType = dRow["INSP_TYPE"].ToString();

            GoodsInspectId = dRow["GOODSINSPECT_ID"].ToString();

            IsDoosanItem = dRow["ISDOOSAN_ITEM"].ToString();
        }

        [Obsolete("이 메소드 대신에 개체.JsonClone()를 사용")]
        public void Copy(InspectionSelectInfo info)
        {
            clear();
            this.HQ = info.HQ;
            this.HQ_Name = info.HQ_Name;
            this.HQUNIT = info.HQUNIT;
            this.HQUNIT_Name = info.HQUNIT_Name;
            this.FactId = info.FactId;
            this.FactName = info.FactName;
            this.DepartmentId = info.DepartmentId;
            this.CustomerId = info.CustomerId;
            this.CustomerName = info.CustomerName;
            this.GodsId = info.GodsId;
            this.GodsName = info.GodsName;
            this.GodsGrpId = info.GodsGrpId;
            this.GodsGrpName = info.GodsGrpName;
            this.ProcId = info.ProcId;
            this.ProcName = info.ProcName;
            this.LineId = info.LineId;
            this.LineName = info.LineName;
            this.InspId = info.InspId;
            this.InspName = info.InspName;
            this.QuaType = info.QuaType;
            this.SampleSize = info.SampleSize;
            this.ChartCode = info.ChartCode;
            this.SpecLower = info.SpecLower;
            this.SpecMid = info.SpecMid;
            this.SpecUpper = info.SpecUpper;
            this.LOpl = info.LOpl;
            this.Opl = info.Opl;
            this.UOpl = info.UOpl;
            this.RLOpl = info.RLOpl;
            this.ROpl = info.ROpl;
            this.RUOpl = info.RUOpl;
            this.OplYn = info.OplYn;
            this.ManageChartYn = info.ManageChartYn;
            this.ForcedManageChartYn = info.ForcedManageChartYn;
            this.AutoGetYn = info.AutoGetYn;
            this.AutoChangeYn = info.AutoChangeYn;
            this.InspType = info.InspType;
            this.GoodsInspectId = info.GoodsInspectId;
            this.IsDoosanItem = info.IsDoosanItem;

            this.CpCpk = info.CpCpk;
            this.CpCpkName = info.CpCpkName;

            this.Hogi = info.Hogi;
        }
    }   // end of class

    public class StatisticsInfo
    {
        // 관리하한
        public string ControllimitLower;

        // 관리중앙
        public string ControllimitMid;

        // 관리상한
        public string ControllimitUpper;

        // Sub 관리하한
        public string SubControllimitLower;

        // Sub 관리중앙
        public string SubControllimitMid;

        // Sub 관리상한
        public string SubControllimitUpper;

        //고정성 관리선 사용 여부
        public string OplYn;

        //로우 데이터 수량
        public int DataCount = 0;

        public double Cp = 0;
        public double Cpk = 0;
        public double Pp = 0;
        public double Ppk = 0;

        public string SampleSize = string.Empty;
        public double Average = 0;
        public decimal Stddev = 0;
        public decimal Variance = 0;
    }
}   // end of namespace