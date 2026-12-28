using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Czf.Radiocom.Aggregation.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RadiocomDataAggregationEngine.Artist;

namespace Czf.Radiocom.Aggregation.App.ArtistInfos
{
    public class ArtistInfos
    {
        private readonly ArtistInfoRequestEngine _artistInfosRequestEngine;
        private readonly ILogger<ArtistInfos> _logger;

        public class ArtistInfosRequest : IArtistInfosRequest
        {
            public IEnumerable<int> ArtistIds { get; set; }
        }

        public ArtistInfos(
            ArtistInfoRequestEngine artistInfosRequestEngine,
            ILogger<ArtistInfos> logger)
        {
            _artistInfosRequestEngine = artistInfosRequestEngine;
            _logger = logger;
        }

        [Function("ArtistInfos")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = null)] HttpRequest req)
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            ArtistInfosRequest data = JsonConvert.DeserializeObject<ArtistInfosRequest>(requestBody);
            IEnumerable<IArtistInfo> result = await _artistInfosRequestEngine.ProcessArtistInfosRequest(data);

            return new OkObjectResult(result);
        }
    }
}
