using API.Interfaces;
using System.Net;
using System.Net.Http.Headers;

namespace API.Common.Handlers
{
    public class AccessTokenHandler : DelegatingHandler
    {
        private readonly IIgdbTokenService _igdbTokenService;

        public AccessTokenHandler(IIgdbTokenService igdbTokenService)
        {
            _igdbTokenService = igdbTokenService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var retryRequest = await CloneRequestAsync(request);
            await AddTokenAsync(request);

            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode != HttpStatusCode.Unauthorized)
            {
                return response;
            }

            response.Dispose();
            _igdbTokenService.InvalidateToken();

            await AddTokenAsync(retryRequest);

            return await base.SendAsync(retryRequest, cancellationToken);
        }

        private async Task AddTokenAsync(HttpRequestMessage request)
        {
            var token = await _igdbTokenService.GetAccessTokenAsync();

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        private static async Task<HttpRequestMessage> CloneRequestAsync(HttpRequestMessage request)
        {
            var clone = new HttpRequestMessage(request.Method, request.RequestUri);
            clone.Version = request.Version;

            foreach (var header in request.Headers)
            {
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            if (request.Content is not null)
            {
                var ms = new MemoryStream();
                await request.Content.CopyToAsync(ms);
                ms.Position = 0;
                clone.Content = new StreamContent(ms);

                foreach (var header in request.Content.Headers)
                {
                    clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            return clone;
        }
    }
}
