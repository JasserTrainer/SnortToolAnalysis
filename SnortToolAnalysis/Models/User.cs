using System;
using System.Collections.Generic;

namespace SnortToolAnalysis.Models
{
    public partial class User
    {
        public User()
        {
            SourceFiles = new HashSet<SourceFile>();
        }

        public int UserId { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public bool? IsLoggedIn { get; set; }
        public string? Key { get; set; }
        public string? Iv { get; set; }
        public bool? IsVerified { get; set; }

        public virtual ICollection<SourceFile> SourceFiles { get; set; }
    }
}
