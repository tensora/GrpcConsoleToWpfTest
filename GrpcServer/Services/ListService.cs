using Grpc.Core;
using GrpcShared;

namespace GrpcServer.Services;

public class ListService : ListProvider.ListProviderBase
{
    private readonly List<Item> Cars = new()
    {
        new Item { Year = 2015, Color = "Red" },
        new Item { Year = 2018, Color = "Blue" },
        new Item { Year = 2020, Color = "Black" }
    };

    private readonly List<Item> Dogs = new()
    {
        new Item { Year = 2017, Color = "Brown" },
        new Item { Year = 2019, Color = "White" }
    };

    public override Task<ListResponse> GetList(ListRequest request, ServerCallContext context)
    {
        Console.WriteLine("gRPC request received");


        var source = request.ListName.ToLower() == "cars" ? Cars : Dogs;
        var count = Math.Min(request.Count, source.Count);

        var response = new ListResponse();
        response.Items.AddRange(source.Take(count));

        return Task.FromResult(response);
    }
}
