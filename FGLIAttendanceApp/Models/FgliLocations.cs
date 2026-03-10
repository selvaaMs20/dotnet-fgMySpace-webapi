using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class FgliLocations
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
    }
}
