using System.Globalization;
using AzureAirspace.Application;
using AzureAirspace.Application.Airport;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture, theme: AnsiConsoleTheme.Code)
    .CreateBootstrapLogger();

try
{
    WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

    builder.Services.AddControllers();
    builder.Services.AddOpenApi();

    builder.Services.AddApplication();

    builder.Services.AddOptions<AirportInfoOptions>()
        .Bind(builder.Configuration.GetSection("AirportInfo"))
        .ValidateDataAnnotations()
        .ValidateOnStart();

    // The airport's code identifies this service in logs, and later in telemetry.
    builder.Services.AddSerilog((serviceProvider, logger) => logger
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(serviceProvider)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("ServiceName", serviceProvider.GetRequiredService<IOptions<AirportInfoOptions>>().Value.Code)
        .WriteTo.Console(
            outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {ServiceName}: {Message:lj}{NewLine}{Exception}",
            formatProvider: CultureInfo.InvariantCulture,
            theme: AnsiConsoleTheme.Code));

    WebApplication app = builder.Build();

    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Azure Airspace API v1"));
    }

    app.UseAuthorization();
    app.MapControllers();

    app.Run();
    return 0;
}
catch (Exception exception) when (exception is not HostAbortedException)
{
    Log.Fatal(exception, "API terminated unexpectedly");
    return -1;
}
finally
{
    Log.CloseAndFlush();
}