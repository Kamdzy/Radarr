using System;
using NLog;
using NzbDrone.Common.Disk;
using NzbDrone.Common.Http;

namespace NzbDrone.Core.MediaCover
{
    public interface ICoverExistsSpecification
    {
        bool AlreadyExists(string url, string path);
        void SetDownloaded(string url, string path);
    }

    public class CoverAlreadyExistsSpecification : ICoverExistsSpecification
    {
        // An address there always names the same picture, but its servers hold copies of different sizes,
        // so the size does not tell whether the picture changed. The address it was downloaded from does.
        private const string FixedAddressHost = "https://image.tmdb.org/";

        private readonly IDiskProvider _diskProvider;
        private readonly IHttpClient _httpClient;
        private readonly Logger _logger;

        public CoverAlreadyExistsSpecification(IDiskProvider diskProvider, IHttpClient httpClient, Logger logger)
        {
            _diskProvider = diskProvider;
            _httpClient = httpClient;
            _logger = logger;
        }

        public bool AlreadyExists(string url, string path)
        {
            if (!_diskProvider.FileExists(path))
            {
                return false;
            }

            if (HasFixedAddress(url) && IsDownloadedFrom(url, path))
            {
                return true;
            }

            var headers = _httpClient.Head(new HttpRequest(url)).Headers;
            var fileSize = _diskProvider.GetFileSize(path);
            var alreadyExists = fileSize == headers.ContentLength;

            if (alreadyExists)
            {
                SetDownloaded(url, path);
            }

            return alreadyExists;
        }

        public void SetDownloaded(string url, string path)
        {
            if (HasFixedAddress(url))
            {
                _diskProvider.WriteAllText(GetAddressPath(path), url);
            }
        }

        private bool IsDownloadedFrom(string url, string path)
        {
            var addressPath = GetAddressPath(path);

            return _diskProvider.FileExists(addressPath) &&
                   _diskProvider.ReadAllText(addressPath) == url &&
                   _diskProvider.GetFileSize(path) > 0;
        }

        private static bool HasFixedAddress(string url)
        {
            return url != null && url.StartsWith(FixedAddressHost, StringComparison.OrdinalIgnoreCase);
        }

        private static string GetAddressPath(string path)
        {
            return path + ".url";
        }
    }
}
