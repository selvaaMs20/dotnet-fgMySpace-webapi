using FGLIAttendanceApp.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Helpers
{
    public class SFInterfaceHelper
    {
        private readonly SFInterfaceSettings _sfInterfaceSettings;
        private readonly APIErrorHelper _aPIErrorHelper;
        string _sfInterfaceCredentials = string.Empty;
        FGDBContext context;

        int maxRetryCountForUpsertAttendance = 5;

        public SFInterfaceHelper(FGDBContext db, IOptions<SFInterfaceSettings> sfInterfaceSettings, APIErrorHelper aPIErrorHelper)
        {
            context = db;
            _sfInterfaceSettings = sfInterfaceSettings.Value;
            _aPIErrorHelper = aPIErrorHelper;
            _sfInterfaceCredentials = $"{_sfInterfaceSettings.UserName}:{_sfInterfaceSettings.Password}";
        }

        #region Public Methods
        public async Task<string> UpsertAttendance(ExternalTimeData externalTimeData, bool requestFromMobileApp, int retryCount = 0)
        {
            HttpResponseMessage response = null;

            try
            {
                if (retryCount <= maxRetryCountForUpsertAttendance)
                {
                    retryCount++;

                    UpsertAttendance upsertAttendance = new UpsertAttendance();

                    upsertAttendance.ExternalTimeData = externalTimeData;

                    using (HttpClient client = new HttpClient())
                    {
                        var byteArray = Encoding.ASCII.GetBytes(_sfInterfaceCredentials);
                        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        string requestUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.UpsertAttendance}";

                        var request = new HttpRequestMessage
                        {
                            Method = HttpMethod.Get,
                            RequestUri = new Uri(requestUrl),
                            Content = new StringContent(JsonConvert.SerializeObject(upsertAttendance), Encoding.UTF8, "application/json")
                        };
                        client.Timeout = TimeSpan.FromMinutes(5);
                        response = await client.SendAsync(request);
                        string responseString = await response.Content.ReadAsStringAsync();
                        response.EnsureSuccessStatusCode();

                        return responseString;
                    }
                }
                else
                {
                    throw new Exception("Success Factor service is unavailable");
                }
            }
            catch (HttpRequestException)
            {
                //If service is not available try for 5 more times
                if (response != null && response.StatusCode == HttpStatusCode.ServiceUnavailable)
                {
                    return await UpsertAttendance(externalTimeData, requestFromMobileApp, retryCount);
                }
                else
                    throw;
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

        public async Task<List<ExternalTimeDatas>> GetEmployeeTimeHistory(string userId)
        {
            List<ExternalTimeDatas> employeeTimeHistory = new List<ExternalTimeDatas>();

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var byteArray = Encoding.ASCII.GetBytes(_sfInterfaceCredentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    string requestUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.AttenRegular}";

                    var postRequest = new
                    {
                        EmployeeTime = new { userId }
                    };

                    string postBody = JsonConvert.SerializeObject(postRequest);

                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = new Uri(requestUrl),
                        Content = new StringContent(postBody, Encoding.UTF8, "application/json")
                    };
                    client.Timeout = TimeSpan.FromMinutes(5);
                    var response = await client.SendAsync(request);
                    string responseString = await response.Content.ReadAsStringAsync();
                    response.EnsureSuccessStatusCode();

                    EmployeeTimeHistory externalTimeData = JsonConvert.DeserializeObject<EmployeeTimeHistory>(responseString);

                    if (externalTimeData != null && externalTimeData.EmployeeTime != null && externalTimeData.EmployeeTime.EmployeeTime != null)
                        employeeTimeHistory = externalTimeData.EmployeeTime.EmployeeTime;

                    _aPIErrorHelper.CreateSFAPILogs(response.StatusCode.ToString(), response.RequestMessage.Method.ToString(), response.RequestMessage.RequestUri.AbsoluteUri);

                    return employeeTimeHistory;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<ExternalTimeDatas>> GetEmployeeTimeValidateForAttendance(string userId)
        {
            List<ExternalTimeDatas> employeeTimeHistory = new List<ExternalTimeDatas>();

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var byteArray = Encoding.ASCII.GetBytes(_sfInterfaceCredentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    string requestUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.AttenValidate}";

                    var postRequest = new
                    {
                        EmployeeTime = new { userId }
                    };

                    string postBody = JsonConvert.SerializeObject(postRequest);

                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = new Uri(requestUrl),
                        Content = new StringContent(postBody, Encoding.UTF8, "application/json")
                    };
                    client.Timeout = TimeSpan.FromMinutes(5);
                    var response = await client.SendAsync(request);
                    string responseString = await response.Content.ReadAsStringAsync();

                    response.EnsureSuccessStatusCode();

                    EmployeeTimeHistory externalTimeData = JsonConvert.DeserializeObject<EmployeeTimeHistory>(responseString);

                    if (externalTimeData != null && externalTimeData.EmployeeTime != null && externalTimeData.EmployeeTime.EmployeeTime != null)
                        employeeTimeHistory = externalTimeData.EmployeeTime.EmployeeTime;

                    _aPIErrorHelper.CreateSFAPILogs(response.StatusCode.ToString(), response.RequestMessage.Method.ToString(), response.RequestMessage.RequestUri.AbsoluteUri);

                    return employeeTimeHistory;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public dynamic GetAttendanceHistoryFromSF()
        {
            string responseData;
            string requestUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.AttenHistory}";

            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(requestUrl);

            request.Method = "GET";
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(_sfInterfaceCredentials);
            string val = System.Convert.ToBase64String(plainTextBytes);
            request.Headers.Add("Content-Type", "application/json");
            request.Headers.Add("Authorization", "Basic " + val);


            try
            {
                using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                {
                    using (System.IO.StreamReader r = new System.IO.StreamReader(httpWebResponse.GetResponseStream()))
                    {
                        responseData = r.ReadToEnd();

                        _aPIErrorHelper.CreateSFAPILogs(httpWebResponse.StatusCode.ToString(), httpWebResponse.Method.ToString(), httpWebResponse.ResponseUri.AbsoluteUri);

                    }
                }
            }
            catch (WebException ex)
            {
                using (System.IO.StreamReader sr = new System.IO.StreamReader(ex.Response.GetResponseStream()))
                {
                    responseData = sr.ReadToEnd();
                }
            }

            return responseData;
        }


        public async  Task<string> GetLeaveBalanceFromSF(string userID)
        {
            string LeaveBalance_Url = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.LeaveBalance}";
            try
            {
                EmpTimeAccountBalancess empTimeAccountBalances = new EmpTimeAccountBalancess();
                empTimeAccountBalances.EmpTimeAccountBalance = new EmpTimeAccountBalance();
                empTimeAccountBalances.EmpTimeAccountBalance.userId = userID.ToString();

                string requestBody = JsonConvert.SerializeObject(empTimeAccountBalances);
                string modified_requestBody = requestBody.Replace("empTimeAccountBalance", "EmpTimeAccountBalance");
                var result = await HTTP_GET(LeaveBalance_Url, modified_requestBody);





                return result;
            }
            catch (Exception ex)
            {

             //   API_Helper.Attendance_APIHelper.Log_Error(ex.StackTrace, ex.Message);
                throw;
            }

        }



        public async  Task<string> AttendanceRegularizeHistory(string userID)
        {
            string AttenRegHistUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.AttenRegular}";
            try
            {

                EmployeeTimes employeeTime = new EmployeeTimes();
                employeeTime.EmployeeTime = new EmployeeTime();
                employeeTime.EmployeeTime.userId = userID;

                string requestBody = JsonConvert.SerializeObject(employeeTime);
                string modified_requestBody = requestBody.Replace("employeeTime", "EmployeeTime");
                var result = await HTTP_GET(AttenRegHistUrl, modified_requestBody);
                return result;

            }
            catch (Exception ex)
            {

               // API_Helper.Attendance_APIHelper.Log_Error(ex.StackTrace, ex.Message);
                throw;
            }

        }

        public async  Task<string> Holidays(string userId)
        {
            string HolidayUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.Holidays}";
            try
            {
                SFUserId sFUserId = new SFUserId();
                sFUserId.userId = userId;
                string requestBody = JsonConvert.SerializeObject(sFUserId);
                var result = await HTTP_GET(HolidayUrl, requestBody);
                return result;
            }
            catch (Exception ex)
            {
              //  API_Helper.Attendance_APIHelper.Log_Error(ex.StackTrace, ex.Message);
                throw;
            }
        }

        public async  Task<string> AttendanceRegularize(string userID, AttendnaceRegularize regularize)
        {
            string RegularizationUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.UpserLeaveReq}";

            try
            {
                var regDate = DateTime.Parse(regularize.regStartDate);


                EmployeeTimes employeeTimes = new EmployeeTimes();
                employeeTimes.EmployeeTime = new EmployeeTime();
                employeeTimes.EmployeeTime.startDate = regularize.regStartDate;
                employeeTimes.EmployeeTime.externalCode = regularize.regStartDate + "_" + userID;
                employeeTimes.EmployeeTime.userId = userID;
                //Fro Prod
                employeeTimes.EmployeeTime.timeType = AttendanceRegularize_Constants.AttendanceRegularize_Type;
                //For QA
              //  employeeTimes.EmployeeTime.timeType = "ATTR"; //ATT-For marking attendance ATTR - QA Regularization
                employeeTimes.EmployeeTime.approvalStatus = Leave_Status.LeaveStatus_Pending.ToUpper();
                employeeTimes.EmployeeTime.endDate = regularize.regStartDate;

                string requestBody = JsonConvert.SerializeObject(employeeTimes);
                string modified_requestBody = requestBody.Replace("employeeTime", "EmployeeTime");
                var result = await HTTP_GET(RegularizationUrl, modified_requestBody);
                return result;

            }
            catch (Exception ex)
            {
                //API_Helper.Attendance_APIHelper.Log_Error(ex.StackTrace, ex.Message);
                throw;
            }

        }


        public async Task<string> LeaveValidate(string userID)
        {
            string LeaveValidation_Url = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.AllLeaves}";
            try
            {
                EmployeeTimes employeeTimes = new EmployeeTimes();
                employeeTimes.EmployeeTime = new EmployeeTime();
                employeeTimes.EmployeeTime.userId = userID;

                string requestBody = JsonConvert.SerializeObject(employeeTimes);
                string modified_requestBody = requestBody.Replace("employeeTime", "EmployeeTime");
                var result = await HTTP_GET(LeaveValidation_Url, modified_requestBody);
                return result;

            }
            catch (Exception ex)
            {

              //  API_Helper.Attendance_APIHelper.Log_Error(ex.StackTrace, ex.Message);
                throw ex;
            }

        }

        public async  Task<string> LeaveRequest(string userID, string startDate, string endDate, string leaveType, string expectedDate)
        {
            try
            {
                string LeaveReqUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.UpserLeaveReq}";

                EmployeeTimes employeeTimes = new EmployeeTimes();
                employeeTimes.EmployeeTime = new EmployeeTime();
                employeeTimes.EmployeeTime.userId = userID;
                employeeTimes.EmployeeTime.approvalStatus = Leave_Status.LeaveStatus_Pending.ToUpper();
                employeeTimes.EmployeeTime.endDate = endDate;
                employeeTimes.EmployeeTime.startDate = startDate;
                employeeTimes.EmployeeTime.timeType = leaveType;
                employeeTimes.EmployeeTime.externalCode = startDate.Replace("/", "-") + "_" + userID;
                employeeTimes.EmployeeTime.loaExpectedReturnDate = expectedDate;

                string requestBody = JsonConvert.SerializeObject(employeeTimes);
                string modified_requestBody = requestBody.Replace("employeeTime", "EmployeeTime");
                var result = await HTTP_GET(LeaveReqUrl, modified_requestBody);
                return result;

            }
            catch (Exception ex)
            {

               // API_Helper.Attendance_APIHelper.Log_Error(ex.StackTrace, ex.Message);
                throw;
            }

        }



        public async Task<string> HTTP_GET(string url, string requestbody)
        {

            try
            {
                using (HttpClient client = new HttpClient())
                {

                        var byteArray = Encoding.ASCII.GetBytes(_sfInterfaceCredentials);
                        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        //string requestUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.LeaveBalance}";

                        //var postRequest = new
                        //{
                        //    EmployeeTime = new { userId }
                        //};

                        //string postBody = JsonConvert.SerializeObject(postRequest);

                        var request = new HttpRequestMessage
                        {
                            Method = HttpMethod.Get,
                            RequestUri = new Uri(url),
                            Content = new StringContent(requestbody, Encoding.UTF8, "application/json")
                        };
                        client.Timeout = TimeSpan.FromMinutes(5);
                        //_aPIErrorHelper.CreateErrorLogs("AttenValidate-Input", requestbody);
                        var response = await client.SendAsync(request);
                        string responseString = await response.Content.ReadAsStringAsync();

                     //   response.EnsureSuccessStatusCode();
                    
                    return responseString;
                    
                 
                }
            }
            catch (Exception ex)
            {

                //.Log_Error(ex.StackTrace, ex.Message);
                throw ex;
            }
        }
        public List<GetAttendanceDetail> GetAttendanceDetailsFromSF(GetAttendanceDetailsFromSF getAttendanceDetailsFromSF)
        {
            string responseData;
            string requestUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.AttenHistory}";

            List<GetAttendanceDetail> getAttendanceDetailResult = new List<GetAttendanceDetail>();


            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(requestUrl);

            request.Method = "GET";
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(_sfInterfaceCredentials);
            string val = System.Convert.ToBase64String(plainTextBytes);
            request.Headers.Add("Content-Type", "application/json");
            request.Headers.Add("Authorization", "Basic " + val);


            try
            {
                using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                {
                    using (System.IO.StreamReader r = new System.IO.StreamReader(httpWebResponse.GetResponseStream()))
                    {
                        responseData = r.ReadToEnd();

                        _aPIErrorHelper.CreateSFAPILogs(httpWebResponse.StatusCode.ToString(), httpWebResponse.Method.ToString(), httpWebResponse.ResponseUri.AbsoluteUri);

                        if (responseData != null)
                        {
                            AttendanceHistory externalTimeData = JsonConvert.DeserializeObject<AttendanceHistory>(responseData);

                            if (externalTimeData != null)
                            {

                                var AttendanceDetails = externalTimeData.ExternalTimeData.ExternalTimeData;

                                var result = (from a in AttendanceDetails where a.startDate.HasValue && a.startDate >= getAttendanceDetailsFromSF.StartDate && a.startDate <= getAttendanceDetailsFromSF.EndDate select a).ToList();

                                List<GetAttendanceDetail> getAttendanceDetailList = new List<GetAttendanceDetail>();

                                foreach (ExternalTimeDatas item in result)
                                {
                                    GetAttendanceDetail getAttendanceDetail = new GetAttendanceDetail();
                                    getAttendanceDetail.business_email = getEmailId(item.userId);
                                    getAttendanceDetail.cust_SigninIP = item.cust_SigninIP;
                                    getAttendanceDetail.hours = item.hours;
                                    getAttendanceDetail.externalCode = item.externalCode;
                                    getAttendanceDetail.costCenter = item.costCenter;
                                    getAttendanceDetail.cust_SignoutIP = item.cust_SignoutIP;
                                    getAttendanceDetail.timeType = item.timeType;
                                    getAttendanceDetail.userId = item.userId;
                                    getAttendanceDetail.userName = getUserName(item.userId);
                                    getAttendanceDetail.cust_Latitude = item.cust_Latitude;
                                    getAttendanceDetail.cust_LocationID = item.cust_LocationID;
                                    getAttendanceDetail.lat_long = $"{item.cust_Latitude},{item.cust_Longitude}";
                                    getAttendanceDetail.startTime = convertDateTime(item.startTime, "hh:mm tt").Replace(":", ".");
                                    getAttendanceDetail.cust_Longitude = item.cust_Longitude;
                                    getAttendanceDetail.endTime = convertDateTime(item.endTime, "hh:mm tt").Replace(":", ".");
                                    getAttendanceDetail.startDate = convertDateTime(item.startDate, "dd-MM-yyyy");

                                    getAttendanceDetailList.Add(getAttendanceDetail);
                                }

                                if (getAttendanceDetailsFromSF.EmailID != "")
                                {
                                    getAttendanceDetailResult = (from a in getAttendanceDetailList where a.business_email == getAttendanceDetailsFromSF.EmailID select a).ToList();

                                }
                                else
                                {
                                    getAttendanceDetailResult = getAttendanceDetailList;
                                }
                            }
                        }
                    }
                }
            }
            catch (WebException ex)
            {
                using (System.IO.StreamReader sr = new System.IO.StreamReader(ex.Response.GetResponseStream()))
                {
                    responseData = sr.ReadToEnd();
                }
            }

            return getAttendanceDetailResult;

        }

        public async Task<string> SFAPICalls(SFAPIBotRequest sfBotRequest)
        {

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var byteArray = Encoding.ASCII.GetBytes(_sfInterfaceCredentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    sfBotRequest.PostBody = convertLeaveTypeCodesForBotInRequest(sfBotRequest.PostBody);

                    string requestUrl = sfBotRequest.Url;
                    string postBody = sfBotRequest.PostBody;

                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = new Uri(requestUrl),
                        Content = new StringContent(sfBotRequest.PostBody, Encoding.UTF8, "application/json")
                    };
                    client.Timeout = TimeSpan.FromMinutes(5);
                    _aPIErrorHelper.CreateBotErrorLogs("SFAPICalls-Input", JsonConvert.SerializeObject(sfBotRequest));
                    var response = await client.SendAsync(request);
                    string responseString = await response.Content.ReadAsStringAsync();
                    _aPIErrorHelper.CreateBotErrorLogs("SFAPICalls-Output", responseString);

                    response.EnsureSuccessStatusCode();

                    responseString = convertLeaveTypeCodesForBotInResponse(responseString);

                    return responseString;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task TestTimeout()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    string requestUrl = "https://localhost:44385/api/weatherforecast";

                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = new Uri(requestUrl),
                    };

                    client.Timeout = TimeSpan.FromMinutes(5);
                    //client.DefaultRequestHeaders.Connection.ParseAdd("keep-alive");
                    var response = await client.SendAsync(request);
                    string responseString = await response.Content.ReadAsStringAsync();

                    response.EnsureSuccessStatusCode();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public string MarkInInActiveUsers()
        {
            string response = Constants.failed;
            string requestUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.EmplTermination}";

            string responseData;
            try
            {
                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(requestUrl);

                request.Method = "GET";
                var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(_sfInterfaceCredentials);
                string val = System.Convert.ToBase64String(plainTextBytes);
                request.Headers.Add("Content-Type", "application/json");
                request.Headers.Add("Authorization", "Basic " + val);


                try
                {
                    using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                    {
                        using (System.IO.StreamReader r = new System.IO.StreamReader(httpWebResponse.GetResponseStream()))
                        {
                            responseData = r.ReadToEnd();
                            _aPIErrorHelper.CreateSFAPILogs(httpWebResponse.StatusCode.ToString(), httpWebResponse.Method.ToString(), httpWebResponse.ResponseUri.AbsoluteUri);
                        }
                    }
                }
                catch (WebException ex)
                {
                    using (System.IO.StreamReader sr = new System.IO.StreamReader(ex.Response.GetResponseStream()))
                    {
                        responseData = sr.ReadToEnd();
                    }
                }

                if (responseData != null && responseData.Length > 0)
                {
                    EmployeeTermination employeeTermination = JsonConvert.DeserializeObject<EmployeeTermination>(responseData);
                    foreach (EmplTermination item in employeeTermination.EmpTermination.EmpTermination)
                    {
                        var entity = context.FgliUsers.Find(item.user_id);

                        if (entity != null)
                        {
                            entity.UserStatus = "INACTIVE";

                            context.FgliUsers.Update(entity).Property(x => x.Id).IsModified = false;
                            context.SaveChanges();
                        }
                        else
                        {
                            //return "User Id is not exist in the FGIL Users Table";  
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

        public string SyncLocations()
        {
            string responseData;
            string response = Constants.failed;
            string requestUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.Locations}";

            try
            {
                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(requestUrl);

                request.Method = "GET";
                var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(_sfInterfaceCredentials);
                string val = System.Convert.ToBase64String(plainTextBytes);
                request.Headers.Add("Content-Type", "application/json");
                request.Headers.Add("Authorization", "Basic " + val);

                try
                {
                    using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                    {
                        using (System.IO.StreamReader r = new System.IO.StreamReader(httpWebResponse.GetResponseStream()))
                        {
                            responseData = r.ReadToEnd();
                            _aPIErrorHelper.CreateSFAPILogs(httpWebResponse.StatusCode.ToString(), httpWebResponse.Method.ToString(), httpWebResponse.ResponseUri.AbsoluteUri);

                        }
                    }
                }
                catch (WebException ex)
                {
                    using (System.IO.StreamReader sr = new System.IO.StreamReader(ex.Response.GetResponseStream()))
                    {
                        responseData = sr.ReadToEnd();
                    }
                }

                //if (responseData != null && responseData.Length > 0)
                //{
                //    CustomerLocation customerLocation = JsonConvert.DeserializeObject<CustomerLocation>(responseData);
                //    foreach (CustLocation1 item in customerLocation.cust_LocationBranch.cust_LocationBranch)
                //    {
                //        var entity = context.FgliLocations.Find(item.externalCode);
                //        string custRadius = "300";

                //        if (entity == null)
                //        {
                //            FgliLocation FgliLocations = new FgliLocation();
                //            FgliLocations.CustLatitude = item.cust_Latitude;
                //            FgliLocations.CustLongitude = item.cust_Longitude;
                //            FgliLocations.ExternalCode = item.externalCode;
                //            FgliLocations.ExternalName = item.externalName;
                //            FgliLocations.CreatedBy = item.createdBy;
                //            FgliLocations.CreatedDateTime = item.createdDateTime;
                //            FgliLocations.CustRadiustoCover = (string.IsNullOrEmpty(item.cust_RadiustoCover) ? custRadius : item.cust_RadiustoCover);
                //            FgliLocations.LastModifiedBy = item.lastModifiedBy;
                //            FgliLocations.LastModifiedDateTime = item.lastModifiedDateTime;
                //            FgliLocations.EffectiveStartDate = item.effectiveStartDate;
                //            context.FgliLocations.Add(FgliLocations);
                //            context.SaveChanges();
                //        }
                //        else
                //        {
                //            entity.CustLatitude = item.cust_Latitude;
                //            entity.CustLongitude = item.cust_Longitude;
                //            entity.ExternalCode = item.externalCode;
                //            entity.ExternalName = item.externalName;
                //            entity.CreatedBy = item.createdBy;
                //            entity.CreatedDateTime = item.createdDateTime;
                //            entity.CustRadiustoCover = (string.IsNullOrEmpty(item.cust_RadiustoCover) ? custRadius : item.cust_RadiustoCover);
                //            entity.LastModifiedBy = item.lastModifiedBy;
                //            entity.LastModifiedDateTime = item.lastModifiedDateTime;
                //            entity.EffectiveStartDate = item.effectiveStartDate;
                //            context.FgliLocations.Update(entity).Property(x => x.Id).IsModified = false;
                //            context.SaveChanges();
                //        }
                //        response = Constants.success;
                //    }
                //}
                return Constants.success;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetUserLastPhoto(string userId)
        {
            try
            {
                string imageUrl = string.Empty;

                var notSyncedPhotoIds = context.FgliUserPhotos.Where(a => a.UserId == userId && (!a.SyncedWithSf.HasValue || !a.SyncedWithSf.Value) && a.Id == context.FgliUserPhotos.Where(b => b.UserId == a.UserId).Max(o => o.Id)).Select(o => new FgliUserPhoto
                {
                    UserId = o.UserId,
                    PersistentFaceId = o.PersistentFaceId,
                    Id = o.Id,
                    ModifiedDate = o.ModifiedDate,
                    CreatedDate = o.CreatedDate,
                    SyncedWithSf = o.SyncedWithSf
                }).ToList();

                List<Task> taskPhotoSync = new List<Task>();

                if (notSyncedPhotoIds != null && notSyncedPhotoIds.Count > 0)
                {
                    FgliUserPhoto userPhoto = notSyncedPhotoIds.FirstOrDefault();

                    imageUrl = context.FgliUserPhotos.Where(o => o.Id == userPhoto.Id).Select(o => o.ImageUrl).FirstOrDefault();

                    userPhoto.SyncedWithSf = true;
                    userPhoto.ModifiedDate = getDateTimeIST();
                    userPhoto.ImageUrl = imageUrl;

                    context.FgliUserPhotos.Update(userPhoto).Property(x => x.Id).IsModified = false;
                    context.SaveChanges();
                }

                return imageUrl;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public APIResponse SyncLatestPhoto()
        {
            APIResponse response = new APIResponse();

            try
            {
                //string imageUrl1 = context.FgliUserPhotos.Where(o => o.Id == 104).Select(o => o.ImageUrl).FirstOrDefault();

                var notSyncedPhotoIds = context.FgliUserPhotos.Where(a => (!a.SyncedWithSf.HasValue || !a.SyncedWithSf.Value) && a.Id == context.FgliUserPhotos.Where(b => b.UserId == a.UserId).Max(o => o.Id)).Select(o => new FgliUserPhoto
                {
                    UserId = o.UserId,
                    PersistentFaceId = o.PersistentFaceId,
                    Id = o.Id,
                    ModifiedDate = o.ModifiedDate,
                    CreatedDate = o.CreatedDate,
                    SyncedWithSf = o.SyncedWithSf
                }).ToList();

                List<Task> taskPhotoSync = new List<Task>();

                foreach (FgliUserPhoto userPhoto in notSyncedPhotoIds)
                {
                    string imageUrl = context.FgliUserPhotos.Where(o => o.Id == userPhoto.Id).Select(o => o.ImageUrl).FirstOrDefault();
                    SyncPhotoEC(userPhoto.UserId, imageUrl).Wait();

                    userPhoto.SyncedWithSf = true;
                    userPhoto.ModifiedDate = getDateTimeIST();
                    userPhoto.ImageUrl = imageUrl;

                    context.FgliUserPhotos.Update(userPhoto).Property(x => x.Id).IsModified = false;
                    context.SaveChanges();

                }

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
        public async Task SyncPhotoEC(string userId, string photo)
        {
            try
            {
                SyncPhotoInSFRequest updatePhotoRequest = new SyncPhotoInSFRequest();
                updatePhotoRequest.Photo = new SyncPhotoInSFPayLoad();
                updatePhotoRequest.Photo.photoType = "1";
                updatePhotoRequest.Photo.userId = userId;
                updatePhotoRequest.Photo.photo = photo;
                updatePhotoRequest.Photo.photoName = userId;

                using (HttpClient client = new HttpClient())
                {
                    var byteArray = Encoding.ASCII.GetBytes(_sfInterfaceCredentials);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    string requestUrl = $"{_sfInterfaceSettings.Endpoint}{_sfInterfaceSettings.UpdateSFPhoto}";

                    string postBody = string.Format("<photo><userId>{0}</userId><photo>{1}</photo></photo>", userId, photo);
                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = new Uri(requestUrl),
                        //Content = new StringContent(JsonConvert.SerializeObject(updatePhotoRequest), Encoding.UTF8, "application/json")
                        Content = new StringContent(postBody)
                    };
                    client.Timeout = TimeSpan.FromMinutes(5);
                    //commenting this out because , this will run in background
                    // _aPIErrorHelper.CreateErrorLogs("UpdateSFPhoto-Input", userId);
                    var response = await client.SendAsync(request);
                    string responseString = await response.Content.ReadAsStringAsync();
                    //_aPIErrorHelper.CreateErrorLogs("UpdateSFPhoto-Output", responseString);

                    response.EnsureSuccessStatusCode();

                    //_aPIErrorHelper.CreateSFAPILogs(response.StatusCode.ToString(), response.RequestMessage.Method.ToString(), response.RequestMessage.RequestUri.AbsoluteUri);

                    //return responseString;
                }
            }
            catch (Exception)
            {
                //throw;
            }
        }

        #endregion

        #region Private Methods
        private string convertDateTime(DateTime? value, string format)
        {
            return value?.ToString(format);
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

        private DateTime getDateTimeIST()
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.Now, "India Standard Time");
        }

        private string convertLeaveTypeCodesForBotInRequest(string resquestBody)
        {
            string environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            List<FgliLeaveType> fgliLeaveTypes = context.FgliLeaveTypes.ToList();

            if (string.IsNullOrWhiteSpace(environment))
            {
                foreach (FgliLeaveType fgliLeaveType in fgliLeaveTypes)
                {
                    resquestBody = resquestBody.Replace(fgliLeaveType.LeavetypeCode, fgliLeaveType.LeavetypeShortcode);
                }

            }
            //if (string.IsNullOrWhiteSpace(environment))
            //{
            //    resquestBody = resquestBody.Replace(LeaveType_Code.SickLeave_Code, LeaveType_Code.SickLeave_ShortCode);
            //    resquestBody = resquestBody.Replace(LeaveType_Code.PrivilegeLeave_Code, LeaveType_Code.PrivilegeLeave_ShortCode);
            //    resquestBody = resquestBody.Replace(LeaveType_Code.CasualLeave_Code, LeaveType_Code.CasualLeave_ShortCode);
            //}

            return resquestBody;
        }
        private string convertLeaveTypeCodesForBotInResponse(string responseBody)
        {
            string environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

            if (string.IsNullOrWhiteSpace(environment))
            {
                List<FgliLeaveType> fgliLeaveTypes = context.FgliLeaveTypes.ToList();
                if (responseBody.ToLower().Contains("emptimeaccountbalance"))
                {
                    foreach (FgliLeaveType fgliLeaveType in fgliLeaveTypes)
                    {
                        responseBody = responseBody.Replace(string.Format("\"{0}\"", fgliLeaveType.LeavetypeShortcode), string.Format("\"{0}\"", fgliLeaveType.LeavetypeFullcode));
                        responseBody = responseBody.Replace(string.Format("\\\"{0}\\\"", fgliLeaveType.LeavetypeShortcode), string.Format("\\\"{0}\\\"", fgliLeaveType.LeavetypeFullcode));

                    }

                    //    responseBody = responseBody.Replace(string.Format("\"{0}\"", LeaveType_Code.SickLeave_ShortCode), string.Format("\"{0}\"", LeaveType_Code.SickLeave_FullCode));
                    //    responseBody = responseBody.Replace(string.Format("\"{0}\"", LeaveType_Code.PrivilegeLeave_ShortCode), string.Format("\"{0}\"", LeaveType_Code.PrivilegeLeave_FullCode));
                    //    responseBody = responseBody.Replace(string.Format("\"{0}\"", LeaveType_Code.CasualLeave_ShortCode), string.Format("\"{0}\"", LeaveType_Code.CasualLeave_FullCode));

                    //    responseBody = responseBody.Replace(string.Format("\\\"{0}\\\"", LeaveType_Code.SickLeave_ShortCode), string.Format("\\\"{0}\\\"", LeaveType_Code.SickLeave_FullCode));
                    //    responseBody = responseBody.Replace(string.Format("\\\"{0}\\\"", LeaveType_Code.PrivilegeLeave_ShortCode), string.Format("\\\"{0}\\\"", LeaveType_Code.PrivilegeLeave_FullCode));
                    //    responseBody = responseBody.Replace(string.Format("\\\"{0}\\\"", LeaveType_Code.CasualLeave_ShortCode), string.Format("\\\"{0}\\\"", LeaveType_Code.CasualLeave_FullCode));
                }
                else
                {
                    foreach (FgliLeaveType fgliLeaveType in fgliLeaveTypes)
                    {
                        responseBody = responseBody.Replace(string.Format("\"{0}\"", fgliLeaveType.LeavetypeShortcode), string.Format("\"{0}\"", fgliLeaveType.LeavetypeCode));
                        responseBody = responseBody.Replace(string.Format("\\\"{0}\\\"", fgliLeaveType.LeavetypeShortcode), string.Format("\\\"{0}\\\"", fgliLeaveType.LeavetypeCode));

                    }
                    //responseBody = responseBody.Replace(string.Format("\"{0}\"", LeaveType_Code.SickLeave_ShortCode), string.Format("\"{0}\"", LeaveType_Code.SickLeave_Code));
                    //responseBody = responseBody.Replace(string.Format("\"{0}\"", LeaveType_Code.PrivilegeLeave_ShortCode), string.Format("\"{0}\"", LeaveType_Code.PrivilegeLeave_Code));
                    //responseBody = responseBody.Replace(string.Format("\"{0}\"", LeaveType_Code.CasualLeave_ShortCode), string.Format("\"{0}\"", LeaveType_Code.CasualLeave_Code));

                    //responseBody = responseBody.Replace(string.Format("\\\"{0}\\\"", LeaveType_Code.SickLeave_ShortCode), string.Format("\\\"{0}\\\"", LeaveType_Code.SickLeave_Code));
                    //responseBody = responseBody.Replace(string.Format("\\\"{0}\\\"", LeaveType_Code.PrivilegeLeave_ShortCode), string.Format("\\\"{0}\\\"", LeaveType_Code.PrivilegeLeave_Code));
                    //responseBody = responseBody.Replace(string.Format("\\\"{0}\\\"", LeaveType_Code.CasualLeave_ShortCode), string.Format("\\\"{0}\\\"", LeaveType_Code.CasualLeave_Code));

                }
            }

            return responseBody;
        }

        #endregion
    }
    public static class LeaveType_Code
    {
        public const string SickLeave_Code = "SL_IT2";
        public const string PrivilegeLeave_Code = "PL_IT2";
        public const string CasualLeave_Code = "CL_IT2";

        public const string SickLeave_ShortCode = "SL";
        public const string PrivilegeLeave_ShortCode = "PL";
        public const string CasualLeave_ShortCode = "CL";

        public const string SickLeave_FullCode = "SickLeaveAccrualIT2";
        public const string PrivilegeLeave_FullCode = "PrivilegeLeaveAccrualIT2";
        public const string CasualLeave_FullCode = "CasualLeaveAccrualIT2";
    }
}
