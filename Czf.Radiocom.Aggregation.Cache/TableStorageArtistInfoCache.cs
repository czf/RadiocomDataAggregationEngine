using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure.Data.Tables;
using Czf.Radiocom.Aggregation.Contracts;

namespace Czf.Radiocom.Aggregation.Cache
{
    public class TableStorageArtistInfoCache : IArtistInfoCache
    {
        private const string TABLE_NAME = "ArtistInfoCache";
        private const string PARTITION_KEY = "KISW";
        private readonly TableClient _cacheTable;

        public TableStorageArtistInfoCache(string connectionString)
        {
            _cacheTable = new TableClient(connectionString, TABLE_NAME);
            _cacheTable.CreateIfNotExists();
        }

        public async Task StoreArtistInfosAsync(IEnumerable<IArtistInfo> artistInfos)
        {
            foreach (var entityBatch in artistInfos.Select(CreateTableEntity).Batch(50))
            {
                var actions = entityBatch.Select(entity =>
                    new TableTransactionAction(TableTransactionActionType.UpsertReplace, entity));
                await _cacheTable.SubmitTransactionAsync(actions);
            }
        }

        public bool TryGetArtistInfo(int artistId, out IArtistInfo artistInfo)
        {
            var response = _cacheTable.GetEntityIfExists<TableEntity>(PARTITION_KEY, artistId.ToString());
            if (!response.HasValue)
            {
                artistInfo = null;
                return false;
            }

            artistInfo = new ArtistInfoEntity
            {
                Id = (int)response.Value[nameof(IArtistInfo.Id)],
                Name = (string)response.Value[nameof(IArtistInfo.Name)]
            };
            return true;
        }

        private static TableEntity CreateTableEntity(IArtistInfo info)
        {
            return new TableEntity(PARTITION_KEY, info.Id.ToString())
            {
                [nameof(IArtistInfo.Id)] = info.Id,
                [nameof(IArtistInfo.Name)] = info.Name
            };
        }

        private sealed class ArtistInfoEntity : IArtistInfo
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
    }
}
