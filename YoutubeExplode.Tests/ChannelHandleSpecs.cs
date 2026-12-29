using System;
using AwesomeAssertions;
using YoutubeExplode.Channels;

namespace YoutubeExplode.Tests;

public class ChannelHandleSpecs
{
    [Test]
    [Arguments("BeauMiles")]
    [Arguments("a-z.0_9")]
    public void I_can_parse_a_channel_handle_from_a_handle_string(string channelHandle)
    {
        // Act
        var parsed = ChannelHandle.Parse(channelHandle);

        // Assert
        parsed.Value.Should().Be(channelHandle);
    }

    [Test]
    [Arguments("https://youtube.com/@BeauMiles", "BeauMiles")]
    [Arguments("https://youtube.com/@a-z.0_9", "a-z.0_9")]
    public void I_can_parse_a_channel_handle_from_a_URL_string(
        string channelUrl,
        string expectedChannelHandle
    )
    {
        // Act
        var parsed = ChannelHandle.Parse(channelUrl);

        // Assert
        parsed.Value.Should().Be(expectedChannelHandle);
    }

    [Test]
    [Arguments("")]
    [Arguments("foo bar")]
    [Arguments("https://youtube.com/")]
    [Arguments("https://youtube.com/@")]
    [Arguments("https://youtube.com@BeauMiles")]
    [Arguments("https://youtube.com/@=BeauMiles")]
    [Arguments("https://youtube.com/@BeauMile$")]
    [Arguments("https://youtube.com/@Beau+Miles")]
    [Arguments("https://youtube.com/?@BeauMiles")]
    public void I_can_try_to_parse_a_channel_handle_and_get_an_error_if_the_input_string_is_invalid(
        string channelHandleOrUrl
    )
    {
        // Act
        var act = () => ChannelHandle.Parse(channelHandleOrUrl);

        // Assert
        act.Should().ThrowExactly<ArgumentException>();
    }
}
