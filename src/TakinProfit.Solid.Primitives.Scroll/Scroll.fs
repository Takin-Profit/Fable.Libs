/// Solid.js scroll position primitives
///
/// Bindings for @solid-primitives/scroll
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/scroll
namespace TakinProfit.Solid.Primitives.Scroll

open Browser.Types
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// Type Definitions
// =============================================================================

/// Scroll position with x and y coordinates
[<AllowNullLiteral>]
type Position =
    /// Horizontal scroll position
    abstract x: float with get
    /// Vertical scroll position
    abstract y: float with get

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module ScrollHelpers =

    /// Get the scroll parent of an element (the first scrollable ancestor).
    ///
    /// @param node - The element to find the scroll parent for
    /// @returns The scrollable parent element, or document.scrollingElement
    [<Import("getScrollParent", "@solid-primitives/scroll")>]
    let getScrollParent (node: Element option) : Element = jsNative

    /// Check if an element is scrollable.
    ///
    /// @param node - The element to check
    /// @returns True if the element has overflow: auto or scroll
    [<Import("isScrollable", "@solid-primitives/scroll")>]
    let isScrollable (node: Element) : bool = jsNative

    /// Get an { x: number, y: number } object of element/window scroll position.
    ///
    /// @param target - Element or Window to get scroll position from
    /// @returns Position object with x and y coordinates
    [<Import("getScrollPosition", "@solid-primitives/scroll")>]
    let getScrollPosition (target: obj) : Position = jsNative

    /// Get scroll position of an Element
    let inline getElementScrollPosition (el: Element) : Position =
        getScrollPosition el

    /// Get scroll position of the Window
    let inline getWindowScrollPosition () : Position =
        getScrollPosition Browser.Dom.window

// =============================================================================
// createScrollPosition
// =============================================================================

[<AutoOpen>]
module ScrollPosition =

    /// Reactive primitive providing a store-like object with current scroll position.
    /// Target defaults to window if not specified.
    ///
    /// @param target - Element/Window to listen to scroll events (optional, defaults to window)
    /// @returns A reactive store-like object { x: number, y: number }
    ///
    /// Usage (window scroll):
    ///   let windowScroll = createScrollPosition()
    ///   Solid.createEffect(fun () ->
    ///       console.log(windowScroll.x, windowScroll.y)
    ///   )
    ///
    /// Usage with element:
    ///   let scroll = createScrollPositionFor myElement
    ///   Solid.createEffect(fun () ->
    ///       console.log(scroll.y)
    ///   )
    [<Import("createScrollPosition", "@solid-primitives/scroll")>]
    let createScrollPosition () : Position = jsNative

    /// createScrollPosition with a specific element target
    [<Import("createScrollPosition", "@solid-primitives/scroll")>]
    let createScrollPositionFor (target: Element) : Position = jsNative

    /// createScrollPosition with a Window target
    [<Import("createScrollPosition", "@solid-primitives/scroll")>]
    let createScrollPositionForWindow (target: Window) : Position = jsNative

    /// createScrollPosition with an accessor target (reactive element reference)
    /// Useful for refs that may change or be populated later.
    ///
    /// @param target - Accessor returning Element, Window, or undefined
    /// @returns A reactive store-like object { x: number, y: number }
    ///
    /// Usage with signal:
    ///   let target, setTarget = Solid.createSignal<Element option> None
    ///   let scroll = createScrollPositionAccessor (fun () -> target() |> Option.toObj)
    ///   // scroll values will be 0 if target is undefined
    ///   setTarget (Some myElement)  // start tracking
    ///   setTarget None              // disable tracking
    [<Import("createScrollPosition", "@solid-primitives/scroll")>]
    let createScrollPositionAccessor (target: Accessor<obj>) : Position = jsNative

    /// createScrollPosition with an accessor returning an optional Element
    let inline createScrollPositionForRef (target: Accessor<Element option>) : Position =
        createScrollPositionAccessor (fun () ->
            match target() with
            | Some el -> box el
            | None -> null
        )

// =============================================================================
// useWindowScrollPosition
// =============================================================================

[<AutoOpen>]
module WindowScroll =

    /// Returns a reactive object with current window scroll position.
    ///
    /// This is a singleton root primitive - the object instance, signals and
    /// event-listeners are shared between dependents, making it optimized
    /// for use in multiple places at once.
    ///
    /// @returns A reactive store-like object { x: number, y: number }
    ///
    /// Usage:
    ///   let scroll = useWindowScrollPosition()
    ///   Solid.createEffect(fun () ->
    ///       console.log(scroll.x, scroll.y)
    ///   )
    [<Import("useWindowScrollPosition", "@solid-primitives/scroll")>]
    let useWindowScrollPosition () : Position = jsNative

// =============================================================================
// Utility Functions
// =============================================================================

[<AutoOpen>]
module ScrollUtilities =

    /// Get the x (horizontal) scroll position as an accessor
    let inline scrollX (pos: Position) : Accessor<float> =
        fun () -> pos.x

    /// Get the y (vertical) scroll position as an accessor
    let inline scrollY (pos: Position) : Accessor<float> =
        fun () -> pos.y

    /// Create a scroll position tracker for a ref that will be populated later
    /// (e.g., from JSX ref callback)
    let inline createScrollPositionLazy (getRef: unit -> Element option) : Position =
        createScrollPositionAccessor (fun () ->
            match getRef() with
            | Some el -> box el
            | None -> null
        )

    /// Check if the user has scrolled past a certain threshold
    let inline hasScrolledPast (threshold: float) (pos: Position) : bool =
        pos.y > threshold

    /// Check if the user is at the top of the scroll container
    let inline isAtTop (pos: Position) : bool =
        pos.y <= 0.0

    /// Check if the user is scrolled horizontally
    let inline hasHorizontalScroll (pos: Position) : bool =
        pos.x > 0.0
