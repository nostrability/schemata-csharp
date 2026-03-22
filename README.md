# schemata-csharp

[![Test](https://github.com/nostrability/schemata-csharp/actions/workflows/test.yml/badge.svg)](https://github.com/nostrability/schemata-csharp/actions/workflows/test.yml)

C#/.NET data package for [Nostr](https://nostr.com/) protocol JSON schemas.

## Usage
```csharp
using Nostrability.Schemata;
var schema = Schemata.Get("kind1Schema");
var keys = Schemata.Keys();
```

## License
GPL-3.0-or-later
