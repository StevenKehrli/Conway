using Conway.Services;

namespace Conway.UnitTests.Services.Generations;

public partial class BitboardGenerationTests : IGenerationTests
{
    protected override IGeneration Create(
        int width,
        int height,
        IEnumerable<Cell>? liveCells = null)
        => BitboardGeneration.Create(
            width,
            height,
            liveCells);
}
