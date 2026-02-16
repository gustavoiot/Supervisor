using Supervisor.Core.Services;

namespace Supervisor.Tests;

public class XBeeFrameBuilderTests
{
    [Fact]
    public void BuildSetNetworkIdFrame_ShouldMatchExpectedHex()
    {
        var frame = XBeeFrameBuilder.BuildSetNetworkIdFrame(0x0278);
        var hex = XBeeFrameBuilder.ToHex(frame);

        Assert.Equal("7E00060852494402789E", hex);
    }

    [Fact]
    public void TryParseNetworkId_ShouldAcceptHexFormats()
    {
        Assert.True(XBeeFrameBuilder.TryParseNetworkId("0278", out var id1));
        Assert.Equal((ushort)0x0278, id1);

        Assert.True(XBeeFrameBuilder.TryParseNetworkId("0x0428", out var id2));
        Assert.Equal((ushort)0x0428, id2);

        Assert.False(XBeeFrameBuilder.TryParseNetworkId("ZZZZ", out _));
    }
}
