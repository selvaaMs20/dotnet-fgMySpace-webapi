using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FGLIAttendanceApp.Models;

namespace FGLIAttendanceApp.Interfaces
{
    public interface ICognitiveHelper
    {
        Task<string> CreatePersonGroup(PersonGroupCreateRequest request);

        Task<string> CreatePerson(PersonCreateRequest request);

        Task<string> CreateLargePeopleGroup(PersonCreateRequest request);
        Task<string> AddFacetoDataset(PersonCreateRequest request);
        Task<FaceAddResponse> CreatePersonFace(PersonCreateRequest request, byte[] Imageasbytes);

        Task<DeletePersonFaceResponse> DeletePersonFace(DeletePersonFaceRequest request);
        Task<VerifyFaceResponse> DetectVerifyFace(FaceDetectRequest request);
    }

}
