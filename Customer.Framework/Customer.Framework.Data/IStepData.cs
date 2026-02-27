using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Customer.Framework.Data
{
    public interface IStepData
    {
        void CopyData(DataTable _dtStepData);
        void ClearOneData(string strInsp);
    }
}
