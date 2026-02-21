using MassTransit;
using ServiceA.Interfaces;
using Shared.Contracts.ServiceA;
using Shared.Contracts.ServiceB;

namespace ServiceA.Services;

public class MassTransitService : IMassTransitService
{
    private readonly IRequestClient<ServiceARequest> _clientA;
    private readonly IRequestClient<ServiceBRequest> _clientB;

    public MassTransitService(IRequestClient<ServiceARequest> clientA, IRequestClient<ServiceBRequest> clientB)
    {
        _clientA = clientA;
        _clientB = clientB;
    }

    public async Task<bool> RequestToServiceAAsync(Guid transactionId, CancellationToken cancellationToken = default)
    {
        var response = await _clientA.GetResponse<ServiceAResponse>(new ServiceARequest(transactionId), cancellationToken);
        
        return response.Message.IsSuccess;
    }

    public async Task<bool> RequestToServiceBAsync(Guid transactionId, CancellationToken cancellationToken = default)
    {
        var response = await _clientB.GetResponse<ServiceBResponse>(new ServiceBRequest(transactionId), cancellationToken);
        
        return response.Message.IsSuccess;
    }
}