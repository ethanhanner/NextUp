namespace API.Models.DTO.Auth
{
    public class UserDto
    {
        public required string Id { get; set; }
        public required string UserName { get; set; }
        public string? Description { get; set; }
        public bool HasAddedFirstGame { get; set; }
        public string? ImageUrl { get; set; }
        public required string Token { get; set; }
    }
}
