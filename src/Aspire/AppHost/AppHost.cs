var builder = DistributedApplication.CreateBuilder(args);

// backing services
var postgres = builder.AddPostgres().WithDatabases();

var rabbitmq = builder.AddRabbitMq();

// services
var services = builder.AddProjects(postgres, rabbitmq);

// gateway
builder.AddGateway()
    .WithReference(services.Users).WaitFor(services.Users)
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints();

await builder.Build().RunAsync();