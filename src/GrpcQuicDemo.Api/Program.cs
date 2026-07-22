using GrpcQuicDemo.Api;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using System.Security.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    // Single endpoint serving HTTP/1.1, HTTP/2 and HTTP/3 (QUIC) on the same port.
    // Requires OS-level QUIC support: Windows 11 / Server 2022+ natively, or
    // Linux with libmsquic installed (see README "Prerequisites").
    options.ListenAnyIP(5001, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http1AndHttp2AndHttp3;

        listenOptions.UseHttps(https =>
        {
            // QUIC itself mandates TLS 1.3, but HTTP/1.1 and HTTP/2 on this same
            // port could otherwise still negotiate TLS 1.2 - pin 1.3 explicitly
            // so every protocol on this endpoint gets the same guarantee.
            https.SslProtocols = SslProtocols.Tls13;
        });
        // No certificate is passed to UseHttps() above, so Kestrel falls back to
        // the ASP.NET Core dev certificate in Development (see README for
        // `dotnet dev-certs https --trust`). Pass an explicit cert for production.
    });
});

builder.Services.AddGrpc();

var app = builder.Build();

// Kestrel automatically adds the "Alt-Svc" response header on HTTP/1.1 and
// HTTP/2 responses served from this endpoint, advertising HTTP/3 availability
// so capable clients upgrade on the next request - no extra code needed here.

app.MapGrpcService<GreeterService>();
app.MapGet("/", () => "This server only responds to gRPC calls. Use a gRPC client to communicate with it.");

app.Run();
