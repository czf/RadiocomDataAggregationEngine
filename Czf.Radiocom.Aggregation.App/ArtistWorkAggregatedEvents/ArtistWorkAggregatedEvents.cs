using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Czf.Radiocom.Aggregation.Contracts;
using Czf.Radiocom.Aggregation.Contracts.Values;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RadiocomDataAggregationEngine.ArtistWork;

namespace Czf.Radiocom.Aggregation.App
{
    public class ArtistWorkAggregatedEvents
    {
        private readonly ArtistWorkAggregatedEventRequestEngine _artistWorkAggregatedEventRequestEngine;
        private readonly ILogger<ArtistWorkAggregatedEvents> _logger;

        private class ArtistWorkAggregatedEventsRequest : IArtistWorkAggregatedEventsRequest
        {
            public IEnumerable<int> ArtistWorkIds { get; set; }
            public TimeSeries TimeSeries { get; set; }
        }

        public ArtistWorkAggregatedEvents(
            ArtistWorkAggregatedEventRequestEngine artistWorkAggregatedEventRequestEngine,
            ILogger<ArtistWorkAggregatedEvents> logger)
        {
            _artistWorkAggregatedEventRequestEngine = artistWorkAggregatedEventRequestEngine;
            _logger = logger;
        }

        [Function("ArtistWorkAggregatedEvents")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = null)] HttpRequest req)
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var data = JsonConvert.DeserializeObject<ArtistWorkAggregatedEventsRequest>(requestBody);
            var result = await _artistWorkAggregatedEventRequestEngine.GetArtistWorkAggregatedEventsAsync(data);

            return new OkObjectResult(result);
        }
    }
}
