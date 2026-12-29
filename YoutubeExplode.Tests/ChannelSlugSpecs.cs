using System;
using AwesomeAssertions;
using YoutubeExplode.Channels;

namespace YoutubeExplode.Tests;

public class ChannelSlugSpecs
{
    [Test]
    [Arguments("Tyrrrz")]
    [Arguments("BlenderFoundation")]
    public void I_can_parse_a_channel_slug_from_a_slug_string(string channelSlug)
    {
        // Act
        var parsed = ChannelSlug.Parse(channelSlug);

        // Assert
        parsed.Value.Should().Be(channelSlug);
    }

    [Test]
    [Arguments("https://youtube.com/c/Tyrrrz", "Tyrrrz")]
    [Arguments("https://youtube.com/c/BlenderFoundation", "BlenderFoundation")]
    [Arguments(
        "https://youtube.com/c/%D0%9C%D0%B5%D0%BB%D0%B0%D0%BD%D1%96%D1%8F%D0%9F%D0%BE%D0%B4%D0%BE%D0%BB%D1%8F%D0%BA",
        "МеланіяПодоляк"
    )]
    public void I_can_parse_a_channel_slug_from_a_URL_string(
        string channelUrl,
        string expectedChannelSlug
    )
    {
        // Act
        var parsed = ChannelSlug.Parse(channelUrl);

        // Assert
        parsed.Value.Should().Be(expectedChannelSlug);
    }

    [Test]
    [Arguments("")]
    [Arguments("foo bar")]
    [Arguments("https://youtube.com/?c=Tyrrrz")]
    [Arguments("https://youtube.com/channel/Tyrrrz")]
    [Arguments("https://youtube.com/")]
    public void I_can_try_to_parse_a_channel_slug_and_get_an_error_if_the_input_string_is_invalid(
        string channelSlugOrUrl
    )
    {
        // Act
        var act = () => ChannelSlug.Parse(channelSlugOrUrl);

        // Assert
        act.Should().ThrowExactly<ArgumentException>();
    }
}
