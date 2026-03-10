using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Models
{
    public class EmployeeTermination
    {
        public EmplTerminationCollection EmpTermination { get; set; }
    }

    public class EmplTerminationCollection
    {
        public IEnumerable<EmplTermination> EmpTermination { get; set; }
    }

    public class EmplTermination
    {
        public string user_id { get;set; }
    }


}
