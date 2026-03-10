using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class FgliSubDepartmentCode
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string SubDepartment { get; set; }
        public string CreatedBy { get; set; }
        public string LastModifiedBy { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public DateTime? LastModifiedDateTime { get; set; }
        public bool? IsActive { get; set; }
    }
}
