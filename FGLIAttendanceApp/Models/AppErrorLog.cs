using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class AppErrorLog
    {
        public int ErrorId { get; set; }
        public string Error { get; set; }
        public string StackTrace { get; set; }
        public string DeviceParameters { get; set; }
        public string ApplicationParameters { get; set; }
        public string CustomParameters { get; set; }
        public DateTime? DateTime { get; set; }
    }
}
