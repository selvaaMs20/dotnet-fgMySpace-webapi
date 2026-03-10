using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class AlTblErrorLog
    {
        public long ErrorLogKey { get; set; }
        public string ErrorUserDesc { get; set; }
        public string ExceptionMessage { get; set; }
        public string StackTrace { get; set; }
        public string ClassName { get; set; }
        public string MethodName { get; set; }
        public string LayerCode { get; set; }
        public DateTime ErrorDateTime { get; set; }
        public string UserKey { get; set; }
    }
}
