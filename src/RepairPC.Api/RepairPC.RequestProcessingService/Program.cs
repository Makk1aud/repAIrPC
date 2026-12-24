using RepairPC.RequestProcessingService;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSerilog(builder.Configuration);

builder.Services.AddQuestionProcessingService(builder.Configuration);

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
await host.RunAsync();
