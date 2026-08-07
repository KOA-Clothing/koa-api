using Azure;
using Azure.Communication.Email;
using Domain.Configurations;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{
    public class AzureEmailService : IEmailService
    {
        private readonly AzureEmailSettings _settings;
        private readonly EmailClient _emailClient;
        private readonly ILogger<AzureEmailService> _logger;

        public AzureEmailService(
            IOptions<AzureEmailSettings> settings,
            ILogger<AzureEmailService> logger
            )
        {
            _settings = settings.Value;
            _emailClient = new EmailClient(_settings.ConnectionString);
            _logger = logger;
        }

        public async Task<bool> SendVerificationEmailAsync(string recipientEmail, string verificationToken, CancellationToken ct = default)
        {
            var verificationUrl = $"https://koa.com/verify-email?token={Uri.EscapeDataString(verificationToken)}";

            var subject = "Verify Your Email Address";
            var htmlContent = $@"
                <html>
                    <body>
                        <h2>Email Verification</h2>
                        <p>Please confirm your email address by clicking the link below:</p>
                        <p><a href='{verificationUrl}'>Verify Email</a></p>
                        <p>Or copy this link: {verificationUrl}</p>
                    </body>
                </html>";

            try
            {
                var emailMessage = new EmailMessage(
                    senderAddress: _settings.SenderAddress,
                    recipientAddress: recipientEmail,
                    content: new EmailContent(subject) { Html = htmlContent }
                );

                var emailSendOperation = await _emailClient.SendAsync(
                    WaitUntil.Completed,
                    message: emailMessage,
                    cancellationToken: ct
                );

                if (emailSendOperation.HasCompleted || !string.IsNullOrEmpty(emailSendOperation.Id))
                {
                    _logger.LogInformation("Successfully sent verification email to {RecipientEmail}. Operation ID: {OperationId}",
                        recipientEmail, emailSendOperation.Id);
                    return true;
                }

                _logger.LogWarning("Email send operation completed with unexpected state for {RecipientEmail}", recipientEmail);
                return false;
            }
            catch (RequestFailedException ex)
            {
                _logger.LogError(ex, "Azure Communication Services failed to send email to {RecipientEmail}. Status: {Status}, ErrorCode: {ErrorCode}",
                    recipientEmail, ex.Status, ex.ErrorCode);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send verification email to {RecipientEmail}.", recipientEmail);
                return false;
            }
        }
    }
}
