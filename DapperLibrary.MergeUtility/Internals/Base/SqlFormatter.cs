using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using DapperLibrary.Model;

namespace DapperLibrary.Base;

public class SqlFormatter
{
    private int _caseLevel;
    private int _parenLevel;
    private int _procLevel;
    private StringBuilder? _result;
    private string? _stmt;
    public string? LastResult { get; private set; }

    public bool Success { get; private set; }

    private int TabLevel { get; set; }

    public string? Format(string? sql, string? options = null)
    {
        string? token; var stmtIndex = 0; int tknIndex; int tmpIndex;
        var previousToken = string.Empty; var cte = -1;
        var currentKeyword = new List<string> { string.Empty };
        var args = new KeyValuePairs.List(options);

        string[] sqlFunctions =
        {
            "Min", "Max", "Sum", "Count",
            "CharIndex", "Upper", "Lower", "Replace", "Len", "Left", "Right", "RTrim", "LTrim", "Substring",
            "GetDate", "DateAdd", "DateDiff", "DatePart", "Year", "Month", "Day", "Hour", "Minute", "Second",
            "IsNull", "Coalesce", "Cast", "Convert"
        };

        Success = false;
        _stmt = sql;
        _result = new StringBuilder(string.Empty);

        sql = (sql ?? string.Empty).Replace("''", Ascii.SUB.ToString());

        try
        {
            sql = UnFormat(sql);
        }
        catch (Exception ex)
        {
            return Fail(ex.Message);
        }

        while (stmtIndex < sql.Length)
        {
            while (stmtIndex < sql.Length && sql.Substring(stmtIndex, 1) == " ")
            {
                stmtIndex++;
            }

            if (sql.IndexOf(" ", stmtIndex, StringComparison.Ordinal) > -1)
            {
                token = sql.Substring(stmtIndex, sql.IndexOf(" ", stmtIndex, StringComparison.Ordinal) - stmtIndex);
            }
            else
            {
                token = sql.Substring(stmtIndex, sql.Length - stmtIndex);
            }

            if (token.StartsWith("--"))
            {
                tknIndex = sql.IndexOf("\r\n", stmtIndex, StringComparison.Ordinal) + 2;
                if (tknIndex < stmtIndex)
                {
                    tknIndex = sql.Length;
                }

                if (!args.GetBoolean("RemoveComments", false))
                {
                    _result.Append(sql.Substring(stmtIndex, tknIndex - stmtIndex));
                }

                stmtIndex = tknIndex;
                continue;
            }

            if (token.StartsWith("/*"))
            {
                tknIndex = sql.IndexOf("*/", stmtIndex, StringComparison.Ordinal) + 2;
                if (!args.GetBoolean("RemoveComments", false))
                {
                    _result.Append(sql.Substring(stmtIndex, tknIndex - stmtIndex));
                }

                stmtIndex = tknIndex;
                continue;
            }

            if (NetDelims(token, "'", "'") != 0)
            {
                tmpIndex = stmtIndex + token.Length;
                tknIndex = sql.IndexOf("'", tmpIndex, StringComparison.Ordinal) + 1;
                token += sql.Substring(tmpIndex, tknIndex - tmpIndex);
            }

            if (NetDelims(token, "\"", "\"") != 0)
            {
                tmpIndex = stmtIndex + token.Length;
                tknIndex = sql.IndexOf("\"", tmpIndex, StringComparison.Ordinal) + 1;
                token += sql.Substring(tmpIndex, tknIndex - tmpIndex);
            }

            if (NetDelims(token, "[", "]") != 0)
            {
                tmpIndex = stmtIndex + token.Length;
                tknIndex = sql.IndexOf("]", tmpIndex, StringComparison.Ordinal) + 1;
                token += sql.Substring(tmpIndex, tknIndex - tmpIndex);
            }

            if (token.Left(1) == ",")
            {
                token = ",";
            }

            token = previousToken + token;
            stmtIndex -= previousToken.Length;
            previousToken = string.Empty;

            if ((token.Right(5)).Equals("(case", StringUtility.IgnoreCase))
            {
                token = token.Left(-4);
            }

            if (token != null && (token.Contains("(") || token.Contains(")")))
            {
                _parenLevel += NetParens(token);
                if (_parenLevel < 0)
                {
                    return Fail("Unexpected closing parenthesis.");
                }
            }

            foreach (var func in sqlFunctions)
            {
                token = token.Replace(func + "(", func + "(", StringUtility.IgnoreCase);
            }

            if (token == string.Empty)
            {
                if (stmtIndex < sql.Length)
                {
                    return Fail("Parsed element collapsed to empty string.");
                }

                break;
            }

            stmtIndex = stmtIndex + token?.Length??0;
            Debug.Print(token);

            switch (token?.ToLower())
            {
                case "order":
                case "group":
                case "outer":
                case "inner":
                case "left":
                case "right":
                case "cross":
                case "left outer":
                case "right outer":
                    previousToken = token.ToLower() + " ";
                    continue;

                case "union":
                    if (sql.Substring(stmtIndex + 1, 3).Equals("all", StringUtility.IgnoreCase))
                    {
                        previousToken = token.ToLower() + " ";
                        continue;
                    }

                    break;

                case "insert":
                    if (sql.Substring(stmtIndex + 1, 4).Equals("into", StringUtility.IgnoreCase))
                    {
                        previousToken = token.ToLower() + " ";
                        continue;
                    }

                    break;
            }

            switch (token?.ToLower())
            {
                case "select":
                    if (cte == TabLevel)
                    {
                        token = Tabs(true) + token.ToLower();
                        cte = -1;
                    }
                    else if (currentKeyword[TabLevel] == string.Empty)
                    {
                        token = Tabs() + token.ToLower();
                    }
                    else if (currentKeyword[TabLevel] == "if")
                    {
                        token = Tabs(true) + "\t" + token.ToLower();
                    }
                    else if (!currentKeyword[TabLevel].In(new[] { "select", "insert", "insert into", "if" }))
                    {
                        token = (_result.GreaterThan(string.Empty) &
                                 _result.ToString().Right(4) !=
                                 StringUtility.NewLine.Repeat(2)
                            ? StringUtility.NewLine
                            : string.Empty) + Tabs(true, 1) + token.ToLower();
                    }
                    else
                    {
                        token = Tabs(true) + token.ToLower();
                    }

                    currentKeyword[TabLevel] = "select";
                    break;

                case "from":
                case "where":
                case "order by":
                case "group by":
                case "having":
                case "with":
                case "with;":
                case "for":
                case "into":
                case "over":
                    if (token.ToLower() == "with")
                    {
                        cte = TabLevel;
                    }

                    currentKeyword[TabLevel] = token.ToLower();
                    token = Tabs(true) + token.ToLower();
                    break;

                case "create":
                case "insert":
                case "insert into":
                case "update":
                case "delete":
                case "drop":
                    var buffer = currentKeyword[TabLevel];
                    currentKeyword[TabLevel] = token.ToLower();
                    if (buffer != "if")
                    {
                        token = (_result.GreaterThan(string.Empty) &
                                 !buffer.In(new[] { "select", "if" }) &
                                 _result.ToString().Right(2) != StringUtility.NewLine
                            ? StringUtility.NewLine
                            : string.Empty) + Tabs(true) + token.ToLower();
                    }
                    else
                    {
                        token = Tabs(true) + "\t" + token.ToLower();
                    }

                    break;

                case "and":
                case "or":
                    if (args.GetBoolean("LeadingCommas", false))
                    {
                        if (currentKeyword[TabLevel] == "where")
                        {
                            token = token.ToLower() + Tabs(true) + "\t";
                        }
                        else
                        {
                            token = token.ToLower();
                        }
                    }
                    else
                    {
                        if (currentKeyword[TabLevel] == "where")
                        {
                            token = Tabs(true) + "\t" + token.ToLower();
                        }
                        else
                        {
                            token = token.ToLower();
                        }
                    }

                    break;

                case "case":
                    token = (currentKeyword[TabLevel] == "func" ? Tabs(true) + "\t" : string.Empty) + token.ToLower();
                    _caseLevel++;
                    break;

                case "when":
                    if (_caseLevel == 0)
                    {
                        return Fail("Unexpected when without case.");
                    }

                    token = Tabs(true) + "\t\t" + token.ToLower();
                    break;

                case "not":
                case "exists":
                case "top":
                case "as":
                case "in":
                case "on":
                case "unique":
                case "distinct":
                case "within":
                case "group":
                case "all":
                case "percent":
                case "asc":
                case "desc":
                case "with ties":
                case "partition":
                case "by":
                case "is":
                case "index":
                case "table":
                    token = token.ToLower();
                    break;

                case "union":
                case "union all":
                case "except":
                case "intersect":
                    token = StringUtility.NewLine + Tabs(true) + token.ToLower() + StringUtility.NewLine +
                            StringUtility.NewLine;
                    break;

                case "set":
                    if (sql.Substring(stmtIndex + 1, 1) == "@")
                    {
                        token = Tabs(true) + token.ToUpper();
                    }
                    else
                    {
                        currentKeyword[TabLevel] = token.ToLower();
                        token = Tabs(true) + token.ToLower();
                    }

                    break;

                case "else":
                    if (_caseLevel > 0)
                    {
                        token = Tabs(true) + "\t\t" + token.ToLower();
                    }
                    else
                    {
                        _procLevel--;
                        token = Tabs(true) + token.ToUpper() + StringUtility.NewLine;
                        _procLevel++;
                    }

                    break;

                case "then":
                    if (_caseLevel > 0)
                    {
                        token = token.ToLower();
                    }
                    else
                    {
                        token = token.ToUpper();
                    }

                    break;

                case "end":
                case "end)":
                case "end,":
                case "end),":
                    if (_caseLevel > 0)
                    {
                        token = Tabs(true) + "\t" + token.ToLower();
                        _caseLevel--;
                    }
                    else
                    {
                        _procLevel--;
                        token = Tabs(true) + token.ToUpper() + StringUtility.NewLine;
                        if (_procLevel < 0)
                        {
                            return Fail("Unexpected T-SQL END.");
                        }
                    }

                    break;

                case "cursor":
                case "option":
                    token = token.ToUpper();
                    break;

                case "declare":
                    if (currentKeyword[TabLevel].GreaterThan(string.Empty))
                    {
                        token = StringUtility.NewLine + Tabs(true) + token.ToUpper();
                        currentKeyword[TabLevel] = string.Empty;
                    }
                    else
                    {
                        token = Tabs(true) + token.ToUpper();
                    }

                    break;

                case "use":
                case "if":
                case "exec":
                case "dbcc":
                case "open":
                case "close":
                case "fetch":
                case "deallocate":
                    currentKeyword[TabLevel] = token.ToLower();
                    token = (_result.ToString().Right(4) !=
                             StringUtility.NewLine + StringUtility.NewLine
                                ? StringUtility.NewLine
                                : string.Empty) + Tabs(true) +
                            token.ToUpper();
                    break;

                case "begin":
                    token = (currentKeyword[TabLevel] != "if" ? StringUtility.NewLine : string.Empty) + Tabs(true) +
                            token.ToUpper() +
                            StringUtility.NewLine;
                    _procLevel++;
                    currentKeyword[TabLevel] = string.Empty;
                    break;

                case "return":
                    token = StringUtility.NewLine + Tabs(true) + token.ToUpper() + StringUtility.NewLine +
                            StringUtility.NewLine;
                    break;

                case "join":
                case "inner join":
                case "outer join":
                case "left join":
                case "right join":
                case "left outer join":
                case "right outer join":
                case "cross join":
                case "cross apply":
                case "outer apply":
                    if (args.GetBoolean("LeadingJoins", true))
                    {
                        token = Tabs(true) + "\t" + token.ToLower();
                    }
                    else
                    {
                        token = token.ToLower() + Tabs(true) + "\t";
                    }

                    break;

                case "values":
                    token = StringUtility.NewLine + token.ToLower() + Tabs(true) + "\t";
                    break;

                case "null":
                    token = token.ToUpper();
                    break;

                default:
                    if (currentKeyword[TabLevel] == "insert into" &&
                        token.Left(1) != "(" & token.Right(1) != ")" &&
                        sql[stmtIndex] != '.' &&
                        sql[stmtIndex] != '[' && sql[stmtIndex] != ']')
                    {
                        token = token + Tabs(true) + "\t";
                    }

                    break;
            }

            if ((token??string.Empty).Equals("(select", StringUtility.IgnoreCase))
            {
                TabLevel++;
                token = (_result.ToString().Right(1) != "\t" ? Tabs(true) : string.Empty) + "(" +
                        StringUtility.NewLine + Tabs() +
                        "select";
                currentKeyword.Add("select");
            }

            if ((token ?? string.Empty).Equals("(partition", StringUtility.IgnoreCase))
            {
                TabLevel++;
                token = (_result.ToString().Right(1) != "\t" ? Tabs(true) : string.Empty) + "(" +
                        StringUtility.NewLine + Tabs() +
                        "partition";
                currentKeyword.Add("partition");
            }

            while (_parenLevel > TabLevel)
            {
                TabLevel++;
                currentKeyword.Add("func");
            }

            tknIndex = 0;
            var intBuffer = (token ?? string.Empty).IndexOf("(", StringComparison.Ordinal);
            tknIndex = (token ?? string.Empty).IndexOf(")", tknIndex, StringComparison.Ordinal);
            while (_parenLevel < TabLevel)
            {
                while (intBuffer > 0 & intBuffer <= tknIndex)
                {
                    intBuffer = (token ?? string.Empty).IndexOf("(", intBuffer + 1, StringComparison.Ordinal);
                    tknIndex = (token ?? string.Empty).IndexOf(")", tknIndex + 1, StringComparison.Ordinal);
                }

                if (currentKeyword[TabLevel] != "func")
                {
                    token = token.Left(tknIndex) + StringUtility.NewLine + Tabs() +
                            token.Right((token ?? string.Empty).Length - tknIndex);
                }

                currentKeyword.RemoveAt(TabLevel);
                TabLevel--;
                tknIndex = (token ?? string.Empty).IndexOf(")", tknIndex + 1, StringComparison.Ordinal);
            }

            if (currentKeyword[TabLevel].In(new[] { "select", "set" }, StringUtility.IgnoreCase) &
                _parenLevel == TabLevel &
                token.Right(1) == ",")
            {
                if (args.GetBoolean("LeadingCommas", false))
                {
                    token = token.Left(-1);
                    token += StringUtility.NewLine + Tabs() + "\t,";
                }
                else
                {
                    token += StringUtility.NewLine + Tabs() + "\t";
                }
            }

            if (token.Right(2) != StringUtility.NewLine
                & token.Right(1) != "\t"
                & token.Right(1) != "("
                & token.Right(1) != ";"
                & token.Right(1) != "."
                & sql.Substring(Math.Min(stmtIndex + 1, sql.Length - 1), 1) != ","
                & sql.Substring(Math.Min(stmtIndex + 1, sql.Length - 1), 1) != ")")
            {
                token += " ";
            }

            if (token.Left(1).In(new[] { ".", ",", ")", "]" }) &
                _result.ToString().Right(1) == " ")
            {
                _result.Length--;
            }

            if (token.Left(1) == "(" & _result.ToString().Right(4) == " as ")
            {
                token = Tabs(true) + token;
            }

            if (token == ";")
            {
                if (_result.ToString().Right(1) == " ")
                {
                    _result.Length--;
                }

                token = token + StringUtility.NewLine;
            }

            _result.Append(token);
        }

        _result = _result.Replace(Ascii.SUB.ToString(), "''");

        if (TabLevel != 0)
        {
            return Fail("Unbalanced indentation.");
        }

        if (_parenLevel != 0)
        {
            return Fail("Unbalanced parentheses.");
        }

        if (_procLevel != 0)
        {
            return Fail("Unbalanced statement blocks.");
        }

        if (_caseLevel != 0)
        {
            return Fail("Unclosed case statement.");
        }

        _result = _result.Replace("/*", "\r\n/*");
        _result = _result.Replace("\r\n\r\n/*", "\r\n/*");

        Success = true;
        LastResult = _result.ToString().Trim();
        return LastResult;
    }

    private string Fail(string message)
    {
        LastResult = $"Formatting terminated on error: {message}\r\n\r\n{_stmt.Ellipses(50, 50)}";
        Success = false;
        return $"/*\r\nFormatting terminated on error: {message}\r\n*/\r\n\r\n{_stmt}";
    }

    private int NetDelims(string? s, string t1, string t2)
    {
        int index;
        var result = 0;
        string? literal = null;

        if (!s.Contains(new[] { t1, t2 }))
        {
            return 0;
        }

        for (index = 0; index < (s?.Length??0); index++)
        {
            var chr = s?.Substring(index, 1);
            var str = index < s?.Length - 2 ? s?.Substring(index, 2) : null;

            if (chr.In("'\""))
            {
                if (literal == null)
                {
                    if (chr.In(t1 + t2))
                    {
                        result++;
                    }

                    literal = chr;
                }
                else if (chr == literal)
                {
                    if (chr.In(t1 + t2))
                    {
                        result--;
                    }

                    literal = null;
                }
            }

            if (chr == "[" && literal == null)
            {
                if (chr == t1)
                {
                    result++;
                }

                literal = chr;
            }

            if (chr == "]" && literal == "[")
            {
                if (chr == t2)
                {
                    result--;
                }

                literal = null;
            }

            if (str == null)
            {
                continue;
            }

            if (str.In("--/*") && literal == null)
            {
                if (str == t1)
                {
                    result++;
                }

                literal = str;
            }

            if (str == "\r\n" && literal.In("--/*"))
            {
                if (chr == t2)
                {
                    result--;
                }

                literal = null;
            }
        }

        return result;
    }

    private int NetParens(string? s)
    {
        int index;
        var result = 0;
        string? literal = null;

        for (index = 0; index < s?.Length; index++)
        {
            switch (literal)
            {
                case null:
                    if (index < s.Length - 1 && s.Substring(index, 1).In("'\"["))
                    {
                        literal = s.Substring(index, 1);
                    }

                    if (index < s.Length - 2 && s.Substring(index, 2).In("--/*"))
                    {
                        literal = s.Substring(index, 2);
                    }

                    break;

                case "'":
                    if (s.Substring(index, 1) == "'")
                    {
                        literal = null;
                    }

                    break;
                case "\"":
                    if (s.Substring(index, 1) == "\"")
                    {
                        literal = null;
                    }

                    break;
                case "[":
                    if (s.Substring(index, 1) == "]")
                    {
                        literal = null;
                    }

                    break;
                case "--":
                    if (s.Substring(index, 2) == "\r\n")
                    {
                        literal = null;
                    }

                    break;
                case "/*":
                    if (s.Substring(index, 2) == "*/")
                    {
                        literal = null;
                    }

                    break;
            }

            if (literal == null)
            {
                if (s.Substring(index, 1) == "(")
                {
                    result++;
                }

                if (s.Substring(index, 1) == ")")
                {
                    result--;
                }
            }
        }

        return result;
    }

    private string Tabs(bool newline = false, int maxnewlines = 2)
    {
        var indent = TabLevel + _procLevel + _caseLevel;

        return (newline & (_result?.GreaterThan(string.Empty)??false) &
                (_result??new StringBuilder()).ToString().Right(maxnewlines * 2) !=
                StringUtility.NewLine.Repeat(maxnewlines)
            ? StringUtility.NewLine
            : string.Empty) + "\t".Repeat(indent);
    }

    private string UnFormat(string? str)
    {
        var index = 0;
        int eot;
        var result = new StringBuilder();

        while (index < str?.Length)
        {
            var ch = str.Substring(index, 1);

            if (ch == "/" && str.Substring(index, 2) == "/*")
            {
                eot = str.IndexOf("*/", index, StringComparison.Ordinal) + 2;
                if (eot < index)
                {
                    throw new Exception("Unterminated comment (/*).");
                }

                result.Append(str.Substring(index, eot - index));
                index = eot;
                continue;
            }

            if (ch == "-" && str.Substring(index, 2) == "--")
            {
                eot = str.IndexOf("\r\n", index, StringComparison.Ordinal) + 2;
                if (eot < index)
                {
                    eot = str.Length;
                }

                result.Append(str.Substring(index, eot - index));
                index = eot;
                continue;
            }

            if (ch == "[")
            {
                eot = str.IndexOf("]", index, StringComparison.Ordinal) + 1;
                if (eot < index)
                {
                    throw new Exception("Unterminated literal ([).");
                }

                result.Append(str.Substring(index, eot - index));
                index = eot;
                continue;
            }

            if (ch == "'")
            {
                eot = str.IndexOf("'", index + 1, StringComparison.Ordinal) + 1;
                if (eot < index)
                {
                    throw new Exception("Unterminated literal (').");
                }

                result.Append(str.Substring(index, eot - index));
                index = eot;
                continue;
            }

            if (ch == "\"")
            {
                eot = str.IndexOf("\"", index + 1, StringComparison.Ordinal) + 1;
                if (eot < index)
                {
                    throw new Exception("Unterminated literal (\").");
                }

                result.Append(str.Substring(index, eot - index));
                index = eot;
                continue;
            }

            if (ch.In(new[] { "\r", "\n", "\t" }))
            {
                ch = " ";
            }

            switch (ch)
            {
                case " ":
                    if (result.ToString().Right(1).In(new[] { "(", " " }))
                    {
                        ch = string.Empty;
                    }

                    break;

                case "(":
                    if (result.ToString().Right(1) != " " &
                        (str.Mid(index + 1, index + 7)??string.Empty).Equals("select", StringUtility.IgnoreCase))
                    {
                        ch = " " + ch;
                    }

                    break;

                case ")":
                case ",":
                    if (result.ToString().Right(1) == " ")
                    {
                        result.Length--;
                    }

                    ch = ch + " ";
                    break;

                case "=":
                case "+":
                case "-":
                case "<":
                case ">":
                    if (index < str.Length - 2 && ch != "<" | str.Substring(index + 1, 1) != ">")
                    {
                        if (!result.ToString().Right(1).In(" ><"))
                        {
                            ch = " " + ch + " ";
                        }
                    }

                    break;
            }

            result.Append(ch);
            index++;
        }

        result = result.Replace("--", " --");
        result = result.Replace("/*", " /*");

        return result.ToString();
    }
}