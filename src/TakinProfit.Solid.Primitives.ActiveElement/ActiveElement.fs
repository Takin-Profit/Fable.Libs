/// Solid.js active element primitives (focus tracking)
///
/// Bindings for @solid-primitives/active-element
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/active-element
namespace TakinProfit.Solid.Primitives.ActiveElement

open Browser.Types
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// Non-Reactive Primitives
// =============================================================================

[<AutoOpen>]
module ActiveElement =

    /// Attaches event listeners to window, listening for the changes of `document.activeElement`.
    ///
    /// @param callback - Handler function called when active element changes
    /// @returns Function to clear event listeners (also happens on cleanup)
    ///
    /// Usage:
    ///   let activeElement, setActiveElement = Solid.createSignal None
    ///   let clear = makeActiveElementListener (fun el -> setActiveElement (Some el))
    ///   // remove listeners
    ///   clear()
    [<Import("makeActiveElementListener", "@solid-primitives/active-element")>]
    let makeActiveElementListener (callback: Element option -> unit) : unit -> unit = jsNative

    /// Attaches "blur" and "focus" event listeners to the element.
    ///
    /// @param target - The DOM element to attach listeners to
    /// @param callback - Handler called with true on focus, false on blur
    /// @param useCapture - If true, activates capturing (default: true)
    /// @returns Function to clear event listeners (also happens on cleanup)
    ///
    /// Usage:
    ///   let isFocused, setIsFocused = Solid.createSignal false
    ///   let clear = makeFocusListener myElement setIsFocused true
    ///   // remove listeners
    ///   clear()
    [<Import("makeFocusListener", "@solid-primitives/active-element")>]
    let makeFocusListener (target: Element) (callback: bool -> unit) (useCapture: bool) : unit -> unit = jsNative

    /// makeFocusListener with default useCapture (true)
    [<Import("makeFocusListener", "@solid-primitives/active-element")>]
    let makeFocusListenerDefault (target: Element) (callback: bool -> unit) : unit -> unit = jsNative

// =============================================================================
// Reactive Primitives
// =============================================================================

[<AutoOpen>]
module ReactiveActiveElement =

    /// Provides reactive signal of `document.activeElement`.
    /// Use this to check which element is currently focused.
    ///
    /// @returns Accessor to the currently focused Element, or null if none
    ///
    /// Usage:
    ///   let activeEl = createActiveElement()
    ///
    ///   Solid.createEffect(fun () ->
    ///       match activeEl() with
    ///       | Some el -> console.log("Focused:", el.tagName)
    ///       | None -> console.log("No element focused")
    ///   )
    [<Import("createActiveElement", "@solid-primitives/active-element")>]
    let createActiveElement () : Accessor<Element option> = jsNative

    /// Provides a signal representing an element's focus state.
    ///
    /// @param target - Element or accessor returning an Element to track
    /// @returns Boolean accessor - true if focused, false otherwise
    ///
    /// Usage with static element:
    ///   let isFocused = createFocusSignal myElement
    ///   isFocused() // T: boolean
    ///
    /// Usage with signal ref:
    ///   let ref, setRef = Solid.createSignal myElement
    ///   let isFocused = createFocusSignal (fun () -> ref())
    ///   // if element changes, isFocused will track the new element
    ///
    /// Usage with JSX ref (wrap in accessor):
    ///   let mutable ref = Unchecked.defaultof<Element>
    ///   let isFocused = createFocusSignal (fun () -> ref)
    ///   // In JSX: Html.div () { Attr.ref (fun el -> ref <- el) }
    [<Import("createFocusSignal", "@solid-primitives/active-element")>]
    let createFocusSignal (target: Element) : Accessor<bool> = jsNative

    /// createFocusSignal with accessor target for reactive element reference
    [<Import("createFocusSignal", "@solid-primitives/active-element")>]
    let createFocusSignalAccessor (target: Accessor<Element>) : Accessor<bool> = jsNative

// =============================================================================
// Directive
// =============================================================================

[<AutoOpen>]
module FocusDirective =

    /// A directive that notifies you when the element becomes active or inactive.
    ///
    /// Usage (conceptual - directives are typically used via JSX):
    ///   let active, setActive = Solid.createSignal false
    ///   Html.input () {
    ///       Attr.custom ("use:focus", setActive)
    ///   }
    ///
    /// The directive will call the callback with:
    /// - true when the element receives focus
    /// - false when the element loses focus
    [<Import("focus", "@solid-primitives/active-element")>]
    let focus: obj = jsNative

// =============================================================================
// Utility Functions
// =============================================================================

[<AutoOpen>]
module ActiveElementHelpers =

    /// Create a focus tracking state for an element.
    /// Combines makeFocusListener with signal creation.
    ///
    /// @param target - The DOM element to track focus for
    /// @returns Tuple of (isFocused accessor, clear function)
    let inline trackFocus (target: Element) : Accessor<bool> * (unit -> unit) =
        let isFocused, setIsFocused = Solid.createSignal false
        let clear = makeFocusListener target setIsFocused true
        (isFocused, clear)

    /// Create an active element tracker.
    /// Combines makeActiveElementListener with signal creation.
    ///
    /// @returns Tuple of (activeElement accessor, clear function)
    let inline trackActiveElement () : Accessor<Element option> * (unit -> unit) =
        let activeEl, setActiveEl = Solid.createSignal None
        let clear = makeActiveElementListener setActiveEl
        (activeEl, clear)
