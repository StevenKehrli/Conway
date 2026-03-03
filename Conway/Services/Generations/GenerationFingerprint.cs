namespace Conway.Services;

/// <summary>
/// A dual xxHash fingerprint of a board state, used for cycle detection.
/// </summary>
/// <remarks>
/// Two independent 64-bit hashes give a combined collision probability of ~1-in-2^128
/// per comparison — negligible for any realistic simulation length.
/// The default value <c>{ XxHash3 = 0, XxHash64 = 0 }</c> represents an extinct board.
/// </remarks>
public readonly record struct GenerationFingerprint
{
    /// <summary>Gets the xxHash3 component of the fingerprint.</summary>
    public required ulong XxHash3 { get; init; }

    /// <summary>Gets the xxHash64 component of the fingerprint.</summary>
    public required ulong XxHash64 { get; init; }
}
