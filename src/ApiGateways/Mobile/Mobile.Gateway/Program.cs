using Mobile.Gateway.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddServices();

var app = builder.Build();

app.MapServices();

await app.RunAsync();