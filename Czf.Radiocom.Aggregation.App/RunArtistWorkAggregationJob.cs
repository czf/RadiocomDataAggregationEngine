using System;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using RadiocomDataAggregationEngine;

namespace Czf.Radiocom.Aggregation.App
{
    public class RunArtistWorkAggregationJob
    {
        private readonly RadiocomDataArtistWorkEventAggregationEngine _radiocomDataArtistEventAggregationEngine;
        private readonly ILogger<RunArtistWorkAggregationJob> _logger;

        public RunArtistWorkAggregationJob(
            RadiocomDataArtistWorkEventAggregationEngine radiocomDataArtistEventAggregationEngine,
            ILogger<RunArtistWorkAggregationJob> logger)
        {
            _radiocomDataArtistEventAggregationEngine = radiocomDataArtistEventAggregationEngine;
            _logger = logger;
        }

        [Function("RunArtistWorkAggregationJob")]
        public async Task Run([QueueTrigger("czf-radiocom-artistwork-aggregationjob")] string myQueueItem)
        {
            _logger.LogInformation($"C# Queue trigger function processed: {myQueueItem}");
            await _radiocomDataArtistEventAggregationEngine.ProcessArtistWork(int.Parse(myQueueItem));
        }
    }
}
