<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Event%20Listener" alt="Solid Primitives Event Listener">
</p>

# @solid-primitives/event-listener

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/event-listener?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/event-listener)
[![size](https://img.shields.io/npm/v/@solid-primitives/event-listener?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/event-listener)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-3.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

A set of primitives that help with listening to DOM and Custom Events.

- [`makeEventListener`](#makeeventlistener) - Non-reactive primitive for adding event listeners
- [`makeEventListenerStack`](#makeeventlistenerstack) - Creates a stack of event listeners
- [`createEventListener`](#createeventlistener) - Reactive version of makeEventListener
- [`createEventSignal`](#createeventsignal) - Captures events in a signal
- [`createEventListenerMap`](#createeventlistenermap) - Listens to a map of events
- [`WindowEventListener`](#windoweventlistener) - Listen to window events via component
- [`DocumentEventListener`](#documenteventlistener) - Listen to document events via component
- [`preventDefault`](#preventdefault) - Wraps handler with e.preventDefault()
- [`stopPropagation`](#stoppropagation) - Wraps handler with e.stopPropagation()

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.EventListener
femto --resolve
```

## Types

### EventListenerOptions

```fsharp
type EventListenerOptions = U2<bool, AddEventListenerOptions>
```

Helper module:

```fsharp
module EventListenerHelpers =
    let captureOption (capture: bool) : EventListenerOptions
    let passiveOption (passive: bool) : EventListenerOptions
    let eventOptions (passive: bool option) (capture: bool option) (once: bool option) : EventListenerOptions
```

## Non-Reactive Primitives

### makeEventListener

Creates an event listener that automatically disposes on cleanup.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

let clear = makeEventListener window "click" (fun e ->
    printfn "Clicked!"
) None

// Remove listener early
clear()
```

With options:

```fsharp
let options = EventListenerHelpers.passiveOption true
let clear = makeEventListener window "scroll" (fun e -> ...) (Some options)
```

**Type signature:**
```fsharp
let makeEventListener<'Target when 'Target :> EventTarget>
    (target: 'Target)
    (eventType: string)
    (handler: Event -> unit)
    (options: EventListenerOptions option)
    : unit -> unit
```

### makeEventListenerStack

Creates a stack of event listeners that automatically dispose on cleanup.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

let listen, clear = makeEventListenerStack document None

let mouseHandler _ = printfn "Mouse moved!"
let clickHandler _ = printfn "Clicked!"

listen("mousemove", mouseHandler, None) |> ignore
listen("click", clickHandler, None) |> ignore

// Remove all listeners
clear()
```

**Type signature:**
```fsharp
let makeEventListenerStack<'Target when 'Target :> EventTarget>
    (target: 'Target)
    (options: EventListenerOptions option)
    : (string * (Event -> unit) * EventListenerOptions option -> (unit -> unit)) * (unit -> unit)
```

## Reactive Primitives

### createEventListener

Reactive version of makeEventListener. Target and event type can be signals.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

let ref, setRef = Solid.createSignal None
let eventType, setEventType = Solid.createSignal "mousemove"

createEventListener (fun () -> ref()) eventType (fun e ->
    printfn "Event: %s" eventType()
) None

Html.div (
    ref = fun el -> setRef (Some el)
) {}
```

**Type signatures:**
```fsharp
let createEventListener<'Target, 'EventType>
    (target: 'Target)
    (eventType: 'EventType)
    (handler: Event -> unit)
    (options: EventListenerOptions option)
    : unit
```

Listening to multiple events:

```fsharp
createEventListener element [| "mousemove"; "mouseenter"; "mouseleave" |] handler None
```

### createEventSignal

Captures events in a signal instead of a callback.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

let lastEvent = createEventSignal window "mousemove" None

Solid.createEffect (fun () ->
    match lastEvent() with
    | Some e ->
        let me = e :?> MouseEvent
        printfn "Mouse position: %d, %d" me.clientX me.clientY
    | None -> ()
)
```

**Type signature:**
```fsharp
let createEventSignal<'Target, 'EventType>
    (target: 'Target)
    (eventType: 'EventType)
    (options: EventListenerOptions option)
    : Accessor<Event option>
```

### createEventListenerMap

Listens to a map of events with individual callbacks.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

createEventListenerMap element {|
    "mousemove" = fun (e: Event) -> handleMouse e
    "click" = fun (e: Event) -> handleClick e
    "touchend" = fun (e: Event) -> handleTouch e
|} None
```

**Type signature:**
```fsharp
let createEventListenerMap<'Target, 'HandlersMap>
    (target: 'Target)
    (handlersMap: 'HandlersMap)
    (options: EventListenerOptions option)
    : unit
```

## Component Listeners

### WindowEventListener

Listen to window events using a component.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

WindowEventListener {|
    onMouseMove = fun (e: MouseEvent) ->
        printfn "Mouse: %d, %d" e.clientX e.clientY
    onClick = fun (e: MouseEvent) ->
        printfn "Window clicked!"
    onResize = fun (e: UIEvent) ->
        printfn "Window resized!"
|}
```

### DocumentEventListener

Listen to document events using a component.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

DocumentEventListener {|
    onClick = fun (e: MouseEvent) ->
        printfn "Document clicked!"
    onKeyDown = fun (e: KeyboardEvent) ->
        printfn "Key: %s" e.key
    onScroll = fun (e: Event) ->
        printfn "Scrolled!"
|}
```

## Callback Wrappers

### preventDefault

Wraps handler with `e.preventDefault()` call.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

let handleClick (e: MouseEvent) =
    printfn "Clicked!"

makeEventListener window "click" (preventDefault handleClick) None

// Or in JSX:
Html.button (
    onClick = preventDefault handleClick
) {
    "Click me"
}
```

### stopPropagation

Wraps handler with `e.stopPropagation()` call.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

let handleClick (e: MouseEvent) =
    printfn "Clicked!"

makeEventListener element "click" (stopPropagation handleClick) None

// Or in JSX:
Html.div (
    onClick = stopPropagation handleClick
) {
    "Click me (won't bubble)"
}
```

### stopImmediatePropagation

Wraps handler with `e.stopImmediatePropagation()` call.

```fsharp
let handleClick (e: MouseEvent) =
    printfn "Clicked!"

makeEventListener element "click" (stopImmediatePropagation handleClick) None
```

## Directive

### eventListener

Directive for `use:eventListener` in JSX.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

Html.button () {
    use' "eventListener" ("click", (fun e -> printfn "Clicked!"), None)
    "Click me"
}
```

## Real-World Examples

### Click Outside Component

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

let ClickOutside (props: {| onOutsideClick: unit -> unit |}) =
    let ref, setRef = Solid.createSignal None
    let elementRef, setElementRef = Solid.createSignal None

    let handleClickOutside (e: Event) =
        match elementRef() with
        | Some el when not (el.contains (e.target :?> Node)) ->
            props.onOutsideClick()
        | _ -> ()

    Solid.onMount (fun () ->
        makeEventListener window "click" handleClickOutside None |> ignore
    )

    Html.div (
        ref = fun el -> setElementRef (Some el)
    ) {
        Html.div (ref = fun el -> setRef (Some el)) {
            "Click inside me"
        }
    }
```

### Keyboard Shortcuts

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

let KeyboardShortcuts () =
    let shortcuts = [|
        { keys = "Ctrl+S"; action = fun _ -> printfn "Save!" }
        { keys = "Ctrl+Z"; action = fun _ -> printfn "Undo!" }
        { keys = "Escape"; action = fun _ -> printfn "Cancel!" }
    |]

    let handleKeydown (e: KeyboardEvent) =
        let keyCombination =
            [|
                if e.ctrlKey then "Ctrl"
                if e.shiftKey then "Shift"
                if e.altKey then "Alt"
                e.key
            |]
            |> String.concat "+"

        for shortcut in shortcuts do
            if shortcut.keys = keyCombination then
                shortcut.action()

    WindowEventListener {|
        onKeyDown = handleKeydown
    |}

    Html.div () {
        "Press Ctrl+S, Ctrl+Z, or Escape"
    }
```

### Mouse Position Tracker

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

let MouseTracker () =
    let lastEvent = createEventSignal window "mousemove" None

    let position = Solid.createMemo (fun () ->
        match lastEvent() with
        | Some e ->
            let me = e :?> MouseEvent
            {| X = me.clientX; Y = me.clientY |}
        | None -> {| X = 0; Y = 0 |}
    )

    Html.div () {
        Html.p () {
            sprintf "Mouse position: X=%d, Y=%d" position().X position().Y
        }
    }
```

### Resize Observer

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

let ResizeObserverComponent () =
    let dimensions, setDimensions = Solid.createSignal {| Width = 0; Height = 0 |}

    let handleResize (e: UIEvent) =
        setDimensions {|
            Width = Browser.Dom.window.innerWidth
            Height = Browser.Dom.window.innerHeight
        |}

    WindowEventListener {|
        onResize = handleResize
    |}

    Html.div () {
        Html.p () {
            sprintf "Window: %dx%d" dimensions().Width dimensions().Height
        }
    }
```

### Double Click Handler

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

let DoubleClickButton () =
    let clickCount, setClickCount = Solid.createSignal 0
    let timer, setTimer = Solid.createSignal None

    let handleClick (e: MouseEvent) =
        let newCount = clickCount() + 1
        setClickCount newCount

        if newCount = 2 then
            printfn "Double clicked!"
            setClickCount 0
            match timer() with
            | Some t -> Browser.Dom.window.clearTimeout t
            | None -> ()
        else
            match timer() with
            | Some t -> Browser.Dom.window.clearTimeout t
            | None -> ()
            setTimer (Some (Browser.Dom.window.setTimeout(fun () ->
                setClickCount 0
            , 300))

    Html.button (
        onClick = handleClick
    ) {
        "Double click me"
    }
```

### Scroll Position Indicator

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

let ScrollIndicator () =
    let scrollPercent, setScrollPercent = Solid.createSignal 0.0

    let handleScroll (e: Event) =
        let scrollTop = Browser.Dom.window.pageYOffset
        let docHeight = Browser.Dom.document.documentElement.scrollHeight - Browser.Dom.window.innerHeight
        let percent = if docHeight > 0 then (float scrollTop / float docHeight) * 100.0 else 0.0
        setScrollPercent percent

    WindowEventListener {|
        onScroll = handleScroll
    |}

    Html.div () {
        Html.div (
            class' = "progress-bar",
            style = sprintf "width: %.2f%%" scrollPercent()
        ) {}
    }
```

### Custom Event Dispatcher

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

let EventDispatcher () =
    let dispatchCustomEvent (eventName: string) (data: obj) =
        let event = Browser.Types.CustomEvent.Create(eventName, {| ``detail`` = data |})
        Browser.Dom.window.dispatchEvent event |> ignore

    // Listen for custom event
    let handleCustomEvent (e: Event) =
        let customEvent = e :?> CustomEvent
        printfn "Received: %A" customEvent.detail

    makeEventListener window "myCustomEvent" handleCustomEvent None

    Html.div () {
        Html.button (
            onClick = fun _ -> dispatchCustomEvent "myCustomEvent" {| message = "Hello!" |}
        ) {
            "Dispatch custom event"
        }
    }
```

## API Reference

### Non-Reactive Primitives

| Function | Type Signature |
|----------|---------------|
| `makeEventListener` | `EventTarget -> string -> (Event -> unit) -> EventListenerOptions option -> (unit -> unit)` |
| `makeEventListenerStack` | `EventTarget -> EventListenerOptions option -> (string -> (Event -> unit) * EventListenerOptions option -> (unit -> unit)) * (unit -> unit)` |

### Reactive Primitives

| Function | Type Signature |
|----------|---------------|
| `createEventListener` | `'Target -> 'EventType -> (Event -> unit) -> EventListenerOptions option -> unit` |
| `createEventSignal` | `'Target -> 'EventType -> EventListenerOptions option -> Accessor<Event option>` |
| `createEventListenerMap` | `'Target -> 'HandlersMap -> EventListenerOptions option -> unit` |

### Callback Wrappers

| Function | Type Signature |
|----------|---------------|
| `preventDefault` | `(Event -> unit) -> (Event -> unit)` |
| `stopPropagation` | `(Event -> unit) -> (Event -> unit)` |
| `stopImmediatePropagation` | `(Event -> unit) -> (Event -> unit)` |

## Demo

https://codesandbox.io/s/solid-primitives-event-listener-elti5

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
