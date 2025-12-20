/// Solid.js connectivity primitives for reactive network status
///
/// Bindings for @solid-primitives/connectivity
/// A navigator.onLine signal that tells you when the browser thinks you're online.
/// Connectivity is determined by your browser, which is a best-effort process.
///
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/connectivity
namespace TakinProfit.Solid.Primitives.Connectivity

open Fable.Core
open TakinProfit.Solid

// =============================================================================
// Connectivity Primitives
// =============================================================================

[<AutoOpen>]
module Connectivity =

    /// Attaches event listeners and fires callback whenever window.onLine changes.
    ///
    /// Returns a function to clear event listeners (also happens on cleanup).
    ///
    /// Usage:
    ///   let clear = makeConnectivityListener (fun isOnline ->
    ///       printfn "Online: %b" isOnline
    ///   )
    ///   // Remove event listeners
    ///   clear()
    [<Import("makeConnectivityListener", "@solid-primitives/connectivity")>]
    let makeConnectivityListener (callback: bool -> unit) : (unit -> unit) = jsNative

    /// A signal representing the browser's interpretation of whether it is on- or offline.
    ///
    /// Usage:
    ///   let isOnline = createConnectivitySignal()
    ///
    ///   Solid.createEffect (fun () ->
    ///       if isOnline() then
    ///           printfn "Connected!"
    ///       else
    ///           printfn "Offline"
    ///   )
    [<Import("createConnectivitySignal", "@solid-primitives/connectivity")>]
    let createConnectivitySignal () : Accessor<bool> = jsNative

    /// A signal representing the browser's interpretation of whether it is on- or offline.
    ///
    /// This is a singleton root primitive that reuses event listeners and signals
    /// across dependents (except during hydration).
    ///
    /// Usage:
    ///   let isOnline = useConnectivitySignal()
    ///   isOnline() // bool
    [<Import("useConnectivitySignal", "@solid-primitives/connectivity")>]
    let useConnectivitySignal () : Accessor<bool> = jsNative
