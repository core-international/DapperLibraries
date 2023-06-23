using DapperLibrary.Models;

namespace DapperLibrary.Internals.DataAccess
{
    public class OperatorUtility
    {
        public static string ToString(Operators value)
        {
            switch (value)
            {
                case Operators.NotEqual:
                    return "!=";
                case Operators.Equal:
                    return "=";
                case Operators.Greater:
                    return ">";
                case Operators.GreaterOrEqual:
                    return ">=";
                case Operators.Less:
                    return "<";
                case Operators.LessOrEqual:
                    return "<=";
                case Operators.Like:
                    return " LIKE ";
                case Operators.NotLike:
                    return " NOT LIKE ";
            }

            return "";
        }
    }
}