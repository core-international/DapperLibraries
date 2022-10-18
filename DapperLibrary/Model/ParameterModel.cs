using System;
using System.Data;
using System.Data.Common;
using System.Linq;

namespace DapperLibrary.Model;

/// <summary>
///     ParameterModel class.
/// </summary>
public class ParameterModel
{
    /// <summary>
    ///     The prepare command parameters
    /// </summary>
    private Func<IDbCommand, string, object[], string>? _prepareCommandParameters;

    /// <summary>
    ///     Initializes the <see cref="ParameterModel" /> class.
    /// </summary>
    static ParameterModel()
    {
        Instance = new ParameterModel();
    }

    /// <summary>
    ///     Prevents a default instance of the <see cref="ParameterModel" /> class from being created.
    /// </summary>
    private ParameterModel()
    {
    }

    /// <summary>
    ///     Gets the instance.
    /// </summary>
    /// <value>The instance.</value>
    public static ParameterModel Instance { get; }

    /// <summary>
    ///     Gets or sets the parameter prefix.
    /// </summary>
    /// <value>The parameter prefix.</value>
    public string ParameterPrefix { get; set; } = "@";

    /// <summary>
    /// Gets or sets a value indicating whether [add index].
    /// </summary>
    /// <value>
    ///   <c>true</c> if [add index]; otherwise, <c>false</c>.
    /// </value>
    public bool AddIndex { get; set; } = true;

    /// <summary>
    ///     Gets or sets the prepare command parameters.
    /// </summary>
    /// <value>The prepare command parameters.</value>
    public Func<IDbCommand, string, object[], string> PrepareCommandParameters
    {
        get
        {
            if (_prepareCommandParameters == null)
            {
                _prepareCommandParameters = DefaultPrepareCommandParameters;
            }

            return _prepareCommandParameters;
        }
        set => _prepareCommandParameters = value;
    }

    /// <summary>
    ///     Defaults the prepare command parameters.
    /// </summary>
    /// <param name="dbCommand">The database command.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="values">The values.</param>
    /// <returns>System.String.</returns>
    public string DefaultPrepareCommandParameters(IDbCommand dbCommand, string commandText, object[] values)
    {
        dbCommand.CommandText = commandText;
        for (var index = 0; index < values.Length; index++)
        {
            var value = values[index];
            var dbDataParameter = dbCommand.CreateParameter();
            dbDataParameter.ParameterName = $"{Instance.ParameterPrefix}Par{index}";
            dbDataParameter.Value = value;
            dbCommand.Parameters.Add(dbDataParameter);
        }

        dbCommand.CommandText = string.Format(dbCommand.CommandText,
            dbCommand.Parameters.Cast<DbParameter>().Select(p => (object)p.ParameterName).ToArray());
        return dbCommand.CommandText;
    }
}