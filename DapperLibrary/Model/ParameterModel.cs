namespace DapperLibrary.Model;

/// <summary>
///     ParameterModel class.
/// </summary>
public class ParameterModel
{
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
}