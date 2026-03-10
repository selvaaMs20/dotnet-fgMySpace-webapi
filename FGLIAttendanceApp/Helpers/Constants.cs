using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Helpers
{
    public class Constants
    {
        public static string success = "success";
        public static string failed = "failed";

        public static string AttendanceTimeType = "ATT";
        public static string AttendanceRegularizationTimeType = "ATTR";

        public static string InValidModel = "InValidModel";
        public static string DevEnv = "Development";

        public static string StatusActive = "ACTIVE";
        public static string StatusInActive = "INACTIVE";

        public static int MaxMintuesAllowedToGenerateOTPBeforeLocking = 3;
        public static int MaxAllowedAttempts = 5;
        public static int MaxCoolDownPeriodMinutesLocking = 5;

        public static string iOSAppStoreId = "1475904173"; //Need to change now it's dummy
        public static string appPackageName = "com.fgli.attendance";
        public static string fgLogoCdnurl = "https://futuregenerali.com/logo.png";  //Need to change now it's dummy 
        public const string nonfls = "nonfls";
        public static int InProgress = 1;
        public static int Completed = 2;

        public const string DB = "DB";
        public const string SF = "SF";
        public const string Cognitive = "Cognitive";
        public const string iOS = "iOS";
        public const string Android = "Android";

    }
    public class AttendnaceCheckInStage
    {
        public static string FaceVerifyInitiated = "FACE-VERIFY-INITIATED";
        public static string FaceVerifyFailed = "FACE-VERIFY-FAILED";
        public static string FaceVerified = "FACE-VERFIED";

        public static string AttendanceMarked = "ATTENDANCE-MARKED";
    }
    public class ErrorMessageStatusCode
    {
        public static int SFISSUE = 555;
    }

    public class ErrorMessageKeys
    {
        public static string LoginUserNotFound = "LOGIN-FAILED";
        public static string ValidateOTPFailed = "OTP-FAILED";
        public static string UserInactive = "USER-INACTIVE";
        public static string FaceNotMatched = "FACE-NOT-MATCHED";

        public static string NoFaceDetected = "NO-FACE-DETECTED";
        public static string MultipleFaceDetected = "MULTIPLE-FACE-DETECTED";

        public static string CannotCheckinLeaveApplied = "CANNOT-CHECKIN-LEAVE-APPLIED";
        public static string CannotCheckinAttendanceApplied = "CANNOT-CHECKIN-ATTENDANCE-APPLIED";
        public static string CannotCheckinAttendanceRegularized = "CANNOT-CHECKIN-ATTENDANCE-REGULARIZED";
        public static string UpsertAttendanceMobileError = "UPSERT-ATTENDANCE-MOBILE-ERROR";

        //NEWS MESSAGES
        public static string SFISSUE = "SF-ISSUE";
        public static string SFISSUEAPPROVAL = "SF-ISSUE-APPROVAL";

        public static string UnAuthorizedAttendance = "UN-AUTHORIZED-ATTENDANCE";
        public static string OTPLimitCrossed = "OTP-LIMIT-CROSSED";
        public static string InvalidLogOut = "INVALID-LOGOUT";
        //NEWS MESSAGES

        public static string GenerateOTPError = "GenerateOTPError";
        public static string ValidateOTPError = "ValidateOTPError";

        public static string CreatePersonFaceError = "CreatePersonFaceError";
        public static string DetectVerifyFaceError = "DetectVerifyFaceError";

        public static string MultiCheckInError = "MultiCheckInError";
        public static string NoCheckInError = "NoCheckInError";

        public static string UpsertAttendanceBotError = "UpsertAttendanceBotError";
        public static string UnHandledException = "UnHandledException";

        public static string CheckOutError = "CheckOutError";
        public static string CreateSFPersonFaceError = "CreateSFPersonFaceError";

        public static string SyncPhotoError = "SyncPhotoError";
        public static string SyncPhotoUserNotAvailable = "SyncPhotoUserNotAvailable";
        public static string InvalidData = "InvalidData";
        public static string NoManagerInformationFound = "NO-MANAGER-INFORMATION-FOUND";
        public static string ApprovalActionAlreadyTaken = "APPROVAL-ACTION-TAKEN";

        public static string UnAuthorized = "UnAuthorized";
        public static string NOInformationFound = "NO-INFORMATION-FOUND";

        public static string LoginLimitCrossed = "LOGIN-LIMIT-CROSSED";
    }

    public class Errors
    {
        public static Dictionary<string, ErrorMessage> Messages = new Dictionary<string, ErrorMessage>
        {
            //We can comment it out, once all good in STAGE
            //{ErrorMessageKeys.LoginUserNotFound, new ErrorMessage { Code="Login Failed!", Message="Please enter valid mobile number, email and date of birth"}},
            //{ErrorMessageKeys.ValidateOTPFailed, new ErrorMessage { Code="OTP Verification Failed", Message="Please check the OTP and try again"}},
            //{ErrorMessageKeys.UserInactive, new ErrorMessage { Code="User Inactive", Message="Your account has been disabled. You cannot use this app."}},
            //{ErrorMessageKeys.FaceNotMatched, new ErrorMessage { Code="No Match", Message="Your current photo does not match with the enrolled photo. Please try enrolling your photo again."}},
            //{ErrorMessageKeys.NoFaceDetected, new ErrorMessage { Code="Face not identified", Message="No face has been identified. Upload a better picture or zoom in and take a clearer picture."}},
            //{ErrorMessageKeys.MultipleFaceDetected, new ErrorMessage { Code="Multiple face identified", Message="More than one face has been identified. Upload a selfie only with your face."}},
            //{ErrorMessageKeys.CannotCheckinLeaveApplied, new ErrorMessage { Code="Check-in Failed", Message="You have already applied leave for today. Cancel your leave before marking attendance."}},
            //{ErrorMessageKeys.CannotCheckinAttendanceApplied, new ErrorMessage { Code="Check-in Failed", Message="You have already marked the attendance for today."}},
            //{ErrorMessageKeys.CannotCheckinAttendanceRegularized, new ErrorMessage { Code="Check-in Failed", Message="You have already marked the attendance through regularization for today."}},
            //{ErrorMessageKeys.UpsertAttendanceMobileError, new ErrorMessage { Code="Check-In Failed", Message="Your face is verified. But there is problem in marking your  attendance. Please try again or contact your HR."}},
            //We can comment it out, once all good in STAGEn


            {ErrorMessageKeys.GenerateOTPError, new ErrorMessage { Code="Error", Message="A problem has occurred. Please try again or contact your HR."}},
            {ErrorMessageKeys.ValidateOTPError, new ErrorMessage { Code="Error", Message="A problem has occurred. Please try again or contact your HR."}},
            {ErrorMessageKeys.CreatePersonFaceError, new ErrorMessage { Code="Error", Message="A problem has occurred. Please try again or contact your HR."}},
            {ErrorMessageKeys.DetectVerifyFaceError, new ErrorMessage { Code="Error", Message="A problem has occurred. Please try again or contact your HR."}},
            {ErrorMessageKeys.CreateSFPersonFaceError, new ErrorMessage { Code="Error", Message="A problem has occurred. Please try again or contact your HR."}},
            {ErrorMessageKeys.MultiCheckInError, new ErrorMessage { Code="Error", Message="A problem has occurred. Please try again or contact your HR."}},
            {ErrorMessageKeys.NoCheckInError, new ErrorMessage { Code="Error", Message="A problem has occurred. Please try again or contact your HR."}},
            {ErrorMessageKeys.CheckOutError, new ErrorMessage { Code="Error", Message="A problem has occurred. Please try again or contact your HR."}},
            {ErrorMessageKeys.UpsertAttendanceBotError, new ErrorMessage { Code="Error", Message="A problem has occurred. Please try again or contact your HR."}},
            {ErrorMessageKeys.UnHandledException, new ErrorMessage { Code="Error", Message="A problem has occurred. Please try again or contact your HR."}},
            {ErrorMessageKeys.SyncPhotoError, new ErrorMessage { Code="Error", Message="A problem has occurred. Please try again or contact your HR."}},

            {ErrorMessageKeys.SyncPhotoUserNotAvailable, new ErrorMessage { Code="No data", Message="User data not available in the attendance app."}},
            {ErrorMessageKeys.InvalidData, new ErrorMessage { Code="Invalid data", Message="Invalid input"}},
            {ErrorMessageKeys.UnAuthorized, new ErrorMessage { Code="Unauthorized", Message="You are not authorized to access this information related to this user."}},
        };
    }

    public class ErrorMessage
    {
        public string Code { get; set; }
        public string Message { get; set; }
    }
}
