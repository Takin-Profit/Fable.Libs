<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Connectivity" alt="Solid Primitives Connectivity">
</p>

# @solid-primitives/connectivity

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/connectivity?style=for-the-badge&label=size)](https://bundlephobia.com/package/@solid-primitives/connectivity)
[![version](https://img.shields.io/npm/v/@solid-primitives/connectivity?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/connectivity)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-2.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

A [`navigator.onLine`](https://developer.mozilla.org/en-US/docs/Web/API/Navigator/Online_and_offline_events) signal that tells you when browser _thinks_ you're online. Connectivity is determined by your browser, which is a best-effort process.

- [`makeConnectivityListener`](#makeconnectivitylistener) - Attaches event listeners and fires callback whenever `window.onLine` changes.
- [`createConnectivitySignal`](#createconnectivitysignal) - A signal representing browser's interpretation of whether it is on- or offline.
- [`useConnectivitySignal`](#useconnectivitysignal) - Singleton root variant that reuses event listeners and signals.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Connectivity
femto --resolve
```

## `makeConnectivityListener`

Attaches event listeners and fires callback whenever `window.onLine` changes.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Connectivity

let clear = makeConnectivityListener (fun isOnline ->
    printfn "Online: %b" isOnline
)

// Remove event listeners (also happens on cleanup)
clear()
```

**Type signature:**
```fsharp
let makeConnectivityListener (callback: bool -> unit) : (unit -> unit)
```

## `createConnectivitySignal`

A signal representing browser's interpretation of whether it is on- or offline.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Connectivity

let isOnline = createConnectivitySignal()

Solid.createEffect (fun () ->
    if isOnline() then
        printfn "Connected!"
    else
        printfn "Offline"
)

isOnline() // T: bool
```

**Type signature:**
```fsharp
let createConnectivitySignal () : Accessor<bool>
```

## `useConnectivitySignal`

This primitive provides a [singleton root](https://github.com/solidjs-community/solid-primitives/tree/main/packages/rootless#createSingletonRoot) variant that will reuse event listeners and signals across dependents.

It's behavior is the same as [`createConnectivitySignal`](#createconnectivitysignal), but it will reuse the same signal instance across multiple calls.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Connectivity

let isOnline = useConnectivitySignal()

isOnline() // T: bool
```

**Type signature:**
```fsharp
let useConnectivitySignal () : Accessor<bool>
```

## Real-World Examples

### Online Status Indicator

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Connectivity

let OnlineStatusIndicator () =
    let isOnline = createConnectivitySignal()

    Html.div (
        class' = sprintf "status %s" (if isOnline() then "online" else "offline")
    ) {
        Html.span (class' = "status-dot") {}
        Html.text (if isOnline() then "Connected" else "Offline")
    }
```

### Network-Aware Component

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Connectivity

let NetworkAwareComponent () =
    let isOnline = createConnectivitySignal()
    let data, setData = Solid.createSignal None

    // Fetch data when coming online
    Solid.createEffect (fun () ->
        if isOnline() then
            promise {
                let! result = fetchData()
                setData (Some result)
            }
        else
            setData None
    )

    Html.div () {
        Solid.Show (``when`` = (fun () -> not isOnline())) {
            Html.div (class' = "offline-message") {
                Html.h2 () { "You are offline" }
                Html.p () { "Please check your internet connection." }
            }
        }

        Solid.Show (``when`` = (fun () -> data().IsNone)) {
            Html.p () { "Loading data..." }
        }

        Solid.Show (``when`` = (fun () -> data().IsSome)) {
            Html.div () {
                "Data loaded successfully!"
            }
        }
    }
```

### Connection Logger

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Connectivity

let ConnectionLogger () =
    let clear = makeConnectivityListener (fun isOnline ->
        let timestamp = Browser.Dom.Date.now()
        printfn "[%O] Status changed: %b" timestamp isOnline
    )

    // Cleanup on unmount
    Solid.onCleanup clear

    Html.div () {
        Html.h2 () { "Connection Status" }
        Html.p () { "Check console for connection event logs." }
    }
```

### Sync Status Display

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Connectivity

type SyncStatusProps = {
    lastSync: DateTimeOffset option
}

let SyncStatus (props: SyncStatusProps) =
    let isOnline = createConnectivitySignal()

    let syncStatus = Solid.createMemo (fun () ->
        match props.lastSync with
        | Some last when isOnline() -> "Synced"
        | Some last -> "Sync pending (offline)"
        | None when isOnline() -> "Ready to sync"
        | None -> "Offline - not synced"
    )

    Html.div (class' = "sync-status") {
        Html.span (class' = "status-dot") {}
        Html.text syncStatus()

        match props.lastSync with
        | Some last ->
            Html.span (class' = "last-sync") {
                sprintf "Last sync: %s" last.ToString("HH:mm:ss")
            }
        | None -> ()
    }
```

### Auto-Refresh on Reconnect

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Connectivity

let AutoRefreshComponent () =
    let isOnline = createConnectivitySignal()
    let wasOffline, setWasOffline = Solid.createSignal false

    // Detect when coming back online
    Solid.createEffect (fun () ->
        if isOnline() && wasOffline() then
            // Coming back online - refresh data
            promise {
                do! refreshData()
                setWasOffline false
            }
        else if not isOnline() then
            setWasOffline true
    )

    Html.div () {
        Html.h2 () { "Auto-Refresh Component" }
        Html.p () {
            sprintf "Status: %s" (if isOnline() then "Online" else "Offline")
        }
    }
```

## API Reference

| Function | Type Signature |
|----------|---------------|
| `makeConnectivityListener` | `(bool -> unit) -> (unit -> unit)` |
| `createConnectivitySignal` | `unit -> Accessor<bool>` |
| `useConnectivitySignal` | `unit -> Accessor<bool>` |

## Demo

https://codesandbox.io/s/solid-primitives-connectivity-demo-2m76q?file=/index.tsx

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
