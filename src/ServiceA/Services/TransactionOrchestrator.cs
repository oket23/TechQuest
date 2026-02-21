using ServiceA.Interfaces;

namespace ServiceA.Services;

public class TransactionOrchestrator: ITransactionOrchestrator
{
    private readonly IMassTransitService _massTransitService;
    private readonly IGrpcService _grpcService;
    private readonly ILogger<TransactionOrchestrator> _logger;

    public TransactionOrchestrator(IMassTransitService massTransitService, IGrpcService grpcService, ILogger<TransactionOrchestrator> logger)
    {
        _massTransitService = massTransitService;
        _grpcService = grpcService;
        _logger = logger;
    }

    public async Task<bool> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var transactionId = Guid.NewGuid();
        _logger.LogInformation("Starting transaction {TransactionId}", transactionId);
        
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        
        try 
        {
            var taskA = _massTransitService.RequestToServiceAAsync(transactionId, cts.Token);
            var taskB = _massTransitService.RequestToServiceBAsync(transactionId, cts.Token);
        
            await Task.WhenAll(taskA, taskB);
        
            _logger.LogInformation("ServiceA result: {ResultA}, ServiceB result: {ResultB}", taskA.Result, taskB.Result);
        
            var resultC = await _grpcService.CommitAsync(transactionId, taskA.Result, taskB.Result, cts.Token);
        
            _logger.LogInformation("Transaction {TransactionId} completed with result: {Result}", transactionId, resultC);
        
            return resultC;
        }
        catch (Exception ex)
        {
            cts.Cancel();
            _logger.LogError(ex, "Transaction {TransactionId} failed", transactionId);
            return false;
        }
    }
}