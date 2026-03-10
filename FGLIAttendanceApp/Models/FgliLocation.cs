using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class FgliLocation
    {
        public string ExternalCode { get; set; }
        public int Id { get; set; }
        public string CustLatitude { get; set; }
        public string CustLongitude { get; set; }
        public string CreatedBy { get; set; }
        public string CustRadiustoCover { get; set; }
        public DateTime? LastModifiedDateTime { get; set; }
        public string ExternalName { get; set; }
        public string LastModifiedBy { get; set; }
        public DateTime? EffectiveStartDate { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public DateTime? EffectiveEndDate { get; set; }
        public string LocationCity { get; set; }
        public string LocationState { get; set; }
        public string LocationPin { get; set; }
        public string LocationCategory { get; set; }
        public string LocationStatus { get; set; }
        public string LocationAddress { get; set; }
    }
}
