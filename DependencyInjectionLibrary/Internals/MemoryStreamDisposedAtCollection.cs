using System.IO;

namespace DependencyInjectionLibrary.Internals;

/// <summary>
///     MemoryStreamDisposedAtCollection class.
/// </summary>
/// <seealso cref="System.IO.MemoryStream" />
internal class MemoryStreamDisposedAtCollection : MemoryStream
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="MemoryStreamDisposedAtCollection" /> class.
    /// </summary>
    /// <param name="buffer">The array of unsigned bytes from which to create the current stream.</param>
    public MemoryStreamDisposedAtCollection(byte[] buffer) : base(buffer)
    {
    }

    /// <summary>
    ///     Releases the unmanaged resources used by the <see cref="T:System.IO.MemoryStream"></see> class and optionally
    ///     releases the managed resources.
    /// </summary>
    /// <param name="disposing">
    ///     true to release both managed and unmanaged resources; false to release only unmanaged
    ///     resources.
    /// </param>
    protected override void Dispose(bool disposing)
    {
        Seek(0, SeekOrigin.Begin);
    }

    /// <summary>
    ///     Finalizes an instance of the <see cref="MemoryStreamDisposedAtCollection" /> class.
    /// </summary>
    ~MemoryStreamDisposedAtCollection()
    {
        base.Dispose(true);
    }
}