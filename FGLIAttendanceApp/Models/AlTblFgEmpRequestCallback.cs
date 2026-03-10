using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class AlTblFgEmpRequestCallback
    {
        public int ErcKey { get; set; }
        public string ErcEmpId { get; set; }
        public string ErcName { get; set; }
        public string ErcEmail { get; set; }
        public string ErcContactNo { get; set; }
        public string ErcPan { get; set; }
        public DateTime? ErcDateOfBirth { get; set; }
        public string ErcRequest { get; set; }
        public DateTime? ErcCreatedOn { get; set; }
        public string ErcCreatedBy { get; set; }
        public DateTime? ErcUpdatedOn { get; set; }
        public string ErcUpdatedBy { get; set; }
        public string ErcPreferredDayTime { get; set; }
    }
}
