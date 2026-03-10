using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Models
{
    public class AttendanceHistory
    {
        public ExternalTimeDataCollection ExternalTimeData { get; set; }
    }

    public class ExternalTimeDataCollection
    {
        public ExternalTimeDatas[] ExternalTimeData { get; set; }
    }

    public class EmployeeTimeHistory
    {
        public EmployeeTimeDataCollection EmployeeTime { get; set; }
    }

    public class EmployeeTimeDataCollection
    {
        public List<ExternalTimeDatas> EmployeeTime { get; set; }
    }

    public class ExternalTimeDatas
    {
        public string cust_SigninIP { get;set; }
        public string hours { get;set; }
        public string externalCode { get;set; }
        public string costCenter { get;set; }
        public string cust_SignoutIP { get;set; }
        public string timeType { get;set; }
        public string userId { get;set; }
        public string cust_Latitude { get;set; }
        public string cust_LocationID { get;set; }
        public DateTime? startTime { get;set; }
        public string cust_Longitude { get;set; }
        public DateTime? endTime { get;set; }
        public DateTime? startDate { get;set; }
        public DateTime? endDate { get;set; }
    }

    public class EmployeeTime1
    {
        public string userId { get; set; }
    }

    public class ExternalTimeData1
    {
        public EmployeeTime1 EmployeeTime { get; set; }
    }


    public class GetAttendanceDetail
    {
        public string cust_SigninIP { get; set; }
        public string hours { get; set; }
        public string externalCode { get; set; }
        public string costCenter { get; set; }
        public string cust_SignoutIP { get; set; }
        public string timeType { get; set; }
        public string userId { get; set; }
        public string userName { get; set; }
        public string cust_Latitude { get; set; }
        public string cust_LocationID { get; set; }
        public string startTime { get; set; }
        public string cust_Longitude { get; set; }
        public string lat_long { get; set; }
        public string location_description { get; set; }
        public string endTime { get; set; }
        public string startDate { get; set; }
        public string business_email { get; set; }
    }

    public class GetAttendanceDetailsFromSF
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string EmailID { get; set; }
    }
}
