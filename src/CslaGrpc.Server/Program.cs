using Csla.Channels.Grpc;
using Csla.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5001, o => o.Protocols = HttpProtocols.Http2);
});

builder.Services.AddGrpc();
builder.Services.AddCsla(o => o
    .DataPortal(dp => dp.AddServerSideDataPortal())
);

var app = builder.Build();

app.MapGrpcService<GrpcPortal>();

Console.WriteLine("CslaGrpc server listening on http://localhost:5001");
app.Run();
