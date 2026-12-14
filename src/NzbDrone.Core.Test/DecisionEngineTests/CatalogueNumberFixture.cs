using FluentAssertions;
using NUnit.Framework;
using NzbDrone.Core.DecisionEngine;

namespace NzbDrone.Core.Test.DecisionEngineTests
{
    [TestFixture]
    public class CatalogueNumberFixture
    {
        [TestCase("ABC-135", "site1234.com-0427abc135-h264")]
        [TestCase("ABCD-107", "abcd00107pl")]
        [TestCase("ABCD-21327", "site1234.com-1009abcd21327-h264")]
        [TestCase("ABCD-007", "site1234.com-0310abcd007-h264")]
        [TestCase("ABCD-410", "[HD/720p] ABCD-410 Some Release Title")]
        public void names_should_find_the_number_glued_to_its_neighbours(string movieTitle, string releaseTitle)
        {
            CatalogueNumber.Names(movieTitle, releaseTitle).Should().BeTrue();
        }

        [TestCase("ABCDE-0035", "ab0122")]
        [TestCase("ABCD-039", "XYZ 3900000")]
        [TestCase("ABCD-057", "WXYZ207-212-somename-R1MP4")]
        [TestCase("ABCD-019", "[Group] Some Show - 01 (DVD 720x480 h264)")]
        public void names_should_not_match_a_release_of_something_else(string movieTitle, string releaseTitle)
        {
            CatalogueNumber.Names(movieTitle, releaseTitle).Should().BeFalse();
        }

        [TestCase("ABC-135", "Some Release Title hevc10bit 1080p")]
        [TestCase("ABC-135", "Some.Release.Title.x265.10bit-GRP")]
        public void contradicts_should_not_read_codec_tags_as_catalogue_numbers(string movieTitle, string releaseTitle)
        {
            CatalogueNumber.Contradicts(movieTitle, releaseTitle).Should().BeFalse();
        }
    }
}
