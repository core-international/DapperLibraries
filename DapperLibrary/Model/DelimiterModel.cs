namespace DapperLibrary.Model;

/// <summary>
///     DelimiterModel class.
/// </summary>
public class DelimiterModel
{
    /// <summary>
    ///     Initializes the <see cref="DelimiterModel" /> class.
    /// </summary>
    static DelimiterModel()
    {
        Instance = new DelimiterModel();
    }

    /// <summary>
    ///     Prevents a default instance of the <see cref="DelimiterModel" /> class from being created.
    /// </summary>
    private DelimiterModel()
    {
    }

    /// <summary>
    ///     Gets the instance.
    /// </summary>
    /// <value>The instance.</value>
    public static DelimiterModel Instance { get; }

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
}