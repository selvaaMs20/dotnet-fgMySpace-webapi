using System;

namespace FGLIAttendanceApp.Models
{
    public class ActiveUsersDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string MobileNumber { get; set; }
        public string BusinessEmail { get; set; }
        public string UserStatus { get; set; }
        public DateTime? EmploymentStartDate { get; set; }
        public DateTime? EmploymentEndDate { get; set; }
        public string AssignedWorkModel { get; set; }
        public string Location { get; set; }
        public string DeviceType { get; set; }
        public string FgliCategory { get; set; }
        public string ManagerUserId { get; set; }
        public string EmpDesignation { get; set; }
        public string Address { get; set; }
    }
}
