using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Customer.Framework.Data
{
    public delegate void EventDelegate_RefreshData(DataTable dtSource);

    public class CommonEventHandler
    {
        public event EventDelegate_RefreshData event_freshdata;

        public void RefreshData(DataTable _dtSource)
        {
            event_freshdata(_dtSource);
        }
    }
}
