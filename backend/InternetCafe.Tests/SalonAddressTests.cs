using InternetCafe.Api.Exceptions;
using InternetCafe.Api.Services;

namespace InternetCafe.Tests;

public class SalonAddressTests
{
    [Theory]
    [InlineData("http://localhost:5204", 5204)]
    [InlineData(" http://localhost:5204/ ", 5204)]
    public void ParsePort_AcceptsLocalhostAddress(string address, int expectedPort)
    {
        Assert.Equal(expectedPort, SalonAddress.ParsePort(address));
    }

    [Theory]
    [InlineData("https://localhost:5204")]
    [InlineData("http://192.168.1.10:5204")]
    [InlineData("http://example.com:5204")]
    [InlineData("http://localhost")]
    [InlineData("http://localhost:5204/panel")]
    [InlineData("http://localhost:80")]
    [InlineData("http://localhost:70000")]
    [InlineData("http://localhost:6000")]
    [InlineData("localhost:5204")]
    public void ParsePort_RejectsOtherAddresses(string address)
    {
        Assert.Throws<InvalidInputException>(() => SalonAddress.ParsePort(address));
    }

    [Fact]
    public void BuildComputerUrl_UsesSalonPortAndComputerId()
    {
        Assert.Equal("http://localhost:5201/computer/7", SalonAddress.BuildComputerUrl(5201, 7));
    }
}
