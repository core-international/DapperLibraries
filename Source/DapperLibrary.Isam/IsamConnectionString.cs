using System;
using Isam.Data.IsamClient;

namespace DapperLibrary.Isam;

/// <summary>
/// Writes the connection string for an ISAM source, the way the Jet and ACE providers spell it.
/// </summary>
/// <remarks>
/// Composed with the provider's own <see cref="IsamConnectionStringBuilder" /> rather than by concatenation, so
/// a data source holding a semicolon or a quote is escaped as that builder escapes it. A format is named one of
/// two ways and the provider accepts both: a Jet/ACE ISAM name in <c>Extended Properties</c>
/// (<c>dBASE IV;</c>, <c>Excel 12.0 Xml;</c>) or the typed <c>Format</c> keyword (<c>Format=Lotus</c>).
/// </remarks>
public static class IsamConnectionString
{
    /// <summary>A connection string naming the format by its Jet/ACE ISAM name.</summary>
    /// <param name="dataSource">The directory or file the tables live in.</param>
    /// <param name="isamName">The ISAM name, with or without its trailing semicolon.</param>
    /// <param name="configure">Anything else to set - read-only, locking, code page, header row.</param>
    public static string ForIsamName(string dataSource, string isamName,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        if (isamName == null)
        {
            throw new ArgumentNullException(nameof(isamName));
        }

        return Build(dataSource, builder => builder.ExtendedProperties =
            isamName.EndsWith(";", StringComparison.Ordinal) ? isamName : isamName + ";", configure);
    }

    /// <summary>A connection string naming the format by the typed <c>Format</c> keyword.</summary>
    /// <param name="dataSource">The directory or file the tables live in.</param>
    /// <param name="format">The format, which must be a real one rather than
    /// <see cref="IsamFormat.Unspecified" />.</param>
    /// <param name="configure">Anything else to set - read-only, locking, code page, header row.</param>
    public static string ForFormat(string dataSource, IsamFormat format,
        Action<IsamConnectionStringBuilder>? configure = null)
    {
        if (format == IsamFormat.Unspecified)
        {
            throw new ArgumentException(
                "Unspecified leaves the format to be read from the data source, which a context cannot do on the caller's behalf.",
                nameof(format));
        }

        return Build(dataSource, builder => builder.Format = format, configure);
    }

    private static string Build(string dataSource, Action<IsamConnectionStringBuilder> name,
        Action<IsamConnectionStringBuilder>? configure)
    {
        if (string.IsNullOrEmpty(dataSource))
        {
            throw new ArgumentNullException(nameof(dataSource));
        }

        var builder = new IsamConnectionStringBuilder { DataSource = dataSource };
        name(builder);

        // Last, so a caller can override anything the format set for it.
        configure?.Invoke(builder);
        return builder.ConnectionString;
    }
}
