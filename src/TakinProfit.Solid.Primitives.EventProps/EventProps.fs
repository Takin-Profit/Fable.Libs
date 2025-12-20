/// Solid.js event props primitives - create reactive event stores
///
/// Bindings for @solid-primitives/event-props
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/event-props
namespace TakinProfit.Solid.Primitives.EventProps

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types

// =============================================================================
// EventStore - reactive store containing latest events
// =============================================================================

/// Reactive store containing the latest event for each event type.
/// Access events by name (e.g., store.mousedown, store.mousemove).
/// Each event includes a 'ts' timestamp property.
[<AllowNullLiteral>]
type EventStore =
    /// Latest click event
    abstract click: MouseEvent option with get
    /// Latest double-click event
    abstract dblclick: MouseEvent option with get
    /// Latest mousedown event
    abstract mousedown: MouseEvent option with get
    /// Latest mouseup event
    abstract mouseup: MouseEvent option with get
    /// Latest mousemove event
    abstract mousemove: MouseEvent option with get
    /// Latest mouseenter event
    abstract mouseenter: MouseEvent option with get
    /// Latest mouseleave event
    abstract mouseleave: MouseEvent option with get
    /// Latest mouseover event
    abstract mouseover: MouseEvent option with get
    /// Latest mouseout event
    abstract mouseout: MouseEvent option with get
    /// Latest touchstart event
    abstract touchstart: TouchEvent option with get
    /// Latest touchend event
    abstract touchend: TouchEvent option with get
    /// Latest touchmove event
    abstract touchmove: TouchEvent option with get
    /// Latest touchcancel event
    abstract touchcancel: TouchEvent option with get
    /// Latest pointerdown event
    abstract pointerdown: PointerEvent option with get
    /// Latest pointerup event
    abstract pointerup: PointerEvent option with get
    /// Latest pointermove event
    abstract pointermove: PointerEvent option with get
    /// Latest pointerenter event
    abstract pointerenter: PointerEvent option with get
    /// Latest pointerleave event
    abstract pointerleave: PointerEvent option with get
    /// Latest pointercancel event
    abstract pointercancel: PointerEvent option with get
    /// Latest keydown event
    abstract keydown: KeyboardEvent option with get
    /// Latest keyup event
    abstract keyup: KeyboardEvent option with get
    /// Latest keypress event
    abstract keypress: KeyboardEvent option with get
    /// Latest focus event
    abstract focus: FocusEvent option with get
    /// Latest blur event
    abstract blur: FocusEvent option with get
    /// Latest input event
    abstract input: Event option with get
    /// Latest change event
    abstract change: Event option with get
    /// Latest submit event
    abstract submit: Event option with get
    /// Latest scroll event
    abstract scroll: Event option with get
    /// Latest wheel event
    abstract wheel: WheelEvent option with get
    /// Latest contextmenu event
    abstract contextmenu: MouseEvent option with get
    /// Latest drag event
    abstract drag: DragEvent option with get
    /// Latest dragstart event
    abstract dragstart: DragEvent option with get
    /// Latest dragend event
    abstract dragend: DragEvent option with get
    /// Latest dragover event
    abstract dragover: DragEvent option with get
    /// Latest dragenter event
    abstract dragenter: DragEvent option with get
    /// Latest dragleave event
    abstract dragleave: DragEvent option with get
    /// Latest drop event
    abstract drop: DragEvent option with get

// =============================================================================
// EventProps - props to spread onto elements
// =============================================================================

/// Props object to spread onto JSX elements.
/// Contains event handlers like onClick, onMouseMove, etc.
type EventProps = obj

// =============================================================================
// createEventProps
// =============================================================================

[<AutoOpen>]
module EventPropsPrimitives =

    [<Import("createEventProps", "@solid-primitives/event-props")>]
    let private createEventPropsJs (names: string array) : EventStore * EventProps = jsNative

    /// Create event props and a reactive event store.
    /// Returns a tuple of (eventStore, eventProps) where:
    /// - eventStore: Reactive store with the latest event for each type
    /// - eventProps: Props to spread onto a JSX element
    ///
    /// @param eventNames - Array of event names to track (e.g., "mousedown", "mousemove", "mouseup")
    /// @returns (EventStore, EventProps)
    ///
    /// Usage:
    ///   let events, eventProps = createEventProps [| "mousedown"; "mousemove"; "mouseup" |]
    ///
    ///   let isMouseDown = createMemo (fun () ->
    ///       let downTs = events.mousedown |> Option.map (fun e -> e?ts) |> Option.defaultValue 0.0
    ///       let upTs = events.mouseup |> Option.map (fun e -> e?ts) |> Option.defaultValue 1.0
    ///       downTs > upTs
    ///   )
    ///
    ///   Html.div () {
    ///       spreadProps eventProps
    ///       "Click and drag on me"
    ///   }
    let createEventProps (eventNames: string array) : EventStore * EventProps =
        createEventPropsJs eventNames

    /// Create event props for mouse events (mousedown, mousemove, mouseup)
    let createMouseEventProps () : EventStore * EventProps =
        createEventPropsJs [| "mousedown"; "mousemove"; "mouseup" |]

    /// Create event props for touch events (touchstart, touchmove, touchend, touchcancel)
    let createTouchEventProps () : EventStore * EventProps =
        createEventPropsJs [| "touchstart"; "touchmove"; "touchend"; "touchcancel" |]

    /// Create event props for pointer events (pointerdown, pointermove, pointerup, pointercancel)
    let createPointerEventProps () : EventStore * EventProps =
        createEventPropsJs [| "pointerdown"; "pointermove"; "pointerup"; "pointercancel" |]

    /// Create event props for keyboard events (keydown, keyup, keypress)
    let createKeyboardEventProps () : EventStore * EventProps =
        createEventPropsJs [| "keydown"; "keyup"; "keypress" |]

    /// Create event props for focus events (focus, blur)
    let createFocusEventProps () : EventStore * EventProps =
        createEventPropsJs [| "focus"; "blur" |]

    /// Create event props for drag events (drag, dragstart, dragend, dragover, dragenter, dragleave, drop)
    let createDragEventProps () : EventStore * EventProps =
        createEventPropsJs [| "drag"; "dragstart"; "dragend"; "dragover"; "dragenter"; "dragleave"; "drop" |]

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module EventPropsHelpers =

    /// Get the timestamp from an event (if available)
    let inline getEventTimestamp (event: obj option) : float option =
        event |> Option.map (fun e -> e?ts)

    /// Check if event1 happened after event2 based on timestamps
    let inline isAfter (event1: obj option) (event2: obj option) : bool =
        let ts1 = getEventTimestamp event1 |> Option.defaultValue 0.0
        let ts2 = getEventTimestamp event2 |> Option.defaultValue 0.0
        ts1 > ts2

    /// Get the clientX position from a mouse/pointer event
    let inline getClientX (event: MouseEvent option) : float option =
        event |> Option.map (fun e -> e.clientX)

    /// Get the clientY position from a mouse/pointer event
    let inline getClientY (event: MouseEvent option) : float option =
        event |> Option.map (fun e -> e.clientY)

    /// Get the client position as a tuple from a mouse/pointer event
    let inline getClientPosition (event: MouseEvent option) : (float * float) option =
        event |> Option.map (fun e -> (e.clientX, e.clientY))

    /// Get the key from a keyboard event
    let inline getKey (event: KeyboardEvent option) : string option =
        event |> Option.map (fun e -> e.key)

    /// Check if a specific key is pressed based on the latest keydown/keyup events
    let inline isKeyPressed (keydownEvent: KeyboardEvent option) (keyupEvent: KeyboardEvent option) : bool =
        isAfter (keydownEvent |> Option.map box) (keyupEvent |> Option.map box)
