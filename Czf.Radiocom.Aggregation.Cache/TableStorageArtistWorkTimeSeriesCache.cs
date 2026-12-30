using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure.Data.Tables;
using Czf.Radiocom.Aggregation.Contracts;
using Czf.Radiocom.Aggregation.Contracts.Values;
using Czf.Radiocom.Aggregation.Entities;
using Newtonsoft.Json;

namespace Czf.Radiocom.Aggregation.Cache
{
    public class TableStorageArtistWorkTimeSeriesCache : IArtistWorkTimeSeriesCache
    {
        private const string TABLE_NAME = "ArtistWorkEventCache";
        private readonly TableClient _cacheTable;

        public TableStorageArtistWorkTimeSeriesCache(string connectionString)
        {
            _cacheTable = new TableClient(connectionString, TABLE_NAME);
            _cacheTable.CreateIfNotExists();
        }

        public IEnumerable<IAggregatedEvent> FetchArtistArtistWorkAggregatedEvents(int artistId, TimeSeries timeSeries)
        {
            string filter = $"ArtistId eq {artistId} and TimeSeries eq '{timeSeries}'";
            return _cacheTable.Query<TableEntity>(filter: filter)
                .Select(entity => ToAggregatedEvent(FromTableEntity(entity)))
                .ToList();
        }

        public async Task<IEnumerable<IAggregatedEvent>> FetchTimeSeriesAggregatedEventsAsync(IEnumerable<int> artistWorkIds, TimeSeries timeSeries)
        {
            List<TimeSeriesValueEntity> entities = new List<TimeSeriesValueEntity>();
            if (!artistWorkIds.Any())
            {
                string filter = $"TimeSeries eq '{timeSeries}'";
                entities.AddRange(_cacheTable.Query<TableEntity>(filter: filter).Select(FromTableEntity));
            }
            else
            {
                foreach (var idBatch in artistWorkIds.Batch(50))
                {
                    var reads = idBatch.Select(id =>
                        _cacheTable.GetEntityAsync<TableEntity>(id.ToString(), timeSeries.ToString()));
                    var responses = await Task.WhenAll(reads);
                    entities.AddRange(responses.Select(response => FromTableEntity(response.Value)));
                }
            }

            return entities.Select(ToAggregatedEvent).ToList();
        }

        public async Task<IEnumerable<ITimeSeriesValue>> FetchTimeSeriesValuesAsync(int artistWorkId, TimeSeries timeSeries)
        {
            var response = await _cacheTable.GetEntityAsync<TableEntity>(artistWorkId.ToString(), timeSeries.ToString());
            TimeSeriesValueEntity entity = FromTableEntity(response.Value);
            List<TimeSeriesValue> seriesValues = new List<TimeSeriesValue>();
            foreach (var item in entity.TimeSeriesValues)
            {
                seriesValues.Add(new TimeSeriesValue() { Timestamp = item.Timestamp, Value = item.Value });
            }
            return seriesValues;
        }

        public async Task StoreTimeSeriesValuesAsync(IEnumerable<ITimeSeriesValue> timeSeriesEvents, int artistWorkId, TimeSeries timeSeries, int artistId)
        {
            var entity = new TimeSeriesValueEntity
            {
                ArtistWorkId = artistWorkId,
                ArtistId = artistId,
                TimeSeries = timeSeries,
                TimeSeriesValues = timeSeriesEvents,
                TimeSeriesTotal = timeSeriesEvents.Sum(x => x.Value)
            };
            await _cacheTable.UpsertEntityAsync(ToTableEntity(entity), TableUpdateMode.Replace);
        }

        private static AggregatedEvent ToAggregatedEvent(TimeSeriesValueEntity entity)
        {
            return new AggregatedEvent
            {
                AggregatedEventSum = entity.TimeSeriesTotal,
                AggregationTimeSeries = entity.TimeSeries,
                Id = entity.ArtistWorkId,
                AggregatedEventSumSource = entity.TimeSeriesValues.Select(x =>
                    new AggregatedEventSource() { Timestamp = x.Timestamp, Value = x.Value })
            };
        }

        private static TableEntity ToTableEntity(TimeSeriesValueEntity entity)
        {
            return new TableEntity(entity.ArtistWorkId.ToString(), entity.TimeSeries.ToString())
            {
                [nameof(TimeSeriesValueEntity.ArtistWorkId)] = entity.ArtistWorkId,
                [nameof(TimeSeriesValueEntity.TimeSeries)] = entity.TimeSeries.ToString(),
                [nameof(TimeSeriesValueEntity.TimeSeriesValues)] = JsonConvert.SerializeObject(entity.TimeSeriesValues),
                [nameof(TimeSeriesValueEntity.TimeSeriesTotal)] = entity.TimeSeriesTotal,
                [nameof(TimeSeriesValueEntity.ArtistId)] = entity.ArtistId
            };
        }

        private static TimeSeriesValueEntity FromTableEntity(TableEntity entity)
        {
            return new TimeSeriesValueEntity
            {
                ArtistWorkId = (int)entity[nameof(TimeSeriesValueEntity.ArtistWorkId)],
                TimeSeries = Enum.Parse<TimeSeries>((string)entity[nameof(TimeSeriesValueEntity.TimeSeries)]),
                TimeSeriesValues = JsonConvert.DeserializeObject<List<TimeSeriesValue>>(
                    (string)entity[nameof(TimeSeriesValueEntity.TimeSeriesValues)]),
                TimeSeriesTotal = (long)entity[nameof(TimeSeriesValueEntity.TimeSeriesTotal)],
                ArtistId = (int)entity[nameof(TimeSeriesValueEntity.ArtistId)]
            };
        }

        private sealed class TimeSeriesValueEntity
        {
            public int ArtistWorkId { get; set; }
            public TimeSeries TimeSeries { get; set; }
            public int ArtistId { get; set; }
            public long TimeSeriesTotal { get; set; }
            public IEnumerable<ITimeSeriesValue> TimeSeriesValues { get; set; }
        }
    }
}
