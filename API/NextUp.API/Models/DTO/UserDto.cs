namespace NextUp.API.Models.DTO
{
    public class UserDto
    {
        public required string Id { get; set; }
        public required string UserName { get; set; }
        public required string DisplayName { get; set; }
        public string? ImageUrl { get; set; }
        public required string Token { get; set; }
    }
}
