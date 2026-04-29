
using Microsoft.Extensions.Options;

using MongoDB.Driver;

public class MongoStatisticsRepository : IStatisticsRepository
{
    private readonly IMongoCollection<ServerStatistics> _collection;

    public MongoStatisticsRepository(IOptions<MongoDbConfig> options)
    {
        var config = options.Value;

        var client = new MongoClient(config.ConnectionString);
        var database = client.GetDatabase(config.DatabaseName);
        _collection = database.GetCollection<ServerStatistics>(config.CollectionName);
    }

    public Task InsertAsync(ServerStatistics stats, CancellationToken cancellationToken = default)
    {
        return _collection.InsertOneAsync(stats, cancellationToken: cancellationToken);
    }
}