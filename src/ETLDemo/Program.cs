using ETL.Abstractions;
using ETL.Core;
using ETL.Data;
using ETL.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var config = GetETLDemoConfig(builder.Configuration);
builder.Services.AddSingleton(typeof(ETLDemoConfig), config);

builder.Services.AddScoped<ICSVService, CSVService>();
builder.Services.AddScoped<ITaxiTripStorage, TaxiTripStorage>();
builder.Services.AddScoped<ITaxiTripService, TaxiTripService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}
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