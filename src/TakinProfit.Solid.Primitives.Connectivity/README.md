# TakinProfit.Solid.Primitives.Connectivity

Fable bindings for [@solid-primitives/connectivity](https://github.com/solidjs-community/solid-primitives/tree/main/packages/connectivity) - reactive network status detection.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Connectivity
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Connectivity

let isOnline = useConnectivitySignal()

Solid.createEffect (fun () ->
    if isOnline() then
        printfn "Connected!"
    else
        printfn "Offline"
)
```

## API

### useConnectivitySignal

Singleton signal that reuses event listeners across components:

```fsharp
let isOnline = useConnectivitySignal()

Solid.Show(``when`` = isOnline, fallback = Html.span () { "📡 Offline" }) {
    Html.span () { "✅ Online" }
}
```

### createConnectivitySignal

Creates a new signal instance:

```fsharp
let isOnline = createConnectivitySignal()
isOnline() // bool
```

### makeConnectivityListener

Non-reactive callback-based listener:

```fsharp
let clear = makeConnectivityListener (fun isOnline ->
    printfn "Online: %b" isOnline
)

// Clean up
clear()
```

## License

MIT
