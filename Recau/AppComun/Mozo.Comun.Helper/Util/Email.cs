using System.Net;
using System.Net.Mail;
using System.Text;

namespace Mozo.Comun.Helper.util;

public class Email
{
    public static void Send(string NoToCorreo, string NoSubject, string NoBody, string NoFromCorreo,
        string NoFromCorreoClave, MemoryStream Adjunto = null, string NameAdjunto = null)
    {
        // Credentials
        NetworkCredential credentials = new(NoFromCorreo, NoFromCorreoClave);


        // Mail message
        MailMessage mail = new()
        {
            From = new MailAddress(NoToCorreo),
            SubjectEncoding = Encoding.UTF8,
            BodyEncoding = Encoding.UTF8,
            //IsBodyHtml = true,
            Subject = NoSubject,
            Body = NoBody
        };

        if (NameAdjunto != null)
        {
            Attachment att = new(Adjunto, NameAdjunto);
            mail.Attachments.Add(att);
        }


        //myMail.SubjectEncoding = System.Text.Encoding.UTF8;

        mail.To.Add(new MailAddress(NoToCorreo));

        // Smtp client
        SmtpClient client = new()
        {
            Port = 587,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Host = "smtp.gmail.com",
            EnableSsl = true,
            Credentials = credentials
        };
        // Send it...

        client.Send(mail);
    }
}