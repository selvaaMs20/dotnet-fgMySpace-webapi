using System;
using System.Collections.Generic;
using System.Reflection.Metadata;

namespace FGLIAttendanceApp.Models
{
    public class LeaveModel
    {


    }

    public class EmployeeTimes
    {
        public EmployeeTime EmployeeTime { get; set; }
    }

    public class EmployeeTime
    {
        public string approvalStatus { get; set; }
        public string externalCode { get; set; }
        public string endDate { get; set; }
        public string timeType { get; set; }
        public string startTime { get; set; }
        public string endTime { get; set; }
        public string userId { get; set; }
        public string startDate { get; set; }
        public string loaExpectedReturnDate { get; set; }
    }
    public class EmpTimeAccountBalancess
    {
        public EmpTimeAccountBalance EmpTimeAccountBalance { get; set; }

    }

    public class EmpTimeAccountBalance
    {
        public string balance { get; set; }
        public string timeAccountType { get; set; }
        public string timeAccount { get; set; }
        public string userId { get; set; }
        public string accountClosed { get; set; }
        public string timeUnit { get; set; }

    }
    public class EmpTimeAccountBalances
    {
        public EmpTimeAccountBalance[] EmpTimeAccountBalance { get; set; }

    }

    public class EmpTimeAccountBalancesss
    {
        public EmpTimeAccountBalances EmpTimeAccountBalance { get; set; }
    }

    public class EmployeeTimesss
    {
        public EmployeeTimess EmployeeTime { get; set; }
    }

    public class EmployeeTimess
    {
        public System.Collections.Generic.List<EmployeeTime> EmployeeTime { get; set; }
    }

    public class SFUserId
    {
        public string userId { get; set; }
    }

    public class HolidayAssignment2
    {
        public DateTime date { get; set; }
        public string HolidayCalendar_externalCode { get; set; }
        public string holidayClass { get; set; }
        public string holiday { get; set; }
        public string holidayName { get; set; } 
    }

    public class HolidayAssignments
    {
        public List<HolidayAssignment2> HolidayAssignment { get; set; }
    }

    public class HolidayAssignmentObj
    {
        public HolidayAssignments HolidayAssignment { get; set; }
    }

    public class AttendnaceRegularize
    {
        public string startTime { get; set; }
        public string endTime { get; set; }
        public string regStartDate { get; set; }
        public string regEndDate { get; set; }

    }

    public class EditStatus
    {
        public string @null { get; set; }

    }
    public class Index
    {
        public string @type { get; set; }
        // public string $ { get; set; }

    }
    public class HttpCode
    {
        public string @type { get; set; }
        //public string $ { get; set; }

    }
    public class InlineResults
    {
        public string @type { get; set; }

    }

    public class EmployeeTimeUpsertResponse
    {
        public string key { get; set; }
        public string status { get; set; }
        public EditStatus editStatus { get; set; }
        public string message { get; set; }
        public Index index { get; set; }
        public HttpCode httpCode { get; set; }
        public InlineResults inlineResults { get; set; }

    }

    public class UpsertResponses
    {
        public EmployeeTimeUpsertResponse EmployeeTimeUpsertResponse { get; set; }

    }
    public class LeaveUpsertResponse
    {
        public UpsertResponses UpsertResponses { get; set; }

    }


}
