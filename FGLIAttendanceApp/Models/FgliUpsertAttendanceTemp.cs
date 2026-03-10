using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class FgliUpsertAttendanceTemp
    {
        public int Id { get; set; }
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
        public string ActionTakenBy { get; set; }
        public string Status { get; set; }
        public bool? IsApprovalReq { get; set; }
        public DateTime? ActionTakenOn { get; set; }
        public string ActionTakenByUserId { get; set; }
        public string Reasons { get; set; }
        public string WorkAssignedModel { get; set; }
        public string LocationCode { get; set; }
    }
}
