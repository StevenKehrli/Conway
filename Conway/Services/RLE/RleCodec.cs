using System.Text;

namespace Conway.Services;

/// <summary>
/// Encodes and decodes the Run Length Encoded (RLE) format for Conway's Game of Life patterns.
/// https://conwaylife.com/wiki/Run_Length_Encoded
///   'b' == dead cell
///   'o' == alive cell
///   '$' == end of line
///   '!' == end of pattern
/// </summary>
internal static class RleCodec
{
    /// <summary>
    /// Decodes an RLE pattern string into an <see cref="IGeneration"/>.
    /// </summary>
    /// <typeparam name="T">The <see cref="IGeneration"/> implementation to create.</typeparam>
    /// <param name="width">The width of the board in cells.</param>
    /// <param name="height">The height of the board in cells.</param>
    /// <param name="pattern">The RLE pattern string, or null if the board has no live cells.</param>
    /// <returns>The <see cref="IGeneration"/> represented by the pattern.</returns>
    /// <exception cref="FormatException">The pattern did not conform to the RLE format.</exception>
    public static IGeneration Decode<T>(
        int     width,
        int     height,
        string? pattern)
        where T : IGeneration
    {
        // a null pattern means no live cells
        if (pattern is null)
        {
            return T.Create(
                width: width,
                height: height,
                liveCells: null);
        }

        var liveCells = new List<Cell>();

        // runCount accumulates digit characters into a numeric run length;
        // it is reset to 0 after each tag is consumed
        var runCount = 0;

        // currentX and currentY track the position within the board as tags are consumed
        var currentX = 0;
        var currentY = 0;

        // position is 1-based to report meaningful error locations
        var position = 1;

        for (; position <= pattern.Length; position++)
        {
            var currentTag = pattern[position - 1];

            if (currentTag == '!' || currentTag == '$')
            {
                // reset to the start of the next line
                currentX = 0;
                currentY++;

                // a run count before '$' means multiple end-of-line markers —
                // e.g. 2$ skips one blank line (two line endings total)
                if (runCount > 1) currentY += runCount - 1;

                runCount = 0;

                if (currentTag == '!') break;

                if (currentY >= height)
                {
                    throw new FormatException($"Expected end of pattern tag '!' at position {position}.");
                }

                continue;
            }

            if (char.IsDigit(currentTag))
            {
                // accumulate digits into runCount using positional decimal notation
                runCount = (runCount * 10) + (currentTag - '0');

                continue;
            }

            if (currentTag == 'b' || currentTag == 'o')
            {
                // an omitted run count is implicitly 1
                var repeatCount = runCount > 0 ? runCount : 1;

                if ((currentX + repeatCount) > width)
                {
                    throw new FormatException($"Current line exceeded width {width} at position {position}.");
                }

                // dead cells ('b') just advance the position — only alive cells are recorded
                if (currentTag == 'o')
                {
                    for (var offset = 0; offset < repeatCount; offset++)
                    {
                        liveCells.Add(new Cell { X = currentX + offset, Y = currentY });
                    }
                }

                // advance the position and reset the run count for the next tag
                currentX += repeatCount;
                runCount = 0;

                continue;
            }

            throw new FormatException($"Unexpected tag '{currentTag}' at position {position}.");
        }

        // currentX should be 0 and position should not have overrun the pattern —
        // both conditions are true only if the end-of-pattern marker '!' was found
        if (currentX != 0 || position > pattern.Length)
        {
            throw new FormatException("Unexpected end of pattern.");
        }

        if (currentY != height)
        {
            throw new FormatException($"Pattern height is {currentY} but expected {height}.");
        }

        return T.Create(
            width: width,
            height: height,
            liveCells: liveCells);
    }

    /// <summary>
    /// Encodes a <see cref="IGeneration"/> as an RLE pattern string.
    /// </summary>
    /// <param name="generation">The generation to encode.</param>
    /// <returns>The encoded RLE pattern string, or null if the board has no live cells.</returns>
    public static string? Encode(
        IGeneration generation)
    {
        var sb = new StringBuilder();

        var width = generation.Width;
        var height = generation.Height;

        // pendingLines tracks the number of deferred end-of-line '$' markers.
        // instead of appending '$' at the end of each row and collapsing consecutive
        // markers retroactively, we accumulate them here and flush as a single run
        // just before the next row's first cell content. trailing blank rows before
        // '!' are discarded — they do not need to be encoded.
        var pendingLines = 0;

        for (var yIndex = 0; yIndex < height; yIndex++)
        {
            // startRunIndex is the x coordinate where the current run of same-state cells began
            var startRunIndex = 0;

            for (var xIndex = 1; xIndex < width; xIndex++)
            {
                var previousAlive = generation.IsAlive(xIndex - 1, yIndex);
                var currentAlive  = generation.IsAlive(xIndex,     yIndex);

                // cell state unchanged — extend the current run
                if (previousAlive == currentAlive)
                {
                    continue;
                }

                // flush deferred end-of-line markers before the first cell run
                if (pendingLines > 0)
                {
                    if (pendingLines > 1) sb.Append(pendingLines);
                    sb.Append('$');
                    pendingLines = 0;
                }

                // cell state changed — encode the completed run and start a new one;
                // a run count of 1 is omitted per the RLE spec
                var runCount = xIndex - startRunIndex;
                if (runCount > 1)
                {
                    sb.Append(runCount);
                }

                sb.Append(previousAlive ? 'o' : 'b');

                // begin a new run at the current position
                startRunIndex = xIndex;
            }

            // trailing dead cells at the end of a row do not need to be encoded
            //
            // encode the last run if:
            //   the last cell is alive (alive cells must always be encoded)
            // or:
            //   this is not the last row and startRunIndex > 0 (the row had at
            //   least one run transition, meaning it is not a line of all dead
            //   cells, so the last run must be closed before the end-of-line marker)
            var lastAlive = generation.IsAlive(width - 1, yIndex);
            if (lastAlive || (yIndex < height - 1 && startRunIndex > 0))
            {
                // flush deferred end-of-line markers before the last run
                if (pendingLines > 0)
                {
                    if (pendingLines > 1) sb.Append(pendingLines);
                    sb.Append('$');
                    pendingLines = 0;
                }

                // a run count of 1 is omitted per the RLE spec
                var runCount = width - startRunIndex;
                if (runCount > 1)
                {
                    sb.Append(runCount);
                }

                sb.Append(lastAlive ? 'o' : 'b');
            }

            // last row: the outer loop will exit and append the end of pattern marker '!'
            if (yIndex == height - 1)
            {
                continue;
            }

            // defer the end-of-line marker '$'; it will be flushed as a run before
            // the first cell content of the next non-blank row
            pendingLines++;
        }

        if (sb.Length > 0)
        {
            if (pendingLines > 1) sb.Append(pendingLines);
            if (pendingLines > 0) sb.Append('$');
        }

        return sb.Length > 0 ? sb.Append('!').ToString() : null;
    }
}
