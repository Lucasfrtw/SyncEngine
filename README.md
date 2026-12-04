# SyncEngine — Inventory reconciliation utility

A .NET console application that reconciles supplier inventory snapshots with a local catalog. It identifies added, updated and unchanged items, preserves catalog-only records, and supports a dry run before committing changes.

## Quick start
.NET 8 SDK or later.
```sh
dotnet run --project src/SyncEngine -- samples/supplier.json samples/catalog.json --dry-run
dotnet run --project src/SyncEngine -- samples/supplier.json samples/catalog.json --output result.json
dotnet run --project tests/SyncEngine.Tests
```

Input is a JSON array of objects with sku, name, quantity, price. SKU comparison is case-insensitive. Invalid rows and duplicate keys fail before writing output. Output is created exclusively to prevent accidental overwrites. Decimal prices preserve monetary precision. Results are ordered by SKU for deterministic output.

## Scope
Independent, AI-assisted portfolio prototype. This is a local file-to-file reconciliation engine, not an enterprise deployment. Future extensions: database adapters, scheduled jobs, external APIs and observability.
