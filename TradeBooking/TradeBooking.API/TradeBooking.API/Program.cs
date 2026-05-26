using TradeBooking.API.Repository.BrokerRepository.Implementations.Apex;
using TradeBooking.API.Repository.BrokerRepository.Implementations.SilverOak;
using TradeBooking.API.Repository.BrokerRepository.Services;
using TradeBooking.API.Repository.EtlProcess.Implementations;
using TradeBooking.API.Repository.EtlProcess.Services;
using TradeBooking.API.Repository.TradeRepository.Implementations;
using TradeBooking.API.Repository.TradeRepository.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/* Repository layer dependencies */
builder.Services.AddSingleton<ITradeService, TradeImplementation>();

/* Parser strategy dependencies */
builder.Services.AddScoped<IBrokerParserService, ApexParser>();
builder.Services.AddScoped<IBrokerParserService, SilverOakParser>();

/* Service layer dependencies */
builder.Services.AddScoped<IEtlProcessorService, EtlProcessorImplementation>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();