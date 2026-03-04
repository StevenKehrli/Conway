using Conway.Services;

namespace Conway.UnitTests.Services;

public partial class RleCodecTests
{
    [Fact]
    public void RleCodec_Decode_LineExceedsWidth_ThrowsFormatException()
    {
        var ex = Assert.Throws<FormatException>(() => RleCodec.Decode<BoolArrayGeneration>(width: 2, height: 1, pattern: "3o!"));

        Assert.Equal("Current line exceeded width 2 at position 2.", ex.Message);
    }

    [Fact]
    public void RleCodec_Decode_MissingEndOfPattern_ThrowsFormatException()
    {
        var ex = Assert.Throws<FormatException>(() => RleCodec.Decode<BoolArrayGeneration>(width: 3, height: 2, pattern: "3o$3o$"));

        Assert.Equal("Expected end of pattern tag '!' at position 6.", ex.Message);
    }

    [Fact]
    public void RleCodec_Decode_TrailingBlankRows_Succeeds()
    {
        // trailing blank rows are implicit — a pattern shorter than the board height is valid
        var generation = RleCodec.Decode<BoolArrayGeneration>(width: 3, height: 2, pattern: "3o!");

        Assert.True(generation.IsAlive(0, 0));
        Assert.True(generation.IsAlive(1, 0));
        Assert.True(generation.IsAlive(2, 0));
        Assert.False(generation.IsAlive(0, 1));
    }

    [Fact]
    public void RleCodec_Decode_TooManyLines_ThrowsFormatException()
    {
        var ex = Assert.Throws<FormatException>(() => RleCodec.Decode<BoolArrayGeneration>(width: 3, height: 1, pattern: "3o$3o!"));

        Assert.Equal("Expected end of pattern tag '!' at position 3.", ex.Message);
    }


    [Fact]
    public void RleCodec_Decode_UnexpectedTag_ThrowsFormatException()
    {
        var ex = Assert.Throws<FormatException>(() => RleCodec.Decode<BoolArrayGeneration>(width: 3, height: 2, pattern: "3o|3o!"));

        Assert.Equal("Unexpected tag '|' at position 3.", ex.Message);
    }
}
