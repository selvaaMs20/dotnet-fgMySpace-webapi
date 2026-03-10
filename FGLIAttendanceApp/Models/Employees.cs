using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Models
{
    public class EmployeesCollection
    {
        public ICollection<Employees> Employees { get; set; }
    }

    public class Employees
    {
        public string user_id { get; set; }
        public string user_name { get; set; }
        public string mobile_number { get; set; }
        public string business_email { get; set; }
        public DateTime dob { get; set; }
        public string roaming { get; set; }
        public string wfh { get; set; }
        public string location { get; set; }
        public string user_status { get; set; }
        public string employment_start_date { get; set; }
        public string employment_end_date { get; set; }
        public string record_created_date { get; set; }
        public string record_last_modified_date { get; set; }
        public string photo { get; set; }
        public string fgliCategory { get; set; }
        public string functionCode { get; set; }
        public string manager_userId { get; set; }
        public string functional_manager_userId { get; set; }
        public string departmentCode { get; set; }
        public string subDepartmentCode { get; set; }

        public string Designation { get; set; }

        public string Address { get; set; }
        public string EmerContNum { get; set; }

        public string Bloodgrp { get; set; }
        public string EmerContName { get; set; }
        public string EmerContRel { get; set; }

        public string Emp_Designation { get; set; }
        public string AssignedWorkModel { get; set; }
    }


    public class GetEmployeeRequest
    {
        public string mobile_number { get; set; }
        public string business_email { get; set; }
        public string device_id { get; set; }
        public string device_type { get; set; }
        public DateTime dob { get; set; }
    }


    public class UploadMyPhotos
    {
        public string photo { get; set; }
    }

    public class SyncPhotoInSFRequest
    {
        public SyncPhotoInSFPayLoad Photo { get; set; }
    }
    public class SyncPhotoInSFPayLoad
    {
        public string photoType { get; set; }
        public string userId { get; set; }
        public string photo { get; set; }
        public string photoName { get; set; }
    }
}
