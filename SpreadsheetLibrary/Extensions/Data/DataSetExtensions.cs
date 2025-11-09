using System;
using System.Data;
using System.Globalization;
using System.IO;
using Microsoft.Extensions.Logging;
using SpreadsheetLibrary.Npoi;

namespace SpreadsheetLibrary.Data;

public static class DataSetExtensions
{
	public static void ToCsv(this CultureInfo cultureInfo, DataTable dataTable, string filePath, ILogger? logger = null)
	{
		try
		{
			if (File.Exists(filePath))
			{
                File.Delete(filePath);
			}

            File.WriteAllText(filePath, dataTable.ToCsv(cultureInfo));
		}
		catch (Exception e)
		{
			logger?.LogError(e, e.Message);
		}
	}

	extension(DataSet dataSet)
	{
		public void ToExcel(string fileName, bool isXlsx, ILogger? logger = null)
		{
			var worksheet = dataSet.ToExcel(isXlsx);
			NpoiHelper.SaveWorkbookToFile(worksheet!, fileName, logger);
		}

		public byte[]? ToExcelBypeArray(bool isXlsx = false, ILogger? logger = null)
		{
			var worksheet = dataSet.ToExcel(isXlsx);
			return NpoiHelper.SaveWorkbookToFile(worksheet!, logger);
		}
	}
}