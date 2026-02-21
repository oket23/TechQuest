using Serilog;
using ServiceC.Services;

namespace ServiceC;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddGrpc();
        
        builder.Host.UseSerilog((context, config) => 
            config.MinimumLevel.Information()
                .Enrich.FromLogContext()
                .WriteTo.Console());
        
        var app = builder.Build();
        
        app.MapGrpcService<TransactionGrpcService>();
        
        app.Run();
    }
}