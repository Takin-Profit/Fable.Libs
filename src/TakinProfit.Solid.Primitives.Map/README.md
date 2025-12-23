# TakinProfit.Solid.Primitives.Map

Fable bindings for [@solid-primitives/map](https://github.com/solidjs-community/solid-primitives/tree/main/packages/map) - reactive Map data structure.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Map
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Map

// Create a reactive Map
let map = createSignalMap [| ("key1", "value1") |]

// Operations trigger reactive updates
map.set "key2" "value2"
let value = map.get "key1"
```

## License

MIT
