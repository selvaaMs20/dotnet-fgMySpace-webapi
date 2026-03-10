using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Models
{
    public class CustomerLocation
    {
        public CustLocation1Collection cust_LocationBranch { get; set; }
    }

    public class CustLocation1Collection
    {
        public IList<CustLocation1> cust_LocationBranch { get; set; }
    }


    public class CustLocation1
    {
        public string cust_Latitude { get; set; }
        public DateTime lastModifiedDateTime { get; set; }
        public string externalCode { get; set; }
        public string createdBy { get; set; }
        public string cust_RadiustoCover { get; set; }
        public string externalName { get; set; }
        public string lastModifiedBy { get; set; }
        public DateTime effectiveStartDate { get; set; }
        public DateTime createdDateTime { get; set; }
        public string cust_Longitude { get; set; }
    }

   
   
}
