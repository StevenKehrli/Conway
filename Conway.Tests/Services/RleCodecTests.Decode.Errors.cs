using Conway.Services;

namespace Conway.UnitTests.Services;

public partial class RleCodecTests
{
    [Fact]
    public void RleCodec_Decode_Exception_LineExceedsWidth()
    {
        var ex = Assert.Throws<ArgumentException>(() => RleCodec.Decode(width: 2, height: 1, pattern: "3o!"));

        Assert.Equal("Current line exceeded width 2 at position 2.", ex.Message);
    }

    [Fact]
    public void RleCodec_Decode_Exception_MissingEndOfPattern()
    {
        var ex = Assert.Throws<ArgumentException>(() => RleCodec.Decode(width: 3, height: 2, pattern: "3o$3o$"));

        Assert.Equal("Expected end of pattern tag '!' at position 6.", ex.Message);
    }

    [Fact]
    public void RleCodec_Decode_Exception_TooFewLines()
    {
        var ex = Assert.Throws<ArgumentException>(() => RleCodec.Decode(width: 3, height: 2, pattern: "3o!"));

        Assert.Equal("Pattern height is 1 but expected 2.", ex.Message);
    }

    [Fact]
    public void RleCodec_Decode_Exception_TooManyLines()
    {
        var ex = Assert.Throws<ArgumentException>(() => RleCodec.Decode(width: 3, height: 1, pattern: "3o$3o!"));

        Assert.Equal("Expected end of pattern tag '!' at position 3.", ex.Message);
    }

    [Fact]
    public void RleCodec_Decode_Exception_UnexpectedTag()
    {
        var ex = Assert.Throws<ArgumentException>(() => RleCodec.Decode(width: 3, height: 2, pattern: "3o|3o!"));

        Assert.Equal("Unexpected tag '|' at position 3.", ex.Message);
    }
}
