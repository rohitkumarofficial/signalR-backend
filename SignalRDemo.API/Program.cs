using SignalRDemo.Api.Services;
using SignalRDemo.API.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSignalR();
builder.Services.AddSingleton<ICallBroadcastService, CallBroadcastService>();
builder.Services.AddHostedService<CallSimulatorService>();

builder.Services.AddCors(options =>
{
   options.AddPolicy("AngularDev", policy =>
   {
      policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
   });
});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseCors("AngularDev");

app.UseRouting();

app.MapHub<CallActivityHub>("/call-activity");
app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));
app.MapGet("/debug/groups", (ICallBroadcastService svc) =>
    Results.Ok(svc.GetActiveGroups()));

app.Run();
