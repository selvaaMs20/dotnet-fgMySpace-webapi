using FGLIAttendanceApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace FGLIAttendanceApp.Helpers
{
    public static class ExtensionMethods
    {
        public static IEnumerable<APIUser> WithoutPasswords(this IEnumerable<APIUser> users)
        {
            return users.Select(x => x.WithoutPassword());
        }

        public static APIUser WithoutPassword(this APIUser user)
        {
            user.Password = null;
            return user;
        }
    }
}
