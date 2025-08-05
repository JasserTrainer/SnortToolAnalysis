using System;
using System.Collections.Generic;

namespace SnortToolAnalysis.Models
{
    public partial class Report
    {
        public Report()
        {
            ReportRedords = new HashSet<ReportRedord>();
        }

        public int ReportFileId { get; set; }
        public DateTime? GeneratedReportDate { get; set; }
        public int? SourceFileId { get; set; }

        public virtual SourceFile? SourceFile { get; set; }
        public virtual ICollection<ReportRedord> ReportRedords { get; set; }
    }
}
