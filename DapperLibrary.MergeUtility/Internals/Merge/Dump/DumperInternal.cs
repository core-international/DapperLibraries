#if NET461
extern alias ms;
using DbDataReader = ms::System.Data.Common.DbDataReader;
using DataRow = ms::System.Data.DataRow;
#else
using DbDataReader = System.Data.Common.DbDataReader;
using DataRow = System.Data.DataRow;
#endif
using System;
using System.IO;
using System.Xml;
using CoreLibrary.Collections;
using CoreLibrary.Threads.Utility;
using CoreLibrary.Utility.Conversion;

namespace DapperLibrary.Merge.Dump;

internal class DumperInternal
{
    private static readonly IInstanceDictionary<string, object>
        _cache = InstanceDictionary<string, object>.CreateDictionary();

    private DumperInternal()
    {
    }

    internal XmlDocument? DumpDocument
    {
        get => (XmlDocument?)ThreadProperty.Instance.GlobalData["dumpDocument"]!;
        set => ThreadProperty.Instance.GlobalData["dumpDocument"] = value;
    }

    public static DumperInternal Instance { get; } = new DumperInternal();

    internal XmlElement? RootElement
    {
        get => (XmlElement?)ThreadProperty.Instance.GlobalData["rootElement"];
        set => ThreadProperty.Instance.GlobalData["rootElement"] = value;
    }

    internal string? CleanName(string? tableName)
    {
        tableName =
            tableName?.Replace("[", string.Empty).Replace("]", string.Empty).Replace("\"", string.Empty).Replace("'", string.Empty).Replace("\"", string.Empty).Replace
                ("/", string.Empty).Replace(" ", "_");
        return tableName;
    }

    internal XmlDocument GetXmlDumpDocument()
    {
        if (DumpDocument == null)
        {
            DumpDocument = new XmlDocument
            {
                PreserveWhitespace = true
            };
            RootElement = DumpDocument.CreateElement("Logging");
        }

        if (RootElement != null)
        {
            DumpDocument.AppendChild(RootElement);
        }

        return DumpDocument;
    }

    internal string? LogDataReaderCurrentRowInternal(DbDataReader? dataReader, string? tableName,
        string description)
    {
        if (dataReader != null)
        {
            tableName = CleanName(tableName);
            if (tableName != null)
            {
                var el = GetXmlDumpDocument().CreateElement(tableName);
                if (!string.IsNullOrEmpty(description))
                {
                    var str = description;
                    var strs = str.Split('\n');
                    for (var i = 0; i < strs.Length; i++)
                    {
                        var tmp = i + 1;
                        var at = GetXmlDumpDocument().CreateAttribute("ErrorDescription" + tmp);
                        at.Value = strs[i];
                        el.Attributes.Append(at);
                    }
                }

                if (
                    _cache.ContainsKey("CurrentErrorInformations") &&
                    _cache["CurrentErrorInformations"] != null)
                {
                    var str = DbConvert.Instance.ToString(_cache["CurrentErrorInformations"]);
                    _cache["CurrentErrorInformations"] = null;
                    if (str != null)
                    {
                        var parts = str.Split('\n');
                        for (var i = 0; i < parts.Length; i++)
                        {
                            var cs00003 = i + 1;
                            var at = GetXmlDumpDocument().CreateAttribute("ErrorTrace" + cs00003);
                            at.Value = parts[i];
                            el.Attributes.Append(at);
                        }
                    }
                }

                if (RootElement != null)
                {
                    RootElement.AppendChild(el);
                }

                for (var i = 0; i < dataReader.FieldCount; i++)
                {
                    var qualifiedName = CleanName(dataReader.GetName(i));
                    if (qualifiedName != null)
                    {
                        el.AppendChild(GetXmlDumpDocument().CreateElement(qualifiedName));
                    }

                    el.ChildNodes[el.ChildNodes.Count - 1].InnerText = Convert.ToString(dataReader[i]);
                }
            }
        }

        return tableName;
    }

    internal string? LogDataTableCurrentRowInternal(DataRow dataRow, string? tableName, string description)
    {
        if (dataRow != null)
        {
            WritableTuple<string?, object>[] values = new WritableTuple<string?, object>[dataRow.Table.Columns.Count];
            for (var i = 0; i < dataRow.Table.Columns.Count; i++)
            {
                dataRow[i] = new WritableTuple<string, object>(dataRow.Table.Columns[i].ColumnName, dataRow[i]);
            }

            tableName = LogDataTableValuesInternal(values, tableName, description);
        }

        return tableName;
    }

    internal string? LogDataTableValuesInternal(WritableTuple<string?, object>[]? values, string? tableName,
        string description)
    {
        if (values != null)
        {
            tableName = CleanName(tableName);
            if (tableName != null)
            {
                var el = GetXmlDumpDocument().CreateElement(tableName);
                if (!string.IsNullOrEmpty(description))
                {
                    var str = description;
                    var strs = str.Split('\n');
                    for (var i = 0; i < strs.Length; i++)
                    {
                        var tmp = i + 1;
                        var at = GetXmlDumpDocument().CreateAttribute("ErrorDescription" + tmp);
                        at.Value = strs[i];
                        el.Attributes.Append(at);
                    }
                }

                if (
                    _cache.ContainsKey("CurrentErrorInformations") &&
                    _cache["CurrentErrorInformations"] != null)
                {
                    var str = DbConvert.Instance.ToString(_cache["CurrentErrorInformations"]);
                    _cache["CurrentErrorInformations"] = null;
                    if (str != null)
                    {
                        var parts = str.Split('\n');
                        for (var i = 0; i < parts.Length; i++)
                        {
                            var cs00003 = i + 1;
                            var at = GetXmlDumpDocument().CreateAttribute("ErrorTrace" + cs00003);
                            at.Value = parts[i];
                            el.Attributes.Append(at);
                        }
                    }
                }

                if (RootElement != null)
                {
                    RootElement.AppendChild(el);
                }

                foreach (var t in values)
                {
                    var qualifiedName = CleanName(t.Item1);
                    if (qualifiedName != null)
                    {
                        el.AppendChild(GetXmlDumpDocument().CreateElement(qualifiedName));
                    }

                    el.ChildNodes[el.ChildNodes.Count - 1].InnerText = Convert.ToString(t);
                }
            }
        }

        return tableName;
    }

    internal void LogEntryInternal(object? entry)
    {
        if (entry != null)
        {
            var el = GetXmlDumpDocument().CreateElement("LogEntry");
            el.InnerText = entry.ToString();
            var time = GetXmlDumpDocument().CreateAttribute("time");
            time.Value = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss");
            el.Attributes.Append(time);
            if (RootElement != null)
            {
                RootElement.AppendChild(el);
            }
        }
    }

    internal void WriteToDiskInternal(string fileName)
    {
        if (DumpDocument != null)
        {
            if (File.Exists(fileName))
            {
                var xmlDocument = new XmlDocument
                {
                    PreserveWhitespace = true
                };
                xmlDocument.Load(fileName);
                var selectSingleNode = DumpDocument.SelectSingleNode("/Logging");
                if (selectSingleNode != null)
                {
                    var singleNode = xmlDocument.SelectSingleNode("/Logging");
                    if (singleNode != null)
                    {
                        selectSingleNode.InnerXml = singleNode.InnerXml +
                                                    selectSingleNode.InnerXml;
                    }
                }

                File.Delete(fileName);
            }

            DumpDocument.PreserveWhitespace = true;
            DumpDocument.Save(fileName);
            DumpDocument = null;
            RootElement = null;
        }
    }
}