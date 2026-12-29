using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure.Data.Tables;
using Czf.Radiocom.Aggregation.Contracts;

namespace Czf.Radiocom.Aggregation.Cache
{
    public class TableStorageArtistWorkInfoCache : IArtistWorkInfoCache
    {
        private const string TABLE_NAME = "ArtistWorkInfoCache";
        private const string PARTITION_KEY = "KISW";
        private readonly TableClient _cacheTable;

        public TableStorageArtistWorkInfoCache(string connectionString)
        {
            _cacheTable = new TableClient(connectionString, TABLE_NAME);
            _cacheTable.CreateIfNotExists();
        }

        public async Task StoreArtistWorkInfosAsync(IEnumerable<IArtistWorkInfo> artistWorkInfos)
        {
            foreach (var entityBatch in artistWorkInfos.Select(CreateTableEntity).Batch(50))
            {
                var actions = entityBatch.Select(entity =>
                    new TableTransactionAction(TableTransactionActionType.UpsertReplace, entity));
                await _cacheTable.SubmitTransactionAsync(actions);
            }
        }

        public bool TryGetArtistWorkInfo(int artistWorkId, out IArtistWorkInfo artistWorkInfo)
        {
            var response = _cacheTable.GetEntityIfExists<TableEntity>(PARTITION_KEY, artistWorkId.ToString());
            if (!response.HasValue)
            {
                artistWorkInfo = null;
                return false;
            }

            TableEntity entity = response.Value;
            artistWorkInfo = new ArtistWorkInfoEntity
            {
                Id = (int)entity[nameof(IArtistWorkInfo.Id)],
                Title = (string)entity[nameof(IArtistWorkInfo.Title)],
                ArtistId = (int)entity[nameof(IArtistWorkInfo.ArtistId)]
            };
            return true;
        }

        private static TableEntity CreateTableEntity(IArtistWorkInfo info)
        {
            return new TableEntity(PARTITION_KEY, info.Id.ToString())
            {
                [nameof(IArtistWorkInfo.Id)] = info.Id,
                [nameof(IArtistWorkInfo.Title)] = info.Title,
                [nameof(IArtistWorkInfo.ArtistId)] = info.ArtistId
            };
        }

        private sealed class ArtistWorkInfoEntity : IArtistWorkInfo
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public int ArtistId { get; set; }
        }
    }
}
