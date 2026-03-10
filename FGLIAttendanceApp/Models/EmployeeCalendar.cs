using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{

    public class EmployeeCalendar : ErrorResponse
    {
        public List<PresentDate> PresentDates { get; set; }
        public List<AbsentDate> AbsentDates { get; set; }
        public List<RandomDate> WeekOff { get; set; }
        public List<RandomDate> PublicHolidays { get; set; }
    }
    public class PresentDate
    {
        public DateTime? date { get; set; }
        public string? decription { get; set; }
    }

    public class AbsentDate
    {
        public DateTime? date { get; set; }
        public string? decription { get; set; }
    }
    public class RandomDate
    {
        public DateTime? date { get; set; }
        public string? decription { get; set; }
    }

}
