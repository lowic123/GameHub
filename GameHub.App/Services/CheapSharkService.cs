using System.Text.Json;
using GameHub.App.Models;

namespace GameHub.App.Services;

public class CheapSharkService
{
    private static readonly HttpClient _http = new();

    static CheapSharkService()
    {
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("GameHub/1.0");
    }

    public async Task<List<Deal>> GetDealsAsync(int pageSize = 30)
    {
        List<Deal> deals = new List<Deal>();
        var json = await _http.GetStringAsync($"https://www.cheapshark.com/api/1.0/deals?onSale=1&pageSize={pageSize}");
        using var doc = JsonDocument.Parse(json);
        foreach (var item in doc.RootElement.EnumerateArray())
        {
            string? dealId = item.GetProperty("dealID").GetString();
            string? title = item.GetProperty("title").GetString();
            string? storeId = item.GetProperty("storeID").GetString();
            string? salePrice = item.GetProperty("salePrice").GetString();
            string? normalPrice = item.GetProperty("normalPrice").GetString();
            string? savings = item.GetProperty("savings").GetString();
            string? thumb = item.GetProperty("thumb").GetString();
            string dealUrl = $"https://www.cheapshark.com/redirect?dealID={dealId}";
            deals.Add(new Deal(dealId, title, storeId, salePrice , normalPrice, savings,  thumb, dealUrl));
        }

        return deals
            .OrderBy(d => decimal.Parse(d.SalePrice, System.Globalization.CultureInfo.InvariantCulture))
            .DistinctBy(d => d.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}