using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
//    public partial class FgliUsers
//    {
//        public string UserId { get; set; }
//        public int Id { get; set; }
//        public string UserName { get; set; }
//        public string MobileNumber { get; set; }
//        public string BusinessEmail { get; set; }
//        public DateTime? Dob { get; set; }
//        public string Wfh { get; set; }
//        public string Roaming { get; set; }
//        public string Location { get; set; }
//        public string UserStatus { get; set; }
//        public string AccessCode { get; set; }
//        public string IsFirstTime { get; set; }
//        public string PersonId { get; set; }
//        public DateTime? EmploymentStartDate { get; set; }
//        public DateTime? EmploymentEndDate { get; set; }
//        public DateTime? RecordCreatedDate { get; set; }
//        public DateTime? RecordLastModifiedDate { get; set; }
//        public string FirstPhotoLocLat { get; set; }
//        public string FirstPhotoLocLong { get; set; }
//        public int? PhotoIdForSfImage { get; set; }
//        public string CognitiveErrorForSfImage { get; set; }
//        public string ApiKey { get; set; }
//        public string AttendanceCheckinStage { get; set; }
//        public string DeviceId { get; set; }
//        public string DeviceType { get; set; }
//        public int? GenerateOtpAttempts { get; set; }
//        public DateTime? LastOtpGeneratedAt { get; set; }
//        public DateTime? OtpExpiryDate { get; set; }
//        public string FgliCategory { get; set; }
//        public string FunctionCode { get; set; }
//        public string ManagerUserId { get; set; }
//        public string FunctionalManagerUserId { get; set; }
//        public string DepartmentCode { get; set; }
//        public string SubDepartmentCode { get; set; }
//        public int? LoginAttempts { get; set; }
//        public DateTime? LastLoginAt { get; set; }


//        public string Designation { get; set; }

//        public string Address { get; set; }
//        public string EmerContNum { get; set; }

//        public string Bloodgrp { get; set; }
//        public string EmerContName { get; set; }
//        public string EmerContRel { get; set; }

//        public string Emp_Designation { get; set; }
//        public string AssignedWorkModel { get; set; }
//    }

public class csvUser
{
    public string user_id { get; set; }
    public string mobile_num { get; set; }
    public string business_email { get; set; }
    public DateTime dob { get; set; }
    public string user_status { get; set; }
    public DateTime employment_start_date { get; set; }
    public DateTime employment_end_date { get; set; }
    public string fgli_category { get; set; }
    public string functionCode { get; set; }
    public string manager_userID { get; set; }
    public string functional_manager_userID { get; set; }
    public string departmentCode { get; set; }
    public string subDepartmentCode { get; set; }

    public string Designation { get; set; }

    public string Address { get; set; }
    public string EmerContNum { get; set; }

    public string Bloodgrp { get; set; }
    public string EmerContName { get; set; }
    public string EmerContRel { get; set; }

    public string Emp_Designation { get; set; }

}
}
