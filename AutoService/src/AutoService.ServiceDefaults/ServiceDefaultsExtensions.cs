using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace AutoService.ServiceDefaults;

/// <summary>
/// Общие настройки сервисов, которые запускает Aspire: телеметрия, проверки состояния,
/// обнаружение сервисов и повторные попытки HTTP-запросов
/// </summary>
public static class ServiceDefaultsExtensions
{
    /// <summary>
    /// Адрес проверки готовности сервиса
    /// </summary>
    private const string HealthEndpointPath = "/health";

    /// <summary>
    /// Адрес проверки, что сервис запущен
    /// </summary>
    private const string AlivenessEndpointPath = "/alive";

    /// <summary>
    /// Добавляет общие настройки сервиса
    /// </summary>
    /// <typeparam name="TBuilder">Тип построителя приложения</typeparam>
    /// <param name="builder">Построитель приложения</param>
    public static TBuilder AddServiceDefaults<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.ConfigureOpenTelemetry();
        builder.AddDefaultHealthChecks();

        builder.Services.AddServiceDiscovery();
        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            http.AddStandardResilienceHandler();
            http.AddServiceDiscovery();
        });

        return builder;
    }

    /// <summary>
    /// Настраивает логи, метрики и трассировку OpenTelemetry для дашборда Aspire
    /// </summary>
    /// <typeparam name="TBuilder">Тип построителя приложения</typeparam>
    /// <param name="builder">Построитель приложения</param>
    public static TBuilder ConfigureOpenTelemetry<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });

        builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddRuntimeInstrumentation())
            .WithTracing(tracing => tracing
                .AddSource(builder.Environment.ApplicationName)
                .AddAspNetCoreInstrumentation(options => options.Filter = context =>
                    !context.Request.Path.StartsWithSegments(HealthEndpointPath)
                    && !context.Request.Path.StartsWithSegments(AlivenessEndpointPath))
                .AddHttpClientInstrumentation());

        // Адрес сборщика телеметрии задаёт Aspire. Без него, например при запуске без AppHost, экспорт не нужен
        if (!string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
        {
            builder.Services.AddOpenTelemetry().UseOtlpExporter();
        }

        return builder;
    }

    /// <summary>
    /// Добавляет проверку, что сервис запущен
    /// </summary>
    /// <typeparam name="TBuilder">Тип построителя приложения</typeparam>
    /// <param name="builder">Построитель приложения</param>
    public static TBuilder AddDefaultHealthChecks<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);

        return builder;
    }

    /// <summary>
    /// Открывает адреса проверок состояния. Только в режиме разработки
    /// </summary>
    /// <param name="app">Приложение</param>
    public static WebApplication MapDefaultEndpoints(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapHealthChecks(HealthEndpointPath);
            app.MapHealthChecks(AlivenessEndpointPath, new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains("live")
            });
        }

        return app;
    }
}
