using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Models
{
    public class MarkcheckInRequest
    {
        public string LogTraceId { get; set; }
        public ExternalTimeData ExternalTimeData { get; set; }
    }

    public class UserLocationResult
    {
        public bool IsLocated { get; set; }
        public string LocationCode { get; set; }

        public string? Error { get; set; }
    }
    public class GeoCoordinate
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    public class LeaveRequest
    {
        public string startDate { get; set; }
        public string endDate { get; set; }
        public string leaveType { get; set; }

        public string userId { get; set; }

    }
    public class UpsertAttendance
    {
        public ExternalTimeData ExternalTimeData { get; set; }
    }



    public class UpdateSFPhoto
    {
        public string userId { get; set; }
        public string photo { get; set; }

    }
    public class ExternalTimeData
    {
        public string userId { get; set; }
        public string externalCode { get; set; }
        public DateTime? startDate { get; set; }
        public DateTime? startTime { get; set; }
        public DateTime? endTime { get; set; }
        public string timeType { get; set; }
        public string cust_Latitude { get; set; }
        public string cust_LocationID { get; set; }
        public string cust_Longitude { get; set; }
        public string cust_SigninIP { get; set; }
        public string cust_SignoutIP { get; set; }
    }

    public class UpsertAttendanceResponseObject
    {
        public UpsertResponsesObject UpsertResponses { get; set; }
    }

    public class UpsertResponsesObject
    {
        public ExternalTimeDataUpsertResponseObject ExternalTimeDataUpsertResponse { get; set; }
    }
    public class ExternalTimeDataUpsertResponseObject
    {
        public string key { get; set; }
        public string status { get; set; }
    }

    public class MarkCheckoutModel
    {
        public string userId { get; set; }
        public DateTime? startDate { get; set; }
        public DateTime? endTime { get; set; }
    }



    public class GetAttendanceDetails
    {
        public string userId { get; set; }
    }

    public class GenarateOTP
    {
        [Required]
        public string mobile_number { get; set; }
        public string business_email { get; set; }
        public DateTime dob { get; set; }

    }

    public class ValidateOTP
    {
        [Required]
        public string mobile_number { get; set; }

        [Required]
        [MaxLength(6)]
        public string access_code { get; set; }

        public string device_id { get; set; }
        public string device_type { get; set; }

    }


    public class ValidateAccessCode
    {
        public string mobile_number { get; set; }
        public string access_code { get; set; }
        public string business_email { get; set; }
        public string dob { get; set; }
        public string device_id { get; set; }
        public string device_type { get; set; }
        public string fcm_device_code { get; set; }

    }

    public class DetectFirstTimeUser
    {
        public string mobile_number { get; set; }
    }

    public class UpdatePersonId
    {
        public string person_id { get; set; }
        public string user_id { get; set; }
    }

    public partial class TempFgliUpsertAttendance
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string ExternalCode { get; set; }
        public String StartDate { get; set; }
        public String StartTime { get; set; }
        public String EndTime { get; set; }
        public string TimeType { get; set; }
        public string CustLatitude { get; set; }
        public string CustLocationId { get; set; }
        public string CustLongitude { get; set; }
        public string CustSigninIp { get; set; }
        public string CustSignoutIp { get; set; }
    }

    public class ApproveCheckInRequest
    {
        public string userId { get; set; }
        public string status { get; set; }
        public int tempId { get; set; }

        public string reasons { get; set; }

    }

    public class UserDetails
    {
        public string userId { get; set; }
        public string managerId { get; set; }
        public string  userName { get; set; }

        public string mail { get; set; }

        public string manUserName { get; set; }

    }
}
