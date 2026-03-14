using DeliveryApp.Application.Interfaces;
using DeliveryApp.Application.Services;
using DeliveryApp.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<INotifierService, NotifierService>();


var host = builder.Build();
host.Run();
