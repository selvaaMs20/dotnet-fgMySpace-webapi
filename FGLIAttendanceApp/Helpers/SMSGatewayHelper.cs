using FGLIAttendanceApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Helpers
{
    public class SMSGatewayHelper
    {
        public static string getSMSText(string OTP)
        {
            //return "FGLIFE-"+ OTP + " is your OTP for Attendance app login. Please enter it in the screen for successful login";
            return "Your OTP is " + OTP + ". This OTP is valid only for 120 seconds.-FGILI";
        }

        public static async Task sendSMS(string mobileNumber, string messageText, SMSSettings sMSSettings)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    String message = System.Web.HttpUtility.UrlEncode(messageText);

                    //Required  Parameter to call SingleMsgApi , to= May be CSV mobiles ,Note: Plz prepare with live data
                    string singleApiParam = $"feedid={sMSSettings.Feedid}&text={message}&to={mobileNumber}&username={sMSSettings.Username}&password={sMSSettings.Password}&senderid={sMSSettings.Senderid}";
                    
                    var uri = sMSSettings.APIUri;
                    
                    var httpContent = new StringContent(singleApiParam, Encoding.UTF8, "application/x-www-form-urlencoded");

                    var response = await client.PostAsync(uri, httpContent);

                    if (response.IsSuccessStatusCode)
                    {
                        string responseString = await response.Content.ReadAsStringAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}

