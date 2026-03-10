using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class AlTblFgEventsPhoto
    {
        public int Key { get; set; }
        public string ImagePath { get; set; }
        public string SortOrder { get; set; }
        public Guid? EventUniqueId { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
    }
}
