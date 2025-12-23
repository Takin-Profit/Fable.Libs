# TakinProfit.Solid.Primitives.Share

Fable bindings for [@solid-primitives/share](https://github.com/solidjs-community/solid-primitives/tree/main/packages/share) - Web Share API integration.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Share
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

// Share content natively
share {| title = "My App"; text = "Check this out!"; url = "https://example.com" |} |> ignore
```

## License

MIT
