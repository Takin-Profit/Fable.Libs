# TakinProfit.Solid.Primitives.Keyed

Fable bindings for [@solid-primitives/keyed](https://github.com/solidjs-community/solid-primitives/tree/main/packages/keyed) - keyed control flow primitives.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Keyed
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

// Keyed iteration for stable references
keyedFor items (fun item -> item.id) (fun item index ->
    Html.div () { item.name }
)
```

## License

MIT
