using Conway.Services;

namespace Conway.UnitTests.Services;

public partial class RleCodecTests
{
    [Fact]
    public void RleCodec_Decode_Exception_LineExceedsWidth()
    {
        var model = new RleModel
        {
            Width   = 2,
            Height  = 1,
            Pattern = "3o!",
        };

        var ex = Assert.Throws<ArgumentException>(() => RleCodec.Decode(model));

        Assert.Equal("Current line exceeded width 2 at position 2.", ex.Message);
    }

    [Fact]
    public void RleCodec_Decode_Exception_MissingEndOfPattern()
    {
        var model = new RleModel
        {
            Width   = 3,
            Height  = 2,
            Pattern = "3o$3o$",
        };

        var ex = Assert.Throws<ArgumentException>(() => RleCodec.Decode(model));

        Assert.Equal("Expected end of pattern tag '!' at position 6.", ex.Message);
    }

    [Fact]
    public void RleCodec_Decode_Exception_TooFewLines()
    {
        var model = new RleModel
        {
            Width   = 3,
            Height  = 2,
            Pattern = "3o!",
        };

        var ex = Assert.Throws<ArgumentException>(() => RleCodec.Decode(model));

        Assert.Equal("Pattern height is 1 but expected 2.", ex.Message);
    }

    [Fact]
    public void RleCodec_Decode_Exception_TooManyLines()
    {
        var model = new RleModel
        {
            Width   = 3,
            Height  = 1,
            Pattern = "3o$3o!",
        };

        var ex = Assert.Throws<ArgumentException>(() => RleCodec.Decode(model));

        Assert.Equal("Expected end of pattern tag '!' at position 3.", ex.Message);
    }

    [Fact]
    public void RleCodec_Decode_Exception_UnexpectedTag()
    {
        var model = new RleModel
        {
            Width   = 3,
            Height  = 2,
            Pattern = "3o|3o!",
        };

        var ex = Assert.Throws<ArgumentException>(() => RleCodec.Decode(model));

        Assert.Equal("Unexpected tag '|' at position 3.", ex.Message);
    }
}
