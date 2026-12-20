using System;
using NzbDrone.Common.Http;
using NzbDrone.Core.Configuration;

namespace NzbDrone.Core.MetadataSource
{
    public interface IMetadataRequestBuilder
    {
        IHttpRequestBuilderFactory GetRequestBuilder();
    }

    public class MetadataRequestBuilder : IMetadataRequestBuilder
    {
        private readonly IConfigService _configService;

        public MetadataRequestBuilder(IConfigService configService)
        {
            _configService = configService;
        }

        public IHttpRequestBuilderFactory GetRequestBuilder()
        {
            var source = _configService.MetadataSource;
            if (string.IsNullOrWhiteSpace(source))
            {
                source = Environment.GetEnvironmentVariable("LIDARR_METADATA_URL");
            }

            source = string.IsNullOrWhiteSpace(source) ? "http://lmd:5001" : source.Trim().TrimEnd('/');
            if (!Uri.TryCreate(source, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
                uri.UserInfo.Length != 0 || uri.Query.Length != 0 || uri.Fragment.Length != 0)
            {
                throw new InvalidOperationException("Use an HTTP or HTTPS metadata base URL without credentials, query or fragment.");
            }

            return new HttpRequestBuilder(source + "/{route}").KeepAlive().CreateFactory();
        }
    }
}
