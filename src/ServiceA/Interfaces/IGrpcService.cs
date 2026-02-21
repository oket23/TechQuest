namespace ServiceA.Interfaces;

public interface IGrpcService
{
    Task<bool> CommitAsync(Guid transactionId, bool resultA, bool resultB, CancellationToken cancellationToken = default);
}