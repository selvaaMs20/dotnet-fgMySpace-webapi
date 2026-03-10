using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class FgliUpsertAttendanceBackUp
    {
        public string UserId { get; set; }
        public string ExternalCode { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string TimeType { get; set; }
        public string CustLatitude { get; set; }
        public string CustLocationId { get; set; }
        public string CustLongitude { get; set; }
        public string CustSigninIp { get; set; }
        public string CustSignoutIp { get; set; }
        public bool? SyncedWithSf { get; set; }
        public bool? CheckedOutManually { get; set; }
        public bool? RequestFromMobileApp { get; set; }
        public int? Id { get; set; }
    }
}
