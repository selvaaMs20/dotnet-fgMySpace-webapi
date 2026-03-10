using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Models
{
    public class CognitiveSettings
    {
        public string FaceApiEndpoint { get; set; }
        public string FaceApiKey { get; set; }
        public string Location { get; set; }
        public string UnobtrusiveJavaScriptEnabled { get; set; }
        public string PersonGroupId { get; set; }
        public string PersonGroupType { get; set; }
        public string RecognitionModel { get; set; }
    }


    public class PersonGroupCreateRequest
    {
        public string Name { get; set; }
        public string userData { get; set; }
    }
    public class PersonCreateResponse : ErrorResponse
    {
        public string PersonId { get; set; }
    }

    public class PersonCreateRequest
    {
        public string PersonId { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public string UserData { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
    }

    public class DeletePersonFaceRequest
    {
        public string personId { get; set; }
        public string persistedFaceId { get; set; }
    }
    public class Image
    {
        public byte[] ImageasByte { get; set; }
    }

    public class TrainPersonGroupResponse : ErrorResponse
    {
    }
    public class DeletePersonFaceResponse : ErrorResponse
    {
    }

    public class FaceAddResponse : ErrorResponse
    {
        public string PersistedFaceId { get; set; }
        public string PersonId { get; set; }
    }

    public class FaceAddrequest
    {
        public string Url { get; set; }
    }
    public class FaceDetectResponseModel : ErrorResponse
    {
        List<FaceDetectResponse> _faces = new List<FaceDetectResponse>();

        public List<FaceDetectResponse> Faces { get { return _faces; } set { _faces = value; } }
    }
    public class FaceDetectResponse
    {
        public string faceId { get; set; }
    }
    public class FaceDetectRequest
    {
        public string PersonId { get; set; }
        public string url { get; set; }
        public string UserId { get; set; }
    }
    public class Candidate
    {
        public string personId { get; set; }
    }
    public class VerifyFaceRequest
    {
        public string faceId { get; set; }
        public Candidate[] candidates { get; set; }

    }
    public class VerifyFaceResponse : ErrorResponse
    {
        public bool isIdentical { get; set; }
        public string LogTraceId { get; set; }

    }

    public class EmployeeData
    {
        public string employeenumber { get; set; }
        public string employeename { get; set; }
        public string description { get; set; }
        public string employeetype { get; set; }
        public string types { get; set; }

    }

    public class UploadImage
    {
        public string FaceId { get; set; }
        public byte[] Image { get; set; }
    }
}
