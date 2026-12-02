using System.Net.Http.Headers;

namespace PaaPindenBlazor.Services.AuthServices
{
    // Sætter "Authorization: Bearer <token>" på alle kald, når brugeren er logget ind.
    public class AuthHeaderHandler : DelegatingHandler
    {
        private readonly SessionService _sessionService;

        public AuthHeaderHandler(SessionService sessionService)
        {
            _sessionService = sessionService;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (_sessionService.AccessToken is not null)
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _sessionService.AccessToken);

            return base.SendAsync(request, cancellationToken);
        }
    }
}
