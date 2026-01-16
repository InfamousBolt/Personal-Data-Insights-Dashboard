using Microsoft.EntityFrameworkCore;
using PersonalDataDashboard.Data;
using PersonalDataDashboard.Data.Models;

namespace PersonalDataDashboard.Web.Services;

public class DataService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public DataService(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<ExpenseRecord>> GetAllRecordsAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.ExpenseRecords
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task AddRecordsAsync(List<ExpenseRecord> records)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        await context.ExpenseRecords.AddRangeAsync(records);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAllRecordsAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        context.ExpenseRecords.RemoveRange(context.ExpenseRecords);
        await context.SaveChangesAsync();
    }

    public async Task<decimal> GetTotalExpensesAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var records = await context.ExpenseRecords.Select(e => e.Amount).ToListAsync();
        return records.Sum();
    }

    public async Task<decimal> GetAverageExpenseAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var records = await context.ExpenseRecords.Select(e => e.Amount).ToListAsync();
        if (records.Count == 0) return 0;
        return records.Average();
    }

    public async Task<int> GetRecordCountAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.ExpenseRecords.CountAsync();
    }

    public async Task<(DateTime? Min, DateTime? Max)> GetDateRangeAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var dates = await context.ExpenseRecords.Select(e => e.Date).ToListAsync();
        if (dates.Count == 0)
            return (null, null);

        return (dates.Min(), dates.Max());
    }

    public async Task<Dictionary<string, decimal>> GetExpensesByCategoryAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var records = await context.ExpenseRecords.ToListAsync();
        return records
            .GroupBy(e => e.Category)
            .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));
    }

    public async Task<List<(DateTime Date, decimal Amount)>> GetExpensesByDateAsync(string grouping = "daily")
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var records = await context.ExpenseRecords.ToListAsync();

        if (!records.Any())
            return new List<(DateTime, decimal)>();

        IEnumerable<IGrouping<DateTime, ExpenseRecord>> grouped;

        switch (grouping.ToLower())
        {
            case "weekly":
                grouped = records.GroupBy(e => StartOfWeek(e.Date));
                break;
            case "monthly":
                grouped = records.GroupBy(e => new DateTime(e.Date.Year, e.Date.Month, 1));
                break;
            default: // daily
                grouped = records.GroupBy(e => e.Date.Date);
                break;
        }

        return grouped
            .Select(g => (Date: g.Key, Amount: g.Sum(e => e.Amount)))
            .OrderBy(x => x.Date)
            .ToList();
    }

    public async Task<string> DetermineOptimalGroupingAsync()
    {
        var (min, max) = await GetDateRangeAsync();
        if (min == null || max == null)
            return "daily";

        var days = (max.Value - min.Value).Days;

        if (days <= 30)
            return "daily";
        if (days <= 90)
            return "weekly";
        return "monthly";
    }

    public async Task<List<string>> GetCategoriesAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.ExpenseRecords
            .Select(e => e.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
    }

    private static DateTime StartOfWeek(DateTime date)
    {
        var diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        return date.AddDays(-diff).Date;
    }
}
