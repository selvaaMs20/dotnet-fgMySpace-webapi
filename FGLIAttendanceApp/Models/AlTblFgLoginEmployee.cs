using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class AlTblFgLoginEmployee
    {
        public int ElKey { get; set; }
        public string ElUserid { get; set; }
        public DateTime ElDateJoining { get; set; }
        public DateTime ElDob { get; set; }
        public string ElEmailId { get; set; }
        public string ElContactNo { get; set; }
        public string ElPassword { get; set; }
        public DateTime? ElLastLoggedIn { get; set; }
        public DateTime? ElCreatesOn { get; set; }
        public bool? ElIsActive { get; set; }
        public string ElSessionId { get; set; }
    }
}
