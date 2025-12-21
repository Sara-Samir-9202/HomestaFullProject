using Microsoft.AspNetCore.Identity.UI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Infrastructure.Services.User
{
    public class EmailSender :IEmailSender
    {

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {

            var fromEmail = "mohammedrady12304@gmail.com";
            var fromPassword = "oaeq gyzk evlx oeee";

            var message = new MailMessage();
            message.From = new MailAddress(fromEmail);
            message.Subject = subject;
            message.To.Add(email);
            message.Body = $@"
            <html>
                <body>
                    <div style='font-family:Arial,sans-serif; font-size:14px;'>
                    {htmlMessage}
                    </div>
                </body>
            </html>";


            message.IsBodyHtml = true;
            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587, // يمكنك استخدام 465 إذا كنت تفضل SSL بدلاً من TLS
                Credentials = new NetworkCredential(
                fromEmail,
                fromPassword
            ),
                EnableSsl = true
            };
            await smtpClient.SendMailAsync(message);
        }
    }
}
