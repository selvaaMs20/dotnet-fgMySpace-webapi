using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class AlTblFgBackUser
    {
        public int BuKey { get; set; }
        public string BuUserId { get; set; }
        public string BuPassword { get; set; }
        public bool? BuStatus { get; set; }
        public DateTime? BuLastLoggedOn { get; set; }
        public DateTime? BuCreatedOn { get; set; }
    }
}
