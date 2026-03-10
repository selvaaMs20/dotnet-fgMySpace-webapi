using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Models
{
    public class RemoteConfigMessage
    {
        public string Key { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Button1 { get; set; }
        public string Button2 { get; set; }
        public int? StatusCode { get; set; }
    }

    public class AppRemoteConfig
    {
        public string Environment { get; set; }
        public bool ForceAppUpdateIOS { get; set; }
        public bool ForceAppUpdateAndroid { get; set; }
        public string AppStoreUrl { get; set; }
        public string PlayStoreUrl { get; set; }
        public string Website { get; set; }
        public string CompanyName { get; set; }
        public string CorporateOffice { get; set; }
        public bool IsRegularizeRedirectUrl { get; set; }
        public bool IsApplyLeaveRedirectUrl { get; set; }
        public string RegularizeDescription { get; set; }
        public string RegularizeNow { get; set; }
        public string RegularizeUrl { get; set; }
        public string ApplyLeaveDescription { get; set; }
        public string ApplyLeaveNow { get; set; }
        public string ApplyLeaveUrl { get; set; }
        public string FL { get; set; }
        public string EL { get; set; }
        public string OL { get; set; }
        public string PL { get; set; }
        public string SL { get; set; }
        public string CL { get; set; }
        public string LatestIOSVersion { get; set; }
        public string LatestIOSVersionCode { get; set; }
        public string LatestAndroidVersion { get; set; }
        public string LatestAndroidVersionCode { get; set; }
        public string EmailRegEx { get; set; }
        public int GeoFenceWakeLockTime { get; set; }
        public double GeoFenceDistanceFilter { get; set; }
        public int GeoFenceInterval { get; set; }
        public int NumberOfGeoFenceAlertsPerDay { get; set; }
        public bool EnableGeoFencingForAndroid { get; set; }
        public bool EnableGeoFencingForiOS { get; set; }
        public int MinPhotoCount { get; set; }
        public int MaxPhotoCount { get; set; }
        public string DayStartTime { get; set; }
        public string DayEndTime { get; set; }
        public string DefaultCheckOutTime { get; set; }
        public IList<RemoteConfigMessage> Messages { get; set; }
        public int OTPExpiryTimeInSeconds { get; set; }
        public List<string> WfhUsers { get; set; }
        public List<string> MailIdsForErrorLogHandle { get; set; }
    }
}
