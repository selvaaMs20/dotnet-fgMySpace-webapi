using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class TmpMsXxFgliUserPhotos1
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string ImageUrl { get; set; }
        public string PersistentFaceId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool? SyncedWithSf { get; set; }
    }
}
