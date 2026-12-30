using System;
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
using RadiocomDataAggregationEngine.Artist;

namespace Czf.Radiocom.Aggregation.App
{
    public class ArtistAggregatedEvents
    {
        private readonly ArtistAggregatedEventRequestEngine _artistAggregatedEventRequestEngine;
        private readonly ILogger<ArtistAggregatedEvents> _logger;

        private class ArtistAggregatedEventsRequest : IArtistAggregatedEventsRequest
        {
            public IEnumerable<int> ArtistIds { get; set; }
            public TimeSeries TimeSeries { get; set; }
        }

        public ArtistAggregatedEvents(
            ArtistAggregatedEventRequestEngine artistAggregatedEventRequestEngine,
            ILogger<ArtistAggregatedEvents> logger)
        {
            _artistAggregatedEventRequestEngine = artistAggregatedEventRequestEngine;
            _logger = logger;
        }

        [Function("ArtistAggregatedEvents")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = null)] HttpRequest req)
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var data = JsonConvert.DeserializeObject<ArtistAggregatedEventsRequest>(requestBody);
            var result = await _artistAggregatedEventRequestEngine.GetArtistAggregatedEventsAsync(data);

            return new OkObjectResult(result);
        }
    }
}
