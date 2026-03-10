using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class AlTblFgAuthLog
    {
        public int AlKey { get; set; }
        public string AlAuthInfo { get; set; }
        public DateTime? AlDatetime { get; set; }
    }
}
