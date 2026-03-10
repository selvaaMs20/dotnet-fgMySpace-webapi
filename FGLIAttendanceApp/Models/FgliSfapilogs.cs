using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class FgliSfapilogs
    {
        public int Id { get; set; }
        public DateTime? RequestTime { get; set; }
        public string StatusCode { get; set; }
        public string Method { get; set; }
        public string RequestUri { get; set; }
    }
}
