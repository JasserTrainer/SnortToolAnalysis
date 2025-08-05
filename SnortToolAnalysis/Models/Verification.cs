using System;
using System.Collections.Generic;

namespace SnortToolAnalysis.Models
{
    public partial class Verification
    {
        public int VerificationCodeid { get; set; }
        public string? Email { get; set; }
        public int? Code { get; set; }
    }
}
