using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;

namespace DapperLibrary.Data;

public partial class DataTableWithPositioning : IDataTable
{

    private void AttachEventHandlers()
    {
            Table.ColumnChanging += (_, args) => ColumnChanging?.Invoke(this, args);
            Table.ColumnChanged += (_, args) => ColumnChanged?.Invoke(this, args);
            Table.Initialized += (_, args) => Initialized?.Invoke(this, args);
            Table.RowChanged += (_, args) => RowChanged?.Invoke(this, args);
            Table.RowChanging += (_, args) => RowChanging?.Invoke(this, args);
            Table.RowDeleting += (_, args) => RowDeleting?.Invoke(this, args);
            Table.RowDeleted += (_, args) => RowDeleted?.Invoke(this, args);
            Table.TableClearing += (_, args) => TableClearing?.Invoke(this, args);
            Table.TableCleared += (_, args) => TableCleared?.Invoke(this, args);
            Table.TableNewRow += (_, args) => TableNewRow?.Invoke(this, args);
        }

    public override string ToString() => Table.ToString();
    public object? GetService(Type service) => Table.GetService(service);
    public ISite Site { get => Table.Site; set => Table.Site = value; }
    public IContainer? Container => Table.Container;
    public bool DesignMode => Table.DesignMode;
    public bool CaseSensitive { get => Table.CaseSensitive; set => Table.CaseSensitive = value; }
    public bool IsInitialized => Table.IsInitialized;
    public SerializationFormat RemotingFormat { get => Table.RemotingFormat; set => Table.RemotingFormat = value; }
    public DataRelationCollection ChildRelations => Table.ChildRelations;
    public DataColumnCollection Columns => Table.Columns;
    public ConstraintCollection Constraints => Table.Constraints;
    public DataSet DataSet => Table.DataSet;
    public DataView DefaultView => Table.DefaultView;
    public string DisplayExpression { get => Table.DisplayExpression; set => Table.DisplayExpression = value; }
    public PropertyCollection ExtendedProperties => Table.ExtendedProperties;
    public bool HasErrors => Table.HasErrors;
    public CultureInfo Locale { get => Table.Locale; set => Table.Locale = value; }
    public int MinimumCapacity { get => Table.MinimumCapacity; set => Table.MinimumCapacity = value; }
    public DataRelationCollection ParentRelations => Table.ParentRelations;
    public DataColumn[] PrimaryKey { get => Table.PrimaryKey; set => Table.PrimaryKey = value; }
    public DataRowCollection Rows => Table.Rows;
    public string TableName { get => Table.TableName; set => Table.TableName = value; }
    public string Namespace { get => Table.Namespace; set => Table.Namespace = value; }
    public string Prefix { get => Table.Prefix; set => Table.Prefix = value; }

    public event EventHandler? Disposed;
    public event DataColumnChangeEventHandler? ColumnChanging;
    public event DataColumnChangeEventHandler? ColumnChanged;
    public event EventHandler? Initialized;
    public event DataRowChangeEventHandler? RowChanged;
    public event DataRowChangeEventHandler? RowChanging;
    public event DataRowChangeEventHandler? RowDeleting;
    public event DataRowChangeEventHandler? RowDeleted;
    public event DataTableClearEventHandler? TableClearing;
    public event DataTableClearEventHandler? TableCleared;
    public event DataTableNewRowEventHandler? TableNewRow;

    public virtual void Dispose() => Table.Dispose();
    public virtual void GetObjectData(SerializationInfo info, StreamingContext context) => Table.GetObjectData(info, context);
    public virtual void BeginInit() => Table.BeginInit();
    public virtual void EndInit() => Table.EndInit();
    public virtual void AcceptChanges() => Table.AcceptChanges();
    public virtual DataTableWithPositioning Clone() => OpImplicit(Table.Clone())!;
    public virtual DataTableWithPositioning Copy() => OpImplicit(Table.Copy())!;
    public virtual void Clear() => Table.Clear();
    public virtual object Compute(string expression, string filter) => Table.Compute(expression, filter);
    public virtual DataTableWithPositioning? GetChanges() => OpImplicit(Table.GetChanges());
    public virtual DataTableWithPositioning? GetChanges(DataRowState rowStates) => OpImplicit(Table.GetChanges(rowStates));
    public virtual DataRow[] GetErrors() => Table.GetErrors();
    public virtual void ImportRow(DataRow row) => Table.ImportRow(row);
    public virtual DataRow NewRow() => Table.NewRow();
    public virtual void RejectChanges() => Table.RejectChanges();
    public virtual void Reset() => Table.Reset();
    public virtual DataRow[] Select() => Table.Select();
    public virtual DataRow[] Select(string filterExpression) => Table.Select(filterExpression);
    public virtual DataRow[] Select(string filterExpression, string sort) => Table.Select(filterExpression, sort);
    public virtual DataRow[] Select(string filterExpression, string sort, DataViewRowState recordStates) => Table.Select(filterExpression, sort, recordStates);
    public virtual void BeginLoadData() => Table.BeginLoadData();
    public virtual void EndLoadData() => Table.EndLoadData();
    public virtual DataRow LoadDataRow(object[] values, bool fAcceptChanges) => Table.LoadDataRow(values, fAcceptChanges);
    public virtual DataRow LoadDataRow(object[] values, LoadOption loadOption) => Table.LoadDataRow(values, loadOption);
    public virtual void Merge(DataTable table) => Table.Merge(table);
    public virtual void Merge(DataTable table, bool preserveChanges) => Table.Merge(table, preserveChanges);
    public virtual void Merge(DataTable table, bool preserveChanges, MissingSchemaAction missingSchemaAction) => Table.Merge(table, preserveChanges, missingSchemaAction);
    public virtual void Load(IDataReader reader) => Table.Load(reader);
    public virtual void Load(IDataReader reader, LoadOption loadOption) => Table.Load(reader, loadOption);
    public virtual void Load(IDataReader reader, LoadOption loadOption, FillErrorEventHandler errorHandler) => Table.Load(reader, loadOption, errorHandler);
    public virtual DataTableReader CreateDataReader() => Table.CreateDataReader();
    public virtual void WriteXml(Stream stream) => Table.WriteXml(stream);
    public virtual void WriteXml(Stream stream, bool writeHierarchy) => Table.WriteXml(stream, writeHierarchy);
    public virtual void WriteXml(TextWriter writer) => Table.WriteXml(writer);
    public virtual void WriteXml(TextWriter writer, bool writeHierarchy) => Table.WriteXml(writer, writeHierarchy);
    public virtual void WriteXml(XmlWriter writer) => Table.WriteXml(writer);
    public virtual void WriteXml(XmlWriter writer, bool writeHierarchy) => Table.WriteXml(writer, writeHierarchy);
    public virtual void WriteXml(string fileName) => Table.WriteXml(fileName);
    public virtual void WriteXml(string fileName, bool writeHierarchy) => Table.WriteXml(fileName, writeHierarchy);
    public virtual void WriteXml(Stream stream, XmlWriteMode mode) => Table.WriteXml(stream, mode);
    public virtual void WriteXml(Stream stream, XmlWriteMode mode, bool writeHierarchy) => Table.WriteXml(stream, mode, writeHierarchy);
    public virtual void WriteXml(TextWriter writer, XmlWriteMode mode) => Table.WriteXml(writer, mode);
    public virtual void WriteXml(TextWriter writer, XmlWriteMode mode, bool writeHierarchy) => Table.WriteXml(writer, mode, writeHierarchy);
    public virtual void WriteXml(XmlWriter writer, XmlWriteMode mode) => Table.WriteXml(writer, mode);
    public virtual void WriteXml(XmlWriter writer, XmlWriteMode mode, bool writeHierarchy) => Table.WriteXml(writer, mode, writeHierarchy);
    public virtual void WriteXml(string fileName, XmlWriteMode mode) => Table.WriteXml(fileName, mode);
    public virtual void WriteXml(string fileName, XmlWriteMode mode, bool writeHierarchy) => Table.WriteXml(fileName, mode, writeHierarchy);
    public virtual void WriteXmlSchema(Stream stream) => Table.WriteXmlSchema(stream);
    public virtual void WriteXmlSchema(Stream stream, bool writeHierarchy) => Table.WriteXmlSchema(stream, writeHierarchy);
    public virtual void WriteXmlSchema(TextWriter writer) => Table.WriteXmlSchema(writer);
    public virtual void WriteXmlSchema(TextWriter writer, bool writeHierarchy) => Table.WriteXmlSchema(writer, writeHierarchy);
    public virtual void WriteXmlSchema(XmlWriter writer) => Table.WriteXmlSchema(writer);
    public virtual void WriteXmlSchema(XmlWriter writer, bool writeHierarchy) => Table.WriteXmlSchema(writer, writeHierarchy);
    public virtual void WriteXmlSchema(string fileName) => Table.WriteXmlSchema(fileName);
    public virtual void WriteXmlSchema(string fileName, bool writeHierarchy) => Table.WriteXmlSchema(fileName, writeHierarchy);
    public virtual XmlReadMode ReadXml(Stream stream) => Table.ReadXml(stream);
    public virtual XmlReadMode ReadXml(TextReader reader) => Table.ReadXml(reader);
    public virtual XmlReadMode ReadXml(string fileName) => Table.ReadXml(fileName);
    public virtual XmlReadMode ReadXml(XmlReader reader) => Table.ReadXml(reader);
    public virtual void ReadXmlSchema(Stream stream) => Table.ReadXmlSchema(stream);
    public virtual void ReadXmlSchema(TextReader reader) => Table.ReadXmlSchema(reader);
    public virtual void ReadXmlSchema(string fileName) => Table.ReadXmlSchema(fileName);
    public virtual void ReadXmlSchema(XmlReader reader) => Table.ReadXmlSchema(reader);
}