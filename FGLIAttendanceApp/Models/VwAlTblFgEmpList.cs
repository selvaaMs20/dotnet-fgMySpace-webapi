using System;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public partial class VwAlTblFgEmpList
    {
        public int ElKey { get; set; }
        public string ElEmpId { get; set; }
        public string ElFormalName { get; set; }
        public DateTime? ElHireDate { get; set; }
        public DateTime? ElRelievingDate { get; set; }
        public string ElFirstName { get; set; }
        public string ElMiddleName { get; set; }
        public string ElLastName { get; set; }
        public DateTime? ElDateOfBirth { get; set; }
        public string ElBusinessPhone { get; set; }
        public string ElEmailAddress { get; set; }
        public string ElDesignation { get; set; }
        public string ElFunction { get; set; }
        public string ElDepartment { get; set; }
        public string ElSubDepartment { get; set; }
        public DateTime ElUploadDate { get; set; }
        public string ElFunctionName { get; set; }
        public string ElDepartmentName { get; set; }
        public string ElSubDepartmentName { get; set; }
        public string ElLocation { get; set; }
        public string ElState { get; set; }
        public string ElEmployeeStatus { get; set; }
        public string ElExitType { get; set; }
        public string ElPan { get; set; }
        public string ElBusinessEmail { get; set; }
        public int IsRegistered { get; set; }
    }
}
