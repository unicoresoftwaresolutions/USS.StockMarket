var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.USS_StockMarket_ApiService>("apiService")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.USS_StockMarket_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
