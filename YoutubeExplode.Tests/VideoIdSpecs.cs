using System;
using AwesomeAssertions;
using YoutubeExplode.Videos;

namespace YoutubeExplode.Tests;

public class VideoIdSpecs
{
    [Test]
    [Arguments("9bZkp7q19f0")]
    [Arguments("_kmeFXjjGfk")]
    [Arguments("AI7ULzgf8RU")]
    public void I_can_parse_a_video_ID_from_an_ID_string(string videoId)
    {
        // Act
        var parsed = VideoId.Parse(videoId);

        // Assert
        parsed.Value.Should().Be(videoId);
    }

    [Test]
    [Arguments("https://youtube.com/watch?v=yIVRs6YSbOM", "yIVRs6YSbOM")]
    [Arguments("https://youtu.be/watch?v=Fcds0_MrgNU", "Fcds0_MrgNU")]
    [Arguments("https://youtu.be/yIVRs6YSbOM", "yIVRs6YSbOM")]
    [Arguments("https://youtube.com/embed/yIVRs6YSbOM", "yIVRs6YSbOM")]
    [Arguments("https://youtube.com//embed//yIVRs6YSbOM", "yIVRs6YSbOM")]
    [Arguments("https://youtube.com/shorts/sKL1vjP0tIo", "sKL1vjP0tIo")]
    [Arguments("https://youtube.com/live/jfKfPfyJRdk", "jfKfPfyJRdk")]
    [Arguments("HTTPS://m.YouTube.co.uk/watch?feature=share&v=yIVRs6YSbOM#t=10", "yIVRs6YSbOM")]
    public void I_can_parse_a_video_ID_from_a_URL_string(string videoUrl, string expectedVideoId)
    {
        // Act
        var parsed = VideoId.Parse(videoUrl);

        // Assert
        parsed.Value.Should().Be(expectedVideoId);
    }

    [Test]
    [Arguments("")]
    [Arguments("pI2I2zqzeK")]
    [Arguments("pI2I2z zeKg")]
    [Arguments("https://youtube.com/xxx?v=pI2I2zqzeKg")]
    [Arguments("https://youtu.be/watch?v=xxx")]
    [Arguments("https://youtube.com/embed/")]
    [Arguments("https://youtube.com/live/")]
    [Arguments("youtube.com/watch?v=yIVRs6YSbOM")]
    [Arguments("//youtube.com/watch?v=yIVRs6YSbOM")]
    [Arguments("ftp://youtube.com/watch?v=yIVRs6YSbOM")]
    [Arguments("https://notyoutube.com/watch?v=yIVRs6YSbOM")]
    [Arguments("https://example.com/?url=youtube.com/watch?v=yIVRs6YSbOM")]
    public void I_can_try_to_parse_a_video_ID_and_get_an_error_if_the_input_string_is_invalid(
        string videoId
    )
    {
        // Act
        var act = () => VideoId.Parse(videoId);

        // Assert
        act.Should().ThrowExactly<ArgumentException>();
    }
}
