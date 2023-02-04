#if NET35
using System;
using System.IO;

namespace SpreadsheetLibrary.Internals.Extensions;

internal static class Net35StreamExtension
{
    public static void CopyTo(this Stream? sourceStream, Stream destination, int bufferSize = 81920)
    {
        if (destination == null)
        {
            throw new ArgumentNullException(nameof(destination));
        }

        if (!(sourceStream?.CanRead ?? false) && !(sourceStream?.CanWrite ?? false))
        {
            throw new ObjectDisposedException(null, "ObjectDisposed_StreamClosed");
        }

        if (!destination.CanRead && !destination.CanWrite)
        {
            throw new ObjectDisposedException(nameof(destination), "ObjectDisposed_StreamClosed");
        }

        if (!(sourceStream?.CanRead ?? false))
        {
            throw new NotSupportedException("NotSupported_UnreadableStream");
        }

        if (!destination.CanWrite)
        {
            throw new NotSupportedException("NotSupported_UnwritableStream");
        }

        sourceStream!.InternalCopyTo(destination, bufferSize);
    }

    private static void InternalCopyTo(this Stream sourceStream, Stream destination, int bufferSize)
    {
        var buffer = new byte[bufferSize];
        int count;
        while ((count = sourceStream.Read(buffer, 0, buffer.Length)) != 0)
        {
            destination.Write(buffer, 0, count);
        }
    }
}
#endif