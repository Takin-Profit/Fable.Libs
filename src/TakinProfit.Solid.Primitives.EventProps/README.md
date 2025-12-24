<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Event%20Props" alt="Solid Primitives Event Props">
</p>

# @solid-primitives/event-props

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/event-props?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/event-props)
[![size](https://img.shields.io/npm/v/@solid-primitives/event-props?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/event-props)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-2.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Primitive that creates event props and a reactive store containing latest events.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.EventProps
femto --resolve
```

## Types

### EventStore

Reactive store containing the latest event for each event type. Access events by name.

```fsharp
type EventStore =
    abstract click: MouseEvent option
    abstract dblclick: MouseEvent option
    abstract mousedown: MouseEvent option
    abstract mouseup: MouseEvent option
    abstract mousemove: MouseEvent option
    abstract mouseenter: MouseEvent option
    abstract mouseleave: MouseEvent option
    abstract mouseover: MouseEvent option
    abstract mouseout: MouseEvent option
    abstract touchstart: TouchEvent option
    abstract touchend: TouchEvent option
    abstract touchmove: TouchEvent option
    abstract touchcancel: TouchEvent option
    abstract pointerdown: PointerEvent option
    abstract pointerup: PointerEvent option
    abstract pointermove: PointerEvent option
    abstract pointerenter: PointerEvent option
    abstract pointerleave: PointerEvent option
    abstract pointercancel: PointerEvent option
    abstract keydown: KeyboardEvent option
    abstract keyup: KeyboardEvent option
    abstract keypress: KeyboardEvent option
    abstract focus: FocusEvent option
    abstract blur: FocusEvent option
    abstract input: Event option
    abstract change: Event option
    abstract submit: Event option
    abstract scroll: Event option
    abstract wheel: WheelEvent option
    abstract contextmenu: MouseEvent option
    abstract drag: DragEvent option
    abstract dragstart: DragEvent option
    abstract dragend: DragEvent option
    abstract dragover: DragEvent option
    abstract dragenter: DragEvent option
    abstract dragleave: DragEvent option
    abstract drop: DragEvent option
```

Each event includes a `ts` timestamp property (when accessed via `?ts`).

### EventProps

Props object to spread onto JSX elements.

```fsharp
type EventProps = obj
```

## API

### createEventProps

Create event props and a reactive event store.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventProps

let events, eventProps = createEventProps [| "mousedown"; "mousemove"; "mouseup" |]

let isMouseDown = Solid.createMemo (fun () ->
    let downTs = events.mousedown |> Option.map (fun e -> e?ts) |> Option.defaultValue 0.0
    let upTs = events.mouseup |> Option.map (fun e -> e?ts) |> Option.defaultValue 1.0
    downTs > upTs
)

Solid.createEffect (fun () ->
    if isMouseDown() then
        match events.mousemove with
        | Some e ->
            printfn "Mouse position: %d, %d" e.clientX e.clientY
        | None -> ()
)
```

**Type signature:**
```fsharp
let createEventProps (eventNames: string array) : EventStore * EventProps
```

### Convenience Functions

Pre-configured event props for common event groups:

```fsharp
// Mouse events: mousedown, mousemove, mouseup
let events, eventProps = createMouseEventProps ()

// Touch events: touchstart, touchmove, touchend, touchcancel
let events, eventProps = createTouchEventProps ()

// Pointer events: pointerdown, pointermove, pointerup, pointercancel
let events, eventProps = createPointerEventProps ()

// Keyboard events: keydown, keyup, keypress
let events, eventProps = createKeyboardEventProps ()

// Focus events: focus, blur
let events, eventProps = createFocusEventProps ()

// Drag events: drag, dragstart, dragend, dragover, dragenter, dragleave, drop
let events, eventProps = createDragEventProps ()
```

## Helper Functions

### Event Timestamp

Get timestamp from an event:

```fsharp
let ts = getEventTimestamp events.mousedown  // float option
```

### Event Ordering

Check if one event happened after another:

```fsharp
let isAfter = isAfter events.mousedown events.mouseup  // bool
```

### Mouse Position

Get mouse position from event:

```fsharp
let x = getClientX events.mousemove  // float option
let y = getClientY events.mousemove  // float option
let pos = getClientPosition events.mousemove  // (float * float) option
```

### Keyboard

Get key from keyboard event:

```fsharp
let key = getKey events.keydown  // string option

// Check if key is currently pressed
let isPressed = isKeyPressed events.keydown events.keyup  // bool
```

**Type signatures:**
```fsharp
let getEventTimestamp (event: obj option) : float option
let isAfter (event1: obj option) (event2: obj option) : bool
let getClientX (event: MouseEvent option) : float option
let getClientY (event: MouseEvent option) : float option
let getClientPosition (event: MouseEvent option) : (float * float) option
let getKey (event: KeyboardEvent option) : string option
let isKeyPressed (keydown: KeyboardEvent option) (keyup: KeyboardEvent option) : bool
```

## Real-World Examples

### Draggable Element

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventProps

let DraggableElement () =
    let events, eventProps = createMouseEventProps ()

    let position, setPosition = Solid.createSignal {| X = 0.0; Y = 0.0 |}
    let isDragging, setIsDragging = Solid.createSignal false
    let dragStart, setDragStart = Solid.createSignal {| X = 0.0; Y = 0.0 |}

    // Check if mouse is down (dragging)
    let isMouseDown = Solid.createMemo (fun () ->
        let downTs = events.mousedown |> Option.map (fun e -> e?ts) |> Option.defaultValue 0.0
        let upTs = events.mouseup |> Option.map (fun e -> e?ts) |> Option.defaultValue 1.0
        downTs > upTs
    )

    Solid.createEffect (fun () ->
        if isDragging() then
            match events.mousemove with
            | Some e ->
                let dx = e.clientX - dragStart().X
                let dy = e.clientY - dragStart().Y
                setPosition {| X = dx; Y = dy |}
            | None -> ()
    )

    Html.div (
        style = fun () -> sprintf "transform: translate(%dpx, %dpx)" position().X position().Y
    ) {
        spreadProps eventProps
        "Drag me!"
    }
```

### Keyboard Tracker

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventProps

let KeyboardTracker () =
    let events, eventProps = createKeyboardEventProps ()

    let lastKey = Solid.createMemo (fun () ->
        events.keydown |> Option.bind (fun e ->
            if isKeyPressed events.keydown events.keyup then
                Some e.key
            else
                None
        )
    )

    Html.div () {
        Html.h2 () { "Keyboard Tracker" }
        Html.p () {
            sprintf "Last key pressed: %s" (defaultArg lastKey() "None")
        }
        Html.div (style = "margin-top: 1rem; padding: 1rem; border: 1px solid #ccc;") {
            spreadProps eventProps
            "Click here and type..."
        }
    }
```

### Click and Drag Tracker

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventProps

let ClickAndDragTracker () =
    let events, eventProps = createMouseEventProps ()

    let isMouseDown = Solid.createMemo (fun () ->
        let downTs = events.mousedown |> Option.map (fun e -> e?ts) |> Option.defaultValue 0.0
        let upTs = events.mouseup |> Option.map (fun e -> e?ts) |> Option.defaultValue 1.0
        downTs > upTs
    )

    Html.div () {
        Html.h2 () { "Click and Drag Tracker" }
        Html.p () {
            sprintf "Mouse is %s" (if isMouseDown() then "DOWN" else "UP")
        }

        Solid.Show (``when`` = (fun () -> events.mousemove.IsSome)) {
            Html.p () {
                sprintf "Position: %d, %d"
                    (defaultArg (getClientX events.mousemove) 0)
                    (defaultArg (getClientY events.mousemove) 0)
            }
        }

        Html.div (
            style = "padding: 2rem; border: 2px solid #333; cursor: pointer;"
        ) {
            spreadProps eventProps
            "Click and drag on me!"
        }
    }
```

### Multi-Touch Tracker

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventProps

let TouchTracker () =
    let events, eventProps = createTouchEventProps ()

    let touchCount = Solid.createMemo (fun () ->
        events.touchmove |> Option.map (fun e -> e.touches.Length) |> Option.defaultValue 0
    )

    Html.div () {
        Html.h2 () { "Touch Tracker" }
        Html.p () {
            sprintf "Touch points: %d" touchCount()
        }

        Solid.Show (``when`` = (fun () -> events.touchstart.IsSome)) {
            Html.p () { "Touch started!" }
        }

        Solid.Show (``when`` = (fun () -> events.touchend.IsSome)) {
            Html.p () { "Touch ended!" }
        }

        Html.div (
            style = "padding: 2rem; border: 2px solid #333;"
        ) {
            spreadProps eventProps
            "Touch me!"
        }
    }
```

### Pointer Events

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventProps

let PointerTracker () =
    let events, eventProps = createPointerEventProps ()

    let pointerType = Solid.createMemo (fun () ->
        events.pointerdown |> Option.map (fun e -> e.pointerType) |> Option.defaultValue "unknown"
    )

    Html.div () {
        Html.h2 () { "Pointer Tracker" }
        Html.p () {
            sprintf "Pointer type: %s" pointerType()
        }

        Solid.Show (``when`` = (fun () -> events.pointermove.IsSome)) {
            Html.p () {
                sprintf "Position: %d, %d"
                    (defaultArg (getClientX events.pointermove) 0)
                    (defaultArg (getClientY events.pointermove) 0)
            }
        }

        Html.div (
            style = "padding: 2rem; border: 2px solid #333;"
        ) {
            spreadProps eventProps
            "Move pointer over me!"
        }
    }
```

### Focus Tracker

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventProps

let FocusTracker () =
    let events, eventProps = createFocusEventProps ()

    let isFocused = Solid.createMemo (fun () ->
        events.focus.IsSome && events.blur.IsNone
    )

    Html.div () {
        Html.h2 () { "Focus Tracker" }
        Html.p () {
            sprintf "Status: %s" (if isFocused() then "Focused" else "Not focused")
        }

        Html.input (
            type' = "text",
            placeholder = "Click here to focus",
            style = "padding: 0.5rem; font-size: 1rem;"
        ) {
            spreadProps eventProps
        }
    }
```

### Event Logger

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventProps

let EventLogger () =
    let events, eventProps = createMouseEventProps ()

    let log, setLog = Solid.createSignal [||]

    let addLog (eventType: string) (e: Event) =
        setLog (fun logs ->
            Array.append logs [| sprintf "%s: X=%d, Y=%d" eventType (e :?> MouseEvent).clientX (e :?> MouseEvent).clientY |]
        )

    Solid.createEffect (fun () ->
        events.mousedown |> Option.iter (addLog "mousedown")
        events.mouseup |> Option.iter (addLog "mouseup")
        events.click |> Option.iter (addLog "click")
    )

    Html.div () {
        Html.h2 () { "Event Logger" }
        Html.div (
            style = "padding: 1rem; border: 2px solid #333; margin-bottom: 1rem;"
        ) {
            spreadProps eventProps
            "Click on me!"
        }

        Html.div (
            style = "max-height: 200px; overflow-y: auto; border: 1px solid #ccc; padding: 0.5rem;"
        ) {
            Solid.For (each = log(), children = fun entry _ ->
                Html.div (style = "padding: 0.25rem 0; border-bottom: 1px solid #eee;") {
                    entry
                }
            )
        }
    }
```

### Drag and Drop Zone

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventProps

let DragDropZone () =
    let events, eventProps = createDragEventProps ()

    let isDraggingOver, setIsDraggingOver = Solid.createSignal false

    let dragFiles, setDragFiles = Solid.createSignal [||]

    Solid.createEffect (fun () ->
        match events.drop with
        | Some e ->
            let files = e.dataTransfer.files
            setDragFiles files
            setIsDraggingOver false
            // Prevent default browser behavior
            e.preventDefault()
            e.stopPropagation()
        | None -> ()
    )

    Solid.createEffect (fun () ->
        if events.dragenter.IsSome || events.dragover.IsSome then
            setIsDraggingOver true
        elif events.dragleave.IsSome || events.dragend.IsSome then
            setIsDraggingOver false
    )

    Html.div (
        style = fun () -> sprintf "padding: 2rem; border: 2px dashed %s; text-align: center;"
            (if isDraggingOver() then "#4CAF50" else "#ccc")
    ) {
        spreadProps eventProps

        if isDraggingOver() then
            Html.div () { "Drop files here!" }
        elif dragFiles().Length > 0 then
            Html.div () {
                sprintf "Dropped %d files" dragFiles().Length
            }
        else
            Html.div () { "Drag files here!" }
    }
```

## API Reference

### Main Function

| Function | Type Signature |
|----------|---------------|
| `createEventProps` | `string array -> EventStore * EventProps` |

### Convenience Functions

| Function | Type Signature | Events Tracked |
|----------|---------------|-----------------|
| `createMouseEventProps` | `unit -> EventStore * EventProps` | mousedown, mousemove, mouseup |
| `createTouchEventProps` | `unit -> EventStore * EventProps` | touchstart, touchmove, touchend, touchcancel |
| `createPointerEventProps` | `unit -> EventStore * EventProps` | pointerdown, pointermove, pointerup, pointercancel |
| `createKeyboardEventProps` | `unit -> EventStore * EventProps` | keydown, keyup, keypress |
| `createFocusEventProps` | `unit -> EventStore * EventProps` | focus, blur |
| `createDragEventProps` | `unit -> EventStore * EventProps` | drag, dragstart, dragend, dragover, dragenter, dragleave, drop |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `getEventTimestamp` | `obj option -> float option` |
| `isAfter` | `obj option -> obj option -> bool` |
| `getClientX` | `MouseEvent option -> float option` |
| `getClientY` | `MouseEvent option -> float option` |
| `getClientPosition` | `MouseEvent option -> (float * float) option` |
| `getKey` | `KeyboardEvent option -> string option` |
| `isKeyPressed` | `KeyboardEvent option -> KeyboardEvent option -> bool` |

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
