using DnsClient;
using DnsClient.Protocol;
using Microsoft.Extensions.Logging;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;

namespace TaFortin.Infrastructure.ExternalServices.Email
{
    public class EmailVerificationService : IEmailVerificationService
    {
        private const string ServiceName = "DNS";

        private readonly ILookupClient _lookupClient;
        private readonly ILogger<EmailVerificationService> _logger;

        public EmailVerificationService(ILookupClient lookupClient, ILogger<EmailVerificationService> logger)
        {
            _lookupClient = lookupClient;
            _logger = logger;
        }

        public async Task<bool> DomainExistsAsync(string email, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            var separatorIndex = email.LastIndexOf('@');
            if (separatorIndex <= 0 || separatorIndex == email.Length - 1)
            {
                return false;
            }

            var domain = email[(separatorIndex + 1)..].Trim();

            var mxResponse = await QueryAsync(domain, QueryType.MX, cancellationToken);
            if (mxResponse is null)
            {
                return false;
            }

            if (mxResponse.Answers.OfType<MxRecord>().Any())
            {
                return true;
            }

            var addressResponse = await QueryAsync(domain, QueryType.A, cancellationToken);
            return addressResponse is not null && addressResponse.Answers.OfType<ARecord>().Any();
        }

        private async Task<IDnsQueryResponse?> QueryAsync(string domain, QueryType queryType, CancellationToken cancellationToken)
        {
            IDnsQueryResponse response;

            try
            {
                response = await _lookupClient.QueryAsync(domain, queryType, cancellationToken: cancellationToken);
            }
            catch (DnsResponseException exception)
            {
                _logger.LogError(exception, "Falha ao consultar os registros {QueryType} do domínio {Domain}.", queryType, domain);
                throw new ExternalServiceException(ServiceName, exception);
            }

            if (!response.HasError)
            {
                return response;
            }

            if (response.Header.ResponseCode == DnsHeaderResponseCode.NotExistentDomain)
            {
                return null;
            }

            _logger.LogError(
                "O DNS respondeu {ResponseCode} na consulta dos registros {QueryType} do domínio {Domain}.",
                response.Header.ResponseCode,
                queryType,
                domain);

            throw new ExternalServiceException(ServiceName);
        }
    }
}
