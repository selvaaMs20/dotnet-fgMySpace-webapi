using FGLIAttendanceApp.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Helpers
{
    public interface IUserService
    {
        APIUser Authenticate(string username, string password);
        //Task<IEnumerable<APIUser>> GetAll();
    }

    public class UserService : IUserService
    {
        private readonly List<APIUser> _apiUserList;
        // users hardcoded for simplicity, store in a db with hashed passwords in production applications
        public UserService(IOptions<List<APIUser>> apiUserSetting)
        {
            _apiUserList = apiUserSetting.Value;
        }

        public APIUser Authenticate(string username, string password)
        {
            var user = _apiUserList.SingleOrDefault(x => x.Username == username && x.Password == password);

            string str =JsonConvert.SerializeObject(_apiUserList);
            // return null if user not found
            if (user == null)
                return null;

            // authentication successful so return user details without password
            return user;
        }

        //public async Task<IEnumerable<APIUser>> GetAll()
        //{
        //    return await Task.Run(() => _apiUserList.WithoutPasswords());
        //}
    }
}
