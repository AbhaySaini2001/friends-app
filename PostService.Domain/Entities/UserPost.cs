using MongoDB.Bson.Serialization.Attributes;

namespace PostService.Domain.Entities
{
    public class UserPost
    {
        [BsonId]
        public string Id { get; set; }
        public string UserId { get; set; }
        public string Caption { get; set; }
        public List<string> Hashtags { get; set; } = new();
        public List<string> MediaUrls { get; set; } = new(); // Store S3/Blob/Local URLs
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
