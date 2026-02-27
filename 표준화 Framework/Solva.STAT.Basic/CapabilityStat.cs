using System;

namespace Solva.STAT.Basic
{
    public class CapabilityStat
    {
        double dZusl = 0;
        double dZlsl = 0;
        double dPusl = 0;
        double dPlsl = 0;
        double dPuslRate = 0;
        double dPlslRate = 0;
        double dPtotalRate = 0;
        double dZbench = 0;
        double dCpu = 0;
        double dCpl = 0;
        double dCpk = 0;
        double dCpbench = 0;
        double dSigma = 0;
        double dCp = 0;
        double dPT = 0;
        double dPlPPM = 0;
        double dPuPPM = 0;
        double dPtPPM = 0;
        double dK = 0;
        double dPPL = 0;
        double dPPU = 0;
        double dPPk = 0;
        double dPp = 0;
        double dTZusl = 0;
        double dTZlsl = 0;
        double dTPusl = 0;
        double dTPlsl = 0;
        double dTPuPPM = 0;
        double dTPlPPM = 0;
        double dTPtPPM = 0;

        public double CP
        {
            get { return Math.Round(dCp, 3); }
            set { dCp = value; }
        }

        public double CPK
        {
            get { return dCpk; }
            set { dCpk = value; }
        }

        public double Pp
        {
            get { return dPp; }
            set { dPp = value; }
        }

        public double PPK
        {
            get { return dPPk; }
            set { dPPk = value; }
        }

        public double ZBENCH
        {
            get { return dZbench; }
            set { dZbench = value; }
        }

        public double PUSL
        {
            get { return dPusl; }
            set { dPusl = value; }
        }

        public double PLSL
        {
            get { return dPlsl; }
            set { dPlsl = value; }
        }

        public double PT
        {
            get { return dPT; }
            set { dPT = value; }
        }

        public double PTPPM
        {
            get { return dPtPPM; }
            set { dPtPPM = value; }
        }

        public double PLPPM
        {
            get { return dPlPPM; }
            set { dPlPPM = value; }
        }

        public double PUPPM
        {
            get { return dPuPPM; }
            set { dPuPPM = value; }
        }

        public double T_PTPPM
        {
            get { return dTPtPPM; }
            set { dTPtPPM = value; }
        }

        public double T_PLPPM
        {
            get { return dTPlPPM; }
            set { dTPlPPM = value; }
        }

        public double T_PUPPM
        {
            get { return dTPuPPM; }
            set { dTPuPPM = value; }
        }

        public double K
        {
            get { return dK; }
            set { dK = value; }
        }

        // 생성자
        public CapabilityStat(double dUSL, double dLSL, double dAvg, double dTStdev, double dWStdev)
        {
            if (double.IsNaN(dUSL) || double.IsNaN(dLSL))
            {
                if (!double.IsNaN(dUSL))
                {
                    dZusl = Formula.FormulaZ(dUSL, dAvg, dWStdev);
                    dPusl = Formula.FormulaP(dZusl, "U");
                    dPuslRate = dPusl * 100;
                    dPtotalRate = dPuslRate;
                    dZbench = dZusl;
                    // 251007 변경함 KJH
                    //dCpu = dZusl / 3;
                    dCpu = Formula.FormulaCp(dUSL, dAvg, dWStdev, "U");
                    dCpk = dCpu;
                    dPuPPM = dPusl * 1000000;
                    dPtPPM = dPuPPM;
                    dPPU = (dUSL - dAvg) / (3 * dTStdev);
                    // 251007 변경함 KJH
                    //if (dUSL < dAvg) //평균이 스펙을 벗어난 경우
                    //{
                    //    dPPk = 0;
                    //}
                    //else
                    //{
                    //    dPPk = dPPU;
                    //}

                    dPPk = dPPU;  // 음수면 음수 그대로

                    dTZusl = Formula.FormulaZ(dUSL, dAvg, dTStdev);
                    dTPusl = Formula.FormulaP(dTZusl, "U");
                    dTPuPPM = dTPusl * 1000000;
                    dTPtPPM = dTPuPPM;

                }
                if (!double.IsNaN(dLSL))
                {
                    dZlsl = Formula.FormulaZ(dLSL, dAvg, dWStdev);
                    dPlsl = Formula.FormulaP(dZlsl, "L");
                    dPlslRate = Math.Abs(dPlsl) * 100;
                    dPtotalRate = dPlslRate;
                    dZbench = Math.Abs(dZlsl);
                    // 251007 변경함 KJH
                    //dCpl = Math.Abs(dZlsl / 3);
                    dCpl = Formula.FormulaCp(dLSL, dAvg, dWStdev, "L");
                    dCpk = dCpl;
                    dPlPPM = dPlsl * 1000000;
                    dPtPPM = dPlPPM;
                    dPPL = (dAvg - dLSL) / (3 * dTStdev);
                    // 251007 변경함 KJH
                    //if (dLSL > dAvg) //평균이 스펙을 벗어난 경우
                    //{
                    //    dPPk = 0;
                    //}
                    //else
                    //{
                    //    dPPk = dPPL;
                    //}

                    dPPk = dPPL;  // 음수면 음수 그대로

                    dTZlsl = Formula.FormulaZ(dAvg, dLSL, dTStdev);
                    dTPlsl = Formula.FormulaP(dTZlsl, "L");
                    dTPlPPM = dTPlsl * 1000000;
                    dTPtPPM = dTPlPPM;
                }

                dCpbench = Formula.FormulaCpbench(dZbench);
                dSigma = Formula.FormulaSigma(dCpbench);
                dCp = dCpk;
                dPT = dPtotalRate;
                dK = double.NaN;
            }
            else
            {
                dZusl = Formula.FormulaZ(dUSL, dAvg, dWStdev);
                dZlsl = Formula.FormulaZ(dAvg, dLSL, dWStdev);
                dPusl = Formula.FormulaP(dZusl, "U");
                dPlsl = Formula.FormulaP(dZlsl, "L");

                dTZusl = Formula.FormulaZ(dUSL, dAvg, dTStdev);
                dTZlsl = Formula.FormulaZ(dAvg, dLSL, dTStdev);
                dTPusl = Formula.FormulaP(dTZusl, "U");
                dTPlsl = Formula.FormulaP(dTZlsl, "L");
                dTPuPPM = dTPusl * 1000000;
                dTPlPPM = dTPlsl * 1000000;
                dTPtPPM = dTPuPPM + dTPlPPM;
                if (dTPtPPM > 1000000)
                    dTPtPPM = 1000000;

                dPuslRate = dPusl * 100;
                dPlslRate = Math.Abs(dPlsl) * 100;
                dPtotalRate = Formula.FormulaPtotal(dPuslRate, dPlslRate);
                dZbench = Formula.FormulaZbench(dPtotalRate / 100);
                dCpu = Formula.FormulaCp(dUSL, dAvg, dWStdev, "U");
                // 251007 변경함 KJH
                //dCpl = Math.Abs(Formula.FormulaCp(dLSL, dAvg, dWStdev, "L"));
                dCpl = Formula.FormulaCp(dLSL, dAvg, dWStdev, "L");

                // 251007 변경함 KJH
                //if (dCpu < 0 || dCpl < 0)
                //{
                //    if (dCpu > 0)
                //    {
                //        dCpk = dCpu;
                //    }
                //    else
                //    {
                //        dCpk = dCpl;
                //    }
                //}
                //else
                //{
                //    dCpk = Formula.FormulaCpk(dCpu, dCpl);
                //}

                // 둘 중 작은 값(음수 허용)
                dCpk = Math.Min(dCpu, dCpl);

                dCpbench = Formula.FormulaCpbench(dZbench);
                dSigma = Formula.FormulaSigma(dCpbench);
                dCp = Formula.FormulaPotentialCp(dUSL, dLSL, dWStdev);
                dPT = dPtotalRate;
                dPuPPM = dPusl * 1000000;
                dPlPPM = dPlsl * 1000000;
                dPtPPM = dPuPPM + dPlPPM;
                if (dPtPPM > 1000000)
                    dPtPPM = 1000000;
                dK = Formula.FormulaK((dUSL + dLSL) / 2, dAvg, dUSL, dLSL);
                dPPU = (dUSL - dAvg) / (3 * dTStdev);
                dPPL = (dAvg - dLSL) / (3 * dTStdev);
                dPp = Math.Abs((dUSL - dLSL)) / (6 * dTStdev);

                // 251007 변경함 KJH
                //if (dUSL < dAvg || dLSL > dAvg) //평균이 스펙을 벗어난 경우
                //{
                //    dPPk = 0;
                //}
                //else
                //{
                //    if (dPPU < 0 || dPPL < 0)
                //    {
                //        if (dPPU > 0)
                //        {
                //            dPPk = dPPU;
                //        }
                //        else
                //        {
                //            dPPk = dPPL;
                //        }
                //    }
                //    else
                //    {
                //        dPPk = Math.Min(dPPU, dPPL);
                //    }
                //}

                dPPk = Math.Min(dPPU, dPPL);
            }
        }
    }   // end of class

}   // end of namespace