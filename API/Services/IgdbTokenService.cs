using API.Interfaces;
using API.Models.Configuration;
using API.Models.DTO.Igdb;
using Microsoft.Extensions.Options;

namespace API.Services
{
    public class IgdbTokenService : IIgdbTokenService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IgdbApiSettings _apiSettings;

        private string? _accessToken;
        private DateTime _expiresAtUtc;

        private readonly SemaphoreSlim _refreshLock = new(1, 1);

        public IgdbTokenService(IHttpClientFactory httpClientFactory, IOptions<IgdbApiSettings> apiSettings)
        {
            _httpClientFactory = httpClientFactory;
            _apiSettings = apiSettings.Value;
        }

        public async Task<string> GetAccessTokenAsync()
        {
            if (TokenIsValid())
            {
                return _accessToken!;
            }

            await _refreshLock.WaitAsync();

            try
            {
                if (TokenIsValid())
                {
                    return _accessToken!;
                }

                await RefreshTokenInternalAsync();

                return _accessToken!;
            }
            finally
            {
                _refreshLock.Release();
            }
        }

        public void InvalidateToken()
        {
            _accessToken = null;
            _expiresAtUtc = DateTime.MinValue;
        }

        private bool TokenIsValid()
        {
            return !string.IsNullOrWhiteSpace(_accessToken) && DateTime.UtcNow < _expiresAtUtc;
        }

        private async Task RefreshTokenInternalAsync()
        {
            var client = _httpClientFactory.CreateClient();

            var request = new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = _apiSettings.ClientId,
                ["client_secret"] = _apiSettings.ClientSecret
            };

            var response = await client.PostAsync(_apiSettings.TokenUrl, new FormUrlEncodedContent(request));
            response.EnsureSuccessStatusCode();

            var tokenResponse = await response.Content.ReadFromJsonAsync<IgdbTokenResponseDto>();
            if (tokenResponse is null)
            {
                throw new InvalidOperationException("Token endpoint returned an invalid response.");
            }

            _accessToken = tokenResponse.AccessToken;
            // Refresh 5 minutes early
            _expiresAtUtc = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn).AddMinutes(-5);
        }
    }
}
