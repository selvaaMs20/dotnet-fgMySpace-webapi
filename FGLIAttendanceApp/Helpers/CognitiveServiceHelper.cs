using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Azure;
using FGLIAttendanceApp.Interfaces;
using FGLIAttendanceApp.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace FGLIAttendanceApp.Helpers
{
    public class CognitiveServiceHelper : ICognitiveHelper
    {
        private readonly CognitiveSettings _cognitiveSettings;
        private readonly APIErrorHelper _aPIErrorHelper;
        
        private readonly PhotoFaceDBHelper _photoFaceDBHelper;

        private const string SubscriptionKeyName = "Ocp-Apim-Subscription-Key";
        private string personGroupType = "largepersongroups";
        private string recognitionModel = "recognition_02";
        

        public CognitiveServiceHelper(IOptions<CognitiveSettings> cognitiveSettings, PhotoFaceDBHelper photoFaceDBHelper, APIErrorHelper aPIErrorHelper)
        {
            _cognitiveSettings = cognitiveSettings.Value;
            personGroupType = _cognitiveSettings.PersonGroupType;
            recognitionModel = _cognitiveSettings.RecognitionModel;
            _aPIErrorHelper = aPIErrorHelper;

            _photoFaceDBHelper = photoFaceDBHelper;
        }

        async Task<string> ICognitiveHelper.CreatePersonGroup(PersonGroupCreateRequest personGrpReqst)
        {
            try
            {
                string responseString = "";

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add(SubscriptionKeyName, _cognitiveSettings.FaceApiKey);

                    var uri = $"{_cognitiveSettings.FaceApiEndpoint}/persongroups/{_cognitiveSettings.PersonGroupId}";

                    var body = new
                    {
                        name = personGrpReqst.Name,
                        recognitionModel = recognitionModel
                    };
                    var bodyText = JsonConvert.SerializeObject(body);

                    var httpContent = new StringContent(bodyText, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(uri, httpContent);

                    if (response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.Created)
                    {
                        responseString = await response.Content.ReadAsStringAsync();

                    }
                    else
                    {
                        //_integrationHelper.CreateErrorLogs("", response.ToString(), JsonConvert.SerializeObject(personGrpReqst));
                        //_integrationHelper.CreateNotificationLogs(Constants.Cognitive, response.ToString());
                    }

                    // return response.IsSuccessStatusCode;
                }

                return responseString;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        async Task<string> ICognitiveHelper.CreateLargePeopleGroup(PersonCreateRequest personGrpReqst)
        {
            try
            {
                string responseString = "";
                var client = new HttpClient();
                var queryString = HttpUtility.ParseQueryString(string.Empty);

                // Request headers
                client.DefaultRequestHeaders.Add(SubscriptionKeyName, _cognitiveSettings.FaceApiKey);

                var uri = $"{_cognitiveSettings.FaceApiEndpoint}/largepersongroups/{_cognitiveSettings.PersonGroupId}";

                var body = new
                {
                    name = personGrpReqst.Name,
                };
                var bodyText = JsonConvert.SerializeObject(body);

                var httpContent = new StringContent(bodyText, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(uri, httpContent);

                if (response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.Created)
                {
                    responseString = await response.Content.ReadAsStringAsync();
                }

                // return response.IsSuccessStatusCode;
                return responseString;
            }

            catch (Exception ex)
            {
                throw ex;
            }

        }


        async Task<string> ICognitiveHelper.CreatePerson(PersonCreateRequest personGrpReqst)
        {
            try
            {
                string responseString = "";
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add(SubscriptionKeyName, _cognitiveSettings.FaceApiKey);

                    var uri = $"{_cognitiveSettings.FaceApiEndpoint}/{personGroupType}/{_cognitiveSettings.PersonGroupId}/persons";

                    var body = new
                    {
                        name = personGrpReqst.Name,

                    };
                    var bodyText = JsonConvert.SerializeObject(body);

                    var httpContent = new StringContent(bodyText, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(uri, httpContent);
                    var content = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<PersonCreateResponse>(content);

                    if (response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.Created)
                    {
                        responseString = await response.Content.ReadAsStringAsync();
                    }
                    else
                    {
                        //_integrationHelper.CreateErrorLogs("create person", response.ToString(), JsonConvert.SerializeObject(personGrpReqst));
                        //_integrationHelper.CreateNotificationLogs(Constants.Cognitive, response.ToString());
                    }

                    return result.PersonId;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        async Task<FaceAddResponse> ICognitiveHelper.CreatePersonFace(PersonCreateRequest personGrpReqst, byte[] imageasbytes)
        {

            FaceAddResponse faceAddResult = new FaceAddResponse();

            try
            {
                bool isFirsttimeUpload = false;
                //Before creating person or adding face to person, detect the face in the image to verify image with single face is uploaded
                FaceDetectResponseModel detectFaceResponse = await detectFace(personGrpReqst.Url);

                if (detectFaceResponse.Error == null)
                {
                    if (string.IsNullOrWhiteSpace(personGrpReqst.PersonId))
                    {
                        isFirsttimeUpload = true;
                        PersonCreateResponse personCreateResult = await createPerson(personGrpReqst);

                        if (personCreateResult.Error == null)
                        {
                            faceAddResult.PersonId = personCreateResult.PersonId;
                            personGrpReqst.PersonId = personCreateResult.PersonId;
                        }
                        else
                            faceAddResult.Error = personCreateResult.Error;
                    }

                    if (!string.IsNullOrWhiteSpace(personGrpReqst.PersonId))
                    {
                        VerifyFaceResponse verifyFaceResult = new VerifyFaceResponse();

                        if (!isFirsttimeUpload)
                        {
                            //Before adding a face to person let's verify same person is adding the photo
                            FaceDetectRequest faceDetectRequest = new FaceDetectRequest();
                            faceDetectRequest.PersonId = personGrpReqst.PersonId;

                            verifyFaceResult = await verifyFace(faceDetectRequest, detectFaceResponse.Faces[0].faceId);
                        }

                        if (verifyFaceResult.Error == null)
                        {
                            faceAddResult = await addFaceToPerson(personGrpReqst, imageasbytes);

                            if (faceAddResult.Error == null)
                            {
                                faceAddResult.PersonId = personGrpReqst.PersonId;

                                await trainFace(personGrpReqst);
                            }
                        }
                        else
                        {
                            faceAddResult.Error = verifyFaceResult.Error;
                            //_integrationHelper.CreateErrorLogs("Create person face", faceAddResult.ToString(), JsonConvert.SerializeObject(personGrpReqst));
                            //_integrationHelper.CreateNotificationLogs(Constants.Cognitive, faceAddResult.Error.Message);
                        }
                    }
                }
                else
                    faceAddResult.Error = detectFaceResponse.Error;

                return faceAddResult;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                faceAddResult = null;
            }
        }

        async Task<VerifyFaceResponse> ICognitiveHelper.DetectVerifyFace(FaceDetectRequest faceDetectRequest)
        {
            VerifyFaceResponse verifyFaceResult = new VerifyFaceResponse();

            try
            {
                
                FaceDetectResponseModel detectFaceResponse = await detectFace(faceDetectRequest.url);

                if (detectFaceResponse.Error == null)
                    verifyFaceResult = await verifyFace(faceDetectRequest, detectFaceResponse.Faces[0].faceId);
                else
                {
                    verifyFaceResult.Error = detectFaceResponse.Error;
                    //_integrationHelper.CreateErrorLogs("Detect verify face", verifyFaceResult.ToString(), JsonConvert.SerializeObject(faceDetectRequest));
                    //_integrationHelper.CreateNotificationLogs(Constants.Cognitive, verifyFaceResult.Error.Message);
                }

                return verifyFaceResult;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                verifyFaceResult = null;
            }

        }

        async Task<DeletePersonFaceResponse> ICognitiveHelper.DeletePersonFace(DeletePersonFaceRequest request)
        {
            DeletePersonFaceResponse result = new DeletePersonFaceResponse();

            try
            {
                result = await deletePersonFace(request);

                return result;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                request = null;
            }
        }

        async Task<string> ICognitiveHelper.AddFacetoDataset(PersonCreateRequest personGrpReqst)
        {
            try
            {
                string responseString = "";
                var client = new HttpClient();
                var queryString = HttpUtility.ParseQueryString(string.Empty);

                // Request headers
                client.DefaultRequestHeaders.Add(SubscriptionKeyName, _cognitiveSettings.FaceApiKey);

                var uri = $"{_cognitiveSettings.FaceApiEndpoint}/{personGroupType}/{_cognitiveSettings.PersonGroupId}";
                // $"/persons/{personGrpReqst.PersonId}/persistedFaces";

                var body = new
                {
                    Url = personGrpReqst.Url,
                };
                var bodyText = JsonConvert.SerializeObject(body);

                var httpContent = new StringContent(bodyText, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(uri, httpContent);

                if (response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.Created)
                {
                    responseString = await response.Content.ReadAsStringAsync();
                }

                // return response.IsSuccessStatusCode;
                return responseString;
            }

            catch (Exception ex)
            {
                throw ex;
            }

        }

        private async Task<PersonCreateResponse> createPerson(PersonCreateRequest personGrpReqst)
        {
            PersonCreateResponse result = null;
            HttpResponseMessage response = null;

            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add(SubscriptionKeyName, _cognitiveSettings.FaceApiKey);

                    var uri = $"{_cognitiveSettings.FaceApiEndpoint}/{personGroupType}/{_cognitiveSettings.PersonGroupId}/persons";

                    var body = new
                    {
                        name = personGrpReqst.Name,
                        userData = personGrpReqst.UserData,
                    };
                    var postBody = JsonConvert.SerializeObject(body);
                    var content = new StringContent(postBody, Encoding.UTF8, "application/json");
                    response = await client.PostAsync(uri, content);

                    string responseString = await response.Content.ReadAsStringAsync();
                   // _aPIErrorHelper.CreateErrorLogs("CreatePersonResponse", responseString, JsonConvert.SerializeObject(personGrpReqst));
                    result = JsonConvert.DeserializeObject<PersonCreateResponse>(responseString);

                    response.EnsureSuccessStatusCode();

                    return result;
                }
            }
            catch (HttpRequestException)
            {
                //No Meaning full erorr to show to user, so BadRequest handling is not needed it can be logged into DB.
                //if (response != null && response.StatusCode == HttpStatusCode.BadRequest)
                //    return result;
                if (response != null && response.StatusCode == HttpStatusCode.Conflict)
                    return await createPerson(personGrpReqst);
                else
                    throw;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                result = null;
                response = null;
            }
        }

        private async Task<FaceAddResponse> addFaceToPerson(PersonCreateRequest personGrpReqst, byte[] imageasbytes)
        {
            FaceAddResponse result = new FaceAddResponse();
            HttpResponseMessage response = null;

            try
            {
                using (var client = new HttpClient())
                {
                    var queryString = HttpUtility.ParseQueryString(string.Empty);

                    // Request headers
                    client.DefaultRequestHeaders.Add(SubscriptionKeyName, _cognitiveSettings.FaceApiKey);

                    var uri = $"{_cognitiveSettings.FaceApiEndpoint}/{personGroupType}/{_cognitiveSettings.PersonGroupId}/persons/{personGrpReqst.PersonId}/persistedFaces";
                    var content = new ByteArrayContent(imageasbytes);
                    content.Headers.ContentType =
                       new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
                    response = await client.PostAsync(uri, content);

                    string responseString = await response.Content.ReadAsStringAsync();
                   // _aPIErrorHelper.CreateErrorLogs("AddFaceToPersonResponse", responseString, JsonConvert.SerializeObject(personGrpReqst));
                    result = JsonConvert.DeserializeObject<FaceAddResponse>(responseString);

                    response.EnsureSuccessStatusCode();

                    return result;
                }
            }
            catch (HttpRequestException)
            {
                if (response != null && response.StatusCode == HttpStatusCode.BadRequest)
                {
                    if (result.Error.Code == "InvalidImage" || result.Error.Code == "InvalidImageSize")
                        return result;
                    else
                        throw;
                }
                else if (response != null && response.StatusCode == HttpStatusCode.Conflict)
                    return await addFaceToPerson(personGrpReqst, imageasbytes);
                else
                    throw;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                result = null;
                response = null;
            }
        }

        private async Task<TrainPersonGroupResponse> trainFace(PersonCreateRequest personGrpReqst)
        {
            TrainPersonGroupResponse result = new TrainPersonGroupResponse();
            HttpResponseMessage response = null;

            try
            {
                using (var client = new HttpClient())
                {
                    var queryString = HttpUtility.ParseQueryString(string.Empty);

                    // Request headers
                    client.DefaultRequestHeaders.Add(SubscriptionKeyName, _cognitiveSettings.FaceApiKey);

                    var uri = $"{_cognitiveSettings.FaceApiEndpoint}/{personGroupType}/{_cognitiveSettings.PersonGroupId}/train";

                    var body = new
                    {

                    };
                    var postBody = JsonConvert.SerializeObject(body);
                    var postContent = new StringContent(postBody, Encoding.UTF8, "application/json");
                    response = await client.PostAsync(uri, postContent);

                    string responseString = await response.Content.ReadAsStringAsync();
                   // _aPIErrorHelper.CreateErrorLogs("TrainFaceResponse", responseString, JsonConvert.SerializeObject(personGrpReqst));
                    result = JsonConvert.DeserializeObject<TrainPersonGroupResponse>(responseString);

                    response.EnsureSuccessStatusCode();

                    return result;
                }
            }
            catch (HttpRequestException)
            {
                //No Meaning full erorr to show to user, so BadRequest handling is not needed it can be logged into DB.
                //if (response != null && response.StatusCode == HttpStatusCode.BadRequest)
                //    return result;
                //if (response != null && response.StatusCode == HttpStatusCode.BadRequest)
                //    return result;
                if (response != null && response.StatusCode == HttpStatusCode.Conflict)
                    return await trainFace(personGrpReqst);
                else
                    throw;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                result = null;
                response = null;
            }
        }

        private async Task<FaceDetectResponseModel> detectFace(string imageUrl)
        {
            FaceDetectResponseModel result = new FaceDetectResponseModel();
            HttpResponseMessage response = null;

            try
            {
                using (var client = new HttpClient())
                {
                    

                    var queryString = HttpUtility.ParseQueryString(string.Empty);

                    // Request headers
                    client.DefaultRequestHeaders.Add(SubscriptionKeyName, _cognitiveSettings.FaceApiKey);

                    var uri = $"{_cognitiveSettings.FaceApiEndpoint}/detect?returnFaceId=true&recognitionModel={recognitionModel}&returnRecognitionModel=true";
                    byte[] imageBytes;
                    imageBytes = Convert.FromBase64String(imageUrl);

                    var content = new ByteArrayContent(imageBytes);
                    content.Headers.ContentType =
                               new MediaTypeHeaderValue("application/octet-stream");
                    response = await client.PostAsync(uri, content);

                    string responseString = await response.Content.ReadAsStringAsync();
              
                    if (response.IsSuccessStatusCode)
                        result.Faces = JsonConvert.DeserializeObject<List<FaceDetectResponse>>(responseString);
                    else
                        result = JsonConvert.DeserializeObject<FaceDetectResponseModel>(responseString);

                    response.EnsureSuccessStatusCode();

                    if (result.Faces == null || result.Faces.Count == 0)
                    {
                        result.Faces = new List<FaceDetectResponse>();
                        result.Error = _aPIErrorHelper.getCustomErrorObject(ErrorMessageKeys.NoFaceDetected);
                    }
                    else if (result.Faces.Count > 1)
                    {
                        result.Faces = new List<FaceDetectResponse>();
                        result.Error = _aPIErrorHelper.getCustomErrorObject(ErrorMessageKeys.MultipleFaceDetected);
                    }

                    return result;
                }
            }
            catch (HttpRequestException)
            {
                if (response != null && response.StatusCode == HttpStatusCode.BadRequest)
                {
                    if (result.Error.Code == "InvalidImage" || result.Error.Code == "InvalidImageSize")
                        return result;
                    else
                        throw;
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
                result = null;
                response = null;
            }
        }

        private async Task<VerifyFaceResponse> verifyFace(FaceDetectRequest faceDetectRequest, string detectCallFaceId)
        {
            VerifyFaceResponse result = new VerifyFaceResponse();
            HttpResponseMessage response = null;

            try
            {
                using (var client = new HttpClient())
                {
                  

                    var queryString = HttpUtility.ParseQueryString(string.Empty);

                    // Request headers
                    client.DefaultRequestHeaders.Add(SubscriptionKeyName, _cognitiveSettings.FaceApiKey);

                    var uri = $"{_cognitiveSettings.FaceApiEndpoint}/verify";

                    string postBody = string.Empty;

                    if (personGroupType == "persongroups")
                    {
                        var body = new
                        {
                            faceId = detectCallFaceId,
                            personId = faceDetectRequest.PersonId,
                            personGroupId = _cognitiveSettings.PersonGroupId
                        };
                        postBody = JsonConvert.SerializeObject(body);
                    }
                    else
                    {
                        var bodyLargeGroup = new
                        {
                            faceId = detectCallFaceId,
                            personId = faceDetectRequest.PersonId,//faceDetectRequest.PersonId,
                            largePersonGroupId = _cognitiveSettings.PersonGroupId
                        };
                        postBody = JsonConvert.SerializeObject(bodyLargeGroup);
                    }

                    var content = new StringContent(postBody, Encoding.UTF8, "application/json");
                    response = await client.PostAsync(uri, content);

                    string responseString = await response.Content.ReadAsStringAsync();
                 
                    result = JsonConvert.DeserializeObject<VerifyFaceResponse>(responseString);

                    response.EnsureSuccessStatusCode();

                    if (!result.isIdentical)
                    {
                        result.Error = _aPIErrorHelper.getCustomErrorObject(ErrorMessageKeys.FaceNotMatched);
                        //_integrationHelper.CreateNotificationLogs(Helpers.Constants.DB, result.Error.Message);
                    }

                    return result;
                }
            }
            catch (HttpRequestException ex)
            {
                //No Meaning full erorr to show to user, so BadRequest handling is not needed it can be logged into DB.
                //if (response != null && response.StatusCode == HttpStatusCode.BadRequest)
                //    return result;

                throw;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                result = null;
                response = null;
            }
        }

        private async Task<DeletePersonFaceResponse> deletePersonFace(DeletePersonFaceRequest request)
        {
            DeletePersonFaceResponse result = new DeletePersonFaceResponse();
            HttpResponseMessage response = null;

            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add(SubscriptionKeyName, _cognitiveSettings.FaceApiKey);

                    var uri = $"{_cognitiveSettings.FaceApiEndpoint}/{personGroupType}/{_cognitiveSettings.PersonGroupId}/persons/{request.personId}/persistedFaces/{request.persistedFaceId}";

                    response = await client.DeleteAsync(uri);

                    string responseString = await response.Content.ReadAsStringAsync();
                    
                    result = JsonConvert.DeserializeObject<DeletePersonFaceResponse>(responseString);

                    response.EnsureSuccessStatusCode();

                    return result;
                }
            }
            catch (HttpRequestException)
            {
                if (response != null && response.StatusCode == HttpStatusCode.Conflict)
                    return await deletePersonFace(request);
                else
                    throw;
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
    }
}
