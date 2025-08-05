using System;
using System.Collections.Generic;

namespace SnortToolAnalysis.Models
{
    public partial class SourceFile
    {
        public SourceFile()
        {
            Records = new HashSet<Record>();
            Reports = new HashSet<Report>();
        }

        public int SourceFileId { get; set; }
        public string? SourceFilePath { get; set; }
        public DateTime? AddDate { get; set; }
        public string? Resona { get; set; }
        public int? UserId { get; set; }
        public string? Title { get; set; }

        public virtual User? User { get; set; }
        public virtual ICollection<Record> Records { get; set; }
        public virtual ICollection<Report> Reports { get; set; }
    }
}
