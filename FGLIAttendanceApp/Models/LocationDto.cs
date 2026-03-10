using System;

namespace FGLIAttendanceApp.Models
{
    public class LocationDto
    {
        public string? locationCode { get; set; }
        public DateTime? startDate { get; set; }
        public DateTime? endDate { get; set; }
        public string? locationName { get; set; }
        public string? locationCity { get; set; }
        public string? locationState { get; set; }
        public string? locationPinCode { get; set; }
        public string? locationLatitude { get; set; }
        public string? locationLongitude { get; set; }
        public int? allowedRadius { get; set; }
        public string? locationCategory { get; set; }
        public string? LocationStatus { get; set; }
        public string? LocationAddress { get; set; }
    }
}
