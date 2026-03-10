using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class AlTblFgAuditLog
    {
        public int AlKey { get; set; }
        public string AlDocumentType { get; set; }
        public string AlDocumentDetails { get; set; }
        public DateTime? AlDownloadDate { get; set; }
        public string AlDownloadedBy { get; set; }
        public string AlDownloadedFor { get; set; }
    }
}
