namespace TaFortin.Application.Common.Exceptions
{
    public class ExternalServiceException : Exception
    {
        public ExternalServiceException(string serviceName, Exception? innerException = null)
            : base($"O serviço externo '{serviceName}' está indisponível no momento. Tente novamente mais tarde.", innerException)
        {
            ServiceName = serviceName;
        }

        public string ServiceName { get; }
    }
}
