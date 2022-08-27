namespace DapperLibrary.Model;

/// <summary>
///     DbTypesModel class.
/// </summary>
public class DbTypesModel
{
    /// <summary>
    ///     Initializes the <see cref="DbTypesModel" /> class.
    /// </summary>
    static DbTypesModel()
    {
        Instance = new DbTypesModel();
    }

    /// <summary>
    ///     Prevents a default instance of the <see cref="DbTypesModel" /> class from being created.
    /// </summary>
    private DbTypesModel()
    {
    }

    /// <summary>
    ///     Gets the instance.
    /// </summary>
    /// <value>The instance.</value>
    public static DbTypesModel Instance { get; }

    /// <summary>
    ///     Gets or sets the type of the decimal.
    /// </summary>
    /// <value>The type of the decimal.</value>
    public string DecimalType { get; set; } = "decimal(18, 6)";

    /// <summary>
    ///     Gets or sets the type of the double.
    /// </summary>
    /// <value>The type of the double.</value>
    public string DoubleType { get; set; } = "double";

    /// <summary>
    ///     Gets or sets the type of the single.
    /// </summary>
    /// <value>The type of the single.</value>
    public string SingleType { get; set; } = $" {"single"}";

    /// <summary>
    ///     Gets or sets the type of the variable character.
    /// </summary>
    /// <value>The type of the variable character.</value>
    public string VarCharType { get; set; } = "nvarchar({0})";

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
}