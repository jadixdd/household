var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Household_Server>("household-server");

builder.Build().Run();
