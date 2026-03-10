using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FGLIAttendanceApp.Helpers;
using FGLIAttendanceApp.Helpers;
using FGLIAttendanceApp.Models;
using Newtonsoft.Json;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Primitives;
using System.ComponentModel;
using OfficeOpenXml;
using Azure.Core;


namespace FGLIAttendanceApp.Controllers
{
    [Authorize]
    [Route("api")]
    [ApiController]
    [ApiExceptionFilter]
    public class IntegrationController : ControllerBase
    {
        private readonly AppRemoteConfig _appRemoteConfig;
        private readonly IntegrationHelper _integrationHelper;
        private readonly SFInterfaceHelper _sfInterfaceHelper;

        FGDBContext context;

        public IntegrationController(FGDBContext db, IOptions<AppRemoteConfig> remoteConfigSettings, IntegrationHelper integrationHelper, SFInterfaceHelper sfInterfaceHelper)
        {
            context = db;
            _appRemoteConfig = remoteConfigSettings.Value;
            _integrationHelper = integrationHelper;
            _sfInterfaceHelper = sfInterfaceHelper;
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("GetRemoteConfig")]
        public IActionResult GetRemoteConfig()
        {
            try
            {
              
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                
                return Ok(_appRemoteConfig);
            }
            catch (Exception ex)
            {
                return StatusCode(500, _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UnHandledException));
            }
        }
        [AllowAnonymous]
        [HttpGet]
        [Route("UpdateWfhUsers")]
        public IActionResult UpdateWfhUsers()
        {
            try
            {
                return Ok(_integrationHelper.UpdateWfhUsers());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("TestCheckIn/{msg}")]
        public IActionResult TestCheckIn(string msg)
        {
            try
            {
                //_integrationHelper.CreateErrorLogs("TestCheck", msg);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UnHandledException));
            }
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GenerateOTP")]
        public IActionResult GenerateOTP([FromBody] GenarateOTP genarateOTP)
        {
            GenerateOTPResponse response = new GenerateOTPResponse();

            try
            {
                //if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                //if (!isAccessingValidData("", genarateOTP.mobile_number)) return Unauthorized();

                response = _integrationHelper.GenerateandSentOTP(genarateOTP);

                if (response.Error == null)
                    return Ok(response);
                else
                    return BadRequest(response);

            }
            catch (Exception ex)
            {
                _integrationHelper.CreateErrorLogs(ex.Message, ex.StackTrace, JsonConvert.SerializeObject(GenerateOTP));
                response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.GenerateOTPError);

                return StatusCode(500, response);
            }
            finally
            {
                response = null;
            }
        }
        [AllowAnonymous]
        [HttpGet]
        [Route("ManageNotificationLogs")]
        public IActionResult ManageNotificationLogs()
        {
            var response = new ManageNotificationLogs();
            response = _integrationHelper.ManageNotificationLogs();
            if (response.Error == null)
                return Ok(response);
            else
                return BadRequest(response);
        }

        [HttpPost]
        [Route("ValidateOTP")]
        public IActionResult ValidateOTP([FromBody] ValidateOTP validateOTP)
        {
            ValidateOTPResponse response = new ValidateOTPResponse();

            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData("", validateOTP.mobile_number)) return Unauthorized();

                response = _integrationHelper.ValidateOTP(validateOTP);

                if (response.Error == null)
                {
                    response.Photos = _integrationHelper.GetUploadedPhotoFaceIDsFromDB(response.UserInfo.UserId).ToList();
                    response.Locations = _integrationHelper.GetLocations().ToList();

                    //  response.LeaveBalance = _integrationHelper.LeaveBalance(response.UserInfo.UserId);
                    // response.Calendar = _integrationHelper.Calendar(response.UserInfo.UserId);

                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.ValidateOTPFailed);

                return StatusCode(500, response);
            }
        }

        //[HttpPost]
        //[Route("CreateUsers")]
        //public string CreateUsers([FromBody] EmployeesCollection employeesCollection)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
        //        return _integrationHelper.CreateUsers(employeesCollection);
        //    }
        //    catch (Exception ex)
        //    {
        //        _integrationHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        throw ex;
        //    }
        //}

        //[HttpPost]
        //[Route("UpdateUsers")]
        //public string UpdateUsers([FromBody] EmployeesCollection employeesCollection)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
        //        return _integrationHelper.UpdateUsers(employeesCollection);
        //    }
        //    catch (Exception ex)
        //    {
        //        _integrationHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        throw ex;
        //    }
        //}
        [AllowAnonymous]
        [HttpGet("GetEmployeeCalendar/{userId}")]
        public async Task<IActionResult> GetEmployeeCalendar(string userId)
        {
            EmployeeCalendar resp = new EmployeeCalendar();
            try
            {
                resp = await _integrationHelper.GetEmployeeCalendar(userId);

                if (resp.Error == null)
                {
                    return Ok(resp);
                }
                else
                {
                    return BadRequest(resp);
                }

            }
            catch (Exception ex)
            {
                resp.Error = _integrationHelper.getCustomErrorObject(ex.Message);
                return StatusCode(500, resp);

            }

        }
        [HttpGet]
        [Route("LogoutApp")]
        public IActionResult LogoutApp()
        {
            LogOutAppResponse response = new LogOutAppResponse();

            try
            {
                string userId = getUserIdFromHeader();

                response = _integrationHelper.LogOutApp(userId);

                if (response.Error == null)
                {
                    return Ok(response);
                }
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UnHandledException);

                return StatusCode(500, response);
            }
        }
        [AllowAnonymous]
        [HttpGet("GetActiveAndInActiveUsers")]
        public IActionResult GetActiveAndInActiveUsers()
        {
            try
            {
                List<ActiveUsersDto> ActiveUsersDtos = new List<ActiveUsersDto>();
                List<ActiveUsersDto> InActiveUsersDtos = new List<ActiveUsersDto>();
                var Fgliusers = context.FgliUsers.ToList();

                if (Fgliusers != null && Fgliusers.Count > 0)
                {
                    var ActiveEmployees = Fgliusers.Where(x => x.UserStatus.ToLower() == "active").ToList();
                    var InActiveEmployees = Fgliusers.Where(x => x.UserStatus.ToLower() == "inactive").ToList();
                    if (ActiveEmployees != null && ActiveEmployees.Count > 0)
                    {
                        foreach (var activeUser in ActiveEmployees)
                        {
                            ActiveUsersDto user = new ActiveUsersDto();
                            user.UserId = activeUser.UserId;
                            user.UserName = activeUser.UserName;
                            user.MobileNumber = activeUser.MobileNumber;
                            user.BusinessEmail = activeUser.BusinessEmail;
                            user.UserStatus = activeUser.UserStatus;
                            user.EmploymentStartDate = activeUser.EmploymentStartDate;
                            user.EmploymentEndDate = activeUser.EmploymentEndDate;
                            user.AssignedWorkModel = activeUser.AssignedWorkModel;
                            user.Location = activeUser.Location;
                            user.DeviceType = activeUser.DeviceType;
                            user.FgliCategory = activeUser.FgliCategory;
                            user.ManagerUserId = activeUser.ManagerUserId;
                            user.EmpDesignation = activeUser.EmpDesignation;
                            user.Address = activeUser.Address;
                            ActiveUsersDtos.Add(user);
                        }
                    }

                    if (InActiveEmployees != null && InActiveEmployees.Count > 0)
                    {
                        foreach (var inActiveUser in InActiveEmployees)
                        {
                            ActiveUsersDto user = new ActiveUsersDto();
                            user.UserId = inActiveUser.UserId;
                            user.UserName = inActiveUser.UserName;
                            user.MobileNumber = inActiveUser.MobileNumber;
                            user.BusinessEmail = inActiveUser.BusinessEmail;
                            user.UserStatus = inActiveUser.UserStatus;
                            user.EmploymentStartDate = inActiveUser.EmploymentStartDate;
                            user.EmploymentEndDate = inActiveUser.EmploymentEndDate;
                            user.AssignedWorkModel = inActiveUser.AssignedWorkModel;
                            user.Location = inActiveUser.Location;
                            user.DeviceType = inActiveUser.DeviceType;
                            user.FgliCategory = inActiveUser.FgliCategory;
                            user.ManagerUserId = inActiveUser.ManagerUserId;
                            user.EmpDesignation = inActiveUser.EmpDesignation;
                            user.Address = inActiveUser.Address;
                            InActiveUsersDtos.Add(user);
                        }

                    }


                    ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                    using (var package = new ExcelPackage())
                    {
                        var worksheet1 = package.Workbook.Worksheets.Add("Active Users");

                        worksheet1.Cells.LoadFromCollection(ActiveUsersDtos, true);
                        var rowHeight1 = worksheet1.Dimension.End.Row;
                        int ColumnCount1 = worksheet1.Dimension.End.Column;
                        for (int h1 = 1; h1 <= ColumnCount1; h1++)
                        {
                            worksheet1.Cells[1, h1].Style.Font.Bold = true;
                        }

                        for (int i = 2; i <= rowHeight1; i++)
                        {
                            worksheet1.Cells[i, 6].Style.Numberformat.Format = "yyyy-MM-dd";
                            worksheet1.Cells[i, 7].Style.Numberformat.Format = "yyyy-MM-dd";
                        }
                        worksheet1.Cells[$"A1:N{rowHeight1.ToString()}"].AutoFitColumns();
                        package.Save();

                        var worksheet2 = package.Workbook.Worksheets.Add("InActive Users");

                        worksheet2.Cells.LoadFromCollection(InActiveUsersDtos, true);
                        var rowHeight2 = worksheet2.Dimension.End.Row;
                        var ColumnCount2 = worksheet1.Dimension.End.Column;
                        for (int h2 = 1; h2 <= ColumnCount2; h2++)
                        {
                            worksheet2.Cells[1, h2].Style.Font.Bold = true;
                        }
                        worksheet2.Cells[$"A1:N{rowHeight2.ToString()}"].AutoFitColumns();
                        for (int i = 2; i <= rowHeight2; i++)
                        {
                            worksheet2.Cells[i, 6].Style.Numberformat.Format = "yyyy-MM-dd";
                            worksheet2.Cells[i, 7].Style.Numberformat.Format = "yyyy-MM-dd";
                        }
                        package.Save();

                        var content = package.GetAsByteArray();
                        var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";    //"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        var formattedDate = DateTime.Now.ToString("yyyy-MM-dd");
                        var fileName = $"ActiveInActiveReport_{formattedDate}.xls";

                        return File(content, contentType, fileName);
                    }

                }
                else
                {
                    return BadRequest("File not found!");
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [AllowAnonymous]
        [HttpGet("ArchiveFgliUsers")]
        public async Task<IActionResult> ArchiveFgliUsers()
        {

            LeaveBalanceResponse response = new LeaveBalanceResponse();
            try
            {
                List<FgliUsersArchival> FgliUsersArchivals = new List<FgliUsersArchival>();

                var Fgliusers = context.FgliUsers.Where(x => x.EmploymentEndDate != null).ToList();
                var lastYear = DateTime.Now.AddYears(-1);
                if (Fgliusers != null && Fgliusers.Count > 0)
                {
                    var ResignedEmployees = Fgliusers.FindAll(x => x.EmploymentEndDate <=lastYear);

                    if (ResignedEmployees != null && ResignedEmployees.Count > 0)
                    {
                        foreach (var User in ResignedEmployees)
                        {
                            FgliUsersArchival fgliUsersArchival = new FgliUsersArchival();
                            fgliUsersArchival.UserId = User.UserId;
                            fgliUsersArchival.UserName = User.UserName;
                            fgliUsersArchival.MobileNumber = User.MobileNumber;
                            fgliUsersArchival.BusinessEmail = User.BusinessEmail;
                            fgliUsersArchival.Dob = User.Dob;
                            fgliUsersArchival.Wfh = User.Wfh;
                            fgliUsersArchival.Roaming = User.Roaming;
                            fgliUsersArchival.Location = User.Location;
                            fgliUsersArchival.UserStatus = User.UserStatus;
                            fgliUsersArchival.AccessCode = User.AccessCode;
                            fgliUsersArchival.IsFirstTime = User.IsFirstTime;
                            fgliUsersArchival.PersonId = User.PersonId;
                            fgliUsersArchival.EmploymentStartDate = User.EmploymentStartDate;
                            fgliUsersArchival.EmploymentEndDate = User.EmploymentEndDate;
                            fgliUsersArchival.RecordCreatedDate = User.RecordCreatedDate;
                            fgliUsersArchival.RecordLastModifiedDate = User.RecordLastModifiedDate;
                            fgliUsersArchival.FirstPhotoLocLat = User.FirstPhotoLocLat;
                            fgliUsersArchival.FirstPhotoLocLong = User.FirstPhotoLocLong;
                            fgliUsersArchival.PhotoIdForSfImage = User.PhotoIdForSfImage;
                            fgliUsersArchival.CognitiveErrorForSfImage = User.CognitiveErrorForSfImage;
                            fgliUsersArchival.ApiKey = User.ApiKey;
                            fgliUsersArchival.AttendanceCheckinStage = User.AttendanceCheckinStage;
                            fgliUsersArchival.DeviceId = User.DeviceId;
                            fgliUsersArchival.GenerateOtpAttempts = User.GenerateOtpAttempts;
                            fgliUsersArchival.LastOtpGeneratedAt = User.LastOtpGeneratedAt;
                            fgliUsersArchival.OtpExpiryDate = User.OtpExpiryDate;
                            fgliUsersArchival.LoginAttempts = User.LoginAttempts;
                            fgliUsersArchival.LastLoginAt = User.LastLoginAt;
                            fgliUsersArchival.FgliCategory = User.FgliCategory;
                            fgliUsersArchival.FunctionCode = User.FunctionCode;
                            fgliUsersArchival.ManagerUserId = User.ManagerUserId;
                            fgliUsersArchival.DepartmentCode = User.DepartmentCode;
                            fgliUsersArchival.SubDepartmentCode = User.SubDepartmentCode;
                            fgliUsersArchival.Address = User.Address;
                            fgliUsersArchival.EmerContName = User.EmerContName;
                            fgliUsersArchival.EmerContRel = User.EmerContRel;
                            fgliUsersArchival.EmerContNum = User.EmerContNum;
                            fgliUsersArchival.Bloodgrp = User.Bloodgrp;
                            fgliUsersArchival.EmpDesignation = User.EmpDesignation;
                            FgliUsersArchivals.Add(fgliUsersArchival);
                        }

                        context.FgliUsersArchivals.AddRange(FgliUsersArchivals);
                        context.SaveChanges();

                        context.FgliUsers.RemoveRange(ResignedEmployees);
                        context.SaveChanges();

                        return Ok();
                    }
                    else
                    {
                        return BadRequest("File not found!");
                    }
                }
                else
                {
                    return BadRequest("File not found!");
                }


            }
            catch (Exception ex)
            {
                // response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.LeaveApplyFailed);
                return StatusCode(500, response);
            }
        }

        [HttpGet("GetUser/{mobileNumber}")]
        public TempFgliUsers GetUser(int mobileNumber)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                return _integrationHelper.GetUser(mobileNumber);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost("GetEmployee")]
        public IActionResult GetEmployeeDetails(GetEmployeeRequest getEmployee)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData(string.Empty, getEmployee.mobile_number)) return Unauthorized();

                return Ok(_integrationHelper.GetEmployeeDetails(getEmployee));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpPost]
        [AllowAnonymous]
        [Route("UpsertAttendance")]
        public async Task<IActionResult> UpsertAttendance([FromBody] MarkcheckInRequest markcheckInRequest)
        {
            MarkCheckInResponse response = new MarkCheckInResponse();

            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData(markcheckInRequest.ExternalTimeData.userId)) return Unauthorized();

               // _integrationHelper.CreateErrorLogs("UpsertAttendance-Initiated", JsonConvert.SerializeObject(markcheckInRequest), markcheckInRequest.LogTraceId);

                var userEntity = context.FgliUsers.Where(o => o.UserId == markcheckInRequest.ExternalTimeData.userId).FirstOrDefault();
                //Need to remove below line when publish to live
                //userEntity.AttendanceCheckinStage = AttendnaceCheckInStage.FaceVerified;

                if (userEntity.AttendanceCheckinStage == AttendnaceCheckInStage.FaceVerified)
                {
                    UpsertAttendance attendance = new UpsertAttendance();
                    attendance.ExternalTimeData = markcheckInRequest.ExternalTimeData;
                    DateTime dtNow = _integrationHelper.getDateTimeIST();
                    attendance.ExternalTimeData.startTime = dtNow;
                    //response = await _integrationHelper.HandleUpsertAttendance(markcheckInRequest, userEntity);
                    if (userEntity.FgliCategory.ToLower() == Helpers.Constants.nonfls || userEntity.Roaming.ToLower()=="yes")
                    {
                        response = await _integrationHelper.HandleUpsertAttendance(markcheckInRequest, userEntity, userEntity.Location);

                    }
                    else
                    {
                        var userLocationResult = await _integrationHelper.EligibleForMarkingAttendanceBasedOnType(markcheckInRequest, userEntity);
                        userLocationResult.Error = null;
                        userLocationResult.IsLocated = true;
                        if (userLocationResult.IsLocated && userLocationResult.Error == null)
                        {
                            response = await _integrationHelper.HandleUpsertAttendance(markcheckInRequest, userEntity, userLocationResult.LocationCode);
                        }
                        else
                        {
                            if (userLocationResult.Error != null)
                            {
                                response.Error = new ErrorObject();
                                response.Error.StatusCode = 400;
                                response.Error.Code = "Location not found";
                                response.Error.Message = userLocationResult.Error;
                                _integrationHelper.CreateNotificationLogs(Helpers.Constants.DB, response.Error.Message);
                                return BadRequest(response);

                            }
                            else
                            {
                                response.Error = new ErrorObject();
                                response.Error.StatusCode = 400;
                                response.Error.Code = "Invalid Geofence Area";
                                response.Error.Message = "Please check in once inside the office or one of the other branch offices.";
                                _integrationHelper.CreateNotificationLogs(Helpers.Constants.DB, response.Error.Message);
                                return BadRequest(response);
                            }

                        }
                    }
                }
                else
                    response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UnAuthorizedAttendance);

                if (response.Error == null)
                {
                    return Ok(response);
                }
                else
                {
                    _integrationHelper.CreateErrorLogs(response.Error.Code, response.Error.Message, JsonConvert.SerializeObject(markcheckInRequest));

                    if(response.Error.Code=="System Busy")
                    {
                      //  string body = _integrationHelper.getSystemBusyEmailBody();
                       // _integrationHelper.SendSystemBusyEmail(body);
                        response.Error.Code="Check-In";
                        response.Error.Message="Your attendance has been marked. It will take some time to reflect in the attendance history";
                    }
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _integrationHelper.CreateErrorLogs( ex.Message, ex.StackTrace, JsonConvert.SerializeObject(markcheckInRequest));

                if (string.IsNullOrWhiteSpace(markcheckInRequest.ExternalTimeData.cust_Latitude))
                    response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UpsertAttendanceBotError);
                else
                    response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UpsertAttendanceMobileError);

                return StatusCode(500, response);
            }
            finally
            {
                response = null;
            }
        }

        [HttpPost]
        [Route("MarkCheckOut")]
        public async Task<IActionResult> MarkCheckOut([FromBody] MarkCheckoutModel markCheckoutModel)
        {
            MarkCheckOutResponse response = new MarkCheckOutResponse();

            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData(markCheckoutModel.userId)) return Unauthorized();

                response = await _integrationHelper.MarkCheckOut(markCheckoutModel, true);
                return Ok(response);
            }
            catch (Exception ex)
            {

                response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.CheckOutError);
                return StatusCode(500, response);
            }
            finally
            {
                response = null;
            }
        }

        /// <summary>
        /// Method to get the attendance history for mobile
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("GetAttendanceHistory/{userId}/{count}")]
        public async Task<IActionResult> GetAttendanceHistory(int userId, int count)
        {
            try
            {

               if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData(Convert.ToString(userId))) return Unauthorized();

                IEnumerable<TempFgliUpsertAttendance> history = await _integrationHelper.GetAttendanceHistoryFromSFForMobile(userId);

                return Ok(history);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [AllowAnonymous]
        [HttpGet("GetAttendanceHistoryNew/{userId}")]
        public  async  Task<dynamic> GetAttendanceHistoryNew(int userId)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                

                return  await _integrationHelper.GetAttendanceHistoryFromSFForMobileNew(userId);

                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpPost]
        [Route("MarkInInActiveUsers")]
        public string MarkInInActiveUsers()
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                return _sfInterfaceHelper.MarkInInActiveUsers();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        [Route("DetectFirstTimeUser")]
        public string DetectFirstTimeUser([FromBody] DetectFirstTimeUser detectFirstTimeUser)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                return _integrationHelper.DetectFirstTimeUser(detectFirstTimeUser);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetLocations")]
        public IEnumerable<FgliLocation> GetLocations()
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                return _integrationHelper.GetLocations();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetUploadedPhotos/{userId}")]
        public IActionResult GetUploadedPhotos(string userId)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                return Ok(_integrationHelper.GetUploadedPhotosFromDB(userId));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        [Route("GetUploadedPhotoByFaceId")]
        public IActionResult GetUploadedPhotoByFaceId([FromBody] GetPersonImageRequest request)
        {
            try
            {
                ///_integrationHelper.CreateErrorLogs("GetUploadedPhotoByFaceId-started", request.PersistentFaceId);
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData(request.UserId)) return Unauthorized();

                //_integrationHelper.CreateErrorLogs("GetUploadedPhotoByFaceId-passvalidation", request.PersistentFaceId);
                FgliUserPhoto fgPhoto = _integrationHelper.GetUploadedPhotoFromDBByFaceId(request.UserId, request.PersistentFaceId);
                // _integrationHelper.CreateErrorLogs("GetUploadedPhotoByFaceId-gotresult", request.PersistentFaceId);
                return Ok(fgPhoto.ImageUrl);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("UpdateExpiryStatus/{userId}")]
        public string UpdateExpiryStatus(String userId)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (_integrationHelper.CheckExpireStatus(userId))
                    return "Success";
                else
                    return "failure";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




        #region Approval Flow Implementation
       
        [HttpGet("GetTempAttendanceByIdForApprover/{id}/{approverId}")]
        public IActionResult GetTempAttendanceByIdForApprover(int id, string approverId)
        {
            FgliUpsertAttendanceTemp fgliUpsertAttendanceTemp = null;
            FgliUser submitterEntity = null;
            TempAttendanceForApprovalResponse result = null;

            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData(approverId)) return Unauthorized();

                fgliUpsertAttendanceTemp = _integrationHelper.GetTempAttendanceById(id);

                if (fgliUpsertAttendanceTemp != null)
                {
                    submitterEntity = _integrationHelper.GetUserByUserId(fgliUpsertAttendanceTemp.UserId);

                    if (submitterEntity != null)
                    {
                        result = new TempAttendanceForApprovalResponse()
                        {
                            attendanceTemp = fgliUpsertAttendanceTemp,
                            user = submitterEntity
                        };
                    }
                }
                else
                {
                    result = new TempAttendanceForApprovalResponse()
                    {
                        Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.ApprovalActionAlreadyTaken)
                    };
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost("GetAttendanceHistoryByFTFilter")]
        public dynamic GetAttendanceHistoryById(GetAtnHistoryRequest atnHistoryRequest)
        {
            List<FgliUpsertAttendanceTemp> fgliUpsertAttendanceTemp = null;
            List<FgliUpsertAttendance> fgliUpsertAttendance = null;
            dynamic result = null;
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData(atnHistoryRequest.UserId)) return Unauthorized();

                fgliUpsertAttendanceTemp = _integrationHelper.GetTempAttendanceHistoryByUserIdandFTWithPRStatus(atnHistoryRequest);

                result = new
                {
                    attendancePR = fgliUpsertAttendanceTemp,
                    attendanceAR = fgliUpsertAttendance
                };

                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        [Route("ApproveOrRejectAttendance")]
        public async Task<IActionResult> ApproveAttendance([FromBody] ApproveCheckInRequest approveCheckInRequest)
        {
            MarkCheckInResponse response = null;
            FgliUser approverEntity = null;
            try
            {
                response = new MarkCheckInResponse();

                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData(approveCheckInRequest.userId)) return Unauthorized();

                _integrationHelper.CreateErrorLogs("ApproveAttendance-Initiated", JsonConvert.SerializeObject(approveCheckInRequest), approveCheckInRequest.userId + "-" + approveCheckInRequest.tempId.ToString());

                var tempAttendanceEntity = context.FgliUpsertAttendanceTemps.Where(o => o.Id == approveCheckInRequest.tempId && !string.IsNullOrWhiteSpace(o.Status) && o.Status.ToLower() == "pending").FirstOrDefault();
                string requesterId = tempAttendanceEntity.UserId;

                approverEntity = context.FgliUsers.Where(o => o.UserId == approveCheckInRequest.userId).FirstOrDefault();

                if (approverEntity != null && tempAttendanceEntity != null)
                {
                    //Right now only handled Approve & Reject case
                    if (!string.IsNullOrWhiteSpace(approveCheckInRequest.status) && approveCheckInRequest.status.ToLower().Equals("approved"))
                    {
                        UpsertAttendance upsertAttendance = _integrationHelper.getExternalTimeObjectFromAttendanceTemp(tempAttendanceEntity);
                        response = await _integrationHelper.CreateUpsertAttendance(upsertAttendance, true, tempAttendanceEntity.LocationCode, tempAttendanceEntity, approverEntity);
                    }
                    else
                    {
                        //case when Rejected
                        if (!string.IsNullOrWhiteSpace(approveCheckInRequest.status) && approveCheckInRequest.status.ToLower().Equals("rejected"))
                        {
                            bool flag = _integrationHelper.updateTempAttedanceRejectStatus(tempAttendanceEntity, approveCheckInRequest, approverEntity);
                            if (!flag)
                                response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.InvalidData);
                        }
                    }

                }
                else
                    response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UnHandledException);

                if (response.Error == null)
                {
                    var userEntity = context.FgliUsers.Where(o => o.UserId == requesterId).FirstOrDefault();

                    if (approveCheckInRequest.status.ToLower().Equals("approved"))
                        _integrationHelper.sendApproveOrRejectEmail(true, userEntity, approverEntity);
                    else if (approveCheckInRequest.status.ToLower().Equals("rejected"))
                    {
                        _integrationHelper.sendApproveOrRejectEmail(false, userEntity, approverEntity, approveCheckInRequest.reasons);
                    }

                    _integrationHelper.CreateErrorLogs("ApproveAttendance-Completed", approveCheckInRequest.userId, approveCheckInRequest.tempId.ToString());
                    return Ok(response);
                }
                else
                {
                    _integrationHelper.CreateErrorLogs(response.Error.Code, response.Error.Message, JsonConvert.SerializeObject(approveCheckInRequest));
                    _integrationHelper.CreateNotificationLogs(Helpers.Constants.DB, response.Error.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {

                response.Error = _integrationHelper.getCustomErrorObject("");

                return StatusCode(500, response);
            }
            finally
            {
                response = null;
            }
        }


        [HttpPost]
        [Route("ApproveOrRejectMobileAttendance")]
        public async Task<IActionResult> ApproveMobileAttendance([FromBody] ApproveCheckInRequest approveCheckInRequest)
        {
            MarkCheckInResponse response = null;
            FgliUser approverEntity = null;
            try
            {
                response = new MarkCheckInResponse();

                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData(approveCheckInRequest.userId)) return Unauthorized();

                _integrationHelper.CreateErrorLogs("ApproveAttendance-Initiated", JsonConvert.SerializeObject(approveCheckInRequest), approveCheckInRequest.userId + "-" + approveCheckInRequest.tempId.ToString());

                var tempAttendanceEntity = context.FgliUpsertAttendanceTemps.Where(o => o.Id == approveCheckInRequest.tempId && !string.IsNullOrWhiteSpace(o.Status) && o.Status.ToLower() == "pending").FirstOrDefault();
                string requesterId = tempAttendanceEntity.UserId;

                approverEntity = context.FgliUsers.Where(o => o.UserId == approveCheckInRequest.userId).FirstOrDefault();

                if (approverEntity != null && tempAttendanceEntity != null)
                {
                    //Right now only handled Approve & Reject case
                    if (!string.IsNullOrWhiteSpace(approveCheckInRequest.status) && approveCheckInRequest.status.ToLower().Equals("approved"))
                    {
                        UpsertAttendance upsertAttendance = _integrationHelper.getExternalTimeObjectFromAttendanceTemp(tempAttendanceEntity);
                        response = await _integrationHelper.CreateUpsertAttendance(upsertAttendance, true, tempAttendanceEntity.LocationCode, tempAttendanceEntity, approverEntity);
                    }
                    else
                    {
                        //case when Rejected
                        if (!string.IsNullOrWhiteSpace(approveCheckInRequest.status) && approveCheckInRequest.status.ToLower().Equals("rejected"))
                        {
                            bool flag = _integrationHelper.updateTempAttedanceRejectStatus(tempAttendanceEntity, approveCheckInRequest, approverEntity);
                            if (!flag)
                                response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.InvalidData);
                        }
                    }

                }
                else
                    response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UnHandledException);

                if (response.Error == null)
                {
                    var userEntity = context.FgliUsers.Where(o => o.UserId == requesterId).FirstOrDefault();

                    if (approveCheckInRequest.status.ToLower().Equals("approved"))
                        _integrationHelper.sendMobieApproveOrRejectEmail(true, userEntity, approverEntity);
                    else if (approveCheckInRequest.status.ToLower().Equals("rejected"))
                    {
                        _integrationHelper.sendMobieApproveOrRejectEmail(false, userEntity, approverEntity, approveCheckInRequest.reasons);
                    }

                    _integrationHelper.CreateErrorLogs("ApproveAttendance-Completed", approveCheckInRequest.userId, approveCheckInRequest.tempId.ToString());
                    return Ok(response);
                }
                else
                {
                    _integrationHelper.CreateErrorLogs(response.Error.Code, response.Error.Message, JsonConvert.SerializeObject(approveCheckInRequest));
                    _integrationHelper.CreateNotificationLogs(Helpers.Constants.DB, response.Error.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {

                response.Error = _integrationHelper.getCustomErrorObject("");

                return StatusCode(500, response);
            }
            finally
            {
                response = null;
            }
        }

        [AllowAnonymous]
        [HttpGet("GetApprovalListById/{id}")]
        public dynamic GetApprovalListById(int id)
        {
            dynamic attendancePending = null;
            dynamic attendanceRejected = null;
            dynamic attendanceApproved = null;


            FgliUser fgliUsers = null;

            dynamic result = null;
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);

                fgliUsers = _integrationHelper.GetUserByUserId(id.ToString());

                if (fgliUsers != null)
                {
                    attendanceApproved = _integrationHelper.GetAttendanceByUserIdWithARStatus(id.ToString());
                    attendancePending = _integrationHelper.GetTempAttendanceByUserIdWithPendingStatus(id.ToString());
                    attendanceRejected = _integrationHelper.GetTempAttendanceByUserIdWithRejectStatus(id.ToString());
                }
                
                result = new
                {
                    attendanceApproved = attendanceApproved,
                    attendancePending = attendancePending,
                    attendanceRejected = attendanceRejected
                };

                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [AllowAnonymous]
        [HttpGet("GetUserProfile/{userId}")]
        public async Task<IActionResult> GetUserProfile(string userId)
        {
            // FgliLeaveBalance response = new FgliLeaveBalance();
            UserProfileResponse response = new UserProfileResponse();
            try
            {
                response = await _integrationHelper.GetUserProfile(userId);

                if (response.Error == null)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }


            }
            catch (Exception ex)
            {
                
                // response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.LeaveApplyFailed);
                return StatusCode(500, response);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("ApplyLeave")]
        public async Task<IActionResult> ApplyLeave([FromBody] LeaveRequest LeaveInRequest)
        {
            UpsertResp response = new UpsertResp();

            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                // if (!isAccessingValidData(LeaveRequest.ExternalTimeData.userId)) return Unauthorized();

                //_integrationHelper.CreateErrorLogs("Apply Leave-Initiated", "","");
                response = await _integrationHelper.ApplyLeave(LeaveInRequest);



                if (response.Error == null)
                {
                    return Ok(response);
                }
                else
                {
                   
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
              


                return StatusCode(500, response);
            }
            finally
            {
                response = null;
            }
        }
        [AllowAnonymous]



        [HttpGet("GetHolidayList/{userId}")]
        public async Task<HolidayResponse> HolidayList(string userId)
        {
            HolidayResponse resp = new HolidayResponse();
            try
            {
                var holidays = await _sfInterfaceHelper.Holidays(userId);
                var test = holidays.Contains("");
                string json = System.IO.File.ReadAllText("HolidayMaster.json");

                HolidayList jsonObj = Newtonsoft.Json.JsonConvert.DeserializeObject<HolidayList>(json);

                resp.holidayAssignmentObj = JsonConvert.DeserializeObject<HolidayAssignmentObj>(holidays.ToString());

                resp.holidayAssignmentObj.HolidayAssignment.HolidayAssignment.ForEach(x =>
                {
                    var holidayName = jsonObj.HolidayMaster.Where(c => c.HolidayCode == x.holiday || c.AlternateCode == x.holiday)?.Select(d => d.HolidayName)?.FirstOrDefault();
                    if (!string.IsNullOrEmpty(holidayName))
                        x.holidayName = holidayName;
                });
            }
            catch (Exception ex)
            {
                resp.Error = _integrationHelper.getCustomErrorObject(ex.Message);

            }
            return resp;
        }


        [AllowAnonymous]

        [HttpGet("GetLeaveBalanceList/{userId}")]
        public async Task<IActionResult> GetLeaveBalanceList(string userId)
        {
            // FgliLeaveBalance response = new FgliLeaveBalance();
            LeaveBalanceResponse response = new LeaveBalanceResponse();
            try
            {
                response = await _integrationHelper.LeaveBalance(userId);

                if (response.Error == null)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }


            }
            catch (Exception ex)
            {
        
                // response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.LeaveApplyFailed);
                return StatusCode(500, response);
            }
        }

        [AllowAnonymous]

        [HttpGet("GetRegularizationList/{userId}")]
        public async Task<IActionResult> GetRegularizationList(string userId)
        {
            // FgliLeaveBalance response = new FgliLeaveBalance();
            //LeaveBalanceResponse response = new LeaveBalanceResponse();
            RegListResponse response = new RegListResponse();
            try
            {
                response = await _integrationHelper.RegularizationList(userId);

                if (response != null)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }


            }
            catch (Exception ex)
            {
                
                // response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.LeaveApplyFailed);
                return StatusCode(500);
            }
        }


        [AllowAnonymous]

        [HttpPost("ApplyRegularization")]
        public async Task<IActionResult> ApplyRegularization(RegularizationReq req)
        {
            UpsertResp response = await _integrationHelper.ApplyRegularization(req);

            try
            {

                if (response.Error == null)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }


            }
            catch (Exception ex)
            {
                
                // response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.LeaveApplyFailed);
                return StatusCode(500, response);
            }
        }
        #endregion



        #region Anonymous Methods


        [AllowAnonymous]
        [HttpGet]
        [Route("GeoCheckInAlert/{userId}")]
        public IActionResult GeoCheckInAlert(string userId)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData(userId)) return Unauthorized(false);
                return Ok(_integrationHelper.GeoCheckInAlert(userId).Result);
            }
            catch (Exception ex)
            {
               
                return Ok(false);
                throw ex;
            }
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("GeoCheckOutAlert/{userId}")]
        public IActionResult GeoCheckOutAlert(string userId)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData(userId)) return Unauthorized(false);
                return Ok(_integrationHelper.GeoCheckOutAlert(userId));
            }
            catch (Exception ex)
            {
                return Ok(false);
                throw ex;
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("AppErrorLog")]
        public IActionResult AppErrorLog([FromBody] MobileErrorLog appLog)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);

                //GetEmployeeRequest req = new GetEmployeeRequest();
                //req = JsonConvert.DeserializeObject<GetEmployeeRequest>(JsonConvert.SerializeObject(appLog));
               
                _integrationHelper.CreateAppErrorLogs(appLog);

                return Ok();
            }
            catch (Exception ex)
            {
                
                return StatusCode(500, _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UnHandledException));
            }
        }

        #endregion

        #region Methods for SharePoint
        /// <summary>
        /// Method to get Attendance detailed history for SharePoint admin page
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("GetAttendanceHistoryFromSF")]
        public dynamic GetAttendanceHistoryFromSF()
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                return _sfInterfaceHelper.GetAttendanceHistoryFromSF();
            }
            catch (Exception ex)
            {
               
                throw ex;
            }
        }

        /// <summary>
        /// Method to get Attendance detailed history for SharePoint admin page
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("GetAttendanceDetailsFromSF")]
        public List<GetAttendanceDetail> GetAttendanceDetailsFromSF([FromBody] GetAttendanceDetailsFromSF getAttendanceDetailsFromSF)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                //return _integrationHelper.GetAttendanceDetailsFromSF(getAttendanceDetailsFromSF);
                return _integrationHelper.GetAttendanceDetailsFromAZForSP(getAttendanceDetailsFromSF);
            }
            catch (Exception ex)
            {
               
                throw ex;
            }
        }
        #endregion

        #region Methods for Chatbot

        [AllowAnonymous]
        [HttpPost]
        [Route("LogBotErrors")]
        public IActionResult LogBotErrors([FromBody] FgliBotErroLogs request)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                _integrationHelper.CreateBotErrorLogs(request);

                return Ok();
            }
            catch (Exception ex)
            {
               

                return StatusCode(500);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("LogSFAPIResponse")]
        public string LogSFAPIResponse([FromBody] LogSFAPIResponse logSFAPIResponse)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                return _integrationHelper.CreateSFAPILogs(logSFAPIResponse.status_code, logSFAPIResponse.method, logSFAPIResponse.request_uri);
            }
            catch (Exception ex)
            {
                
                throw ex;
            }
        }



        [AllowAnonymous]
        [HttpGet("/bot/GetEmployeeByEmail/{email}")]
        public IActionResult GetEmployeeByEmail(string email)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                return Ok(_integrationHelper.GetEmployeeByEmail(email));
            }
            catch (Exception ex)
            {
                
                return StatusCode(500, _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UnHandledException));
            }
        }



        [HttpPost("/bot/SFAPICalls")]
        public async Task<IActionResult> SFAPICalls([FromBody] SFAPIBotRequest request)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                return Ok(await _sfInterfaceHelper.SFAPICalls(request));
            }
            catch (Exception ex)
            {
                
                return StatusCode(500, _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UnHandledException));
            }
        }

        [AllowAnonymous]
        [HttpGet("/bot/GetFgliLeaveType")]
        public IActionResult GetFgliLeaveType()
        {
            try
            {
                return Ok(_integrationHelper.GetBotFgliLeaveType());
            }
            catch (Exception ex)
            {
               
                return StatusCode(500, _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UnHandledException));
            }
        }
        #endregion


        public bool isAccessingValidData(string userId = "", string mobileNumber = "")
        {
            bool isValid = false;

            try
            {
                string mobileNumberFromHeader = getMobileNumberFromHeader();
                string userIdFromHeader = getUserIdFromHeader();

                if (!string.IsNullOrWhiteSpace(userId) && userId == userIdFromHeader)
                    isValid = true;
                else if (!string.IsNullOrWhiteSpace(mobileNumber) && mobileNumber == mobileNumberFromHeader)
                    isValid = true;
            }
            catch (Exception)
            {
                throw;
            }

            return isValid;
        }
        public string getMobileNumberFromHeader()
        {
            StringValues value;
            string mobileNumberFromHeader = string.Empty;

            if (Request.Headers.ContainsKey("MobileNumber"))
            {
                if (Request.Headers.TryGetValue("MobileNumber", out value))
                    mobileNumberFromHeader = value.FirstOrDefault();
            }

            return mobileNumberFromHeader;
        }
        public string getUserIdFromHeader()
        {
            StringValues value;
            string userIdFromHeader = string.Empty;

            if (Request.Headers.ContainsKey("UserId"))
            {
                if (Request.Headers.TryGetValue("UserId", out value))
                    userIdFromHeader = value.FirstOrDefault();
            }

            return userIdFromHeader;
        }
    }
}