using Conway.Services;
using static Conway.UnitTests.Helpers.GenerationHelper;

namespace Conway.UnitTests.Services;

public partial class RleCodecTests
{
    [Fact]
    public void RleCodec_Encode_Beacon()
    {
        // https://conwaylife.com/patterns/beacon.rle
        // x = 4, y = 4, rule = B3/S23
        // 2o2b$o3b$3bo$2b2o!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 4,
            height: 4,
            pattern: "2o2b$o3b$3bo$2b2o!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RleCodec_Encode_Beehive()
    {
        // https://conwaylife.com/patterns/beehive.rle
        // x = 4, y = 3, rule = B3/S23
        // b2ob$o2bo$b2o!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 4,
            height: 3,
            pattern: "b2ob$o2bo$b2o!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RleCodec_Encode_Blinker()
    {
        // https://conwaylife.com/patterns/blinker.rle
        // x = 3, y = 1, rule = B3/S23
        // 3o!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 3,
            height: 1,
            pattern: "3o!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RleCodec_Encode_Block()
    {
        // https://conwaylife.com/patterns/block.rle
        // x = 2, y = 2, rule = B3/S23
        // 2o$2o!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 2,
            height: 2,
            pattern: "2o$2o!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RleCodec_Encode_Boat()
    {
        // https://conwaylife.com/patterns/boat.rle
        // x = 3, y = 3, rule = B3/S23
        // 2ob$obo$bo!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 3,
            height: 3,
            pattern: "2ob$obo$bo!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RleCodec_Encode_Glider()
    {
        // https://conwaylife.com/patterns/glider.rle
        // x = 3, y = 3, rule = B3/S23
        // bob$2bo$3o!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 3,
            height: 3,
            pattern: "bob$2bo$3o!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RleCodec_Encode_HeavyweightSpaceship()
    {
        // https://conwaylife.com/patterns/hwss.rle
        // x = 7, y = 5, rule = B3/S23
        // 3b2o2b$bo4bo$o6b$o5bo$6o!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 7,
            height: 5,
            pattern: "3b2o2b$bo4bo$o6b$o5bo$6o!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RleCodec_Encode_LightweightSpaceship()
    {
        // https://conwaylife.com/patterns/lwss.rle
        // x = 5, y = 4, rule = B3/S23
        // bo2bo$o4b$o3bo$4o!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 5,
            height: 4,
            pattern: "bo2bo$o4b$o3bo$4o!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RleCodec_Encode_Loaf()
    {
        // https://conwaylife.com/patterns/loaf.rle
        // x = 4, y = 4, rule = B3/S23
        // b2ob$o2bo$bobo$2bo!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 4,
            height: 4,
            pattern: "b2ob$o2bo$bobo$2bo!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RleCodec_Encode_MiddleweightSpaceship()
    {
        // https://conwaylife.com/patterns/mwss.rle
        // x = 6, y = 5, rule = B3/S23
        // 3bo2b$bo3bo$o5b$o4bo$5o!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 6,
            height: 5,
            pattern: "3bo2b$bo3bo$o5b$o4bo$5o!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RleCodec_Encode_NullPattern()
    {
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 3,
            height: 3,
            pattern: null);

        var result = RleCodec.Encode(generation);

        Assert.Null(result);
    }

    [Fact]
    public void RleCodec_Encode_Pentadecathlon()
    {
        // https://conwaylife.com/patterns/pentadecathlon.rle
        // x = 10, y = 3, rule = B3/S23
        // 2bo4bo2b$2ob4ob2o$2bo4bo!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 10,
            height: 3,
            pattern: "2bo4bo2b$2ob4ob2o$2bo4bo!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RleCodec_Encode_Pulsar()
    {
        // https://conwaylife.com/patterns/pulsar.rle
        // x = 13, y = 13, rule = B3/S23
        // 2b3o3b3o2b2$o4bobo4bo$o4bobo4bo$o4bobo4bo$2b3o3b3o2b2$2b3o3b3o2b$o4bobo4bo$o4bobo4bo$o4bobo4bo2$2b3o3b3o!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 13,
            height: 13,
            pattern: "2b3o3b3o2b2$o4bobo4bo$o4bobo4bo$o4bobo4bo$2b3o3b3o2b2$2b3o3b3o2b$o4bobo4bo$o4bobo4bo$o4bobo4bo2$2b3o3b3o!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RleCodec_Encode_Toad()
    {
        // https://conwaylife.com/patterns/toad.rle
        // x = 4, y = 2, rule = B3/S23
        // b3o$3o!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 4,
            height: 2,
            pattern: "b3o$3o!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void RleCodec_Encode_Tub()
    {
        // https://conwaylife.com/patterns/tub.rle
        // x = 3, y = 3, rule = B3/S23
        // bob$obo$bo!
        var generation = RleCodec.Decode<BoolArrayGeneration>(
            width: 3,
            height: 3,
            pattern: "bob$obo$bo!");

        var result = RleCodec.Encode(generation);
        var roundTrip = RleCodec.Decode<BoolArrayGeneration>(
            width: generation.Width,
            height: generation.Height,
            pattern: result);

        var expected = GetLiveCells(generation);
        var actual = GetLiveCells(roundTrip);

        Assert.Equal(expected, actual);
    }
}
