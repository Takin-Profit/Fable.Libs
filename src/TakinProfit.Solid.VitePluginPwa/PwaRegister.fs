/// Fable bindings for vite-plugin-pwa/solid
///
/// PWA service worker registration for SolidJS applications
/// Uses virtual module: virtual:pwa-register/solid
/// See: https://vite-pwa-org.netlify.app/frameworks/solidjs.html
namespace TakinProfit.Solid.VitePluginPwa

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Solid

// =============================================================================
// ServiceWorkerRegistration (from Browser.Types.Worker)
// =============================================================================

// Note: ServiceWorkerRegistration is provided by Fable.Browser.Worker package

// =============================================================================
// RegisterSWOptions
// =============================================================================

/// Options for registering the service worker
type RegisterSWOptions =
    { /// Register immediately on load
      immediate: bool option
      /// Called when new content is available and refresh is needed
      onNeedRefresh: (unit -> unit) option
      /// Called when content is cached for offline use
      onOfflineReady: (unit -> unit) option
      /// Called when service worker is registered (deprecated, use onRegisteredSW)
      onRegistered: (ServiceWorkerRegistration option -> unit) option
      /// Called when service worker is registered (requires 0.12.8+)
      onRegisteredSW: (string -> ServiceWorkerRegistration option -> unit) option
      /// Called when service worker registration fails
      onRegisterError: (obj -> unit) option }

module RegisterSWOptions =
    /// Default empty options
    let empty: RegisterSWOptions =
        { immediate = None
          onNeedRefresh = None
          onOfflineReady = None
          onRegistered = None
          onRegisteredSW = None
          onRegisterError = None }

    /// Create options for immediate registration
    let immediate: RegisterSWOptions =
        { empty with immediate = Some true }

    /// Add onNeedRefresh callback
    let withOnNeedRefresh (callback: unit -> unit) (opts: RegisterSWOptions) : RegisterSWOptions =
        { opts with onNeedRefresh = Some callback }

    /// Add onOfflineReady callback
    let withOnOfflineReady (callback: unit -> unit) (opts: RegisterSWOptions) : RegisterSWOptions =
        { opts with onOfflineReady = Some callback }

    /// Add onRegisteredSW callback
    let withOnRegisteredSW (callback: string -> ServiceWorkerRegistration option -> unit) (opts: RegisterSWOptions) : RegisterSWOptions =
        { opts with onRegisteredSW = Some callback }

    /// Add onRegisterError callback
    let withOnRegisterError (callback: obj -> unit) (opts: RegisterSWOptions) : RegisterSWOptions =
        { opts with onRegisterError = Some callback }

    /// Convert to JavaScript object
    let toJsObj (opts: RegisterSWOptions) : obj =
        createObj [
            if opts.immediate.IsSome then "immediate" ==> opts.immediate.Value
            if opts.onNeedRefresh.IsSome then "onNeedRefresh" ==> opts.onNeedRefresh.Value
            if opts.onOfflineReady.IsSome then "onOfflineReady" ==> opts.onOfflineReady.Value
            if opts.onRegistered.IsSome then "onRegistered" ==> opts.onRegistered.Value
            if opts.onRegisteredSW.IsSome then
                "onRegisteredSW" ==> (fun scriptUrl reg -> opts.onRegisteredSW.Value scriptUrl reg)
            if opts.onRegisterError.IsSome then "onRegisterError" ==> opts.onRegisterError.Value
        ]

// =============================================================================
// UseRegisterSW Result
// =============================================================================

/// Result type from useRegisterSW hook
type UseRegisterSWResult =
    { /// Signal indicating if refresh is needed (new content available)
      needRefresh: Accessor<bool> * Setter<bool>
      /// Signal indicating if app is ready for offline use
      offlineReady: Accessor<bool> * Setter<bool>
      /// Function to update the service worker
      updateServiceWorker: bool -> JS.Promise<unit> }

// =============================================================================
// useRegisterSW Hook
// =============================================================================

[<AutoOpen>]
module PwaRegisterHook =

    /// Register service worker and get reactive state signals.
    /// Returns signals for offlineReady and needRefresh states.
    /// Note: Only works when vite-plugin-pwa is configured in Vite.
    let useRegisterSW () : UseRegisterSWResult =
        let result: obj = emitJsExpr () "require('virtual:pwa-register/solid').useRegisterSW()"
        { needRefresh = (result?needRefresh?(0), result?needRefresh?(1))
          offlineReady = (result?offlineReady?(0), result?offlineReady?(1))
          updateServiceWorker = fun reloadPage -> result?updateServiceWorker(reloadPage) }

    /// Register service worker with options.
    /// Returns signals for offlineReady and needRefresh states.
    /// Note: Only works when vite-plugin-pwa is configured in Vite.
    let useRegisterSWWith (options: RegisterSWOptions) : UseRegisterSWResult =
        let jsOpts = RegisterSWOptions.toJsObj options
        let result: obj = emitJsExpr jsOpts "require('virtual:pwa-register/solid').useRegisterSW($0)"
        { needRefresh = (result?needRefresh?(0), result?needRefresh?(1))
          offlineReady = (result?offlineReady?(0), result?offlineReady?(1))
          updateServiceWorker = fun reloadPage -> result?updateServiceWorker(reloadPage) }

// =============================================================================
// Convenience Functions
// =============================================================================

[<AutoOpen>]
module PwaHelpers =

    /// Setup periodic service worker updates.
    /// intervalMs: Update check interval in milliseconds (e.g., 60 * 60 * 1000 for hourly)
    let setupPeriodicUpdates (intervalMs: int) : UseRegisterSWResult =
        let options =
            { RegisterSWOptions.empty with
                onRegisteredSW = Some (fun _ registration ->
                    match registration with
                    | Some reg ->
                        JS.setInterval (fun () ->
                            reg.update() |> ignore
                        ) intervalMs |> ignore
                    | None -> ()
                ) }
        useRegisterSWWith options

    /// Common interval: check every hour
    let hourlyUpdateInterval = 60 * 60 * 1000

    /// Common interval: check every 15 minutes
    let quarterHourlyUpdateInterval = 15 * 60 * 1000

    /// Common interval: check every 5 minutes
    let fiveMinuteUpdateInterval = 5 * 60 * 1000
