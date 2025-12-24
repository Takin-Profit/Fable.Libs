<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Fullscreen" alt="Solid Primitives Fullscreen">
</p>

# @solid-primitives/fullscreen

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/fullscreen?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/fullscreen)
[![size](https://img.shields.io/npm/v/@solid-primitives/fullscreen?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/fullscreen)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-3.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Creates a primitive wrapper around the Fullscreen API that can either be used as a directive or a primitive.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Fullscreen
femto --resolve
```

## How to use it

### Basic Usage

The simplest way to use fullscreen is with the `createFullscreen` function. This requires a signal for both the element ref and the active state:

```fsharp
open Solid
open Solid.Primitives.Fullscreen

let FullscreenButton () =
    let fs, setFs = Solid.createSignal false
    let divRef, setDivRef = Solid.createSignal None

    let isActive = FullscreenPrimitives.createFullscreen (fun () -> divRef()) (fun () -> fs())

    Html.div (
        ?ref = setDivRef,
        onClick = fun _ -> setFs (fun current -> not current)
    ) {
        Html.text (
            if isActive() then "Click to exit fullscreen"
            else "Click to fullscreen"
        )
    }
```

### Using with Options

You can pass fullscreen options like navigation UI preference:

```fsharp
open Solid
open Solid.Primitives.Fullscreen

let FullscreenWithOptions () =
    let fs, setFs = Solid.createSignal false
    let divRef, setDivRef = Solid.createSignal None

    let options = FullscreenOptions.hideNavigation

    let isActive = FullscreenPrimitives.createFullscreenWithOptions
        (fun () -> divRef())
        (fun () -> fs())
        options

    Html.div (
        ?ref = setDivRef,
        onClick = fun _ -> setFs (fun current -> not current)
    ) {
        Html.text (
            if isActive() then "Exit fullscreen"
            else "Enter fullscreen (navigation hidden)"
        )
    }
```

### Using with a Direct Element

If you already have a direct element reference (not a signal), you can use `createFullscreenElement`:

```fsharp
open Solid
open Solid.Primitives.Fullscreen

let FullscreenDirect () =
    let fs, setFs = Solid.createSignal false
    let mutable divElement: HTMLDivElement option = None

    let isActive = FullscreenPrimitives.createFullscreenElement divElement (fun () -> fs())

    Html.div (
        ref = fun el -> divElement <- Some (el :?> HTMLDivElement),
        onClick = fun _ -> setFs (fun current -> not current)
    ) {
        Html.text (
            if isActive() then "Click to exit fullscreen"
            else "Click to fullscreen"
        )
    }
```

### Helper Functions

The package also provides helper functions for working with fullscreen:

```fsharp
open Solid
open Solid.Primitives.Fullscreen

let FullscreenHelpersDemo () =
    // Check if fullscreen is supported
    if FullscreenHelpers.isFullscreenSupported() then
        // Check if currently in fullscreen
        if FullscreenHelpers.isInFullscreen() then
            // Get the current fullscreen element
            match FullscreenHelpers.getFullscreenElement() with
            | Some el ->
                printfn "Element %A is in fullscreen" el
                // Exit fullscreen programmatically
                FullscreenHelpers.exitFullscreen() |> ignore
            | None -> ()
        else
            printfn "Fullscreen is supported but not active"
    else
        Html.p () { "Fullscreen is not supported in this browser" }
```

### Fullscreen Options

The `FullscreenOptions` type controls the navigation UI in fullscreen mode:

```fsharp
// Available options
FullscreenOptions.empty      // No preference (auto)
FullscreenOptions.hideNavigation // Hide navigation UI
FullscreenOptions.showNavigation // Show navigation UI
FullscreenOptions.autoNavigation  // Auto navigation UI

// Example usage with custom options
let options = { navigationUI = Some "hide" }
let isActive = FullscreenPrimitives.createFullscreenWithOptions refSignal activeSignal options
```

## Demo

TODO: Add link to live demo

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)
