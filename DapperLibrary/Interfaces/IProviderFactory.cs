using System;
using System.Data.Common;
using DapperLibrary.Model;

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
    /// Creates the parameter.
    /// </summary>
    /// <returns></returns>
    DbParameter CreateParameter();

    /// <summary>
    ///     Returns a new instance of the provider's class that implements the
    ///     <see cref="T:System.Data.Common.DbDataAdapter" /> class.
    /// </summary>
    /// <returns>A new instance of <see cref="T:System.Data.Common.DbDataAdapter" />.</returns>
    DbDataAdapter? CreateDataAdapter();

    /// <summary>
    /// Gets the type of the profider.
    /// </summary>
    /// <value>
    /// The type of the profider.
    /// </value>
    public Type ProfiderType { get; }

    /// <summary>
    /// Gets the database model.
    /// </summary>
    /// <value>
    /// The database model.
    /// </value>
    DatabaseModel DatabaseModel { get; }

    /// <summary>
    ///     Removes all events.
    /// </summary>
    void RemoveAllEvents();

    /// <summary>
    ///     Occurs when a row is updated.
    /// </summary>
    event EventHandler<RowUpdatedEventArgs>? RowUpdated;

    /// <summary>
    /// Occurs when a row is updating.
    /// </summary>
    event EventHandler<RowUpdatingEventArgs>? RowUpdating;
}