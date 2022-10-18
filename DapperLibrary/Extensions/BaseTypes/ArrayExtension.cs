using System;
using System.Collections.Generic;
using System.Linq;

namespace DapperLibrary.Extensions.BaseTypes;

/// <summary>
///     ArrayExtension class.
/// </summary>
public static class ArrayExtension
{
    /// <summary>
    ///     Slices the specified array.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source">The source.</param>
    /// <param name="index">The index.</param>
    /// <param name="length">The length.</param>
    /// <returns></returns>
    public static T[] Slice<T>(this T[] source, int index, int length)
    {
        var slice = new T[length];
        Array.Copy(source, index, slice, 0, length);
        return slice;
    }

    /// <summary>
    ///     Converts to chuncks.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array">The array.</param>
    /// <param name="chunkSize">Size of the chunk.</param>
    /// <returns></returns>
    public static List<T>[] Split<T>(this IEnumerable<T> array, int chunkSize)
    {
        var chunks = new List<List<T>>();
        var enumerable = array as T[] ?? array.ToArray();
        for (var i = 0; i < enumerable.Length; i += chunkSize)
        {
            chunks.Add(enumerable.Skip(i).Take(chunkSize).ToList());
        }

        return chunks.ToArray();
    }
}