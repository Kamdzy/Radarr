using System;
using NzbDrone.Common.Http;

namespace NzbDrone.Common.Cloud
{
    public interface IRadarrCloudRequestBuilder
    {
        IHttpRequestBuilderFactory Services { get; }
        IHttpRequestBuilderFactory TMDB { get; }
        IHttpRequestBuilderFactory RadarrMetadata { get; }
    }

    public class RadarrCloudRequestBuilder : IRadarrCloudRequestBuilder
    {
        public const string MetadataUrlVariable = "RADARR_METADATA_URL";

        // Without the setting requests fail and leave the movies as they are, rather than ask another
        // server that knows different movies by the same ids.
        private const string MissingMetadataUrl = "http://radarr-metadata-url-is-not-set.invalid";

        public RadarrCloudRequestBuilder()
        {
            var metadataUrl = Environment.GetEnvironmentVariable(MetadataUrlVariable)?.Trim().TrimEnd('/');

            if (string.IsNullOrEmpty(metadataUrl))
            {
                metadataUrl = MissingMetadataUrl;
            }

            Services = new HttpRequestBuilder("https://radarr.servarr.com/v1/")
                .CreateFactory();

            TMDB = new HttpRequestBuilder(metadataUrl + "/tmdb/{api}/{route}/{id}{secondaryRoute}")
                .SetHeader("Authorization", $"Bearer {AuthToken}")
                .SetTimeout(TimeSpan.FromMinutes(30))
                .CreateFactory();

            RadarrMetadata = new HttpRequestBuilder(metadataUrl + "/metadata/{route}")
                .SetTimeout(TimeSpan.FromMinutes(30))
                .CreateFactory();
        }

        public IHttpRequestBuilderFactory Services { get; private set; }
        public IHttpRequestBuilderFactory TMDB { get; private set; }
        public IHttpRequestBuilderFactory RadarrMetadata { get; private set; }

        public string AuthToken => "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJhdWQiOiIxYTczNzMzMDE5NjFkMDNmOTdmODUzYTg3NmRkMTIxMiIsInN1YiI6IjU4NjRmNTkyYzNhMzY4MGFiNjAxNzUzNCIsInNjb3BlcyI6WyJhcGlfcmVhZCJdLCJ2ZXJzaW9uIjoxfQ.gh1BwogCCKOda6xj9FRMgAAj_RYKMMPC3oNlcBtlmwk";
    }
}
