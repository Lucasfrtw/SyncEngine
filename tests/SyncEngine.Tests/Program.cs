using SyncEngine;

void Check(bool condition, string label)
{
    if (!condition) throw new Exception("Failed: " + label);
    Console.WriteLine("PASS " + label);
}
var initial = new[] { new Item("A","Cable",3,10m),new Item("B","Adapter",1,20m) };
var incoming = new[] { new Item("a","Cable",5,10m),new Item("C","Hub",2,30m) };
var first = Reconciler.Merge(incoming,initial);
Check(first.Added == 1 && first.Updated == 1 && first.CatalogOnly == 1 && first.Items.Length == 3,"reconciliation");
var second = Reconciler.Merge(incoming,first.Items);
Check(second.Added == 0 && second.Updated == 0 && second.Unchanged == 2 && first.Items.SequenceEqual(second.Items),"idempotence");
try { Reconciler.Merge(new[] { incoming[0],incoming[0] },initial); throw new Exception("Duplicate accepted"); }
catch (ArgumentException) { Console.WriteLine("PASS duplicate validation"); }
try { Reconciler.Merge(new[] { new Item("D","Invalid",-1,1m) },initial); throw new Exception("Negative accepted"); }
catch (ArgumentException) { Console.WriteLine("PASS quantity validation"); }

try
{
    System.Text.Json.JsonSerializer.Deserialize<Item>("{\"Sku\":\"D\",\"Name\":\"Missing price\",\"Quantity\":1}");
    throw new Exception("Missing price accepted");
}
catch (System.Text.Json.JsonException) { Console.WriteLine("PASS required JSON fields"); }

try
{
    Reconciler.ReadSnapshot("[{\"sku\":\"D\",\"name\":\"Duplicate quantity\",\"quantity\":1,\"Quantity\":2,\"price\":10}]", new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    throw new Exception("Duplicate JSON property accepted");
}
catch (System.Text.Json.JsonException) { Console.WriteLine("PASS duplicate JSON property validation"); }
