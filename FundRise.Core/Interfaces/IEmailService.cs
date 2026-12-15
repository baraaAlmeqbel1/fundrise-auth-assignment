using System;
using System.Collections.Generic;
using System.Text;

namespace FundRise.Core.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string? toName, string subject, string htmlBody, CancellationToken cancellationToken = default);
    }
}
