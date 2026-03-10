using Newtonsoft.Json;
using System.Collections.Generic;

namespace FGLIAttendanceApp.Models
{
    public class HolidayList
    {
        public List<HolidayMaster> HolidayMaster { get; set; }
        public List<StateMaster> StateMaster { get; set; }
        public List<HolidayCalendarMaster> HolidayCalendarMaster { get; set; }
        public List<StateHolidayCalendarMapping> State_HolidayCalendarMapping { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class HolidayCalendarMaster
    {
        public string HolidayCalendarCode { get; set; }
        public string HolidayCalendar { get; set; }
    }

    public class HolidayMaster
    {
        public string HolidayCode { get; set; }

        [JsonProperty("Alternate Code")]
        public string AlternateCode { get; set; }
        public string HolidayName { get; set; }
        public string Country { get; set; }
        public string Status { get; set; }
    }



    public class StateHolidayCalendarMapping
    {
        public string StateCode { get; set; }
        public string State { get; set; }
        public string HolidayCalendarCode { get; set; }
    }

    public class StateMaster
    {
        public string StateCode { get; set; }
        public string State { get; set; }
    }


}
