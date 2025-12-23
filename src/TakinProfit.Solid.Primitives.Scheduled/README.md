# TakinProfit.Solid.Primitives.Scheduled

Fable bindings for [@solid-primitives/scheduled](https://github.com/solidjs-community/solid-primitives/tree/main/packages/scheduled) - debounce and throttle utilities.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Scheduled
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

// Debounce a signal
let debouncedSearch = debounce searchTerm 300

// Throttle updates
let throttledScroll = throttle scrollPos 100
```

## License

MIT
