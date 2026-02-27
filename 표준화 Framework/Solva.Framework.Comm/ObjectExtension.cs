using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Solva.Framework.Comm
{
    public static class ObjectExtension
    {
        public static T JsonClone<T>(this T obj)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(Newtonsoft.Json.JsonConvert.SerializeObject(obj));
        }
    }
}
