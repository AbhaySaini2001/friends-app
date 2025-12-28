namespace PostService.Application.Post.DTOs
{
    public class PostDto
    {
        public string Id { get; set; }
        public string Caption { get; set; }
        public List<string> Hashtags { get; set; }
        public List<string> MediaUrls { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
