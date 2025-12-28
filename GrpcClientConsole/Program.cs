using Grpc.Net.Client;
using GrpcShared;

namespace GrpcClientConsole
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            var channel = GrpcChannel.ForAddress("http://localhost:5001"); // h2c
            var client = new ListProvider.ListProviderClient(channel);

            var response = await client.GetListAsync(new ListRequest { Count = 1, ListName = "dogs" });

            foreach (var item in response.Items)
            {
                Console.WriteLine($"{item.Year} {item.Color}");
            }

            //press any button to continue
            Console.WriteLine("press any button");
            Console.ReadLine();
        }
    }
}
