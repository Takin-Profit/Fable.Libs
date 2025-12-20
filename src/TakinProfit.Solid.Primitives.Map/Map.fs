/// Solid.js reactive Map and WeakMap data structures
///
/// Bindings for @solid-primitives/map
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/map
namespace TakinProfit.Solid.Primitives.Map

open Fable.Core
open Fable.Core.JsInterop

// =============================================================================
// ReactiveMap - Reactive version of Map
// =============================================================================

/// A reactive version of Map data structure.
/// All reads (get, has, size) are signals, all writes (set, delete) cause updates.
///
/// Usage:
///   let userPoints = ReactiveMap.create<User, int>()
///   createEffect (fun () ->
///       userPoints.get(user1) // reactive read
///       userPoints.has(user1) // reactive read
///       userPoints.size       // reactive read
///   )
///   userPoints.set(user1, 100)
[<AllowNullLiteral>]
type ReactiveMap<'K, 'V> =
    /// Gets the number of entries (reactive)
    abstract size: int with get

    /// Gets a value by key (reactive) - returns undefined if not found
    abstract get: key: 'K -> 'V option

    /// Checks if a key exists (reactive)
    abstract has: key: 'K -> bool

    /// Sets a value for a key, returns the map for chaining
    abstract set: key: 'K * value: 'V -> ReactiveMap<'K, 'V>

    /// Deletes a key, returns true if key existed
    abstract delete: key: 'K -> bool

    /// Clears all entries
    abstract clear: unit -> unit

    /// Iterates over all entries
    abstract forEach: callback: ('V -> 'K -> unit) -> unit

    /// Returns an iterator of keys (reactive)
    abstract keys: unit -> 'K seq

    /// Returns an iterator of values (reactive)
    abstract values: unit -> 'V seq

    /// Returns an iterator of [key, value] entries (reactive)
    abstract entries: unit -> ('K * 'V) seq

/// Static methods for creating ReactiveMap instances
[<Erase>]
type ReactiveMap =
    /// Create a new empty ReactiveMap
    [<Import("ReactiveMap", "@solid-primitives/map"); EmitConstructor>]
    static member create<'K, 'V> () : ReactiveMap<'K, 'V> = jsNative

    /// Create a ReactiveMap with initial entries
    [<Import("ReactiveMap", "@solid-primitives/map"); EmitConstructor>]
    static member createFrom<'K, 'V> (entries: ('K * 'V) array) : ReactiveMap<'K, 'V> = jsNative

// =============================================================================
// ReactiveWeakMap - Reactive version of WeakMap
// =============================================================================

/// A reactive version of WeakMap data structure.
/// All reads (get, has) are signals, all writes (set, delete) cause updates.
/// WeakMap does not have size, keys(), values(), entries() or forEach().
///
/// Usage:
///   let userPoints = ReactiveWeakMap.create<User, int>()
///   createEffect (fun () ->
///       userPoints.get(user1) // reactive read
///       userPoints.has(user1) // reactive read
///   )
///   userPoints.set(user1, 100)
[<AllowNullLiteral>]
type ReactiveWeakMap<'K, 'V> =
    /// Gets a value by key (reactive) - returns undefined if not found
    abstract get: key: 'K -> 'V option

    /// Checks if a key exists (reactive)
    abstract has: key: 'K -> bool

    /// Sets a value for a key, returns the map for chaining
    abstract set: key: 'K * value: 'V -> ReactiveWeakMap<'K, 'V>

    /// Deletes a key, returns true if key existed
    abstract delete: key: 'K -> bool

/// Static methods for creating ReactiveWeakMap instances
[<Erase>]
type ReactiveWeakMap =
    /// Create a new empty ReactiveWeakMap
    [<Import("ReactiveWeakMap", "@solid-primitives/map"); EmitConstructor>]
    static member create<'K, 'V> () : ReactiveWeakMap<'K, 'V> = jsNative

    /// Create a ReactiveWeakMap with initial entries
    [<Import("ReactiveWeakMap", "@solid-primitives/map"); EmitConstructor>]
    static member createFrom<'K, 'V> (entries: ('K * 'V) array) : ReactiveWeakMap<'K, 'V> = jsNative

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module MapHelpers =

    /// Create an empty ReactiveMap
    let inline createReactiveMap<'K, 'V> () : ReactiveMap<'K, 'V> =
        ReactiveMap.create()

    /// Create a ReactiveMap from initial entries
    let inline createReactiveMapFrom<'K, 'V> (entries: ('K * 'V) list) : ReactiveMap<'K, 'V> =
        ReactiveMap.createFrom(entries |> List.toArray)

    /// Create an empty ReactiveWeakMap
    let inline createReactiveWeakMap<'K, 'V> () : ReactiveWeakMap<'K, 'V> =
        ReactiveWeakMap.create()

    /// Create a ReactiveWeakMap from initial entries
    let inline createReactiveWeakMapFrom<'K, 'V> (entries: ('K * 'V) list) : ReactiveWeakMap<'K, 'V> =
        ReactiveWeakMap.createFrom(entries |> List.toArray)

    /// Convert ReactiveMap to a list of key-value pairs
    let inline toList<'K, 'V> (map: ReactiveMap<'K, 'V>) : ('K * 'V) list =
        map.entries() |> Seq.toList

    /// Convert ReactiveMap keys to a list
    let inline keysList<'K, 'V> (map: ReactiveMap<'K, 'V>) : 'K list =
        map.keys() |> Seq.toList

    /// Convert ReactiveMap values to a list
    let inline valuesList<'K, 'V> (map: ReactiveMap<'K, 'V>) : 'V list =
        map.values() |> Seq.toList

    /// Try to get a value from ReactiveMap
    let inline tryGet<'K, 'V> (key: 'K) (map: ReactiveMap<'K, 'V>) : 'V option =
        map.get(key)

    /// Check if ReactiveMap contains a key
    let inline containsKey<'K, 'V> (key: 'K) (map: ReactiveMap<'K, 'V>) : bool =
        map.has(key)

    /// Check if ReactiveMap is empty
    let inline isEmpty<'K, 'V> (map: ReactiveMap<'K, 'V>) : bool =
        map.size = 0

    /// Update a value in ReactiveMap using a function
    let inline update<'K, 'V> (key: 'K) (f: 'V option -> 'V) (map: ReactiveMap<'K, 'V>) : unit =
        let current = map.get(key)
        map.set(key, f current) |> ignore

    /// Update a value if it exists
    let inline updateIfExists<'K, 'V> (key: 'K) (f: 'V -> 'V) (map: ReactiveMap<'K, 'V>) : unit =
        match map.get(key) with
        | Some v -> map.set(key, f v) |> ignore
        | None -> ()

    /// Get or add a value to ReactiveMap
    let inline getOrAdd<'K, 'V> (key: 'K) (defaultValue: unit -> 'V) (map: ReactiveMap<'K, 'V>) : 'V =
        match map.get(key) with
        | Some v -> v
        | None ->
            let v = defaultValue()
            map.set(key, v) |> ignore
            v
