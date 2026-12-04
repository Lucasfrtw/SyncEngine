using System.Text.Json.Serialization;
using System.Text.Json;

namespace SyncEngine;

public sealed record Item([property:JsonRequired] string Sku, [property:JsonRequired] string Name, [property:JsonRequired] int Quantity, [property:JsonRequired] decimal Price);
public sealed record Result(Item[] Items, int Added, int Updated, int Unchanged, int CatalogOnly);

public static class Reconciler
{
    public static Item[] ReadSnapshot(string json, JsonSerializerOptions options)
    {
        using var document = JsonDocument.Parse(json);
        if (document.RootElement.ValueKind != JsonValueKind.Array)
            throw new JsonException("Expected a JSON array.");
        foreach (var row in document.RootElement.EnumerateArray())
        {
            if (row.ValueKind != JsonValueKind.Object)
                throw new JsonException("Expected an inventory object.");
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in row.EnumerateObject())
                if (!names.Add(property.Name))
                    throw new JsonException("Duplicate property: " + property.Name);
        }
        return JsonSerializer.Deserialize<Item[]>(json, options)
            ?? throw new JsonException("Expected a JSON array.");
    }

    private static Dictionary<string,Item> Index(IEnumerable<Item> items)
    {
        var result = new Dictionary<string,Item>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in items)
        {
            if (item is null || string.IsNullOrWhiteSpace(item.Sku) || string.IsNullOrWhiteSpace(item.Name)
                || item.Quantity < 0 || item.Price < 0 || decimal.Round(item.Price,2) != item.Price)
                throw new ArgumentException("Invalid inventory record.");
            var clean = item with { Sku = item.Sku.Trim(), Name = item.Name.Trim() };
            if (!result.TryAdd(clean.Sku, clean))
                throw new ArgumentException("Duplicate SKU: " + clean.Sku);
        }
        return result;
    }

    public static Result Merge(IEnumerable<Item> supplier, IEnumerable<Item> catalog)
    {
        var source = Index(supplier);
        var target = Index(catalog);
        int added = 0, updated = 0, unchanged = 0;
        int catalogOnly = target.Keys.Count(k => !source.ContainsKey(k));
        foreach (var (key,value) in source)
        {
            if (!target.TryGetValue(key,out var previous)) { target[key]=value; added++; continue; }
            var normalized = value with { Sku = previous.Sku };
            if (normalized == previous) { unchanged++; continue; }
            target[key] = normalized;
            updated++;
        }
        return new Result(target.Values.OrderBy(i => i.Sku,StringComparer.OrdinalIgnoreCase).ToArray(),added,updated,unchanged,catalogOnly);
    }
}
