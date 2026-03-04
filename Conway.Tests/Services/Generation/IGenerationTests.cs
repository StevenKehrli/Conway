using System.Runtime.CompilerServices;
using Conway.Services;
using Snapshooter;
using Snapshooter.Xunit;
using static Conway.UnitTests.Helpers.GenerationHelper;

namespace Conway.UnitTests.Services.Generations;

public abstract partial class IGenerationTests
{
    /// <summary>
    /// Creates a new <see cref="IGeneration"/> instance of the type under test.
    /// </summary>
    /// <param name="width">The width of the board.</param>
    /// <param name="height">The height of the board.</param>
    /// <param name="liveCells">The initial set of live cells, or null for an empty board.</param>
    /// <returns>A new <see cref="IGeneration"/> instance.</returns>
    protected abstract IGeneration Create(
        int width,
        int height,
        IEnumerable<Cell>? liveCells = null);

    /// <summary>
    /// Advances the generation by the specified number of steps.
    /// </summary>
    /// <param name="generation">The starting generation.</param>
    /// <param name="stepCount">The number of steps to advance.</param>
    /// <returns>The generation after <paramref name="stepCount"/> steps.</returns>
    protected static IGeneration Step(
        IGeneration generation,
        int stepCount)
    {
        for (var i = 0; i < stepCount; i++) generation = generation.Step();
        return generation;
    }

    /// <summary>
    /// Matches the result against a snapshot named <c>{ConcreteTypeName}.{CallerMethodName}</c>
    /// or <c>{ConcreteTypeName}.{CallerMethodName}_{extension}</c>, ensuring each implementation
    /// has its own snapshot files.
    /// </summary>
    private void SnapshotMatchWithName(
        object result,
        SnapshotNameExtension? extension = null,
        [CallerMemberName] string methodName = "")
    {
        var snapshotName = $"{GetType().Name}.{methodName}";
        if (extension is null)
        {
            Snapshot.Match(result, snapshotName);
        }
        else
        {
            Snapshot.Match(result, snapshotName, extension);
        }
    }
}
