using System.Buffers;
using System.IO.Hashing;

namespace Conway.Services;

/// <summary>
/// Represents the state of the board at a single point in time.
/// </summary>
internal sealed class BoolArrayGeneration : IGeneration
{
    #region Fields

    private readonly bool[,] _cells;
    private readonly bool _isExtinct;

    #endregion

    #region Constructors

    private BoolArrayGeneration(
        int width,
        int height,
        bool[,] cells,
        bool isExtinct)
    {
        Width = width;
        Height = height;
        _cells = cells;
        _isExtinct = isExtinct;
        Fingerprint = ComputeFingerprint();
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the width of the board.
    /// </summary>
    public int Width { get; }

    /// <summary>
    /// Gets the height of the board.
    /// </summary>
    public int Height { get; }

    /// <summary>
    /// Gets a value indicating whether the board has no live cells.
    /// </summary>
    public bool IsExtinct => _isExtinct;

    /// <summary>
    /// Gets the dual xxHash fingerprint of the board state, used for cycle detection.
    /// </summary>
    public GenerationFingerprint Fingerprint { get; }

    #endregion

    #region Public Methods

    /// <summary>
    /// Gets a value indicating whether the cell at the specified position is alive.
    /// </summary>
    /// <param name="x">The x position (left to right) of the cell.</param>
    /// <param name="y">The y position (top to bottom) of the cell.</param>
    /// <returns>true if the cell is alive; otherwise, false.</returns>
    public bool IsAlive(
        int x,
        int y) => _cells[y, x];

    /// <summary>
    /// Advances the board by one step and returns the resulting <see cref="IGeneration"/>.
    /// </summary>
    /// <returns>A new <see cref="IGeneration"/> representing the state of the board after one step.</returns>
    public IGeneration Step()
    {
        return StepOnce();
    }

    /// <summary>
    /// Creates a new instance of <see cref="BoolArrayGeneration"/> with the specified dimensions and live cells.
    /// </summary>
    /// <param name="width">The width of the board.</param>
    /// <param name="height">The height of the board.</param>
    /// <param name="liveCells">The initial set of live cells, or null for an empty board.</param>
    /// <returns>A new <see cref="IGeneration"/> instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///   <paramref name="width"/> or <paramref name="height"/> is less than or equal to zero,
    ///   or a cell in <paramref name="liveCells"/> is outside the board bounds.
    /// </exception>
    public static IGeneration Create(
        int width,
        int height,
        IEnumerable<Cell>? liveCells)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        var cells = new bool[height, width];
        var isExtinct = true;

        if (liveCells != null)
        {
            foreach (var cell in liveCells)
            {
                if (cell.X < 0 || cell.X >= width)
                {
                    throw new ArgumentOutOfRangeException(nameof(liveCells), cell.X, $"Cell X must be >= 0 and < {width}.");
                }

                if (cell.Y < 0 || cell.Y >= height)
                {
                    throw new ArgumentOutOfRangeException(nameof(liveCells), cell.Y, $"Cell Y must be >= 0 and < {height}.");
                }

                cells[cell.Y, cell.X] = true;
                isExtinct = false;
            }
        }

        return new BoolArrayGeneration(
            width: width,
            height: height,
            cells: cells,
            isExtinct: isExtinct);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Counts the number of live neighbors of the cell at the specified position, wrapping around the edges of the board.
    /// </summary>
    /// <param name="x">The x position (left to right) of the cell.</param>
    /// <param name="y">The y position (top to bottom) of the cell.</param>
    /// <returns>The number of live neighbors.</returns>
    private int CountLiveNeighbors(
        int x,
        int y)
    {
        var xL = x > 0 ? x - 1 : Width - 1;
        var xR = x < Width - 1 ? x + 1 : 0;
        var yU = y > 0 ? y - 1 : Height - 1;
        var yD = y < Height - 1 ? y + 1 : 0;

        var count = 0;
        if (_cells[yU, xL]) count++; // northwest
        if (_cells[yU, x])  count++; // north
        if (_cells[yU, xR]) count++; // northeast
        if (_cells[y,  xR]) count++; // east
        if (_cells[yD, xR]) count++; // southeast
        if (_cells[yD, x])  count++; // south
        if (_cells[yD, xL]) count++; // southwest
        if (_cells[y,  xL]) count++; // west

        return count;
    }

    /// <summary>
    /// Computes the dual xxHash fingerprint of the current board state.
    /// </summary>
    /// <returns>A <see cref="GenerationFingerprint"/> representing the board state.</returns>
    private GenerationFingerprint ComputeFingerprint()
    {
        // rent a buffer, fill it, hash it, then return it to avoid per-generation allocation
        var length = Width * Height;
        var buffer = ArrayPool<byte>.Shared.Rent(length);
        try
        {
            for (var y = 0; y < Height; y++)
            {
                for (var x = 0; x < Width; x++)
                {
                    buffer[y * Width + x] = _cells[y, x] ? (byte)1 : (byte)0;
                }
            }

            var span = buffer.AsSpan(0, length);
            return new GenerationFingerprint
            {
                XxHash3 = XxHash3.HashToUInt64(span),
                XxHash64 = XxHash64.HashToUInt64(span),
            };
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    /// <summary>
    /// Advances the board by one step and returns the next <see cref="BoolArrayGeneration"/>.
    /// </summary>
    /// <remarks>
    /// The Conway rules are:
    /// <list type="bullet">
    ///   <item>A live cell with fewer than two live neighbors dies (underpopulation).</item>
    ///   <item>A live cell with two or three live neighbors survives.</item>
    ///   <item>A live cell with more than three live neighbors dies (overpopulation).</item>
    ///   <item>A dead cell with exactly three live neighbors becomes alive (reproduction).</item>
    /// </list>
    /// </remarks>
    /// <returns>A new <see cref="BoolArrayGeneration"/> representing the next state of the board.</returns>
    private BoolArrayGeneration StepOnce()
    {
        var cells = new bool[Height, Width];
        var isExtinct = true;

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                var liveNeighborCount = CountLiveNeighbors(x, y);

                // determine if this cell is currently alive
                var isAlive = _cells[y, x];

                // a live cell with two or three live neighbors survives
                if (isAlive && (liveNeighborCount == 2 || liveNeighborCount == 3))
                {
                    cells[y, x] = true;
                    isExtinct = false;
                }

                // a dead cell with exactly three live neighbors becomes alive
                else if (!isAlive && liveNeighborCount == 3)
                {
                    cells[y, x] = true;
                    isExtinct = false;
                }
            }
        }

        return new BoolArrayGeneration(
            width: Width,
            height: Height,
            cells: cells,
            isExtinct: isExtinct);
    }

    #endregion
}
