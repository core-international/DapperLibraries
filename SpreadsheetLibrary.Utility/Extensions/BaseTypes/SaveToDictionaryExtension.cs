using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using SpreadsheetLibrary.Csv;
using SpreadsheetLibrary.Extensions.Csv;
using SpreadsheetLibrary.Internals.Extensions;

namespace SpreadsheetLibrary.Extensions.BaseTypes
{
    public static class SaveToDictionaryExtension
    {
        public static Dictionary<string, string> SaveToDictionary(IEnumerable<KeyValuePair<string, string?>>? enumerable)
        {
            var returnValue = new Dictionary<string, string>();
            if (enumerable != null)
            {
                foreach (var keyValuePair in enumerable.ToArray())
                {
                    returnValue.Add(keyValuePair.Key, keyValuePair.Value ?? string.Empty);
                }
            }

            return returnValue;
        }

        public static DataSet GetAsDataSet(this Dictionary<string, Dictionary<string, string?>>? dictionary, string dataSetName, int maximumTableLength = int.MaxValue)
        {
            var saveToDictionary = SaveToDictionary(dictionary.Concat());
            var dataSet = new DataSet();
            dataSet.DataSetName = dataSetName;
            foreach (var key in saveToDictionary.Keys)
            {
                using var stringReader = new StringReader(saveToDictionary[key]);
                var dataTable = CsvHandler.ToDataTable(CultureInfo.InvariantCulture,stringReader);
                dataTable.TableName = key;
                if (dataTable.TableName.Length > maximumTableLength)
                {
                    dataTable.TableName =
                        $"{dataTable.TableName.Substring(0, 3)}..{dataTable.TableName.Substring(dataTable.TableName.Length - maximumTableLength + 5)}";
                }

                dataSet.Tables.Add(dataTable);
            }

            return dataSet;
        }
    }
}
