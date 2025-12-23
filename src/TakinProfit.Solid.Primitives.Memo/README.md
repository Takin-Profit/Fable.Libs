# TakinProfit.Solid.Primitives.Memo

Fable bindings for [@solid-primitives/memo](https://github.com/solidjs-community/solid-primitives/tree/main/packages/memo) - advanced memoization utilities.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Memo
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

// Create a lazy memo that only computes when accessed
let lazyValue = createLazyMemo (fun () -> expensiveComputation())
```

## License

MIT
