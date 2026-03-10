using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class AlTblFgEvent
    {
        public int EventId { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Description { get; set; }
        public string ShortDescription { get; set; }
        public string TitleImage { get; set; }
        public string SortOrder { get; set; }
        public Guid EventUniqueId { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
    }
}
