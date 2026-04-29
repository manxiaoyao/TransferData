using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransferData
{
    public class TableItem
    {
        public string Module { get; set; }
        public string TableName { get; set; }
        public string TableDesc { get; set; }
        public int Count { get; set; }
        public string IsSourceSucess { get; set; }

        public string SourceMsg { get; set; }

        public string IsTargetSucess { get; set; }

        public string TargetMsg { get; set; }
    }
}
