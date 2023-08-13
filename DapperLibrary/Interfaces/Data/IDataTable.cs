using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;

namespace DapperLibrary.Data;

public interface IDataTable: IDisposable
{
    string ToString();
    object? GetService(Type service);
    ISite Site { get; set; }
    IContainer? Container { get; }
    bool DesignMode { get; }
    bool CaseSensitive { get; set; }
    bool IsInitialized { get; }
    SerializationFormat RemotingFormat { get; set; }
    DataRelationCollection ChildRelations { get; }
    DataColumnCollection Columns { get; }
    ConstraintCollection Constraints { get; }
    DataSet DataSet { get; }
    DataView DefaultView { get; }
    string DisplayExpression { get; set; }
    PropertyCollection ExtendedProperties { get; }
    bool HasErrors { get; }
    CultureInfo Locale { get; set; }
    int MinimumCapacity { get; set; }
    DataRelationCollection ParentRelations { get; }
    DataColumn[] PrimaryKey { get; set; }
    DataRowCollection Rows { get; }
    string TableName { get; set; }
    string Namespace { get; set; }
    string Prefix { get; set; }
    event EventHandler Disposed;
    void GetObjectData(SerializationInfo info, StreamingContext context);
    void BeginInit();
    void EndInit();
    void AcceptChanges();
    DataTableWithPositioning? Clone();
    DataTableWithPositioning Copy();
    void Clear();
    object Compute(string expression, string filter);
    DataTableWithPositioning? GetChanges();
    DataTableWithPositioning? GetChanges(DataRowState rowStates);
    DataRow[] GetErrors();
    void ImportRow(DataRow row);
    DataRow NewRow();
    void RejectChanges();
    void Reset();
    DataRow[] Select();
    DataRow[] Select(string filterExpression);
    DataRow[] Select(string filterExpression, string sort);
    DataRow[] Select(string filterExpression, string sort, DataViewRowState recordStates);
    void BeginLoadData();
    void EndLoadData();
    DataRow LoadDataRow(object[] values, bool fAcceptChanges);
    DataRow LoadDataRow(object[] values, LoadOption loadOption);
    void Merge(DataTable table);
    void Merge(DataTable table, bool preserveChanges);
    void Merge(DataTable table, bool preserveChanges, MissingSchemaAction missingSchemaAction);
    void Load(IDataReader reader);
    void Load(IDataReader reader, LoadOption loadOption);
    void Load(IDataReader reader, LoadOption loadOption, FillErrorEventHandler errorHandler);
    DataTableReader CreateDataReader();
    void WriteXml(Stream stream);
    void WriteXml(Stream stream, bool writeHierarchy);
    void WriteXml(TextWriter writer);
    void WriteXml(TextWriter writer, bool writeHierarchy);
    void WriteXml(XmlWriter writer);
    void WriteXml(XmlWriter writer, bool writeHierarchy);
    void WriteXml(string fileName);
    void WriteXml(string fileName, bool writeHierarchy);
    void WriteXml(Stream stream, XmlWriteMode mode);
    void WriteXml(Stream stream, XmlWriteMode mode, bool writeHierarchy);
    void WriteXml(TextWriter writer, XmlWriteMode mode);
    void WriteXml(TextWriter writer, XmlWriteMode mode, bool writeHierarchy);
    void WriteXml(XmlWriter writer, XmlWriteMode mode);
    void WriteXml(XmlWriter writer, XmlWriteMode mode, bool writeHierarchy);
    void WriteXml(string fileName, XmlWriteMode mode);
    void WriteXml(string fileName, XmlWriteMode mode, bool writeHierarchy);
    void WriteXmlSchema(Stream stream);
    void WriteXmlSchema(Stream stream, bool writeHierarchy);
    void WriteXmlSchema(TextWriter writer);
    void WriteXmlSchema(TextWriter writer, bool writeHierarchy);
    void WriteXmlSchema(XmlWriter writer);
    void WriteXmlSchema(XmlWriter writer, bool writeHierarchy);
    void WriteXmlSchema(string fileName);
    void WriteXmlSchema(string fileName, bool writeHierarchy);
    XmlReadMode ReadXml(Stream stream);
    XmlReadMode ReadXml(TextReader reader);
    XmlReadMode ReadXml(string fileName);
    XmlReadMode ReadXml(XmlReader reader);
    void ReadXmlSchema(Stream stream);
    void ReadXmlSchema(TextReader reader);
    void ReadXmlSchema(string fileName);
    void ReadXmlSchema(XmlReader reader);
    event DataColumnChangeEventHandler ColumnChanging;
    event DataColumnChangeEventHandler ColumnChanged;
    event EventHandler Initialized;
    event DataRowChangeEventHandler RowChanged;
    event DataRowChangeEventHandler RowChanging;
    event DataRowChangeEventHandler RowDeleting;
    event DataRowChangeEventHandler RowDeleted;
    event DataTableClearEventHandler TableClearing;
    event DataTableClearEventHandler TableCleared;
    event DataTableNewRowEventHandler TableNewRow;
}