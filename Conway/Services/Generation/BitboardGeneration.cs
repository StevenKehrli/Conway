using System.Buffers;
using System.IO.Hashing;
using System.Runtime.InteropServices;

namespace Conway.Services;

/// <summary>
/// Represents the state of the board at a single point in time, using a packed
/// <see cref="ulong"/> array for cache-efficient storage and shift-based parallel
/// neighbor counting that evaluates up to 64 cells per bitwise operation.
/// </summary>
internal sealed class BitboardGeneration : IGeneration
{
    #region Fields

    private readonly ulong[] _rows;
    private readonly int _ulongsPerRow;
    private readonly bool _isExtinct;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a pre-validated <see cref="BitboardGeneration"/> with packed row data.
    /// </summary>
    /// <param name="width">The width of the board in cells.</param>
    /// <param name="height">The height of the board in cells.</param>
    /// <param name="rows">The packed cell data: one or more 64-bit words per row, row-major order.</param>
    /// <param name="ulongsPerRow">The number of 64-bit words per row, equal to ⌈width/64⌉.</param>
    /// <param name="isExtinct">Whether the board has no live cells.</param>
    private BitboardGeneration(
        int width,
        int height,
        ulong[] rows,
        int ulongsPerRow,
        bool isExtinct)
    {
        Width = width;
        Height = height;
        _ulongsPerRow = ulongsPerRow;
        _rows = rows;
        _isExtinct = isExtinct;
        Fingerprint = ComputeFingerprint();
    }

    #endregion

    #region Properties

    /// <inheritdoc/>
    public int Width { get; }

    /// <inheritdoc/>
    public int Height { get; }

    /// <inheritdoc/>
    public bool IsExtinct => _isExtinct;

    /// <inheritdoc/>
    public GenerationFingerprint Fingerprint { get; }

    #endregion

    #region Public Methods

    /// <inheritdoc/>
    public bool IsAlive(int x, int y)
    {
        // Cell (x, y) maps to a specific bit in _rows:
        //   rowOffset = y * _ulongsPerRow     → first word of row y
        //   wordInRow = x / 64                → word within that row
        //   bitInWord = x % 64                → bit within that word
        //   e.g. (x=70, y=3), _ulongsPerRow=2 → rowOffset=6, wordInRow=1, bitInWord=6
        int rowOffset = y * _ulongsPerRow;
        int wordInRow = x / 64;
        int bitInWord = x % 64;
        ulong word = _rows[rowOffset + wordInRow];
        // Shift the target bit to position 0 and mask with 1 to test it.
        return (word >> bitInWord & 1UL) != 0;
    }

    /// <inheritdoc/>
    public IGeneration Step() => StepOnce();

    /// <summary>
    /// Creates a new <see cref="BitboardGeneration"/> with the specified dimensions and live cells.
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

        // Ceiling division: how many 64-bit words are needed to hold one row of cells.
        // e.g. width=70 → (70+63)/64 = 133/64 = 2 (integer division truncates)
        //      → 2 words: word 0 covers bits 0..63 (cells x=0..63),
        //                 word 1 covers bits 0..5 (cells x=64..69)
        var ulongsPerRow = (width + 63) / 64;
        var rows = new ulong[height * ulongsPerRow];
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

                // Set the bit for this cell: rowOffset + wordInRow gives the array index;
                // 1UL << bitInWord produces a mask with only that bit set, which is OR'd in.
                // e.g. cell (x=70, y=3), ulongsPerRow=2:
                //   rowOffset = 3 * 2 = 6, wordInRow = 70 / 64 = 1, bitInWord = 70 % 64 = 6
                //   rows[7] |= 1UL << 6  (0b0100_0000)
                int rowOffset  = cell.Y * ulongsPerRow;
                int wordInRow  = cell.X / 64;
                int bitInWord  = cell.X % 64;
                rows[rowOffset + wordInRow] |= 1UL << bitInWord;
                isExtinct = false;
            }
        }

        return new BitboardGeneration(
            width: width,
            height: height,
            rows: rows,
            ulongsPerRow: ulongsPerRow,
            isExtinct: isExtinct);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Shifts all cells in a row one position to the east (increasing x), with toroidal wrap.
    /// The cell at x=width-1 wraps to x=0.
    /// </summary>
    /// <param name="src">The source row words to shift.</param>
    /// <param name="dst">The destination span to write the shifted result into.</param>
    private void ShiftEast(
        ReadOnlySpan<ulong> src,
        Span<ulong> dst)
    {
        // ShiftEast example: Width=70, _ulongsPerRow=2
        //   src[0] holds cells x=0..63 (bit 0 = x=0, bit 63 = x=63)
        //   src[1] holds cells x=64..69 (bits 0..5; bits 6..63 are unused zeros)
        //
        // After shift, each cell moves from x to x+1, and x=69 (width-1) wraps to x=0.
        //
        // Moving east = increasing x = moving toward higher bits = left shift (<< 1).
        // Note: << 1 moves bits toward the MSB ("left" in binary notation = east on the board).

        // Step 1: save the wrap bit — the cell at x=width-1 (the last live bit in src[last]).
        //   highBit = (70-1) % 64 = 69 % 64 = 5  → cell x=69 lives at bit 5 of src[1]
        //   wrapBit = (src[1] >> 5) & 1          → extract that single bit
        int highBit = (Width - 1) % 64;
        ulong wrapBit = (src[_ulongsPerRow - 1] >> highBit) & 1UL;

        // Step 2: shift each word toward higher bits (<< 1), threading the overflow bit of each
        //         word (bit 63) into bit 0 of the next word as a carry (ripple east across the row).
        //   carry starts as wrapBit so that the wrapped cell lands at bit 0 of dst[0].
        //
        //   w=0: next   = src[0] >> 63  (bit 63 of src[0] overflows into dst[1])
        //        dst[0] = (src[0] << 1) | wrapBit
        //        carry  = next
        //   w=1: next   = src[1] >> 63  (always 0 since bit 63 of src[1] is an unused zero)
        //        dst[1] = (src[1] << 1) | carry  (carry = overflow from src[0])
        //        carry  = next  (discarded)
        ulong carry = wrapBit;
        for (int w = 0; w < _ulongsPerRow; w++)
        {
            ulong next = src[w] >> 63;
            dst[w] = (src[w] << 1) | carry;
            carry = next;
        }

        // Step 3: clear the unused high bits of the last word introduced by the left shift.
        //   Width % 64 = 70 % 64 = 6  → 6 bits are live in dst[1] (bits 0..5)
        //   mask = (1UL << 6) - 1 = 0b0011_1111  → keep only bits 0..5, zero bits 6..63
        if (Width % 64 != 0)
        {
            dst[_ulongsPerRow - 1] &= (1UL << (Width % 64)) - 1;
        }
    }

    /// <summary>
    /// Shifts all cells in a row one position to the west (decreasing x), with toroidal wrap.
    /// The cell at x=0 wraps to x=width-1.
    /// </summary>
    /// <param name="src">The source row words to shift.</param>
    /// <param name="dst">The destination span to write the shifted result into.</param>
    private void ShiftWest(
        ReadOnlySpan<ulong> src,
        Span<ulong> dst)
    {
        // ShiftWest example: Width=70, _ulongsPerRow=2
        //   src[0] holds cells x=0..63 (bit 0 = x=0, bit 63 = x=63)
        //   src[1] holds cells x=64..69 (bits 0..5; bits 6..63 are unused zeros)
        //
        // After shift, each cell moves from x to x-1, and x=0 wraps to x=69 (width-1).
        //
        // Moving west = decreasing x = moving toward lower bits = right shift (>> 1).
        // Note: >> 1 moves bits toward the LSB ("right" in binary notation = west on the board).

        // Step 1: save the wrap bit — the cell at x=0 (bit 0 of the first word).
        //   wrapBit = src[0] & 1  → extract bit 0 of src[0]; it wraps to x=width-1 (x=69)
        ulong wrapBit = src[0] & 1UL;

        // Step 2: shift each word toward lower bits (>> 1), threading bit 0 of each word
        //         into bit 63 of the previous word as a carry (ripple west across the row).
        //   Traverse words high→low so each word's underflow feeds the word to its left.
        //
        //   w=1: next   = (src[1] & 1) << 63  (bit 0 of src[1] = cell x=64, overflows west)
        //        dst[1] = (src[1] >> 1) | 0   (no word to the right, carry starts at 0)
        //        carry  = next
        //   w=0: next   = (src[0] & 1) << 63  (discarded; this is wrapBit, handled in step 3)
        //        dst[0] = (src[0] >> 1) | carry  (carry = overflow from src[1], cell x=64 → x=63)
        //        carry  = next  (discarded)
        ulong carry = 0;
        for (int w = _ulongsPerRow - 1; w >= 0; w--)
        {
            ulong next = (src[w] & 1UL) << 63;
            dst[w] = (src[w] >> 1) | carry;
            carry = next;
        }

        // Step 3: place the wrap bit at x=width-1 (the highest used bit of the last word).
        //   (Width - 1) % 64 = (70 - 1) % 64 = 69 % 64 = 5  → bit 5 of dst[1] = cell x=69
        //   dst[1] |= wrapBit << 5
        dst[_ulongsPerRow - 1] |= wrapBit << ((Width - 1) % 64);
    }

    /// <summary>
    /// Advances the board by one step using shift-based parallel neighbor counting.
    /// For each row, the north/center/south rows are shifted east and west to produce
    /// 8 neighbor bitmasks; a ripple-carry adder accumulates a per-cell count across
    /// all 64 positions simultaneously; then Conway's rules are applied in one expression.
    /// </summary>
    private BitboardGeneration StepOnce()
    {
        var newRows = new ulong[Height * _ulongsPerRow];

        // BoolArrayGeneration evaluates one cell at a time: look up 8 neighbors by name,
        // count the live ones, apply Conway's rules. Here, the same three steps run on
        // 64 cells simultaneously using bitmask operations:
        //
        //   Fetch: build 8 bitmasks — one per neighbor direction — by shifting the north,
        //     center, and south rows east and west. After a shift, bit x holds the live/dead
        //     state of one specific neighbor of cell x, for all 64 cells in one operation.
        //
        //   Count: feed the 8 bitmasks into a parallel ripple-carry adder. At each bit
        //     position, bits s3..s0 form the 4-bit live-neighbor count for that cell,
        //     all 64 counts produced simultaneously.
        //
        //   Apply: evaluate Conway's rules for all 64 cells at once with one expression:
        //     ~s3 & ~s2 & s1 & (s0 | center).

        // Rent scratch arrays for the 6 shifted neighbor bitmasks from ArrayPool to avoid
        // per-step heap allocation. Returned after the row loop completes.
        var northE  = ArrayPool<ulong>.Shared.Rent(_ulongsPerRow);
        var northW  = ArrayPool<ulong>.Shared.Rent(_ulongsPerRow);
        var centerE = ArrayPool<ulong>.Shared.Rent(_ulongsPerRow);
        var centerW = ArrayPool<ulong>.Shared.Rent(_ulongsPerRow);
        var southE  = ArrayPool<ulong>.Shared.Rent(_ulongsPerRow);
        var southW  = ArrayPool<ulong>.Shared.Rent(_ulongsPerRow);

        var isExtinct = true;

        for (int y = 0; y < Height; y++)
        {
            int yN = (y - 1 + Height) % Height;  // north row index (toroidal: y=0 wraps to y=Height-1)
            int yS = (y + 1) % Height;           // south row index (toroidal: y=Height-1 wraps to y=0)

            var north  = _rows.AsSpan(yN * _ulongsPerRow, _ulongsPerRow);
            var center = _rows.AsSpan(y  * _ulongsPerRow, _ulongsPerRow);
            var south  = _rows.AsSpan(yS * _ulongsPerRow, _ulongsPerRow);

            // Fetch: build neighbor bitmasks by shifting rows.
            // ShiftWest (>> 1) moves cells to lower bit positions; at bit x the result holds
            // the cell that was at x+1 — one step east. ShiftEast (<< 1) is the reverse:
            // bit x holds the cell from x-1 — one step west. So ShiftWest of the north row
            // produces NE neighbors, ShiftEast produces NW; same logic for center and south.
            ShiftWest(north,  northE);
            ShiftEast(north,  northW);
            ShiftWest(center, centerE);
            ShiftEast(center, centerW);
            ShiftWest(south,  southE);
            ShiftEast(south,  southW);

            var dst = newRows.AsSpan(y * _ulongsPerRow, _ulongsPerRow);

            for (int w = 0; w < _ulongsPerRow; w++)
            {
                // Count: for each of the 64 bit positions in this word, count how many
                // of the 8 neighbor bitmasks have a 1 there (0–8 live neighbors for that cell).
                //
                // Think of the 8 bitmasks as an 8×64 matrix — one row per neighbor direction,
                // one column per cell. We need the column sum for all 64 columns at once:
                //
                //              bit 63  ...  bit 1   bit 0
                //   northE:  [   0     ...    1       1   ]
                //   north:   [   0     ...    0       1   ]
                //   northW:  [   1     ...    1       0   ]
                //   centerE: [   0     ...    0       1   ]
                //   centerW: [   0     ...    1       1   ]
                //   southE:  [   1     ...    0       0   ]
                //   south:   [   0     ...    1       1   ]
                //   southW:  [   0     ...    0       1   ]
                //            ──────────────────────────────
                //   count:   [   2     ...    4       6   ]  ← live-neighbor count per cell
                //
                // sum0..sum3 are 4 separate ulong variables. Together they hold 64 independent
                // 4-bit counters — one per bit position. Cell X's counter is bit X read
                // vertically across all four words:
                //
                //   sum3: [ ... count_bit3[1]  count_bit3[0] ]   ← bit 3 of each cell's count
                //   sum2: [ ... count_bit2[1]  count_bit2[0] ]   ← bit 2
                //   sum1: [ ... count_bit1[1]  count_bit1[0] ]   ← bit 1
                //   sum0: [ ... count_bit0[1]  count_bit0[0] ]   ← bit 0
                //
                // Adding one neighbor bitmask (nbr) increments all 64 counters at once.
                // Incrementing a binary counter means: flip bit 0; if it overflowed (was 1),
                // carry into bit 1; if that overflowed, carry into bit 2; and so on.
                // Each ulong operation handles all 64 bit positions simultaneously:
                //
                //   carry  = sum0 & nbr      — carry out of bit 0: 1 where both were already 1
                //   sum0  ^= nbr             — flip bit 0 wherever nbr is 1
                //   tmp    = sum1 & carry    — carry out of bit 1
                //   sum1  ^= carry           — flip bit 1 wherever carry from bit 0 arrives
                //   carry  = sum2 & tmp      — carry out of bit 2
                //   sum2  ^= tmp             — flip bit 2
                //   sum3  ^= carry           — flip bit 3 (no carry-out needed; max count is 8)
                //
                // Repeating this block once per neighbor (8 times) completes all column sums.
                //
                // e.g. a bit position touched by 3 of the 8 neighbor bitmasks:
                //   after nbr 1: sum3..sum0 = 0001
                //   after nbr 2: sum3..sum0 = 0010
                //   after nbr 3: sum3..sum0 = 0011  →  binary 3 ✓
                ulong sum0 = 0, sum1 = 0, sum2 = 0, sum3 = 0, carry, tmp;

                ulong nbr;

                nbr = northE[w];  carry = sum0 & nbr; sum0 ^= nbr; tmp = sum1 & carry; sum1 ^= carry; carry = sum2 & tmp; sum2 ^= tmp; sum3 ^= carry;
                nbr = north[w];   carry = sum0 & nbr; sum0 ^= nbr; tmp = sum1 & carry; sum1 ^= carry; carry = sum2 & tmp; sum2 ^= tmp; sum3 ^= carry;
                nbr = northW[w];  carry = sum0 & nbr; sum0 ^= nbr; tmp = sum1 & carry; sum1 ^= carry; carry = sum2 & tmp; sum2 ^= tmp; sum3 ^= carry;
                nbr = centerE[w]; carry = sum0 & nbr; sum0 ^= nbr; tmp = sum1 & carry; sum1 ^= carry; carry = sum2 & tmp; sum2 ^= tmp; sum3 ^= carry;
                nbr = centerW[w]; carry = sum0 & nbr; sum0 ^= nbr; tmp = sum1 & carry; sum1 ^= carry; carry = sum2 & tmp; sum2 ^= tmp; sum3 ^= carry;
                nbr = southE[w];  carry = sum0 & nbr; sum0 ^= nbr; tmp = sum1 & carry; sum1 ^= carry; carry = sum2 & tmp; sum2 ^= tmp; sum3 ^= carry;
                nbr = south[w];   carry = sum0 & nbr; sum0 ^= nbr; tmp = sum1 & carry; sum1 ^= carry; carry = sum2 & tmp; sum2 ^= tmp; sum3 ^= carry;
                nbr = southW[w];  carry = sum0 & nbr; sum0 ^= nbr; tmp = sum1 & carry; sum1 ^= carry; carry = sum2 & tmp; sum2 ^= tmp; sum3 ^= carry;

                // Apply: Conway's rules evaluated for all 64 cells simultaneously.
                //   ~sum3 & ~sum2 & sum1      → count ∈ {2, 3}
                //   (sum0 | center[w])        → count==3 (sum0=1, always live) or count==2 (sum0=0, live only if was alive)
                ulong result = ~sum3 & ~sum2 & sum1 & (sum0 | center[w]);
                dst[w] = result;

                if (result != 0)
                {
                    isExtinct = false;
                }
            }
        }

        ArrayPool<ulong>.Shared.Return(northE);
        ArrayPool<ulong>.Shared.Return(northW);
        ArrayPool<ulong>.Shared.Return(centerE);
        ArrayPool<ulong>.Shared.Return(centerW);
        ArrayPool<ulong>.Shared.Return(southE);
        ArrayPool<ulong>.Shared.Return(southW);

        return new BitboardGeneration(
            width: Width,
            height: Height,
            rows: newRows,
            ulongsPerRow: _ulongsPerRow,
            isExtinct: isExtinct);
    }

    /// <summary>
    /// Computes the dual xxHash fingerprint of the current board state.
    /// </summary>
    private GenerationFingerprint ComputeFingerprint()
    {
        var bytes = MemoryMarshal.AsBytes(_rows);

        return new GenerationFingerprint
        {
            XxHash3  = XxHash3.HashToUInt64(bytes),
            XxHash64 = XxHash64.HashToUInt64(bytes),
        };
    }

    #endregion
}
