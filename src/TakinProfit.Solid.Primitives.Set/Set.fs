/// Solid.js reactive Set and WeakSet data structures
///
/// Bindings for @solid-primitives/set
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/set
namespace TakinProfit.Solid.Primitives.Set

open Fable.Core
open Fable.Core.JsInterop

// =============================================================================
// ReactiveSet - Reactive version of Set
// =============================================================================

/// A reactive version of Set data structure.
/// All reads (has, size) are signals, all writes (add, delete) cause updates.
///
/// Usage:
///   let numbers = ReactiveSet.create<int>()
///   createEffect (fun () ->
///       numbers.has(1)  // reactive read
///       numbers.size    // reactive read
///       numbers.values() |> Seq.toList // reactive read
///   )
///   numbers.add(1)
[<AllowNullLiteral>]
type ReactiveSet<'T> =
    /// Gets the number of elements (reactive)
    abstract size: int with get

    /// Checks if a value exists (reactive)
    abstract has: value: 'T -> bool

    /// Adds a value, returns the set for chaining
    abstract add: value: 'T -> ReactiveSet<'T>

    /// Deletes a value, returns true if it existed
    abstract delete: value: 'T -> bool

    /// Clears all elements
    abstract clear: unit -> unit

    /// Iterates over all elements
    abstract forEach: callback: ('T -> 'T -> unit) -> unit

    /// Returns an iterator of keys (same as values for Set)
    abstract keys: unit -> 'T seq

    /// Returns an iterator of values (reactive)
    abstract values: unit -> 'T seq

    /// Returns an iterator of [value, value] entries (reactive)
    abstract entries: unit -> ('T * 'T) seq

/// Static methods for creating ReactiveSet instances
[<Erase>]
type ReactiveSet =
    /// Create a new empty ReactiveSet
    [<Import("ReactiveSet", "@solid-primitives/set"); EmitConstructor>]
    static member create<'T> () : ReactiveSet<'T> = jsNative

    /// Create a ReactiveSet with initial values
    [<Import("ReactiveSet", "@solid-primitives/set"); EmitConstructor>]
    static member createFrom<'T> (values: 'T array) : ReactiveSet<'T> = jsNative

// =============================================================================
// ReactiveWeakSet - Reactive version of WeakSet
// =============================================================================

/// A reactive version of WeakSet data structure.
/// All reads (has) are signals, all writes (add, delete) cause updates.
/// WeakSet does not have size, keys(), values(), entries() or forEach().
///
/// Usage:
///   let objects = ReactiveWeakSet.create<obj>()
///   createEffect (fun () ->
///       objects.has(myObj) // reactive read
///   )
///   objects.add(myObj)
[<AllowNullLiteral>]
type ReactiveWeakSet<'T> =
    /// Checks if a value exists (reactive)
    abstract has: value: 'T -> bool

    /// Adds a value, returns the set for chaining
    abstract add: value: 'T -> ReactiveWeakSet<'T>

    /// Deletes a value, returns true if it existed
    abstract delete: value: 'T -> bool

/// Static methods for creating ReactiveWeakSet instances
[<Erase>]
type ReactiveWeakSet =
    /// Create a new empty ReactiveWeakSet
    [<Import("ReactiveWeakSet", "@solid-primitives/set"); EmitConstructor>]
    static member create<'T> () : ReactiveWeakSet<'T> = jsNative

    /// Create a ReactiveWeakSet with initial values
    [<Import("ReactiveWeakSet", "@solid-primitives/set"); EmitConstructor>]
    static member createFrom<'T> (values: 'T array) : ReactiveWeakSet<'T> = jsNative

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module SetHelpers =

    /// Create an empty ReactiveSet
    let inline createReactiveSet<'T> () : ReactiveSet<'T> =
        ReactiveSet.create()

    /// Create a ReactiveSet from initial values
    let inline createReactiveSetFrom<'T> (values: 'T list) : ReactiveSet<'T> =
        ReactiveSet.createFrom(values |> List.toArray)

    /// Create an empty ReactiveWeakSet
    let inline createReactiveWeakSet<'T> () : ReactiveWeakSet<'T> =
        ReactiveWeakSet.create()

    /// Create a ReactiveWeakSet from initial values
    let inline createReactiveWeakSetFrom<'T> (values: 'T list) : ReactiveWeakSet<'T> =
        ReactiveWeakSet.createFrom(values |> List.toArray)

    /// Convert ReactiveSet to a list
    let inline toList<'T> (set: ReactiveSet<'T>) : 'T list =
        set.values() |> Seq.toList

    /// Convert ReactiveSet to an array
    let inline toArray<'T> (set: ReactiveSet<'T>) : 'T array =
        set.values() |> Seq.toArray

    /// Check if ReactiveSet contains a value
    let inline contains<'T> (value: 'T) (set: ReactiveSet<'T>) : bool =
        set.has(value)

    /// Check if ReactiveSet is empty
    let inline isEmpty<'T> (set: ReactiveSet<'T>) : bool =
        set.size = 0

    /// Add a value to ReactiveSet (returns unit for pipeline)
    let inline addValue<'T> (value: 'T) (set: ReactiveSet<'T>) : unit =
        set.add(value) |> ignore

    /// Remove a value from ReactiveSet (returns unit for pipeline)
    let inline removeValue<'T> (value: 'T) (set: ReactiveSet<'T>) : unit =
        set.delete(value) |> ignore

    /// Toggle a value in ReactiveSet (add if missing, remove if present)
    let inline toggle<'T> (value: 'T) (set: ReactiveSet<'T>) : unit =
        if set.has(value) then
            set.delete(value) |> ignore
        else
            set.add(value) |> ignore

    /// Add multiple values to ReactiveSet
    let inline addMany<'T> (values: 'T seq) (set: ReactiveSet<'T>) : unit =
        for v in values do
            set.add(v) |> ignore

    /// Remove multiple values from ReactiveSet
    let inline removeMany<'T> (values: 'T seq) (set: ReactiveSet<'T>) : unit =
        for v in values do
            set.delete(v) |> ignore
