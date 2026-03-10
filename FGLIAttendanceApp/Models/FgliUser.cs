using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class FgliUser
    {
        public string UserId { get; set; }
        public int Id { get; set; }
        public string UserName { get; set; }
        public string MobileNumber { get; set; }
        public string BusinessEmail { get; set; }
        public DateTime? Dob { get; set; }
        public string Wfh { get; set; }
        public string Roaming { get; set; }
        public string Location { get; set; }
        public string UserStatus { get; set; }
        public string AccessCode { get; set; }
        public string IsFirstTime { get; set; }
        public string PersonId { get; set; }
        public DateTime? EmploymentStartDate { get; set; }
        public DateTime? EmploymentEndDate { get; set; }
        public DateTime? RecordCreatedDate { get; set; }
        public DateTime? RecordLastModifiedDate { get; set; }
        public string FirstPhotoLocLat { get; set; }
        public string FirstPhotoLocLong { get; set; }
        public int? PhotoIdForSfImage { get; set; }
        public string CognitiveErrorForSfImage { get; set; }
        public string ApiKey { get; set; }
        public string AttendanceCheckinStage { get; set; }
        public string DeviceId { get; set; }
        public string DeviceType { get; set; }
        public int? GenerateOtpAttempts { get; set; }
        public DateTime? LastOtpGeneratedAt { get; set; }
        public DateTime? OtpExpiryDate { get; set; }
        public string FgliCategory { get; set; }
        public string FunctionCode { get; set; }
        public string ManagerUserId { get; set; }
        public string FunctionalManagerUserId { get; set; }
        public string DepartmentCode { get; set; }
        public string SubDepartmentCode { get; set; }
        public int? LoginAttempts { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public string Designation { get; set; }
        public string Address { get; set; }
        public string EmerContName { get; set; }
        public string EmerContRel { get; set; }
        public string EmerContNum { get; set; }
        public string Bloodgrp { get; set; }
        public string EmpDesignation { get; set; }
        public string AssignedWorkModel { get; set; }
    }
}
