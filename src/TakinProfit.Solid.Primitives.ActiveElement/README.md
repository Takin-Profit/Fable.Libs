<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Active%20Element" alt="Solid Primitives Active Element">
</p>

# @solid-primitives/active-element

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/active-element?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/active-element)
[![size](https://img.shields.io/npm/v/@solid-primitives/active-element?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/active-element)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-3.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Non-reactive and reactive primitives for tracking the active element (focus) in the DOM.

##### Non-reactive primitives:

- [`makeActiveElementListener`](#makeactiveelementlistener) - Listen for changes to `document.activeElement`
- [`makeFocusListener`](#makefocuslistener) - Attaches "blur" and "focus" event listeners to an element

##### Reactive primitives:

- [`createActiveElement`](#createactiveelement) - Provides reactive signal of `document.activeElement`
- [`createFocusSignal`](#createfocussignal) - Provides a signal representing element's focus state

##### Directives:

- [`focus`](#focus) - A directive that notifies you when element becomes active or inactive

##### Helper functions:

- [`trackFocus`](#trackfocus) - Combine focus listener with signal creation
- [`trackActiveElement`](#trackactiveelement) - Combine active element listener with signal creation

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.ActiveElement
femto --resolve
```

## Non-Reactive Primitives

### `makeActiveElementListener`

Attaches event listeners to window, listening for changes of `document.activeElement`.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

let activeElement, setActiveElement = createSignal None
let clear = makeActiveElementListener (fun el -> setActiveElement el)

// Remove listeners (also happens on cleanup)
clear()
```

**Type signature:**
```fsharp
let makeActiveElementListener (callback: Element option -> unit) : unit -> unit
```

---

### `makeFocusListener`

Attaches "blur" and "focus" event listeners to an element.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

let isFocused, setIsFocused = createSignal false
let clear = makeFocusListener myElement setIsFocused true

// Remove listeners (also happens on cleanup)
clear()
```

With custom `useCapture`:

```fsharp
open TakinProfit.Solid.Primitives.ActiveElement

let clear = makeFocusListener myElement setIsFocused false
```

**Type signature:**
```fsharp
let makeFocusListener (target: Element) (callback: bool -> unit) (useCapture: bool) : unit -> unit

// Default useCapture (true)
let makeFocusListenerDefault (target: Element) (callback: bool -> unit) : unit -> unit
```

## Reactive Primitives

### `createActiveElement`

Provides reactive signal of `document.activeElement`. Check which element is currently focused.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

let activeEl = createActiveElement()

createEffect (fun () ->
    match activeEl() with
    | Some el -> printfn "Focused: %s" el.tagName
    | None -> printfn "No element focused"
)
```

**Type signature:**
```fsharp
let createActiveElement () : Accessor<Element option>
```

---

### `createFocusSignal`

Provides a signal representing an element's focus state.

**With static element:**

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

let isFocused = createFocusSignal myElement

printfn "Is focused: %b" (isFocused())  // bool
```

**With signal ref (reactive element reference):**

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

let ref, setRef = createSignal myElement
let isFocused = createFocusSignal (fun () -> ref())
// If element changes, isFocused will track the new element
```

**With JSX ref (wrap in accessor):**

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

let mutable refValue: Element option = None

let isFocused = createFocusSignal (fun () ->
    match refValue with
    | Some el -> el
    | None -> Unchecked.defaultof<Element>
)

Html.div () {
    Html.button (
        ref = fun el -> refValue <- Some (el :?> Element)
    ) {
        "Click me"
    }
}

Solid.createEffect (fun () ->
    printfn "Button focused: %b" (isFocused())
)
```

**Type signature:**
```fsharp
// Static element
let createFocusSignal (target: Element) : Accessor<bool>

// Accessor target
let createFocusSignalAccessor (target: Accessor<Element>) : Accessor<bool>
```

## Directives

### `focus`

A directive that notifies you when an element becomes active or inactive.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

let active, setActive = createSignal false

Html.input () {
    use' "focus" setActive
}
```

Using with Solid.Show:

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

let active, setActive = createSignal false

Html.input () {
    use' "focus" setActive
    Solid.Show (``when`` = active) {
        Html.span () { "Input is focused" }
    }
}
```

## Helper Functions

### `trackFocus`

Create a focus tracking state for an element. Combines `makeFocusListener` with signal creation.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

let isFocused, clear = trackFocus myElement

printfn "Is focused: %b" (isFocused())

// Remove listeners
clear()
```

**Type signature:**
```fsharp
let trackFocus (target: Element) : Accessor<bool> * (unit -> unit)
```

---

### `trackActiveElement`

Create an active element tracker. Combines `makeActiveElementListener` with signal creation.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

let activeElement, clear = trackActiveElement()

Solid.createEffect (fun () ->
    match activeElement() with
    | Some el -> printfn "Active element: %s" el.tagName
    | None -> printfn "No active element"
)

// Remove listeners
clear()
```

**Type signature:**
```fsharp
let trackActiveElement () : Accessor<Element option> * (unit -> unit)
```

## Real-World Examples

### Track Focus on Multiple Elements

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

let createFocusTracker (element: Element) : Accessor<bool> =
    createFocusSignal element

let createComponent () =
    let ref1, setRef1 = Solid.createSignal None
    let ref2, setRef2 = Solid.createSignal None

    let focused1 = Solid.createMemo (fun () ->
        match ref1() with
        | Some el -> createFocusSignal el
        | None -> fun () -> false
    )

    let focused2 = Solid.createMemo (fun () ->
        match ref2() with
        | Some el -> createFocusSignal el
        | None -> fun () -> false
    )

    Html.div () {
        Html.input (
            ref = fun el -> setRef1 (Some el)
        ) {
            Html.text "Input 1"
        }
        Html.input (
            ref = fun el -> setRef2 (Some el)
        ) {
            Html.text "Input 2"
        }

        Html.div () {
            Html.p () {
                $"Input 1 focused: {(focused1())()}"
            }
            Html.p () {
                $"Input 2 focused: {(focused2())()}"
            }
        }
    }
```

### Active Element Highlighter

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

let activeEl = createActiveElement()

let createComponent () =
    Html.div () {
        Html.h1 () { "Focus Tracker" }

        Html.input () {
            Html.text "Input 1"
        }
        Html.button () {
            Html.text "Button"
        }

        Html.div () {
            Html.p () {
                sprintf "Active element: %s"
                    (match activeEl() with
                     | Some el -> el.tagName
                     | None -> "None")
            }
        }
    }
```

### Focus Indicator Component

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.ActiveElement

let FocusIndicator (props: {| element: Element |}) =
    let isFocused, clear = trackFocus props.element

    Html.span (
        class' = sprintf "focus-indicator %s" (if isFocused() then "focused" else "")
    ) {
        Html.text "●"
    }

// Usage
let Component () =
    let inputRef, setInputRef = Solid.createSignal None

    Html.div () {
        Html.input (
            ref = fun el -> setInputRef (Some el)
        ) {
            Html.text "Enter text..."
        }

        Solid.Show (``when`` = inputRef.IsSome) {
            FocusIndicator (
                element = match inputRef() with
                           | Some el -> el
                           | None -> failwith "Should not happen"
            )
        }
    }
```

## API Reference

### Non-Reactive Primitives

| Function | Type Signature |
|----------|---------------|
| `makeActiveElementListener` | `(Element option -> unit) -> (unit -> unit)` |
| `makeFocusListener` | `Element -> (bool -> unit) -> bool -> (unit -> unit)` |
| `makeFocusListenerDefault` | `Element -> (bool -> unit) -> (unit -> unit)` |

### Reactive Primitives

| Function | Type Signature |
|----------|---------------|
| `createActiveElement` | `unit -> Accessor<Element option>` |
| `createFocusSignal` | `Element -> Accessor<bool>` |
| `createFocusSignalAccessor` | `Accessor<Element> -> Accessor<bool>` |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `trackFocus` | `Element -> (Accessor<bool> * (unit -> unit))` |
| `trackActiveElement` | `unit -> (Accessor<Element option> * (unit -> unit))` |

## Demo

https://codesandbox.io/s/solid-primitives-active-element-q4kul?file=/index.tsx

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
