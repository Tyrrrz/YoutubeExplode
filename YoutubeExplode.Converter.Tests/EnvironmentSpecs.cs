using System.IO;
using System.Threading.Tasks;
using AwesomeAssertions;
using PowerKit;
using YoutubeExplode.Converter.Tests.Utils;

namespace YoutubeExplode.Converter.Tests;

public class EnvironmentSpecs
{
    [Before(Test)]
    public async Task InitializeAsync() => await FFmpeg.InitializeAsync();

    [Test]
    public async Task I_can_download_a_video_with_custom_environment_variables_passed_to_FFmpeg()
    {
        // Arrange
        using var youtube = new YoutubeClient();

        using var dir = TempDirectory.Create();
        var filePath = Path.Combine(dir.Path, "video.mp4");

        var logFilePath = Path.Combine(dir.Path, "ffreport.log");

        // Act
        await youtube.Videos.DownloadAsync("9bZkp7q19f0", filePath, o =>
        {
            // FFREPORT file path must be relative to the current working directory
            var logFilePathFormatted = Path.GetRelativePath(
                    Directory.GetCurrentDirectory(),
                    logFilePath
                )
                .Replace('\\', '/');

            o.SetFFmpegPath(FFmpeg.FilePath)
                .SetEnvironmentVariable("FFREPORT", $"file={logFilePathFormatted}:level=32");
        });

        // Assert
        File.Exists(logFilePath).Should().BeTrue();

        TestContext.Current.OutputWriter.WriteLine(await File.ReadAllTextAsync(logFilePath));
    }
}
