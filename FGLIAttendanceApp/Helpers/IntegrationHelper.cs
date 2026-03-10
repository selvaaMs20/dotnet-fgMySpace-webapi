using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using FGLIAttendanceApp.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Collections;
using Microsoft.Extensions.Options;
using FGLIAttendanceApp.Interfaces;
using System.IO;
using System.Security.Cryptography;
using System.Globalization;
using Azure;

namespace FGLIAttendanceApp.Helpers
{
    public class IntegrationHelper
    {
        private readonly AppRemoteConfig _appRemoteConfig;
        private readonly SFInterfaceSettings _sfInterfaceSettings;
        private readonly ICognitiveHelper _iCognitiveHelper;
        private readonly APIErrorHelper _aPIErrorHelper;
        private readonly SFInterfaceHelper _sfInterfaceHelper;
        private readonly FireBaseSettings _fireBaseSettings;
        private readonly EmailSettings _emailSettings;
        private readonly SMSSettings _smsSettings;

        FGDBContext context;
        string _sfInterfaceCredentials = string.Empty;
        string _environment = string.Empty;

        public IntegrationHelper(FGDBContext db, IOptions<SFInterfaceSettings> sfInterfaceSettings, ICognitiveHelper iCognitiveHelper,
            APIErrorHelper aPIErrorHelper, IOptions<FireBaseSettings> fireBaseSettings, IOptions<EmailSettings> emailSettings,
             IOptions<SMSSettings> smsSettings, IOptions<AppRemoteConfig> remoteConfigSettings, SFInterfaceHelper sfInterfaceHelper)
        {
            context = db;
            _sfInterfaceSettings = sfInterfaceSettings.Value;
            _iCognitiveHelper = iCognitiveHelper;
            _aPIErrorHelper = aPIErrorHelper;
            _sfInterfaceHelper = sfInterfaceHelper;
            _fireBaseSettings = fireBaseSettings.Value;
            _emailSettings = emailSettings.Value;
            _smsSettings = smsSettings.Value;
            _appRemoteConfig = remoteConfigSettings.Value;
            _sfInterfaceCredentials = $"{_sfInterfaceSettings.UserName}:{_sfInterfaceSettings.Password}";

            _environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        }

        public void CreateErrorLogs(string ErrorMessage, string StackTrace, string payload,string logId = "")
        {
            _aPIErrorHelper.CreateErrorLogs(ErrorMessage, StackTrace, payload, logId);
        }
        public void CreateBotErrorLogs(FgliBotErroLogs error)
        {
            _aPIErrorHelper.CreateBotErrorLogs(error.ErrorMessage, error.StackTrace);
        }

        public ErrorObject getCustomErrorObject(string errorMessageKey)
        {
            return _aPIErrorHelper.getCustomErrorObject(errorMessageKey);
        }

        public void CreateAppErrorLogs(MobileErrorLog mobileErrorLog)
        {
            try
            {
                AppErrorLog appErrorLog = new AppErrorLog();
                appErrorLog.Error = mobileErrorLog.error;
                appErrorLog.StackTrace = mobileErrorLog.stackTrace;
                appErrorLog.DeviceParameters = JsonConvert.SerializeObject(mobileErrorLog.deviceParameters);
                appErrorLog.CustomParameters = JsonConvert.SerializeObject(mobileErrorLog.customParameters);
                appErrorLog.ApplicationParameters = JsonConvert.SerializeObject(mobileErrorLog.applicationParameters);

                appErrorLog.DateTime = getDateTimeIST();

                context.Add(appErrorLog);
                context.SaveChanges();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public string CreateSFAPILogs(string statusCode, string method, string RequestUri)
        {
            try
            {
                return _aPIErrorHelper.CreateSFAPILogs(statusCode, method, RequestUri);
            }
            catch (Exception ex)
            {
               
                throw ex;
            }
        }

        public static string generateAPIKeyForUser()
        {
            string key = string.Empty;

            using (var cryptoProvider = new RNGCryptoServiceProvider())
            {
                byte[] secretKeyByteArray = new byte[32]; //256 bit
                cryptoProvider.GetBytes(secretKeyByteArray);
                key = Convert.ToBase64String(secretKeyByteArray);
            }

            return key;
        }

        public TempFgliUsers GetEmployeeDetails(GetEmployeeRequest getEmployee)
        {
            TempFgliUsers fgliUserTemp = new TempFgliUsers();

            try
            {
                FgliUser fgliUser = context.FgliUsers.Where(o => o.MobileNumber == getEmployee.mobile_number && DateTime.Compare(o.Dob.Value, getEmployee.dob) == 0).FirstOrDefault();

                if (fgliUser == null)
                    return null;
                else
                {
                    if (fgliUser != null && fgliUser.BusinessEmail.ToLower() == getEmployee.business_email.ToLower())
                    {
                        fgliUserTemp = JsonConvert.DeserializeObject<TempFgliUsers>(JsonConvert.SerializeObject(fgliUser));
                        string locationId = string.Empty;

                        fgliUserTemp.MarkedAttendanceForToday = isMarkedAttendanceForDate(fgliUser.UserId, getDateTimeIST().Date, out locationId) || isTrackedAttendanceTempForDate(fgliUser.UserId, getDateTimeIST().Date, out locationId); ;
                        fgliUserTemp.CheckedInLocation = locationId;
                        fgliUserTemp.CheckedOutManuallyForToday = isManuallyCheckedOutAttendanceForDate(fgliUser.UserId, getDateTimeIST().Date);
                        fgliUserTemp.EligibleForManagerApproval = isEligibleForManagerApproval(fgliUser.FgliCategory);

                        if (string.IsNullOrWhiteSpace(fgliUser.DeviceId))
                        {
                            fgliUser.DeviceId = getEmployee.device_id;
                            fgliUser.DeviceType = getEmployee.device_type;
                            context.FgliUsers.Update(fgliUser).Property(x => x.Id).IsModified = false;
                            context.SaveChanges();
                        }
                    }
                }

                return fgliUserTemp;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public TempFgliUsers GetUser(int mobileNumber)
        {
            TempFgliUsers fgliUserTemp;

            try
            {
                FgliUser fgliUser = context.FgliUsers.Where(o => o.MobileNumber == mobileNumber.ToString()).FirstOrDefault();

                if (fgliUser == null)
                    return null;
                else
                {
                    fgliUserTemp = JsonConvert.DeserializeObject<TempFgliUsers>(JsonConvert.SerializeObject(fgliUser));
                    string locationId = string.Empty;
                    fgliUserTemp.MarkedAttendanceForToday = isMarkedAttendanceForDate(fgliUser.UserId, getDateTimeIST().Date, out locationId) || isTrackedAttendanceTempForDate(fgliUser.UserId, getDateTimeIST().Date, out locationId);
                    fgliUserTemp.CheckedInLocation = locationId;
                    fgliUserTemp.CheckedOutManuallyForToday = isManuallyCheckedOutAttendanceForDate(fgliUser.UserId, getDateTimeIST().Date);
                    fgliUserTemp.EligibleForManagerApproval = isEligibleForManagerApproval(fgliUser.FgliCategory);
                }

                return fgliUserTemp;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public FgliUpsertAttendanceTemp GetTempAttendanceById(int id)
        {
            FgliUpsertAttendanceTemp fgliUpsertAttendanceTemp = null;

            try
            {
                fgliUpsertAttendanceTemp = context.FgliUpsertAttendanceTemps.Where(o => o.Id == id && !string.IsNullOrWhiteSpace(o.Status) && o.Status.ToLower() == "pending").FirstOrDefault();
                return fgliUpsertAttendanceTemp;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<FgliUpsertAttendanceTemp> GetTempAttendanceHistoryByUserIdandFTWithPRStatus(GetAtnHistoryRequest atnHistoryRequest)
        {
            List<FgliUpsertAttendanceTemp> fgliUpsertAttendanceTemp = null;

            try
            {
                DateTime fromDttm = DateTime.Parse(atnHistoryRequest.FromDttm);
                DateTime toDttm = DateTime.Parse(atnHistoryRequest.ToDttm);

                fgliUpsertAttendanceTemp = context.FgliUpsertAttendanceTemps.Where(o => o.UserId.Equals(atnHistoryRequest.UserId) && !string.IsNullOrWhiteSpace(o.Status) && o.Status.ToLower().Equals("pending") || o.Status.ToLower().Equals("rejected") && o.StartDate >= fromDttm && o.StartDate <= toDttm).ToList();
                return fgliUpsertAttendanceTemp;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public dynamic GetTempAttendanceByUserIdWithPendingStatus(string id)
        {
            dynamic fgliUpsertAttendanceTemp;

            string status = "pending";
            try
            {
                fgliUpsertAttendanceTemp = context.FgliUpsertAttendanceTemps.Join(
                        context.FgliUsers,
                        f => f.UserId,
                        u => u.UserId,
                        (f, u) => new
                        {
                            Id = f.Id,
                            UserId = f.UserId,
                            ExternalCode = f.ExternalCode,
                            StartDate = f.StartDate,
                            StartTime = f.StartTime,
                            EndTime = f.EndTime,
                            TimeType = f.TimeType,
                            CustLatitude = f.CustLatitude,
                            CustLocationId = f.CustLocationId,
                            CustLongitude = f.CustLongitude,
                            CustSigninIp = f.CustSigninIp,
                            CustSignoutIp = f.CustSignoutIp,
                            SyncedWithSf = f.SyncedWithSf,
                            CheckedOutManually = f.CheckedOutManually,
                            RequestFromMobileApp = f.RequestFromMobileApp,
                            ActionTakenBy = f.ActionTakenBy,
                            Status = f.Status,
                            IsApprovalReq = f.IsApprovalReq,
                            ActionTakenOn = f.ActionTakenOn,
                            ActionTakenByUserId = f.ActionTakenByUserId,
                            Reasons = f.Reasons,
                            UserName = u.UserName

                        }
                        ).Where(o => !string.IsNullOrWhiteSpace(o.ActionTakenByUserId) && o.ActionTakenByUserId == id && !string.IsNullOrWhiteSpace(o.Status) && o.Status.ToLower().Equals("pending")).ToList();
                return fgliUpsertAttendanceTemp;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public dynamic GetTempAttendanceByUserIdWithRejectStatus(string id)
        {
            dynamic fgliUpsertAttendanceTemp;
            try
            {
                fgliUpsertAttendanceTemp = context.FgliUpsertAttendanceTemps.Join(
                        context.FgliUsers,
                        f => f.UserId,
                        u => u.UserId,
                        (f, u) => new
                        {
                            Id = f.Id,
                            UserId = f.UserId,
                            ExternalCode = f.ExternalCode,
                            StartDate = f.StartDate,
                            StartTime = f.StartTime,
                            EndTime = f.EndTime,
                            TimeType = f.TimeType,
                            CustLatitude = f.CustLatitude,
                            CustLocationId = f.CustLocationId,
                            CustLongitude = f.CustLongitude,
                            CustSigninIp = f.CustSigninIp,
                            CustSignoutIp = f.CustSignoutIp,
                            SyncedWithSf = f.SyncedWithSf,
                            CheckedOutManually = f.CheckedOutManually,
                            RequestFromMobileApp = f.RequestFromMobileApp,
                            ActionTakenBy = f.ActionTakenBy,
                            Status = f.Status,
                            IsApprovalReq = f.IsApprovalReq,
                            ActionTakenOn = f.ActionTakenOn,
                            ActionTakenByUserId = f.ActionTakenByUserId,
                            Reasons = f.Reasons,
                            UserName = u.UserName
                        }
                        ).Where(o => !string.IsNullOrWhiteSpace(o.ActionTakenByUserId) && o.ActionTakenByUserId == id && !string.IsNullOrWhiteSpace(o.Status) && o.Status.ToLower().Equals("rejected")).ToList();
                return fgliUpsertAttendanceTemp;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public dynamic GetAttendanceByUserIdWithARStatus(string id)
        {
            dynamic fgliUpsertAttendance;
            try
            {
                fgliUpsertAttendance = context.FgliUpsertAttendances.Join(
                        context.FgliUsers,
                        f => f.UserId,
                        u => u.UserId,
                        (f, u) => new
                        {
                            Id = f.Id,
                            UserId = f.UserId,
                            ExternalCode = f.ExternalCode,
                            StartDate = f.StartDate,
                            StartTime = f.StartTime,
                            EndTime = f.EndTime,
                            TimeType = f.TimeType,
                            CustLatitude = f.CustLatitude,
                            CustLocationId = f.CustLocationId,
                            CustLongitude = f.CustLongitude,
                            CustSigninIp = f.CustSigninIp,
                            CustSignoutIp = f.CustSignoutIp,
                            SyncedWithSf = f.SyncedWithSf,
                            CheckedOutManually = f.CheckedOutManually,
                            RequestFromMobileApp = f.RequestFromMobileApp,
                            ActionTakenBy = f.ActionTakenBy,
                            Status = f.Status,
                            IsApprovalReq = f.IsApprovalReq,
                            ActionTakenOn = f.ActionTakenOn,
                            Reasons = f.Reasons,
                            ActionTakenByUserId = f.ActionTakenByUserId,
                            UserName = u.UserName
                        }
                        ).Where(o => !string.IsNullOrWhiteSpace(o.ActionTakenByUserId) && o.ActionTakenByUserId == id && !string.IsNullOrWhiteSpace(o.Status) && o.Status.ToLower().Equals("approved")).ToList();
                return fgliUpsertAttendance;
            }
            //List<FgliUpsertAttendance> fgliUpsertAttendance = null;

            //try
            //{
            //    fgliUpsertAttendance = context.FgliUpsertAttendance.Where(o => !string.IsNullOrWhiteSpace(o.ActionTakenByUserId) && o.ActionTakenByUserId == id && !string.IsNullOrWhiteSpace(o.Status) && o.Status.ToLower().Equals("approved")).ToList();
            //    return fgliUpsertAttendance;
            //}
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public FgliUser GetUserByUserId(string userId)
        {
            FgliUser fgliUsers = null;

            try
            {
                fgliUsers = context.FgliUsers.Where(o => o.UserId == userId).FirstOrDefault();
                return fgliUsers;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public FgliUser GetEmployeeByEmail(string email)
        {
            FgliUser fgliUser;

            try
            {
                fgliUser = context.FgliUsers.Where(o => o.BusinessEmail == email).FirstOrDefault();


                //fgliUser = (from n in context.FgliUsers
                //            where n.BusinessEmail == email.ToString()
                //            select new FgliUserActiveOrInactive
                //            {
                //                UserId = n.UserId,
                //                BusinessEmail = n.BusinessEmail,
                //                UserStatus = n.UserStatus,
                //                UserName = n.UserName
                //            }).FirstOrDefault();

                return fgliUser;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void markAllUserEmailAsToLower()
        {
            List<FgliUser> users = context.FgliUsers.ToList();

            foreach (FgliUser user in users)
            {
                user.BusinessEmail = !string.IsNullOrWhiteSpace(user.BusinessEmail) ? user.BusinessEmail.ToLower() : user.BusinessEmail;
                context.FgliUsers.Update(user).Property(x => x.Id).IsModified = false;
            }

            context.SaveChanges();
        }

        public async Task<List<FgliLeaveType>> GetFgliLeaveType()
        {
            List<FgliLeaveType> fgliLeaveTypes = new List<FgliLeaveType>();

            try
            {
                fgliLeaveTypes = context.FgliLeaveTypes.ToList();

                return fgliLeaveTypes;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public List<FgliLeaveType> GetBotFgliLeaveType()
        {
            List<FgliLeaveType> fgliLeaveTypes = new List<FgliLeaveType>();

            try
            {
                fgliLeaveTypes = context.FgliLeaveTypes.ToList();

                return fgliLeaveTypes;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public List<FgliUserBirthday> GetBirthdayDate()
        {
            List<FgliUserBirthday> fgliUsers = new List<FgliUserBirthday>();

            try
            {
                fgliUsers = (from n in context.FgliUsers
                             where !string.IsNullOrWhiteSpace(n.UserStatus) && n.UserStatus.ToUpper() == Constants.StatusActive && n.Dob != null && n.Dob.Value.Day == DateTime.Now.Day && n.Dob.Value.Month == DateTime.Now.Month
                             select new FgliUserBirthday
                             {
                                 UserId = n.UserId,
                                 BusinessEmail = n.BusinessEmail,
                                 Dob = n.Dob,
                                 UserName = n.UserName
                             }
               ).ToList();

                return fgliUsers;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<FgliUserWorkAnniversary> GetWorkAnniversaryDate()
        {
            List<FgliUserWorkAnniversary> fgliUsers = new List<FgliUserWorkAnniversary>();

            try
            {
                fgliUsers = (from n in context.FgliUsers
                             where !string.IsNullOrWhiteSpace(n.UserStatus) && n.UserStatus.ToUpper() == Constants.StatusActive && n.EmploymentStartDate != null && n.EmploymentStartDate.Value.Day == DateTime.Now.Day && n.EmploymentStartDate.Value.Month == DateTime.Now.Month
                             select new FgliUserWorkAnniversary
                             {
                                 UserId = n.UserId,
                                 BusinessEmail = n.BusinessEmail,
                                 EmploymentStartDate = n.EmploymentStartDate,
                                 UserName = n.UserName
                             }
               ).ToList();

                return fgliUsers;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string ClearErrorLog()
        {

            try
            {
                List<AppErrorLog> appErrorLogs = context.AppErrorLogs.Where(o => o.DateTime.Value.Date < getDateTimeIST().AddDays(_sfInterfaceSettings.LeaveBackupOfErrorLogInDays).Date).ToList();
                context.RemoveRange(appErrorLogs);

                List<FgliBotErroLog> fgliBotErroLogs = context.FgliBotErroLogs.Where(o => o.LogTime.Value.Date < getDateTimeIST().AddDays(_sfInterfaceSettings.LeaveBackupOfErrorLogInDays).Date).ToList();
                context.RemoveRange(fgliBotErroLogs);

                List<FgliErroLog> fgliErroLogs = context.FgliErroLogs.Where(o => o.LogTime.Value.Date < getDateTimeIST().AddDays(_sfInterfaceSettings.LeaveBackupOfErrorLogInDays).Date).ToList();
                context.RemoveRange(fgliErroLogs);

                List<FgliSfapilog> fgliSfapilogs = context.FgliSfapilogs.Where(o => o.RequestTime.Value.Date < getDateTimeIST().AddDays(_sfInterfaceSettings.LeaveBackupOfErrorLogInDays).Date).ToList();
                context.RemoveRange(fgliSfapilogs);
                context.SaveChanges();

                return "Successfully cleared the errorlogs";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string UpsertAttendanceBackup()
        {

            try
            {
                List<FgliUpsertAttendanceBackUp> fgliUpsertAttendanceBackUps = context.FgliUpsertAttendances.Where(o => o.StartDate.Value.Date < getDateTimeIST().AddDays(_sfInterfaceSettings.LeaveBackupOfUpsertAttendanceInDays).Date).ToList().Select(o => new FgliUpsertAttendanceBackUp
                {
                    StartDate = o.StartDate,
                    EndTime = o.EndTime,
                    StartTime = o.StartTime,
                    SyncedWithSf = o.SyncedWithSf,
                    CheckedOutManually = o.CheckedOutManually,
                    CustSigninIp = o.CustSigninIp,
                    CustLatitude = o.CustLatitude,
                    CustLocationId = o.CustLocationId,
                    CustLongitude = o.CustLongitude,
                    CustSignoutIp = o.CustSignoutIp,
                    ExternalCode = o.ExternalCode,
                    RequestFromMobileApp = o.RequestFromMobileApp,
                    TimeType = o.TimeType,
                    UserId = o.UserId
                }).ToList();

                context.AddRange(fgliUpsertAttendanceBackUps);
                context.SaveChanges();

                List<FgliUpsertAttendance> fgliUpsertAttendances = context.FgliUpsertAttendances.Where(o => o.StartDate.Value.Date < DateTime.Now.AddDays(_sfInterfaceSettings.LeaveBackupOfUpsertAttendanceInDays).Date).ToList();

                context.RemoveRange(fgliUpsertAttendances);
                context.SaveChanges();
                return "Successfully taken the backup of attendance data";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public string SyncUsers(EmployeesCollection employeesCollection)
        {
            string response = Constants.failed;

            try
            {
                if (employeesCollection != null)
                {
                    foreach (var employee in employeesCollection.Employees)
                    {
                        try
                        {
                            var entity = context.FgliUsers.Find(employee.user_id);

                            //New user
                            if (entity == null)
                            {
                                if (employee.user_id.Length < 6 || employee.user_id.Length > 7)
                                    continue;
                                else
                                {
                                    FgliUser FgliUsers = new FgliUser();
                                    FgliUsers.UserId = employee.user_id;
                                    FgliUsers.UserName = employee.user_name;
                                    FgliUsers.MobileNumber = employee.mobile_number;
                                    FgliUsers.BusinessEmail = !string.IsNullOrWhiteSpace(employee.business_email) ? employee.business_email.ToLower() : employee.business_email;
                                    FgliUsers.Dob = employee.dob;
                                    FgliUsers.Roaming = employee.roaming;
                                    FgliUsers.Wfh = employee.wfh;
                                    FgliUsers.Location = employee.location;
                                    FgliUsers.UserStatus = employee.user_status;

                                    DateTime? dtEmploymentEndDate = convertDateTimeFromString(employee.employment_end_date);
                                    if (dtEmploymentEndDate.HasValue && dtEmploymentEndDate.Value <= getDateTimeIST().Date)
                                        entity.UserStatus = "INACTIVE";

                                    FgliUsers.IsFirstTime = "True";
                                    FgliUsers.EmploymentStartDate = convertDateTimeFromString(employee.employment_start_date);
                                    FgliUsers.EmploymentEndDate = dtEmploymentEndDate;

                                    DateTime? dtEmploymentCreatedDate = convertDateTimeFromString(employee.record_created_date);
                                    if (!dtEmploymentCreatedDate.HasValue)
                                        dtEmploymentCreatedDate = DateTime.Now;
                                    FgliUsers.RecordCreatedDate = dtEmploymentCreatedDate;

                                    DateTime? dtEmploymentModDate = convertDateTimeFromString(employee.record_last_modified_date);
                                    if (!dtEmploymentModDate.HasValue)
                                        dtEmploymentModDate = DateTime.Now;
                                    FgliUsers.RecordLastModifiedDate = dtEmploymentModDate;

                                    if (!string.IsNullOrEmpty(employee.fgliCategory))
                                        FgliUsers.FgliCategory = employee.fgliCategory;
                                    if (!string.IsNullOrEmpty(employee.functionCode))
                                        FgliUsers.FunctionCode = employee.functionCode;
                                    if (!string.IsNullOrEmpty(employee.manager_userId))
                                        FgliUsers.ManagerUserId = employee.manager_userId;

                                    if (!string.IsNullOrEmpty(employee.functional_manager_userId))
                                        FgliUsers.FunctionalManagerUserId = employee.functional_manager_userId;
                                    // neet to get functional manager user id
                                    if (!string.IsNullOrEmpty(employee.departmentCode))
                                        FgliUsers.DepartmentCode = employee.departmentCode;
                                    if (!string.IsNullOrEmpty(employee.subDepartmentCode))
                                        FgliUsers.SubDepartmentCode = employee.subDepartmentCode;

                                    context.Add(FgliUsers);
                                    context.SaveChanges();
                                    response = Constants.success;

                                    //handleSFProfilePicUploadInDB(FgliUsers, employee).Wait();

                                    if (!string.IsNullOrWhiteSpace(FgliUsers.BusinessEmail) && !FgliUsers.BusinessEmail.Contains("dummy"))
                                        sendWelcomeEmail(FgliUsers.UserName, FgliUsers.BusinessEmail);

                                }
                            }
                            else
                            {

                                if (employee.user_id.Length < 6 || employee.user_id.Length > 7)
                                    continue;
                                else
                                {
                                    DateTime? dtEmploymentEndDate = convertDateTimeFromString(employee.employment_end_date);

                                    entity.UserId = employee.user_id;
                                    entity.UserName = employee.user_name;
                                    entity.MobileNumber = employee.mobile_number;
                                    entity.BusinessEmail = !string.IsNullOrWhiteSpace(employee.business_email) ? employee.business_email.ToLower() : employee.business_email;
                                    entity.Dob = employee.dob;
                                    entity.Roaming = employee.roaming;
                                    entity.Wfh = employee.wfh;
                                    entity.Location = employee.location;
                                    entity.UserStatus = employee.user_status;

                                    if (dtEmploymentEndDate.HasValue && dtEmploymentEndDate.Value <= getDateTimeIST().Date)
                                        entity.UserStatus = "INACTIVE";

                                    entity.EmploymentEndDate = dtEmploymentEndDate;
                                    entity.RecordLastModifiedDate = convertDateTimeFromString(employee.record_last_modified_date);


                                    if (!string.IsNullOrEmpty(employee.fgliCategory))
                                        entity.FgliCategory = employee.fgliCategory;
                                    if (!string.IsNullOrEmpty(employee.functionCode))
                                        entity.FunctionCode = employee.functionCode;
                                    if (!string.IsNullOrEmpty(employee.manager_userId))
                                        entity.ManagerUserId = employee.manager_userId;

                                    if (!string.IsNullOrEmpty(employee.functional_manager_userId))
                                        entity.FunctionalManagerUserId = employee.functional_manager_userId;
                                    // neet to get functional manager user id
                                    if (!string.IsNullOrEmpty(employee.departmentCode))
                                        entity.DepartmentCode = employee.departmentCode;
                                    if (!string.IsNullOrEmpty(employee.subDepartmentCode))
                                        entity.SubDepartmentCode = employee.subDepartmentCode;


                                    context.FgliUsers.Update(entity).Property(x => x.Id).IsModified = false;
                                    context.SaveChanges();
                                    response = Constants.success;

                                    //if (!entity.PhotoIdForSfImage.HasValue && !string.IsNullOrWhiteSpace(employee.photo))
                                    //    handleSFProfilePicUploadInDB(entity, employee).Wait();
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            var trace = new { ex.StackTrace, EmployeeInfo = employee };
                            
                        }
                    }
                }
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public string SyncUsersManager()
        {
            string response = Constants.failed;

            try
            {
                var usersList = context.FgliUsers.Where(o => string.IsNullOrWhiteSpace(o.FunctionalManagerUserId)).ToList();
                if (usersList != null && usersList.Count > 0)
                {
                    foreach (var user in usersList)
                    {
                        if (user != null)
                        {
                            if (!string.IsNullOrWhiteSpace(user.ManagerUserId))
                            {
                                var managerUserEntity = context.FgliUsers.Where(o => o.UserId.Equals(user.ManagerUserId)).FirstOrDefault();
                                if (managerUserEntity != null)
                                {

                                    user.FunctionalManagerUserId = managerUserEntity.ManagerUserId;
                                    context.FgliUsers.Update(user).Property(x => x.Id).IsModified = false;
                                    context.SaveChanges();
                                }
                            }
                        }
                    }
                }
                response = Constants.success;
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public async Task<SyncPhotoResponse> SyncPhoto(EmployeesCollection employeesCollection)
        {
            SyncPhotoResponse response = new SyncPhotoResponse();

            try
            {
                if (employeesCollection != null && employeesCollection.Employees.Count == 1)
                {
                    Employees employee = employeesCollection.Employees.First();

                    try
                    {
                        var entity = context.FgliUsers.Find(employee.user_id);

                        //New user
                        if (entity == null)
                            response.Error = getCustomErrorObject(ErrorMessageKeys.SyncPhotoUserNotAvailable);
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(employee.photo))
                            {
                                FaceAddResponse faceAddResponse = await handleSFProfilePicUploadInDB(entity, employee);
                                response.Error = faceAddResponse.Error;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        var trace = new { ex.StackTrace, EmployeeInfo = employee };
                        
                        response.Error = getCustomErrorObject(ErrorMessageKeys.SyncPhotoError);
                    }
                }
                else
                    response.Error = getCustomErrorObject(ErrorMessageKeys.InvalidData);

                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                response = null;
            }
        }

        public string CreateUsers(EmployeesCollection employeesCollection)
        {
            string response = Constants.failed;
            try
            {
                if (employeesCollection != null)
                {
                    foreach (var employee in employeesCollection.Employees)
                    {
                        FgliUser FgliUsers = new FgliUser();
                        FgliUsers.UserId = employee.user_id;
                        FgliUsers.UserName = employee.user_name;
                        FgliUsers.MobileNumber = employee.mobile_number;
                        FgliUsers.BusinessEmail = employee.business_email;
                        FgliUsers.Dob = employee.dob;
                        FgliUsers.Roaming = employee.roaming;
                        FgliUsers.Wfh = employee.wfh;
                        FgliUsers.Location = employee.location;
                        FgliUsers.UserStatus = employee.user_status;

                        context.Add(FgliUsers);
                        context.SaveChanges();
                        response = Constants.success;
                    }
                }
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<Employees> csvToJson(string[] lines)
        {
            List<csvUser> employeeDetails = new List<csvUser>();
            List<Employees> employeeDetailss = new List<Employees>();

            for (int i = 1; i <= (lines.Length - 1); i++)
            {
                string[] col = lines[i].Split('^');

                try
                {
                    if (col.Length > 1)
                    {
                        //csvUser samp = new csvUser();
                        Employees samps = new Employees();

                        samps.user_id = col[0];
                        samps.user_name = col[1];
                        samps.mobile_number = col[2];
                        samps.business_email = col[3];
                        string dd = col[3];
                        samps.dob = DateTime.ParseExact(col[4],
                                          "yyyyMMdd",
                                           CultureInfo.InvariantCulture);
                        // Convert.ToDateTime(col[3]);
                        samps.user_status = col[5];
                        samps.employment_start_date = Convert.ToString(DateTime.ParseExact(col[6],
                                          "yyyyMMdd",
                                           CultureInfo.InvariantCulture));
                        if (!string.IsNullOrEmpty(col[7].ToString()))
                            samps.employment_end_date = Convert.ToString(DateTime.ParseExact(col[7],
                                              "yyyyMMdd",
                                               CultureInfo.InvariantCulture));
                        samps.fgliCategory = col[8];
                        samps.functionCode = col[9];
                        samps.manager_userId = col[10];
                        samps.functional_manager_userId = col[11];
                        samps.departmentCode = col[12];
                        samps.subDepartmentCode = col[13];
                        samps.wfh = "Yes";
                        samps.roaming = col[21];
                        samps.location = col[14];
                        

                        samps.Bloodgrp = col[15];
                        samps.EmerContName = col[16];
                        samps.EmerContRel = col[17];
                        samps.EmerContNum = col[18];
                        //samps.Address = col[22] + col[23] +col[24]+col[25];
                        //samps.Designation = col[26];
                        samps.Emp_Designation = col[19];
                        samps.AssignedWorkModel = col[20];

                        employeeDetailss.Add(samps);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }




            }
            return employeeDetailss;
        }

        public List<Employees> csvToJsonProfile(string[] lines)
        {
            List<csvUser> employeeDetails = new List<csvUser>();
            List<Employees> employeeDetailss = new List<Employees>();
            //fr test purpose ly
            for (int i = 0; i <= (lines.Length - 1); i++)
            {
                string[] col = lines[i].Split('^');

                try
                {
                    if (col.Length > 1)
                    {
                        csvUser samp = new csvUser();
                        Employees samps = new Employees();

                        samps.user_id = col[0];
                        samps.Bloodgrp = col[1];
                        samps.EmerContName = col[2];
                        samps.EmerContRel = col[3];
                        samps.EmerContNum = col[4];
                        samps.Address = col[5];
                        // samps.Designation = col[6];
                        samps.Emp_Designation = col[6];

                        employeeDetailss.Add(samps);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }




            }
            return employeeDetailss;
        }
        public string UpdateUserProfile(string[] employeesCollection)
        {
            string[] v = employeesCollection;
            string[] split = v[0].Split('\n');
            List<Employees> employeeCollections = new List<Employees>();
            EmployeesCollection empCol = new EmployeesCollection();

            try
            {
                employeeCollections = csvToJsonProfile(split);
                empCol.Employees = employeeCollections;
                UpdateUsersProfile(empCol, true);
                return "";
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public string UpdateUsersProfile(EmployeesCollection employeesCollection, Boolean isCsvFile = false)
        {
            string response = Constants.failed;
            try
            {
                if (employeesCollection != null)
                {
                    foreach (var employee in employeesCollection.Employees)
                    {
                        var entity = context.FgliUsers.Find(employee.user_id);

                        if (entity == null)
                        {
                            if (employee.user_id.Length < 6 || employee.user_id.Length > 7)
                                continue;
                            else
                            {
                                FgliUser FgliUsers = new FgliUser();
                                FgliUsers.UserId = employee.user_id;

                                if (!string.IsNullOrEmpty(employee.Emp_Designation))
                                    FgliUsers.EmpDesignation = employee.Emp_Designation;

                                //if (!string.IsNullOrEmpty(employee.Designation))
                                //    FgliUsers.Designation = employee.Designation;
                                if (!string.IsNullOrEmpty(employee.Bloodgrp))
                                    FgliUsers.Bloodgrp = employee.Bloodgrp;
                                if (!string.IsNullOrEmpty(employee.Address))
                                    FgliUsers.Address = employee.Address;

                                if (!string.IsNullOrEmpty(employee.EmerContName))
                                    FgliUsers.EmerContName = employee.EmerContName;
                                if (!string.IsNullOrEmpty(employee.EmerContNum))
                                    FgliUsers.EmerContNum = employee.EmerContNum;
                                if (!string.IsNullOrEmpty(employee.EmerContRel))
                                    FgliUsers.EmerContRel = employee.EmerContRel;

                                context.Add(FgliUsers);
                                context.SaveChanges();
                                response = Constants.success;
                            }

                        }
                        else
                        {
                            if (!isCsvFile)
                            {
                                if (employee.user_id.Length < 6 || employee.user_id.Length > 7)
                                    continue;
                                else
                                {
                                    entity.UserId = employee.user_id;

                                   
                                    context.FgliUsers.Update(entity).Property(x => x.Id).IsModified = false;
                                    context.SaveChanges();
                                    response = Constants.success;
                                }

                            }
                            else
                            {
                                if (employee.user_id.Length < 6 || employee.user_id.Length > 7)
                                    continue;
                                else
                                {
                                    entity.UserId = employee.user_id;


                                    //if (!string.IsNullOrEmpty(employee.Designation))
                                    //    entity.Designation = employee.Designation;
                                    if (!string.IsNullOrEmpty(employee.Emp_Designation))
                                        entity.EmpDesignation = employee.Emp_Designation;
                                    if (!string.IsNullOrEmpty(employee.Bloodgrp))
                                        entity.Bloodgrp = employee.Bloodgrp;
                                    if (!string.IsNullOrEmpty(employee.Address))
                                        entity.Address = employee.Address;

                                    if (!string.IsNullOrEmpty(employee.EmerContName))
                                        entity.EmerContName = employee.EmerContName;
                                    if (!string.IsNullOrEmpty(employee.EmerContNum))
                                        entity.EmerContNum = employee.EmerContNum;
                                    if (!string.IsNullOrEmpty(employee.EmerContRel))
                                        entity.EmerContRel = employee.EmerContRel;


                                    context.FgliUsers.Update(entity).Property(x => x.Id).IsModified = false;
                                    context.SaveChanges();
                                    response = Constants.success;
                                }

                            }
                        }

                    }
                }
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public string UpdateUserDeatils(string[] employeesCollection)
        {
            string[] v = employeesCollection;
            string[] split = v[0].Split('\n');
            List<Employees> employeeCollections = new List<Employees>();
            EmployeesCollection empCol = new EmployeesCollection();

            try
            {
                employeeCollections = csvToJson(split);
                empCol.Employees = employeeCollections;
                UpdateUsers(empCol, true);
                return "";
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public string UpdateUsers(EmployeesCollection employeesCollection, Boolean isCsvFile = false)
        {
            string response = Constants.failed;
            try
            {
                if (employeesCollection != null)
                {
                    foreach (var employee in employeesCollection.Employees)
                    {
                        var entity = context.FgliUsers.Find(employee.user_id);
                        
                        if (entity == null)
                        {
                            if (employee.user_id.Length < 6 || employee.user_id.Length > 7)
                                continue;
                            else
                            {
                                FgliUser FgliUsers = new FgliUser();
                                FgliUsers.UserId = employee.user_id;
                                FgliUsers.UserName = employee.user_name;
                                FgliUsers.MobileNumber = employee.mobile_number;
                                FgliUsers.BusinessEmail = !string.IsNullOrWhiteSpace(employee.business_email) ? employee.business_email.ToLower() : employee.business_email;
                                FgliUsers.Dob = employee.dob;
                                FgliUsers.Roaming = employee.roaming;
                                FgliUsers.Wfh = employee.wfh;
                                FgliUsers.Location = employee.location;
                                FgliUsers.UserStatus = employee.user_status;

                                DateTime? dtEmploymentEndDate = convertDateTimeFromString(employee.employment_end_date);
                                if (dtEmploymentEndDate.HasValue && dtEmploymentEndDate.Value <= getDateTimeIST().Date)
                                    entity.UserStatus = "INACTIVE";

                                FgliUsers.IsFirstTime = "True";
                                FgliUsers.EmploymentStartDate = convertDateTimeFromString(employee.employment_start_date);
                                FgliUsers.EmploymentEndDate = dtEmploymentEndDate;
                                DateTime? dtEmploymentRecCreatedDate = convertDateTimeFromString(employee.record_created_date);
                                if (!dtEmploymentEndDate.HasValue)
                                    dtEmploymentRecCreatedDate = DateTime.Now;
                                FgliUsers.RecordCreatedDate = dtEmploymentRecCreatedDate;
                                DateTime? dtEmploymentRecModDate = convertDateTimeFromString(employee.record_last_modified_date);
                                if (!dtEmploymentRecModDate.HasValue)
                                    dtEmploymentRecModDate = DateTime.Now;
                                FgliUsers.RecordLastModifiedDate = dtEmploymentRecModDate;

                                if (!string.IsNullOrEmpty(employee.fgliCategory))
                                    FgliUsers.FgliCategory = employee.fgliCategory;
                                if (!string.IsNullOrEmpty(employee.functionCode))
                                    FgliUsers.FunctionCode = employee.functionCode;
                                if (!string.IsNullOrEmpty(employee.manager_userId))
                                    FgliUsers.ManagerUserId = employee.manager_userId;

                                if (!string.IsNullOrEmpty(employee.functional_manager_userId))
                                    FgliUsers.FunctionalManagerUserId = employee.functional_manager_userId;
                                // neet to get functional manager user id
                                if (!string.IsNullOrEmpty(employee.departmentCode))
                                    FgliUsers.DepartmentCode = employee.departmentCode;
                                if (!string.IsNullOrEmpty(employee.subDepartmentCode))
                                    FgliUsers.SubDepartmentCode = employee.subDepartmentCode;



                                //if (!string.IsNullOrEmpty(employee.Designation))
                                //    FgliUsers.Designation = employee.Designation;
                                if (!string.IsNullOrEmpty(employee.Emp_Designation))
                                    FgliUsers.EmpDesignation = employee.Emp_Designation;
                                if (!string.IsNullOrEmpty(employee.Bloodgrp))
                                    FgliUsers.Bloodgrp = employee.Bloodgrp;
                                if (!string.IsNullOrEmpty(employee.Address))
                                    FgliUsers.Address = employee.Address;

                                if (!string.IsNullOrEmpty(employee.EmerContName))
                                    FgliUsers.EmerContName = employee.EmerContName;
                                if (!string.IsNullOrEmpty(employee.EmerContNum))
                                    FgliUsers.EmerContNum = employee.EmerContNum;
                                if (!string.IsNullOrEmpty(employee.EmerContRel))
                                    FgliUsers.EmerContRel = employee.EmerContRel;
                                if (!string.IsNullOrEmpty(employee.AssignedWorkModel))
                                    FgliUsers.AssignedWorkModel = employee.AssignedWorkModel;

                                context.Add(FgliUsers);
                                context.SaveChanges();
                                response = Constants.success;
                            }
                           
                        }
                        else
                        {
                            if (!isCsvFile)
                            {
                                if (employee.user_id.Length < 6 || employee.user_id.Length > 7)
                                    continue;
                                else
                                {
                                    entity.UserId = employee.user_id;

                                    entity.UserName = employee.user_name;
                                    if (!String.IsNullOrEmpty(employee.mobile_number))
                                        entity.MobileNumber = employee.mobile_number;
                                    if (!String.IsNullOrEmpty(employee.business_email))
                                        entity.BusinessEmail = employee.business_email;

                                    entity.Dob = employee.dob;

                                    entity.Roaming = employee.roaming;
                                    entity.Wfh = employee.wfh;
                                    entity.Location = employee.location;
                                    entity.UserStatus = employee.user_status;

                                    context.FgliUsers.Update(entity).Property(x => x.Id).IsModified = false;
                                    context.SaveChanges();
                                    response = Constants.success;
                                }
                                
                            }
                            else
                            {
                                if (employee.user_id.Length < 6 || employee.user_id.Length > 7)
                                    continue;
                                else
                                {

                                    entity.UserId = employee.user_id;
                                    if (!String.IsNullOrEmpty(employee.mobile_number))
                                        entity.MobileNumber = employee.mobile_number;
                                    if (!String.IsNullOrEmpty(employee.business_email))
                                        entity.BusinessEmail = employee.business_email;
                                    if (!String.IsNullOrEmpty(employee.dob.ToString()))
                                        entity.Dob = employee.dob;
                                    if (!String.IsNullOrEmpty(employee.user_status))
                                        entity.UserStatus = employee.user_status;
                                    if (!String.IsNullOrEmpty(employee.employment_start_date))
                                        entity.EmploymentStartDate = convertDateTimeFromString(employee.employment_start_date);
                                    if (!String.IsNullOrEmpty(employee.employment_end_date))
                                        entity.EmploymentEndDate = convertDateTimeFromString(employee.employment_end_date);

                                    if (!String.IsNullOrEmpty(employee.fgliCategory))
                                        entity.FgliCategory = employee.fgliCategory;
                                    if (!String.IsNullOrEmpty(employee.functionCode))
                                        entity.FunctionCode = employee.functionCode;
                                    if (!String.IsNullOrEmpty(employee.manager_userId))
                                        entity.ManagerUserId = employee.manager_userId;
                                    if (!String.IsNullOrEmpty(employee.functional_manager_userId))
                                        entity.FunctionalManagerUserId = employee.functional_manager_userId;
                                    if (!String.IsNullOrEmpty(employee.departmentCode))
                                        entity.DepartmentCode = employee.departmentCode;
                                    if (!String.IsNullOrEmpty(employee.subDepartmentCode))
                                        entity.SubDepartmentCode = employee.subDepartmentCode;
                                    if (!String.IsNullOrEmpty(employee.wfh))
                                        entity.Wfh = employee.wfh;
                                    if (!String.IsNullOrEmpty(employee.location))
                                        entity.Location = employee.location;
                                    if (!String.IsNullOrEmpty(employee.roaming))
                                        entity.Roaming = employee.roaming;



                                    //To be updated with incresed field size
                                    //if (!string.IsNullOrEmpty(employee.Designation))
                                    //    entity.Designation = employee.Designation;
                                    if (!string.IsNullOrEmpty(employee.Emp_Designation))
                                        entity.EmpDesignation = employee.Emp_Designation;
                                    if (!string.IsNullOrEmpty(employee.Bloodgrp))
                                        entity.Bloodgrp = employee.Bloodgrp;
                                    if (!string.IsNullOrEmpty(employee.Address))
                                        entity.Address = employee.Address;

                                    if (!string.IsNullOrEmpty(employee.EmerContName))
                                        entity.EmerContName = employee.EmerContName;
                                    if (!string.IsNullOrEmpty(employee.EmerContNum))
                                        entity.EmerContNum = employee.EmerContNum;
                                    if (!string.IsNullOrEmpty(employee.EmerContRel))
                                        entity.EmerContRel = employee.EmerContRel;
                                    if (!string.IsNullOrEmpty(employee.AssignedWorkModel))
                                        entity.AssignedWorkModel = employee.AssignedWorkModel;

                                    //if (!String.IsNullOrEmpty(employee.wfh))
                                    //    entity.Wfh = employee.wfh;
                                    //if (!String.IsNullOrEmpty(employee.wfh))
                                    //    entity.Wfh = employee.wfh;

                                    context.FgliUsers.Update(entity).Property(x => x.Id).IsModified = false;
                                    context.SaveChanges();
                                    response = Constants.success;
                                }
                         
                            }
                        }
                       
                    }
                }
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //public string UpdateUsers(EmployeesCollection employeesCollection)
        //{
        //    string response = Constants.failed;
        //    try
        //    {
        //        if (employeesCollection != null)
        //        {
        //            foreach (var employee in employeesCollection.Employees)
        //            {
        //                var entity = context.FgliUsers.Find(employee.user_id);

        //                if (entity == null)
        //                {
        //                    return null;
        //                }

        //                entity.UserId = employee.user_id;
        //                entity.UserName = employee.user_name;
        //                entity.MobileNumber = employee.mobile_number;
        //                entity.BusinessEmail = employee.business_email;
        //                entity.Dob = employee.dob;
        //                entity.Roaming = employee.roaming;
        //                entity.Wfh = employee.wfh;
        //                entity.Location = employee.location;
        //                entity.UserStatus = employee.user_status;

        //                context.FgliUsers.Update(entity).Property(x => x.Id).IsModified = false;
        //                context.SaveChanges();
        //                response = Constants.success;
        //            }
        //        }
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        public async Task<UserLocationResult> EligibleForMarkingAttendanceBasedOnType(MarkcheckInRequest markcheckInRequest, FgliUser fgliUsers)
        {
            // bool isEligible = false;
            UserLocationResult Resp = new UserLocationResult();
            Resp.IsLocated = false;
            try
            {
                if (markcheckInRequest != null && fgliUsers != null)
                {

                    if (fgliUsers.AssignedWorkModel.ToLower() == "wfo")
                    {
                        var User = context.FgliUsers.Where(x => x.UserId == markcheckInRequest.ExternalTimeData.userId).FirstOrDefault();
                        var TargetPointsByLocation = context.FgliLocations.Where(x => x.ExternalCode == User.Location).FirstOrDefault();
                        if (TargetPointsByLocation == null)
                        {
                            Resp.IsLocated = false;
                            Resp.Error = "Your location has not been registered, please contact your HR.";
                        }
                        else
                        {
                            Resp.LocationCode = TargetPointsByLocation.ExternalCode;
                            var targetPoint = new GeoCoordinate { Latitude = Convert.ToDouble(TargetPointsByLocation.CustLatitude), Longitude = Convert.ToDouble(TargetPointsByLocation.CustLongitude) };
                            var referencePoint = new GeoCoordinate { Latitude = Convert.ToDouble(markcheckInRequest.ExternalTimeData.cust_Latitude), Longitude = Convert.ToDouble(markcheckInRequest.ExternalTimeData.cust_Longitude) };
                            //var referencePoint = new GeoCoordinate { Latitude = Convert.ToDouble("26.9129639"), Longitude = Convert.ToDouble("75.803674") };
                            var maxDistanceInMeters = 50;
                            Resp.IsLocated = IsWithinDistance(referencePoint, targetPoint, maxDistanceInMeters);
                        }

                    }
                    else if (fgliUsers.AssignedWorkModel.ToLower() == "wfro")
                    {
                        var TargetPointsByLocation = context.FgliLocations.ToList();
                        foreach (var loca in TargetPointsByLocation)
                        {
                            var targetPoint = new GeoCoordinate { Latitude = Convert.ToDouble(loca.CustLatitude), Longitude = Convert.ToDouble(loca.CustLongitude) };
                            var referencePoint = new GeoCoordinate { Latitude = Convert.ToDouble(markcheckInRequest.ExternalTimeData.cust_Latitude), Longitude = Convert.ToDouble(markcheckInRequest.ExternalTimeData.cust_Longitude) };
                            // var referencePoint = new GeoCoordinate { Latitude = Convert.ToDouble("26.912866555059107"), Longitude = Convert.ToDouble("75.80377573081586") };
                            var maxDistanceInMeters = 50;
                            Resp.LocationCode = loca.ExternalCode;
                            Resp.IsLocated = IsWithinDistance(referencePoint, targetPoint, maxDistanceInMeters);
                            if (Resp.IsLocated)
                            {
                                break;
                            }
                            else
                            {
                                continue;
                            }
                        }

                    }
                    else if (fgliUsers.AssignedWorkModel.ToLower() == "wfh")
                    {
                        Resp.IsLocated = true;
                    }
                    else
                    {
                        Resp.IsLocated = false;
                    }
                }
                return Resp;
            }
            catch
            {
                Resp.IsLocated = false;
                return Resp;
            }
        }

        private bool IsWithinDistance(GeoCoordinate referencePoint, GeoCoordinate targetPoint, int maxDistanceInMeters)
        {
            double distance = CalculateDistance(referencePoint, targetPoint);
            return distance <= maxDistanceInMeters;
        }
        // Earth's radius in meters

        public static double CalculateDistance(GeoCoordinate point1, GeoCoordinate point2)
        {
            const double EarthRadius = 6371000;
            double dLat = ToRadians(point2.Latitude - point1.Latitude);
            double dLon = ToRadians(point2.Longitude - point1.Longitude);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(point1.Latitude)) * Math.Cos(ToRadians(point2.Latitude)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return EarthRadius * c;
        }

        private static double ToRadians(double angle)
        {
            return Math.PI * angle / 180.0;
        }

 


        public async Task<MarkCheckInResponse> HandleUpsertAttendance(MarkcheckInRequest markcheckInRequest, FgliUser userEntity, string Location)
        {
            MarkCheckInResponse result = null;

            try
            {
                CreateErrorLogs("UpsertAttendance-HandleUpsertAttendance", "", markcheckInRequest.LogTraceId);

                result = new MarkCheckInResponse();
                UpsertAttendance attendance = new UpsertAttendance();
                attendance.ExternalTimeData = markcheckInRequest.ExternalTimeData;

                if (isEligibleForManagerApproval(userEntity.FgliCategory))
                {
                    result = await handleManagerImpl(attendance,Location);
                }
                else
                {
                    result = await CreateUpsertAttendance(attendance, true, Location);
                }

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private async Task<MarkCheckInResponse> handleManagerImpl(UpsertAttendance upsertAttendance, string LocationCode)
        {
            string deepLink = null;
            MarkCheckInResponse result = null;
            FgliUpsertAttendanceTemp fgliAttendanceTemp = null;
            FgliUser userEntity = null;
            FgliUser managerUserEntity = null;

            try
            {

                fgliAttendanceTemp = saveAttendanceInTemp(upsertAttendance, true, true,LocationCode); ;

                result = new MarkCheckInResponse();

                if (fgliAttendanceTemp == null)
                {
                    result.IsApprovalReq = true;
                }
                else
                {
                    result = await validateToProceedCheckIn(upsertAttendance.ExternalTimeData.userId, upsertAttendance.ExternalTimeData.startDate);

                    if (result.Error == null)
                    {

                        userEntity = context.FgliUsers.Where(o => o.UserId == upsertAttendance.ExternalTimeData.userId).FirstOrDefault();

                        deepLink = await generateApproveEmailDynamicLink(_emailSettings.ApprovalLinkMessage, _emailSettings.SenderName, fgliAttendanceTemp.Id, userEntity.ManagerUserId);


                        if (userEntity != null && !string.IsNullOrWhiteSpace(deepLink) && !string.IsNullOrWhiteSpace(userEntity.ManagerUserId))
                        {
                            managerUserEntity = context.FgliUsers.Where(o => o.UserId == userEntity.ManagerUserId).FirstOrDefault();

                            if (managerUserEntity != null && !string.IsNullOrWhiteSpace(managerUserEntity.BusinessEmail))
                            {
                                string approverMailBody = getApprovalEmailBody(managerUserEntity.UserName, deepLink, userEntity.UserName, userEntity.UserId);

                                string requesterEmailBody = getUserRequestApprovalEmailBody(userEntity.UserName, managerUserEntity.UserName);


                                if (approverMailBody != null)
                                {
                                    SendEmailCommon(managerUserEntity.BusinessEmail, _emailSettings.ApprovalEmailLinkSubject, approverMailBody);
                                    result.IsApprovalReq = true;
                                }

                                if (requesterEmailBody != null)
                                {
                                    SendEmailCommon(userEntity.BusinessEmail, _emailSettings.ApprovalEmailLinkSubject, requesterEmailBody);
                                    result.IsApprovalReq = true;
                                }
                                else
                                {
                                    // result.Error = getCustomErrorObject(ErrorMessageKeys.InvalidData);
                                }

                            }
                            else
                            {
                                result.Error = getCustomErrorObject(ErrorMessageKeys.NoManagerInformationFound);
                                CreateNotificationLogs(Helpers.Constants.DB, result.Error.Message);
                            }
                                
                        }
                        else
                        {

                            result.Error = getCustomErrorObject(ErrorMessageKeys.NoManagerInformationFound);
                            CreateNotificationLogs(Helpers.Constants.DB, result.Error.Message);
                        }
                    }
                    else
                    {
                       
                        if (fgliAttendanceTemp != null)
                        {
                            context.FgliUpsertAttendanceTemps.Remove(fgliAttendanceTemp);
                            context.SaveChanges();
                        }
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public void sendApproveOrRejectEmail(bool isApproved, FgliUser userEntity, FgliUser managerUserEntity, string reasons = null)
        {
            if (isApproved)
            {
                SendEmailCommon(userEntity.BusinessEmail, _emailSettings.ApprovalEmailLinkSubject, getUserRequestApprovedEmailBody(userEntity.UserName, managerUserEntity.UserName));
            }
            else
            {
                SendEmailCommon(userEntity.BusinessEmail, _emailSettings.ApprovalEmailLinkSubject, getUserRequestRejectedEmailBody(userEntity.UserName, managerUserEntity.UserName, reasons));
            }
        }

        public void sendMobieApproveOrRejectEmail(bool isApproved, FgliUser userEntity, FgliUser managerUserEntity, string reasons = null)
        {
            if (isApproved)
            {
                SendEmailCommon(userEntity.BusinessEmail, _emailSettings.ApprovalEmailLinkSubject, getUserRequestApprovedEmailBody(userEntity.UserName, managerUserEntity.UserName));
            }
            else
            {
                SendEmailCommon(userEntity.BusinessEmail, _emailSettings.ApprovalEmailLinkSubject, getUserRequestRejectedEmailBody(userEntity.UserName, managerUserEntity.UserName, reasons));
            }
        }


        public async Task<MarkCheckInResponse> CreateUpsertAttendance(UpsertAttendance upsertAttendance, bool requestFromMobileApp, string LocationCode, FgliUpsertAttendanceTemp fgliAttendanceTemp = null, FgliUser approverEntity = null, bool isSystemTry = false)
        {
            MarkCheckInResponse result = new MarkCheckInResponse();
            bool isRetryAttempt = (fgliAttendanceTemp != null);

            try
            {
                if (upsertAttendance != null)
                {
                    //if temp varaible is null, then it is fresh hit from Mobile App or Intranet
                    if (!isRetryAttempt)
                        fgliAttendanceTemp = saveAttendanceInTemp(upsertAttendance, requestFromMobileApp, false, LocationCode);

                    result = await validateToProceedCheckIn(upsertAttendance.ExternalTimeData.userId, upsertAttendance.ExternalTimeData.startDate);

                    if (result.Error == null)
                    {
                        string response = string.Empty;
                        UpsertAttendanceResponseObject upsertResponse = null;

                        try
                        {
                            response = await _sfInterfaceHelper.UpsertAttendance(upsertAttendance.ExternalTimeData, requestFromMobileApp);
                        }

                        catch (Exception)
                        {
                            result.Error = getCustomErrorObject(ErrorMessageKeys.SFISSUE);
                            CreateNotificationLogs(Helpers.Constants.SF, result.Error.Message);
                        }

                        if (result.Error == null)
                        {
                            upsertResponse = JsonConvert.DeserializeObject<UpsertAttendanceResponseObject>(response);
                            if (upsertResponse != null && upsertResponse.UpsertResponses != null && upsertResponse.UpsertResponses.ExternalTimeDataUpsertResponse != null && !string.IsNullOrWhiteSpace(upsertResponse.UpsertResponses.ExternalTimeDataUpsertResponse.status) && upsertResponse.UpsertResponses.ExternalTimeDataUpsertResponse.status.ToLower() == "ok")
                            {
                                FgliUpsertAttendance FgliUpsertAttendance = getAttendanceObjectFromExternalTimeObject(upsertAttendance, requestFromMobileApp);

                                if (fgliAttendanceTemp != null && fgliAttendanceTemp.IsApprovalReq == true && approverEntity != null)
                                {
                                    FgliUpsertAttendance.IsApprovalReq = fgliAttendanceTemp.IsApprovalReq;

                                    if (isSystemTry)
                                    {
                                        FgliUpsertAttendance.Status = "System Approved";
                                        FgliUpsertAttendance.ActionTakenBy = "System Account";
                                    }
                                    else
                                    {
                                        FgliUpsertAttendance.Status = "Approved";
                                        FgliUpsertAttendance.ActionTakenBy = approverEntity.UserName;
                                        FgliUpsertAttendance.ActionTakenByUserId = approverEntity.UserId;

                                    }
                                    var assignedModel = context.FgliUsers.Where(x => x.UserId == upsertAttendance.ExternalTimeData.userId).FirstOrDefault().AssignedWorkModel;
                                    FgliUpsertAttendance.WorkAssignedModel = assignedModel;
                                    FgliUpsertAttendance.LocationCode = LocationCode;
                                    FgliUpsertAttendance.ActionTakenOn = DateTime.UtcNow;

                                    FgliUpsertAttendance.ActionTakenOn = DateTime.UtcNow;
                                }

                                context.Add(FgliUpsertAttendance);

                                context.SaveChanges();

                                if (fgliAttendanceTemp != null)
                                {
                                    context.FgliUpsertAttendanceTemps.Remove(fgliAttendanceTemp);
                                    context.SaveChanges();
                                }

                                updateAttendanceCheckinStage(upsertAttendance.ExternalTimeData.userId, AttendnaceCheckInStage.AttendanceMarked);
                            }
                            else
                                result.Error = getCustomErrorObject(ErrorMessageKeys.UnHandledException);
                        }
                    }

                    if (result.Error != null)
                    {
                        if (result.Error.StatusCode.HasValue && result.Error.StatusCode.Value == ErrorMessageStatusCode.SFISSUE)
                        {
                            FgliUpsertAttendance FgliUpsertAttendance = getAttendanceObjectFromExternalTimeObject(upsertAttendance, requestFromMobileApp);

                            if (fgliAttendanceTemp != null && fgliAttendanceTemp.IsApprovalReq == true)
                            {
                                result.Error = getCustomErrorObject(ErrorMessageKeys.SFISSUEAPPROVAL);
                                CreateNotificationLogs(Helpers.Constants.SF, result.Error.Message);
                            }
                            //DON'T REMOVE, WILL BE INITAITED AGAIN IN Retry logic
                        }
                        else
                        {
                            if (fgliAttendanceTemp != null)
                            {
                                context.FgliUpsertAttendanceTemps.Remove(fgliAttendanceTemp);

                                context.SaveChanges();
                            }
                        }
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                result = null;
            }
        }


        public FgliUpsertAttendanceTemp saveAttendanceInTemp(UpsertAttendance upsertAttendance, bool requestFromMobileApp, bool isApprovalReq,string LocationCode)
        {
            if (!isTrackedAttendanceTempForDate(upsertAttendance.ExternalTimeData.userId, upsertAttendance.ExternalTimeData.startDate.Value))
            {
                FgliUpsertAttendance fgliUpsertAttendance = getAttendanceObjectFromExternalTimeObject(upsertAttendance, requestFromMobileApp);
                FgliUpsertAttendanceTemp fgliUpsertAttendanceTemp = JsonConvert.DeserializeObject<FgliUpsertAttendanceTemp>(JsonConvert.SerializeObject(fgliUpsertAttendance));

                if (isApprovalReq)
                {
                    var userEntity = context.FgliUsers.Where(o => o.UserId.Equals(upsertAttendance.ExternalTimeData.userId)).FirstOrDefault();

                    var managerUserEntity = context.FgliUsers.Where(o => o.UserId.Equals(userEntity.ManagerUserId)).FirstOrDefault();

                    if (userEntity != null)
                        fgliUpsertAttendanceTemp.ActionTakenByUserId = userEntity.ManagerUserId;
                    if (managerUserEntity != null)
                        fgliUpsertAttendanceTemp.ActionTakenBy = managerUserEntity.UserName;

                    fgliUpsertAttendanceTemp.IsApprovalReq = true;
                    fgliUpsertAttendanceTemp.Status = "Pending";
                    fgliUpsertAttendanceTemp.WorkAssignedModel = userEntity.AssignedWorkModel;
                    fgliUpsertAttendanceTemp.LocationCode = LocationCode;
                }

                context.Add(fgliUpsertAttendanceTemp);
                context.SaveChanges();

                return fgliUpsertAttendanceTemp;
            }
            else return null;
        }
        public async Task RetryUpsertAttendance()
        {
            try
            {
                //List<FgliUpsertAttendanceTemp> fgliUpsertAttendanceTemps = context.FgliUpsertAttendanceTemp.ToList();
                List<FgliUpsertAttendanceTemp> fgliUpsertAttendanceTemps = context.FgliUpsertAttendanceTemps.Where(o => o.IsApprovalReq != true).ToList();
                if (fgliUpsertAttendanceTemps != null && fgliUpsertAttendanceTemps.Count > 0)
                    foreach (FgliUpsertAttendanceTemp fgliUpsertAttendanceTemp in fgliUpsertAttendanceTemps)
                    {
                        UpsertAttendance upsertAttendance = getExternalTimeObjectFromAttendanceTemp(fgliUpsertAttendanceTemp);
                        await CreateUpsertAttendance(upsertAttendance, fgliUpsertAttendanceTemp.RequestFromMobileApp.Value, fgliUpsertAttendanceTemp.LocationCode, fgliUpsertAttendanceTemp);
                    }

            }
            catch (Exception ex)
            {
                throw;
            }

        }
        public UpsertAttendance getExternalTimeObjectFromAttendanceTemp(FgliUpsertAttendanceTemp fgliAttendanceTemp)
        {
            UpsertAttendance upsertAttendance = new UpsertAttendance();

            upsertAttendance.ExternalTimeData = new ExternalTimeData();
            upsertAttendance.ExternalTimeData.cust_Latitude = fgliAttendanceTemp.CustLatitude;
            upsertAttendance.ExternalTimeData.cust_Longitude = fgliAttendanceTemp.CustLongitude;
            upsertAttendance.ExternalTimeData.cust_SigninIP = fgliAttendanceTemp.CustSigninIp;
            upsertAttendance.ExternalTimeData.cust_SignoutIP = fgliAttendanceTemp.CustSignoutIp;
            upsertAttendance.ExternalTimeData.userId = fgliAttendanceTemp.UserId;
            upsertAttendance.ExternalTimeData.timeType = fgliAttendanceTemp.TimeType;
            upsertAttendance.ExternalTimeData.externalCode = fgliAttendanceTemp.ExternalCode;
            upsertAttendance.ExternalTimeData.startDate = fgliAttendanceTemp.StartDate;
            upsertAttendance.ExternalTimeData.startTime = fgliAttendanceTemp.StartTime;
            upsertAttendance.ExternalTimeData.endTime = fgliAttendanceTemp.EndTime;

            return upsertAttendance;
        }
        private FgliUpsertAttendance getAttendanceObjectFromExternalTimeObject(UpsertAttendance upsertAttendance, bool requestFromMobileApp)
        {
            FgliUpsertAttendance fgliUpsertAttendance = new FgliUpsertAttendance();
            fgliUpsertAttendance.ExternalCode = upsertAttendance.ExternalTimeData.externalCode;
            fgliUpsertAttendance.StartDate = (DateTime)upsertAttendance.ExternalTimeData.startDate;
            fgliUpsertAttendance.StartTime = (DateTime)upsertAttendance.ExternalTimeData.startTime;
            fgliUpsertAttendance.UserId = upsertAttendance.ExternalTimeData.userId;
            fgliUpsertAttendance.EndTime = (DateTime)upsertAttendance.ExternalTimeData.endTime;
            fgliUpsertAttendance.TimeType = upsertAttendance.ExternalTimeData.timeType;

            if (requestFromMobileApp)
            {
                fgliUpsertAttendance.CustSigninIp = string.Empty; //upsertAttendance.ExternalTimeData.cust_SigninIP;
                fgliUpsertAttendance.CustSignoutIp = string.Empty; //upsertAttendance.ExternalTimeData.cust_SignoutIP;
                fgliUpsertAttendance.CustLatitude = upsertAttendance.ExternalTimeData.cust_Latitude;
                fgliUpsertAttendance.CustLongitude = upsertAttendance.ExternalTimeData.cust_Longitude;
                fgliUpsertAttendance.CustLocationId = upsertAttendance.ExternalTimeData.cust_LocationID;
                fgliUpsertAttendance.RequestFromMobileApp = true;
            }
            else
            {
                fgliUpsertAttendance.CustSigninIp = upsertAttendance.ExternalTimeData.cust_SigninIP;
                fgliUpsertAttendance.CustSignoutIp = upsertAttendance.ExternalTimeData.cust_SignoutIP;

                fgliUpsertAttendance.CustLatitude = string.Empty; //upsertAttendance.ExternalTimeData.cust_Latitude;
                fgliUpsertAttendance.CustLongitude = string.Empty; // upsertAttendance.ExternalTimeData.cust_Longitude;
                fgliUpsertAttendance.CustLocationId = string.Empty; //upsertAttendance.ExternalTimeData.cust_LocationID;
                fgliUpsertAttendance.RequestFromMobileApp = false;
            }

            return fgliUpsertAttendance;
        }

        public async Task<bool> GeoCheckInAlert(string userID)
        {
            MarkCheckInResponse result = await validateToProceedCheckIn(userID, getDateTimeIST());

            return (result.Error == null);
        }
        public string GeoCheckOutAlert(string userID)
        {
            string locationId = string.Empty;

            if (!isManuallyCheckedOutAttendanceForDate(userID, getDateTimeIST().Date))
                isMarkedAttendanceForDate(userID, getDateTimeIST().Date, out locationId);

            return locationId;
        }

        public async Task<MarkCheckOutResponse> MarkCheckOut(MarkCheckoutModel markCheckoutModel, bool requestFromMobileApp)
        {
            MarkCheckOutResponse result = new MarkCheckOutResponse();

            try
            {
                if (markCheckoutModel != null)
                {
                    var entity = context.FgliUpsertAttendances.Where(a => a.UserId == markCheckoutModel.userId && a.StartDate == markCheckoutModel.startDate).FirstOrDefault();

                    if (entity != null && !isManuallyCheckedOutAttendanceForDate(markCheckoutModel.userId, markCheckoutModel.startDate.Value))
                    {
                        entity.EndTime = (DateTime)markCheckoutModel.endTime;
                        entity.CheckedOutManually = true;

                        context.FgliUpsertAttendances.Update(entity).Property(x => x.Id).IsModified = false;
                        context.SaveChanges();

                        ExternalTimeData ExternalTimeData = new ExternalTimeData();

                        ExternalTimeData.externalCode = entity.ExternalCode;
                        ExternalTimeData.startDate = entity.StartDate;
                        ExternalTimeData.startTime = entity.StartTime;
                        ExternalTimeData.userId = entity.UserId;
                        ExternalTimeData.endTime = entity.EndTime;
                        ExternalTimeData.timeType = entity.TimeType;
                        ExternalTimeData.cust_Latitude = entity.CustLatitude;
                        ExternalTimeData.cust_Longitude = entity.CustLongitude;
                        ExternalTimeData.cust_LocationID = entity.CustLocationId;
                        ExternalTimeData.cust_SigninIP = entity.CustSigninIp;
                        ExternalTimeData.cust_SignoutIP = entity.CustSignoutIp;

                        await _sfInterfaceHelper.UpsertAttendance(ExternalTimeData, requestFromMobileApp);
                    }
                    else
                        result.Error = getCustomErrorObject(ErrorMessageKeys.NoCheckInError);
                }

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                result = null;
            }
        }

        public List<GetAttendanceDetail> GetAttendanceDetailsFromAZForSP(GetAttendanceDetailsFromSF request)
        {
            List<GetAttendanceDetail> getAttendanceDetailResult = new List<GetAttendanceDetail>();

            List<FgliUpsertAttendance> FgliUpsertAttendance = new List<FgliUpsertAttendance>();

            if (string.IsNullOrWhiteSpace(request.EmailID))
            {
                FgliUpsertAttendance = context.FgliUpsertAttendances.Where(a => a.StartDate >= request.StartDate && a.StartDate <= request.EndDate).ToList();
            }
            else
            {
                FgliUser user = context.FgliUsers.Where(a => a.BusinessEmail == request.EmailID).FirstOrDefault();
                if (user != null)
                {
                    FgliUpsertAttendance = context.FgliUpsertAttendances.Where(a => a.UserId == user.UserId && a.StartDate >= request.StartDate && a.StartDate <= request.EndDate).ToList();
                }
            }

            List<FgliLocation> locations = context.FgliLocations.ToList();

            foreach (FgliUpsertAttendance item in FgliUpsertAttendance.OrderByDescending(o => o.StartDate))
            {
                TimeSpan ts = (item.EndTime.Value - item.StartTime.Value);
                GetAttendanceDetail getAttendanceDetail = new GetAttendanceDetail();
                getAttendanceDetail.business_email = getEmailId(item.UserId);
                getAttendanceDetail.cust_SigninIP = item.CustSigninIp;
                getAttendanceDetail.cust_SignoutIP = item.CustSignoutIp;
                getAttendanceDetail.hours = Convert.ToString(ts.TotalHours);

                getAttendanceDetail.externalCode = item.ExternalCode;
                //getAttendanceDetail.costCenter = item.costCenter;
                getAttendanceDetail.timeType = item.TimeType;
                getAttendanceDetail.userId = item.UserId;
                getAttendanceDetail.userName = getUserName(item.UserId);
                getAttendanceDetail.cust_Latitude = item.CustLatitude;
                getAttendanceDetail.cust_Longitude = item.CustLongitude;
                getAttendanceDetail.lat_long = $"{item.CustLatitude},{item.CustLongitude}";
                getAttendanceDetail.cust_LocationID = item.CustLocationId;
                getAttendanceDetail.startTime = convertDateTime(item.StartTime, "hh:mm tt").Replace(":", ".");
                getAttendanceDetail.endTime = convertDateTime(item.EndTime, "hh:mm tt").Replace(":", ".");
                getAttendanceDetail.startDate = convertDateTime(item.StartDate, "dd-MM-yyyy");

                string locationDescription = "HOME";

                if (locations.Where(o => o.ExternalCode == item.CustLocationId).ToList().Count == 1)
                {
                    FgliLocation markedLocation = locations.Where(o => o.ExternalCode == item.CustLocationId).ToList()[0];

                    if (markedLocation != null) locationDescription = markedLocation.ExternalName;
                    if (string.IsNullOrWhiteSpace(locationDescription)) locationDescription = string.Empty;
                }

                getAttendanceDetail.location_description = locationDescription;

                getAttendanceDetailResult.Add(getAttendanceDetail);
            }

            return getAttendanceDetailResult;
        }


        public IEnumerable<TempFgliUpsertAttendance> GetAttendanceHistoryFromAZForMobile(int userId, int count)
        {
            try
            {

                IEnumerable<FgliUpsertAttendance> FgliUpsertAttendance = new List<FgliUpsertAttendance>();
                IEnumerable<FgliUpsertAttendance> FinalFgliUpsertAttendance = new List<FgliUpsertAttendance>();
                IList<TempFgliUpsertAttendance> FgliUpsertAttendanceTemp = new List<TempFgliUpsertAttendance>();

                if (userId.ToString() != null)
                {
                    var firstDay = DateTime.Today.AddDays(-count);
                    FgliUpsertAttendance = context.FgliUpsertAttendances.Where(o => o.UserId == userId.ToString() && o.StartDate >= firstDay).ToList();
                }

                foreach (FgliUpsertAttendance Attendance in FgliUpsertAttendance.OrderByDescending(o => o.StartDate.Value))
                {
                    TempFgliUpsertAttendance temp = new TempFgliUpsertAttendance();
                    temp.Id = Attendance.Id;
                    temp.UserId = Attendance.UserId;
                    temp.ExternalCode = Attendance.ExternalCode;
                    temp.StartDate = convertDateTime(Attendance.StartDate, "dd-MM-yyyy");
                    temp.StartTime = convertDateTime(Attendance.StartTime, "hh:mm tt").Replace(":", ".");
                    temp.EndTime = convertDateTime(Attendance.EndTime, "hh:mm tt").Replace(":", ".");
                    temp.TimeType = Attendance.TimeType;
                    temp.CustLatitude = Attendance.CustLatitude;
                    temp.CustLocationId = Attendance.CustLocationId;
                    temp.CustLongitude = Attendance.CustLongitude;
                    temp.CustSigninIp = Attendance.CustSigninIp;
                    temp.CustSignoutIp = Attendance.CustSignoutIp;

                    FgliUpsertAttendanceTemp.Add(temp);
                }

                return FgliUpsertAttendanceTemp;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<TempFgliUpsertAttendance>> GetAttendanceHistoryFromSFForMobile(int userId)
        {
            try
            {
                IList<TempFgliUpsertAttendance> FgliUpsertAttendanceTemp = new List<TempFgliUpsertAttendance>();

                List<ExternalTimeDatas> employeeTimeHistory = await _sfInterfaceHelper.GetEmployeeTimeHistory(Convert.ToString(userId));

                List<ExternalTimeDatas> attendanceHistory = employeeTimeHistory.Where(o => o.startDate.HasValue && o.timeType == Constants.AttendanceTimeType).ToList();

                List<ExternalTimeDatas> attrHistory = getAttendanceRegularizationSplitups(employeeTimeHistory.Where(o => o.startDate.HasValue && o.timeType == Constants.AttendanceRegularizationTimeType).ToList());

                attendanceHistory = attendanceHistory.Concat(attrHistory).ToList();

                foreach (ExternalTimeDatas attendance in attendanceHistory.OrderByDescending(o => o.startDate.Value))
                {
                    TempFgliUpsertAttendance temp = new TempFgliUpsertAttendance();
                    //temp.Id = attendance.Id;
                    temp.UserId = attendance.userId;
                    temp.ExternalCode = attendance.externalCode;
                    temp.StartDate = convertDateTime(attendance.startDate, "dd-MM-yyyy");

                    if (!attendance.startTime.HasValue) attendance.startTime = new DateTime(1970, 1, 1, 9, 30, 00);
                    if (!attendance.endTime.HasValue) attendance.endTime = new DateTime(1970, 1, 1, 18, 00, 00);

                    temp.StartTime = convertDateTime(attendance.startTime, "hh:mm tt").Replace(":", ".");
                    temp.EndTime = convertDateTime(attendance.endTime, "hh:mm tt").Replace(":", ".");
                    temp.TimeType = attendance.timeType;
                    temp.CustLatitude = attendance.cust_Latitude;
                    temp.CustLocationId = attendance.cust_LocationID;
                    temp.CustLongitude = attendance.cust_Longitude;
                    temp.CustSigninIp = attendance.cust_SigninIP;
                    temp.CustSignoutIp = attendance.cust_SignoutIP;

                    FgliUpsertAttendanceTemp.Add(temp);
                }

                return FgliUpsertAttendanceTemp;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<TimeData>  GetAttendanceHistoryFromSFForMobileNew(int userId)
        {

            ExternalTimeData1 externalTimeData1 = new ExternalTimeData1();

            externalTimeData1.EmployeeTime = new EmployeeTime1();
            externalTimeData1.EmployeeTime.userId = userId.ToString();


            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var byteArray = Encoding.ASCII.GetBytes(_sfInterfaceCredentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    string requestUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.AttenHistory}";

                    string postBody = JsonConvert.SerializeObject(externalTimeData1);

                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = new Uri(requestUrl),
                        Content = new StringContent(postBody, Encoding.UTF8, "application/json")
                    };
                    client.Timeout = TimeSpan.FromMinutes(5);
                    var response = await client.SendAsync(request);
                    string responseString = await response.Content.ReadAsStringAsync();

              

                    TimeData timeData = JsonConvert.DeserializeObject<TimeData>(responseString);

                    return timeData;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public async Task<IEnumerable<TempFgliUpsertAttendance>> GetAttendanceHistoryForCurrentDayFromSFForIntranet(int userId)
        {
            try
            {
                IList<TempFgliUpsertAttendance> FgliUpsertAttendanceTemp = new List<TempFgliUpsertAttendance>();

                List<ExternalTimeDatas> employeeTimeHistory = null;

                try
                {
                    //employeeTimeHistory = new List<ExternalTimeDatas>();
                    if (_environment == Constants.DevEnv)
                        employeeTimeHistory = await _sfInterfaceHelper.GetEmployeeTimeHistory(Convert.ToString(userId));
                    else
                        employeeTimeHistory = await _sfInterfaceHelper.GetEmployeeTimeValidateForAttendance(Convert.ToString(userId));
                }
                catch (Exception)
                {
                    throw;
                }

                List<ExternalTimeDatas> attendanceHistory = employeeTimeHistory.Where(o => o.startDate.HasValue && o.timeType == Constants.AttendanceTimeType).ToList();

                List<ExternalTimeDatas> attrHistory = getAttendanceRegularizationSplitups(employeeTimeHistory.Where(o => o.startDate.HasValue && o.timeType == Constants.AttendanceRegularizationTimeType).ToList());

                attendanceHistory = attendanceHistory.Concat(attrHistory).ToList();

                foreach (ExternalTimeDatas attendance in attendanceHistory.OrderByDescending(o => o.startDate.Value))
                {
                    TempFgliUpsertAttendance temp = new TempFgliUpsertAttendance();
                    //temp.Id = attendance.Id;
                    temp.UserId = attendance.userId;
                    temp.ExternalCode = attendance.externalCode;
                    temp.StartDate = convertDateTime(attendance.startDate, "dd-MM-yyyy");

                    if (!attendance.startTime.HasValue) attendance.startTime = new DateTime(1970, 1, 1, 9, 30, 00);
                    if (!attendance.endTime.HasValue) attendance.endTime = new DateTime(1970, 1, 1, 18, 00, 00);

                    temp.StartTime = convertDateTime(attendance.startTime, "hh:mm tt").Replace(":", ".");
                    temp.EndTime = convertDateTime(attendance.endTime, "hh:mm tt").Replace(":", ".");
                    temp.TimeType = attendance.timeType;
                    temp.CustLatitude = attendance.cust_Latitude;
                    temp.CustLocationId = attendance.cust_LocationID;
                    temp.CustLongitude = attendance.cust_Longitude;
                    temp.CustSigninIp = attendance.cust_SigninIP;
                    temp.CustSignoutIp = attendance.cust_SignoutIP;

                    FgliUpsertAttendanceTemp.Add(temp);
                }

                return FgliUpsertAttendanceTemp;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public string convertDateTime(DateTime? value, string format)
        {
            return value?.ToString(format);
        }

        //public GenerateOTPResponse GenerateandSentOTP(GenarateOTP genarateOTP)
        //{
        //    GenerateOTPResponse result = new GenerateOTPResponse();

        //    try
        //    {
        //        var entity = context.FgliUsers.Where(o => DateTime.Compare(o.Dob.Value, genarateOTP.dob) == 0 && o.MobileNumber == genarateOTP.mobile_number && !string.IsNullOrWhiteSpace(o.UserStatus) && o.UserStatus.ToUpper() == Constants.StatusActive).FirstOrDefault();

        //        var entityInActive = context.FgliUsers.Where(o => DateTime.Compare(o.Dob.Value, genarateOTP.dob) == 0 && o.MobileNumber == genarateOTP.mobile_number && !string.IsNullOrWhiteSpace(o.UserStatus) && o.UserStatus.ToUpper() == Constants.StatusInActive).FirstOrDefault();

        //        if (entity != null && entity.BusinessEmail.ToLower() == genarateOTP.business_email.ToLower())
        //        {
        //            bool validToCreateOTP = isValidTimeToGenerateOTP(ref entity);

        //            if (validToCreateOTP)
        //            {
        //                string[] saAllowedCharacters = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" };
        //                string sRandomOTP = GenerateRandomOTP(6, saAllowedCharacters);
        //                entity.AccessCode = sRandomOTP;

        //                entity.OtpExpiryDate = getDateTimeIST().AddSeconds(_appRemoteConfig.OTPExpiryTimeInSeconds);

        //                context.FgliUsers.Update(entity).Property(x => x.Id).IsModified = false;
        //                context.SaveChanges();

        //                SMSGatewayHelper.sendSMS(genarateOTP.mobile_number, SMSGatewayHelper.getSMSText(sRandomOTP), _smsSettings).Wait();
        //            }
        //            else
        //                result.Error = getCustomErrorObject(ErrorMessageKeys.OTPLimitCrossed);
        //        }
        //        else if (entityInActive != null && entityInActive.BusinessEmail.ToLower() == genarateOTP.business_email.ToLower())
        //            result.Error = getCustomErrorObject(ErrorMessageKeys.UserInactive);
        //        else
        //            result.Error = getCustomErrorObject(ErrorMessageKeys.LoginUserNotFound);

        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //    finally
        //    {
        //        result = null;
        //    }
        //}
        public void SendMailforNotificationAlert(List<string> mailIds, string body)
        {
            MailMessage message = new MailMessage();
            message.From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromEmailDisplayName);
            for(int i=0;i<mailIds.Count; i++)
            {
                message.To.Add(mailIds[i]);
            }
            message.Subject = "Error Alert !";
            message.Body = body;
            message.IsBodyHtml = true;
            SmtpClient SmtpClient = new SmtpClient();
            SmtpClient.Credentials = new System.Net.NetworkCredential(_emailSettings?.FromEmail?.Trim(), _emailSettings?.FromEmailPaswword?.Trim());
            SmtpClient.Host = "smtp.office365.com";
            SmtpClient.Port = 587;
            SmtpClient.EnableSsl = true;
            SmtpClient.Send(message);
        }
        public ManageNotificationLogs ManageNotificationLogs()
        {
            var response = new ManageNotificationLogs();
            try
            {
                if (context.TrackErrorLogs.Any(x => x.Status == Constants.InProgress))
                {
                    var Items = context.TrackErrorLogs.OrderByDescending(x => x.CreatedTimestamp).FirstOrDefault();
                    if (Items != null && Items.Status == Constants.InProgress)
                    {
                        switch (Items.ErrorType)
                        {
                            case Constants.DB:
                                SendMailforNotificationAlert(_appRemoteConfig.MailIdsForErrorLogHandle, getErrorNotificationBody(Items.ErrorMessage));
                                break;
                            case Constants.SF:
                                SendMailforNotificationAlert(_appRemoteConfig.MailIdsForErrorLogHandle, getErrorNotificationBody(Items.ErrorMessage));
                                break;
                            case Constants.Cognitive:
                                SendMailforNotificationAlert(_appRemoteConfig.MailIdsForErrorLogHandle, getErrorNotificationBody(Items.ErrorMessage));
                                break;
                            case Constants.iOS:
                                SendMailforNotificationAlert(_appRemoteConfig.MailIdsForErrorLogHandle, getErrorNotificationBody(Items.ErrorMessage));
                                break;
                            case Constants.Android:
                                SendMailforNotificationAlert(_appRemoteConfig.MailIdsForErrorLogHandle, getErrorNotificationBody(Items.ErrorMessage));
                                break;
                            default:
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.Error = getCustomErrorObject(ex.Message);
            }
            return response;
        }


        public void CreateNotificationLogs(string ErrorType, string ErrorMessage)
        {
            var response = string.Empty;
            try
            {
                var ExistError = context.TrackErrorLogs.Where(x => x.ErrorType == ErrorType && x.ErrorMessage == ErrorMessage && x.Status == Constants.InProgress).FirstOrDefault();
                if (ExistError == null)
                {
                    var TrackItem = new TrackErrorLog();
                    TrackItem.ErrorType = ErrorType;
                    TrackItem.Status = Constants.InProgress;
                    TrackItem.CreatedTimestamp = DateTime.Now;
                    TrackItem.ErrorMessage = ErrorMessage;
                    context.TrackErrorLogs.Add(TrackItem);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                response = ex.Message;
            }
        }
        public GenerateOTPResponse GenerateandSentOTP(GenarateOTP genarateOTP)
        {
            GenerateOTPResponse result = new GenerateOTPResponse();

            try
            {
                bool res = checkforAttempts(genarateOTP);
                //  bool res = true;

                if (!res)
                {
                    result.Error = getCustomErrorObject(ErrorMessageKeys.LoginLimitCrossed);
                }
                else
                {
                    var entity = context.FgliUsers.Where(o => DateTime.Compare(o.Dob.Value, genarateOTP.dob) == 0 && o.MobileNumber == genarateOTP.mobile_number && !string.IsNullOrWhiteSpace(o.UserStatus) && o.UserStatus.ToUpper() == Constants.StatusActive).FirstOrDefault();

                    var entityInActive = context.FgliUsers.Where(o => DateTime.Compare(o.Dob.Value, genarateOTP.dob) == 0 && o.MobileNumber == genarateOTP.mobile_number && !string.IsNullOrWhiteSpace(o.UserStatus) && o.UserStatus.ToUpper() == Constants.StatusInActive).FirstOrDefault();

                    if (entity != null && entity.BusinessEmail.ToLower() == genarateOTP.business_email.ToLower())
                    {
                        bool validToCreateOTP = isValidTimeToGenerateOTP(ref entity);

                        if (validToCreateOTP)
                        {
                            string[] saAllowedCharacters = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" };
                            string sRandomOTP = GenerateRandomOTP(6, saAllowedCharacters);
                            entity.AccessCode = sRandomOTP;

                            entity.OtpExpiryDate = getDateTimeIST().AddSeconds(_appRemoteConfig.OTPExpiryTimeInSeconds);

                            context.FgliUsers.Update(entity).Property(x => x.Id).IsModified = false;
                            context.SaveChanges();

                            SMSGatewayHelper.sendSMS(genarateOTP.mobile_number, SMSGatewayHelper.getSMSText(sRandomOTP), _smsSettings).Wait();
                        }
                        else
                            result.Error = getCustomErrorObject(ErrorMessageKeys.OTPLimitCrossed);
                    }
                    else if (entityInActive != null && entityInActive.BusinessEmail.ToLower() == genarateOTP.business_email.ToLower())
                        result.Error = getCustomErrorObject(ErrorMessageKeys.UserInactive);
                    else
                    {
                        result.Error = getCustomErrorObject(ErrorMessageKeys.LoginUserNotFound);
                        //BruteForce Attack Sol
                        FgliUser fgliUser = context.FgliUsers.Where(o => o.MobileNumber == genarateOTP.mobile_number).FirstOrDefault();

                        if (fgliUser != null)
                        {
                            if (fgliUser.BusinessEmail.ToLower() == genarateOTP.business_email.ToLower())
                            {
                                DateTime dtNow = getDateTimeIST();
                                if (!fgliUser.LoginAttempts.HasValue || !fgliUser.LastLoginAt.HasValue)
                                {

                                    fgliUser.LoginAttempts = 1;
                                    fgliUser.LastLoginAt = dtNow;
                                }
                                else
                                {
                                    fgliUser.LoginAttempts += 1;
                                    fgliUser.LastLoginAt = dtNow;
                                }
                                context.FgliUsers.Update(fgliUser).Property(x => x.Id).IsModified = false;
                                context.SaveChanges();
                            }

                        }
                        else
                        {
                            result.Error = getCustomErrorObject(ErrorMessageKeys.LoginUserNotFound);
                        }
                        //END
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                result = null;
            }
        }


        public bool checkforAttempts(GenarateOTP genarateOTP)
        {
            bool ret = true;
            DateTime dtNow = getDateTimeIST();
            FgliUser fgliUser = context.FgliUsers.Where(o => o.MobileNumber == genarateOTP.mobile_number).FirstOrDefault();
            if (fgliUser != null)
            {
                if (fgliUser.BusinessEmail.ToLower() == genarateOTP.business_email.ToLower())
                {

                    if (!fgliUser.LoginAttempts.HasValue || !fgliUser.LastLoginAt.HasValue)
                    {
                        ret = true;
                    }
                    else
                    {
                        TimeSpan ts = (dtNow - fgliUser.LastLoginAt.Value);
                       // CreateErrorLogs("Time lapse between last attempt: Days:" + ts.Days.ToString() + "Hours" + ts.Hours.ToString() + "Mins:" + ts.Minutes.ToString(), "");
                        if (fgliUser.LoginAttempts >= 5)
                        {
                            if (ts.Minutes < 60)//1 hr
                            {
                                ret = false;
                            }
                        }
                        if (ts.Minutes >= 60 || ts.Days >= 1 || ts.Hours >= 1)//1 hr or next day
                        {
                            fgliUser.LastLoginAt = getDateTimeIST();
                            fgliUser.LoginAttempts = 0;
                            ret = true;
                        }
                    }

                }
            }


            return ret;
        }

        private bool isValidTimeToGenerateOTP(ref FgliUser entity)
        {
            DateTime dtNow = getDateTimeIST();

            if (!entity.LastOtpGeneratedAt.HasValue || !entity.GenerateOtpAttempts.HasValue)
            {
                entity.LastOtpGeneratedAt = dtNow;
                entity.GenerateOtpAttempts = 1;
                return true;
            }

            TimeSpan ts = (dtNow - entity.LastOtpGeneratedAt.Value);

            //Allow OTP genereation - within 3 minutes - ALLOWED if the max attempts not reached
            if (ts.Minutes <= Constants.MaxMintuesAllowedToGenerateOTPBeforeLocking)
            {
                if (entity.GenerateOtpAttempts.Value < Constants.MaxAllowedAttempts)
                {
                    entity.GenerateOtpAttempts += 1;
                    return true;
                }
            }
            //Allow OTP generation - after the allowedmintues and cool down minutes
            //Allow OTP generation - if max attempt not reached in ALLOWED time (which means valid user not bruteforce attack)
            else if (ts.Minutes >= (Constants.MaxMintuesAllowedToGenerateOTPBeforeLocking + Constants.MaxCoolDownPeriodMinutesLocking) || entity.GenerateOtpAttempts.Value < Constants.MaxAllowedAttempts)
            {
                entity.LastOtpGeneratedAt = getDateTimeIST();
                entity.GenerateOtpAttempts = 1;
                return true;
            }

            return false;
        }


        public ValidateOTPResponse ValidateOTP(ValidateOTP validateOTP)
        {
            ValidateOTPResponse response = new ValidateOTPResponse();
            TempFgliUsers fgliUserTemp;

            try
            {
                DateTime dtNow = getDateTimeIST();
                FgliUser entity = context.FgliUsers.Where(o => o.MobileNumber == validateOTP.mobile_number && o.AccessCode == validateOTP.access_code).FirstOrDefault();

                if (entity != null)
                {
                    if (entity.OtpExpiryDate >= dtNow)
                    {
                        fgliUserTemp = JsonConvert.DeserializeObject<TempFgliUsers>(JsonConvert.SerializeObject(entity));
                        response.UserInfo = fgliUserTemp;
                        string locationId = string.Empty;
                        response.UserInfo.MarkedAttendanceForToday = isMarkedAttendanceForDate(entity.UserId, getDateTimeIST().Date, out locationId);
                        response.UserInfo.CheckedInLocation = locationId;
                        response.UserInfo.CheckedOutManuallyForToday = isManuallyCheckedOutAttendanceForDate(entity.UserId, getDateTimeIST().Date);
                        response.UserInfo.EligibleForManagerApproval = isEligibleForManagerApproval(entity.FgliCategory);

                        string userApiKey = generateAPIKeyForUser();
                        response.UserInfo.ApiKey = userApiKey;

                        entity.ApiKey = userApiKey;
                        entity.AccessCode = null;

                        entity.DeviceId = validateOTP.device_id;
                        entity.DeviceType = validateOTP.device_type;

                        context.FgliUsers.Update(entity).Property(x => x.Id).IsModified = false;
                        context.SaveChanges();


                        FgliUserDevice entityDevice = context.FgliUserDevices.Where(o => o.UserId == entity.UserId && o.DeviceId == validateOTP.device_id).FirstOrDefault();

                        if (entityDevice == null)
                        {
                            entityDevice = new FgliUserDevice();
                            entityDevice.UserId = entity.UserId;
                            entityDevice.DeviceId = validateOTP.device_id;
                            entityDevice.DeviceType = validateOTP.device_type;

                            context.Add(entityDevice);
                            context.SaveChanges();
                        }
                    }
                    else
                        response.Error = getCustomErrorObject(ErrorMessageKeys.ValidateOTPFailed);
                }
                else
                    response.Error = getCustomErrorObject(ErrorMessageKeys.ValidateOTPFailed);

                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                response = null;
            }
        }
        public async Task<EmployeeCalendar> GetEmployeeCalendar(string UserId1)
        {
            EmployeeCalendar Response = new EmployeeCalendar();
            Response.PresentDates = new List<PresentDate>();
            Response.AbsentDates = new List<AbsentDate>();
            Response.WeekOff = new List<RandomDate>();
            Response.PublicHolidays = new List<RandomDate>();
            var leaveTypes = context.FgliLeaveTypes.ToList();
            try
            {
                // Get holidays from SF Holiday Api
                var holidays = await _sfInterfaceHelper.Holidays("100");
                var test = holidays.Contains("");
                string json = System.IO.File.ReadAllText("HolidayMaster.json");

                HolidayList jsonObj = Newtonsoft.Json.JsonConvert.DeserializeObject<HolidayList>(json);

                var holidayResponse = JsonConvert.DeserializeObject<HolidayAssignmentObj>(holidays.ToString());

                holidayResponse.HolidayAssignment.HolidayAssignment.ForEach(x =>
                {
                    var holidayName = jsonObj.HolidayMaster.Where(c => c.HolidayCode == x.holiday || c.AlternateCode == x.holiday)?.Select(d => d.HolidayName)?.FirstOrDefault();
                    if (x.holiday.ToLower() == "nwd")
                    {
                        Response.WeekOff.Add(new RandomDate
                        {
                            date = x.date,
                            decription = holidayName
                        });
                    }
                    else
                    {
                        Response.PublicHolidays.Add(new RandomDate
                        {
                            date = x.date,
                            decription = holidayName
                        });

                    }
                });

                // Get ATT && ATTR results from SF Api
                List<ExternalTimeDatas> employeeTimeHistory = await _sfInterfaceHelper.GetEmployeeTimeHistory("100");


                employeeTimeHistory.Where(o => o.timeType == Helpers.Constants.AttendanceTimeType).ToList().ForEach(x =>
                {
                    Response.PresentDates.Add(new PresentDate { date = x.startDate, decription = "Attendance" });
                }
                );
                employeeTimeHistory.Where(o => o.timeType == "ATTR1").ToList().ForEach(x =>
                {
                    Response.PresentDates.Add(new PresentDate { date = x.startDate, decription = "Attendance Regularization" });
                }
               );

                //generate 6 month dates for absence
                DateTime currentDate = DateTime.Now;
                List<DateTime> RandomDates = new List<DateTime>();
                RandomDates = Enumerable.Range(1, 180).Select(offset => currentDate.AddDays(-offset)).ToList();
                var holidayDates = holidayResponse.HolidayAssignment.HolidayAssignment.Select(x => x.date).ToList();
                List<DateTime?> presentDays = Response.PresentDates.Select(x => x.date).ToList();
                foreach (var absent in RandomDates)
                {
                    if (presentDays.Any(d => d?.Month == absent.Month && d?.Day == absent.Day && d?.Year == absent.Year) || holidayDates.Any(d => d.Month == absent.Month && d.Day == absent.Day && d.Year == absent.Year))
                    {
                        continue;
                    }
                    else
                    {
                        var leave = employeeTimeHistory.Where(d => d.startDate?.Month == absent.Month && d.startDate?.Day == absent.Day && d.startDate?.Year == absent.Year && d.timeType != Helpers.Constants.AttendanceTimeType && d.timeType != "ATTR1").FirstOrDefault();
                        if (leave != null)
                        {
                            var leaveName = leaveTypes.FirstOrDefault(x => x.LeavetypeShortcode == leave.timeType).LeavetypeName;
                            Response.AbsentDates.Add(new AbsentDate { date = absent, decription = leaveName });
                        }
                        else
                        {
                            Response.AbsentDates.Add(new AbsentDate { date = absent, decription = "Absent" });
                        }
                    }
                }

                return Response;
            }
            catch (Exception ex)
            {
                Response.Error = getCustomErrorObject(ex.Message);
                return Response;
            }

        }

        public LogOutAppResponse LogOutApp(string userId)
        {
            LogOutAppResponse response = new LogOutAppResponse();

            try
            {
                FgliUser entity = context.FgliUsers.Where(o => o.UserId == userId).FirstOrDefault();

                if (entity != null)
                {
                    entity.ApiKey = null;
                    context.FgliUsers.Update(entity).Property(x => x.Id).IsModified = false;
                    context.SaveChanges();
                }
                else
                    response.Error = getCustomErrorObject(ErrorMessageKeys.InvalidLogOut);

                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                response = null;
            }
        }
        public FgliUser ValidateAccessCode(ValidateAccessCode validateAccessCode, string IsFirstTime)
        {
            FgliUser entity = context.FgliUsers.Where(o => o.MobileNumber == validateAccessCode.mobile_number && o.AccessCode == validateAccessCode.access_code).FirstOrDefault();

            if (entity == null)
            {
                return null;
            }
            else
            {
                if (IsFirstTime != null)
                {
                    entity.IsFirstTime = IsFirstTime;

                    context.FgliUsers.Update(entity).Property(x => x.Id).IsModified = false;
                    context.SaveChanges();

                    UpdateUserDeviceDetails(validateAccessCode);

                }
                return entity;
            }
        }

        public IEnumerable<FgliLocation> GetLocations()
        {
            try
            {
                IEnumerable<FgliLocation> FgliLocations;

                try
                {
                    FgliLocations = context.FgliLocations.ToList();
                    return FgliLocations;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public string DetectFirstTimeUser(DetectFirstTimeUser detectFirstTimeUser)
        {
            try
            {
                var entity = context.FgliUsers.Where(o => o.MobileNumber == detectFirstTimeUser.mobile_number).FirstOrDefault();

                if (entity == null)
                {
                    return null;
                }

                return entity.IsFirstTime;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public IEnumerable<FgliUserPhoto> GetUploadedPhotosFromDB(string userId)
        {
            IEnumerable<FgliUserPhoto> userPhotos;

            userPhotos = context.FgliUserPhotos.Where(o => o.UserId == userId).ToList();
            return userPhotos;
        }
        public IEnumerable<FgliUserPhoto> GetUploadedPhotoFaceIDsFromDB(string userId)
        {
            IEnumerable<FgliUserPhoto> userPhotos;

            userPhotos = context.FgliUserPhotos.Where(o => o.UserId == userId)
                .Select(o => new FgliUserPhoto
                {
                    UserId = o.UserId,
                    PersistentFaceId = o.PersistentFaceId,
                    Id = o.Id,
                    ImageUrl = ""
                })
                .OrderByDescending(o => o.Id)
               .ToList();

            return userPhotos;
        }

        public FgliUserPhoto GetUploadedPhotoFromDBByFaceId(string userId, string faceid)
        {
            FgliUserPhoto userPhoto;

            userPhoto = context.FgliUserPhotos.Where(o => o.PersistentFaceId == faceid && o.UserId == userId).FirstOrDefault();

            return userPhoto;
        }
        public FgliUserPhoto AddMyPhotosToDB(FgliUserPhoto fgliUserPhoto)
        {
            try
            {
                fgliUserPhoto.CreatedDate = getDateTimeIST();
                fgliUserPhoto.ModifiedDate = getDateTimeIST();
                fgliUserPhoto.SyncedWithSf = false;

                FgliUserPhoto photo = context.FgliUserPhotos.Add(fgliUserPhoto).Entity;
                context.SaveChanges();

                return photo;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public string DeleteMyPhotosFromDB(FgliUserPhoto fgliUserPhoto)
        {
            try
            {
                string response = Constants.failed;

                FgliUserPhoto entity = context.FgliUserPhotos.Where(o => o.UserId == fgliUserPhoto.UserId.ToString() && o.PersistentFaceId == fgliUserPhoto.PersistentFaceId).FirstOrDefault();

                context.FgliUserPhotos.Remove(entity);
                context.SaveChanges();

                response = Constants.success;
                return response;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }



        public FgliUserPhoto handleAddNewPhotoFaceToDB(string userId, string imageUrl, string persistentFaceId)
        {
            //Adding face with face id for user in database
            FgliUserPhoto FgliUserPhotos = new FgliUserPhoto();
            FgliUserPhotos.UserId = userId;
            FgliUserPhotos.ImageUrl = imageUrl;
            FgliUserPhotos.PersistentFaceId = persistentFaceId;

            return AddMyPhotosToDB(FgliUserPhotos);
        }

        public void handleUpdatePersonIdOFSFImageToDB(string userId, string personId, int? photoIdForSfImage, string faceAddErrorForSFImage = "")
        {
            //Updating personid in user table
            FgliUser fgUSer = new FgliUser();
            fgUSer.UserId = userId;
            fgUSer.PersonId = personId;
            fgUSer.PhotoIdForSfImage = photoIdForSfImage;
            fgUSer.CognitiveErrorForSfImage = faceAddErrorForSFImage;

            updatePersonIdAndFirstPicUploadLocation(fgUSer);
        }
        public void handleUpdatePersonIdToDB(string userId, string personId, string latitude, string longitude)
        {
            FgliUser fgUSer = new FgliUser();
            fgUSer.UserId = userId;
            fgUSer.PersonId = personId;

            if (!string.IsNullOrWhiteSpace(latitude))
            {
                fgUSer.FirstPhotoLocLat = latitude;
                fgUSer.FirstPhotoLocLong = longitude;
            }

            updatePersonIdAndFirstPicUploadLocation(fgUSer);
        }

        public async Task<FaceAddResponse> handleSFProfilePicUploadInDB(FgliUser userEntityInfo, Employees employeeFromSF)
        {
            FaceAddResponse faceAddResult = new FaceAddResponse();
            bool isSFPicUpdating = userEntityInfo.PhotoIdForSfImage.HasValue;

            try
            {
                byte[] image;
                image = Convert.FromBase64String(employeeFromSF.photo);

                PersonCreateRequest personCreateRequest = new PersonCreateRequest();
                personCreateRequest.Name = userEntityInfo.UserName;
                personCreateRequest.PersonId = userEntityInfo.PersonId;
                personCreateRequest.Url = employeeFromSF.photo;
                personCreateRequest.UserData = string.Empty;

                faceAddResult = await _iCognitiveHelper.CreatePersonFace(personCreateRequest, image);

                if (faceAddResult.Error == null)
                {
                    FgliUserPhoto photo = handleAddNewPhotoFaceToDB(userEntityInfo.UserId, employeeFromSF.photo, faceAddResult.PersistedFaceId);

                    //If SF Photo already exist, need to delete previous one
                    if (isSFPicUpdating)
                    {
                        var photoEntity = context.FgliUserPhotos.Find(userEntityInfo.PhotoIdForSfImage);

                        if (photoEntity != null)
                        {
                            DeletePersonFaceRequest delRequest = new DeletePersonFaceRequest();
                            delRequest.personId = userEntityInfo.PersonId;
                            delRequest.persistedFaceId = photoEntity.PersistentFaceId;

                            _iCognitiveHelper.DeletePersonFace(delRequest).Wait();

                            DeleteMyPhotosFromDB(photoEntity);
                        }
                    }

                    handleUpdatePersonIdOFSFImageToDB(userEntityInfo.UserId, faceAddResult.PersonId, photo.Id, "");
                }
                else
                    handleUpdatePersonIdOFSFImageToDB(userEntityInfo.UserId, !isSFPicUpdating ? null : userEntityInfo.PersonId, !isSFPicUpdating ? null : userEntityInfo.PhotoIdForSfImage, JsonConvert.SerializeObject(faceAddResult.Error));

                return faceAddResult;
            }
            catch (Exception ex)
            {

                faceAddResult.Error = getCustomErrorObject(ErrorMessageKeys.SyncPhotoError);
                handleUpdatePersonIdOFSFImageToDB(userEntityInfo.UserId, !isSFPicUpdating ? null : userEntityInfo.PersonId, !isSFPicUpdating ? null : userEntityInfo.PhotoIdForSfImage, JsonConvert.SerializeObject(faceAddResult.Error));

                return faceAddResult;
            }
            finally
            {
                faceAddResult = null;
            }
        }

        public void updateAttendanceCheckinStage(string userId, string stageName)
        {
            var userEntity = context.FgliUsers.Where(o => o.UserId == userId).FirstOrDefault();
            userEntity.AttendanceCheckinStage = stageName;

            context.FgliUsers.Update(userEntity).Property(x => x.Id).IsModified = false;
            context.SaveChanges();
        }


        public async Task<LeaveBalanceResponse> LeaveBalance(string userId)
        {
            LeaveBalanceResponse resp = new LeaveBalanceResponse();
            resp.LeaveBalList = new List<LeaveBalanceList>();
           List<string> leavecount = null;
            try
            {
               var leaveBalance  =  await _sfInterfaceHelper.GetLeaveBalanceFromSF(userId);
              
                if (leaveBalance != null)
                {
                    EmpTimeAccountBalancesss emp = JsonConvert.DeserializeObject<EmpTimeAccountBalancesss>(leaveBalance);

                    if (emp != null && emp.EmpTimeAccountBalance != null
                        && emp.EmpTimeAccountBalance.EmpTimeAccountBalance != null
                        && emp.EmpTimeAccountBalance.EmpTimeAccountBalance.Count() > 0)
                    {
                        List<FgliLeaveType> fgliLeaveTypes =await  GetFgliLeaveType();

                        //var leavetype = (from a in emp.EmpTimeAccountBalance.EmpTimeAccountBalance.Where(x => Convert.ToDouble(x.balance) > 0.0).ToList()
                        //                 join b in fgliLeaveTypes on a.timeAccountType.ToLower() equals b.LeavetypeFullcode.ToLower()
                        //                 select b.LeavetypeLeavebalancecontent).ToArray();

                       leavecount = emp.EmpTimeAccountBalance.EmpTimeAccountBalance.Where(x => Convert.ToDouble(x.balance) > 0.0).Select(x => x.balance).ToList();

                        if (fgliLeaveTypes != null && fgliLeaveTypes.Count > 0)
                        {
                            int j = 0;
                            foreach (var i in emp.EmpTimeAccountBalance.EmpTimeAccountBalance)
                            {

                                LeaveBalanceList balList = new LeaveBalanceList();
                                balList.LeaveType = i.timeAccountType;
                                //leavecount[j] = Convert.ToDouble(i.balance).ToString("0.00");
                                balList.LeaveBalance = Convert.ToDouble(i.balance).ToString("0.00");
                                resp.LeaveBalList.Add(balList);
                                j++;
                            }
                        }





                        //if (fgliLeaveTypes != null && fgliLeaveTypes.Count > 0)
                        //{
                        //    for (int i = 0; i < leavecount.Count; i++)
                        //    {
                        //        leavecount[i] = Convert.ToDouble(leavecount[i]).ToString("0.00");
                        //        resp.LeaveBalList.Add(leavecount[i]);
                        //    }
                        //}
                        //else
                        //{
                        //    return leavecount;
                        //}

                    }
     
                

                }
                return resp;
              //  FgliLeaveBalance leaveBalance1 = new FgliLeaveBalance();
                //int SickLeave = 10;
                //leaveBalance.sickLeave = Convert.ToString(SickLeave);
                //int Casualleave = 20;
                //leaveBalance.casualleave = Convert.ToString(Casualleave);
                //int EncashmentLeave = 30;
                //leaveBalance.encashmentLeave = Convert.ToString(EncashmentLeave);

              //  return leaveBalance1;
            }
            catch (Exception ex)
            {
                resp.Error = getCustomErrorObject(ex.Message);
                return resp;

            }

        }
        public async Task<HolidayResponse> HolidayList(string userId)
        {
            HolidayResponse resp = new HolidayResponse();
            try
            {
                var holidays = await _sfInterfaceHelper.Holidays(userId);
                resp.holidayAssignmentObj = JsonConvert.DeserializeObject<HolidayAssignmentObj>(holidays.ToString());
            }
            catch (Exception ex)
            {
                resp.Error = getCustomErrorObject(ex.Message);
            }
            return resp;
        }



        public async Task<RegListResponse> RegularizationList(string userId)
        {
            RegListResponse resp = new RegListResponse();
           
            try
            {
                var regHist = await _sfInterfaceHelper.AttendanceRegularizeHistory(userId);

                if (regHist != null)
                {
                    EmployeeTimesss employeeTimesss = JsonConvert.DeserializeObject<EmployeeTimesss>(regHist.ToString());
                    List<FgliLeaveType> fgliLeaveTypes =await GetFgliLeaveType();
                    var holidays = await _sfInterfaceHelper.Holidays(userId);
                    HolidayAssignmentObj holidayAssignment = JsonConvert.DeserializeObject<HolidayAssignmentObj>(holidays.ToString());


                    if (employeeTimesss != null && employeeTimesss.EmployeeTime != null && employeeTimesss.EmployeeTime.EmployeeTime != null && employeeTimesss.EmployeeTime.EmployeeTime.Count() > 0)
                    {
                        resp.RegList = CreateRegularizeList(employeeTimesss, fgliLeaveTypes, holidayAssignment);

                        //regularizeAttachment = AdaptiveCardHelper.CreateRegularizeAdaptiveCardAttachment();

                       
                        

                      
                    }
                    else
                    {
                        resp.respDescription = "No response";
                    }
                    
                }
                else
                {
                    resp.respDescription = "No response";
                }

         
                return resp;

            }
            catch (Exception ex)
            {
               // resp.Error = getCustomErrorObject(ex.Message);
                return resp;

            }

        }


        public List<object> CreateRegularizeList(EmployeeTimesss attendanceReports, List<FgliLeaveType> fgliLeaveType, HolidayAssignmentObj holidayAssignment)
        {
           
        List<object> date = new List<object>();
            string currentDate = "";
            bool isRegOREnrolled = false, isHoliday = false;
            bool isLeave = false;
               string AttendanceRegularize_Type = "ATTR";
          string Attendance_Type = "ATT";
             string AdaptiveDate_Format = "dd-MM-yyyy";
            string Date_Format = "yyyy-MM-dd";
            string Time_Format = "T00:00:00.000";

            if (attendanceReports != null && attendanceReports.EmployeeTime != null && attendanceReports.EmployeeTime.EmployeeTime != null)
            {
                for (int day = 0; day < 60; day++)
                {
                    isLeave = false;
                    isRegOREnrolled = false;
                    isHoliday = false;

                    if (day != 0)
                    {
                        currentDate = DateTime.Now.AddDays(-day).ToString(Date_Format) + Time_Format;
                    }

                    if (day != 0)
                    {
                        if (attendanceReports.EmployeeTime.EmployeeTime.Where(o => DateTime.Parse(o.endDate) >= DateTime.Parse(currentDate) &&
                                     DateTime.Parse(o.startDate) <= DateTime.Parse(currentDate) &&
                        (o.timeType.ToUpper() == Attendance_Type || o.timeType.ToUpper() == AttendanceRegularize_Type)).ToList().Count > 0)
                        {
                            isRegOREnrolled = true;
                        }

                        if (!isRegOREnrolled)
                        {

                            if (holidayAssignment != null && holidayAssignment.HolidayAssignment != null &&
                                holidayAssignment.HolidayAssignment.HolidayAssignment != null &&
                                holidayAssignment.HolidayAssignment.HolidayAssignment.Count() > 0 &&
                                holidayAssignment.HolidayAssignment.HolidayAssignment.Where(o => (o.date.Date == DateTime.Parse(currentDate).Date)).ToList().Count > 0)
                            {
                                isHoliday = true;
                            }
                        }

                        if (!isRegOREnrolled && !isHoliday)
                        {

                            if (fgliLeaveType != null && fgliLeaveType.Count > 0 && attendanceReports.EmployeeTime.EmployeeTime.Where(o => fgliLeaveType.Any(l => (DateTime.Parse(o.startDate) <= DateTime.Parse(currentDate)
                               && DateTime.Parse(o.endDate) >= DateTime.Parse(currentDate)) && o.timeType.ToUpper() == l.LeavetypeCode)).ToList().Count > 0)//(o.timeType.ToUpper() == LeaveType_Code.PrivilegeLeave_Code
                                                                                                                                                            //|| o.timeType.ToUpper() == LeaveType_Code.CasualLeave_Code || o.timeType.ToUpper() == LeaveType_Code.SickLeave_Code)).ToList().Count > 0)
                            {
                                isLeave = true;
                            }
                        }

                        if (!isLeave && !isRegOREnrolled && !isHoliday && (DateTime.Now.AddDays(-day).DayOfWeek.ToString().ToUpper() != "SATURDAY" && DateTime.Now.AddDays(-day).DayOfWeek.ToString().ToUpper() != "SUNDAY"))
                        {

                            date.Add(new
                            {
                                title = DateTime.Parse(currentDate).Date.ToString(AdaptiveDate_Format),
                                value = DateTime.Parse(currentDate).Date.ToString(AdaptiveDate_Format)
                            });
                        }


                    }

                }

            }

            return date;

        }



        public async Task<UpsertResp> ApplyRegularization(RegularizationReq req)
        {
            UpsertResp resp = new UpsertResp();
            System.DateTime regStartDate, regEndDate;
            bool isEnrolloed = false;
            bool isLeave = false;
            bool isRegularized = false;
            bool isHoliday = false;
            string AdaptiveDate_Format = "dd-MM-yyyy";
            string Date_Format = "yyyy-MM-dd";
            string Time_Format = "T00:00:00.000";
            try
            {
                regStartDate = DateTime.Parse(req.startDate);
                regEndDate = DateTime.Parse((req.endDate));
                var difference = (regEndDate - regStartDate).Days;
                if (regStartDate <= DateTime.Now.AddDays(-1) && regStartDate >= DateTime.Now.AddDays(-60) && regEndDate <= DateTime.Now.AddDays(-1) && regEndDate >= DateTime.Now.AddDays(-60) && regStartDate <= regEndDate)
                {
                    var attendanceRegHistory = await _sfInterfaceHelper.AttendanceRegularizeHistory(req.userId);
                    EmployeeTimesss employeeTimesss = JsonConvert.DeserializeObject<EmployeeTimesss>(attendanceRegHistory.ToString());
                    var holidays = await _sfInterfaceHelper.Holidays(req.userId);
                    HolidayAssignmentObj holidayAssignment = JsonConvert.DeserializeObject<HolidayAssignmentObj>(holidays.ToString());


                    List<FgliLeaveType> fgliLeaveTypes = await GetFgliLeaveType();

                    if (fgliLeaveTypes != null && fgliLeaveTypes.Count > 0)
                    {
                        if (employeeTimesss != null && employeeTimesss.EmployeeTime != null &&
                        employeeTimesss.EmployeeTime.EmployeeTime != null)
                        {

                            for (int day = 0; day <= difference; day++)
                            {
                                isEnrolloed = false;
                                isLeave = false;
                                isRegularized = false;
                                isHoliday = false;

                                string regStartDateIsExits = regStartDate.AddDays(day).ToString(Date_Format) + Time_Format;


                                if (!(employeeTimesss.EmployeeTime.EmployeeTime.Where(o => o.startDate == regStartDateIsExits && o.timeType.ToUpper() == AttendanceRegularize_Constants.Attendance_Type).ToList().Count() == 0))
                                {
                                    resp.res = Message_Content.AttendnaceRegularize_Enrolled;
                                    isEnrolloed = true;
                                    break;
                                }

                                if (holidayAssignment != null && holidayAssignment.HolidayAssignment != null &&
                            holidayAssignment.HolidayAssignment.HolidayAssignment != null &&
                            holidayAssignment.HolidayAssignment.HolidayAssignment.Count() > 0 &&
                            holidayAssignment.HolidayAssignment.HolidayAssignment.Where(o => (o.date.Date == DateTime.Parse(regStartDateIsExits).Date)).ToList().Count > 0)
                                {

                                    resp.res = Message_Content.AttendnaceRegularize_HolidayError;
                                    isHoliday = true;
                                    break;
                                }

                                if (!(employeeTimesss.EmployeeTime.EmployeeTime.Where(o => fgliLeaveTypes.Any(l => DateTime.Parse(o.endDate) >= DateTime.Parse(regStartDateIsExits) &&
                                     DateTime.Parse(o.startDate) <= DateTime.Parse(regStartDateIsExits) &&
                                      // (o.timeType.ToUpper() == LeaveType_Code.PrivilegeLeave_Code || o.timeType.ToUpper() == LeaveType_Code.SickLeave_Code || o.timeType.ToUpper() == LeaveType_Code.CasualLeave_Code)
                                      o.timeType.ToUpper() == l.LeavetypeCode.ToUpper())).ToList().Count() == 0))
                                {

                                    resp.res = Message_Content.AttendnaceRegularize_LeaveApplied;
                                    isLeave = true;
                                    break;
                                }

                                if (!(employeeTimesss.EmployeeTime.EmployeeTime.Where(o => DateTime.Parse(o.endDate) >= DateTime.Parse(regStartDateIsExits) &&
                                     DateTime.Parse(o.startDate) <= DateTime.Parse(regStartDateIsExits) && o.timeType.ToUpper() == AttendanceRegularize_Constants.AttendanceRegularize_Type).ToList().Count() == 0))
                                {

                                    resp.res = Message_Content.AttendnaceRegularize_ExistError;
                                    isRegularized = true;
                                    break;
                                }
                            }

                            if (!isRegularized && !isLeave && !isEnrolloed && !isHoliday)
                                resp = await doRegularize(regStartDate, req.userId, difference);

                        }
                        else
                        {

                            for (int day = 0; day <= difference; day++)
                            {

                                isHoliday = false;

                                string regStartDateIsExits = regStartDate.AddDays(day).ToString(Date_Format) + Time_Format;



                                if (holidayAssignment != null && holidayAssignment.HolidayAssignment != null &&
                            holidayAssignment.HolidayAssignment.HolidayAssignment != null &&
                            holidayAssignment.HolidayAssignment.HolidayAssignment.Count() > 0 &&
                            holidayAssignment.HolidayAssignment.HolidayAssignment.Where(o => (o.date.Date == DateTime.Parse(regStartDateIsExits).Date)).ToList().Count > 0)
                                {
                                    
                                    resp.res = Message_Content.AttendnaceRegularize_HolidayError;
                                    isHoliday = true;
                                    break;
                                }
                            }

                            if (!isHoliday)
                            {
                                resp= await doRegularize(regStartDate,  req.userId, difference);
                            }
                            else
                            {
                               
                                resp.res = Message_Content.AttendnaceRegularize_HolidayError;
                            }
                        }
                    }
                    else
                    {
                       
                        resp.res = Message_Content.LeaveTypeEmpty;
                    }
                }
                else
                {
                   
                    resp.res = Message_Content.AttendnaceRegularize_DateError;
                }
                return resp;
                
            }
            catch (Exception ex)
            {
                resp.Error = getCustomErrorObject(ex.Message);
                return resp;

            }

        }

        public async Task<UpsertResp> ApplyLeave(LeaveRequest req)
        {
            UpsertResp response = new UpsertResp();
            try
            {
                if (req != null && req.startDate != null && req.endDate != null)
                {
                    string startDate = req.startDate;
                    string endDate = req.endDate;
                    string leaveType = req.leaveType;
                    DateTime expectedReturnDate = DateTime.Parse(req.endDate).AddDays(1);
                    string expectedReturnDateParsed = string.Format(DateFormat_Constants.APIDate_Format, expectedReturnDate);

                    var allLeaveResult = await _sfInterfaceHelper.LeaveValidate(req.userId);

                    if (allLeaveResult != null && allLeaveResult != "" && !allLeaveResult.ToLower().Contains(Error_Constants.Error_Name))
                    {

                        string formattedStartDate = string.Format(DateFormat_Constants.APIDate_Format, startDate) + DateFormat_Constants.Time_Format;
                        string formattedEndDate = string.Format(DateFormat_Constants.APIDate_Format, endDate) + DateFormat_Constants.Time_Format;

                        EmployeeTimesss employeeTimessses = JsonConvert.DeserializeObject<EmployeeTimesss>(allLeaveResult);

                        if (employeeTimessses != null && employeeTimessses.EmployeeTime != null && employeeTimessses.EmployeeTime.EmployeeTime != null)
                        {
                            List<FgliLeaveType> fgliLeaveTypes = await GetFgliLeaveType();

                            if (fgliLeaveTypes != null && fgliLeaveTypes.Count > 0)
                            {
                                var resultLeave = employeeTimessses.EmployeeTime.EmployeeTime.Where(o => fgliLeaveTypes.Any(l => o.approvalStatus.ToLower() == Leave_Status.LeaveStatus_Pending &&
                                o.timeType.ToUpper() == l.LeavetypeCode.ToUpper() &&
                                //(o.timeType.ToUpper() == LeaveType_Code.CasualLeave_Code || o.timeType.ToUpper() == LeaveType_Code.PrivilegeLeave_Code || o.timeType.ToUpper() == LeaveType_Code.SickLeave_Code)
                                o.startDate == formattedStartDate)).ToList();

                                var resultATTRStartDate = employeeTimessses.EmployeeTime.EmployeeTime.Where(o => o.timeType.ToUpper() == AttendanceRegularize_Constants.AttendanceRegularize_Type && DateTime.Parse(o.endDate) >= DateTime.Parse(formattedStartDate) &&
                                     DateTime.Parse(o.startDate) <= DateTime.Parse(formattedStartDate)).ToList();
                                var resultATTREndDate = employeeTimessses.EmployeeTime.EmployeeTime.Where(o => o.timeType.ToUpper() == AttendanceRegularize_Constants.AttendanceRegularize_Type && DateTime.Parse(o.endDate) >= DateTime.Parse(formattedEndDate) &&
                                    DateTime.Parse(o.startDate) <= DateTime.Parse(formattedEndDate)).ToList();

                                var resultATT = employeeTimessses.EmployeeTime.EmployeeTime.Where(o => o.timeType.ToUpper() == AttendanceRegularize_Constants.Attendance_Type && o.startDate == formattedStartDate).ToList();

                                if (resultLeave.Count() > 0)
                                {
                                    response.res = Message_Content.LeaveRequest_ExistError;
                                }
                                else if (resultATTREndDate.Count() > 0 || resultATTRStartDate.Count() > 0)
                                {
                                    
                                    response.res = Message_Content.LeaveRequest_AttendanceRegularize;
                                }
                                else if (resultATT.Count() > 0)
                                {
                                   
                                    response.res = Message_Content.LeaveRequest_AttendanceEnrolled;
                                }
                                else
                                {
                                    response = await doUpsertLeave(req.userId, startDate, endDate, leaveType, expectedReturnDateParsed);
                                }
                            }
                            else
                            {
                                
                                response.res = Message_Content.LeaveTypeEmpty;
                            }

                        }
                        else
                        {
                            response = await doUpsertLeave(req.userId, startDate, endDate, leaveType, expectedReturnDateParsed);

                        }


                    }
                    else
                    {
                      
                        response.res = Message_Content.LeaveRequest_DateError;

                    }
                }

                else
                {

                    response.res = Message_Content.LeaveRequest_NoDateError;
                }
                return response;

            }
            catch (Exception ex)
            {
                response.Error = getCustomErrorObject(ex.Message);
                return response;

            }

        }

        public async Task<UserProfileResponse> GetUserProfile(string userId)
        {
            UserProfileResponse resp = new UserProfileResponse();
            try
            {
                FgliUser UserEntity = context.FgliUsers.Where(o => o.UserId == userId).FirstOrDefault();
                if(UserEntity!=null)
                {
                    resp.dOB = UserEntity.Dob.ToString();
                    resp.eMPID = userId.ToString();
                    resp.emailID = UserEntity.BusinessEmail;
                    resp.userName = UserEntity.UserName;
                    resp.mob = UserEntity.MobileNumber;
                    resp.bloodgrp = UserEntity.Bloodgrp;
                    resp.emerContName = UserEntity.EmerContName;
                    resp.emerContRel = UserEntity.EmerContRel;
                    resp.emerContNum = UserEntity.EmerContNum;
                    resp.designation = UserEntity.EmpDesignation;
                    var locations = context.FgliLocations.Where(x => x.ExternalCode == UserEntity.Location).FirstOrDefault();
                    if(locations!=null)
                    {
                        resp.address = $"{locations.LocationAddress}-{locations.LocationPin}";
                    }
                    
                    resp.doj = UserEntity.EmploymentStartDate.ToString();
                }
                else
                { 
                    resp.Error = getCustomErrorObject("User Not found");
                }
            }
            catch (Exception ex)
            {
                resp.Error = getCustomErrorObject(ex.Message);

            }
            return resp;
        }


        #region Private Methods

        private async Task<UpsertResp> doRegularize(DateTime regStartDate, string userId, int difference)
        {
            UpsertResp response = new UpsertResp();
            for (int day = 0; day <= difference; day++)
            {
                AttendnaceRegularize attendanceRegularize = new AttendnaceRegularize();
                attendanceRegularize.regStartDate = regStartDate.AddDays(day).ToString(DateFormat_Constants.Date_Format);
                var result = await _sfInterfaceHelper.AttendanceRegularize(userId, attendanceRegularize);

                LeaveUpsertResponse upsertResponse = null;

                if (result.ToLower().Contains(Error_Constants.Error_Name))
                    upsertResponse = JsonConvert.DeserializeObject<LeaveUpsertResponse>(result);

                if (result.ToLower().Contains(Error_Constants.Error_Name))
                {
                    
                    response.res = attendanceRegularize.regStartDate + " - " + upsertResponse.UpsertResponses.EmployeeTimeUpsertResponse.message.Replace("with the index 0", "");

                    if (day != difference)
                    {
                       
                        response.res = attendanceRegularize.regStartDate + " - " + upsertResponse.UpsertResponses.EmployeeTimeUpsertResponse.message.Replace("with the index 0", "");

                        return response;
                    }
                }
                else
                {

                    if (day == difference)
                    {
                        if (result.ToLower().Contains(SFResponse_KeyWord.SFResponse_OK.ToLower()))
                        {
                            if (difference == 0 || difference == day)
                            {
                                
                                response.res = Message_Content.AttendnaceRegularize_Success;
                                return response;
                            }
                            else
                            {
                               
                                response.res = Message_Content.AttendnaceRegularize_Success_Alternate;
                                return response;
                            }
                        }
                    }
                }
            }
            return response;
        }


        private  async Task<UpsertResp> doUpsertLeave( string userId, string startDate, string endDate, string leaveType, string expectedReturnDateParsed)
        {
            var leaveUpsertResult = await _sfInterfaceHelper.LeaveRequest(userId, startDate, endDate, leaveType, expectedReturnDateParsed);
            LeaveUpsertResponse upsertResponse = null;
            UpsertResp resp = new UpsertResp();
            if (leaveUpsertResult.ToLower().Contains(Error_Constants.Error_Name))
                upsertResponse = JsonConvert.DeserializeObject<LeaveUpsertResponse>(leaveUpsertResult);

            if (!leaveUpsertResult.ToLower().Contains(Error_Constants.Error_Name))
            {

                resp.res = Message_Content.LeaveRequest_Success;
            }
            else
            {
               
                resp.res = upsertResponse.UpsertResponses.EmployeeTimeUpsertResponse.message.Replace("with the index 0", "");
            }
            return resp;
        }




        private async Task<MarkCheckInResponse> validateToProceedCheckIn(string userId, DateTime? startDate)
        {
            MarkCheckInResponse result = new MarkCheckInResponse();

            if (!isMarkedAttendanceForDate(userId, startDate.Value))
            {
                List<ExternalTimeDatas> employeeTimeHistory = null;

                try
                {
                    //employeeTimeHistory = new List<ExternalTimeDatas>();
                    if (_environment == Constants.DevEnv)
                        employeeTimeHistory = await _sfInterfaceHelper.GetEmployeeTimeHistory(userId);
                    else
                        employeeTimeHistory = await _sfInterfaceHelper.GetEmployeeTimeValidateForAttendance(userId);
                }
                catch (Exception)
                {
                    result.Error = getCustomErrorObject(ErrorMessageKeys.SFISSUE);
                    return result;
                }

                List<ExternalTimeDatas> leaveHistory = employeeTimeHistory.Where(o => o.startDate.HasValue && o.endDate.HasValue && o.startDate.Value <= startDate.Value && startDate.Value <= o.endDate && o.timeType != Constants.AttendanceTimeType && o.timeType != Constants.AttendanceRegularizationTimeType).ToList();

                if (leaveHistory.Count > 0)
                    result.Error = getCustomErrorObject(ErrorMessageKeys.CannotCheckinLeaveApplied);
                else
                {
                    List<ExternalTimeDatas> attendanceHistory = employeeTimeHistory.Where(o => o.startDate.HasValue && o.startDate == startDate.Value && o.timeType == Constants.AttendanceTimeType).ToList();

                    if (attendanceHistory.Count > 0)
                        result.Error = getCustomErrorObject(ErrorMessageKeys.CannotCheckinAttendanceApplied);
                    else
                    {
                        List<ExternalTimeDatas> attrHistorySplitted = getAttendanceRegularizationSplitups(employeeTimeHistory.Where(o => o.startDate.HasValue && o.timeType == Constants.AttendanceRegularizationTimeType).ToList());

                        List<ExternalTimeDatas> regularizedHistory = attrHistorySplitted.Where(o => o.startDate.HasValue && o.startDate == startDate.Value && o.timeType == Constants.AttendanceRegularizationTimeType).ToList();

                        if (regularizedHistory.Count > 0)
                            result.Error = getCustomErrorObject(ErrorMessageKeys.CannotCheckinAttendanceRegularized);
                    }
                }
            }
            else
                result.Error = getCustomErrorObject(ErrorMessageKeys.CannotCheckinAttendanceApplied);

            return result;
        }

        public async Task<MarkCheckInResponse> validateToProceedCheckInForTodayWithOnlyAttnHistory(string userId, DateTime? startDate)
        {
            MarkCheckInResponse result = new MarkCheckInResponse();

            if (!isMarkedAttendanceForDate(userId, startDate.Value))
            {
                List<ExternalTimeDatas> employeeTimeHistory = null;

                try
                {
                    //employeeTimeHistory = new List<ExternalTimeDatas>();
                    if (_environment == Constants.DevEnv)
                        employeeTimeHistory = await _sfInterfaceHelper.GetEmployeeTimeHistory(userId);
                    else
                        employeeTimeHistory = await _sfInterfaceHelper.GetEmployeeTimeValidateForAttendance(userId);
                }
                catch (Exception)
                {
                    result.Error = getCustomErrorObject(ErrorMessageKeys.SFISSUE);
                    return result;
                }

                List<ExternalTimeDatas> attendanceHistory = employeeTimeHistory.Where(o => o.startDate.HasValue && o.startDate == startDate.Value && o.timeType == Constants.AttendanceTimeType).ToList();

                if (attendanceHistory.Count > 0)
                    result.Error = getCustomErrorObject(ErrorMessageKeys.CannotCheckinAttendanceApplied);
            }
            else
                result.Error = getCustomErrorObject(ErrorMessageKeys.CannotCheckinAttendanceApplied);

            return result;
        }
        private FgliUser updatePersonIdAndFirstPicUploadLocation(FgliUser fgUsr)
        {
            try
            {
                var entity = context.FgliUsers.Find(fgUsr.UserId);

                if (entity == null)
                    return null;
                else
                {
                    entity.PersonId = fgUsr.PersonId;

                    //only save this for first time
                    if (string.IsNullOrWhiteSpace(entity.FirstPhotoLocLat))
                    {
                        entity.FirstPhotoLocLat = fgUsr.FirstPhotoLocLat;
                        entity.FirstPhotoLocLong = fgUsr.FirstPhotoLocLong;
                    }

                    entity.PhotoIdForSfImage = fgUsr.PhotoIdForSfImage;
                    entity.CognitiveErrorForSfImage = fgUsr.CognitiveErrorForSfImage;

                    context.FgliUsers.Update(entity).Property(x => x.Id).IsModified = false;
                    context.SaveChanges();
                }
                return entity;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private string UpdateUserDeviceDetails(ValidateAccessCode validateAccessCode)
        {
            try
            {
                var UserId = context.FgliUsers.Where(o => o.MobileNumber == validateAccessCode.mobile_number && o.BusinessEmail == validateAccessCode.business_email).FirstOrDefault().UserId;

                if (UserId == null)
                {
                    return null;
                }

                var entity = context.FgliUserDevices.Find(UserId);

                if (entity == null)
                {
                    FgliUserDevice FgliUserDevice = new FgliUserDevice();

                    FgliUserDevice.UserId = UserId;
                    FgliUserDevice.DeviceId = validateAccessCode.device_id;
                    FgliUserDevice.ApiKey = "";
                    FgliUserDevice.DeviceType = validateAccessCode.device_type;
                    FgliUserDevice.DeviceModel = "";
                    FgliUserDevice.FcmToken = validateAccessCode.fcm_device_code;

                    context.Add(FgliUserDevice);
                    context.SaveChanges();
                }
                else
                {
                    entity.DeviceId = validateAccessCode.device_id;
                    entity.ApiKey = "";
                    entity.DeviceType = validateAccessCode.device_type;
                    entity.DeviceModel = "";
                    entity.FcmToken = validateAccessCode.fcm_device_code;


                    context.FgliUserDevices.Update(entity).Property(x => x.Id).IsModified = false;
                    context.SaveChanges();
                }
                return "";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private string GenerateRandomOTP(int iOTPLength, string[] saAllowedCharacters)
        {

            string sOTP = String.Empty;

            string sTempChars = String.Empty;

            Random rand = new Random();

            for (int i = 0; i < iOTPLength; i++)

            {

                int p = rand.Next(0, saAllowedCharacters.Length);

                sTempChars = saAllowedCharacters[rand.Next(0, saAllowedCharacters.Length)];

                sOTP += sTempChars;

            }

            return sOTP;
        }

        public bool isMarkedAttendanceForDate(string userId, DateTime date)
        {
            string locationId = string.Empty;

            return isMarkedAttendanceForDate(userId, date, out locationId);
        }
        public bool isMarkedAttendanceForDate(string userId, DateTime date, out string locationId)
        {
            locationId = "";

            var utteranceEntity = context.FgliUpsertAttendances.Where(o => o.UserId == userId && o.StartDate == date.Date).FirstOrDefault();

            if (utteranceEntity != null && !string.IsNullOrWhiteSpace(utteranceEntity.CustLocationId)) locationId = utteranceEntity.CustLocationId;
            return (utteranceEntity != null);
        }

        public bool isTrackedAttendanceTempForDate(string userId, DateTime date)
        {
            string locationId = string.Empty;

            return isTrackedAttendanceTempForDate(userId, date, out locationId);
        }
        public bool isTrackedAttendanceTempForDate(string userId, DateTime date, out string locationId)
        {
            locationId = "";

            var utteranceEntity = context.FgliUpsertAttendanceTemps.Where(o => o.UserId == userId && o.StartDate == date.Date && (o.IsApprovalReq != true || (o.IsApprovalReq == true && o.Status.ToLower() != "rejected"))).FirstOrDefault();

            if (utteranceEntity != null && !string.IsNullOrWhiteSpace(utteranceEntity.CustLocationId)) locationId = utteranceEntity.CustLocationId;

            return (utteranceEntity != null);
        }
        private bool isManuallyCheckedOutAttendanceForDate(string userId, DateTime date)
        {
            var utteranceEntity = context.FgliUpsertAttendances.Where(a => a.UserId == userId && a.StartDate == date.Date).FirstOrDefault();

            return (utteranceEntity != null && utteranceEntity.CheckedOutManually.HasValue && utteranceEntity.CheckedOutManually.Value);
        }

        private async Task<string> generateWelcomeEmailDynamicLink()
        {
            string link = string.Empty;

            //string responseString = string.Empty;
            //HttpClient httpClient = null;
            //HttpResponseMessage response = null;

            //try
            //{
            //    string serverApiKey = _fireBaseSettings.ServerKey; // from fcm
            //    string apiEndpoint = _fireBaseSettings.DLinkApiEndpoint; // from fcm

            //    using (httpClient = new HttpClient())

            //    {
            //        apiEndpoint += serverApiKey;
            //        //This helps to share a common link even to group
            //        string deepLink = string.Format("https://redeem.hugz.app?hugid={0}", hugTranId);

            //        var dynamicPostData = string.Format("https://{0}/?link={1}&apn={2}&ibi={3}&isi={4}&ofl={5}&st={6}&sd={7}&si={8}&efr={9}", "hugz.page.link", deepLink, _fireBaseSettings.Android.PackageName, _fireBaseSettings.iOS.BundleId, _fireBaseSettings.iOS.AppStoreId, "https://www.hugz.app", string.Format("Here's a hug from {0}", senderName), hugg_message, ocsnImageUrl, 1);
            //        var postObject = new
            //        {
            //            longDynamicLink = dynamicPostData
            //        };

            //        HttpContent postContent = new StringContent(JsonConvert.SerializeObject(postObject), Encoding.UTF8, "application/json");
            //        response = await httpClient.PostAsync(new Uri(apiEndpoint), postContent);
            //        response.EnsureSuccessStatusCode();
            //        responseString = await response.Content.ReadAsStringAsync();

            //        DynamicLinkResponse resp = JsonConvert.DeserializeObject<DynamicLinkResponse>(responseString);
            //        link = resp.shortLink;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    throw;
            //}

            return link;
        }

        private async Task<string> generateApproveEmailDynamicLink(string message, string senderName, int id, string approverId)
        {
            HttpClient httpClient = null;
            HttpResponseMessage response = null;
            string link = string.Empty;
            string responseString = string.Empty;
            string serverApiKey = _fireBaseSettings.ApiKey; // from fcm note:- it's not server key its a webapi key
            string apiEndpoint = _fireBaseSettings.DLinkApiEndpoint; // from fcm
            string dynamicLinkDomain = _fireBaseSettings.DeepLinkDomain; // from fcm
            //string deepLink = string.Format("https://fgliattendance.page.link.app?id={0}&approverId={1}", id, approverId); //Need to change dynamic deeplink content when its needed not mandatory

            string deepLink = string.Format("https://fgliattendance.page.link.app?id={0}", id + "," + approverId); //Need to change dynamic deeplink content when its needed not mandatory
            try
            {
                using (httpClient = new HttpClient())

                {
                    apiEndpoint += serverApiKey;

                    var dynamicPostData =
                       string.Format("https://{0}/?link={1}&apn={2}&ibi={3}&isi={4}&ofl={5}&st={6}&sd={7}&efr={8}",
                        dynamicLinkDomain,
                        deepLink,
                        _fireBaseSettings.Android.PackageName,
                        _fireBaseSettings.iOS.BundleId,
                        _fireBaseSettings.iOS.AppStoreId,
                        "https://www.fgli.app",  //Need to change dynamic deeplink content
                        string.Format("Here is an approval {0}", senderName), //Need to change dynamic deeplink body content
                        message,
                        1);
                    var postObject = new
                    {
                        longDynamicLink = dynamicPostData
                    };

                    HttpContent postContent = new StringContent(JsonConvert.SerializeObject(postObject), Encoding.UTF8, "application/json");
                    response = await httpClient.PostAsync(new Uri(apiEndpoint), postContent);
                    response.EnsureSuccessStatusCode();
                    responseString = await response.Content.ReadAsStringAsync();

                    DynamicLinkResponse resp = JsonConvert.DeserializeObject<DynamicLinkResponse>(responseString);
                    link = resp.shortLink;
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return link;
        }

        //    private void sendApprovalEmail(string username, string toEmail, string deepLink)
        //    {
        //        try
        //        {
        //            /**MailMessage message = new MailMessage();
        //            //message.From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromEmailDisplayName);
        //            //// message.To.Add(toEmail); //Need to uncomment this line
        //            //message.To.Add("muthudms96@gmail.com"); //Need to remove this line
        //            //message.Subject = _emailSettings.ApprovalEmailLinkSubject;// Need to change email subject in app settings
        //            //message.Body = getApprovalEmailBody(username, deepLink); // Need to change email Body
        //            //message.IsBodyHtml = true; // Based on feedback we need to use this flag true | false
        //            //SmtpClient client = new SmtpClient(_emailSettings.Host, _emailSettings.Port);
        //            //client.Credentials = new NetworkCredential(_emailSettings?.FromEmail?.Trim(), _emailSettings?.FromEmailPaswword?.Trim());
        //            //client.EnableSsl = true;
        //            //client.UseDefaultCredentials = true;
        //            //client.Send(message);
        //*/

        //            MailMessage message = new MailMessage();
        //            message.From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromEmailDisplayName);
        //            // message.To.Add(toEmail); //Need to uncomment this line
        //            message.To.Add("muthudms96@gmail.com"); //Need to remove this line
        //            message.Subject = _emailSettings.ApprovalEmailLinkSubject;// Need to change email subject in app settings
        //          //  message.Body = getApprovalEmailBody(username, deepLink); // Need to change email Body
        //            message.IsBodyHtml = true; // Based on feedback we need to use this flag true | false
        //            //Attachment attach = new Attachment(Server.MapPath("folder/" + ImgName));
        //            //msg.Attachments.Add(attach);
        //            SmtpClient SmtpClient = new SmtpClient();
        //            SmtpClient.Credentials = new System.Net.NetworkCredential(_emailSettings?.FromEmail?.Trim(), _emailSettings?.FromEmailPaswword?.Trim());
        //            SmtpClient.Host = "smtp.office365.com";
        //            SmtpClient.Port = 587;
        //            SmtpClient.EnableSsl = true;
        //            SmtpClient.Send(message);
        //        }
        //        catch (Exception ex)
        //        {
        //            throw;
        //        }
        //    }

        private void SendEmailCommon(string toEmail, string subject, string body)
        {
            try
            {
                MailMessage message = new MailMessage();
                message.From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromEmailDisplayName);
                message.To.Add(toEmail);
                message.Subject = subject;
                message.Body = body;
                message.IsBodyHtml = true;
                //Attachment attach = new Attachment(Server.MapPath("folder/" + ImgName));
                //msg.Attachments.Add(attach);
                SmtpClient SmtpClient = new SmtpClient();
                SmtpClient.Credentials = new System.Net.NetworkCredential(_emailSettings?.FromEmail?.Trim(), _emailSettings?.FromEmailPaswword?.Trim());
                SmtpClient.Host = "smtp.office365.com";
                SmtpClient.Port = 587;
                SmtpClient.EnableSsl = true;
                SmtpClient.Send(message);
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public void SendExpireAttendanceRequestEmail(string body, string CC,string employeeMail)
        {
            try
            {
                MailMessage message = new MailMessage();
                message.From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromEmailDisplayName);
                message.To.Add(employeeMail);
                message.Subject = "No action is taken by the manager,";
                message.Body = body;
                message.CC.Add(CC);
                message.IsBodyHtml = true;
                //Attachment attach = new Attachment(Server.MapPath("folder/" + ImgName));
                //msg.Attachments.Add(attach);
                SmtpClient SmtpClient = new SmtpClient();
                SmtpClient.Credentials = new System.Net.NetworkCredential(_emailSettings?.FromEmail?.Trim(), _emailSettings?.FromEmailPaswword?.Trim());
                SmtpClient.Host = "smtp.office365.com";
                SmtpClient.Port = 587;
                SmtpClient.EnableSsl = true;
                SmtpClient.Send(message);
            }
            catch (Exception ex)
            {
                throw;
            }
        }



        public void SendSystemBusyEmail(  string body)
        {
            try
            {
                MailMessage message = new MailMessage();
                message.From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromEmailDisplayName);
                message.To.Add("selvanayaki.muthusamy@athen.tech");
                message.Subject = "System busy error occured";
                message.Body = body;
                message.CC.Add("dhivya.kumarasamy@athen.tech");
                message.IsBodyHtml = true;
                //Attachment attach = new Attachment(Server.MapPath("folder/" + ImgName));
                //msg.Attachments.Add(attach);
                SmtpClient SmtpClient = new SmtpClient();
                SmtpClient.Credentials = new System.Net.NetworkCredential(_emailSettings?.FromEmail?.Trim(), _emailSettings?.FromEmailPaswword?.Trim());
                SmtpClient.Host = "smtp.office365.com";
                SmtpClient.Port = 587;
                SmtpClient.EnableSsl = true;
                SmtpClient.Send(message);
            }
            catch (Exception ex)
            {
                throw;
            }
        }




        private string getEmailId(string UserId)
        {
            string emailID = "";

            var entity = context.FgliUsers.Find(UserId);

            if (entity != null)
            {
                emailID = entity.BusinessEmail;
            }
            else
            {
                //return "User Id is not exist in the FGIL Users Table";  
            }

            return emailID;
        }

        private string getUserName(string UserId)
        {
            string userName = "";

            var entity = context.FgliUsers.Find(UserId);

            if (entity != null)
            {
                userName = entity.UserName;
            }
            else
            {
                //return "User Id is not exist in the FGIL Users Table";  
            }

            return userName;
        }

        public DateTime getDateTimeIST()
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.Now, "India Standard Time");
        }

        private void sendWelcomeEmail(string username, string toEmail)
        {
            try
            {
                //MailMessage message = new MailMessage();
                //message.From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromEmailDisplayName);
                //message.To.Add(toEmail);
                //message.Subject = _emailSettings.WelcomeMailSubject;
                //message.Body = getWelcomeEmailBody(username);
                //message.IsBodyHtml = true;

                //SmtpClient client = new SmtpClient(_emailSettings.Host, _emailSettings.Port);
                //client.Credentials = new NetworkCredential(_emailSettings.FromEmail, _emailSettings.FromEmailPaswword);
                //client.EnableSsl = true;
                //client.Send(message);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private string getApprovalEmailBody(string userName, string deepLink, string employeeName, string empId)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                var fileDetail = "";//Server.MapPath("Helpers//welcomeEmailBody.html")); //Path.Combine(Directory.GetCurrentDirectory(), $"Helpers\\welcomeEmailBody.html");
                string webLink = string.Format("https://hcm44preview.sapsf.com/login?_s.crb=WvMv0pAcXCBdCG8G0BD1U6TDJqR6slbJi%252bVbyn8TRTo%253d#/login");

                string htmlStr = @"<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Transitional //EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd'>
<html xmlns='http://www.w3.org/1999/xhtml' xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:v='urn:schemas-microsoft-com:vml'>
<head>
    <!--[if gte mso 9]><xml><o:OfficeDocumentSettings><o:AllowPNG/><o:PixelsPerInch>96</o:PixelsPerInch></o:OfficeDocumentSettings></xml><![endif]-->
    <meta content='text/html; charset=utf-8' http-equiv='Content-Type' />
    <meta content='width=device-width' name='viewport' />
    <!--[if !mso]><!-->
    <meta content='IE=edge' http-equiv='X-UA-Compatible' />
    <!--<![endif]-->
    <title></title>
    <!--[if !mso]><!-->
    <!--<![endif]-->
    <style type='text/css'>
        body {
            margin: 0;
            padding: 0;
        }

        table,
        td,
        tr {
            vertical-align: top;
            border-collapse: collapse;
        }

        * {
            line-height: inherit;
        }

        a[x-apple-data-detectors=true] {
            color: inherit !important;
            text-decoration: none !important;
        }
    </style>
    <style id='media-query' type='text/css'>
        @media (max-width: 520px) {

            .block-grid,
            .col {
                min-width: 320px !important;
                max-width: 100% !important;
                display: block !important;
            }

            .block-grid {
                width: 100% !important;
            }

            .col {
                width: 100% !important;
            }

                .col > div {
                    margin: 0 auto;
                }

            img.fullwidth,
            img.fullwidthOnMobile {
                max-width: 100% !important;
            }

            .no-stack .col {
                min-width: 0 !important;
                display: table-cell !important;
            }

            .no-stack.two-up .col {
                width: 50% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num8 {
                width: 66% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num3 {
                width: 25% !important;
            }

            .no-stack .col.num6 {
                width: 50% !important;
            }

            .no-stack .col.num9 {
                width: 75% !important;
            }

            .video-block {
                max-width: none !important;
            }

            .mobile_hide {
                min-height: 0px;
                max-height: 0px;
                max-width: 0px;
                display: none;
                overflow: hidden;
                font-size: 0px;
            }

            .desktop_hide {
                display: block !important;
                max-height: none !important;
            }
        }
    </style>
</head>
<body class='clean-body' style='margin: 0; padding: 0; -webkit-text-size-adjust: 100%; background-color: #FFFFFF;'>

<div class='col num12' style='min-width: 320px; max-width: 500px; display: table-cell; vertical-align: top; width: 500px;'>
                                    <div style='width:100% !important;'>
                                     
                                        <div style='border-top:0px solid transparent; border-left:0px solid transparent; border-bottom:0px solid transparent; border-right:0px solid transparent; padding-top:5px; padding-bottom:5px; padding-right: 0px; padding-left: 0px;'>
                                          
                                            <div style='color:#555555;font-family:Arial, Helvetica Neue, Helvetica, sans-serif;line-height:1.2;padding-top:10px;padding-right:10px;padding-bottom:10px;padding-left:10px;'>
                                                <div style='line-height: 1.2; font-size: 12px; color: #555555; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; mso-line-height-alt: 14px;'>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Hi {USERNAME},</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> {EmployeeName} ({EmployeeId}) has updated the attendance login using Mobile App.  You are requested to review and take action (Approve/Reject) as appropriate followed by comments.</p>
                                                                 
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>In case you wish to approve, pls. click <a href='{DEEPLINK}' rel='noopener' style='text-decoration: underline; color: #0068A5;' target='_blank'>{DEEPLINK-DISPLAYTEXT}</a>(For Mobile app)</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Regards,</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'><strong>Team Human Resources</strong></p>
                                                </div>
                                            </div>
                                           
                                        </div>
                                       
                                    </div>
									</body>
</html>";


                var htmlBody = htmlStr;

                htmlBody = htmlBody.Replace("{USERNAME}", userName);
                htmlBody = htmlBody.Replace("{DEEPLINK}", deepLink);
                htmlBody = htmlBody.Replace("{WEBLINK}", webLink);
                htmlBody = htmlBody.Replace("{DEEPLINK-DISPLAYTEXT}", "here");
                htmlBody = htmlBody.Replace("{EmployeeName}", employeeName);
                htmlBody = htmlBody.Replace("{EmployeeId}", empId);

                sb.Append(htmlBody);

                return Convert.ToString(sb);
            }
            catch (Exception ex)
            {
                return null;
            }


        }

        private string getUserRequestApprovalEmailBody(string userName, string employeeManagerName)
        {
            StringBuilder sb = new StringBuilder();
            var fileDetail = "";//Server.MapPath("Helpers//welcomeEmailBody.html")); //Path.Combine(Directory.GetCurrentDirectory(), $"Helpers\\welcomeEmailBody.html");

            string htmlStr = @"<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Transitional //EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd'>
<html xmlns='http://www.w3.org/1999/xhtml' xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:v='urn:schemas-microsoft-com:vml'>
<head>
    <meta content='text/html; charset=utf-8' http-equiv='Content-Type' />
    <meta content='width=device-width' name='viewport' />
    <meta content='IE=edge' http-equiv='X-UA-Compatible' />
    <title></title>
    <style type='text/css'>
        body {
            margin: 0;
            padding: 0;
        }

        table,
        td,
        tr {
            vertical-align: top;
            border-collapse: collapse;
        }

        * {
            line-height: inherit;
        }

        a[x-apple-data-detectors=true] {
            color: inherit !important;
            text-decoration: none !important;
        }
    </style>
    <style id='media-query' type='text/css'>
        @media (max-width: 520px) {

            .block-grid,
            .col {
                min-width: 320px !important;
                max-width: 100% !important;
                display: block !important;
            }

            .block-grid {
                width: 100% !important;
            }

            .col {
                width: 100% !important;
            }

                .col > div {
                    margin: 0 auto;
                }

            img.fullwidth,
            img.fullwidthOnMobile {
                max-width: 100% !important;
            }

            .no-stack .col {
                min-width: 0 !important;
                display: table-cell !important;
            }

            .no-stack.two-up .col {
                width: 50% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num8 {
                width: 66% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num3 {
                width: 25% !important;
            }

            .no-stack .col.num6 {
                width: 50% !important;
            }

            .no-stack .col.num9 {
                width: 75% !important;
            }

            .video-block {
                max-width: none !important;
            }

            .mobile_hide {
                min-height: 0px;
                max-height: 0px;
                max-width: 0px;
                display: none;
                overflow: hidden;
                font-size: 0px;
            }

            .desktop_hide {
                display: block !important;
                max-height: none !important;
            }
        }
    </style>
</head>
<body class='clean-body' style='margin: 0; padding: 0; -webkit-text-size-adjust: 100%; background-color: #FFFFFF;'>
    <div style='background-color:transparent;'>
                        <div class='block-grid' style='Margin: 0 auto; min-width: 320px; max-width: 500px; overflow-wrap: break-word; word-wrap: break-word; word-break: break-word; background-color: transparent;float:left;'>
                            <div style='border-collapse: collapse;display: table;width: 100%;background-color:transparent;'>
                                <div class='col num12' style='min-width: 320px; max-width: 500px; display: table-cell; vertical-align: top; width: 500px;'>
                                    <div style='width:100% !important;'>                                     
                                        <div style='border-top:0px solid transparent; border-left:0px solid transparent; border-bottom:0px solid transparent; border-right:0px solid transparent; padding-top:5px; padding-bottom:5px; padding-right: 0px; padding-left: 0px;'>
                                            <div style='color:#555555;font-family:Arial, Helvetica Neue, Helvetica, sans-serif;line-height:1.2;padding-top:10px;padding-right:10px;padding-bottom:10px;padding-left:10px;'>
                                                <div style='line-height: 1.2; font-size: 12px; color: #555555; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; mso-line-height-alt: 14px;'>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Hi {USERNAME},</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Your request of attendance login is sent for approval to your manager “{ManagerName}”. Once approved, your attendance shall start reflecting in FG MySPACE accordingly.</p>
                                                                
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Regards,</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'><strong>Team Human Resources</strong></p>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
</body>
</html>";


            var htmlBody = htmlStr;

            htmlBody = htmlBody.Replace("{USERNAME}", userName);
            htmlBody = htmlBody.Replace("{ManagerName}", employeeManagerName);

            sb.Append(htmlBody);

            return Convert.ToString(sb);
        }

        private string getUserRequestApprovedEmailBody(string userName, string employeeManagerName)
        {
            StringBuilder sb = new StringBuilder();
            var fileDetail = "";//Server.MapPath("Helpers//welcomeEmailBody.html")); //Path.Combine(Directory.GetCurrentDirectory(), $"Helpers\\welcomeEmailBody.html");

            string htmlStr = @"<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Transitional //EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd'>

<html xmlns='http://www.w3.org/1999/xhtml' xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:v='urn:schemas-microsoft-com:vml'>
<head>
    <meta content='text/html; charset=utf-8' http-equiv='Content-Type' />
    <meta content='width=device-width' name='viewport' />
    <meta content='IE=edge' http-equiv='X-UA-Compatible' />
    <title></title>
    <style type='text/css'>
        body {
            margin: 0;
            padding: 0;
        }

        table,
        td,
        tr {
            vertical-align: top;
            border-collapse: collapse;
        }

        * {
            line-height: inherit;
        }

        a[x-apple-data-detectors=true] {
            color: inherit !important;
            text-decoration: none !important;
        }
    </style>
    <style id='media-query' type='text/css'>
        @media (max-width: 520px) {

            .block-grid,
            .col {
                min-width: 320px !important;
                max-width: 100% !important;
                display: block !important;
            }

            .block-grid {
                width: 100% !important;
            }

            .col {
                width: 100% !important;
            }

                .col > div {
                    margin: 0 auto;
                }

            img.fullwidth,
            img.fullwidthOnMobile {
                max-width: 100% !important;
            }

            .no-stack .col {
                min-width: 0 !important;
                display: table-cell !important;
            }

            .no-stack.two-up .col {
                width: 50% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num8 {
                width: 66% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num3 {
                width: 25% !important;
            }

            .no-stack .col.num6 {
                width: 50% !important;
            }

            .no-stack .col.num9 {
                width: 75% !important;
            }

            .video-block {
                max-width: none !important;
            }

            .mobile_hide {
                min-height: 0px;
                max-height: 0px;
                max-width: 0px;
                display: none;
                overflow: hidden;
                font-size: 0px;
            }

            .desktop_hide {
                display: block !important;
                max-height: none !important;
            }
        }
    </style>
</head>
<body class='clean-body' style='margin: 0; padding: 0; -webkit-text-size-adjust: 100%; background-color: #FFFFFF;'>
                   <div style='background-color:transparent;'>
                        <div class='block-grid' style='Margin: 0 auto; min-width: 320px; max-width: 500px; overflow-wrap: break-word; word-wrap: break-word; word-break: break-word; background-color: transparent;float:left;'>
                            <div style='border-collapse: collapse;display: table;width: 100%;background-color:transparent;'>
                                <!--[if (mso)|(IE)]><table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:transparent;'><tr><td align='center'><table cellpadding='0' cellspacing='0' border='0' style='width:500px'><tr class='layout-full-width' style='background-color:transparent'><![endif]-->
                                <!--[if (mso)|(IE)]><td align='center' width='500' style='background-color:transparent;width:500px; border-top: 0px solid transparent; border-left: 0px solid transparent; border-bottom: 0px solid transparent; border-right: 0px solid transparent;' valign='top'><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 0px; padding-left: 0px; padding-top:5px; padding-bottom:5px;'><![endif]-->
                                <div class='col num12' style='min-width: 320px; max-width: 500px; display: table-cell; vertical-align: top; width: 500px;'>
                                    <div style='width:100% !important;'>
                                        <!--[if (!mso)&(!IE)]><!-->
                                        <div style='border-top:0px solid transparent; border-left:0px solid transparent; border-bottom:0px solid transparent; border-right:0px solid transparent; padding-top:5px; padding-bottom:5px; padding-right: 0px; padding-left: 0px;'>
                                            <!--<![endif]-->
                                            <!--[if mso]><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 10px; padding-left: 10px; padding-top: 10px; padding-bottom: 10px; font-family: Arial, sans-serif'><![endif]-->
                                            <div style='color:#555555;font-family:Arial, Helvetica Neue, Helvetica, sans-serif;line-height:1.2;padding-top:10px;padding-right:10px;padding-bottom:10px;padding-left:10px;'>
                                                <div style='line-height: 1.2; font-size: 12px; color: #555555; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; mso-line-height-alt: 14px;'>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Hi {USERNAME},</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Your request of attendance login has been approved by your manager “{ManagerName}”. You may check your attendance now on FG MySPACE under Time Sheet.</p>
                                                                
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Regards,</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'><strong>Team Human Resources</strong></p>
                                                </div>
                                            </div>
                                        </div>                                    
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
</body>
</html>";


            var htmlBody = htmlStr;

            htmlBody = htmlBody.Replace("{USERNAME}", userName);
            htmlBody = htmlBody.Replace("{ManagerName}", employeeManagerName);

            sb.Append(htmlBody);

            return Convert.ToString(sb);
        }


        private string getUserRequestExpiredEmailBody(string userName, string employeeManagerName)
        {

            string reasons = "Manager has not taken action";
            StringBuilder sb = new StringBuilder();
            var fileDetail = "";//Server.MapPath("Helpers//welcomeEmailBody.html")); //Path.Combine(Directory.GetCurrentDirectory(), $"Helpers\\welcomeEmailBody.html");

            string htmlStr = @"<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Transitional //EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd'>

<html xmlns='http://www.w3.org/1999/xhtml' xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:v='urn:schemas-microsoft-com:vml'>
<head>
    <!--[if gte mso 9]><xml><o:OfficeDocumentSettings><o:AllowPNG/><o:PixelsPerInch>96</o:PixelsPerInch></o:OfficeDocumentSettings></xml><![endif]-->
    <meta content='text/html; charset=utf-8' http-equiv='Content-Type' />
    <meta content='width=device-width' name='viewport' />
    <!--[if !mso]><!-->
    <meta content='IE=edge' http-equiv='X-UA-Compatible' />
    <!--<![endif]-->
    <title></title>
    <!--[if !mso]><!-->
    <!--<![endif]-->
    <style type='text/css'>
        body {
            margin: 0;
            padding: 0;
        }

        table,
        td,
        tr {
            vertical-align: top;
            border-collapse: collapse;
        }

        * {
            line-height: inherit;
        }

        a[x-apple-data-detectors=true] {
            color: inherit !important;
            text-decoration: none !important;
        }
    </style>
    <style id='media-query' type='text/css'>
        @media (max-width: 520px) {

            .block-grid,
            .col {
                min-width: 320px !important;
                max-width: 100% !important;
                display: block !important;
            }

            .block-grid {
                width: 100% !important;
            }

            .col {
                width: 100% !important;
            }

                .col > div {
                    margin: 0 auto;
                }

            img.fullwidth,
            img.fullwidthOnMobile {
                max-width: 100% !important;
            }

            .no-stack .col {
                min-width: 0 !important;
                display: table-cell !important;
            }

            .no-stack.two-up .col {
                width: 50% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num8 {
                width: 66% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num3 {
                width: 25% !important;
            }

            .no-stack .col.num6 {
                width: 50% !important;
            }

            .no-stack .col.num9 {
                width: 75% !important;
            }

            .video-block {
                max-width: none !important;
            }

            .mobile_hide {
                min-height: 0px;
                max-height: 0px;
                max-width: 0px;
                display: none;
                overflow: hidden;
                font-size: 0px;
            }

            .desktop_hide {
                display: block !important;
                max-height: none !important;
            }
        }
    </style>
</head>
<body class='clean-body' style='margin: 0; padding: 0; -webkit-text-size-adjust: 100%; background-color: #FFFFFF;'>
    <!--[if IE]><div class='ie-browser'><![endif]-->
    <table bgcolor='#FFFFFF' cellpadding='0' cellspacing='0' class='nl-container' role='presentation' style='table-layout: fixed; vertical-align: top; min-width: 320px; Margin: 0 auto; border-spacing: 0; border-collapse: collapse; mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #FFFFFF; width: 100%;' valign='top' width='100%'>
        <tbody>
            <tr style='vertical-align: top;' valign='top'>
                <td style='word-break: break-word; vertical-align: top;' valign='top'>
                    <!--[if (mso)|(IE)]><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td align='center' style='background-color:#FFFFFF'><![endif]-->
                    <div style='background-color:transparent;'>
                        <div class='block-grid' style='Margin: 0 auto; min-width: 320px; max-width: 500px; overflow-wrap: break-word; word-wrap: break-word; word-break: break-word; background-color: transparent;float:left;'>
                            <div style='border-collapse: collapse;display: table;width: 100%;background-color:transparent;'>
                                <!--[if (mso)|(IE)]><table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:transparent;'><tr><td align='center'><table cellpadding='0' cellspacing='0' border='0' style='width:500px'><tr class='layout-full-width' style='background-color:transparent'><![endif]-->
                                <!--[if (mso)|(IE)]><td align='center' width='500' style='background-color:transparent;width:500px; border-top: 0px solid transparent; border-left: 0px solid transparent; border-bottom: 0px solid transparent; border-right: 0px solid transparent;' valign='top'><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 0px; padding-left: 0px; padding-top:5px; padding-bottom:5px;'><![endif]-->
                                <div class='col num12' style='min-width: 320px; max-width: 500px; display: table-cell; vertical-align: top; width: 500px;'>
                                    <div style='width:100% !important;'>
                                        <!--[if (!mso)&(!IE)]><!-->
                                        <div style='border-top:0px solid transparent; border-left:0px solid transparent; border-bottom:0px solid transparent; border-right:0px solid transparent; padding-top:5px; padding-bottom:5px; padding-right: 0px; padding-left: 0px;'>
                                            <!--<![endif]-->
                                            <!--[if mso]><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 10px; padding-left: 10px; padding-top: 10px; padding-bottom: 10px; font-family: Arial, sans-serif'><![endif]-->
                                            <div style='color:#555555;font-family:Arial, Helvetica Neue, Helvetica, sans-serif;line-height:1.2;padding-top:10px;padding-right:10px;padding-bottom:10px;padding-left:10px;'>
                                                <div style='line-height: 1.2; font-size: 12px; color: #555555; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; mso-line-height-alt: 14px;'>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Hi {USERNAME},</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Your request of attendance login has been expired.</p>

                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Reasoning: {REASONREJECTION}. For more details, please connect with your manager.</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>
                                                    1.	Regularize your attendance using Chatbot;
                                                    2.	Regularize your attendance using FG MySPACE; 
                                                    3.	Regularize your attendance using Successfactors App.</p>  
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>
                                                    Should you have any query, please connect with your respective Regional HR.
                                                     </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Regards,</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'><strong>Team Human Resources</strong></p>
                                                </div>
                                            </div>
                                            <!--[if mso]></td></tr></table><![endif]-->
                                            <!--[if (!mso)&(!IE)]><!-->
                                        </div>
                                        <!--<![endif]-->
                                    </div>
                                </div>
                                <!--[if (mso)|(IE)]></td></tr></table><![endif]-->
                                <!--[if (mso)|(IE)]></td></tr></table></td></tr></table><![endif]-->
                            </div>
                        </div>
                    </div>
                    <!--[if (mso)|(IE)]></td></tr></table><![endif]-->
                </td>
            </tr>
        </tbody>
    </table>
    <!--[if (IE)]></div><![endif]-->
</body>
</html>";


            var htmlBody = htmlStr;
            

            htmlBody = htmlBody.Replace("{USERNAME}", userName);
            htmlBody = htmlBody.Replace("{ManagerName}", employeeManagerName);
            htmlBody = htmlBody.Replace("{REASONREJECTION}", reasons);
            htmlBody = htmlBody.Replace("{Message}", "your manager has not taken any action on your attendance request and therefore the request has been expired.  You are requested to regularize your attendance using “Attendance Regularization” for the mentioned date to avoid loss of pay.");


            sb.Append(htmlBody);

            return Convert.ToString(sb);
        }

        public string getSystemBusyEmailBody()
        {

            string reasons = "System Busy Error";
            StringBuilder sb = new StringBuilder();
            var fileDetail = "";//Server.MapPath("Helpers//welcomeEmailBody.html")); //Path.Combine(Directory.GetCurrentDirectory(), $"Helpers\\welcomeEmailBody.html");

            string htmlStr = @"<!DOCTYPE html>
<html>
<head>
</head>
<body>
    
    <h3> Hi Team, Welcome to FGILI Attendance Tracking App! </H3>

<h4> FGMySpace Mobile Application got a system busy error while the user mark the attendance. Please look at this issue </h4>

</body>
</html> 
";

            var htmlBody = htmlStr;

            


            sb.Append(htmlBody);

            return Convert.ToString(sb);
        }

        public string getExpireMailBody()
        {
            StringBuilder sb = new StringBuilder();
            string htmlStr = @"<!DOCTYPE html>
<html>
<head>
</head>
<body>
    
    <h3> Hi , Welcome to FGILI Attendance Tracking App! </H3>

<h4> Your manager has not taken any action on your attendance request and therefore the request has been expired.  You are requested to regularize your attendance using “Attendance Regularization” for the mentioned date to avoid loss of pay </h4>

</body>
</html> 
";
            var htmlBody = htmlStr;

            sb.Append(htmlBody);

            return Convert.ToString(sb);
        }
        public string getErrorNotificationBody(string errorMessage)
        {
            StringBuilder sb = new StringBuilder();
            string htmlStr = @"<!DOCTYPE html>
<html>
<head>
</head>
<body>
    
    <h3> Hi , Welcome to FGILI Attendance Tracking App! </H3>

<h4> Please find below the error that the employee was facing with this issue. </h4>

<p>{Error}</p>

</body>
</html> 
";
            var htmlBody = htmlStr;
            htmlBody = htmlBody.Replace("{Error}", errorMessage);
            sb.Append(htmlBody);

            return Convert.ToString(sb);
        }



        private string getUserRequestRejectedEmailBody(string userName, string employeeManagerName, string reasons)
        {
            StringBuilder sb = new StringBuilder();
            var fileDetail = "";//Server.MapPath("Helpers//welcomeEmailBody.html")); //Path.Combine(Directory.GetCurrentDirectory(), $"Helpers\\welcomeEmailBody.html");

            string htmlStr = @"<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Transitional //EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd'>

<html xmlns='http://www.w3.org/1999/xhtml' xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:v='urn:schemas-microsoft-com:vml'>
<head>
    <!--[if gte mso 9]><xml><o:OfficeDocumentSettings><o:AllowPNG/><o:PixelsPerInch>96</o:PixelsPerInch></o:OfficeDocumentSettings></xml><![endif]-->
    <meta content='text/html; charset=utf-8' http-equiv='Content-Type' />
    <meta content='width=device-width' name='viewport' />
    <!--[if !mso]><!-->
    <meta content='IE=edge' http-equiv='X-UA-Compatible' />
    <!--<![endif]-->
    <title></title>
    <!--[if !mso]><!-->
    <!--<![endif]-->
    <style type='text/css'>
        body {
            margin: 0;
            padding: 0;
        }

        table,
        td,
        tr {
            vertical-align: top;
            border-collapse: collapse;
        }

        * {
            line-height: inherit;
        }

        a[x-apple-data-detectors=true] {
            color: inherit !important;
            text-decoration: none !important;
        }
    </style>
    <style id='media-query' type='text/css'>
        @media (max-width: 520px) {

            .block-grid,
            .col {
                min-width: 320px !important;
                max-width: 100% !important;
                display: block !important;
            }

            .block-grid {
                width: 100% !important;
            }

            .col {
                width: 100% !important;
            }

                .col > div {
                    margin: 0 auto;
                }

            img.fullwidth,
            img.fullwidthOnMobile {
                max-width: 100% !important;
            }

            .no-stack .col {
                min-width: 0 !important;
                display: table-cell !important;
            }

            .no-stack.two-up .col {
                width: 50% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num8 {
                width: 66% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num3 {
                width: 25% !important;
            }

            .no-stack .col.num6 {
                width: 50% !important;
            }

            .no-stack .col.num9 {
                width: 75% !important;
            }

            .video-block {
                max-width: none !important;
            }

            .mobile_hide {
                min-height: 0px;
                max-height: 0px;
                max-width: 0px;
                display: none;
                overflow: hidden;
                font-size: 0px;
            }

            .desktop_hide {
                display: block !important;
                max-height: none !important;
            }
        }
    </style>
</head>
<body class='clean-body' style='margin: 0; padding: 0; -webkit-text-size-adjust: 100%; background-color: #FFFFFF;'>
    <!--[if IE]><div class='ie-browser'><![endif]-->
    <table bgcolor='#FFFFFF' cellpadding='0' cellspacing='0' class='nl-container' role='presentation' style='table-layout: fixed; vertical-align: top; min-width: 320px; Margin: 0 auto; border-spacing: 0; border-collapse: collapse; mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #FFFFFF; width: 100%;' valign='top' width='100%'>
        <tbody>
            <tr style='vertical-align: top;' valign='top'>
                <td style='word-break: break-word; vertical-align: top;' valign='top'>
                    <!--[if (mso)|(IE)]><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td align='center' style='background-color:#FFFFFF'><![endif]-->
                    <div style='background-color:transparent;'>
                        <div class='block-grid' style='Margin: 0 auto; min-width: 320px; max-width: 500px; overflow-wrap: break-word; word-wrap: break-word; word-break: break-word; background-color: transparent;float:left;'>
                            <div style='border-collapse: collapse;display: table;width: 100%;background-color:transparent;'>
                                <!--[if (mso)|(IE)]><table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:transparent;'><tr><td align='center'><table cellpadding='0' cellspacing='0' border='0' style='width:500px'><tr class='layout-full-width' style='background-color:transparent'><![endif]-->
                                <!--[if (mso)|(IE)]><td align='center' width='500' style='background-color:transparent;width:500px; border-top: 0px solid transparent; border-left: 0px solid transparent; border-bottom: 0px solid transparent; border-right: 0px solid transparent;' valign='top'><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 0px; padding-left: 0px; padding-top:5px; padding-bottom:5px;'><![endif]-->
                                <div class='col num12' style='min-width: 320px; max-width: 500px; display: table-cell; vertical-align: top; width: 500px;'>
                                    <div style='width:100% !important;'>
                                        <!--[if (!mso)&(!IE)]><!-->
                                        <div style='border-top:0px solid transparent; border-left:0px solid transparent; border-bottom:0px solid transparent; border-right:0px solid transparent; padding-top:5px; padding-bottom:5px; padding-right: 0px; padding-left: 0px;'>
                                            <!--<![endif]-->
                                            <!--[if mso]><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 10px; padding-left: 10px; padding-top: 10px; padding-bottom: 10px; font-family: Arial, sans-serif'><![endif]-->
                                            <div style='color:#555555;font-family:Arial, Helvetica Neue, Helvetica, sans-serif;line-height:1.2;padding-top:10px;padding-right:10px;padding-bottom:10px;padding-left:10px;'>
                                                <div style='line-height: 1.2; font-size: 12px; color: #555555; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; mso-line-height-alt: 14px;'>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Hi {USERNAME},</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Your request of attendance login has been rejected by your manager “{ManagerName}”,Reasoning: {REASONREJECTION}. For more details, please connect with your manager.</p>
                                                                
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Regards,</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'><strong>Team Human Resources</strong></p>
                                                </div>
                                            </div>
                                            <!--[if mso]></td></tr></table><![endif]-->
                                            <!--[if (!mso)&(!IE)]><!-->
                                        </div>
                                        <!--<![endif]-->
                                    </div>
                                </div>
                                <!--[if (mso)|(IE)]></td></tr></table><![endif]-->
                                <!--[if (mso)|(IE)]></td></tr></table></td></tr></table><![endif]-->
                            </div>
                        </div>
                    </div>
                    <!--[if (mso)|(IE)]></td></tr></table><![endif]-->
                </td>
            </tr>
        </tbody>
    </table>
    <!--[if (IE)]></div><![endif]-->
</body>
</html>";




            var htmlBody = htmlStr;

            htmlBody = htmlBody.Replace("{USERNAME}", userName);
            htmlBody = htmlBody.Replace("{ManagerName}", employeeManagerName);
            htmlBody = htmlBody.Replace("{REASONREJECTION}", reasons);


            sb.Append(htmlBody);

            return Convert.ToString(sb);
        }
        private string getWelcomeEmailBody(string userName)
        {
            StringBuilder sb = new StringBuilder();
            var fileDetail = "";//Server.MapPath("Helpers//welcomeEmailBody.html")); //Path.Combine(Directory.GetCurrentDirectory(), $"Helpers\\welcomeEmailBody.html");

            string htmlStr = @"<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Transitional //EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd'>

<html xmlns='http://www.w3.org/1999/xhtml' xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:v='urn:schemas-microsoft-com:vml'>
<head>
    <!--[if gte mso 9]><xml><o:OfficeDocumentSettings><o:AllowPNG/><o:PixelsPerInch>96</o:PixelsPerInch></o:OfficeDocumentSettings></xml><![endif]-->
    <meta content='text/html; charset=utf-8' http-equiv='Content-Type' />
    <meta content='width=device-width' name='viewport' />
    <!--[if !mso]><!-->
    <meta content='IE=edge' http-equiv='X-UA-Compatible' />
    <!--<![endif]-->
    <title></title>
    <!--[if !mso]><!-->
    <!--<![endif]-->
    <style type='text/css'>
        body {
            margin: 0;
            padding: 0;
        }

        table,
        td,
        tr {
            vertical-align: top;
            border-collapse: collapse;
        }

        * {
            line-height: inherit;
        }

        a[x-apple-data-detectors=true] {
            color: inherit !important;
            text-decoration: none !important;
        }
    </style>
    <style id='media-query' type='text/css'>
        @media (max-width: 520px) {

            .block-grid,
            .col {
                min-width: 320px !important;
                max-width: 100% !important;
                display: block !important;
            }

            .block-grid {
                width: 100% !important;
            }

            .col {
                width: 100% !important;
            }

                .col > div {
                    margin: 0 auto;
                }

            img.fullwidth,
            img.fullwidthOnMobile {
                max-width: 100% !important;
            }

            .no-stack .col {
                min-width: 0 !important;
                display: table-cell !important;
            }

            .no-stack.two-up .col {
                width: 50% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num8 {
                width: 66% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num3 {
                width: 25% !important;
            }

            .no-stack .col.num6 {
                width: 50% !important;
            }

            .no-stack .col.num9 {
                width: 75% !important;
            }

            .video-block {
                max-width: none !important;
            }

            .mobile_hide {
                min-height: 0px;
                max-height: 0px;
                max-width: 0px;
                display: none;
                overflow: hidden;
                font-size: 0px;
            }

            .desktop_hide {
                display: block !important;
                max-height: none !important;
            }
        }
    </style>
</head>
<body class='clean-body' style='margin: 0; padding: 0; -webkit-text-size-adjust: 100%; background-color: #FFFFFF;'>
    <!--[if IE]><div class='ie-browser'><![endif]-->
    <table bgcolor='#FFFFFF' cellpadding='0' cellspacing='0' class='nl-container' role='presentation' style='table-layout: fixed; vertical-align: top; min-width: 320px; Margin: 0 auto; border-spacing: 0; border-collapse: collapse; mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #FFFFFF; width: 100%;' valign='top' width='100%'>
        <tbody>
            <tr style='vertical-align: top;' valign='top'>
                <td style='word-break: break-word; vertical-align: top;' valign='top'>
                    <!--[if (mso)|(IE)]><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td align='center' style='background-color:#FFFFFF'><![endif]-->
                    <div style='background-color:transparent;'>
                        <div class='block-grid' style='Margin: 0 auto; min-width: 320px; max-width: 500px; overflow-wrap: break-word; word-wrap: break-word; word-break: break-word; background-color: transparent;float:left'>
                            <div style='border-collapse: collapse;display: table;width: 100%;background-color:transparent;'>
                                <!--[if (mso)|(IE)]><table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:transparent;'><tr><td align='center'><table cellpadding='0' cellspacing='0' border='0' style='width:500px'><tr class='layout-full-width' style='background-color:transparent'><![endif]-->
                                <!--[if (mso)|(IE)]><td align='center' width='500' style='background-color:transparent;width:500px; border-top: 0px solid transparent; border-left: 0px solid transparent; border-bottom: 0px solid transparent; border-right: 0px solid transparent;' valign='top'><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 0px; padding-left: 0px; padding-top:5px; padding-bottom:5px;'><![endif]-->
                                <div class='col num12' style='min-width: 320px; max-width: 500px; display: table-cell; vertical-align: top; width: 500px;'>
                                    <div style='width:100% !important;'>
                                        <!--[if (!mso)&(!IE)]><!-->
                                        <div style='border-top:0px solid transparent; border-left:0px solid transparent; border-bottom:0px solid transparent; border-right:0px solid transparent; padding-top:5px; padding-bottom:5px; padding-right: 0px; padding-left: 0px;'>
                                            <!--<![endif]-->
                                            <!--[if mso]><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 10px; padding-left: 10px; padding-top: 10px; padding-bottom: 10px; font-family: Arial, sans-serif'><![endif]-->
                                            <div style='color:#555555;font-family:Arial, Helvetica Neue, Helvetica, sans-serif;line-height:1.2;padding-top:10px;padding-right:10px;padding-bottom:10px;padding-left:10px;'>
                                                <div style='line-height: 1.2; font-size: 12px; color: #555555; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; mso-line-height-alt: 14px;'>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Hi {USERNAME},</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>FGLI has implemented the new process to mark your attendance through mobile app. Mark your attendance with single click just by uploading your selfie picture.</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Download the mobile app using below link, available in both Andriod and iOS store. </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Download Link: <a href='{DOWNLOADLINK}' rel='noopener' style='text-decoration: underline; color: #0068A5;' target='_blank'>{DOWNLOADLINK-DISPLAYTEXT}</a></p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Thanks,</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'><strong>HR Team</strong></p>
                                                </div>
                                            </div>
                                            <!--[if mso]></td></tr></table><![endif]-->
                                            <!--[if (!mso)&(!IE)]><!-->
                                        </div>
                                        <!--<![endif]-->
                                    </div>
                                </div>
                                <!--[if (mso)|(IE)]></td></tr></table><![endif]-->
                                <!--[if (mso)|(IE)]></td></tr></table></td></tr></table><![endif]-->
                            </div>
                        </div>
                    </div>
                    <!--[if (mso)|(IE)]></td></tr></table><![endif]-->
                </td>
            </tr>
        </tbody>
    </table>
    <!--[if (IE)]></div><![endif]-->
</body>
</html>";


            var htmlBody = htmlStr;

            htmlBody = htmlBody.Replace("{USERNAME}", userName);
            htmlBody = htmlBody.Replace("{DOWNLOADLINK}", _emailSettings.AppDownloadLink);
            htmlBody = htmlBody.Replace("{DOWNLOADLINK-DISPLAYTEXT}", _emailSettings.AppDownloadLink);
            sb.Append(htmlBody);

            return Convert.ToString(sb);
        }

        private DateTime? convertDateTimeFromString(string value)
        {
            DateTime dt;

            if (!string.IsNullOrWhiteSpace(value))
                DateTime.TryParse(value, out dt);
            else
                return null;

            return dt;
        }

        public bool updateTempAttedanceRejectStatus(FgliUpsertAttendanceTemp fgliUpsertAttendanceTemp, ApproveCheckInRequest approveCheckInRequest, FgliUser userEntity)
        {

            try
            {
                if (fgliUpsertAttendanceTemp == null)
                {
                    return false;
                }
                else
                {
                    fgliUpsertAttendanceTemp.Status = approveCheckInRequest.status;
                    fgliUpsertAttendanceTemp.ActionTakenOn = DateTime.UtcNow;
                    fgliUpsertAttendanceTemp.ActionTakenBy = userEntity.UserName;
                    fgliUpsertAttendanceTemp.ActionTakenByUserId = userEntity.UserId;
                    fgliUpsertAttendanceTemp.Reasons = approveCheckInRequest.reasons;
                    context.FgliUpsertAttendanceTemps.Update(fgliUpsertAttendanceTemp);
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public bool CheckExpireStatus(String id)
        {
            bool resp = false;

            // string id = "1128507";

            FgliUpsertAttendanceTemp pendingreq = context.FgliUpsertAttendanceTemps.Where(o =>  o.UserId == id &&o.IsApprovalReq == true  && o.Status.ToLower() == "pending").FirstOrDefault();


            try
            {
              
                    if (pendingreq != null)
                    {
                        var managerId = pendingreq.ActionTakenByUserId;
                        pendingreq.Status = "Expired";
                        pendingreq.ActionTakenOn = DateTime.UtcNow;
                        pendingreq.ActionTakenBy = "System";
                        pendingreq.ActionTakenByUserId = "";
                        pendingreq.Reasons = "Request expired - No Action taken by manager";
                        context.FgliUpsertAttendanceTemps.Update(pendingreq).Property(x => x.Id).IsModified = false; 
                        context.SaveChanges();

                        //FgliUsers managerUserEntity = context.FgliUsers.Where(o => o.UserId == managerId).FirstOrDefault();

                        UserDetails recUser = getMail(pendingreq.UserId);

                        if (recUser != null)
                        {
                            SendEmailCommon(recUser.mail, _emailSettings.ApprovalEmailLinkSubject, getUserRequestExpiredEmailBody(recUser.userName, recUser.manUserName));
                        }


                        FgliUser managerUserId = context.FgliUsers.Where(x => x.UserId == id).FirstOrDefault();
                    
                        var employeeMail = context.FgliUsers.Where(x => x.UserId == id).FirstOrDefault();


                        string body = getExpireMailBody();
                        SendExpireAttendanceRequestEmail(body, managerUserId.BusinessEmail, employeeMail.BusinessEmail);


                        resp = true;
                    }
                
                return resp;

            }
            catch (Exception ex)
            {
                return resp;

            }
        }
        public string UpdateLocationsDeatils(string[] employeesCollection)
        {
            string[] v = employeesCollection;
            string[] split = v[0].Split('\n');
            List<LocationDto> Collections = new List<LocationDto>();

            try
            {
                Collections = csvLocationToJson(split);

                UpdateLocations(Collections);
                return "";
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public List<LocationDto> csvLocationToJson(string[] lines)
        {
            List<LocationDto> locations = new List<LocationDto>();

            for (int i = 1; i <= (lines.Length - 1); i++)
            {
                string[] col = lines[i].Split('^');

                try
                {
                    if (col.Length > 1)
                    {
                        LocationDto location = new LocationDto();

                        location.locationCode = col[0];
                        location.startDate = DateTime.ParseExact(col[1],
                                          "yyyyMMdd",
                                           CultureInfo.InvariantCulture);
                        location.endDate = DateTime.ParseExact(col[2],
                                          "yyyyMMdd",
                                           CultureInfo.InvariantCulture);
                        location.locationName = col[3];
                        location.locationCity = col[4];
                        location.locationState = col[5];
                        location.locationPinCode = col[6];
                        location.locationLatitude = col[7];
                        location.locationLongitude = col[8];
                        location.allowedRadius = int.Parse(col[9]);
                        location.locationCategory = col[10];
                        location.LocationStatus = col[11];
                        location.LocationAddress = col[12];
                        locations.Add(location);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }




            }
            return locations;
        }
        public string UpdateLocations(List<LocationDto> Collections)
        {
            string response = Constants.failed;
            try
            {
                if (Collections != null && Collections.Count > 0)
                {
                    foreach (var loc in Collections)
                    {
                        var entity = context.FgliLocations.Find(loc.locationCode);

                        if (entity == null)
                        {

                            FgliLocation FgliLocations = new FgliLocation();
                            FgliLocations.CustLatitude = loc.locationLatitude;
                            FgliLocations.CustLongitude = loc.locationLatitude;
                            FgliLocations.ExternalCode = loc.locationCode;
                            FgliLocations.ExternalName = loc.locationName;
                            FgliLocations.CreatedDateTime = DateTime.Now;
                            FgliLocations.CustRadiustoCover = loc.allowedRadius.ToString();
                            FgliLocations.LastModifiedDateTime = DateTime.Now;
                            FgliLocations.EffectiveStartDate = loc.startDate;
                            FgliLocations.EffectiveEndDate = loc.endDate;
                            FgliLocations.LocationCity = loc.locationCity;
                            FgliLocations.LocationState = loc.locationState;
                            FgliLocations.LocationPin = loc.locationPinCode;
                            FgliLocations.LocationCategory = loc.locationCategory;
                            FgliLocations.LocationStatus = loc.LocationStatus;
                            FgliLocations.LocationAddress = loc.LocationAddress;
                            context.FgliLocations.Add(FgliLocations);
                            context.SaveChanges();


                        }
                        else
                        {

                            entity.CustLatitude = loc.locationLatitude;
                            entity.CustLongitude = loc.locationLatitude;
                            entity.ExternalCode = loc.locationCode;
                            entity.ExternalName = loc.locationName;
                            entity.CustRadiustoCover = loc.allowedRadius.ToString();
                            entity.LastModifiedDateTime = DateTime.Now;
                            entity.EffectiveStartDate = loc.startDate;
                            entity.EffectiveEndDate = loc.endDate;
                            entity.LocationCity = loc.locationCity;
                            entity.LocationState = loc.locationState;
                            entity.LocationPin = loc.locationPinCode;
                            entity.LocationCategory = loc.locationCategory;
                            entity.LocationStatus = loc.LocationStatus;
                            entity.LocationAddress = loc.LocationAddress;

                            context.FgliLocations.Update(entity).Property(x => x.Id).IsModified = false;
                            context.SaveChanges();
                        }
                        response = Constants.success;

                    }
                }
                return response;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public bool updateTempAttedanceReqExpireStatus()
        {
            bool resp = false;

            // string id = "1128507";

            List<FgliUpsertAttendanceTemp> fgliUpsertAttendanceTemps = context.FgliUpsertAttendanceTemps.Where(o => o.IsApprovalReq == true && !string.IsNullOrWhiteSpace(o.Status) && o.Status.ToLower() == "pending").ToList();


            try
            {
                foreach (var pendingreq in fgliUpsertAttendanceTemps)
                {
                    if (pendingreq != null)
                    {
                        var managerId = pendingreq.ActionTakenByUserId;
                        pendingreq.Status = "Expired";
                        pendingreq.ActionTakenOn = DateTime.UtcNow;
                        pendingreq.ActionTakenBy = "System";
                        pendingreq.ActionTakenByUserId = "";
                        pendingreq.Reasons = "Request expired - No Action taken by manager";
                        context.FgliUpsertAttendanceTemps.Update(pendingreq).Property(x => x.Id).IsModified = false; ;
                        context.SaveChanges();

                        //FgliUsers managerUserEntity = context.FgliUsers.Where(o => o.UserId == managerId).FirstOrDefault();

                        UserDetails recUser = getMail(pendingreq.UserId);

                        if (recUser != null)
                        {
                            SendEmailCommon(recUser.mail, _emailSettings.ApprovalEmailLinkSubject, getUserRequestExpiredEmailBody(recUser.userName, recUser.manUserName));
                        }
                        var managerMail = context.FgliUsers.Where(x => x.UserId == managerId).FirstOrDefault();
                        var employeeMail = context.FgliUsers.Where(x => x.UserId == pendingreq.UserId).FirstOrDefault();


                        string body = getExpireMailBody();
                        SendExpireAttendanceRequestEmail(body, managerMail.BusinessEmail, employeeMail.BusinessEmail);


                        resp = true;
                    }
                }
                return resp;

            }
            catch (Exception ex)
            {
                return resp;

            }
        }


        public UserDetails getMail(string userId)
        {

            UserDetails user = new UserDetails();

            try
            {
                FgliUser UserEntity = context.FgliUsers.Where(o => o.UserId == userId).FirstOrDefault();

                if (UserEntity != null)
                {
                    user.mail = UserEntity.BusinessEmail;
                    user.managerId = UserEntity.ManagerUserId;
                    user.userId = UserEntity.UserId;
                    user.userName = UserEntity.UserName;


                    FgliUser ManUserEntity = context.FgliUsers.Where(o => o.UserId == UserEntity.ManagerUserId).FirstOrDefault();
                    user.manUserName = ManUserEntity.UserName;

                }
            }
            catch (Exception ex)
            {

            }

            return user;

        }

        public List<FgliUpsertAttendanceTemp> getNotApprovedDataInTempAtn()
        {
            List<FgliUpsertAttendanceTemp> fgliUpsertAttendanceTemp = null;
            try
            {
                fgliUpsertAttendanceTemp = context.FgliUpsertAttendanceTemps.Where(o => !string.IsNullOrWhiteSpace(o.Status) && o.Status == "Pending").ToList();

                return fgliUpsertAttendanceTemp;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task RetryUpsertAttendanceTempPendingStatus()
        {
            try
            {
                //List<FgliUpsertAttendanceTemp> fgliUpsertAttendanceTemps = context.FgliUpsertAttendanceTemp.ToList();
                List<FgliUpsertAttendanceTemp> fgliUpsertAttendanceTemps = context.FgliUpsertAttendanceTemps.Where(o => o.IsApprovalReq == true && !string.IsNullOrWhiteSpace(o.Status) && o.Status == "Pending").ToList();
                if (fgliUpsertAttendanceTemps != null && fgliUpsertAttendanceTemps.Count > 0)
                    foreach (FgliUpsertAttendanceTemp fgliUpsertAttendanceTemp in fgliUpsertAttendanceTemps)
                    {
                        UpsertAttendance upsertAttendance = getExternalTimeObjectFromAttendanceTemp(fgliUpsertAttendanceTemp);
                        await CreateUpsertAttendance(upsertAttendance, fgliUpsertAttendanceTemp.RequestFromMobileApp.Value, fgliUpsertAttendanceTemp.LocationCode, fgliUpsertAttendanceTemp, null, true);
                    }

            }
            catch (Exception ex)
            {
                throw;
            }

        }

        private List<ExternalTimeDatas> getAttendanceRegularizationSplitups(List<ExternalTimeDatas> actualATTRHistory)
        {
            List<ExternalTimeDatas> splittedATTRHistory = new List<ExternalTimeDatas>();
            List<ExternalTimeDatas> sameDateATTR = actualATTRHistory.Where(o => o.startDate.HasValue && o.endDate.HasValue && o.startDate.Value.Day == o.endDate.Value.Day).ToList();

            List<ExternalTimeDatas> diffDateATTR = actualATTRHistory.Where(o => o.startDate.HasValue && o.endDate.HasValue && o.startDate.Value.Day != o.endDate.Value.Day).ToList();

            foreach (ExternalTimeDatas attrData in diffDateATTR)
            {
                DateTime startDate = attrData.startDate.Value;
                DateTime endDate = attrData.endDate.Value;

                while (startDate.Date <= endDate.Date)
                {
                    if (splittedATTRHistory.FirstOrDefault(o => o.startDate.Value.Date == startDate.Date) == null)
                    {
                        splittedATTRHistory.Add(new ExternalTimeDatas
                        {
                            cust_SigninIP = attrData.cust_SigninIP,
                            hours = attrData.hours,
                            externalCode = attrData.externalCode,
                            costCenter = attrData.costCenter,
                            cust_SignoutIP = attrData.cust_SignoutIP,
                            timeType = attrData.timeType,
                            userId = attrData.userId,
                            cust_Latitude = attrData.cust_Latitude,
                            cust_LocationID = attrData.cust_LocationID,
                            cust_Longitude = attrData.cust_Longitude,
                            startDate = startDate,
                            endDate = startDate,
                            startTime = attrData.startTime,
                            endTime = attrData.endTime,
                        });
                    }

                    startDate = startDate.AddDays(1);
                }
            }

            splittedATTRHistory = splittedATTRHistory.Concat(sameDateATTR).ToList();

            return splittedATTRHistory;
        }

        private bool isEligibleForManagerApproval(string category)
        {
            string categoryCodeNonFLS = "nonfls";
            string categoryCodeNonFLS1 = "non-fls";


            if (!string.IsNullOrWhiteSpace(category) &&
                    category.ToLower().Equals(categoryCodeNonFLS) != true && category.ToLower().Equals(categoryCodeNonFLS1) != true)
                return true;
            else
                return false;
        }

        #endregion


        private string getMobileUserRequestRejectedEmailBody(string userName, string employeeManagerName, string reasons)
        {
            StringBuilder sb = new StringBuilder();
            var fileDetail = "";//Server.MapPath("Helpers//welcomeEmailBody.html")); //Path.Combine(Directory.GetCurrentDirectory(), $"Helpers\\welcomeEmailBody.html");

            string htmlStr = @"<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Transitional //EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd'>

<html xmlns='http://www.w3.org/1999/xhtml' xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:v='urn:schemas-microsoft-com:vml'>
<head>
    <!--[if gte mso 9]><xml><o:OfficeDocumentSettings><o:AllowPNG/><o:PixelsPerInch>96</o:PixelsPerInch></o:OfficeDocumentSettings></xml><![endif]-->
    <meta content='text/html; charset=utf-8' http-equiv='Content-Type' />
    <meta content='width=device-width' name='viewport' />
    <!--[if !mso]><!-->
    <meta content='IE=edge' http-equiv='X-UA-Compatible' />
    <!--<![endif]-->
    <title></title>
    <!--[if !mso]><!-->
    <!--<![endif]-->
    <style type='text/css'>
        body {
            margin: 0;
            padding: 0;
        }

        table,
        td,
        tr {
            vertical-align: top;
            border-collapse: collapse;
        }

        * {
            line-height: inherit;
        }

        a[x-apple-data-detectors=true] {
            color: inherit !important;
            text-decoration: none !important;
        }
    </style>
    <style id='media-query' type='text/css'>
        @media (max-width: 520px) {

            .block-grid,
            .col {
                min-width: 320px !important;
                max-width: 100% !important;
                display: block !important;
            }

            .block-grid {
                width: 100% !important;
            }

            .col {
                width: 100% !important;
            }

                .col > div {
                    margin: 0 auto;
                }

            img.fullwidth,
            img.fullwidthOnMobile {
                max-width: 100% !important;
            }

            .no-stack .col {
                min-width: 0 !important;
                display: table-cell !important;
            }

            .no-stack.two-up .col {
                width: 50% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num8 {
                width: 66% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num3 {
                width: 25% !important;
            }

            .no-stack .col.num6 {
                width: 50% !important;
            }

            .no-stack .col.num9 {
                width: 75% !important;
            }

            .video-block {
                max-width: none !important;
            }

            .mobile_hide {
                min-height: 0px;
                max-height: 0px;
                max-width: 0px;
                display: none;
                overflow: hidden;
                font-size: 0px;
            }

            .desktop_hide {
                display: block !important;
                max-height: none !important;
            }
        }
    </style>
</head>
<body class='clean-body' style='margin: 0; padding: 0; -webkit-text-size-adjust: 100%; background-color: #FFFFFF;'>
    <!--[if IE]><div class='ie-browser'><![endif]-->
    <table bgcolor='#FFFFFF' cellpadding='0' cellspacing='0' class='nl-container' role='presentation' style='table-layout: fixed; vertical-align: top; min-width: 320px; Margin: 0 auto; border-spacing: 0; border-collapse: collapse; mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #FFFFFF; width: 100%;' valign='top' width='100%'>
        <tbody>
            <tr style='vertical-align: top;' valign='top'>
                <td style='word-break: break-word; vertical-align: top;' valign='top'>
                    <!--[if (mso)|(IE)]><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td align='center' style='background-color:#FFFFFF'><![endif]-->
                    <div style='background-color:transparent;'>
                        <div class='block-grid' style='Margin: 0 auto; min-width: 320px; max-width: 500px; overflow-wrap: break-word; word-wrap: break-word; word-break: break-word; background-color: transparent;float:left;'>
                            <div style='border-collapse: collapse;display: table;width: 100%;background-color:transparent;'>
                                <!--[if (mso)|(IE)]><table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:transparent;'><tr><td align='center'><table cellpadding='0' cellspacing='0' border='0' style='width:500px'><tr class='layout-full-width' style='background-color:transparent'><![endif]-->
                                <!--[if (mso)|(IE)]><td align='center' width='500' style='background-color:transparent;width:500px; border-top: 0px solid transparent; border-left: 0px solid transparent; border-bottom: 0px solid transparent; border-right: 0px solid transparent;' valign='top'><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 0px; padding-left: 0px; padding-top:5px; padding-bottom:5px;'><![endif]-->
                                <div class='col num12' style='min-width: 320px; max-width: 500px; display: table-cell; vertical-align: top; width: 500px;'>
                                    <div style='width:100% !important;'>
                                        <!--[if (!mso)&(!IE)]><!-->
                                        <div style='border-top:0px solid transparent; border-left:0px solid transparent; border-bottom:0px solid transparent; border-right:0px solid transparent; padding-top:5px; padding-bottom:5px; padding-right: 0px; padding-left: 0px;'>
                                            <!--<![endif]-->
                                            <!--[if mso]><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 10px; padding-left: 10px; padding-top: 10px; padding-bottom: 10px; font-family: Arial, sans-serif'><![endif]-->
                                            <div style='color:#555555;font-family:Arial, Helvetica Neue, Helvetica, sans-serif;line-height:1.2;padding-top:10px;padding-right:10px;padding-bottom:10px;padding-left:10px;'>
                                                <div style='line-height: 1.2; font-size: 12px; color: #555555; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; mso-line-height-alt: 14px;'>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Dear {USERNAME},</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>This is to bring to your notice that your request for Attendance raised using the FG MySPACE Mobile App was sent to your manager for approval and have been rejected.</p>
                                                      <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                      <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>You are requested to have an offline discussion with your manager and accordingly re-initiate your attendance / initiate Attendance Regularisation through FG MySPACE Mobile App as appropriate. In case you were on leave, you may regularize the attendance by applying appropriate leave otherwise, unregularized absenteeism results in loss of pay in your payroll.</p>
                                                    
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                     <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Regards,</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'><strong>Team FG MySPACE</strong></p>
                                                </div>
                                            </div>
                                            <!--[if mso]></td></tr></table><![endif]-->
                                            <!--[if (!mso)&(!IE)]><!-->
                                        </div>
                                        <!--<![endif]-->
                                    </div>
                                </div>
                                <!--[if (mso)|(IE)]></td></tr></table><![endif]-->
                                <!--[if (mso)|(IE)]></td></tr></table></td></tr></table><![endif]-->
                            </div>
                        </div>
                    </div>
                    <!--[if (mso)|(IE)]></td></tr></table><![endif]-->
                </td>
            </tr>
        </tbody>
    </table>
    <!--[if (IE)]></div><![endif]-->
</body>
</html>";




            var htmlBody = htmlStr;

            htmlBody = htmlBody.Replace("{USERNAME}", userName);
            htmlBody = htmlBody.Replace("{ManagerName}", employeeManagerName);
            htmlBody = htmlBody.Replace("{REASONREJECTION}", reasons);


            sb.Append(htmlBody);

            return Convert.ToString(sb);
        }

        private string getMobileUserRequestApprovedEmailBody(string userName, string employeeManagerName)
        {
            StringBuilder sb = new StringBuilder();
            var fileDetail = "";//Server.MapPath("Helpers//welcomeEmailBody.html")); //Path.Combine(Directory.GetCurrentDirectory(), $"Helpers\\welcomeEmailBody.html");

            string htmlStr = @"<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Transitional //EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd'>

<html xmlns='http://www.w3.org/1999/xhtml' xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:v='urn:schemas-microsoft-com:vml'>
<head>
    <meta content='text/html; charset=utf-8' http-equiv='Content-Type' />
    <meta content='width=device-width' name='viewport' />
    <meta content='IE=edge' http-equiv='X-UA-Compatible' />
    <title></title>
    <style type='text/css'>
        body {
            margin: 0;
            padding: 0;
        }

        table,
        td,
        tr {
            vertical-align: top;
            border-collapse: collapse;
        }

        * {
            line-height: inherit;
        }

        a[x-apple-data-detectors=true] {
            color: inherit !important;
            text-decoration: none !important;
        }
    </style>
    <style id='media-query' type='text/css'>
        @media (max-width: 520px) {

            .block-grid,
            .col {
                min-width: 320px !important;
                max-width: 100% !important;
                display: block !important;
            }

            .block-grid {
                width: 100% !important;
            }

            .col {
                width: 100% !important;
            }

                .col > div {
                    margin: 0 auto;
                }

            img.fullwidth,
            img.fullwidthOnMobile {
                max-width: 100% !important;
            }

            .no-stack .col {
                min-width: 0 !important;
                display: table-cell !important;
            }

            .no-stack.two-up .col {
                width: 50% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num8 {
                width: 66% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num3 {
                width: 25% !important;
            }

            .no-stack .col.num6 {
                width: 50% !important;
            }

            .no-stack .col.num9 {
                width: 75% !important;
            }

            .video-block {
                max-width: none !important;
            }

            .mobile_hide {
                min-height: 0px;
                max-height: 0px;
                max-width: 0px;
                display: none;
                overflow: hidden;
                font-size: 0px;
            }

            .desktop_hide {
                display: block !important;
                max-height: none !important;
            }
        }
    </style>
</head>
<body class='clean-body' style='margin: 0; padding: 0; -webkit-text-size-adjust: 100%; background-color: #FFFFFF;'>
                   <div style='background-color:transparent;'>
                        <div class='block-grid' style='Margin: 0 auto; min-width: 320px; max-width: 500px; overflow-wrap: break-word; word-wrap: break-word; word-break: break-word; background-color: transparent;float:left;'>
                            <div style='border-collapse: collapse;display: table;width: 100%;background-color:transparent;'>
                                <!--[if (mso)|(IE)]><table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:transparent;'><tr><td align='center'><table cellpadding='0' cellspacing='0' border='0' style='width:500px'><tr class='layout-full-width' style='background-color:transparent'><![endif]-->
                                <!--[if (mso)|(IE)]><td align='center' width='500' style='background-color:transparent;width:500px; border-top: 0px solid transparent; border-left: 0px solid transparent; border-bottom: 0px solid transparent; border-right: 0px solid transparent;' valign='top'><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 0px; padding-left: 0px; padding-top:5px; padding-bottom:5px;'><![endif]-->
                                <div class='col num12' style='min-width: 320px; max-width: 500px; display: table-cell; vertical-align: top; width: 500px;'>
                                    <div style='width:100% !important;'>
                                        <!--[if (!mso)&(!IE)]><!-->
                                        <div style='border-top:0px solid transparent; border-left:0px solid transparent; border-bottom:0px solid transparent; border-right:0px solid transparent; padding-top:5px; padding-bottom:5px; padding-right: 0px; padding-left: 0px;'>
                                            <!--<![endif]-->
                                            <!--[if mso]><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 10px; padding-left: 10px; padding-top: 10px; padding-bottom: 10px; font-family: Arial, sans-serif'><![endif]-->
                                            <div style='color:#555555;font-family:Arial, Helvetica Neue, Helvetica, sans-serif;line-height:1.2;padding-top:10px;padding-right:10px;padding-bottom:10px;padding-left:10px;'>
                                                <div style='line-height: 1.2; font-size: 12px; color: #555555; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; mso-line-height-alt: 14px;'>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Dear {USERNAME},</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>This is to bring to your notice that your request for Attendance raised using the FG MySPACE Mobile App was sent to your manager for approval and have been approved.</p>
                                                                
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                      <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Regards,</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'><strong>Team FG MySPACE</strong></p>
                                                </div>
                                            </div>
                                        </div>                                    
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
</body>
</html>";


            var htmlBody = htmlStr;

            htmlBody = htmlBody.Replace("{USERNAME}", userName);
            htmlBody = htmlBody.Replace("{ManagerName}", employeeManagerName);

            sb.Append(htmlBody);

            return Convert.ToString(sb);
        }

        public string UpdateWfhUsers()
        {

            List<string> wfhUsers=_appRemoteConfig.WfhUsers;
            var userslist = context.FgliUsers.ToList();
            List<FgliUser> users = new List<FgliUser>();
            foreach (var item in wfhUsers)
            {
                var user =userslist.Where(x => x.BusinessEmail == item).FirstOrDefault();
                if (user != null)
                {
                    user.Wfh = "Yes";
                    context.FgliUsers.Update(user).Property(x => x.Id).IsModified = false;
                    context.SaveChanges();
                }
                var user1 = userslist.Where(x => x.UserId == "401033").FirstOrDefault();
                if (user1 != null)
                {
                    user1.Wfh = "Yes";
                    context.FgliUsers.Update(user1).Property(x => x.Id).IsModified = false;
                    context.SaveChanges();
                }
                var user2 = userslist.Where(x => x.UserId == "1137627").FirstOrDefault();
                if (user2 != null)
                {
                    user2.UserStatus = "InActive";
                    context.FgliUsers.Update(user2).Property(x => x.Id).IsModified = false;
                    context.SaveChanges();
                }
                var user3 = userslist.Where(x => x.UserId == "1144156").FirstOrDefault();
                if (user3 != null)
                {
                    user3.UserStatus = "InActive";
                    context.FgliUsers.Update(user3).Property(x => x.Id).IsModified = false;
                    context.SaveChanges();
                }
                var user4 = userslist.Where(x => x.UserId == "1140342").FirstOrDefault();
                if (user4 != null)
                {
                    user3.UserStatus = "InActive";
                    context.FgliUsers.Update(user3).Property(x => x.Id).IsModified = false;
                    context.SaveChanges();
                }


            }
            
            return "updated";
        }
        private string getMobileUserRequestExpiredEmailBody(string userName, string employeeManagerName)
        {

            string reasons = "Manager has not taken action";
            StringBuilder sb = new StringBuilder();
            var fileDetail = "";//Server.MapPath("Helpers//welcomeEmailBody.html")); //Path.Combine(Directory.GetCurrentDirectory(), $"Helpers\\welcomeEmailBody.html");

            string htmlStr = @"<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Transitional //EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd'>

<html xmlns='http://www.w3.org/1999/xhtml' xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:v='urn:schemas-microsoft-com:vml'>
<head>
    <!--[if gte mso 9]><xml><o:OfficeDocumentSettings><o:AllowPNG/><o:PixelsPerInch>96</o:PixelsPerInch></o:OfficeDocumentSettings></xml><![endif]-->
    <meta content='text/html; charset=utf-8' http-equiv='Content-Type' />
    <meta content='width=device-width' name='viewport' />
    <!--[if !mso]><!-->
    <meta content='IE=edge' http-equiv='X-UA-Compatible' />
    <!--<![endif]-->
    <title></title>
    <!--[if !mso]><!-->
    <!--<![endif]-->
    <style type='text/css'>
        body {
            margin: 0;
            padding: 0;
        }

        table,
        td,
        tr {
            vertical-align: top;
            border-collapse: collapse;
        }

        * {
            line-height: inherit;
        }

        a[x-apple-data-detectors=true] {
            color: inherit !important;
            text-decoration: none !important;
        }
    </style>
    <style id='media-query' type='text/css'>
        @media (max-width: 520px) {

            .block-grid,
            .col {
                min-width: 320px !important;
                max-width: 100% !important;
                display: block !important;
            }

            .block-grid {
                width: 100% !important;
            }

            .col {
                width: 100% !important;
            }

                .col > div {
                    margin: 0 auto;
                }

            img.fullwidth,
            img.fullwidthOnMobile {
                max-width: 100% !important;
            }

            .no-stack .col {
                min-width: 0 !important;
                display: table-cell !important;
            }

            .no-stack.two-up .col {
                width: 50% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num8 {
                width: 66% !important;
            }

            .no-stack .col.num4 {
                width: 33% !important;
            }

            .no-stack .col.num3 {
                width: 25% !important;
            }

            .no-stack .col.num6 {
                width: 50% !important;
            }

            .no-stack .col.num9 {
                width: 75% !important;
            }

            .video-block {
                max-width: none !important;
            }

            .mobile_hide {
                min-height: 0px;
                max-height: 0px;
                max-width: 0px;
                display: none;
                overflow: hidden;
                font-size: 0px;
            }

            .desktop_hide {
                display: block !important;
                max-height: none !important;
            }
        }
    </style>
</head>
<body class='clean-body' style='margin: 0; padding: 0; -webkit-text-size-adjust: 100%; background-color: #FFFFFF;'>
    <!--[if IE]><div class='ie-browser'><![endif]-->
    <table bgcolor='#FFFFFF' cellpadding='0' cellspacing='0' class='nl-container' role='presentation' style='table-layout: fixed; vertical-align: top; min-width: 320px; Margin: 0 auto; border-spacing: 0; border-collapse: collapse; mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #FFFFFF; width: 100%;' valign='top' width='100%'>
        <tbody>
            <tr style='vertical-align: top;' valign='top'>
                <td style='word-break: break-word; vertical-align: top;' valign='top'>
                    <!--[if (mso)|(IE)]><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td align='center' style='background-color:#FFFFFF'><![endif]-->
                    <div style='background-color:transparent;'>
                        <div class='block-grid' style='Margin: 0 auto; min-width: 320px; max-width: 500px; overflow-wrap: break-word; word-wrap: break-word; word-break: break-word; background-color: transparent;float:left;'>
                            <div style='border-collapse: collapse;display: table;width: 100%;background-color:transparent;'>
                                <!--[if (mso)|(IE)]><table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:transparent;'><tr><td align='center'><table cellpadding='0' cellspacing='0' border='0' style='width:500px'><tr class='layout-full-width' style='background-color:transparent'><![endif]-->
                                <!--[if (mso)|(IE)]><td align='center' width='500' style='background-color:transparent;width:500px; border-top: 0px solid transparent; border-left: 0px solid transparent; border-bottom: 0px solid transparent; border-right: 0px solid transparent;' valign='top'><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 0px; padding-left: 0px; padding-top:5px; padding-bottom:5px;'><![endif]-->
                                <div class='col num12' style='min-width: 320px; max-width: 500px; display: table-cell; vertical-align: top; width: 500px;'>
                                    <div style='width:100% !important;'>
                                        <!--[if (!mso)&(!IE)]><!-->
                                        <div style='border-top:0px solid transparent; border-left:0px solid transparent; border-bottom:0px solid transparent; border-right:0px solid transparent; padding-top:5px; padding-bottom:5px; padding-right: 0px; padding-left: 0px;'>
                                            <!--<![endif]-->
                                            <!--[if mso]><table width='100%' cellpadding='0' cellspacing='0' border='0'><tr><td style='padding-right: 10px; padding-left: 10px; padding-top: 10px; padding-bottom: 10px; font-family: Arial, sans-serif'><![endif]-->
                                            <div style='color:#555555;font-family:Arial, Helvetica Neue, Helvetica, sans-serif;line-height:1.2;padding-top:10px;padding-right:10px;padding-bottom:10px;padding-left:10px;'>
                                                <div style='line-height: 1.2; font-size: 12px; color: #555555; font-family: Arial, Helvetica Neue, Helvetica, sans-serif; mso-line-height-alt: 14px;'>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Dear {USERNAME},</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>This is to bring to your notice that your request for Attendance raised using the FG MySPACE Mobile App was sent to your manager for approval.  It is to further notify that, request sent to your manager have been expired in the absence of action from your manager.</p>
                                                     <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'> </p>
                                                     <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>You are requested to initiate Attendance Regularisation through FG MySPACE Mobile App to avoid any loss of pay in your payroll.</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'>Regards,</p>
                                                    <p style='line-height: 1.2; word-break: break-word; mso-line-height-alt: NaNpx; margin: 0;'><strong>Team FG MySPACE</strong></p>
                                                </div>
                                            </div>
                                            <!--[if mso]></td></tr></table><![endif]-->
                                            <!--[if (!mso)&(!IE)]><!-->
                                        </div>
                                        <!--<![endif]-->
                                    </div>
                                </div>
                                <!--[if (mso)|(IE)]></td></tr></table><![endif]-->
                                <!--[if (mso)|(IE)]></td></tr></table></td></tr></table><![endif]-->
                            </div>
                        </div>
                    </div>
                    <!--[if (mso)|(IE)]></td></tr></table><![endif]-->
                </td>
            </tr>
        </tbody>
    </table>
    <!--[if (IE)]></div><![endif]-->
</body>
</html>";


            var htmlBody = htmlStr;


            htmlBody = htmlBody.Replace("{USERNAME}", userName);
            htmlBody = htmlBody.Replace("{ManagerName}", employeeManagerName);
            htmlBody = htmlBody.Replace("{REASONREJECTION}", reasons);
            htmlBody = htmlBody.Replace("{Message}", "your manager has not taken any action on your attendance request and therefore the request has been expired.  You are requested to regularize your attendance using “Attendance Regularization” for the mentioned date to avoid loss of pay.");


            sb.Append(htmlBody);

            return Convert.ToString(sb);
        }





    }

    public class FgliUserBirthday
    {

        public string UserName { get; set; }
        public string UserId { get; set; }
        public string BusinessEmail { get; set; }
        public DateTime? Dob { get; set; }



    }

    public class FgliUserActiveOrInactive
    {

        public string UserName { get; set; }
        public string UserId { get; set; }
        public string BusinessEmail { get; set; }
        public string UserStatus { get; set; }


    }
    public class FgliUserWorkAnniversary
    {

        public string UserName { get; set; }
        public string UserId { get; set; }
        public string BusinessEmail { get; set; }
        public DateTime? EmploymentStartDate { get; set; }

    }


  

}
