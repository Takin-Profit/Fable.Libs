# TakinProfit.Solid.Primitives.Promise

Fable bindings for [@solid-primitives/promise](https://github.com/solidjs-community/solid-primitives/tree/main/packages/promise) - promise utilities for SolidJS.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Promise
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

// Create a promise that can be resolved/rejected externally
let promise, resolve, reject = createControllablePromise()
```

## License

MIT
