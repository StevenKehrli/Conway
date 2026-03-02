using Conway.Services;

namespace Conway.UnitTests.Services;

public partial class GenerationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Generation_Step_InvalidStepCount_ThrowsArgumentOutOfRangeException(int stepCount)
    {
        var generation = new Generation(width: 1, height: 1);

        Assert.Throws<ArgumentOutOfRangeException>(() => generation.Step(stepCount));
    }
}
