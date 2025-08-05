using System;
using System.Collections.Generic;

namespace SnortToolAnalysis.Models
{
    public partial class Record
    {
        public int RecordId { get; set; }
        public string? SourceIp { get; set; }
        public string? DestintationIp { get; set; }
        public string? Protocol { get; set; }
        public int? SourceFileId { get; set; }
        public bool? Ipv6 { get; set; }
        public bool? Ipv4 { get; set; }
        public string? Date { get; set; }

        public virtual SourceFile? SourceFile { get; set; }
    }
}
