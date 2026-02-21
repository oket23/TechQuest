using MassTransit;
using Microsoft.OpenApi;
using ServiceA.Consumers;
using ServiceA.Interfaces;
using ServiceA.Services;
using Shared.Contracts.ServiceA;
using Shared.Contracts.ServiceB;
using Shared.Protos;

namespace ServiceA;

public static class DependencyInjection
{
    public static IServiceCollection AddTechQuestApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "TechQuest - Transaction API",
                Version = "v1",
                Description = "Distributed transaction orchestration via RabbitMQ and gRPC"
            });
        });
        
        services.AddGrpcClient<TransactionService.TransactionServiceClient>(options =>
        {
            options.Address = new Uri(configuration["GrpcSettings:Url"]!);
        });
        
        services.AddMassTransit(x =>
        {
            x.AddConsumer<ServiceAConsumer>();
    
            x.AddRequestClient<ServiceARequest>();
            x.AddRequestClient<ServiceBRequest>();
    
            x.UsingRabbitMq((ctx, cfg) =>
            {
                cfg.Host(configuration["RabbitMq:Host"], "/", h =>
                {
                    h.Username(configuration["RabbitMq:User"]!);
                    h.Password(configuration["RabbitMq:Password"]!);
                });
        
                cfg.ConfigureEndpoints(ctx);
            });
        });
        
        services.AddScoped<IMassTransitService, MassTransitService>();
        services.AddScoped<IGrpcService, GrpcService>();
        services.AddScoped<ITransactionOrchestrator, TransactionOrchestrator>();
        
        return services;
    }
}