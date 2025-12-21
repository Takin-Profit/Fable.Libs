/// Fable bindings for @solid-devtools/overlay
///
/// In-page devtools overlay component
/// See: https://github.com/thetarnav/solid-devtools/tree/main/packages/overlay
namespace TakinProfit.SolidDevtools.Overlay

open Fable.Core
open Fable.Core.JsInterop

// =============================================================================
// Overlay Options
// =============================================================================

/// Options for the devtools overlay
type OverlayOptions =
    { /// Start with overlay open
      defaultOpen: bool option
      /// Prevent overlay from being closed
      alwaysOpen: bool option
      /// Remove padding around overlay
      noPadding: bool option }

module OverlayOptions =
    /// Default options (all false)
    let empty: OverlayOptions =
        { defaultOpen = None
          alwaysOpen = None
          noPadding = None }

    /// Start with overlay open
    let defaultOpen: OverlayOptions =
        { defaultOpen = Some true
          alwaysOpen = None
          noPadding = None }

    /// Keep overlay always open (cannot be closed)
    let alwaysOpen: OverlayOptions =
        { defaultOpen = None
          alwaysOpen = Some true
          noPadding = None }

    /// Set defaultOpen option
    let withDefaultOpen (value: bool) (opts: OverlayOptions) : OverlayOptions =
        { opts with defaultOpen = Some value }

    /// Set alwaysOpen option
    let withAlwaysOpen (value: bool) (opts: OverlayOptions) : OverlayOptions =
        { opts with alwaysOpen = Some value }

    /// Set noPadding option
    let withNoPadding (value: bool) (opts: OverlayOptions) : OverlayOptions =
        { opts with noPadding = Some value }

    /// Convert to JavaScript object
    let toJsObj (opts: OverlayOptions) : obj =
        createObj [
            if opts.defaultOpen.IsSome then "defaultOpen" ==> opts.defaultOpen.Value
            if opts.alwaysOpen.IsSome then "alwaysOpen" ==> opts.alwaysOpen.Value
            if opts.noPadding.IsSome then "noPadding" ==> opts.noPadding.Value
        ]

// =============================================================================
// Overlay Functions
// =============================================================================

[<AutoOpen>]
module OverlayFunctions =

    [<Import("attachDevtoolsOverlay", "@solid-devtools/overlay")>]
    let private attachDevtoolsOverlayJs (options: obj) : (unit -> unit) = jsNative

    /// Attach the devtools overlay to the page.
    /// Returns a dispose function to remove the overlay.
    let attachDevtoolsOverlay () : (unit -> unit) =
        attachDevtoolsOverlayJs null

    /// Attach the devtools overlay with options.
    /// Returns a dispose function to remove the overlay.
    let attachDevtoolsOverlayWith (options: OverlayOptions) : (unit -> unit) =
        attachDevtoolsOverlayJs (OverlayOptions.toJsObj options)

    /// Attach and immediately show the overlay.
    let attachAndShowOverlay () : (unit -> unit) =
        attachDevtoolsOverlayWith OverlayOptions.defaultOpen

    /// Attach overlay that cannot be closed.
    let attachPermanentOverlay () : (unit -> unit) =
        attachDevtoolsOverlayWith OverlayOptions.alwaysOpen
