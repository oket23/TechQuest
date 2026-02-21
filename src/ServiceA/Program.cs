using Serilog;
using ServiceA.Endpoints;

namespace ServiceA;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Host.UseSerilog((context, config) => 
            config.MinimumLevel.Information()
                .Enrich.FromLogContext()
                .WriteTo.Console());
        
        builder.Services.AddTechQuestApi(builder.Configuration);

        var app = builder.Build();
        
        app.UseServiceAEndpoints();
        
        app.UseSwagger();
        app.UseSwaggerUI();
        
        app.Run();
    }
}