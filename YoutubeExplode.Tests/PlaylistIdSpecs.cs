using System;
using AwesomeAssertions;
using YoutubeExplode.Playlists;

namespace YoutubeExplode.Tests;

public class PlaylistIdSpecs
{
    [Test]
    [Arguments("WL")]
    [Arguments("LL")]
    [Arguments("RDMM")]
    [Arguments("PL601B2E69B03FAB9D")]
    [Arguments("PLI5YfMzCfRtZ8eV576YoY3vIYrHjyVm_e")]
    [Arguments("PLWwAypAcFRgKFlxtLbn_u14zddtDJj3mk")]
    [Arguments("OLAK5uy_mtOdjCW76nDvf5yOzgcAVMYpJ5gcW5uKU")]
    [Arguments("RD1hu8-y6fKg0")]
    [Arguments("RDMMU-ty-2B02VY")]
    [Arguments("RDCLAK5uy_lf8okgl2ygD075nhnJVjlfhwp8NsUgEbs")]
    [Arguments("ULl6WWX-BgIiE")]
    [Arguments("UUTMt7iMWa7jy0fNXIktwyLA")]
    [Arguments("OLAK5uy_lLeonUugocG5J0EUAEDmbskX4emejKwcM")]
    [Arguments("FLEnBXANsKmyj2r9xVyKoDiQ")]
    public void I_can_parse_a_playlist_ID_from_an_ID_string(string playlistId)
    {
        // Act
        var parsed = PlaylistId.Parse(playlistId);

        // Assert
        parsed.Value.Should().Be(playlistId);
    }

    [Test]
    [Arguments(
        "https://youtube.com/playlist?list=PLOU2XLYxmsIJGErt5rrCqaSGTMyyqNt2H",
        "PLOU2XLYxmsIJGErt5rrCqaSGTMyyqNt2H"
    )]
    [Arguments(
        "https://youtube.com/watch?v=b8m9zhNAgKs&list=PL9tY0BWXOZFuFEG_GtOBZ8-8wbkH-NVAr",
        "PL9tY0BWXOZFuFEG_GtOBZ8-8wbkH-NVAr"
    )]
    [Arguments(
        "https://youtu.be/b8m9zhNAgKs/?list=PL9tY0BWXOZFuFEG_GtOBZ8-8wbkH-NVAr",
        "PL9tY0BWXOZFuFEG_GtOBZ8-8wbkH-NVAr"
    )]
    [Arguments(
        "https://youtu.be/b8m9zhNAgKs?list=PL9tY0BWXOZFuFEG_GtOBZ8-8wbkH-NVAr",
        "PL9tY0BWXOZFuFEG_GtOBZ8-8wbkH-NVAr"
    )]
    [Arguments(
        "https://youtube.com/embed/b8m9zhNAgKs/?list=PL9tY0BWXOZFuFEG_GtOBZ8-8wbkH-NVAr",
        "PL9tY0BWXOZFuFEG_GtOBZ8-8wbkH-NVAr"
    )]
    [Arguments(
        "https://youtube.com/watch?v=x2ZRoWQ0grU&list=RDEMNJhLy4rECJ_fG8NL-joqsg",
        "RDEMNJhLy4rECJ_fG8NL-joqsg"
    )]
    public void I_can_parse_a_playlist_ID_from_a_URL_string(
        string playlistUrl,
        string expectedPlaylistId
    )
    {
        // Act
        var parsed = PlaylistId.Parse(playlistUrl);

        // Assert
        parsed.Value.Should().Be(expectedPlaylistId);
    }

    [Test]
    [Arguments("")]
    [Arguments("PLm_3vnTS-pvmZFuF L1Pyhqf8kTTYVKjW")]
    [Arguments("PLm_3vnTS-pvmZFuF3L=Pyhqf8kTTYVKjW")]
    [Arguments("https://youtube.com/playlist?lisp=PLOU2XLYxmsIJGErt5rrCqaSGTMyyqNt2H")]
    [Arguments("https://youtube.com/")]
    [Arguments("https://youtu.be/b8m9zhNAgKs&list=PL9tY0BWXOZFuFEG_GtOBZ8-8wbkH-NVAr")]
    public void I_can_try_to_parse_a_playlist_ID_and_get_an_error_if_the_input_string_is_invalid(
        string playlistIdOrUrl
    )
    {
        // Act
        var act = () => PlaylistId.Parse(playlistIdOrUrl);

        // Assert
        act.Should().ThrowExactly<ArgumentException>();
    }
}
