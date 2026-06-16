using System;
using System.Collections.Generic;
using System.Text;

namespace MyCMS.Infrastructure.Services
{
    public class ApiDownHandler : DelegatingHandler
    {
        private readonly NotificationService _notifier;

        public ApiDownHandler(NotificationService notifier) => _notifier = notifier;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            try { return await base.SendAsync(request, ct); }
            catch (HttpRequestException)
            {
                _notifier.NotifyError("API:et är nere. Data kan inte hämtas eller sparas.");
                
                return new HttpResponseMessage(System.Net.HttpStatusCode.ServiceUnavailable);
            }
        }
    }
    
}
