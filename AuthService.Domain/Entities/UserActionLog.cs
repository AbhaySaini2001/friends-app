using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthService.Domain.Entities
{
    [Table("UserActionLog")]
    public class UserActionLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid LogId { get; set; }

        [Required]
        public Guid Id { get; set; }

        [Required]
        public DateTime LoginTimestamp { get; set; }

        public DateTime? LogoutTimestamp { get; set; }

        [Required]
        [StringLength(45)]
        public string? IPAddress { get; set; }

        [StringLength(255)]
        public string? UserAgent { get; set; }

        [Required]
        [StringLength(20)]
        public string LoginStatus { get; set; } = "Failed";

        [StringLength(100)]
        public string? FailureReason { get; set; } = null;

        [StringLength(100)]
        public string? SessionId { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        // Navigation property to user
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
