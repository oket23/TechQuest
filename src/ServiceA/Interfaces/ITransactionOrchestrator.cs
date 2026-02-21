namespace ServiceA.Interfaces;

public interface ITransactionOrchestrator
{
    Task<bool> ExecuteAsync(CancellationToken cancellationToken = default);
}