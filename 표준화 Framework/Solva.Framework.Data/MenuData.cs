using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Solva.Framework.Data
{
    public class MenuData
    {
        private string menuID;
        private string order;
        private string pMenuID;
        private string menuName;
        private string query_Yn;
        private string save_Yn;
        private string delete_Yn;
        private string down_Yn;
        private string upload_Yn;
        private string print_Yn;

        public string MenuID
        {
            get { return menuID; }
            set { menuID = value; }
        }

        public string Order
        {
            get { return order; }
            set { order = value; }
        }

        public string PMenuID
        {
            get { return pMenuID; }
            set { pMenuID = value; }
        }

        public string MenuName
        {
            get { return menuName; }
            set { menuName = value; }
        }

        public string Query_Yn
        {
            get { return query_Yn; }
            set { query_Yn = value; }
        }

        public string Save_Yn
        {
            get { return save_Yn; }
            set { save_Yn = value; }
        }

        public string Delete_Yn
        {
            get { return delete_Yn; }
            set { delete_Yn = value; }
        }

        public string Down_Yn
        {
            get { return down_Yn; }
            set { down_Yn = value; }
        }

        public string Upload_Yn
        {
            get { return upload_Yn; }
            set { upload_Yn = value; }
        }

        public string Print_Yn
        {
            get { return print_Yn; }
            set { print_Yn = value; }
        }

    }   // end of class

}   // end of namesapce
