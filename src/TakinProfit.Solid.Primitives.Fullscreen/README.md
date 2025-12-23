# TakinProfit.Solid.Primitives.Fullscreen

Fable bindings for [@solid-primitives/fullscreen](https://github.com/solidjs-community/solid-primitives/tree/main/packages/fullscreen) - reactive fullscreen API control.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Fullscreen
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Fullscreen

let fs, setFs = Solid.createSignal false
let mutable containerRef: HTMLElement option = None

let isActive = createFullscreen (fun () -> containerRef) (fun () -> fs())

Html.div () {
    Html.div [
        Attr.ref (fun el -> containerRef <- Some el)
    ] { "Fullscreen content" }
    Html.button [
        Ev.onClick (fun _ -> setFs (not (fs())))
    ] { if isActive() then "Exit" else "Fullscreen" }
}
```

## API

### createFullscreen

Reactive fullscreen controller:

```fsharp
let isActive = createFullscreen
    (fun () -> elementRef)  // element accessor
    (fun () -> shouldBeFullscreen())  // active state
```

### With Options

```fsharp
let isActive = createFullscreenWithOptions
    (fun () -> elementRef)
    (fun () -> fs())
    FullscreenOptions.hideNavigation
```

### Helpers

```fsharp
if isFullscreenSupported() then
    // Fullscreen is available

if isInFullscreen() then
    // Currently in fullscreen

// Programmatic control
exitFullscreen() |> ignore
requestFullscreen element |> ignore
```

## License

MIT
