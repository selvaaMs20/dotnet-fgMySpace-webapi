using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class FgliLeaveType
    {
        public int Id { get; set; }
        public string LeavetypeName { get; set; }
        public string LeavetypeCode { get; set; }
        public string LeavetypeShortcode { get; set; }
        public string LeavetypeFullcode { get; set; }
        public string LeavetypeKeyword { get; set; }
        public string LeavetypeLeavebalancecontent { get; set; }
        public string LeavetypeLeaveQnA { get; set; }
    }
}
