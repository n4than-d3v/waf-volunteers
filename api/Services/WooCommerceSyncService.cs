using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Api.Database;
using Api.Database.Entities.Hospital.Reception;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Services;

public interface IWooCommerceSyncService
{
    Task SyncAsync();
}

public class WooCommerceSyncService : IWooCommerceSyncService
{
    private readonly IDatabaseRepository _repository;
    private readonly HttpClient _httpClient;

    private const int PageSize = 20;

    public WooCommerceSyncService(IDatabaseRepository repository)
    {
        _repository = repository;
        _httpClient = new()
        {
            BaseAddress = new Uri("https://wildlifeaid.org.uk/wp-json/wc/store/v1/")
        };
    }

    public async Task SyncAsync()
    {
        Console.WriteLine("Starting WooCommerce sync...");

        // 1. Download all categories and products
        var wcCategories = await GetAllAsync<WooCommerceCategory>("products/categories");

        var wcProducts = await GetAllAsync<WooCommerceProduct>("products");

        Console.WriteLine(
            $"Downloaded {wcCategories.Count} categories");

        Console.WriteLine(
            $"Downloaded {wcProducts.Count} products");

        // 2. Load existing categories
        var dbCategories = await _repository.GetAll<MerchandiseCategory>(x => true, tracking: true, x => x.Include(y => y.MerchandiseItems));

        var categoryLookup = dbCategories.ToDictionary(
            x => x.WooCommerceCategoryId);

        // 3. Create or update categories
        foreach (var wcCategory in wcCategories)
        {
            if (!categoryLookup.TryGetValue(
                wcCategory.Id, out var category))
            {
                category = new MerchandiseCategory
                {
                    WooCommerceCategoryId = wcCategory.Id
                };

                _repository.Create(category);
                categoryLookup.Add(wcCategory.Id, category);
            }

            category.Name = wcCategory.Name;
            category.ImageUrl = wcCategory.Image?.Src ?? string.Empty;
        }

        await _repository.SaveChangesAsync();

        // 4. Load existing products and their categories
        var dbProducts = await _repository.GetAll<MerchandiseItem>(x => true, tracking: true, x => x.Include(y => y.MerchandiseCategories));

        var productLookup = dbProducts.ToDictionary(
            x => x.WooCommerceProductId);

        // 5. Create or update products
        foreach (var wcProduct in wcProducts)
        {
            if (!productLookup.TryGetValue(
                wcProduct.Id, out var product))
            {
                product = new MerchandiseItem
                {
                    WooCommerceProductId = wcProduct.Id
                };

                _repository.Create(product);
                productLookup.Add(wcProduct.Id, product);
            }

            product.Name = wcProduct.Name;

            // Use the first product image
            product.ImageUrl = wcProduct.Images
                .FirstOrDefault()?.Src ?? string.Empty;

            // Convert WooCommerce minor currency units
            product.Price = ConvertPrice(wcProduct.Prices);

            // Synchronise product categories
            product.MerchandiseCategories.Clear();

            foreach (var wcProductCategory in wcProduct.Categories)
            {
                if (categoryLookup.TryGetValue(
                    wcProductCategory.Id, out var category))
                {
                    product.MerchandiseCategories.Add(category);
                }
            }
        }

        await _repository.SaveChangesAsync();

        Console.WriteLine("WooCommerce sync completed!");
    }

    private async Task<List<T>> GetAllAsync<T>(string endpoint)
    {
        var results = new List<T>();
        var seenIds = new HashSet<int>();

        int page = 1;

        while (true)
        {
            var url =
                $"{endpoint}?page={page}&per_page={PageSize}";

            using var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var items = JsonSerializer.Deserialize<List<T>>(json);

            if (items == null || items.Count == 0)
                break;

            int newItems = 0;

            foreach (var item in items)
            {
                // Both API DTOs expose an integer Id
                var id = (int)typeof(T)
                    .GetProperty("Id")!
                    .GetValue(item)!;

                if (seenIds.Add(id))
                {
                    results.Add(item);
                    newItems++;
                }
            }

            Console.WriteLine(
                $"Page {page}: {newItems} new records");

            if (newItems == 0)
                throw new InvalidOperationException(
                    $"Pagination stopped returning new records: {url}");

            page++;
        }

        return results;
    }

    private static decimal ConvertPrice(WooCommercePrices? prices)
    {
        if (prices?.Price == null)
            return 0m;

        if (!decimal.TryParse(
            prices.Price,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out var minorUnits))
            return 0m;

        return minorUnits /
            (decimal)Math.Pow(10, prices.CurrencyMinorUnit);
    }


    public class WooCommerceProduct
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("prices")]
        public WooCommercePrices? Prices { get; set; }

        [JsonPropertyName("images")]
        public List<WooCommerceImage> Images { get; set; } = [];

        [JsonPropertyName("categories")]
        public List<WooCommerceProductCategory> Categories { get; set; } = [];
    }

    public class WooCommercePrices
    {
        [JsonPropertyName("price")]
        public string? Price { get; set; }

        [JsonPropertyName("currency_code")]
        public string? CurrencyCode { get; set; }

        [JsonPropertyName("currency_minor_unit")]
        public int CurrencyMinorUnit { get; set; } = 2;
    }

    public class WooCommerceImage
    {
        [JsonPropertyName("src")]
        public string? Src { get; set; }
    }

    public class WooCommerceProductCategory
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }

    public class WooCommerceCategory
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("image")]
        public WooCommerceImage? Image { get; set; }
    }

}
