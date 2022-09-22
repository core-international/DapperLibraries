using System;
using System.Data.Common;

namespace DapperLibrary.Interfaces;

/// <summary>
///     IProviderFactory interface.
/// </summary>
public interface IProviderFactory
{
    /// <summary>
    ///     Returns a new instance of the provider's class that implements the
    ///     <see cref="T:System.Data.Common.DbCommandBuilder" /> class.
    /// </summary>
    /// <returns>A new instance of <see cref="T:System.Data.Common.DbCommandBuilder" />.</returns>
    DbCommandBuilder? CreateCommandBuilder();

    /// <summary>
    ///     Returns a new instance of the provider's class that implements the
    ///     <see cref="T:System.Data.Common.DbConnection" /> class.
    /// </summary>
    /// <returns>A new instance of <see cref="T:System.Data.Common.DbConnection" />.</returns>
    DbConnection? CreateConnection();

    /// <summary>
    ///     Returns a new instance of the provider's class that implements the
    ///     <see cref="T:System.Data.Common.DbDataAdapter" /> class.
    /// </summary>
    /// <returns>A new instance of <see cref="T:System.Data.Common.DbDataAdapter" />.</returns>
    DbDataAdapter? CreateDataAdapter();

    /// <summary>
    ///     Removes all events.
    /// </summary>
    void RemoveAllEvents();

    /// <summary>
    ///     Occurs when a row is updated.
    /// </summary>
    event EventHandler<RowUpdatedEventArgs>? RowUpdated;
}