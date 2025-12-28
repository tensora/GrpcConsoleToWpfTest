using GrpcShared;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Net.Http;

namespace GrpcClient
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services
            builder.Services.AddControllers();
            builder.Services.AddGrpcClient<ListProvider.ListProviderClient>(o =>
            {
                o.Address = new Uri("http://localhost:5001");
            })
            .ConfigureChannel(options =>
            {
                options.HttpHandler = new HttpClientHandler();
            });

            var app = builder.Build();

            // Map controllers
            app.MapControllers();

            app.Run();
        }
    }
}
