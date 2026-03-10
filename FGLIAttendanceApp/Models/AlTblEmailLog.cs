using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class AlTblEmailLog
    {
        public long LogKey { get; set; }
        public long? RegKey { get; set; }
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public string Cc { get; set; }
        public string Bcc { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public short? Status { get; set; }
    }
}
