using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class FgliUserDevice
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string DeviceId { get; set; }
        public string ApiKey { get; set; }
        public string DeviceType { get; set; }
        public string DeviceModel { get; set; }
        public string FcmToken { get; set; }
    }
}
