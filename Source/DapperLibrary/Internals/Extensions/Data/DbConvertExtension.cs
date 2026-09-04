using System;
using System.Data;

namespace DapperLibrary;

internal static class DbConvertExtensionInternal
{
    public static DbType TypeToDbType(this Type sourceType)
    {
        if (sourceType == typeof(string))
        {
            return DbType.String;
        }

        if (sourceType == typeof(byte[]))
        {
            return DbType.Binary;
        }

        if (sourceType == typeof(bool))
        {
            return DbType.Boolean;
        }

        if (sourceType == typeof(byte))
        {
            return DbType.Byte;
        }

        if (sourceType == typeof(DateTime))
        {
            return DbType.DateTime;
        }

        if (sourceType == typeof(decimal))
        {
            return DbType.Decimal;
        }

        if (sourceType == typeof(float))
        {
            return DbType.Single;
        }

        if (sourceType == typeof(double))
        {
            return DbType.Double;
        }

        if (sourceType == typeof(short))
        {
            return DbType.Int16;
        }

        if (sourceType == typeof(int))
        {
            return DbType.Int32;
        }

        if (sourceType == typeof(long))
        {
            return DbType.Int64;
        }

        return DbType.Object;
    }

    public static int CompareArrays(this object?[]? firstArray, object?[]? secondArray)
    {
        firstArray ??= new object[0];

        secondArray ??= new object[0];
        if (firstArray.Length != secondArray.Length)
        {
            if (firstArray.Length > secondArray.Length)
            {
                return -1;
            }

            return 1;
        }
        for (var i = 0; i < Math.Max(firstArray.Length, secondArray.Length); i++)
        {
            Type? firstType = null;
            if (firstArray[i] == DBNull.Value)
            {
                firstArray[i] = null;
            }
            if (secondArray[i] == DBNull.Value)
            {
                secondArray[i] = null;
            }
            if (firstArray.Length >= i && firstArray[i] != null)
            {
                firstType = firstArray[i]?.GetType();
            }

            if (firstType == null && secondArray.Length >= i && secondArray[i] != null)
            {
                firstType = secondArray[i]?.GetType();
            }

            firstType ??= typeof(object);

            var c = firstType.Compare(firstArray[i], secondArray[i]);
            if (c != 0)
            {
                return c;
            }
        }

        return 0;
    }

    extension(object? value)
    {
        public object? ConvertToRightDbType(string typeName)
        {
            var returnValue = ConvertToRightType(value, typeName);
            return returnValue ?? null;
        }

        public object? ConvertToRightDbType(Type type)
        {
            var returnValue = ConvertToRightType(value, type.Name);

            return returnValue;
        }
    }

    public static T? ConvertTo<T>(this object? value)
    {
        if (value == null || value == DBNull.Value)
        {
            return default;
        }

        var type = typeof(T);
        if (type.Name.StartsWith(nameof(Nullable)) && type.Name != nameof(Nullable))
        {
#if NET45 || NETSTANDARD
            type = type.GenericTypeArguments[0];
#else
            type = type.GetGenericArguments()[0];
#endif
        }

        if (value is T valueCasted)
        {
            return valueCasted;
        }

        if (type.IsEnum && value is string && EnumTryParse<T>((string)value, out var enumValue))
        {
            return enumValue;
        }

        var convertToRightType = ConvertToRightType(value, type.Name);
        if (convertToRightType is T convertTo)
        {
            return convertTo;
        }

        if (type.IsEnum && value is string && EnumTryParse((string)value, out T? returnValue))
        {
            return returnValue;
        }

        if (type.IsEnum && (value is int || value is uint))
        {
            return (T)value;
        }

        return default;
    }

    extension(object? value)
    {
        public object? ConvertToRightType(string typeName)
        {
            if (value == DBNull.Value || value == null)
            {
                return null;
            }

            switch (typeName)
            {
                case "Int32":
                    return Convert.ToInt32(value);

                case "Int16":
                    return Convert.ToInt16(value);

                case "Int64":
                    return Convert.ToInt64(value);

                case "Byte":
                    return Convert.ToByte(value);

                case "Boolean":
                    return Convert.ToBoolean(value);

                case "Single":
                    return Convert.ToSingle(value);

                case "Double":
                    return Convert.ToDouble(value);

                case "Decimal":
                    return Convert.ToDecimal(value);

                case "DateTimeOffset":
                    return DateTime.SpecifyKind(Convert.ToDateTime(value), DateTimeKind.Local);

                case "DateTime":
                    if (value.GetType() != typeof(string) || (string)value != string.Empty)
                    {
                        return Convert.ToDateTime(value);
                    }

                    return null;

                case "String":
                    return Convert.ToString(value);

                case "string":
                    return Convert.ToString(value);

                case "UInt32":
                    return Convert.ToUInt32(value);

                case "UInt16":
                    return Convert.ToUInt16(value);

                case "UInt64":
                    return Convert.ToUInt64(value);

                case "SByte":
                    return Convert.ToSByte(value);
            }

            if (value.GetType().Name != typeName)
            {
                return null;
            }
            return value;
        }

        public object? ConvertToRightType(Type type)
        {
            return ConvertToRightType(value, type.Name);
        }

        public string DescribeAsString()
        {
            if (value == null)
            {
                return "[NULL]";
            }

            if (value.GetType().IsSubclassOf(typeof(Array)))
            {
                var ret = "[Array - Dimensions:" + ((Array)value).Rank + "]";
                int[]? indexes = null;
                indexes = IncrementIndexes((Array)value, ref indexes);
                while (indexes != null)
                {
                    ret = ret + DumpIndexes(indexes) + ":" + DescribeAsString(((Array)value).GetValue(indexes));
                    indexes = IncrementIndexes((Array)value, ref indexes);
                    if (indexes != null)
                    {
                        ret += ", ";
                    }
                }

                return ret;
            }

            switch (value.GetType().Name)
            {
                case "Int32":
                    break;

                case "Int16":
                    break;

                case "Int64":
                    break;

                case "Byte":
                    break;

                case "UInt32":
                    break;

                case "UInt16":
                    break;

                case "UInt64":
                    break;

                case "SByte":
                    break;

                case "Boolean":
                    break;

                case "Single":
                    break;

                case "Double":
                    break;

                case "Decimal":
                    break;

                case "DateTime":
                    break;

                case "String":
                    return "\"" + Convert.ToString(value) + "\"";

                case "Char":
                    return "\'" + Convert.ToString(value) + "\'";
            }

            return Convert.ToString(value);
        }
    }

    public static string DumpIndexes(this int[]? startPosition)
    {
        var ret = "{";
        for (var i = 0; i < (startPosition?.Length??0); i++)
        {
            ret += startPosition?[i];
            if (i < (startPosition?.Length??0) - 1)
            {
                ret += ", ";
            }
        }
        ret += "}";

        return ret;
    }

    public static int[]? IncrementIndexes(this Array arrayToExamine, ref int[]? arrayPositions)
    {
        if (arrayPositions == null)
        {
            var nd = arrayToExamine.Rank;
            arrayPositions = new int[nd];
            for (var i = 0; i < arrayToExamine.Rank; i++)
            {
                if (arrayToExamine.GetLength(i) == 0)
                {
                    return null;
                }
            }

            return arrayPositions;
        }

        for (var i = arrayPositions.Length - 1; i >= 0; i--)
        {
            if (arrayPositions[i] < arrayToExamine.GetLength(i) - 1)
            {
                if (arrayPositions[i] == 0)
                {
                    for (var j = i + 1; j < arrayPositions.Length; j++)
                    {
                        arrayPositions[j] = 0;
                    }
                }

                arrayPositions[i]++;
                return arrayPositions;
            }
        }

        return null;
    }

    public static bool EnumTryParse<T>(string input, out T? theEnum)
    {
        foreach (var en in Enum.GetNames(typeof(T)))
        {
            if (en.Equals(input, StringComparison.CurrentCultureIgnoreCase))
            {
                theEnum = (T)Enum.Parse(typeof(T), input, true);
                return true;
            }
        }

        theEnum = default;
        return false;
    }
}