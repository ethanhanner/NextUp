using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace NextUp.API.Models.Domain
{
    public class UserProfile
    {
        public string Id { get; set; } = null!;
        public required string DisplayName { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime LastActiveDate { get; set; } = DateTime.UtcNow;
        public int? ProfileImageId { get; set; }
        public Image? ProfileImage { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(Id))]
        public AppUser User { get; set; } = null!;
    }
}
