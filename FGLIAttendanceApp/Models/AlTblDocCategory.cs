using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class AlTblDocCategory
    {
        public int ErCatId { get; set; }
        public string ErCatName { get; set; }
        public string ErCreatedBy { get; set; }
        public DateTime? ErCreatedOn { get; set; }
    }
}
