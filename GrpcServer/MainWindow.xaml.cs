using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using GrpcServer.Services;
using Microsoft.AspNetCore.Hosting;

using Microsoft.AspNetCore.Server.Kestrel.Core;

namespace GrpcServer;

public partial class MainWindow
{
    private IHost _host;

    public MainWindow()
    {
        InitializeComponent();
        StartGrpcServer();
    }

    private void StartGrpcServer()
    {
        _host = Host.CreateDefaultBuilder()
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.ConfigureKestrel(options =>
                {
                    options.ListenLocalhost(5001, listenOptions =>
                    {
                        listenOptions.Protocols = HttpProtocols.Http2;
                    });
                });

                webBuilder.ConfigureServices(services =>
                {
                    services.AddGrpc();
                });

                webBuilder.Configure(app =>
                {
                    app.UseRouting();
                    app.UseEndpoints(endpoints =>
                    {
                        endpoints.MapGrpcService<ListService>();
                    });
                });
            })
            .Build();

        _host.Start();
        Console.WriteLine("gRPC server started on http://localhost:5001 with HTTP/2");

    }
}
