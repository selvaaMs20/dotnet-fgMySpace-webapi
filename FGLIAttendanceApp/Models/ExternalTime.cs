namespace FGLIAttendanceApp.Models
{
    using System;
    using System.Collections.Generic;

    using System.Globalization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public partial class TimeData
    {
        [JsonProperty("ExternalTimeData")]
        public ExternalTimeData2 ExternalTimeData { get; set; }
    }

    public partial class ExternalTimeData2
    {
        [JsonProperty("ExternalTimeData")]
        public ExternalTimeDatum[] ExternalTimeDataExternalTimeData { get; set; }
    }

    public partial class ExternalTimeDatum
    {
        [JsonProperty("cust_SigninIP")]
        public string CustSigninIp { get; set; }

        [JsonProperty("hours")]
        public string Hours { get; set; }

        [JsonProperty("externalCode")]
        public string ExternalCode { get; set; }

        [JsonProperty("costCenter")]
        public string CostCenter { get; set; }

        [JsonProperty("cust_SignoutIP")]
        public string CustSignoutIp { get; set; }

        [JsonProperty("timeType")]
        public string TimeType { get; set; }

        [JsonProperty("userId")]

        public long UserId { get; set; }

        [JsonProperty("cust_Latitude")]
        public string CustLatitude { get; set; }

        [JsonProperty("cust_LocationID")]
        public string CustLocationId { get; set; }

        [JsonProperty("startTime")]
        public DateTimeOffset StartTime { get; set; }

        [JsonProperty("cust_Longitude")]
        public string CustLongitude { get; set; }

        [JsonProperty("endTime")]
        public DateTimeOffset EndTime { get; set; }

        [JsonProperty("startDate")]
        public DateTimeOffset StartDate { get; set; }
    }
}
