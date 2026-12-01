using System.Threading;
using System.Threading.Tasks;
using CliFx.Binding;
using CliFx.Infrastructure;
using YoutubeExplode.Channels;
using YoutubeExplode.Cli.Commands.Base;

namespace YoutubeExplode.Cli.Commands.Channels;

[Command("channel get", Description = "Gets the metadata of a channel.")]
public partial class ChannelGetCommand : CommandBase
{
    [CommandParameter(0, Description = "Channel ID, user name, slug, handle, or URL.")]
    public required string ChannelIdOrUrl { get; set; }

    protected override async ValueTask ExecuteAsync(
        IConsole console,
        YoutubeClient youtube,
        CancellationToken cancellationToken
    ) =>
        await WriteJsonAsync(
            console,
            await youtube.Channels.GetAsync(ChannelIdOrUrl, cancellationToken)
        );
}
