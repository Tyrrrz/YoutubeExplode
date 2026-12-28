using System;
using AwesomeAssertions;
using YoutubeExplode.Channels;

namespace YoutubeExplode.Tests;

public class ChannelIdSpecs
{
    [Test]
    [Arguments("UCEnBXANsKmyj2r9xVyKoDiQ")]
    [Arguments("UC46807r_RiRjH8IU-h_DrDQ")]
    public void I_can_parse_a_channel_ID_from_an_ID_string(string channelId)
    {
        // Act
        var parsed = ChannelId.Parse(channelId);

        // Assert
        parsed.Value.Should().Be(channelId);
    }

    [Test]
    [Arguments("https://youtube.com/channel/UC3xnGqlcL3y-GXz5N3wiTJQ", "UC3xnGqlcL3y-GXz5N3wiTJQ")]
    [Arguments("https://youtube.com/channel/UCkQO3QsgTpNTsOw6ujimT5Q", "UCkQO3QsgTpNTsOw6ujimT5Q")]
    [Arguments("https://youtube.com/channel/UCQtjJDOYluum87LA4sI6xcg", "UCQtjJDOYluum87LA4sI6xcg")]
    public void I_can_parse_a_channel_ID_from_a_URL_string(
        string channelUrl,
        string expectedChannelId
    )
    {
        // Act
        var parsed = ChannelId.Parse(channelUrl);

        // Assert
        parsed.Value.Should().Be(expectedChannelId);
    }

    [Test]
    [Arguments("")]
    [Arguments("UC3xnGqlcL3y-GXz5N3wiTJ")]
    [Arguments("UC3xnGqlcL y-GXz5N3wiTJQ")]
    [Arguments("https://youtube.com/?channel=UCUC3xnGqlcL3y-GXz5N3wiTJQ")]
    [Arguments("https://youtube.com/channel/asd")]
    [Arguments("https://youtube.com/")]
    public void I_can_try_to_parse_a_channel_ID_and_get_an_error_if_the_input_string_is_invalid(
        string channelIdOrUrl
    )
    {
        // Act
        var act = () => ChannelId.Parse(channelIdOrUrl);

        // Assert
        act.Should().ThrowExactly<ArgumentException>();
    }
}
