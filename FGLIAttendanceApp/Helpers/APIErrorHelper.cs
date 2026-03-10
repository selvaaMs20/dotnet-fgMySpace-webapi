using FGLIAttendanceApp.Models;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Helpers
{
    public class APIErrorHelper
    {
        private readonly AppRemoteConfig _appRemoteConfig;
        FGDBContext context;
        public APIErrorHelper(FGDBContext db, IOptions<AppRemoteConfig> remoteConfigSettings)
        {
            context = db;
            _appRemoteConfig = remoteConfigSettings.Value;
        }


        public void CreateErrorLogs(string ErrorMessage, string StackTrace, string payload, string logTraceId = "")
        {
            try
            {
                FgliErroLog fgliErroLogs = new FgliErroLog();
                fgliErroLogs.LogTime = getDateTimeIST();
                fgliErroLogs.ErrorMessage = ErrorMessage.ToString();
                fgliErroLogs.StackTrace = StackTrace.ToString();
                fgliErroLogs.LogTraceId = logTraceId;
                fgliErroLogs.Payload = payload;

                context.Add(fgliErroLogs);
                context.SaveChanges();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void CreateBotErrorLogs(string ErrorMessage, string StackTrace)
        {
            try
            {
                FgliBotErroLogs erroLogs = new FgliBotErroLogs();
                erroLogs.LogTime = getDateTimeIST();
                erroLogs.ErrorMessage = ErrorMessage.ToString();
                erroLogs.StackTrace = StackTrace.ToString();

                context.Add(erroLogs);
                context.SaveChanges();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public string CreateSFAPILogs(string statusCode, string method, string RequestUri)
        {
            try
            {
                string response = Constants.failed;
                FgliSfapilog FgliSfapilogs = new FgliSfapilog();
                FgliSfapilogs.StatusCode = statusCode;
                FgliSfapilogs.Method = method;
                FgliSfapilogs.RequestUri = RequestUri;
                FgliSfapilogs.RequestTime = getDateTimeIST();


                context.Add(FgliSfapilogs);
                context.SaveChanges();
                response = Constants.success;
                return response;
            }
            catch (Exception ex)
            {
               
                throw ex;
            }
        }

        public ErrorObject getCustomErrorObject(string errorMessageKey)
        {
            RemoteConfigMessage message = _appRemoteConfig.Messages.Where(o => o.Key == errorMessageKey).FirstOrDefault();

            if (message == null)
            {
                ErrorMessage errorMEssage = Errors.Messages[errorMessageKey];

                if (errorMEssage != null)
                    return new ErrorObject(errorMEssage.Code, errorMEssage.Message);
                else
                {
                    message = new RemoteConfigMessage();
                    message.Title = "Failed";
                    message.Message = "A problem has occurred. Please try again or contact your HR.";
                }
            }

            return new ErrorObject(message.Title, message.Message, message.StatusCode);
        }

        private DateTime getDateTimeIST()
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.Now, "India Standard Time");
        }
    }
}
