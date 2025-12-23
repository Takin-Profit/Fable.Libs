# TakinProfit.Solid.Primitives.Date

Fable bindings for [@solid-primitives/date](https://github.com/solidjs-community/solid-primitives/tree/main/packages/date) - reactive date utilities.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Date
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Date

// Get current date that updates every second
let now = createDateNow 1000

Html.span () { $"Current time: {now()}" }
```

## License

MIT
