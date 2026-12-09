using App.Server;
using App.Server.Application;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGrpc();
builder.Services.AddSingleton<GreetingComposer>();

var app = builder.Build();
app.MapGrpcService<GreeterService>();
app.Run();
