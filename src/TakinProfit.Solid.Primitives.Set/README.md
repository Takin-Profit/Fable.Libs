# TakinProfit.Solid.Primitives.Set

Fable bindings for [@solid-primitives/set](https://github.com/solidjs-community/solid-primitives/tree/main/packages/set) - reactive Set data structure.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Set
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

// Create a reactive Set
let set = createSignalSet [| "a"; "b" |]

// Operations trigger reactive updates
set.add "c"
set.delete "a"
set.has "b"  // true
```

## License

MIT
