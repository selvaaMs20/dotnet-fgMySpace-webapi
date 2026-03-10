using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class AlTblEmailSmsContent
    {
        public int EmailKey { get; set; }
        public string ServiceType { get; set; }
        public string EmailTo { get; set; }
        public string EmailCc { get; set; }
        public string EmailBcc { get; set; }
        public string EmailSubject { get; set; }
        public string EmailBody { get; set; }
        public string Smsbody { get; set; }
        public bool InUse { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
