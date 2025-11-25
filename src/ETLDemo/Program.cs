using ETL.Abstractions;
using ETL.Core;
using ETL.Data;
using ETL.Services;

var builder = WebApplication.CreateBuilder(args);

var config = GetETLDemoConfig(builder.Configuration);
builder.Services.AddSingleton(typeof(ETLDemoConfig), config);

builder.Services.AddScoped<ICSVService, CSVService>();
builder.Services.AddScoped<ITaxiTripStorage, TaxiTripStorage>();
builder.Services.AddScoped<ITaxiTripService, TaxiTripService>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

using var scope = app.Services.CreateScope();
var initDbService = scope.ServiceProvider.GetRequiredService<ITaxiTripStorage>();
await initDbService.InitTable();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

static ETLDemoConfig GetETLDemoConfig(IConfiguration configuration)
{
    var config = new ETLDemoConfig();
    configuration.GetSection(ETLDemoConfig.ConfigName).Bind(config);

    return config;
}