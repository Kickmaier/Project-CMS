using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace MyCMS.Infrastructure.Services
{
    public class CookieHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CookieHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (_httpContextAccessor.HttpContext != null)
            {
                if (_httpContextAccessor.HttpContext.Request.Cookies.TryGetValue("MyCMSAuthentication", out var myCookie))
                {
                    request.Headers.Add("Cookie", $"MyCMSAuthentication={myCookie}");
                }
            }
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
