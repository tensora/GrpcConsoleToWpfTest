using GrpcShared;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace GrpcClient.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        private readonly ListProvider.ListProviderClient _client;

        public TestController(ListProvider.ListProviderClient client)
        {
            _client = client;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ListApiRequest request)
        {
            try
            {
                var grpcRequest = new ListRequest
                {
                    Count = request.Count,
                    ListName = request.ListName
                };

                var response = await _client.GetListAsync(grpcRequest);

                return Ok(response.Items.Select(i => new { i.Year, i.Color }));
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        public class ListApiRequest
        {
            public int Count { get; set; }
            public string ListName { get; set; }
        }
    }
}
