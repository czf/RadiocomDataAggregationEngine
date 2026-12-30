using System;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using RadiocomDataAggregationEngine;

namespace Czf.Radiocom.Aggregation.App
{
    public class RunArtistAggregationJob
    {
        private readonly RadiocomDataArtistEventAggregationEngine _radiocomDataArtistEventAggregationEngine;
        private readonly ILogger<RunArtistAggregationJob> _logger;

        public RunArtistAggregationJob(
            RadiocomDataArtistEventAggregationEngine radiocomDataArtistEventAggregationEngine,
            ILogger<RunArtistAggregationJob> logger)
        {
            _radiocomDataArtistEventAggregationEngine = radiocomDataArtistEventAggregationEngine;
            _logger = logger;
        }

        [Function("RunArtistAggregationJob")]
        public async Task Run([QueueTrigger("czf-radiocom-artist-aggregationjob")] string myQueueItem)
        {
            _logger.LogInformation($"C# Queue trigger function processed: {myQueueItem}");
            await _radiocomDataArtistEventAggregationEngine.ProcessArtist(int.Parse(myQueueItem));
        }
    }
}
