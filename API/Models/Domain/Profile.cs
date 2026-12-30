using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace API.Models.Domain
{
    public class Profile
    {
        public string Id { get; set; } = null!;
        public string? Description { get; set; }
        public bool HasAddedFirstGame { get; set; } = false;
        public DateTime CreatedDate { get; set; }
        public int? ProfileImageId { get; set; }
        public Image? ProfileImage { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(Id))]
        public AppUser User { get; set; } = null!;
    }
}
