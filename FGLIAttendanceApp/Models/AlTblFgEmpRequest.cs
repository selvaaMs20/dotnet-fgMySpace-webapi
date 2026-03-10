using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class AlTblFgEmpRequest
    {
        public int ErKey { get; set; }
        public string ErDocumentName { get; set; }
        public string ErDocumentPeriod { get; set; }
        public string ErAddInfo { get; set; }
        public string ErUserName { get; set; }
        public DateTime? ErDatetime { get; set; }
        public DateTime? ErUpdatedOn { get; set; }
        public string ErUpdatedBy { get; set; }
        public string ErResponse { get; set; }
        public bool? ErIsResponded { get; set; }
        public bool? ErIsClosed { get; set; }
        public string ErAttachmentPath { get; set; }
    }
}
