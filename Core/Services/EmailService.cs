using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Service.Abstraction;
using Shared.DTOs.Settings;
using System;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IOptions<EmailSettings> emailSettings,
            ILogger<EmailService> logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string body)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_emailSettings.Email))
                    throw new Exception("Email is missing from EmailSettings.");

                if (string.IsNullOrWhiteSpace(_emailSettings.Password))
                    throw new Exception("Password is missing from EmailSettings.");

                if (string.IsNullOrWhiteSpace(_emailSettings.Host))
                    throw new Exception("SMTP Host is missing from EmailSettings.");

                var message = new MimeMessage();

                message.From.Add(
                    new MailboxAddress(
                        _emailSettings.DisplayName ?? "Charity Platform",
                        _emailSettings.Email));

                message.To.Add(MailboxAddress.Parse(toEmail));

                message.Subject = subject;

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = body
                };

                message.Body = bodyBuilder.ToMessageBody();

                using var smtp = new SmtpClient();

                smtp.CheckCertificateRevocation = false;

                await smtp.ConnectAsync(
                    _emailSettings.Host,
                    _emailSettings.Port,
                    SecureSocketOptions.StartTls);

                await smtp.AuthenticateAsync(
                    _emailSettings.Email,
                    _emailSettings.Password);

                await smtp.SendAsync(message);

                await smtp.DisconnectAsync(true);
            }
            catch (SmtpCommandException ex)
            {
                _logger.LogError(ex, "SMTP Command Error: {Message}", ex.Message);
                throw new Exception($"SMTP Command Error: {ex.Message}");
            }
            catch (SmtpProtocolException ex)
            {
                _logger.LogError(ex, "SMTP Protocol Error: {Message}", ex.Message);
                throw new Exception($"SMTP Protocol Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email Sending Failed: {Message}", ex.Message);
                throw new Exception($"Email Sending Failed: {ex.Message}");
            }
        }
    }
}