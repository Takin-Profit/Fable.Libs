/// Solid.js event listener primitives
///
/// Bindings for @solid-primitives/event-listener
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/event-listener
namespace TakinProfit.Solid.Primitives.EventListener

open Browser.Types
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// Type Definitions
// =============================================================================

/// Event listener options - can be boolean (capture) or AddEventListenerOptions
type EventListenerOptions = U2<bool, AddEventListenerOptions>

/// Union type representing all valid event targets with event maps.
/// This corresponds to TypeScript's TargetWithEventMap.
[<Erase>]
type TargetWithEventMap =
    | Window of Window
    | Document of Document
    | HTMLElement of HTMLElement
    | Element of Element
    | EventTarget of EventTarget

/// Directive props for use:eventListener - [type, handler, options?]
type EventListenerDirectiveProps = string * (Event -> unit) * EventListenerOptions option

// =============================================================================
// Window Event Props (for WindowEventListener component)
// =============================================================================

/// Props for WindowEventListener component.
/// Use on[EventName] pattern, e.g., onClick, onMouseMove, etc.
type WindowEventProps = obj

/// Props for DocumentEventListener component.
type DocumentEventProps = obj

// =============================================================================
// Non-Reactive Primitives
// =============================================================================

[<AutoOpen>]
module EventListener =

    // =========================================================================
    // makeEventListener
    // =========================================================================

    /// Creates an event listener that will be automatically disposed on cleanup.
    /// Returns a clear function to remove the listener early.
    ///
    /// @param target - EventTarget (window, document, HTMLElement, etc.)
    /// @param eventType - Event type string (e.g., "click", "mousemove")
    /// @param handler - Event handler function
    /// @param options - Optional addEventListener options
    /// @returns Function to clear the event listener
    ///
    /// Usage:
    ///   let clear = makeEventListener window "click" (fun e -> console.log("Clicked!")) None
    ///   // remove listener (also happens on cleanup)
    ///   clear()
    ///
    ///   // With options:
    ///   let options = U2.Case2 {| passive = true; capture = false |}
    ///   makeEventListener document "scroll" handler (Some options)
    [<Import("makeEventListener", "@solid-primitives/event-listener")>]
    let makeEventListener<'Target when 'Target :> EventTarget>
        (target: 'Target)
        (eventType: string)
        (handler: Event -> unit)
        (options: EventListenerOptions option)
        : unit -> unit = jsNative

    /// makeEventListener with typed event handler.
    /// Use this when you need a specific event type like MouseEvent or KeyboardEvent.
    [<Import("makeEventListener", "@solid-primitives/event-listener")>]
    let makeEventListenerTyped<'Target, 'E when 'Target :> EventTarget and 'E :> Event>
        (target: 'Target)
        (eventType: string)
        (handler: 'E -> unit)
        (options: EventListenerOptions option)
        : unit -> unit = jsNative

    // Window-specific overloads for best type inference

    /// makeEventListener specialized for Window target
    [<Import("makeEventListener", "@solid-primitives/event-listener")>]
    let makeEventListenerWindow
        (target: Window)
        (eventType: string)
        (handler: Event -> unit)
        (options: EventListenerOptions option)
        : unit -> unit = jsNative

    /// makeEventListener specialized for Document target
    [<Import("makeEventListener", "@solid-primitives/event-listener")>]
    let makeEventListenerDocument
        (target: Document)
        (eventType: string)
        (handler: Event -> unit)
        (options: EventListenerOptions option)
        : unit -> unit = jsNative

    /// makeEventListener specialized for HTMLElement target
    [<Import("makeEventListener", "@solid-primitives/event-listener")>]
    let makeEventListenerElement
        (target: HTMLElement)
        (eventType: string)
        (handler: Event -> unit)
        (options: EventListenerOptions option)
        : unit -> unit = jsNative

    /// Creates a stack of event listeners that will be automatically disposed on cleanup.
    /// Returns a tuple of (listen, clear) functions.
    ///
    /// @param target - EventTarget
    /// @param options - Optional default addEventListener options
    /// @returns Tuple of (listen, clear) where:
    ///   - listen: function(eventType, handler, options) that adds a listener and returns its clear function
    ///   - clear: removes all listeners
    ///
    /// Usage:
    ///   let listen, clear = makeEventListenerStack document None
    ///   listen("mousemove", handleMouse, None) |> ignore
    ///   listen("click", handleClick, None) |> ignore
    ///   // remove all listeners
    ///   clear()
    [<Import("makeEventListenerStack", "@solid-primitives/event-listener")>]
    let makeEventListenerStack<'Target when 'Target :> EventTarget>
        (target: 'Target)
        (options: EventListenerOptions option)
        : (string * (Event -> unit) * EventListenerOptions option -> (unit -> unit)) * (unit -> unit) = jsNative

    // =========================================================================
    // createEventListener - Reactive
    // =========================================================================

    /// Reactive version of makeEventListener.
    /// Target and event type can be reactive signals.
    ///
    /// @param target - EventTarget or Accessor<EventTarget> (reactive)
    /// @param eventType - Event type string or Accessor<string> (reactive)
    /// @param handler - Event handler function
    /// @param options - Optional addEventListener options
    ///
    /// Usage:
    ///   // Static target:
    ///   createEventListener window "click" (fun e -> console.log("Clicked!")) None
    ///
    ///   // Reactive target (pass as function for refs):
    ///   let ref = ref Unchecked.defaultof<HTMLElement>
    ///   createEventListener (fun () -> ref.Value) "click" handler None
    ///
    ///   // Reactive type:
    ///   let eventType, setEventType = Solid.createSignal "click"
    ///   createEventListener window eventType handler None
    [<Import("createEventListener", "@solid-primitives/event-listener")>]
    let createEventListener<'Target, 'EventType>
        (target: 'Target)
        (eventType: 'EventType)
        (handler: Event -> unit)
        (options: EventListenerOptions option)
        : unit = jsNative

    /// createEventListener with typed event handler.
    [<Import("createEventListener", "@solid-primitives/event-listener")>]
    let createEventListenerTyped<'Target, 'EventType, 'E when 'E :> Event>
        (target: 'Target)
        (eventType: 'EventType)
        (handler: 'E -> unit)
        (options: EventListenerOptions option)
        : unit = jsNative

    /// createEventListener listening to multiple event types at once.
    ///
    /// Usage:
    ///   createEventListenerMulti element [| "mousemove"; "mouseenter"; "mouseleave" |] handler None
    [<Import("createEventListener", "@solid-primitives/event-listener")>]
    let createEventListenerMulti<'Target>
        (target: 'Target)
        (eventTypes: string[])
        (handler: Event -> unit)
        (options: EventListenerOptions option)
        : unit = jsNative

    // =========================================================================
    // createEventSignal - Reactive
    // =========================================================================

    /// Like createEventListener, but captured events are stored in a returned signal.
    ///
    /// @param target - EventTarget or Accessor thereof
    /// @param eventType - Event type string or Accessor thereof
    /// @param options - Optional addEventListener options
    /// @returns Accessor for the last captured event (None until first event fires)
    ///
    /// Usage:
    ///   let lastEvent = createEventSignal window "mousemove" None
    ///   Solid.createEffect (fun () ->
    ///       match lastEvent() with
    ///       | Some e ->
    ///           let me = e :?> MouseEvent
    ///           console.log(me.clientX, me.clientY)
    ///       | None -> ()
    ///   )
    [<Import("createEventSignal", "@solid-primitives/event-listener")>]
    let createEventSignal<'Target, 'EventType>
        (target: 'Target)
        (eventType: 'EventType)
        (options: EventListenerOptions option)
        : Accessor<Event option> = jsNative

    /// createEventSignal with typed event.
    [<Import("createEventSignal", "@solid-primitives/event-listener")>]
    let createEventSignalTyped<'Target, 'EventType, 'E when 'E :> Event>
        (target: 'Target)
        (eventType: 'EventType)
        (options: EventListenerOptions option)
        : Accessor<'E option> = jsNative

    // =========================================================================
    // createEventListenerMap - Reactive
    // =========================================================================

    /// Listens to a map of events with individual callbacks.
    ///
    /// @param target - EventTarget or Accessor thereof (reactive)
    /// @param handlersMap - Object with event names as keys and handlers as values
    /// @param options - Optional addEventListener options
    ///
    /// Usage:
    ///   createEventListenerMap element {|
    ///       mousemove = fun (e: Event) -> handleMouse e
    ///       click = fun (e: Event) -> handleClick e
    ///       touchend = fun (e: Event) -> handleTouch e
    ///   |} None
    ///
    ///   // With reactive target:
    ///   let target, setTarget = Solid.createSignal document
    ///   createEventListenerMap target {|
    ///       mousemove = fun e -> console.log(e)
    ///   |} None
    [<Import("createEventListenerMap", "@solid-primitives/event-listener")>]
    let createEventListenerMap<'Target, 'HandlersMap>
        (target: 'Target)
        (handlersMap: 'HandlersMap)
        (options: EventListenerOptions option)
        : unit = jsNative

    // =========================================================================
    // Component Event Listeners
    // =========================================================================

    /// Listen to window DOM events using a component.
    /// Can be used with Solid's control-flow components like Show or Switch.
    /// Props use on[EventName] pattern, e.g., onClick, onMouseMove, onKeyDown.
    ///
    /// Usage:
    ///   WindowEventListener {|
    ///       onMouseMove = fun (e: MouseEvent) -> console.log(e.clientX, e.clientY)
    ///       onClick = fun (e: MouseEvent) -> console.log("Clicked!")
    ///   |}
    [<Import("WindowEventListener", "@solid-primitives/event-listener")>]
    let WindowEventListener (props: WindowEventProps) : JSX.Element = jsNative

    /// Listen to document DOM events using a component.
    ///
    /// Usage:
    ///   DocumentEventListener {|
    ///       onClick = fun (e: MouseEvent) -> console.log("Document clicked!")
    ///       onKeyDown = fun (e: KeyboardEvent) -> console.log(e.key)
    ///   |}
    [<Import("DocumentEventListener", "@solid-primitives/event-listener")>]
    let DocumentEventListener (props: DocumentEventProps) : JSX.Element = jsNative

    // =========================================================================
    // Callback Wrappers
    // =========================================================================

    /// Wraps event handler with e.preventDefault() call.
    /// The event's default action will be prevented before your handler runs.
    ///
    /// Usage:
    ///   makeEventListener window "click" (preventDefault handleClick) None
    ///   // or in JSX:
    ///   div { onClick = preventDefault (fun e -> console.log("Clicked!")) }
    ///
    ///   // Useful for forms:
    ///   form { onSubmit = preventDefault handleSubmit }
    [<Import("preventDefault", "@solid-primitives/event-listener")>]
    let preventDefault<'E when 'E :> Event> (callback: 'E -> unit) : 'E -> unit = jsNative

    /// Wraps event handler with e.stopPropagation() call.
    /// The event will not bubble up to parent elements.
    ///
    /// Usage:
    ///   makeEventListener element "click" (stopPropagation handleClick) None
    ///   // or in JSX:
    ///   div { onClick = stopPropagation (fun e -> console.log("Clicked!")) }
    [<Import("stopPropagation", "@solid-primitives/event-listener")>]
    let stopPropagation<'E when 'E :> Event> (callback: 'E -> unit) : 'E -> unit = jsNative

    /// Wraps event handler with e.stopImmediatePropagation() call.
    /// The event will not call any other listeners of the same event on this element
    /// and will not bubble up to parent elements.
    ///
    /// Usage:
    ///   makeEventListener element "click" (stopImmediatePropagation handleClick) None
    [<Import("stopImmediatePropagation", "@solid-primitives/event-listener")>]
    let stopImmediatePropagation<'E when 'E :> Event> (callback: 'E -> unit) : 'E -> unit = jsNative

    // =========================================================================
    // Directive
    // =========================================================================

    /// Directive for use:eventListener in JSX.
    /// Props are reactive so handlers can be changed on the fly.
    ///
    /// Usage in JSX:
    ///   button {
    ///       ``use:eventListener`` = ("click", (fun e -> console.log("Click")), None)
    ///   }
    [<Import("eventListener", "@solid-primitives/event-listener")>]
    let eventListener: obj = jsNative

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module EventListenerHelpers =

    /// Create EventListenerOptions as a boolean (capture flag)
    let inline captureOption (capture: bool) : EventListenerOptions =
        U2.Case1 capture

    /// Create EventListenerOptions with passive flag
    let inline passiveOption (passive: bool) : EventListenerOptions =
        U2.Case2 (createObj [ "passive" ==> passive ] :?> AddEventListenerOptions)

    /// Create EventListenerOptions with multiple options
    let inline eventOptions (passive: bool option) (capture: bool option) (once: bool option) : EventListenerOptions =
        let opts = createObj [
            if passive.IsSome then "passive" ==> passive.Value
            if capture.IsSome then "capture" ==> capture.Value
            if once.IsSome then "once" ==> once.Value
        ]
        U2.Case2 (opts :?> AddEventListenerOptions)
