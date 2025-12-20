/// Solid.js timer primitives (setTimeout, setInterval)
///
/// Bindings for @solid-primitives/timer
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/timer
namespace TakinProfit.Solid.Primitives.Timer

open Browser.Types
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// Type Definitions
// =============================================================================

/// Timeout source - can be a static number or a reactive accessor returning number or false.
/// When false, the timer is disabled/paused.
type TimeoutSource = U2<int, Accessor<U2<int, bool>>>

/// Timer function type - the built-in setTimeout or setInterval
[<Erase>]
type TimerFunction =
    | SetTimeout
    | SetInterval

// =============================================================================
// Timer Primitives
// =============================================================================

[<AutoOpen>]
module Timer =

    // =========================================================================
    // makeTimer
    // =========================================================================

    /// Creates a timer (setTimeout or setInterval) which automatically clears
    /// when the reactive scope is disposed.
    ///
    /// @param fn - Function to be called every delay milliseconds
    /// @param delay - Number representing the time between executions in ms
    /// @param timer - The timer function to use (setTimeout or setInterval)
    /// @returns Function to manually clear the timer
    ///
    /// Usage:
    ///   let disposeTimeout = makeTimer (fun () -> console.log("tick")) 1000 setTimeout
    ///   let disposeInterval = makeTimer (fun () -> console.log("tick")) 1000 setInterval
    ///   // clean up manually if needed
    ///   disposeTimeout()
    [<Import("makeTimer", "@solid-primitives/timer")>]
    let makeTimer (fn: unit -> unit) (delay: int) (timer: obj) : unit -> unit = jsNative

    /// makeTimer with setTimeout
    let inline makeTimeout (fn: unit -> unit) (delay: int) : unit -> unit =
        makeTimer fn delay Browser.Dom.window?setTimeout

    /// makeTimer with setInterval
    let inline makeInterval (fn: unit -> unit) (delay: int) : unit -> unit =
        makeTimer fn delay Browser.Dom.window?setInterval

    // =========================================================================
    // createTimer
    // =========================================================================

    /// Creates a timer (setTimeout or setInterval) with an optionally reactive delay.
    /// If the delay changes, the elapsed fraction of the previous delay will be
    /// counted as elapsed for the first new delay as well.
    ///
    /// @param fn - Function to be called every delay milliseconds
    /// @param delay - Static number or Accessor returning number (ms) or false to disable
    /// @param timer - The timer function to use (setTimeout or setInterval)
    ///
    /// Usage with static delay:
    ///   createTimer (fun () -> console.log("tick")) 1000 setTimeout
    ///   createTimer (fun () -> console.log("tick")) 1000 setInterval
    ///
    /// Usage with reactive delay:
    ///   let paused, setPaused = Solid.createSignal false
    ///   let delay, setDelay = Solid.createSignal 1000
    ///   createTimerReactive (fun () -> console.log("tick"))
    ///       (fun () -> if paused() then U2.Case2 false else U2.Case1 (delay())) setTimeout
    ///
    ///   setDelay 500       // change delay
    ///   setPaused true     // pause
    ///   setPaused false    // resume
    [<Import("createTimer", "@solid-primitives/timer")>]
    let createTimer (fn: unit -> unit) (delay: int) (timer: obj) : unit = jsNative

    /// createTimer with reactive delay
    [<Import("createTimer", "@solid-primitives/timer")>]
    let createTimerReactive (fn: unit -> unit) (delay: Accessor<U2<int, bool>>) (timer: obj) : unit = jsNative

    /// createTimer with setTimeout (static delay)
    let inline createTimeout (fn: unit -> unit) (delay: int) : unit =
        createTimer fn delay Browser.Dom.window?setTimeout

    /// createTimer with setInterval (static delay)
    let inline createInterval (fn: unit -> unit) (delay: int) : unit =
        createTimer fn delay Browser.Dom.window?setInterval

    /// createTimer with setTimeout (reactive delay)
    let inline createTimeoutReactive (fn: unit -> unit) (delay: Accessor<U2<int, bool>>) : unit =
        createTimerReactive fn delay Browser.Dom.window?setTimeout

    /// createTimer with setInterval (reactive delay)
    let inline createIntervalReactive (fn: unit -> unit) (delay: Accessor<U2<int, bool>>) : unit =
        createTimerReactive fn delay Browser.Dom.window?setInterval

    // =========================================================================
    // createTimeoutLoop
    // =========================================================================

    /// Like an interval, except the timeout only updates between executions.
    /// This means changing the delay won't affect the current timeout,
    /// only the next one after the callback executes.
    ///
    /// @param handler - Function to be called every timeout
    /// @param timeout - Static number or Accessor returning number/false
    ///
    /// Usage:
    ///   createTimeoutLoop (fun () -> console.log("tick")) 1000
    ///
    /// Usage with reactive delay:
    ///   let delay, setDelay = Solid.createSignal 1000
    ///   createTimeoutLoopReactive (fun () -> console.log("tick")) delay
    ///   setDelay 500  // only affects the next execution
    [<Import("createTimeoutLoop", "@solid-primitives/timer")>]
    let createTimeoutLoop (handler: unit -> unit) (timeout: int) : unit = jsNative

    /// createTimeoutLoop with reactive timeout
    [<Import("createTimeoutLoop", "@solid-primitives/timer")>]
    let createTimeoutLoopReactive (handler: unit -> unit) (timeout: Accessor<U2<int, bool>>) : unit = jsNative

    // =========================================================================
    // createPolled
    // =========================================================================

    /// Polls a function periodically, returning an accessor to its latest return value.
    /// The function is called immediately, then every timeout milliseconds.
    ///
    /// @param fn - Function to be executed, receives previous value
    /// @param timeout - Static number or Accessor returning number/false
    /// @returns Accessor containing the latest polled value
    ///
    /// Usage:
    ///   let date = createPolled (fun _ -> System.DateTime.Now) 1000
    ///   // in render:
    ///   Html.span () { $"The time is: {date()}" }
    ///
    /// Usage with reactive delay:
    ///   let delay, setDelay = Solid.createSignal 1000
    ///   let date = createPolledReactive (fun _ -> System.DateTime.Now) delay
    ///   setDelay 500
    [<Import("createPolled", "@solid-primitives/timer")>]
    let createPolled<'T> (fn: 'T option -> 'T) (timeout: int) : Accessor<'T> = jsNative

    /// createPolled with initial value
    [<Import("createPolled", "@solid-primitives/timer")>]
    let createPolledWithInit<'T> (fn: 'T -> 'T) (timeout: int) (initialValue: 'T) : Accessor<'T> = jsNative

    /// createPolled with reactive timeout
    [<Import("createPolled", "@solid-primitives/timer")>]
    let createPolledReactive<'T> (fn: 'T option -> 'T) (timeout: Accessor<U2<int, bool>>) : Accessor<'T> = jsNative

    /// createPolled with reactive timeout and initial value
    [<Import("createPolled", "@solid-primitives/timer")>]
    let createPolledReactiveWithInit<'T> (fn: 'T -> 'T) (timeout: Accessor<U2<int, bool>>) (initialValue: 'T) : Accessor<'T> = jsNative

    // =========================================================================
    // createIntervalCounter
    // =========================================================================

    /// Creates a counter which increments periodically.
    ///
    /// @param timeout - Static number or Accessor returning number/false
    /// @returns Accessor containing the current count (starts at 0)
    ///
    /// Usage:
    ///   let count = createIntervalCounter 1000
    ///   // in render:
    ///   Html.span () { $"Count: {count()}" }
    ///
    /// Usage with reactive delay:
    ///   let delay, setDelay = Solid.createSignal 1000
    ///   let count = createIntervalCounterReactive delay
    ///   setDelay 500
    [<Import("createIntervalCounter", "@solid-primitives/timer")>]
    let createIntervalCounter (timeout: int) : Accessor<int> = jsNative

    /// createIntervalCounter with reactive timeout
    [<Import("createIntervalCounter", "@solid-primitives/timer")>]
    let createIntervalCounterReactive (timeout: Accessor<U2<int, bool>>) : Accessor<int> = jsNative

// =============================================================================
// Helper Module
// =============================================================================

[<AutoOpen>]
module TimerHelpers =

    /// Create a delay accessor that returns false when paused
    let inline pausableDelay (paused: Accessor<bool>) (delay: Accessor<int>) : Accessor<U2<int, bool>> =
        fun () -> if paused() then U2.Case2 false else U2.Case1 (delay())

    /// Create a static delay wrapped in U2
    let inline staticDelay (ms: int) : U2<int, bool> =
        U2.Case1 ms

    /// Create a disabled delay (paused)
    let inline disabledDelay () : U2<int, bool> =
        U2.Case2 false
