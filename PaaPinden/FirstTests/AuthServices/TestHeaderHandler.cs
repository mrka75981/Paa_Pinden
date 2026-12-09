using PaaPindenBlazor.Services;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace Tests.AuthServices
{
    public class TestHeaderHandler : DelegatingHandler
    {
        public static string? AccessToken;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (AccessToken != null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}
