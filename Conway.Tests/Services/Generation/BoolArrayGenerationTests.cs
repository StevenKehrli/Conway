using Conway.Services;

namespace Conway.UnitTests.Services.Generations;

public partial class BoolArrayGenerationTests : IGenerationTests
{
    protected override IGeneration Create(
        int width,
        int height,
        IEnumerable<Cell>? liveCells = null)
        => BoolArrayGeneration.Create(
            width,
            height,
            liveCells);
}
