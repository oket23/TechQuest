namespace Shared.Contracts.ServiceB;

public record ServiceBResponse(Guid TransactionId, bool IsSuccess);