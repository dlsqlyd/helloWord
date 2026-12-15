using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DH.NetworkProbe.CustomHttpHandler
{
    public class CustomDnsHandler : HttpClientHandler
    {
        private Func<string, string> dnsResolver;
        
        public CustomDnsHandler(Func<string, string> resolver)
        {
            dnsResolver = resolver ?? throw new Exception("Null dns resolver");
        }
        
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var host = request.RequestUri.Host;
            var builder = new UriBuilder(request.RequestUri);
            builder.Host = dnsResolver.Invoke(host);
            request.RequestUri = builder.Uri;
            request.Headers.Host = host;
            return base.SendAsync(request, cancellationToken);
        }
    }
}