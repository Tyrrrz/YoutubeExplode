using System;
using AwesomeAssertions;
using YoutubeExplode.Channels;

namespace YoutubeExplode.Tests;

public class UserNameSpecs
{
    [Test]
    [Arguments("TheTyrrr")]
    [Arguments("KannibalenRecords")]
    [Arguments("JClayton1994")]
    public void I_can_parse_a_user_name_from_a_user_name_string(string userName)
    {
        // Act
        var parsed = UserName.Parse(userName);

        // Assert
        parsed.Value.Should().Be(userName);
    }

    [Test]
    [Arguments("https://youtube.com/user/ProZD", "ProZD")]
    [Arguments("https://youtube.com/user/TheTyrrr", "TheTyrrr")]
    public void I_can_parse_a_user_name_from_a_URL_string(string userUrl, string expectedUserName)
    {
        // Act
        var parsed = UserName.Parse(userUrl);

        // Assert
        parsed.Value.Should().Be(expectedUserName);
    }

    [Test]
    [Arguments("")]
    [Arguments("The_Tyrrr")]
    [Arguments("0123456789ABCDEFGHIJK")]
    [Arguments("A1B2C3-")]
    [Arguments("=0123456789ABCDEF")]
    [Arguments("https://youtube.com/user/P_roZD")]
    [Arguments("https://example.com/user/ProZD")]
    public void I_can_try_to_parse_a_user_name_and_get_an_error_if_the_input_string_is_invalid(
        string userName
    )
    {
        // Act
        var act = () => UserName.Parse(userName);

        // Assert
        act.Should().ThrowExactly<ArgumentException>();
    }
}
