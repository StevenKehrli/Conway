using Conway.Services;

namespace Conway.UnitTests.Services;

internal static class GenerationHelper
{
    /// <summary>
    /// Gets the live cells of the specified <see cref="Generation"/>, enumerated row by row from top to bottom and left to right.
    /// </summary>
    /// <param name="generation">The generation to enumerate.</param>
    /// <returns>The live cells in the generation.</returns>
    public static IEnumerable<Cell> GetLiveCells(
        Generation generation) =>

        Enumerable
            // enumerate each row from top to bottom
            .Range(0, generation.Height)
            .SelectMany(y =>
            {
                return Enumerable
                    // enumerate each column from left to right
                    .Range(0, generation.Width)
                    // keep only live cells
                    .Where(x => generation.IsAlive(x, y))
                    // project to a Cell record
                    .Select(x => new Cell { X = x, Y = y });
            });
}
