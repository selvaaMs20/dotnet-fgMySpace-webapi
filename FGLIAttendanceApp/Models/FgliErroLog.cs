using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class FgliErroLog
    {
        public int Id { get; set; }
        public DateTime? LogTime { get; set; }
        public string ErrorMessage { get; set; }
        public string StackTrace { get; set; }
        public string LogTraceId { get; set; }
        public string Payload { get; set; }
    }
}
