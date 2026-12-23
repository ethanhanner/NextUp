namespace API.Interfaces
{
    public interface IIgdbTokenService
    {
        Task<string> GetAccessTokenAsync();
        void InvalidateToken();
    }
}
