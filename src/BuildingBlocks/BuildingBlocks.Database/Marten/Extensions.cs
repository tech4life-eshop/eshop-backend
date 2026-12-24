namespace BuildingBlocks.Database.Marten;

public static class Extensions
{
    extension(IHostApplicationBuilder builder)
    {
        public MartenServiceCollectionExtensions.MartenConfigurationExpression AddDocumentDatabase(string name)
        {
            builder.AddAzureNpgsqlDataSource(name);

            return builder.Services.AddMarten(options =>
                {
                    options.DatabaseSchemaName = name;

                    options.Policies.ForAllDocuments(x =>
                    {
                        x.Metadata.CreatedAt.Enabled = true;
                        x.Metadata.LastModified.Enabled = true;
                    });
                })
                .UseLightweightSessions()
                .UseNpgsqlDataSource();
        }
    }

    extension(MartenServiceCollectionExtensions.MartenConfigurationExpression marten)
    {
        public void WithMessageBroker() => marten.IntegrateWithWolverine();
    }
}