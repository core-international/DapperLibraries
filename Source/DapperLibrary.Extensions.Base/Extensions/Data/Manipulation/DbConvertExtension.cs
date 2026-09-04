using DapperLibrary;

#pragma warning disable IDE0130
namespace System.Data;
#pragma warning restore IDE0130

public static class DbConvertExtension
{
    public static DbType TypeToDbType(this Type sourceType)
    {
        return DbConvertExtensionInternal.TypeToDbType(sourceType);
    }

    public static int CompareArrays(this object?[]? firstArray, object?[]? secondArray)
    {
        return DbConvertExtensionInternal.CompareArrays(firstArray, secondArray);
    }

    extension(object? value)
    {
        public object? ConvertToRightDbType(string typeName)
        {
            return DbConvertExtensionInternal.ConvertToRightType(value, typeName); ;
        }

        public object? ConvertToRightDbType(Type type)
        {
            return DbConvertExtensionInternal.ConvertToRightType(value, type.Name);
        }
    }

    public static T? ConvertTo<T>(this object? value)
    {
        return DbConvertExtensionInternal.ConvertTo<T>(value);
    }

    extension(object? value)
    {
        public object? ConvertToRightType(string typeName)
        {
            return DbConvertExtensionInternal.ConvertToRightType(value, typeName);
        }

        public object? ConvertToRightType(Type type)
        {
            return DbConvertExtensionInternal.ConvertToRightType(value, type.Name);
        }

        public string DescribeAsString()
        {
            return DbConvertExtensionInternal.DescribeAsString(value);
        }
    }

    public static string DumpIndexes(this int[]? startPosition)
    {
        return DbConvertExtensionInternal.DumpIndexes(startPosition);
    }

    public static int[]? IncrementIndexes(this Array arrayToExamine, ref int[]? arrayPositions)
    {
        return DbConvertExtensionInternal.IncrementIndexes(arrayToExamine, ref arrayPositions);
    }

    public static bool EnumTryParse<T>(string input, out T? theEnum)
    {
        return DbConvertExtensionInternal.EnumTryParse<T>(input, out theEnum);
    }
}