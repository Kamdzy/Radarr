using System;
using FluentAssertions;
using NUnit.Framework;
using NzbDrone.Common.Cloud;

namespace NzbDrone.Common.Test.Cloud
{
    [TestFixture]
    [NonParallelizable]
    public class RadarrCloudRequestBuilderFixture
    {
        private string _before;

        [SetUp]
        public void Setup()
        {
            _before = Environment.GetEnvironmentVariable(RadarrCloudRequestBuilder.MetadataUrlVariable);
        }

        [TearDown]
        public void TearDown()
        {
            Environment.SetEnvironmentVariable(RadarrCloudRequestBuilder.MetadataUrlVariable, _before);
        }

        [TestCase("http://metadata.local:1234/v1")]
        [TestCase(" http://metadata.local:1234/v1/ ")]
        public void should_use_the_metadata_server_from_the_setting(string url)
        {
            Environment.SetEnvironmentVariable(RadarrCloudRequestBuilder.MetadataUrlVariable, url);

            var subject = new RadarrCloudRequestBuilder();

            subject.RadarrMetadata.Create().SetSegment("route", "movie").Build().Url.FullUri
                   .Should().Be("http://metadata.local:1234/v1/metadata/movie");
            subject.TMDB.Create().SetSegment("api", "3").SetSegment("route", "movie").SetSegment("id", "5").SetSegment("secondaryRoute", "/x").Build().Url.FullUri
                   .Should().Be("http://metadata.local:1234/v1/tmdb/3/movie/5/x");
        }

        [TestCase(null)]
        [TestCase(" ")]
        public void should_not_ask_any_real_server_without_the_setting(string url)
        {
            Environment.SetEnvironmentVariable(RadarrCloudRequestBuilder.MetadataUrlVariable, url);

            new RadarrCloudRequestBuilder().RadarrMetadata.Create().SetSegment("route", "movie").Build().Url.FullUri
                .Should().Be("http://radarr-metadata-url-is-not-set.invalid/metadata/movie");
        }
    }
}
