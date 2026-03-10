using FGLIAttendanceApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace FGLIAttendanceApp.Helpers
{
    public class ApiExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            APIResponse _apiResponse = new APIResponse();
            ErrorObject apiError = null;
            ErrorMessage errorMEssage = null;

            if (context.Exception is UnauthorizedAccessException)
            {
                errorMEssage = Errors.Messages[ErrorMessageKeys.UnAuthorized];
                apiError = new ErrorObject(errorMEssage.Code, errorMEssage.Message);
                context.HttpContext.Response.StatusCode = 401;
            }
            else
            {
                errorMEssage = Errors.Messages[ErrorMessageKeys.UnHandledException];
                apiError = new ErrorObject(errorMEssage.Code, errorMEssage.Message);
                context.HttpContext.Response.StatusCode = 500;

                sendErrorEmail(context);
            }

            _apiResponse.Error = apiError;
            
            //always return a JSON result
            context.Result = new JsonResult(_apiResponse);
            base.OnException(context);
        }

        private void sendErrorEmail(ExceptionContext context)
        {
            try
            {
                //MailMessage message = new MailMessage();
                //message.From = new MailAddress("jayakumar.b@hubfly.com", "FGLI Attendance App");
                //message.To.Add("jayakumar.b@hubfly.com");
                //message.Subject = "Exception";
                //message.Body = context.Exception.ToString();
                //message.IsBodyHtml = true;

                //SmtpClient client = new SmtpClient("smtp.office365.com", 587);
                //client.Credentials = new NetworkCredential("jayakumar.b@hubfly.com", "********");
                //client.EnableSsl = true;
                //client.Send(message);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
