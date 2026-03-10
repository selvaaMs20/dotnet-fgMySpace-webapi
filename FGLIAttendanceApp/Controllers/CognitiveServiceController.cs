using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FGLIAttendanceApp.Helpers;
using FGLIAttendanceApp.Models;
using Microsoft.Extensions.Options;
using FGLIAttendanceApp.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.IO;
using ImageMagick;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Azure.Core;
using Azure;

namespace FGLIAttendanceApp.Controllers
{
    [Authorize]
    [Route("[controller]")]
    [ApiController]
    public class CognitiveServiceController : ControllerBase
    {
        private readonly CognitiveSettings _cognitiveSettings;
        private readonly ICognitiveHelper _cognitivieHelper;
        private readonly IntegrationHelper _integrationHelper;
        private readonly SFInterfaceHelper _sfIntegrationHelper;
        private readonly APIErrorHelper _aPIErrorHelper;

        public CognitiveServiceController(IOptions<CognitiveSettings> cognitiveSettings, ICognitiveHelper iCognitiveHelper, IntegrationHelper integrationHelper, SFInterfaceHelper sfIntegrationHelper,
            APIErrorHelper aPIErrorHelper)
        {
            _cognitivieHelper = iCognitiveHelper;
            _integrationHelper = integrationHelper;
            _sfIntegrationHelper = sfIntegrationHelper;
            _cognitiveSettings = cognitiveSettings.Value;
            _aPIErrorHelper = aPIErrorHelper;
        }


        [HttpPost]
        [Route("CreatePersonFace/{userId}")]
        public async Task<IActionResult> CreatePersonFace(string userId, [FromBody] PersonCreateRequest request)
        {
            FaceAddResponse faceAddResult = new FaceAddResponse();

            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData(userId)) return Unauthorized();

                byte[] image;
                image = Convert.FromBase64String(request.Url);

                faceAddResult = await _cognitivieHelper.CreatePersonFace(request, image);
                //faceAddResult.Error = null;
                //if (userId != "1108335")
                request.Url = resizeImage(image, request.Url);

                if (faceAddResult.Error == null)
                {
                    _integrationHelper.handleUpdatePersonIdToDB(userId, request.PersonId, request.Latitude, request.Longitude);
                    _integrationHelper.handleAddNewPhotoFaceToDB(userId, request.Url, faceAddResult.PersistedFaceId);
                    //_sfIntegrationHelper.SyncPhotoEC(userId,request.Url);

                    return Ok(faceAddResult);
                }
                else
                {
                    _integrationHelper.CreateErrorLogs(faceAddResult.Error.Code, faceAddResult.Error.Message, JsonConvert.SerializeObject(faceAddResult));
                    _integrationHelper.CreateNotificationLogs(Helpers.Constants.Cognitive, faceAddResult.Error.Message);
                }
                    return BadRequest(faceAddResult);
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace, JsonConvert.SerializeObject(request));

                faceAddResult.Error = _aPIErrorHelper.getCustomErrorObject(ErrorMessageKeys.CreatePersonFaceError);
                return StatusCode(500, faceAddResult);
            }
            finally
            {
                faceAddResult = null;
            }
        }

        [HttpPost]
        [Route("DetectVerifyFace")]
        public async Task<IActionResult> DetectVerifyFace([FromBody] FaceDetectRequest request)
        {
            VerifyFaceResponse verifyFaceResponse = new VerifyFaceResponse();

            try
            {
                string logId = Guid.NewGuid().ToString();
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                if (!isAccessingValidData(request.UserId)) return Unauthorized();

                _aPIErrorHelper.CreateErrorLogs("DetectVerifyFace-Initiated", request.UserId, logId);

                _integrationHelper.updateAttendanceCheckinStage(request.UserId, AttendnaceCheckInStage.FaceVerifyInitiated);
                verifyFaceResponse = await _cognitivieHelper.DetectVerifyFace(request);
                //verifyFaceResponse.Error = null;
                if (verifyFaceResponse.Error == null)
                {
                    _integrationHelper.updateAttendanceCheckinStage(request.UserId, AttendnaceCheckInStage.FaceVerified);
                    verifyFaceResponse.LogTraceId = logId;

                    _aPIErrorHelper.CreateErrorLogs("DetectVerifyFace-Completed", request.UserId, logId);
                    return Ok(verifyFaceResponse);
                }
                else
                {
                    _integrationHelper.CreateErrorLogs(verifyFaceResponse.Error.Code, verifyFaceResponse.Error.Message, JsonConvert.SerializeObject(request));
                    _integrationHelper.updateAttendanceCheckinStage(request.UserId, AttendnaceCheckInStage.FaceVerifyFailed);
                    return BadRequest(verifyFaceResponse);
                }
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace, JsonConvert.SerializeObject(request));

                verifyFaceResponse.Error = _aPIErrorHelper.getCustomErrorObject(ErrorMessageKeys.CreatePersonFaceError);
                return StatusCode(500, verifyFaceResponse);
            }
            finally
            {
                verifyFaceResponse = null;
            }
        }




        [HttpPost]
        [Route("CreatePersonGroup")]
        public Task<string> CreatePersonGroup([FromBody] PersonGroupCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                return _cognitivieHelper.CreatePersonGroup(request);

                //return "created";

            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace, JsonConvert.SerializeObject(request));
                throw ex;
            }
        }

        [HttpPost]
        [Route("CreatePerson")]
        public string CreatePerson([FromBody] PersonCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                _cognitivieHelper.CreatePerson(request);

                return "created";
            }
            catch (Exception ex)
            {
                _integrationHelper.CreateErrorLogs("Error", ex.Message, JsonConvert.SerializeObject(request));
                _integrationHelper.CreateNotificationLogs(Helpers.Constants.Cognitive, ex.Message);
                //_aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace, JsonConvert.SerializeObject(request));
                throw ex;
            }
        }

        [HttpPost]
        [Route("DeletePersonFace/{userId}")]
        public async Task<IActionResult> DeletePersonFace(int userId, [FromBody] DeletePersonFaceRequest deletePersonFace)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                await _cognitivieHelper.DeletePersonFace(deletePersonFace);

                FgliUserPhoto FgliUserPhotos = new FgliUserPhoto();
                FgliUserPhotos.UserId = userId.ToString();
                FgliUserPhotos.PersistentFaceId = deletePersonFace.persistedFaceId;

                _integrationHelper.DeleteMyPhotosFromDB(FgliUserPhotos);

                return Ok("");
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace, JsonConvert.SerializeObject(deletePersonFace));
                return StatusCode(500, _integrationHelper.getCustomErrorObject(ErrorMessageKeys.UnHandledException));
            }
        }


        [HttpPost]
        [Route("CreateLargePersonGroup")]
        public string CreateLargePersonGroup([FromBody] PersonCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                return _cognitiveSettings.PersonGroupId;
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace, JsonConvert.SerializeObject(request));
                throw ex;
            }
        }


        [HttpPost]
        [Route("AddFacetoDataset")]
        public string AddFacetoDataset([FromBody] PersonCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception(Helpers.Constants.InValidModel);
                //_cognitivieHelper.AddFacetoDataset(request);
                return "";
            }
            catch (Exception ex)
            {
                _aPIErrorHelper.CreateErrorLogs(ex.Message, ex.StackTrace, JsonConvert.SerializeObject(request));
                throw ex;
            }
        }


        /// <summary>
        /// This Compresss is rotating the image so don't use it
        /// </summary>
        /// <param name="imageByte"></param>
        /// <param name="imageUrl"></param>
        /// <returns></returns>
        private string compressImage(byte[] imageByte, string imageUrl)
        {
            string resizeImageUrl = imageUrl;
            using (Stream streamOfImage = new MemoryStream(imageByte))
            {
                var optimizer = new ImageOptimizer();
                if (optimizer.Compress(streamOfImage))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        streamOfImage.CopyTo(ms);
                        byte[] imageByteCompressed = ms.ToArray();
                        resizeImageUrl = Convert.ToBase64String(imageByteCompressed);
                    }
                }
            }

            return resizeImageUrl;
        }

        private string resizeImage(byte[] imageByte, string imageUrl)
        {
            string resizeImageUrl = imageUrl;
            using (Stream streamOfImage = new MemoryStream(imageByte))
            {
                using (MagickImage image = new MagickImage(streamOfImage))
                {
                    image.Resize(new Percentage(50));

                    byte[] imageByteCompressed = image.ToByteArray();
                    resizeImageUrl = Convert.ToBase64String(imageByteCompressed);
                }
            }

            return resizeImageUrl;
        }

        public bool isAccessingValidData(string userId = "", string mobileNumber = "")
        {
            bool isValid = false;

            try
            {
                StringValues value;
                string mobileNumberFromHeader = string.Empty, userIdFromHeader = string.Empty;

                if (Request.Headers.ContainsKey("MobileNumber"))
                {
                    if (Request.Headers.TryGetValue("MobileNumber", out value))
                        mobileNumberFromHeader = value.FirstOrDefault();
                }
                if (Request.Headers.ContainsKey("UserId"))
                {
                    if (Request.Headers.TryGetValue("UserId", out value))
                        userIdFromHeader = value.FirstOrDefault();
                }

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

    }
}