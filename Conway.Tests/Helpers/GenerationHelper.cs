using Conway.Services;

namespace Conway.UnitTests.Helpers;

internal static class GenerationHelper
{
    /// <summary>
    /// Returns all live cells in the generation, enumerated in row-major order (top to bottom, left to right).
    /// </summary>
    /// <param name="generation">The generation to query.</param>
    /// <returns>A sequence of <see cref="Cell"/> records for each live cell.</returns>
    internal static IEnumerable<Cell> GetLiveCells(IGeneration generation) =>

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
