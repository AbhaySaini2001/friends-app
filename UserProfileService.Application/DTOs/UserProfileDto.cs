namespace UserProfileService.Application.DTOs
{
    public class UserProfileDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; }
        public string Bio { get; set; }
        public string? ProfileImageUrl { get; set; }
        public Dictionary<string, object> CustomFields { get; set; } = new();
    }
}
