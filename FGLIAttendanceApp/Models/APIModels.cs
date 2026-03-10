using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Models
{

    public class UpsertResp :ErrorResponse
    {
        public string res { get; set; }
    }
    public class RegularizationReq
    {
        public string startDate { get; set; }
        public string endDate { get; set; }
        public  string RegType { get; set; }

        public string userId { get; set; }
    }

    public class RegListResponse : ErrorResponse
    {
        public List<object> RegList { get; set; }

        public string respDescription { get; set; }
    }


    public class UserProfileResponse : ErrorResponse
    {
        public string userName { get; set; }
        public string eMPID { get; set; }
        public string mob { get; set; }
        public string dOB { get; set; }
        public string emailID { get; set; }
        public string bloodgrp { get; set; }
        public string emerContName { get; set; }
        public string emerContRel { get; set; }
        public string emerContNum { get; set; }
        public string designation { get; set; }
        public string doj { get; set; }
        public string address { get; set; }
    }

    public class LeaveBalanceResponse : ErrorResponse
    {
        public List<LeaveBalanceList> LeaveBalList { get; set; }
    }

    public class LeaveBalanceList
    {
        public string LeaveType { get; set; }
        public string LeaveBalance { get; set; }
    }
    public class APIResponse : ErrorResponse
    {

    }

    public class MarkCheckInResponse : ErrorResponse
    {
        public bool IsApprovalReq{ get; set; }
    }
    public class TempAttendanceForApprovalResponse : ErrorResponse
    {
        public FgliUpsertAttendanceTemp attendanceTemp { get; set; }
        public FgliUser user { get; set; }
    }
    public class MarkCheckOutResponse : ErrorResponse
    {

    }
    public class LogOutAppResponse : ErrorResponse
    {

    }
    public class GenerateOTPResponse : ErrorResponse
    {

    }
    public class ManageNotificationLogs : ErrorResponse
    {

    }

    public class ValidateOTPResponse : ErrorResponse
    {
        public TempFgliUsers UserInfo { get; set; }
        public List<FgliLocation> Locations { get; set; }
        public List<FgliUserPhoto> Photos { get; set; }

        //public FgliLeaveBalance LeaveBalance { get; set; }

       // public FgliCalendar Calendar { get; set; }
    }
    public class TempFgliUsers : FgliUser
    {
        public bool MarkedAttendanceForToday { get; set; }
        public bool CheckedOutManuallyForToday { get; set; }
        public string CheckedInLocation { get; set; }
        public bool EligibleForManagerApproval { get; set; }
    }

    public class GetPersonImageRequest
    {
        public string UserId { get; set; }
        public string PersistentFaceId { get; set; }
    }

    public class GetAtnHistoryRequest
    {
        public string UserId { get; set; }
        public string FromDttm { get; set; }
        public string ToDttm { get; set; }
    }

    public class ErrorResponse
    {
        public ErrorObject Error { get; set; }
    }

    public class ErrorObject
    {
        private int? _statusCode;
        private string _code = string.Empty;
        private string _message = string.Empty;

        public ErrorObject(string code, string message, int? statusCode = 0)
        {
            _code = code;
            _message = message;
            _statusCode = statusCode;
        }

        public ErrorObject()
        {
        }

        public int? StatusCode { get { return _statusCode; } set { _statusCode = value; } }
        public string Code { get { return _code; } set { _code = value; } }
        public string Message { get { return _message; } set { _message = value; } }
    }

    public class MobileErrorLog : GetEmployeeRequest
    {
        public string error { get; set; }
        public string stackTrace { get; set; }
        public DeviceParameters deviceParameters { get; set; }
        public ApplicationParameters applicationParameters { get; set; }
        public CustomParameters customParameters { get; set; }
        public DateTime dateTime { get; set; }
    }
    public class DeviceParameters
    {
        public string id { get; set; }
        public string androidId { get; set; }
        public string board { get; set; }
        public string bootloader { get; set; }
        public string brand { get; set; }
        public string device { get; set; }
        public string display { get; set; }
        public string fingerprint { get; set; }
        public string hardware { get; set; }
        public string host { get; set; }
        public bool isPsychicalDevice { get; set; }
        public string manufacturer { get; set; }
        public string model { get; set; }
        public string product { get; set; }
        public string tags { get; set; }
        public string type { get; set; }
        public string versionBaseOs { get; set; }
        public string versionCodename { get; set; }
        public string versionIncremental { get; set; }
        public int versionPreviewSdk { get; set; }
        public string versionRelase { get; set; }
        public int versionSdk { get; set; }
        public string versionSecurityPatch { get; set; }
    }

    public class ApplicationParameters
    {
        public string version { get; set; }
        public string appName { get; set; }
        public string buildNumber { get; set; }
        public string packageName { get; set; }
        public string environment { get; set; }
    }

    public class CustomParameters
    {
    }

    public class EmailSettings
    {
        public string FromEmail { get; set; }
        public string FromEmailDisplayName { get; set; }
        public string FromEmailPaswword { get; set; }
        public string WelcomeMailSubject { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public string AppDownloadLink { get; set; }
        public string ApprovalEmailLinkSubject { get; set; }
        public string ApprovalLinkMessage { get; set; }
        public string SenderName { get; set; }
        public string ApproverEmail { get; set; }

        public string ExpiryEmailLinkSubject { get; set; }
    }

    public class SystemBusyEmailSettings
    {
        public string EmailId { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public bool UseSSL { get; set; }
    }
    public class EmailData
    {
        public string EmailToId { get; set; }
        public string EmailToName { get; set; }
        public string EmailSubject { get; set; }
        public string EmailBody { get; set; }
    }

    public class SMSSettings
    {
        public string Feedid { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Senderid { get; set; }
        public string APIUri { get; set; }
    }

    public class FireBaseSettings
    {
        public string ServerKey { get; set; }
        public string ServerId { get; set; }
        public string DLinkApiEndpoint { get; set; }
        public AndroidInfo Android { get; set; }
        public iOS iOS { get; set; }
        public string ApiKey { get; set; }
        public string DeepLinkDomain { get; set; }


    }
    public class AndroidInfo
    {
        public string PackageName { get; set; }
        public string ServerId { get; set; }
    }
    public class iOS
    {
        public string BundleId { get; set; }
        public string AppStoreId { get; set; }
    }
    public class DynamicLinkResponse
    {
        public string shortLink { get; set; }
    }

    public class SyncPhotoResponse : ErrorResponse
    {

    }
    public class AuthenticateModel
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }

    public class APIUser
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class SFAPIBotRequest
    {
        public string Url { get; set; }
        public string PostBody { get; set; }
    }

    public class AzureKeyVaultSetting
    {
        public string ClientSecret { get; set; }
        public string ClientId { get; set; }
    }


    public class FgliLeaveBalance : ErrorResponse
    {

        //public string casualleave { get; set; }
        //public string encashmentLeave { get; set; }
        //public string sickLeave { get; set; }
        public List<string> balance { get; set; }

    }
   public class HolidayResponse : ErrorResponse
    {
        public HolidayAssignmentObj holidayAssignmentObj { get; set; }
    }





}
