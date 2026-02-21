using ServiceA.Interfaces;
using Shared.Protos;

namespace ServiceA.Services;

public class GrpcService : IGrpcService
{
    private readonly TransactionService.TransactionServiceClient _client;

    public GrpcService(TransactionService.TransactionServiceClient client)
    {
        _client = client;
    }
    
    public async Task<bool> CommitAsync(Guid transactionId, bool resultA, bool resultB, CancellationToken cancellationToken = default)
    {
        var response = await _client.CommitTransactionAsync(new TransactionRequest()
        {
            TransactionId = transactionId.ToString(),
            ServiceASuccess = resultA,
            ServiceBSuccess = resultB
        }, cancellationToken: cancellationToken);
        
        return response.Success;
    }
}