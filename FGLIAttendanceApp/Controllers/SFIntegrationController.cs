using Azure.Core;
using FGLIAttendanceApp.Helpers;
using FGLIAttendanceApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Controllers
{
    [Authorize]
    [Route("Integration")]
    [ApiController]
    public class SFIntegrationController : Controller
    {
        private readonly IntegrationHelper _integrationHelper;
        private readonly SFInterfaceHelper _sfInterfaceHelper;

        public SFIntegrationController(IntegrationHelper integrationHelper, SFInterfaceHelper sfInterfaceHelper)
        {
            _integrationHelper = integrationHelper;
            _sfInterfaceHelper = sfInterfaceHelper;
        }

        //[HttpPost]
        //[Route("SyncUsers")]
        //public string SyncUsers([FromBody]EmployeesCollection employeesCollection)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
        //        return _integrationHelper.SyncUsers(employeesCollection);
        //    }
        //    catch (Exception ex)
        //    {
        //        _integrationHelper.CreateErrorLogs(ex.Message, ex.StackTrace);
        //        throw ex;
        //    }
        //}

        [AllowAnonymous]
        [HttpPost]
        [Route("SyncUserSftp")]
        public string UpdateUsers(string[] employeesCollection)
        {
            try
            {
                
                return _integrationHelper.UpdateUserDeatils(employeesCollection);
            }
            catch (Exception ex)
            {
                
                throw ex;
            }
        }





        [AllowAnonymous]
        [HttpPost]
        [Route("SyncUserProfile")]
        public string UpdateUserProfile(string[] employeesCollection)
        {
            try
            {
              
                return _integrationHelper.UpdateUserProfile(employeesCollection);
            }
            catch (Exception ex)
            {
                
                throw ex;
            }
        }

        [HttpPost]
        [Route("SyncUsersManager")]
        public string SyncUsersManager()
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                return _integrationHelper.SyncUsersManager();
            }
            catch (Exception ex)
            {
              
                throw ex;
            }
        }

        [HttpGet]
        [Route("SyncLocations")]
        public string SyncLocations()
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                return _sfInterfaceHelper.SyncLocations();
            }
            catch (Exception ex)
            {
               
                throw ex;
            }
        }

        [HttpPost]
        [Route("SyncPhoto")]
        public async Task<IActionResult> SyncPhoto([FromBody]EmployeesCollection employeesCollection)
        {
            SyncPhotoResponse response = new SyncPhotoResponse();

            try
            {
                response = await _integrationHelper.SyncPhoto(employeesCollection);

                if (response.Error == null)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
               

                response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.SyncPhotoError);

                return StatusCode(500, response);
            }
            finally
            {
                response = null;
            }
        }

        /// <summary>
        /// This api method will be triggered by EY team through scheduler to update the photos on demand
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Route("SyncLatestPhoto")]
        public IActionResult SyncLatestPhoto()
        {
            APIResponse response = new APIResponse();

            try
            {
                response = _sfInterfaceHelper.SyncLatestPhoto();

                if (response.Error == null)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
               

                response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.SyncPhotoError);

                return StatusCode(500, response);
            }
            finally
            {
                response = null;
            }
        }

        [HttpGet]
        [Route("RetryUpsertAttendance")]
        public async Task<IActionResult> RetryUpsertAttendance()
        {
            try
            {
                await _integrationHelper.RetryUpsertAttendance();
                return Ok();
            }
            catch (Exception ex)
            {
                

                return StatusCode(500, ex.Message);
            }
            finally
            {
            }
        }


        [HttpGet]
        [Route("ClearErrorLog")]
        public string ClearErrorLog()
        {
            try
            {
                return _integrationHelper.ClearErrorLog();
            }
            catch (Exception ex)
            {
               
                throw ex;
            }
        }
        
        [HttpGet]
        [Route("UpsertAttendanceBackup")]
        public string UpsertAttendanceBackup()
        {
            try
            {
                return _integrationHelper.UpsertAttendanceBackup();
            }
            catch (Exception ex)
            {
                
                throw ex;
            }
        }

        //[AllowAnonymous]
        [HttpGet]
        [Route("GetUserPhoto/{userId}")]
        public IActionResult GetUserLastPhoto(string userId)
        {
            try
            {
                string imageUrl = _sfInterfaceHelper.GetUserLastPhoto(userId);

                if (!string.IsNullOrEmpty(imageUrl))
                    return Ok(imageUrl);
                else
                    return BadRequest();
            }
            catch (Exception ex)
            {
              
                return StatusCode(500);
            }
        }

        [HttpGet]
        [Route("RetryApproveAttendance")]
        public async Task<IActionResult> ApprovePendingAtn()
        {
            try
            {
                await _integrationHelper.RetryUpsertAttendanceTempPendingStatus();
                return Ok();
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
            finally
            {
            }
        }

        #region Intranet Portal Endpoints
        [HttpPost]
        [Route("MarkCheckIn")]
        public async Task<IActionResult> UpsertAttendance([FromBody]UpsertAttendance upsertAttendance)
        {
            MarkCheckInResponse response = new MarkCheckInResponse();

            try
            {
                response = await _integrationHelper.CreateUpsertAttendance(upsertAttendance, false,"");

                if (response.Error == null)
                    return Ok(response);
                else
                {
                    _integrationHelper.CreateErrorLogs(response.Error.Code, response.Error.Message, JsonConvert.SerializeObject(upsertAttendance));
                    _integrationHelper.CreateNotificationLogs(Helpers.Constants.DB, response.Error.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _integrationHelper.CreateErrorLogs(response.Error.Code, response.Error.Message, JsonConvert.SerializeObject(upsertAttendance));
                _integrationHelper.CreateNotificationLogs(Helpers.Constants.DB, response.Error.Message);

                response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UnHandledException);

                return StatusCode(500, response);
            }
            finally
            {
                response = null;
            }
        }

        [HttpPost]
        [Route("MarkCheckOut")]
        public async Task<IActionResult> MarkCheckOut([FromBody]MarkCheckoutModel markCheckoutModel)
        {
            MarkCheckOutResponse response = new MarkCheckOutResponse();

            try
            {
                
                response = await _integrationHelper.MarkCheckOut(markCheckoutModel, false);

                if (response.Error == null)
                    return Ok(response);
                else
                    return BadRequest(response);
            }
            catch (Exception ex)
            {
                _integrationHelper.CreateErrorLogs(response.Error.Code, response.Error.Message, JsonConvert.SerializeObject(markCheckoutModel));
                _integrationHelper.CreateNotificationLogs(Helpers.Constants.DB, response.Error.Message);

                response.Error = _integrationHelper.getCustomErrorObject(ErrorMessageKeys.CheckOutError);
                return StatusCode(500, response);
            }
            finally
            {
                response = null;
            }
        }

        [HttpGet]
        [Route("CheckInStatus/{userId}")]
        public async Task<IActionResult> CheckInStatus(string userId)
        {
            try
            {
                MarkCheckInResponse result = new MarkCheckInResponse();
                result = await _integrationHelper.validateToProceedCheckInForTodayWithOnlyAttnHistory(userId, _integrationHelper.getDateTimeIST().Date);

                if (result.Error == null)
                    return Ok(false);
                else
                    return Ok(true);

            }
            catch (Exception ex)
            {
                return Ok(false);
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetAttendanceHistory/{userId}")]
        public async Task<IEnumerable<TempFgliUpsertAttendance>> GetAttendanceHistory(int userId)
        {
            try
            {
                return await _integrationHelper.GetAttendanceHistoryForCurrentDayFromSFForIntranet(userId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetBirthdayDate")]
        public List<FgliUserBirthday> GetBirthdayDate()
        {
            try
            {
                return _integrationHelper.GetBirthdayDate();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        [Route("GetWorkAnniversaryDate")]
        public List<FgliUserWorkAnniversary> GetWorkAnniversaryDate()
        {
            try
            {
                return _integrationHelper.GetWorkAnniversaryDate();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion


        [AllowAnonymous]
        [HttpGet]
        [Route("UpdateExpiryStatus")]
        public string UpdateExpiryStatus()
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (_integrationHelper.updateTempAttedanceReqExpireStatus())
                    return "Success";
                else
                    return "failure";
            }
            catch (Exception ex)
            {
               
                throw ex;
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("SyncLocationsSftp")]
        public string SyncLocationsSftp(string[] employeesCollection)
        {
            try
            {
              
                return _integrationHelper.UpdateLocationsDeatils(employeesCollection);
            }
            catch (Exception ex)
            {
               
                throw ex;
            }
        }

    }
}