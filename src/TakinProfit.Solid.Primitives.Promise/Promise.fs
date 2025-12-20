/// Solid.js promise primitives - reactive helpers for handling promises
///
/// Bindings for @solid-primitives/promise
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/promise
namespace TakinProfit.Solid.Primitives.Promise

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// Until Promise Type - Promise with dispose method
// =============================================================================

/// Promise that can be disposed from outside
/// Used by until() and raceTimeout()
type Until<'T> =
    inherit JS.Promise<'T>
    /// Dispose the reactive computation and reject the promise
    abstract dispose: unit -> unit

// =============================================================================
// promiseTimeout
// =============================================================================

[<AutoOpen>]
module PromiseTimeout =

    /// Creates a promise that resolves after given time.
    ///
    /// @param ms - Timeout duration in milliseconds
    /// @returns Promise that resolves void after timeout
    ///
    /// Usage:
    ///   do! promiseTimeout 1500 // resolves after 1.5 seconds
    [<Import("promiseTimeout", "@solid-primitives/promise")>]
    let promiseTimeout (ms: int) : JS.Promise<unit> = jsNative

    /// Creates a promise that rejects after given time.
    ///
    /// @param ms - Timeout duration in milliseconds
    /// @param throwOnTimeout - Set to true to reject instead of resolve
    /// @param reason - Rejection reason (default: "Timeout")
    /// @returns Promise that rejects with reason after timeout
    ///
    /// Usage:
    ///   try
    ///       do! promiseTimeoutReject 1500 "my timeout reason"
    ///   with e ->
    ///       printfn "%s" (string e) // "my timeout reason"
    [<Import("promiseTimeout", "@solid-primitives/promise")>]
    let promiseTimeoutReject (ms: int) (throwOnTimeout: bool) (reason: string) : JS.Promise<unit> = jsNative

// =============================================================================
// raceTimeout
// =============================================================================

[<AutoOpen>]
module RaceTimeout =

    /// Combination of Promise.race() and promiseTimeout.
    /// Resolves with the first promise to complete, or undefined on timeout.
    ///
    /// @param promise - Promise to race against timeout
    /// @param ms - Timeout duration in milliseconds
    /// @returns Promise resulting in value or undefined on timeout
    ///
    /// Usage:
    ///   let! result = raceTimeout myPromise 3000
    ///   match result with
    ///   | Some value -> printfn "Got: %A" value
    ///   | None -> printfn "Timed out"
    [<Import("raceTimeout", "@solid-primitives/promise")>]
    let raceTimeout (promise: JS.Promise<'T>) (ms: int) : JS.Promise<'T option> = jsNative

    /// Combination of Promise.race() and promiseTimeout.
    /// Rejects on timeout with specified reason.
    ///
    /// @param promise - Promise to race against timeout
    /// @param ms - Timeout duration in milliseconds
    /// @param throwOnTimeout - Set to true to reject on timeout
    /// @param reason - Rejection reason
    /// @returns Promise resulting in value or rejection on timeout
    [<Import("raceTimeout", "@solid-primitives/promise")>]
    let raceTimeoutReject (promise: JS.Promise<'T>) (ms: int) (throwOnTimeout: bool) (reason: string) : JS.Promise<'T> = jsNative

    /// Race multiple promises against timeout.
    ///
    /// @param promises - Array of promises to race
    /// @param ms - Timeout duration in milliseconds
    /// @returns Promise resulting in first resolved value or undefined on timeout
    [<Import("raceTimeout", "@solid-primitives/promise")>]
    let raceTimeoutMany (promises: JS.Promise<'T> array) (ms: int) : JS.Promise<'T option> = jsNative

    /// Race multiple promises against timeout with rejection.
    [<Import("raceTimeout", "@solid-primitives/promise")>]
    let raceTimeoutManyReject (promises: JS.Promise<'T> array) (ms: int) (throwOnTimeout: bool) (reason: string) : JS.Promise<'T> = jsNative

// =============================================================================
// until
// =============================================================================

[<AutoOpen>]
module Until =

    /// Promised one-time watch for changes. Await a reactive condition.
    ///
    /// @param condition - A signal or reactive condition that resolves the promise if truthy
    /// @returns Promise that resolves with truthy value, or rejects when root is disposed
    ///
    /// Usage with condition:
    ///   let count, setCount = Solid.createSignal 0
    ///   do! until (fun () -> count() > 5)
    ///
    /// Usage with createResource:
    ///   let data = createResource(fetcher)
    ///   let! result = until (fun () -> data())
    [<Import("until", "@solid-primitives/promise")>]
    let until<'T> (condition: Accessor<'T>) : Until<'T> = jsNative

// =============================================================================
// changed
// =============================================================================

[<AutoOpen>]
module Changed =

    /// A resolver for until that resolves when the source changes.
    ///
    /// @param source - A reactive source to watch
    /// @param times - Number of times source has to change before resolving (default: 1)
    /// @returns Accessor that returns true when source has changed specified times
    ///
    /// Usage:
    ///   let count, setCount = Solid.createSignal 0
    ///   do! until (changed count 2) // resolves after count changes twice
    [<Import("changed", "@solid-primitives/promise")>]
    let changed (source: Accessor<'T>) (times: int) : Accessor<bool> = jsNative

    /// A resolver for until that resolves when the source changes once.
    [<Import("changed", "@solid-primitives/promise")>]
    let changedOnce (source: Accessor<'T>) : Accessor<bool> = jsNative

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module PromiseHelpers =

    /// Await a condition with timeout
    /// Combines until and raceTimeout for convenient usage
    let inline untilWithTimeout<'T> (condition: Accessor<'T>) (ms: int) : JS.Promise<'T option> =
        raceTimeout (until condition :> JS.Promise<'T>) ms

    /// Await a condition with timeout, rejecting on timeout
    let inline untilWithTimeoutReject<'T> (condition: Accessor<'T>) (ms: int) (reason: string) : JS.Promise<'T> =
        raceTimeoutReject (until condition :> JS.Promise<'T>) ms true reason

    /// Create a delay promise (alias for promiseTimeout)
    let inline delay (ms: int) : JS.Promise<unit> = promiseTimeout ms

    /// Wait for a signal to become truthy
    let inline waitFor<'T> (signal: Accessor<'T>) : Until<'T> = until signal
