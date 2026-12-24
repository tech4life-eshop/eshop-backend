var builder = DistributedApplication.CreateBuilder(args);

// backing services
var postgres = builder.AddPostgres().WithDatabases();

var rabbitmq = builder.AddRabbitMq();

// services
var services = builder.AddProjects(postgres, rabbitmq);

// reverse proxy
builder.AddYarp("api-gateway-mobile")
    .WithHostPort(9090)
    .WithSettings(services)
    .WaitFor(services.Users);

await builder.Build().RunAsync();