/// Solid.js memo primitives - extended createMemo functionality
///
/// Bindings for @solid-primitives/memo
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/memo
namespace TakinProfit.Solid.Primitives.Memo

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// Options Types
// =============================================================================

/// Options for memo primitives
type MemoOptions<'T> =
    { /// Name for debugging purposes
      name: string option
      /// Custom equality function
      equals: ('T -> 'T -> bool) option }

module MemoOptions =
    /// Default options (no name, default equality)
    let empty<'T> () : MemoOptions<'T> = { name = None; equals = None }

    /// Options with custom name
    let withName<'T> (name: string) : MemoOptions<'T> = { name = Some name; equals = None }

    /// Options with custom equality
    let withEquals<'T> (equals: 'T -> 'T -> bool) : MemoOptions<'T> = { name = None; equals = Some equals }

/// Options for effect-like primitives
type EffectOptions =
    { /// Name for debugging purposes
      name: string option }

module EffectOptions =
    /// Default options
    let empty : EffectOptions = { name = None }

    /// Options with custom name
    let withName (name: string) : EffectOptions = { name = Some name }

/// Options for memo cache
type CacheOptions<'T> =
    { /// Maximum cache size
      size: int option
      /// Name for debugging
      name: string option
      /// Custom equality function
      equals: ('T -> 'T -> bool) option }

module CacheOptions =
    /// Default options (unlimited cache)
    let empty<'T> () : CacheOptions<'T> = { size = None; name = None; equals = None }

    /// Options with maximum cache size
    let withSize<'T> (size: int) : CacheOptions<'T> = { size = Some size; name = None; equals = None }

// =============================================================================
// createLatest
// =============================================================================

[<AutoOpen>]
module CreateLatest =

    /// A combined memo of multiple sources, last updated source will be the value of the returned signal.
    ///
    /// @param sources - Array of reactive calculations/signals/memos
    /// @param options - Optional memo options
    /// @returns Signal with value of the last updated source
    ///
    /// Usage:
    ///   let count, setCount = Solid.createSignal 1
    ///   let text, setText = Solid.createSignal "hello"
    ///   let lastUpdated = createLatest [| count; text :> obj |]
    ///   lastUpdated() // => "hello"
    ///   setCount 4
    ///   lastUpdated() // => 4
    [<Import("createLatest", "@solid-primitives/memo")>]
    let createLatest (sources: Accessor<'T> array) : Accessor<'T> = jsNative

    /// createLatest with options
    [<Import("createLatest", "@solid-primitives/memo")>]
    let createLatestWithOptions (sources: Accessor<'T> array) (options: MemoOptions<'T>) : Accessor<'T> = jsNative

// =============================================================================
// createLatestMany
// =============================================================================

[<AutoOpen>]
module CreateLatestMany =

    /// A combined memo of multiple sources, returns the values of sources updated in the last tick.
    ///
    /// @param sources - Array of reactive calculations/signals/memos
    /// @param options - Optional effect options
    /// @returns Signal with array of values from last updated sources
    ///
    /// Usage:
    ///   let count, setCount = Solid.createSignal 1
    ///   let text, setText = Solid.createSignal "hello"
    ///   let lastUpdated = createLatestMany [| count :> obj; text :> obj |]
    ///   lastUpdated() // => [| 1; "hello" |]
    ///   setCount 4
    ///   lastUpdated() // => [| 4 |]
    [<Import("createLatestMany", "@solid-primitives/memo")>]
    let createLatestMany (sources: Accessor<'T> array) : Accessor<'T array> = jsNative

    /// createLatestMany with options
    [<Import("createLatestMany", "@solid-primitives/memo")>]
    let createLatestManyWithOptions (sources: Accessor<'T> array) (options: EffectOptions) : Accessor<'T array> = jsNative

// =============================================================================
// createWritableMemo
// =============================================================================

[<AutoOpen>]
module CreateWritableMemo =

    /// Solid's createMemo which value can be overwritten by a setter.
    /// Signal value will be the last one, set by a setter or a memo calculation.
    ///
    /// @param fn - Callback that calculates the value
    /// @returns Tuple of (signal accessor, setter function)
    ///
    /// Usage:
    ///   let count, setCount = Solid.createSignal 1
    ///   let result, setResult = createWritableMemo (fun () -> count() * 2)
    ///   result() // => 2
    ///   setResult 5 // overwrites calculation result
    ///   result() // => 5
    [<Import("createWritableMemo", "@solid-primitives/memo")>]
    let createWritableMemo (fn: unit -> 'T) : Accessor<'T> * ('T -> unit) = jsNative

    /// createWritableMemo with initial value
    [<Import("createWritableMemo", "@solid-primitives/memo")>]
    let createWritableMemoWithValue (fn: 'T -> 'T) (value: 'T) : Accessor<'T> * ('T -> unit) = jsNative

    /// createWritableMemo with initial value and options
    [<Import("createWritableMemo", "@solid-primitives/memo")>]
    let createWritableMemoWithOptions (fn: 'T -> 'T) (value: 'T) (options: MemoOptions<'T>) : Accessor<'T> * ('T -> unit) = jsNative

// =============================================================================
// createLazyMemo
// =============================================================================

[<AutoOpen>]
module CreateLazyMemo =

    /// Lazily evaluated createMemo. Will run the calculation only if is being listened to.
    /// Useful for memos that aren't always listened to, reducing performance cost.
    ///
    /// @param calc - Pure reactive calculation returning some value
    /// @returns Signal of the value returned by the calculation
    ///
    /// Note: Unlike regular memo, this doesn't support custom equals function.
    ///
    /// Usage:
    ///   let double = createLazyMemo (fun () -> count() * 2)
    ///   double() // => calculated value
    [<Import("createLazyMemo", "@solid-primitives/memo")>]
    let createLazyMemo (calc: unit -> 'T) : Accessor<'T> = jsNative

    /// createLazyMemo with previous value access
    [<Import("createLazyMemo", "@solid-primitives/memo")>]
    let createLazyMemoWithPrev (calc: 'T -> 'T) (value: 'T) : Accessor<'T> = jsNative

    /// createLazyMemo with previous value and options
    [<Import("createLazyMemo", "@solid-primitives/memo")>]
    let createLazyMemoWithOptions (calc: 'T -> 'T) (value: 'T) (options: EffectOptions) : Accessor<'T> = jsNative

// =============================================================================
// createPureReaction
// =============================================================================

[<AutoOpen>]
module CreatePureReaction =

    /// Solid's createReaction that is based on pure computation (runs before render, and is non-batching).
    ///
    /// @param onInvalidate - Callback that runs when tracked sources trigger update
    /// @param options - Optional effect options
    /// @returns track() function to track sources
    ///
    /// Usage:
    ///   let count, setCount = Solid.createSignal 0
    ///   let track = createPureReaction (fun () -> printfn "Triggered!")
    ///   track (fun () -> count() |> ignore)
    ///   setCount 1 // triggers callback
    ///   // Note: sources need to be re-tracked every time
    ///   setCount 2 // doesn't trigger callback (not tracked)
    [<Import("createPureReaction", "@solid-primitives/memo")>]
    let createPureReaction (onInvalidate: unit -> unit) : ((unit -> unit) -> unit) = jsNative

    /// createPureReaction with options
    [<Import("createPureReaction", "@solid-primitives/memo")>]
    let createPureReactionWithOptions (onInvalidate: unit -> unit) (options: EffectOptions) : ((unit -> unit) -> unit) = jsNative

// =============================================================================
// createMemoCache
// =============================================================================

[<AutoOpen>]
module CreateMemoCache =

    /// Custom, lazily-evaluated, cached memo. Caching is based on a key.
    ///
    /// @param key - Reactive source that serves as cache key
    /// @param calc - Calculation function returning value to cache (tracking)
    /// @param options - Optional cache options (size limit, memo options)
    /// @returns Signal access function
    ///
    /// Usage with reactive key:
    ///   let count, setCount = Solid.createSignal 1
    ///   let double = createMemoCache count (fun n _ -> n * 2)
    ///   double() // => 2 (cached for key=1)
    [<Import("createMemoCache", "@solid-primitives/memo")>]
    let createMemoCache (key: Accessor<'Key>) (calc: 'Key -> 'Value option -> 'Value) : Accessor<'Value> = jsNative

    /// createMemoCache with options
    [<Import("createMemoCache", "@solid-primitives/memo")>]
    let createMemoCacheWithOptions (key: Accessor<'Key>) (calc: 'Key -> 'Value option -> 'Value) (options: CacheOptions<'Value>) : Accessor<'Value> = jsNative

    /// createMemoCache without upfront key (access with key)
    ///
    /// Usage:
    ///   let double = createMemoCacheKeyless (fun n _ -> n * 2)
    ///   double 5 // => 10 (cached for key=5)
    [<Import("createMemoCache", "@solid-primitives/memo")>]
    let createMemoCacheKeyless (calc: 'Key -> 'Value option -> 'Value) : ('Key -> 'Value) = jsNative

    /// createMemoCacheKeyless with options
    [<Import("createMemoCache", "@solid-primitives/memo")>]
    let createMemoCacheKeylessWithOptions (calc: 'Key -> 'Value option -> 'Value) (options: CacheOptions<'Value>) : ('Key -> 'Value) = jsNative

// =============================================================================
// createReducer
// =============================================================================

[<AutoOpen>]
module CreateReducer =

    /// Primitive for updating signal in a predictable way. SolidJS equivalent of React's useReducer.
    ///
    /// @param dispatcher - Reducer function (state, ...args) => newState
    /// @param initialValue - Initial state value
    /// @returns Tuple of (accessor, dispatch function)
    ///
    /// Usage:
    ///   let count, double = createReducer (fun c -> c * 2) 1
    ///   count() // => 1
    ///   double()
    ///   count() // => 2
    ///   double()
    ///   count() // => 4
    [<Import("createReducer", "@solid-primitives/memo")>]
    let createReducer (dispatcher: 'State -> 'State) (initialValue: 'State) : Accessor<'State> * (unit -> unit) = jsNative

    /// createReducer with action data
    ///
    /// Usage:
    ///   let dispatcher state action =
    ///       match action with
    ///       | "double" -> state * 2
    ///       | "increment" -> state + 1
    ///       | _ -> state
    ///   let count, dispatch = createReducerWithAction dispatcher 1
    ///   dispatch "double"
    ///   count() // => 2
    [<Import("createReducer", "@solid-primitives/memo")>]
    let createReducerWithAction (dispatcher: 'State -> 'Action -> 'State) (initialValue: 'State) : Accessor<'State> * ('Action -> unit) = jsNative

    /// createReducer with multiple action arguments
    [<Import("createReducer", "@solid-primitives/memo")>]
    let createReducerWithArgs (dispatcher: 'State -> 'A -> 'B -> 'State) (initialValue: 'State) : Accessor<'State> * ('A -> 'B -> unit) = jsNative

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module MemoHelpers =

    /// Create a writable memo from a prop (useful for child components)
    ///
    /// Usage:
    ///   let selectedId, setSelectedId = createWritableMemoFromProp (fun () -> props.selectedId)
    let inline createWritableMemoFromProp (getProp: unit -> 'T) : Accessor<'T> * ('T -> unit) =
        createWritableMemo getProp

    /// Create a simple counter reducer
    let inline createCounter (initial: int) : Accessor<int> * (unit -> unit) * (unit -> unit) =
        Solid.createRoot (fun _ ->
            let count, setCount = Solid.createSignal initial
            let increment () = setCount (count() + 1)
            let decrement () = setCount (count() - 1)
            count, increment, decrement
        )

    /// Create a toggle reducer
    let inline createToggle (initial: bool) : Accessor<bool> * (unit -> unit) =
        createReducer (fun state -> not state) initial
