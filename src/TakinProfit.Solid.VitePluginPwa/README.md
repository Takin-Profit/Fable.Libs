# TakinProfit.Solid.VitePluginPwa

Fable bindings for [vite-plugin-pwa](https://vite-pwa-org.netlify.app/) - PWA service worker registration for SolidJS applications.

## Installation

```bash
# Install the NuGet package
dotnet add package TakinProfit.Solid.VitePluginPwa

# Use Femto to install npm dependencies
femto --resolve
```

Or manually:
```bash
npm install vite-plugin-pwa workbox-window
```

## Vite Configuration

Add to your `vite.config.ts`:

```typescript
import { defineConfig } from 'vite'
import solidPlugin from 'vite-plugin-solid'
import { VitePWA } from 'vite-plugin-pwa'

export default defineConfig({
  plugins: [
    solidPlugin(),
    VitePWA({
      registerType: 'autoUpdate',
      manifest: {
        name: 'My App',
        short_name: 'App',
        theme_color: '#ffffff'
      }
    })
  ]
})
```

## Quick Start

```fsharp
open Solid.VitePluginPwa

open TakinProfit.Solid
open TakinProfit.Solid.VitePluginPwa
let App () =
    let sw = useRegisterSW()
    let needRefresh, _ = sw.needRefresh
    let offlineReady, _ = sw.offlineReady
    Html.div () {
        Solid.Show(``when`` = offlineReady) {
            Html.div () {| "App ready to work offline" |}
        }
        Solid.Show(``when`` = needRefresh) {
            Html.div () {
                Html.span () {| "New content available" |}
                Html.button [
                    Ev.onClick (fun _ -> sw.updateServiceWorker(true) |> ignore)
                ] {| "Reload" |}
            }
    }
```

## API

### useRegisterSW

Basic service worker registration:

```fsharp
open Solid.VitePluginPwa

let sw = useRegisterSW()
// Reactive signals
let needRefresh, setNeedRefresh = sw.needRefresh
let offlineReady, setOfflineReady = sw.offlineReady
// Update the service worker
sw.updateServiceWorker(true) |> ignore  // true = reload page
```

### useRegisterSWWith

Registration with options:

```fsharp
open Solid.VitePluginPwa

let options =
    RegisterSWOptions.empty
    |> RegisterSWOptions.withOnNeedRefresh (fun () ->
        printfn "New content available!"
    )
    |> RegisterSWOptions.withOnOfflineReady (fun () ->
        printfn "App ready for offline use"
    |> RegisterSWOptions.withOnRegisterError (fun err ->
        printfn "SW registration failed: %A" err
let sw = useRegisterSWWith options
```

### RegisterSWOptions

```fsharp
open Solid.VitePluginPwa

type RegisterSWOptions = {
    immediate: bool option          // Register on load
    onNeedRefresh: (unit -> unit) option
    onOfflineReady: (unit -> unit) option
    onRegistered: (ServiceWorkerRegistration option -> unit) option
    onRegisteredSW: (string -> ServiceWorkerRegistration option -> unit) option
    onRegisterError: (obj -> unit) option
}
```

### Periodic Updates

Automatically check for updates:

```fsharp
open Solid.VitePluginPwa

// Check every hour
let sw = setupPeriodicUpdates hourlyUpdateInterval
// Check every 15 minutes
let sw = setupPeriodicUpdates quarterHourlyUpdateInterval
// Check every 5 minutes
let sw = setupPeriodicUpdates fiveMinuteUpdateInterval
// Custom interval (in milliseconds)
let sw = setupPeriodicUpdates (30 * 60 * 1000)  // 30 minutes
```

## Update Prompt Component

```fsharp
open Solid.VitePluginPwa

let UpdatePrompt () =
    let sw = useRegisterSW()
    let needRefresh, _ = sw.needRefresh
    Solid.Show(``when`` = needRefresh) {
        Html.div [
            Attr.className "update-toast"
        ] {
            Html.span () {| "A new version is available!" |}
            Html.button [
                Ev.onClick (fun _ ->
                    sw.updateServiceWorker(true) |> ignore
                )
            ] {| "Update" |}
                    let _, setNeedRefresh = sw.needRefresh
                    setNeedRefresh false
            ] {| "Dismiss" |}
        }
    }
```

## License

MIT
