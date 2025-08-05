using System;
using System.Collections.Generic;

namespace SnortToolAnalysis.Models
{
    public partial class ReportRedord
    {
        public int ReportRecordId { get; set; }
        public string? SourceIp { get; set; }
        public string? DestintationIp { get; set; }
        public string? Protocol { get; set; }
        public int? Count { get; set; }
        public double? HitsAvg { get; set; }
        public string? Note { get; set; }
        public int ReportId { get; set; }

        public virtual Report Report { get; set; } = null!;
    }
}
