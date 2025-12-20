/// Solid.js scheduled primitives (debounce, throttle)
///
/// Bindings for @solid-primitives/scheduled
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/scheduled
namespace TakinProfit.Solid.Primitives.Scheduled

open Browser.Types
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// Type Definitions
// =============================================================================

/// A scheduled (debounced/throttled) function with a clear method.
/// Call it with args to schedule execution, call .clear() to cancel.
[<AllowNullLiteral>]
type Scheduled<'Args> =
    /// Invoke the scheduled function with arguments
    [<Emit("$0(...$1)")>]
    abstract Invoke: args: 'Args -> unit

    /// Clear/cancel any pending scheduled execution
    abstract clear: unit -> unit

/// A scheduled function that takes no arguments
[<AllowNullLiteral>]
type Scheduled =
    /// Invoke the scheduled function
    [<Emit("$0()")>]
    abstract Invoke: unit -> unit

    /// Clear/cancel any pending scheduled execution
    abstract clear: unit -> unit

/// Scheduled function for single argument
[<AllowNullLiteral>]
type Scheduled1<'T> =
    /// Invoke the scheduled function with one argument
    [<Emit("$0($1)")>]
    abstract Invoke: arg: 'T -> unit

    /// Clear/cancel any pending scheduled execution
    abstract clear: unit -> unit

/// Scheduled function for two arguments
[<AllowNullLiteral>]
type Scheduled2<'T1, 'T2> =
    /// Invoke the scheduled function with two arguments
    [<Emit("$0($1, $2)")>]
    abstract Invoke: arg1: 'T1 * arg2: 'T2 -> unit

    /// Clear/cancel any pending scheduled execution
    abstract clear: unit -> unit

/// Scheduled function for three arguments
[<AllowNullLiteral>]
type Scheduled3<'T1, 'T2, 'T3> =
    /// Invoke the scheduled function with three arguments
    [<Emit("$0($1, $2, $3)")>]
    abstract Invoke: arg1: 'T1 * arg2: 'T2 * arg3: 'T3 -> unit

    /// Clear/cancel any pending scheduled execution
    abstract clear: unit -> unit

/// Type alias for a schedule callback function.
/// Takes a callback and optional wait time, returns a Scheduled function.
type ScheduleCallback<'Args> = ('Args -> unit) -> int option -> Scheduled1<'Args>

/// Type alias for schedule callback with no wait parameter
type ScheduleCallbackNoWait<'Args> = ('Args -> unit) -> Scheduled1<'Args>

// =============================================================================
// Debounce and Throttle Primitives
// =============================================================================

[<AutoOpen>]
module Scheduled =

    // =========================================================================
    // debounce
    // =========================================================================

    /// Creates a callback that is debounced and cancellable.
    /// The debounced callback is called on **trailing** edge.
    /// The timeout will be automatically cleared on root dispose.
    ///
    /// @param callback - The callback to debounce
    /// @param wait - The duration to debounce in milliseconds
    /// @returns A scheduled function with .clear() method
    ///
    /// Usage:
    ///   let fn = debounce (fun msg -> console.log(msg)) 250
    ///   fn.Invoke("Hello!")
    ///   fn.clear() // clears a timeout in progress
    [<Import("debounce", "@solid-primitives/scheduled")>]
    let debounce (callback: 'T -> unit) (wait: int) : Scheduled1<'T> = jsNative

    /// Debounce with optional wait time
    [<Import("debounce", "@solid-primitives/scheduled")>]
    let debounceOpt (callback: 'T -> unit) (wait: int option) : Scheduled1<'T> = jsNative

    /// Debounce for callbacks with no arguments
    [<Import("debounce", "@solid-primitives/scheduled")>]
    let debounce0 (callback: unit -> unit) (wait: int) : Scheduled = jsNative

    /// Debounce for callbacks with two arguments
    [<Import("debounce", "@solid-primitives/scheduled")>]
    let debounce2<'T1, 'T2> (callback: 'T1 -> 'T2 -> unit) (wait: int) : Scheduled2<'T1, 'T2> = jsNative

    // =========================================================================
    // throttle
    // =========================================================================

    /// Creates a callback that is throttled and cancellable.
    /// The throttled callback is called on **trailing** edge.
    /// The timeout will be automatically cleared on root dispose.
    ///
    /// @param callback - The callback to throttle
    /// @param wait - The duration to throttle in milliseconds
    /// @returns A scheduled function with .clear() method
    ///
    /// Usage:
    ///   let trigger = throttle (fun msg -> console.log(msg)) 250
    ///   trigger.Invoke("Hello!")
    ///   trigger.clear() // clears a timeout in progress
    [<Import("throttle", "@solid-primitives/scheduled")>]
    let throttle (callback: 'T -> unit) (wait: int) : Scheduled1<'T> = jsNative

    /// Throttle with optional wait time
    [<Import("throttle", "@solid-primitives/scheduled")>]
    let throttleOpt (callback: 'T -> unit) (wait: int option) : Scheduled1<'T> = jsNative

    /// Throttle for callbacks with no arguments
    [<Import("throttle", "@solid-primitives/scheduled")>]
    let throttle0 (callback: unit -> unit) (wait: int) : Scheduled = jsNative

    /// Throttle for callbacks with two arguments
    [<Import("throttle", "@solid-primitives/scheduled")>]
    let throttle2<'T1, 'T2> (callback: 'T1 -> 'T2 -> unit) (wait: int) : Scheduled2<'T1, 'T2> = jsNative

    // =========================================================================
    // scheduleIdle
    // =========================================================================

    /// Creates a callback throttled using window.requestIdleCallback().
    /// The throttled callback is called on **trailing** edge.
    /// The timeout will be automatically cleared on root dispose.
    ///
    /// Note: requestIdleCallback is not available in Safari.
    /// If not available, scheduleIdle will fallback to throttle with default timeout.
    ///
    /// @param callback - The callback to schedule
    /// @param maxWait - Maximum wait time in milliseconds before callback is called
    /// @returns A scheduled function with .clear() method
    ///
    /// Usage:
    ///   let trigger = scheduleIdle (fun msg -> console.log(msg)) 250
    ///   trigger.Invoke("Hello!")
    ///   trigger.clear() // clears the scheduled callback
    [<Import("scheduleIdle", "@solid-primitives/scheduled")>]
    let scheduleIdle (callback: 'T -> unit) (maxWait: int) : Scheduled1<'T> = jsNative

    /// scheduleIdle with optional maxWait
    [<Import("scheduleIdle", "@solid-primitives/scheduled")>]
    let scheduleIdleOpt (callback: 'T -> unit) (maxWait: int option) : Scheduled1<'T> = jsNative

    /// scheduleIdle for callbacks with no arguments
    [<Import("scheduleIdle", "@solid-primitives/scheduled")>]
    let scheduleIdle0 (callback: unit -> unit) (maxWait: int) : Scheduled = jsNative

    // =========================================================================
    // leading
    // =========================================================================

    /// Creates a scheduled and cancellable callback that will be called on **leading** edge.
    /// The timeout will be automatically cleared on root dispose.
    ///
    /// @param schedule - The scheduling function (debounce or throttle)
    /// @param callback - The callback to schedule
    /// @param wait - The timeout duration in milliseconds
    /// @returns A scheduled function with .clear() method
    ///
    /// Usage with debounce:
    ///   let trigger = leading debounce (fun msg -> console.log(msg)) 250
    ///   trigger.Invoke("Hello!")
    ///   trigger.clear()
    ///
    /// Usage with throttle:
    ///   let trigger = leading throttle (fun msg -> console.log(msg)) 250
    ///   trigger.Invoke("Hello!")
    [<Import("leading", "@solid-primitives/scheduled")>]
    let leading<'T>
        (schedule: ('T -> unit) -> int -> Scheduled1<'T>)
        (callback: 'T -> unit)
        (wait: int)
        : Scheduled1<'T> = jsNative

    /// Leading for callbacks with no arguments
    [<Import("leading", "@solid-primitives/scheduled")>]
    let leading0
        (schedule: (unit -> unit) -> int -> Scheduled)
        (callback: unit -> unit)
        (wait: int)
        : Scheduled = jsNative

    /// Leading with optional wait time
    [<Import("leading", "@solid-primitives/scheduled")>]
    let leadingOpt<'T>
        (schedule: ('T -> unit) -> int option -> Scheduled1<'T>)
        (callback: 'T -> unit)
        (wait: int option)
        : Scheduled1<'T> = jsNative

    // =========================================================================
    // leadingAndTrailing
    // =========================================================================

    /// Creates a scheduled and cancellable callback that will be called on
    /// **leading** edge for the first call, and **trailing** edge thereafter.
    /// The timeout will be automatically cleared on root dispose.
    ///
    /// @param schedule - The scheduling function (debounce or throttle)
    /// @param callback - The callback to schedule
    /// @param wait - The timeout duration in milliseconds
    /// @returns A scheduled function with .clear() method
    ///
    /// Usage with debounce:
    ///   let trigger = leadingAndTrailing debounce (fun msg -> console.log(msg)) 250
    ///   trigger.Invoke("Hello!")
    ///   trigger.clear()
    ///
    /// Usage with throttle:
    ///   let trigger = leadingAndTrailing throttle (fun msg -> console.log(msg)) 250
    ///   trigger.Invoke("Hello!")
    [<Import("leadingAndTrailing", "@solid-primitives/scheduled")>]
    let leadingAndTrailing<'T>
        (schedule: ('T -> unit) -> int -> Scheduled1<'T>)
        (callback: 'T -> unit)
        (wait: int)
        : Scheduled1<'T> = jsNative

    /// leadingAndTrailing for callbacks with no arguments
    [<Import("leadingAndTrailing", "@solid-primitives/scheduled")>]
    let leadingAndTrailing0
        (schedule: (unit -> unit) -> int -> Scheduled)
        (callback: unit -> unit)
        (wait: int)
        : Scheduled = jsNative

    /// leadingAndTrailing with optional wait time
    [<Import("leadingAndTrailing", "@solid-primitives/scheduled")>]
    let leadingAndTrailingOpt<'T>
        (schedule: ('T -> unit) -> int option -> Scheduled1<'T>)
        (callback: 'T -> unit)
        (wait: int option)
        : Scheduled1<'T> = jsNative

    // =========================================================================
    // createScheduled
    // =========================================================================

    /// Creates a signal used for scheduling execution of solid computations by tracking.
    ///
    /// @param schedule - A function that takes a callback and returns a trigger function
    /// @returns An accessor that returns true if dirty (callback should be called)
    ///
    /// Usage:
    ///   // With debounce
    ///   let scheduled = createScheduled (fun fn -> debounce fn 1000)
    ///
    ///   let count, setCount = Solid.createSignal 0
    ///
    ///   Solid.createEffect (fun () ->
    ///       let value = count()
    ///       if scheduled() then
    ///           console.log("count", value)
    ///   )
    ///
    ///   // Or with createMemo for debounced value
    ///   let debouncedCount = Solid.createMemo (fun prev ->
    ///       let value = count()
    ///       if scheduled() then value else prev
    ///   )
    [<Import("createScheduled", "@solid-primitives/scheduled")>]
    let createScheduled (schedule: (unit -> unit) -> (unit -> unit)) : Accessor<bool> = jsNative

// =============================================================================
// Helper Module for Ergonomic API
// =============================================================================

[<AutoOpen>]
module ScheduledHelpers =

    /// Creates a debounced accessor from a signal.
    /// Returns a new accessor that only updates after the wait period.
    ///
    /// Usage:
    ///   let count, setCount = Solid.createSignal 0
    ///   let debouncedCount = debouncedValue count 500
    ///   // debouncedCount() will only update 500ms after last setCount call
    let inline debouncedValue (signal: Accessor<'T>) (wait: int) : Accessor<'T> =
        let scheduled = createScheduled (fun fn ->
            let d = debounce0 fn wait
            fun () -> d.Invoke()
        )
        Solid.createMemo (fun prev ->
            let value = signal()
            if scheduled() then value else prev
        )

    /// Creates a throttled accessor from a signal.
    /// Returns a new accessor that updates at most once per wait period.
    ///
    /// Usage:
    ///   let count, setCount = Solid.createSignal 0
    ///   let throttledCount = throttledValue count 500
    let inline throttledValue (signal: Accessor<'T>) (wait: int) : Accessor<'T> =
        let scheduled = createScheduled (fun fn ->
            let t = throttle0 fn wait
            fun () -> t.Invoke()
        )
        Solid.createMemo (fun prev ->
            let value = signal()
            if scheduled() then value else prev
        )
