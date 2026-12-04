using System.Text.Json;
using SyncEngine;

if (args.Length < 3 || (args[2] == "--dry-run" ? args.Length != 3 : args[2] != "--output" || args.Length != 4))
{
    Console.Error.WriteLine("Usage: SyncEngine supplier.json catalog.json --dry-run | --output result.json");
    return 2;
}
try
{
    var options = new JsonSerializerOptions { PropertyNamingPolicy=JsonNamingPolicy.CamelCase, PropertyNameCaseInsensitive=true, WriteIndented=true };
    Item[] Read(string path) => JsonSerializer.Deserialize<Item[]>(File.ReadAllText(path),options) ?? throw new ArgumentException("Expected a JSON array.");
    var result = Reconciler.Merge(Read(args[0]),Read(args[1]));
    if (args[2] == "--output")
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(result.Items,options);
        var destination = Path.GetFullPath(args[3]);
        var temporary = Path.Combine(Path.GetDirectoryName(destination)!, "." + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            using (var stream = new FileStream(temporary,FileMode.CreateNew,FileAccess.Write))
            {
                stream.Write(bytes);
                stream.Flush(true);
            }
            File.Move(temporary,destination,false);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }
    Console.WriteLine(JsonSerializer.Serialize(new { result.Added,result.Updated,result.Unchanged,result.CatalogOnly,Total=result.Items.Length,DryRun=args[2]=="--dry-run" }, options));
    return 0;
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}
