# TakinProfit.Solid.Primitives.ActiveElement

Fable bindings for [@solid-primitives/active-element](https://github.com/solidjs-community/solid-primitives/tree/main/packages/active-element) - reactive primitives for tracking document focus.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.ActiveElement
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

// Track the currently focused element
let activeEl = createActiveElement()

Solid.createEffect(fun () ->
    match activeEl() with
    | Some el -> printfn "Focused: %s" el.tagName
    | None -> printfn "No element focused"
)
```

## API

### createActiveElement

Provides a reactive signal of `document.activeElement`:

```fsharp
let activeEl = createActiveElement()

// Returns Accessor<Element option>
activeEl()
```

### createFocusSignal

Track focus state of a specific element:

```fsharp
// With a static element reference
let isFocused = createFocusSignal myElement

// With a reactive element reference
let ref, setRef = Solid.createSignal myElement
let isFocused = createFocusSignalAccessor (fun () -> ref())
```

### makeActiveElementListener

Non-reactive listener for active element changes:

```fsharp
let clear = makeActiveElementListener (fun el ->
    match el with
    | Some element -> printfn "Focused: %s" element.tagName
    | None -> printfn "No focus"
)

// Clean up when done
clear()
```

### makeFocusListener

Listen for focus/blur events on an element:

```fsharp
let clear = makeFocusListener myElement (fun isFocused ->
    printfn "Element %s" (if isFocused then "focused" else "blurred")
) true // useCapture

// Clean up when done
clear()
```

### Helper Functions

```fsharp
// Track focus with automatic signal creation
let isFocused, clear = trackFocus myElement

// Track active element with automatic signal creation
let activeEl, clear = trackActiveElement()
```

## License

MIT
