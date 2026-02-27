using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace Solva.Framework.DownloadOnlyWebtoDB
{
    [DataContract]
    public class UpdateInfo
    {
        [DataMember]
        public string FileName { get; set; }

        [DataMember]
        public string Url { get; set; }

        [DataMember]
        public DateTime UpdateDate { get; set; }
    }
}
