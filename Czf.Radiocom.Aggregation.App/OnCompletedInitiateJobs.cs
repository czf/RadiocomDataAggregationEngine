using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using RadiocomDataAggregationEngine;

namespace Czf.Radiocom.Aggregation.App
{
    public class OnCompletedInitiateJobs
    {
        private readonly RadiocomCompletedCollectorInitiateJobsEngine _radiocomCompletedCollectorInitiateJobsEngine;
        private readonly ILogger<OnCompletedInitiateJobs> _logger;

        public OnCompletedInitiateJobs(
            RadiocomCompletedCollectorInitiateJobsEngine radiocomCompletedCollectorInitiateJobsEngine,
            ILogger<OnCompletedInitiateJobs> logger)
        {
            _radiocomCompletedCollectorInitiateJobsEngine = radiocomCompletedCollectorInitiateJobsEngine;
            _logger = logger;
        }

        [Function("OnCompletedPopulateJobs")]
        public async Task Run([QueueTrigger("czf-radiocom-collection")] string myQueueItem)
        {
            _logger.LogInformation($"C# Queue trigger function processed: {myQueueItem}");
            await _radiocomCompletedCollectorInitiateJobsEngine.InitiateJobs();
        }
    }
}
