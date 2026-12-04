# SyncEngine

![SyncEngine — project workflow](assets/overview.svg)

Reconcile supplier inventory snapshots with a local product catalog. Inspect the proposed changes before writing a new catalog.

## Example

.NET 8 SDK or later.

```sh
dotnet run --project src/SyncEngine -- samples/supplier.json samples/catalog.json --dry-run
dotnet run --project src/SyncEngine -- samples/supplier.json samples/catalog.json --output result.json
dotnet run --project tests/SyncEngine.Tests
```

The fictional sample contains one new SKU, one updated SKU and one catalog-only SKU. The dry run reports the changes without writing output.

## Reconciliation rules

- Case-insensitive SKU identity; duplicate keys fail validation.
- Missing fields, invalid quantities and monetary precision are rejected.
- Catalog-only items are retained; no implicit deletion.
- Deterministic ordering and idempotent merging.
- Output is staged in a temporary file and moved into place without overwriting existing files.

## Limitations

Local file-to-file integration prototype. Database adapters, scheduled execution and remote supplier authentication are not implemented. Independent portfolio project.
