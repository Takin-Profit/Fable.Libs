# TakinProfit.Solid.Primitives.MutationObserver

Fable bindings for [@solid-primitives/mutation-observer](https://github.com/solidjs-community/solid-primitives/tree/main/packages/mutation-observer) - reactive DOM mutation observation.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.MutationObserver
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver

// Observe DOM mutations
createMutationObserver element (fun mutations observer ->
    for mutation in mutations do
        printfn "Mutation: %s" mutation.``type``
)
```

## License

MIT
