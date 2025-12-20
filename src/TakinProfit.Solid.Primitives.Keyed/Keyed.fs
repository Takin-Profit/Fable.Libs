/// Solid.js keyed control flow primitives
///
/// Bindings for @solid-primitives/keyed
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/keyed
namespace TakinProfit.Solid.Primitives.Keyed

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// JS Imports - In AutoOpen module for accessibility
// =============================================================================

[<AutoOpen>]
module Imports =
    [<Import("Key", "@solid-primitives/keyed")>]
    let keyedKey: obj = jsNative

    [<Import("Entries", "@solid-primitives/keyed")>]
    let keyedEntries: obj = jsNative

    [<Import("MapEntries", "@solid-primitives/keyed")>]
    let keyedMapEntries: obj = jsNative

    [<Import("SetValues", "@solid-primitives/keyed")>]
    let keyedSetValues: obj = jsNative

    [<Import("Rerun", "@solid-primitives/keyed")>]
    let keyedRerun: obj = jsNative

// =============================================================================
// keyArray - Underlying Helper Function
// =============================================================================

[<AutoOpen>]
module KeyArrayPrimitive =

    /// Reactively maps an array by specified key with a callback function.
    /// Underlying helper for the Key control flow.
    [<Import("keyArray", "@solid-primitives/keyed")>]
    let keyArray<'T, 'K, 'U>
        (items: Accessor<'T array option>)
        (keyFn: 'T -> int -> 'K)
        (mapFn: Accessor<'T> -> Accessor<int> -> 'U)
        : Accessor<'U array> = jsNative

    /// keyArray with fallback option
    [<Import("keyArray", "@solid-primitives/keyed")>]
    let keyArrayWithFallback<'T, 'K, 'U>
        (items: Accessor<'T array option>)
        (keyFn: 'T -> int -> 'K)
        (mapFn: Accessor<'T> -> Accessor<int> -> 'U)
        (options: {| fallback: Accessor<'U> |})
        : Accessor<'U array> = jsNative

// =============================================================================
// Keyed Control Flow Components - Using ElementBuilder Pattern
// =============================================================================

/// Keyed control flow components for SolidJS
[<Erase>]
type Keyed =

    // ========================================================================
    // Key Component - like For but with explicit keys
    // ========================================================================

    /// Creates a list of elements by mapping items by provided key.
    /// Both value and index arguments are signals.
    ///
    /// Usage with key function:
    ///   Keyed.Key(items, (fun item -> item.id)) { fun item index ->
    ///       Html.div () { item().name }
    ///   }
    static member inline Key<'T, 'K>
        (each: Accessor<'T array>, by: 'T -> 'K)
        : (Accessor<'T> -> Accessor<int> -> JSX.Element) -> JSX.Element =
        fun children ->
            emitJsExpr (keyedKey, each, by, children)
                """<$0 each={$1()} by={$2}>{$3}</$0>"""

    /// Key with fallback for empty arrays
    static member inline KeyWithFallback<'T, 'K>
        (each: Accessor<'T array>, by: 'T -> 'K, fallback: JSX.Element)
        : (Accessor<'T> -> Accessor<int> -> JSX.Element) -> JSX.Element =
        fun children ->
            emitJsExpr (keyedKey, each, by, children, fallback)
                """<$0 each={$1()} by={$2} fallback={$4}>{$3}</$0>"""

    /// Key with string property name as key
    static member inline KeyBy<'T>
        (each: Accessor<'T array>, by: string)
        : (Accessor<'T> -> Accessor<int> -> JSX.Element) -> JSX.Element =
        fun children ->
            emitJsExpr (keyedKey, each, by, children)
                """<$0 each={$1()} by={$2}>{$3}</$0>"""

    /// KeyBy with fallback for empty arrays
    static member inline KeyByWithFallback<'T>
        (each: Accessor<'T array>, by: string, fallback: JSX.Element)
        : (Accessor<'T> -> Accessor<int> -> JSX.Element) -> JSX.Element =
        fun children ->
            emitJsExpr (keyedKey, each, by, children, fallback)
                """<$0 each={$1()} by={$2} fallback={$4}>{$3}</$0>"""

    // ========================================================================
    // Entries Component - iterate object entries
    // ========================================================================

    /// Creates a list of elements by mapping object entries.
    /// Key is static, value and index are signals.
    static member inline Entries<'V>
        (of': obj)
        : (string -> Accessor<'V> -> Accessor<int> -> JSX.Element) -> JSX.Element =
        fun children ->
            emitJsExpr (keyedEntries, of', children)
                """<$0 of={$1}>{$2}</$0>"""

    /// Entries with fallback for empty objects
    static member inline EntriesWithFallback<'V>
        (of': obj, fallback: JSX.Element)
        : (string -> Accessor<'V> -> Accessor<int> -> JSX.Element) -> JSX.Element =
        fun children ->
            emitJsExpr (keyedEntries, of', children, fallback)
                """<$0 of={$1} fallback={$3}>{$2}</$0>"""

    // ========================================================================
    // MapEntries Component - iterate Map entries
    // ========================================================================

    /// Creates a list of elements by mapping Map entries.
    /// Key is static, value and index are signals.
    static member inline MapEntries<'K, 'V>
        (of': JS.Map<'K, 'V>)
        : ('K -> Accessor<'V> -> Accessor<int> -> JSX.Element) -> JSX.Element =
        fun children ->
            emitJsExpr (keyedMapEntries, of', children)
                """<$0 of={$1}>{$2}</$0>"""

    /// MapEntries with fallback for empty maps
    static member inline MapEntriesWithFallback<'K, 'V>
        (of': JS.Map<'K, 'V>, fallback: JSX.Element)
        : ('K -> Accessor<'V> -> Accessor<int> -> JSX.Element) -> JSX.Element =
        fun children ->
            emitJsExpr (keyedMapEntries, of', children, fallback)
                """<$0 of={$1} fallback={$3}>{$2}</$0>"""

    // ========================================================================
    // SetValues Component - iterate Set values
    // ========================================================================

    /// Creates a list of elements by mapping Set values.
    /// Value is static, index is a signal.
    static member inline SetValues<'T>
        (of': JS.Set<'T>)
        : ('T -> Accessor<int> -> JSX.Element) -> JSX.Element =
        fun children ->
            emitJsExpr (keyedSetValues, of', children)
                """<$0 of={$1}>{$2}</$0>"""

    /// SetValues with fallback for empty sets
    static member inline SetValuesWithFallback<'T>
        (of': JS.Set<'T>, fallback: JSX.Element)
        : ('T -> Accessor<int> -> JSX.Element) -> JSX.Element =
        fun children ->
            emitJsExpr (keyedSetValues, of', children, fallback)
                """<$0 of={$1} fallback={$3}>{$2}</$0>"""

    // ========================================================================
    // Rerun Component - forces re-render when key changes
    // ========================================================================

    /// Causes the children to rerender when the `on` key changes.
    /// Equivalent of v-key in Vue, and {#key} in Svelte.
    ///
    /// Usage with static children:
    ///   Keyed.Rerun(count()) {
    ///       Html.button () { string (count()) }
    ///   }
    static member Rerun<'T>(on: 'T) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (keyedRerun, on, c)
                """<$0 on={$1}>{$2}</$0>"""
        )

    /// Rerun with accessor dependency
    static member RerunOn<'T>(on: Accessor<'T>) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (keyedRerun, on, c)
                """<$0 on={$1}>{$2}</$0>"""
        )

    /// Rerun with function children receiving current and previous values
    static member inline RerunWith<'T>
        (on: Accessor<'T>)
        : ('T -> 'T option -> JSX.Element) -> JSX.Element =
        fun children ->
            emitJsExpr (keyedRerun, on, children)
                """<$0 on={$1}>{$2}</$0>"""

    /// Rerun with array of dependencies
    static member RerunArray(on: Accessor<obj> array) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (keyedRerun, on, c)
                """<$0 on={$1}>{$2}</$0>"""
        )
