using MassTransit;
using Microsoft.EntityFrameworkCore;
using NET_Tutos.Gamification.Application.Common.Interfaces;
using NET_Tutos.Gamification.Application.Services;
using NET_Tutos.Gamification.Infrastructure.Consumers;
using NET_Tutos.Gamification.Infrastructure.Data;
using NET_Tutos.Gamification.Infrastructure.Persistence;
using NET_Tutos.Gamification.Infrastructure.Services;

namespace NET_Tutos.Gamification.API.Extensions;

public static class GamificationServiceExtensions
{
    public static IServiceCollection AddGamificationInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Persistence (supports Docker Compose key and Aspire resource reference key)
        var postgresConn = configuration.GetConnectionString("PostgreSqlConnection")
            ?? configuration.GetConnectionString("gamification-db");
        services.AddDbContext<GamificationDbContext>(options =>
        {
            if (!string.IsNullOrEmpty(postgresConn))
            {
                options.UseNpgsql(postgresConn);
            }
            else
            {
                options.UseInMemoryDatabase("GamificationDb");
            }
        });

        services.AddScoped<IGamificationRepository, EfGamificationRepository>();
        services.AddScoped<IOutboxMessagePublisher, MassTransitOutboxMessagePublisher>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        if (!string.IsNullOrEmpty(postgresConn))
        {
            services.AddHostedService<GamificationOutboxProcessor>();
        }

        // 2. Messaging with MassTransit & RabbitMQ (supports explicit host or Aspire URI connection string)
        var rabbitConnStr = configuration.GetConnectionString("rabbitmq");
        var rabbitMqHost = configuration["RabbitMQ:Host"];
        string rabbitUser = "guest";
        string rabbitPass = "guest";
        string rabbitVHost = "/";
        if (string.IsNullOrWhiteSpace(rabbitMqHost) && !string.IsNullOrWhiteSpace(rabbitConnStr) && Uri.TryCreate(rabbitConnStr, UriKind.Absolute, out var rabbitUri))
        {
            rabbitMqHost = rabbitUri.Host;
            if (!string.IsNullOrWhiteSpace(rabbitUri.UserInfo))
            {
                var creds = rabbitUri.UserInfo.Split(':', 2);
                rabbitUser = Uri.UnescapeDataString(creds[0]);
                if (creds.Length > 1) rabbitPass = Uri.UnescapeDataString(creds[1]);
            }
            var path = rabbitUri.AbsolutePath.Trim('/');
            if (!string.IsNullOrEmpty(path)) rabbitVHost = path;
        }

        services.AddMassTransit(x =>
        {
            x.AddConsumer<ChallengeSolvedConsumer>();
            x.AddConsumer<LessonCompletedConsumer>();
            x.AddConsumer<ExamPassedConsumer>();

            if (configuration.GetValue<bool>("UseInMemoryBus", false) || string.IsNullOrWhiteSpace(rabbitMqHost))
            {
                x.UsingInMemory((context, cfg) =>
                {
                    cfg.ConfigureEndpoints(context);
                });
            }
            else
            {
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(rabbitMqHost, rabbitVHost, h =>
                    {
                        h.Username(rabbitUser);
                        h.Password(rabbitPass);
                    });
                    cfg.ConfigureEndpoints(context);
                });
            }
        });

        // 3. Application Services
        services.AddScoped<IGamificationService, GamificationService>();

        // 4. CORS
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
        });

        return services;
    }
}
