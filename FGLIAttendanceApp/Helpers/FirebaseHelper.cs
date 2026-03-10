
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;

using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

namespace FGLIAttendanceApp.Helpers
{
    public class FirebaseHelper
    {
 
        //public static async Task<string> createPushNotification(FCMRequest fcmReq)
        //{
        //    string content = string.Empty;
        //    HttpClient httpClient = null;
        //    HttpResponseMessage response = null;

        //    try
        //    {
        //        string serverApiKey = ConfigurationManager.GetSection("FireBaseServerApiKey"); // from fcm
        //        string senderId = ConfigurationManager.AppSettings["FirebaseSenderId"]; // from fcm
        //        string apiEndpoint = ConfigurationManager.AppSettings["FirebaseFCMApiEndpoint"]; // from fcm

        //        using (httpClient = new HttpClient())
        //        {
        //            //httpClient.DefaultRequestHeaders.Add("Authorization", (string.Format("Bearer ", serverApiKey)));
        //            httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", (string.Format("key={0}", serverApiKey)));
        //            //httpClient.DefaultRequestHeaders.Add("Sender", (string.Format("id={0}", senderId)));
        //            apiEndpoint = string.Format(apiEndpoint, senderId);
        //            //string postData = "collapse_key=score_update&time_to_live=108&delay_while_idle=1&data.message=" + fcmReq.data.message + "&data.time=" + DateTime.Now.ToString() + "&registration_id=" + fcmReq.to + "";

        //            //byte[] byteArray = Encoding.UTF8.GetBytes(postData);

        //            //ByteArrayContent data = new ByteArrayContent(byteArray);

        //            response = httpClient.PostAsJsonAsync(new Uri(apiEndpoint), fcmReq).Result;
        //            response.EnsureSuccessStatusCode();
        //            content = await response.Content.ReadAsStringAsync();
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }

        //    return content;
        //}

        public async Task<string> generateNewFGLIDynamicLink(string message, string senderName, int userId, string imageURL)
        {
            // string tempOldHugLinkUrl = generateNewHugDynamicLinkOld(hugg_message, senderName, hugTranId, ocsnImageUrl).Result;

            string content = string.Empty;
            HttpClient httpClient = null;
            HttpResponseMessage response = null;

            try
            {
                string serverApiKey = "AAAAha3:APA91bHdlZCxKz05JRJY2mATlWvha9-2U0pLmKKG-i30doRUtYBoNNnzcjQWZRxGyBmKebwASQQzfZCxhTeI0IsnOdvKUFCN02aqkTpd3ZC2ai7QwDyclOkRp3dRloN6hSNiKmZFgGvK"; //ConfigurationManager.AppSettings["FireBaseServerApiKey"]; // from fcm
                string apiEndpoint = "https://firebasedynamiclinks.googleapis.com/v1/shortLinks?key="; //ConfigurationManager.AppSettings["FirebaseDLinkApiEndpoint"]; // from fcm

                using (httpClient = new HttpClient())

                {
                    apiEndpoint += serverApiKey;
                    //This helps to share a common link even to group
                    string deepLink = string.Format("https://trackerapp.page.link/qbvQ?userId={0}", userId);
                    
                    //Below line is dummy for testing purpose added need to change
                    var dynamicPostData= string.Format("https://{0}/?link={1}&apn={2}&ibi={3}&isi={4}&ofl={5}&st={6}&sd={7}", "trackerapp.page.link", deepLink, Constants.appPackageName, Constants.appPackageName, Constants.iOSAppStoreId, "https://www.futuregenerali.app", string.Format("Here's a approval request from {0}", senderName), message);
                    
                    //var dynamicPostData = string.Format("https://{0}/?link={1}&apn={2}&ibi={3}&isi={4}&ofl={5}&st={6}&sd={7}&si={8}&efr={9}", "hugz.page.link", deepLink, Constants.appPackageName, Constants.appPackageName, Constants.iOSAppStoreId, "https://www.hugz.app", string.Format("Here's a hug from {0}", senderName), hugg_message, ocsnImageUrl, 1);
                    var postObject = new
                    {
                        longDynamicLink = dynamicPostData
                    };

                    response = httpClient.PostAsJsonAsync(new Uri(apiEndpoint), postObject).Result;
                    response.EnsureSuccessStatusCode();
                    content = await response.Content.ReadAsStringAsync();

                    DynamicLinkResponse resp = JsonConvert.DeserializeObject<DynamicLinkResponse>(content);
                    return resp.shortLink;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
    public class FCMRequest
    {
        public string to { get; set; }

        private FCMNotification _data = new FCMNotification();
        public FCMNotification notification { get { return _data; } set { _data = value; } }

        private FCMNotificationMeta _meta = new FCMNotificationMeta();
        public FCMNotificationMeta data { get { return _meta; } set { _meta = value; } }
      
    }
    public class FCMNotification
    {
        public string title { get; set; }
        public string body { get; set; }
        public string image { get; set; }
    }
    public class FCMNotificationMeta
    {
        public string type { get; set; }
        public string info { get; set; }
    }

    class DynamicLinkResponse
    {
        public string shortLink { get; set; }
    }

    class FCMGroupResponse
    {
        public string notification_key { get; set; }
    }
}