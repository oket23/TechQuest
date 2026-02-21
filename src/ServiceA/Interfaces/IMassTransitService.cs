namespace ServiceA.Interfaces;

public interface IMassTransitService
{
    Task<bool> RequestToServiceAAsync(Guid transactionId, CancellationToken cancellationToken = default);
    Task<bool> RequestToServiceBAsync(Guid transactionId, CancellationToken cancellationToken = default);
}