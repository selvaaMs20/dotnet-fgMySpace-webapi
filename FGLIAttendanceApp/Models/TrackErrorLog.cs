using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class TrackErrorLog
    {
        public int Id { get; set; }
        public string ErrorType { get; set; }
        public DateTime? CreatedTimestamp { get; set; }
        public int? Status { get; set; }
        public string ErrorMessage { get; set; }
    }
}
