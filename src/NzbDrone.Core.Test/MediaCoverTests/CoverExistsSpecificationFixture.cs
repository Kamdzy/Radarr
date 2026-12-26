using System.Net;
using FluentAssertions;
using Moq;
using NUnit.Framework;
using NzbDrone.Common.Disk;
using NzbDrone.Common.Http;
using NzbDrone.Core.MediaCover;
using NzbDrone.Core.Test.Framework;

namespace NzbDrone.Core.Test.MediaCoverTests
{
    [TestFixture]
    public class CoverAlreadyExistsSpecificationFixture : CoreTest<CoverAlreadyExistsSpecification>
    {
        private const string TmdbUrl = "https://image.tmdb.org/t/p/original/a.jpg";
        private const string CoverPath = "c:\\poster.jpg";

        private HttpResponse _httpResponse;

        [SetUp]
        public void Setup()
        {
            _httpResponse = new HttpResponse(null, new HttpHeader(), "", HttpStatusCode.OK);
            Mocker.GetMock<IDiskProvider>().Setup(c => c.GetFileSize(It.IsAny<string>())).Returns(100);
            Mocker.GetMock<IHttpClient>().Setup(c => c.Head(It.IsAny<HttpRequest>())).Returns(_httpResponse);
        }

        private void GivenFileExistsOnDisk()
        {
            Mocker.GetMock<IDiskProvider>().Setup(c => c.FileExists(It.IsAny<string>())).Returns(true);
        }

        private void GivenExistingFileSize(long bytes)
        {
            GivenFileExistsOnDisk();
            Mocker.GetMock<IDiskProvider>().Setup(c => c.GetFileSize(It.IsAny<string>())).Returns(bytes);
        }

        [Test]
        public void should_return_false_if_file_not_exists()
        {
            Subject.AlreadyExists("http://url", "c:\\file.exe").Should().BeFalse();
        }

        [Test]
        public void should_return_false_if_file_exists_but_diffrent_size()
        {
            GivenExistingFileSize(100);
            _httpResponse.Headers.ContentLength = 200;

            Subject.AlreadyExists("http://url", "c:\\file.exe").Should().BeFalse();
        }

        [Test]
        public void should_return_true_if_file_exists_and_same_size_and_not_corrupt()
        {
            GivenExistingFileSize(100);
            _httpResponse.Headers.ContentLength = 100;
            Subject.AlreadyExists("http://url", "c:\\file.exe").Should().BeTrue();
        }

        [Test]
        public void should_return_true_if_there_is_no_size_header_and_file_exist()
        {
            GivenExistingFileSize(100);
            Subject.AlreadyExists("http://url", "c:\\file.exe").Should().BeFalse();
        }

        private void GivenDownloadedFrom(string url)
        {
            GivenExistingFileSize(100);
            _httpResponse.Headers.ContentLength = 200;
            Mocker.GetMock<IDiskProvider>().Setup(c => c.ReadAllText(CoverPath + ".url")).Returns(url);
        }

        [Test]
        public void should_return_true_without_asking_the_server_if_downloaded_from_the_same_tmdb_address()
        {
            GivenDownloadedFrom(TmdbUrl);

            Subject.AlreadyExists(TmdbUrl, CoverPath).Should().BeTrue();

            Mocker.GetMock<IHttpClient>().Verify(c => c.Head(It.IsAny<HttpRequest>()), Times.Never());
        }

        [Test]
        public void should_return_false_if_downloaded_from_another_tmdb_address()
        {
            GivenDownloadedFrom("https://image.tmdb.org/t/p/original/b.jpg");

            Subject.AlreadyExists(TmdbUrl, CoverPath).Should().BeFalse();
        }

        [Test]
        public void should_return_false_if_downloaded_from_the_same_tmdb_address_but_empty()
        {
            GivenDownloadedFrom(TmdbUrl);
            GivenExistingFileSize(0);

            Subject.AlreadyExists(TmdbUrl, CoverPath).Should().BeFalse();
        }

        [Test]
        public void should_compare_the_size_for_the_same_address_of_another_server()
        {
            GivenDownloadedFrom("http://url");

            Subject.AlreadyExists("http://url", CoverPath).Should().BeFalse();
        }

        [Test]
        public void should_record_the_tmdb_address_of_a_cover_with_the_same_size()
        {
            Mocker.GetMock<IDiskProvider>().Setup(c => c.FileExists(CoverPath)).Returns(true);
            _httpResponse.Headers.ContentLength = 100;

            Subject.AlreadyExists(TmdbUrl, CoverPath).Should().BeTrue();

            Mocker.GetMock<IDiskProvider>().Verify(c => c.WriteAllText(CoverPath + ".url", TmdbUrl), Times.Once());
        }

        [Test]
        public void should_not_record_the_address_of_another_server()
        {
            Subject.SetDownloaded("http://url", CoverPath);

            Mocker.GetMock<IDiskProvider>().Verify(c => c.WriteAllText(It.IsAny<string>(), It.IsAny<string>()), Times.Never());
        }
    }
}
