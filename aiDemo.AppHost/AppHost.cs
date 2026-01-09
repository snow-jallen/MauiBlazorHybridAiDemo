var builder = DistributedApplication.CreateBuilder(args);


var web = builder.AddProject<Projects.AIDemoApp_Web>("aidemoapp-web");
builder.AddProject<Projects.AIDemoApp>("aidemoapp")
    .WithReference(web);

builder.Build().Run();
