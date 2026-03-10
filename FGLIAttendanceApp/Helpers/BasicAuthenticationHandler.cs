using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using FGLIAttendanceApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;

namespace FGLIAttendanceApp.Helpers
{
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly IUserService _userService;
        private readonly APIErrorHelper _aPIErrorHelper;
        FGDBContext dbContext;

        public BasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock,
            IUserService userService,
            FGDBContext db, APIErrorHelper aPIErrorHelper)
            : base(options, logger, encoder, clock)
        {
            _userService = userService;
            dbContext = db;
            _aPIErrorHelper = aPIErrorHelper;

        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            try
            {
                //sendTraceEmail("hi", "test");
                if (Request.Path.Value.ToLower().Contains("/integration/") || Request.Path.Value.ToLower().Contains("/bot/"))
                    return basicAuthorization();
                else
                {
                   // sendTraceEmail("test1", "Inside 1st else");
                    if (Request.Path.Value.ToLower().Contains("/api/getremoteconfig"))
                    {
                        return mobileOnlyTimeStampAutorizationn();
                    }
                    else if (Request.Path.Value.ToLower().Contains("/api/generateotp") || Request.Path.Value.ToLower().Contains("/api/validateotp"))
                    {
                        //sendTraceEmail("auth", "Request.Path.Value.ToLower()");
                        return mobileOnlyTimeStampAndMobileNumberAutorizationn();
                    }
                    else
                        return mobileFullInputsAutorizationn();
                }
            }
            catch (Exception ex)
            {
                sendTraceEmail(ex.Message, ex.StackTrace);
                throw;
            }
        }

        private AuthenticateResult basicAuthorization()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
                return AuthenticateResult.Fail("Missing Authorization Header");

            APIUser user = null;
            try
            {
                var authHeader = AuthenticationHeaderValue.Parse(Request.Headers["Authorization"]);
                var credentialBytes = Convert.FromBase64String(authHeader.Parameter);
                var credentials = Encoding.UTF8.GetString(credentialBytes).Split(new[] { ':' }, 2);
                var username = credentials[0];
                var password = credentials[1];
                user = _userService.Authenticate(username, password);
            }
            catch
            {
                return AuthenticateResult.Fail("Invalid Authorization Header");
            }

            if (user == null)
                return AuthenticateResult.Fail("Invalid Username or Password");

            var claims = new[] {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
            };
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }

        string _requestUrl = string.Empty;
        string _mobileNumber = string.Empty;
        string _userId = string.Empty;
        string _timeStamp = string.Empty;
        string _incomingSignature = string.Empty;
        ulong _serverTotalSeconds = 0;
        ulong _requestTotalSeconds = 0;
        ulong _dfffInSeconds = 0;

        private AuthenticateResult mobileOnlyTimeStampAutorizationn()
        {
            isValidContentForFullInputs();

            if (string.IsNullOrWhiteSpace(_timeStamp) || isReplayRequest())
            {
                string errorMessage = _aPIErrorHelper.getCustomErrorObject(ErrorMessageKeys.UnAuthorized).Message;
                return AuthenticateResult.Fail(errorMessage);
            }

            if (!isValidRequestToProcess(_timeStamp, String.Format("{0}:{1}:{2}", "0", "0", _timeStamp)))
            {
                string errorMessage = _aPIErrorHelper.getCustomErrorObject(ErrorMessageKeys.UnAuthorized).Message;
                return AuthenticateResult.Fail(errorMessage);
            }

            return getSuccessClaim();
        }

        private AuthenticateResult mobileOnlyTimeStampAndMobileNumberAutorizationn()
        {
            isValidContentForFullInputs();



            if (string.IsNullOrWhiteSpace(_mobileNumber) || string.IsNullOrWhiteSpace(_timeStamp) || isReplayRequest())
            {
                string fullInputs = string.Format("MobileNumber: {0}|TimeStamp: {1}|UserId: {2}|Authorization: {3}|ServerTotalSeconds: {4}|RequestTotalSeconds: {5}|DifferInSeconds: {6}|Path: {7}", _mobileNumber, _timeStamp, _userId, _incomingSignature, _serverTotalSeconds, _requestTotalSeconds, _dfffInSeconds, Request.Path.Value.ToLower());

                
                string errorMessage = _aPIErrorHelper.getCustomErrorObject(ErrorMessageKeys.UnAuthorized).Message;
                return AuthenticateResult.Fail(errorMessage);
            }

            if (!isValidRequestToProcess(_mobileNumber, String.Format("{0}:{1}:{2}", _mobileNumber, "0", _timeStamp)))
            {
                string fullInputs = string.Format("MobileNumber: {0}|TimeStamp: {1}|UserId: {2}|Authorization: {3}|ServerTotalSeconds: {4}|RequestTotalSeconds: {5}|DifferInSeconds: {6}|Path: {7}", _mobileNumber, _timeStamp, _userId, _incomingSignature, _serverTotalSeconds, _requestTotalSeconds, _dfffInSeconds, Request.Path.Value.ToLower());
                string errorMessage = _aPIErrorHelper.getCustomErrorObject(ErrorMessageKeys.UnAuthorized).Message;
                return AuthenticateResult.Fail(errorMessage);
            }

            return getSuccessClaim();
        }

        private AuthenticateResult mobileFullInputsAutorizationn()
        {
            if (!isValidContentForFullInputs() || isReplayRequest() || !isValidRequestForFullInputs())
            {
                string fullInputs = string.Format("MobileNumber: {0}|TimeStamp: {1}|UserId: {2}|Authorization: {3}|ServerTotalSeconds: {4}|RequestTotalSeconds: {5}|DifferInSeconds: {6}|Path: {7}", _mobileNumber, _timeStamp, _userId, _incomingSignature, _serverTotalSeconds, _requestTotalSeconds, _dfffInSeconds, Request.Path.Value.ToLower());

                //_aPIErrorHelper.CreateErrorLogs(string.Format("Request Full Inputs {0}", _userId), fullInputs);
              //  sendTraceEmail("test1", fullInputs);
                string errorMessage = _aPIErrorHelper.getCustomErrorObject(ErrorMessageKeys.UnAuthorized).Message;
                return AuthenticateResult.Fail(errorMessage);
            }

            return getSuccessClaim();
        }

        private bool isValidContentForFullInputs()
        {
            _mobileNumber = getValueFromHeader("MobileNumber");
            _timeStamp = getValueFromHeader("TimeStamp");
            _userId = getValueFromHeader("UserId");
            _incomingSignature = getValueFromHeader("Authorization");

            if (string.IsNullOrWhiteSpace(_mobileNumber) || string.IsNullOrWhiteSpace(_timeStamp) || string.IsNullOrWhiteSpace(_userId) || string.IsNullOrWhiteSpace(_incomingSignature))
                return false;

            return true;
        }

        private bool isValidRequestForFullInputs()
        {
            bool valid = false;
            try
            {
                FgliUser fgliUser = dbContext.FgliUsers.Where(o => o.MobileNumber == _mobileNumber && o.UserId == _userId).FirstOrDefault();

                if (fgliUser != null && !string.IsNullOrWhiteSpace(fgliUser.ApiKey))
                {
                    string data = String.Format("{0}:{1}:{2}", _mobileNumber, _userId, _timeStamp);

                    valid = isValidRequestToProcess(fgliUser.ApiKey, data);
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return valid;
        }

        private bool isReplayRequest()
        {
            return false;

            ulong requestMaxAgeInMilliSeconds = 180000; //3 mins

            try
            {
                DateTime epoch = DateTime.UnixEpoch;
                DateTime now = DateTime.UtcNow;

                TimeSpan currentTs = now.Subtract(epoch);

                var serverTotalSeconds = Convert.ToUInt64(currentTs.TotalMilliseconds);
                var requestTotalSeconds = Convert.ToUInt64(_timeStamp);


                var dfffInSeconds = (_serverTotalSeconds - _requestTotalSeconds);
                //_aPIErrorHelper.CreateErrorLogs("serverTotalSeconds " + _mobileNumber, serverTotalSeconds.ToString());
                //_aPIErrorHelper.CreateErrorLogs("requestTotalSeconds " + _mobileNumber, requestTotalSeconds.ToString());
                //_aPIErrorHelper.CreateErrorLogs("diff " + _mobileNumber, (serverTotalSeconds - requestTotalSeconds).ToString());
                
                _dfffInSeconds = dfffInSeconds;
                _serverTotalSeconds = serverTotalSeconds;
                _requestTotalSeconds = requestTotalSeconds;

                if (dfffInSeconds > requestMaxAgeInMilliSeconds)
                    return true;

                //System.Runtime.Caching.MemoryCache.Default.Add(nonce, requestTimeStamp, DateTimeOffset.UtcNow.AddSeconds(requestMaxAgeInSeconds));

                return false;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private DateTime getDateTimeISTForEpoch()
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(new DateTime(1970, 01, 01, 0, 0, 0, 0), "India Standard Time");
        }
        private DateTime getDateTimeIST()
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.Now, "India Standard Time");
        }

        private string getValueFromHeader(string key)
        {
            StringValues values;
            string value = string.Empty;

            if (Request.Headers.ContainsKey(key))
            {
                if (Request.Headers.TryGetValue(key, out values))
                    value = values.FirstOrDefault();
            }

            return value;
        }

        private AuthenticateResult getSuccessClaim()
        {
            var claims = new[] {
                new Claim(ClaimTypes.NameIdentifier, "1".ToString()),
                new Claim(ClaimTypes.Name, "HASH"),
            };
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }

        private bool isValidRequestToProcess(string keyFromServer, string inputDataToEncryptFromServerKey)
        {
            bool value = false;
            var secretKeyBytes = Encoding.UTF8.GetBytes(keyFromServer);

            byte[] dataBytes = Encoding.UTF8.GetBytes(inputDataToEncryptFromServerKey);

            using (HMACSHA256 hmac = new HMACSHA256(secretKeyBytes))
            {
                byte[] signatureBytes = hmac.ComputeHash(dataBytes);

                value = (_incomingSignature.Equals(Convert.ToBase64String(signatureBytes), StringComparison.Ordinal));

                //_aPIErrorHelper.CreateErrorLogs("isValidRequestToProcess", value ? "true" : "false");
            }

            return value;
        }

        private void sendTraceEmail(string sub, string body)
        {
            try
            {
                MailMessage message = new MailMessage();
                message.From = new MailAddress("divya1157@gmail.com", "FGLI Attendance App");
                message.To.Add("divya1157@gmail.com");
                message.Subject = sub;
                message.Body = body;
                message.IsBodyHtml = true;

                SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
                client.Credentials = new NetworkCredential("divya1157@gmail.com", "bairavan@12");
                client.EnableSsl = true;
                client.Send(message);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }

}
