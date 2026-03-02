namespace Conway.Services;

/// <summary>
/// Represents the state of the board at a single point in time.
/// </summary>
internal class Generation
{
    #region Fields

    private readonly HashSet<Cell> _liveCells;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of <see cref="Generation"/>.
    /// </summary>
    /// <param name="width">The width of the board.</param>
    /// <param name="height">The height of the board.</param>
    /// <param name="liveCells">The initial set of live cells. If null, the board starts with no live cells.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    ///   <paramref name="width"/> or <paramref name="height"/> is less than or equal to zero,
    ///   or a cell in <paramref name="liveCells"/> is outside the board bounds.
    /// </exception>
    public Generation(
        int width,
        int height,
        IEnumerable<Cell>? liveCells = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        Width = width;
        Height = height;
        _liveCells = liveCells?.ToHashSet() ?? [];

        foreach (var cell in _liveCells)
        {
            if (cell.X < 0 || cell.X >= width)
            {
                throw new ArgumentOutOfRangeException(nameof(liveCells), cell.X, $"Cell X must be >= 0 and < {width}.");
            }

            if (cell.Y < 0 || cell.Y >= height)
            {
                throw new ArgumentOutOfRangeException(nameof(liveCells), cell.Y, $"Cell Y must be >= 0 and < {height}.");
            }
        }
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

    #endregion

    #region Public Methods

    /// <summary>
    /// Gets a value indicating whether the cell at the specified position is alive.
    /// </summary>
    /// <param name="x">The x position (left to right) of the cell.</param>
    /// <param name="y">The y position (top to bottom) of the cell.</param>
    /// <returns>true if the cell is alive; otherwise, false.</returns>
    public bool IsAlive(int x, int y) => _liveCells.Contains(new Cell { X = x, Y = y });

    /// <summary>
    /// Advances the board by the specified number of steps and returns the resulting <see cref="Generation"/>.
    /// </summary>
    /// <param name="stepCount">The number of steps to advance. Defaults to 1.</param>
    /// <returns>A new <see cref="Generation"/> representing the state of the board after the specified number of steps.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="stepCount"/> is less than or equal to zero.</exception>
    public Generation Step(
        int stepCount = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stepCount);

        // advance one step at a time for the specified number of steps
        var generation = this;
        for (var index = 0; index < stepCount; index++)
        {
            generation = generation.StepOnce();
        }

        return generation;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Applies the Conway rules to the specified candidates and yields the cells that will be alive in the next generation.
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
    /// <param name="candidates">The candidate cells to evaluate.</param>
    /// <returns>The cells that will be alive in the next generation.</returns>
    private IEnumerable<Cell> ApplyRules(
        IEnumerable<Cell> candidates)
    {
        foreach (var cell in candidates)
        {
            // count the number of live neighbors for this cell
            var liveNeighborCount = GetNeighbors(cell).Count(n => _liveCells.Contains(n));

            // determine if this cell is currently alive
            var isAlive = _liveCells.Contains(cell);

            // a live cell with two or three live neighbors survives
            if (isAlive && (liveNeighborCount == 2 || liveNeighborCount == 3))
            {
                yield return cell;
            }

            // a dead cell with exactly three live neighbors becomes alive
            else if (!isAlive && liveNeighborCount == 3)
            {
                yield return cell;
            }
        }
    }

    /// <summary>
    /// Gets the eight neighbors of the specified cell, wrapping around the edges of the board.
    /// </summary>
    /// <param name="cell">The cell whose neighbors to retrieve.</param>
    /// <returns>The eight neighboring cells.</returns>
    private IEnumerable<Cell> GetNeighbors(
        Cell cell)
    {
        var x = cell.X;
        var y = cell.Y;

        var xL = x > 0 ? x - 1 : Width - 1;
        var xR = x < Width - 1 ? x + 1 : 0;
        var yU = y > 0 ? y - 1 : Height - 1;
        var yD = y < Height - 1 ? y + 1 : 0;

        yield return new Cell { X = xL, Y = yU }; // northwest
        yield return new Cell { X = x, Y = yU }; // north
        yield return new Cell { X = xR, Y = yU }; // northeast
        yield return new Cell { X = xR, Y = y };  // east
        yield return new Cell { X = xR, Y = yD }; // southeast
        yield return new Cell { X = x, Y = yD }; // south
        yield return new Cell { X = xL, Y = yD }; // southwest
        yield return new Cell { X = xL, Y = y };  // west
    }

    /// <summary>
    /// Advances the board by one step and returns the next <see cref="Generation"/>.
    /// </summary>
    /// <returns>A new <see cref="Generation"/> representing the next state of the board.</returns>
    private Generation StepOnce()
    {
        // only cells that are alive or adjacent to a live cell can change state;
        // collect live cells and all their neighbors as the candidate set to evaluate
        var candidates = new HashSet<Cell>();

        foreach (var cell in _liveCells)
        {
            // include the live cell itself
            candidates.Add(cell);

            // include all eight neighbors as they may become alive
            foreach (var neighbor in GetNeighbors(cell))
            {
                candidates.Add(neighbor);
            }
        }

        // apply the Conway rules to the candidates and return the next generation
        return new Generation(
            width: Width,
            height: Height,
            liveCells: ApplyRules(candidates));
    }

    #endregion
}
