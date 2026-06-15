using System.Globalization;
using System.Reflection;
using System.Text;
using ClosedXML.Excel;

namespace smart_export.Services;

public class ExportService
{
    public byte[] ExportToExcel<T>(List<T> rows, List<string> fields)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Dataset");

        var properties = GetSelectedProperties<T>(fields);

        for (var i = 0; i < properties.Count; i++)
        {
            worksheet.Cell(1, i + 1).Value = GetFieldTitle(properties[i].Name);
            worksheet.Cell(1, i + 1).Style.Font.Bold = true;
        }

        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            for (var colIndex = 0; colIndex < properties.Count; colIndex++)
            {
                var value = properties[colIndex].GetValue(rows[rowIndex]);
                worksheet.Cell(rowIndex + 2, colIndex + 1).Value = FormatValue(value);
            }
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }

    public byte[] ExportToCsv<T>(List<T> rows, List<string> fields)
    {
        var properties = GetSelectedProperties<T>(fields);
        var lines = new List<string>
        {
            string.Join(";", properties.Select(x => EscapeCsv(GetFieldTitle(x.Name))))
        };

        foreach (var row in rows)
        {
            var values = properties.Select(property =>
            {
                var value = property.GetValue(row);
                return EscapeCsv(FormatValue(value));
            });

            lines.Add(string.Join(";", values));
        }

        var csvText = string.Join(Environment.NewLine, lines);

        return Encoding.UTF8.GetPreamble()
            .Concat(Encoding.UTF8.GetBytes(csvText))
            .ToArray();
    }

    public byte[] ExportCsvBytesToExcel(byte[] csvBytes)
    {
        var (headers, rows) = ParseCsv(csvBytes);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Dataset");

        for (var i = 0; i < headers.Count; i++)
        {
            worksheet.Cell(1, i + 1).Value = headers[i];
            worksheet.Cell(1, i + 1).Style.Font.Bold = true;
        }

        for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            for (var colIndex = 0; colIndex < rows[rowIndex].Count; colIndex++)
            {
                worksheet.Cell(rowIndex + 2, colIndex + 1).Value = rows[rowIndex][colIndex];
            }
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }

    private static List<PropertyInfo> GetSelectedProperties<T>(List<string> fields)
    {
        var allProperties = typeof(T).GetProperties().ToList();

        if (fields == null || fields.Count == 0)
        {
            return allProperties;
        }

        return allProperties
            .Where(x => fields.Contains(x.Name))
            .ToList();
    }

    private static string FormatValue(object? value)
    {
        if (value == null)
        {
            return "";
        }

        if (value is DateTime dateTime)
        {
            return dateTime.ToString("dd.MM.yyyy");
        }

        if (value is bool boolValue)
        {
            return boolValue ? "Да" : "Нет";
        }

        if (value is decimal decimalValue)
        {
            return decimalValue.ToString(CultureInfo.InvariantCulture);
        }

        if (value is double doubleValue)
        {
            return doubleValue.ToString(CultureInfo.InvariantCulture);
        }

        if (value is float floatValue)
        {
            return floatValue.ToString(CultureInfo.InvariantCulture);
        }

        return value.ToString() ?? "";
    }

    private static string EscapeCsv(string value)
    {
        return value
            .Replace("\r", " ")
            .Replace("\n", " ")
            .Replace(";", ",");
    }

    private static string GetFieldTitle(string field)
    {
        return DatasetFieldCatalog.GetFieldTitle(field);
    }

    private static (List<string> Headers, List<List<string>> Rows) ParseCsv(byte[] csvBytes)
    {
        var text = Encoding.UTF8.GetString(csvBytes);

        if (text.Length > 0 && text[0] == '\uFEFF')
        {
            text = text[1..];
        }

        var lines = text
            .Split(["\r\n", "\n"], StringSplitOptions.None)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        if (lines.Count == 0)
        {
            return ([], []);
        }

        var headers = lines[0].Split(';').ToList();
        var rows = lines
            .Skip(1)
            .Select(line => line.Split(';').ToList())
            .ToList();

        return (headers, rows);
    }
}
