using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Models
{
    public class LogSFAPIResponse
    {
        public string status_code { get; set; }
        public string method { get; set; }
        public string request_uri { get; set; }
    }
}
