using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Models
{
    public class SFInterfaceSettings
    {
        public string Endpoint { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }

        public string EmplTermination { get; set; }
        public string AttenHistory { get; set; }
        public string UpsertAttendance { get; set; }
        public string UpdateSFPhoto{ get; set; }
        public string Locations { get; set; }
        public string AttenRegular { get; set; }
        public string AttenValidate { get; set; }
        public int LeaveBackupOfErrorLogInDays { get; set; }
        public int LeaveBackupOfUpsertAttendanceInDays { get; set; }

        public string LeaveBalance { get; set; }

        public string Holidays { get; set; }
        public string UpserLeaveReq { get; set; }

        public string AllLeaves { get; set; }
    }
}
