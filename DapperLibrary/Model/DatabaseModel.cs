using System;

namespace DapperLibrary.Model;

/// <summary>
/// DatabaseModel class.
/// </summary>
public class DatabaseModel
{
    private string dumpedCommand = string.Empty;
    internal event EventHandler<CommandDumpArgs>? CommandDumped;

    /// <summary>
    /// Gets the dumped command.
    /// </summary>
    /// <value>
    /// The dumped command.
    /// </value>
    internal string DumpedCommand
    {
        get => dumpedCommand;
        set
        {
            CommandDumped?.Invoke(this, new CommandDumpArgs(value));
            dumpedCommand = value;
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether [dump command].
    /// </summary>
    /// <value>
    ///   <c>true</c> if [dump command]; otherwise, <c>false</c>.
    /// </value>
    internal bool DumpCommand { get; set; }

    /// <summary>
    ///     Gets or sets the begin delimiter.
    /// </summary>
    /// <value>The begin delimiter.</value>
    public string BeginDelimiter { get; set; } = "[";

    /// <summary>
    ///     Gets or sets the end delimiter.
    /// </summary>
    /// <value>The end delimiter.</value>
    public string EndDelimiter { get; set; } = "]";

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
    ///     Gets or sets the type of the decimal.
    /// </summary>
    /// <value>The type of the decimal.</value>
    public string DecimalType { get; set; } = "decimal(18, 6)";

    /// <summary>
    /// Gets or sets the tiny int.
    /// </summary>
    /// <value>
    /// The tiny int.
    /// </value>
    public string TinyInt { get; set; } = "tinyint";

    /// <summary>
    ///     Gets or sets the type of the double.
    /// </summary>
    /// <value>The type of the double.</value>
    public string DoubleType { get; set; } = "double";

    /// <summary>
    ///     Gets or sets the type of the single.
    /// </summary>
    /// <value>The type of the single.</value>
    public string SingleType { get; set; } = " single";

    /// <summary>
    /// Gets or sets the unique identifier.
    /// </summary>
    /// <value>
    /// The unique identifier.
    /// </value>
    public string UniqueIdentifier { get; set; } = " uniqueidentifier";

    /// <summary>
    ///     Gets or sets the type of the variable character.
    /// </summary>
    /// <value>The type of the variable character.</value>
    public string VarCharType { get; set; } = "nvarchar({0})";

    /// <summary>
    /// Gets or sets the type of the character.
    /// </summary>
    /// <value>
    /// The type of the character.
    /// </value>
    public string CharType { get; set; } = "nchar({0})";

    /// <summary>
    /// Gets or sets the variable binary.
    /// </summary>
    /// <value>
    /// The variable binary.
    /// </value>
    public string VarBinary { get; set; } = "varbinary({0})";

    /// <summary>
    /// Gets or sets the type of the text.
    /// </summary>
    /// <value>
    /// The type of the text.
    /// </value>
    public string TextType { get; set; } = "nvarchar(MAX)";

    /// <summary>
    ///     Gets or sets the type of the date time.
    /// </summary>
    /// <value>The type of the date time.</value>
    public string DateTimeType { get; set; } = "datetime";

    /// <summary>
    ///     Gets or sets the type of the big int.
    /// </summary>
    /// <value>The type of the big int.</value>
    public string BigIntType { get; set; } = "bigint";

    /// <summary>
    ///     Gets or sets the type of the int.
    /// </summary>
    /// <value>The type of the int.</value>
    public string IntType { get; set; } = "int";

    /// <summary>
    ///     Gets or sets the type of the small int.
    /// </summary>
    /// <value>The type of the small int.</value>
    public string SmallIntType { get; set; } = "smallint";

    /// <summary>
    ///     Gets or sets the type of the bit.
    /// </summary>
    /// <value>The type of the bit.</value>
    public string BitType { get; set; } = "bit";

    /// <summary>
    /// Determines the maximum of the parameters.
    /// </summary>
    /// <value>
    /// The maximum.
    /// </value>
    public string Max { get; set; } = "MAX";
}