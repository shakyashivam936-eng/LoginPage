using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace RahulLogin.HtmlHelper
{
    public class EmailHelper
    {
        public static void SendEmail(string toEmail, string subject, string body)
        {
            var fromEmail = "shakyashivam936@gmail.com";
            var fromPassword = "wglp uqup mvzz encu";

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail);
            mail.To.Add(toEmail);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);
            smtp.EnableSsl = true;
            smtp.Send(mail);
            // Implement email sending logic here
            // You can use SMTP client or any email service provider's API
        }
    }
}