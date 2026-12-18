namespace GameHub.App.Models;

public record Deal(
    string DealId,
    string Title,
    string StoreId,
    string SalePrice,
    string NormalPrice,
    string Savings,
    string Thumb,
    string DealUrl
    );