using System.IO;

namespace DependencyInjectionLibrary.Internals;

internal class MemoryStreamDisposedAtCollection : MemoryStream
{
    public MemoryStreamDisposedAtCollection(byte[] buffer) : base(buffer)
    {
    }

    protected override void Dispose(bool disposing)
    {
        Seek(0, SeekOrigin.Begin);
    }

    ~MemoryStreamDisposedAtCollection()
    {
        base.Dispose(true);
    }
}