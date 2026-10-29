using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendVerificationEmailAsync(string recipientEmail, string verificationToken, CancellationToken ct = default);
    }
}
