using Grpc.Core;
using Shared.Protos;

namespace ServiceC.Services;

public class TransactionGrpcService : TransactionService.TransactionServiceBase
{
    private readonly ILogger<TransactionGrpcService> _logger;

    public TransactionGrpcService(ILogger<TransactionGrpcService> logger)
    {
        _logger = logger;
    }

    public override Task<TransactionResponse> CommitTransaction(TransactionRequest request, ServerCallContext context)
    {
        _logger.LogInformation("ServiceC received transaction {TransactionId}", request.TransactionId);

        var success = request.ServiceASuccess && request.ServiceBSuccess;

        return Task.FromResult(new TransactionResponse
        {
            Success = success,
            Message = success ? "Transaction committed successfully" : "Transaction failed"
        });
    }
}