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
    public class TableStorageArtistTimeSeriesCache : IArtistTimeSeriesCache
    {
        private const string TABLE_NAME = "ArtistEventCache";
        private readonly TableClient _cacheTable;

        public TableStorageArtistTimeSeriesCache(string connectionString)
        {
            _cacheTable = new TableClient(connectionString, TABLE_NAME);
            _cacheTable.CreateIfNotExists();
        }

        public async Task<IEnumerable<ITimeSeriesValue>> FetchTimeSeriesValuesAsync(int artistId, TimeSeries timeSeries)
        {
            var response = await _cacheTable.GetEntityAsync<TableEntity>(artistId.ToString(), timeSeries.ToString());
            TimeSeriesValueEntity entity = FromTableEntity(response.Value);
            List<TimeSeriesValue> seriesValues = new List<TimeSeriesValue>();
            foreach (var item in entity.TimeSeriesValues)
            {
                seriesValues.Add(new TimeSeriesValue() { Timestamp = item.Timestamp, Value = item.Value });
            }
            return seriesValues;
        }

        public async Task StoreTimeSeriesValuesAsync(IEnumerable<ITimeSeriesValue> timeSeriesEvents, int artistId, TimeSeries timeSeries)
        {
            var entity = new TimeSeriesValueEntity
            {
                ArtistId = artistId,
                TimeSeries = timeSeries,
                TimeSeriesValues = timeSeriesEvents,
                TimeSeriesTotal = timeSeriesEvents.Sum(x => x.Value)
            };
            await _cacheTable.UpsertEntityAsync(ToTableEntity(entity), TableUpdateMode.Replace);
        }

        public async Task<IAggregatedEvent> FetchTimeSeriesAggregatedEventAsync(int artistId, TimeSeries timeSeries)
        {
            var response = await _cacheTable.GetEntityAsync<TableEntity>(artistId.ToString(), timeSeries.ToString());
            TimeSeriesValueEntity entity = FromTableEntity(response.Value);
            return ToAggregatedEvent(entity);
        }

        public async Task<IEnumerable<IAggregatedEvent>> FetchTimeSeriesAggregatedEventsAsync(IEnumerable<int> artistIds, TimeSeries timeSeries)
        {
            List<IAggregatedEvent> events = new List<IAggregatedEvent>();
            if (artistIds.Any())
            {
                foreach (var id in artistIds)
                {
                    events.Add(await FetchTimeSeriesAggregatedEventAsync(id, timeSeries));
                }
            }
            else
            {
                events.AddRange(FetchAllTimeSeriesAggregatedEvents(timeSeries));
            }
            return events;
        }

        private IEnumerable<IAggregatedEvent> FetchAllTimeSeriesAggregatedEvents(TimeSeries timeSeries)
        {
            return _cacheTable.Query<TableEntity>(filter: $"RowKey eq '{timeSeries}'")
                .Select(entity => ToAggregatedEvent(FromTableEntity(entity)))
                .ToList();
        }

        private static AggregatedEvent ToAggregatedEvent(TimeSeriesValueEntity entity)
        {
            return new AggregatedEvent
            {
                AggregatedEventSum = entity.TimeSeriesTotal,
                AggregationTimeSeries = entity.TimeSeries,
                Id = entity.ArtistId,
                AggregatedEventSumSource = entity.TimeSeriesValues.Select(x =>
                    new AggregatedEventSource() { Timestamp = x.Timestamp, Value = x.Value })
            };
        }

        private static TableEntity ToTableEntity(TimeSeriesValueEntity entity)
        {
            return new TableEntity(entity.ArtistId.ToString(), entity.TimeSeries.ToString())
            {
                [nameof(TimeSeriesValueEntity.ArtistId)] = entity.ArtistId,
                [nameof(TimeSeriesValueEntity.TimeSeries)] = entity.TimeSeries.ToString(),
                [nameof(TimeSeriesValueEntity.TimeSeriesValues)] = JsonConvert.SerializeObject(entity.TimeSeriesValues),
                [nameof(TimeSeriesValueEntity.TimeSeriesTotal)] = entity.TimeSeriesTotal
            };
        }

        private static TimeSeriesValueEntity FromTableEntity(TableEntity entity)
        {
            return new TimeSeriesValueEntity
            {
                ArtistId = (int)entity[nameof(TimeSeriesValueEntity.ArtistId)],
                TimeSeries = Enum.Parse<TimeSeries>((string)entity[nameof(TimeSeriesValueEntity.TimeSeries)]),
                TimeSeriesValues = JsonConvert.DeserializeObject<List<TimeSeriesValue>>(
                    (string)entity[nameof(TimeSeriesValueEntity.TimeSeriesValues)]),
                TimeSeriesTotal = (long)entity[nameof(TimeSeriesValueEntity.TimeSeriesTotal)]
            };
        }

        private sealed class TimeSeriesValueEntity
        {
            public int ArtistId { get; set; }
            public TimeSeries TimeSeries { get; set; }
            public long TimeSeriesTotal { get; set; }
            public IEnumerable<ITimeSeriesValue> TimeSeriesValues { get; set; }
        }
    }
}
