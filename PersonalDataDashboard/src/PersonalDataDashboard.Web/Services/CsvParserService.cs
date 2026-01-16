using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using PersonalDataDashboard.Data.Models;

namespace PersonalDataDashboard.Web.Services;

public class CsvParserService
{
    public async Task<(bool Success, List<ExpenseRecord>? Records, string? ErrorMessage)> ParseCsvAsync(Stream fileStream)
    {
        try
        {
            var records = new List<ExpenseRecord>();

            using var reader = new StreamReader(fileStream);
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                HeaderValidated = null,
                TrimOptions = TrimOptions.Trim
            };

            using var csv = new CsvReader(reader, config);

            // Read header to validate columns
            await csv.ReadAsync();
            csv.ReadHeader();

            var headers = csv.HeaderRecord;
            if (headers == null)
            {
                return (false, null, "CSV file has no header row");
            }

            var requiredColumns = new[] { "Date", "Category", "Amount" };
            var missingColumns = requiredColumns.Where(c =>
                !headers.Contains(c, StringComparer.OrdinalIgnoreCase)).ToList();

            if (missingColumns.Any())
            {
                return (false, null, $"Missing required columns: {string.Join(", ", missingColumns)}");
            }

            int rowNumber = 1;
            while (await csv.ReadAsync())
            {
                rowNumber++;
                try
                {
                    var dateStr = csv.GetField("Date");
                    var category = csv.GetField("Category");
                    var amountStr = csv.GetField("Amount");
                    var description = csv.GetField("Description") ?? string.Empty;

                    if (string.IsNullOrWhiteSpace(dateStr))
                    {
                        return (false, null, $"Row {rowNumber}: Date is required");
                    }

                    if (string.IsNullOrWhiteSpace(category))
                    {
                        return (false, null, $"Row {rowNumber}: Category is required");
                    }

                    if (string.IsNullOrWhiteSpace(amountStr))
                    {
                        return (false, null, $"Row {rowNumber}: Amount is required");
                    }

                    if (!DateTime.TryParse(dateStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                    {
                        return (false, null, $"Row {rowNumber}: Invalid date format '{dateStr}'");
                    }

                    if (!decimal.TryParse(amountStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var amount))
                    {
                        return (false, null, $"Row {rowNumber}: Invalid amount format '{amountStr}'");
                    }

                    if (amount < 0)
                    {
                        return (false, null, $"Row {rowNumber}: Amount must be positive");
                    }

                    records.Add(new ExpenseRecord
                    {
                        Date = date,
                        Category = category.Trim(),
                        Amount = amount,
                        Description = description.Trim(),
                        CreatedAt = DateTime.UtcNow
                    });
                }
                catch (Exception ex)
                {
                    return (false, null, $"Row {rowNumber}: {ex.Message}");
                }
            }

            if (records.Count == 0)
            {
                return (false, null, "CSV file contains no data rows");
            }

            return (true, records, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Failed to parse CSV: {ex.Message}");
        }
    }
}
