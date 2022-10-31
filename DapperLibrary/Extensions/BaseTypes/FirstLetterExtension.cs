namespace DapperLibrary.Extensions.BaseTypes;

public static class FirstLetterExtension
{
    /// <summary>
    ///     Ensures the first letter upper.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns></returns>
    public static string EnsureFirstLetterUpper(this string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        value = value!.Substring(0, 1).ToUpper() + (value.Length > 1 ? value.Substring(1) : string.Empty);
        return value;
    }
}