namespace FGLIAttendanceApp.Models
{
    public class Constants
    {
    }

    public static class Message_Content
    {
        public const string ActionNotAvailable = "Sorry, Action not available.";
        public const string NoResponse = "No response";

        public const string UserNotFound = "User not found.";

        public const string LeaveEmpty = "No such applied leave records found.";
        public const string LeaveBalanceEmpty = "No leave balance records found.";
        public const string LeaveTypeEmpty = "No leave type found.";

        public const string LeaveCasualQnA = "Do you want to apply casual leave?";
        public const string LeaveSickQnA = "Do you want to apply sick leave?";
        public const string LeavePrivilegeQnA = "Do you want to apply privilege leave?";

        public const string LeaveNoBalance = "You dont have enough leave balance";
        public const string LeaveBalance_SL = "Sick leave balance is ";
        public const string LeaveBalance_PL = "Privilege leave balance is ";
        public const string LeaveBalance_CL = "Casual leave balance is ";

        public const string LeaveCancel_Success = "Leave cancelled successfully.";

        public const string LeaveRequest_ExistError = "Already you have applied leave on that date. Please choose different date";
        public const string LeaveRequest_Success = "Leave applied successfully.";
        public const string LeaveRequest_DateError = "Please select correct date.";
        public const string LeaveRequest_NoDateError = "Please select start date and end date.";
        public const string LeaveRequest_AttendanceEnrolled = "Already you have enrolled for attendance.";
        public const string LeaveRequest_AttendanceRegularize = "Already you have requested for attendance regularization.";

        public const string AttendanceReportEmpty = "Attendance Reports is Empty";
        public const string AttendanceRegularizationEmpty = "Attendance Regularization is Empty";

        public const string AttendnaceRegularize_Enrolled = "Already you have enrolled your attendance.";
        public const string AttendnaceRegularize_LeaveApplied = "Already you have applied leave on that date.";
        public const string AttendnaceRegularize_ExistError = "Already your attendance has been requested for regularization.";
        public const string AttendnaceRegularize_AdminError = "Please contact your admin";
        public const string AttendnaceRegularize_Success = "Attendance Regularization request has been raised successfully.";
        public const string AttendnaceRegularize_Success_Alternate = "Attendance Regularization request has been raised for remaining dates successfully.";
        public const string AttendnaceRegularize_Empty = "Attendance history is empty.Please check with admin.";
        public const string AttendnaceRegularize_DateError = "Please select correct date & time.";
        public const string AttendnaceRegularize_NoDateError = "Please fill start & end time";
        public const string AttendnaceRegularize_HolidayError = "Selected date is holiday";

        public const string HolidaysEmpty = "Holiday is Empty";
        public const string NationalIDEmpty = "National ID is Empty";
        public const string RecurringPayEmpty = "Recurring Pay is Empty";

        public const string InActiveUser = "InActive User";

        public const string Welcome_Content = "Welcome to FG MySpace.";

        public const string ITRequestQnA = "Do you want to redirect to IT Buddy bot?";
    }

    public class AttendanceRegularize_Constants
    {
        public const string RegStartDate_Id = "regStartDate";
        public const string RegEndDate_Id = "regEndDate";
        public const string EndTime_Id = "endTime";
        public const string RegularizeAttendance = "regularizeAttendance";

        public static string AttendanceRegularize_Type = "ATTR1";
        public static string Attendance_Type = "ATT";
    }

    public static class Leave_Status
    {
        public static string LeaveStatus_Pending = "pending";
        public static string LeaveStatus_Cancel = "cancelled";
    }

    public class Error_Constants
    {
        public const string Error_Name = "error";
    }

    public static class SFResponse_KeyWord
    {
        public static string SFResponse_OK = "OK";
        public static string SFResponse_ERROR = "ERROR";
    }

    public class DateFormat_Constants
    {
        public const string APIDate_Format = "{0:yyyy-MM-dd}";
        public const string Date_Format = "yyyy-MM-dd";
        public const string AdaptiveDate_Format = "dd-MM-yyyy";

        public const string Time_Format = "T00:00:00.000";
        public const string EmployeeStartTime_Format = "T09:00:00";
        public const string EmployeeEndTime_Format = "T18:30:00";
    }
}
