using MongoDB.Driver;
using PostService.Domain.Entities;
using PostService.Infrastructure.Database.Config;

namespace PostService.Infrastructure.Database
{
    public class PostDbContext
    {
        private readonly IMongoDatabase _database;

        public PostDbContext(MongoSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            _database = client.GetDatabase(settings.DatabaseName);
        }
        public IMongoCollection<UserPost> UserPosts => _database.GetCollection<UserPost>("UserPosts");
    }

}
