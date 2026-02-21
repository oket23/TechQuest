using MassTransit;
using Shared.Contracts.ServiceA;

namespace ServiceA.Consumers;

public class ServiceAConsumer : IConsumer<ServiceARequest>
{
    private readonly ILogger<ServiceAConsumer> _logger;

    public ServiceAConsumer(ILogger<ServiceAConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ServiceARequest> context)
    {
        _logger.LogInformation("ServiceA processing transaction {TransactionId}", context.Message.TransactionId);
        
        await Task.Delay(100);

        await context.RespondAsync(new ServiceAResponse(context.Message.TransactionId, IsSuccess: true));
    }
}