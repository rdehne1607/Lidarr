using FluentAssertions;
using NUnit.Framework;
using NzbDrone.Core.Configuration;
using NzbDrone.Core.MetadataSource;
using NzbDrone.Core.Test.Framework;

namespace NzbDrone.Core.Test.MetadataSource
{
    [TestFixture]
    public class MetadataRequestBuilderFixture : CoreTest<MetadataRequestBuilder>
    {
        [SetUp]
        public void Setup()
        {
            Mocker.GetMock<IConfigService>()
                .Setup(s => s.MetadataSource)
                .Returns("");
        }

        [TestCase("http://lmd:5001/", "http://lmd:5001/artist/abc")]
        [TestCase("https://example.org/metadata///", "https://example.org/metadata/artist/abc")]
        public void should_use_self_hosted_api_root(string source, string expected)
        {
            Mocker.GetMock<IConfigService>().Setup(s => s.MetadataSource).Returns(source);
            Subject.GetRequestBuilder().Create().SetSegment("route", "artist/abc").Build().Url.ToString().Should().Be(expected);
        }

        [TestCase("file:///tmp/metadata")]
        [TestCase("https://user:password@example.org")]
        [TestCase("https://example.org?q=secret")]
        public void should_reject_invalid_metadata_bases(string source)
        {
            Mocker.GetMock<IConfigService>().Setup(s => s.MetadataSource).Returns(source);
            Assert.Throws<System.InvalidOperationException>(() => Subject.GetRequestBuilder());
        }

        private void WithCustomProvider()
        {
            Mocker.GetMock<IConfigService>()
                .Setup(s => s.MetadataSource)
                .Returns("http://my-server/api/testing/");
        }

        [TestCase]
        public void should_use_user_definied_if_not_blank()
        {
            WithCustomProvider();

            var details = Subject.GetRequestBuilder().Create();

            details.BaseUrl.ToString().Should().Contain("testing");
        }

        [TestCase]
        public void should_use_default_if_config_blank()
        {
            var details = Subject.GetRequestBuilder().Create();

            details.BaseUrl.ToString().Should().Contain("http://lmd:5001");
        }
    }
}
