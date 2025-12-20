/// Solid.js Fullscreen API primitives - reactively toggle fullscreen
///
/// Bindings for @solid-primitives/fullscreen
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/fullscreen
namespace TakinProfit.Solid.Primitives.Fullscreen

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Solid

// =============================================================================
// Fullscreen Options
// =============================================================================

/// Options for fullscreen mode (mirrors browser's FullscreenOptions)
type FullscreenOptions =
    { /// Navigation UI preference: "auto", "hide", or "show"
      navigationUI: string option }

module FullscreenOptions =
    /// Default options (no navigation UI preference)
    let empty: FullscreenOptions = { navigationUI = None }

    /// Hide navigation UI in fullscreen
    let hideNavigation: FullscreenOptions = { navigationUI = Some "hide" }

    /// Show navigation UI in fullscreen
    let showNavigation: FullscreenOptions = { navigationUI = Some "show" }

    /// Auto navigation UI
    let autoNavigation: FullscreenOptions = { navigationUI = Some "auto" }

    /// Convert to JS object
    let toJsObj (opts: FullscreenOptions) : obj =
        match opts.navigationUI with
        | Some ui -> createObj [ "navigationUI" ==> ui ]
        | None -> createObj []

// =============================================================================
// createFullscreen
// =============================================================================

[<AutoOpen>]
module FullscreenPrimitives =

    /// Import the createFullscreen function signature for element ref accessor
    [<Import("createFullscreen", "@solid-primitives/fullscreen")>]
    let private createFullscreenJs
        (ref: unit -> HTMLElement option)
        (active: unit -> U2<bool, obj> option)
        (options: obj option)
        : unit -> bool = jsNative

    /// Import the createFullscreen function for direct element
    [<Import("createFullscreen", "@solid-primitives/fullscreen")>]
    let private createFullscreenElementJs
        (ref: HTMLElement option)
        (active: unit -> U2<bool, obj> option)
        (options: obj option)
        : unit -> bool = jsNative

    /// Create a reactive fullscreen controller.
    /// Returns an accessor indicating whether fullscreen is currently active.
    ///
    /// @param ref - Accessor returning the HTML element to make fullscreen
    /// @param active - Accessor returning whether fullscreen should be active
    /// @returns Accessor<bool> - true when fullscreen is active
    ///
    /// Usage:
    ///   let fs, setFs = createSignal false
    ///   let ref, setRef = createSignal<HTMLDivElement option> None
    ///   let isActive = createFullscreen (fun () -> ref()) (fun () -> fs())
    let createFullscreen
        (ref: unit -> HTMLElement option)
        (active: unit -> bool)
        : unit -> bool =
        createFullscreenJs ref (fun () -> Some (U2.Case1 (active()))) None

    /// Create a reactive fullscreen controller with options.
    ///
    /// @param ref - Accessor returning the HTML element to make fullscreen
    /// @param active - Accessor returning whether fullscreen should be active
    /// @param options - Fullscreen options (navigation UI preference)
    let createFullscreenWithOptions
        (ref: unit -> HTMLElement option)
        (active: unit -> bool)
        (options: FullscreenOptions)
        : unit -> bool =
        createFullscreenJs ref (fun () -> Some (U2.Case1 (active()))) (Some (FullscreenOptions.toJsObj options))

    /// Create a reactive fullscreen controller for a direct element reference.
    /// Use when you have a direct element, not an accessor.
    ///
    /// @param element - The HTML element to make fullscreen
    /// @param active - Accessor returning whether fullscreen should be active
    let createFullscreenElement
        (element: HTMLElement option)
        (active: unit -> bool)
        : unit -> bool =
        createFullscreenElementJs element (fun () -> Some (U2.Case1 (active()))) None

    /// Create a reactive fullscreen controller for a direct element with options.
    let createFullscreenElementWithOptions
        (element: HTMLElement option)
        (active: unit -> bool)
        (options: FullscreenOptions)
        : unit -> bool =
        createFullscreenElementJs element (fun () -> Some (U2.Case1 (active()))) (Some (FullscreenOptions.toJsObj options))

// =============================================================================
// Directive Support
// =============================================================================

/// Directive name constant for use with ElementBuilder's use' operation.
///
/// Usage in computation expression:
///   Html.div () {
///       use' "createFullscreen" (fun () -> fs())
///       "Click to toggle fullscreen"
///   }
[<AutoOpen>]
module FullscreenDirective =

    /// The directive name for createFullscreen
    let fullscreenDirectiveName = "createFullscreen"

    /// Create the directive value for use with use' operation.
    /// The directive value should be the accessor for active state.
    let inline fullscreenDirectiveValue (active: unit -> bool) : obj =
        active :> obj

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module FullscreenHelpers =

    /// Check if fullscreen is supported in the current environment
    let isFullscreenSupported () : bool =
        emitJsExpr () "typeof document !== 'undefined' && 'fullscreenEnabled' in document && document.fullscreenEnabled"

    /// Check if currently in fullscreen mode
    let isInFullscreen () : bool =
        emitJsExpr () "typeof document !== 'undefined' && document.fullscreenElement !== null"

    /// Get the current fullscreen element (if any)
    let getFullscreenElement () : Element option =
        let element: obj = emitJsExpr () "typeof document !== 'undefined' ? document.fullscreenElement : null"
        if isNull element then None else Some (element :?> Element)

    /// Exit fullscreen mode programmatically
    let exitFullscreen () : JS.Promise<unit> =
        emitJsExpr () "typeof document !== 'undefined' && document.fullscreenElement ? document.exitFullscreen() : Promise.resolve()"

    /// Request fullscreen on a specific element
    let requestFullscreen (element: Element) : JS.Promise<unit> =
        emitJsExpr element "$0.requestFullscreen()"

    /// Request fullscreen on a specific element with options
    let requestFullscreenWithOptions (element: Element) (options: FullscreenOptions) : JS.Promise<unit> =
        emitJsExpr (element, FullscreenOptions.toJsObj options) "$0.requestFullscreen($1)"
