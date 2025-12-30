/// Solid.js bindings for control flow components and reactive primitives
/// This module provides idiomatic F# bindings that match the actual Solid.js API
/// and align with the computation expression pattern.
namespace TakinProfit.Solid

open System
open Fable.Core
open Fable.Core.JsInterop

// ============================================================================
// REACTIVE PRIMITIVE TYPES
// ============================================================================

/// Accessor function type for signals
type Accessor<'T> = unit -> 'T

/// Setter function type for signals
type Setter<'T> = 'T -> unit

/// Resource state enumeration
[<RequireQualifiedAccess; StringEnum>]
type ResourceState =
    | Unresolved
    | Pending
    | Ready
    | Refreshing
    | Errored

/// Solid resource type
type Resource<'T> =
    /// Current value (undefined while loading)
    [<Emit("$0()")>]
    abstract current: 'T
    abstract state: ResourceState
    abstract loading: bool
    abstract error: exn option
    /// Latest value (keeps previous value while refreshing)
    abstract latest: 'T

/// Resource manager for mutations and refetching
type ResourceManager<'T> =
    abstract mutate: 'T -> 'T
    abstract refetch: unit -> JS.Promise<'T>

/// Solid store type
type Store<'T> =
    [<Emit("$0")>]
    abstract Value: 'T

/// Store setter type
type StoreSetter<'T> =
    [<Emit("$0($1)")>]
    abstract Update: 'T -> unit
    [<Emit("$0($1)")>]
    abstract Update: ('T -> 'T) -> unit
    [<Emit("$0(...$1)")>]
    abstract UpdatePath: obj[] -> unit

/// Context type for dependency injection
type SolidContext<'T> =
    [<JSX.Component>]
    abstract Provider: value: 'T * children: JSX.Element -> JSX.Element

/// Opaque reactive owner type for context tracking
type Owner = interface end

// ============================================================================
// SOLID COMPONENT IMPORTS (for use in emitJsExpr)
// ============================================================================

[<AutoOpen>]
module private SolidImports =
    [<Import("Show", "solid-js")>]
    let solidShow: obj = jsNative

    [<Import("For", "solid-js")>]
    let solidFor: obj = jsNative

    [<Import("Index", "solid-js")>]
    let solidIndex: obj = jsNative

    [<Import("Switch", "solid-js")>]
    let solidSwitch: obj = jsNative

    [<Import("Match", "solid-js")>]
    let solidMatch: obj = jsNative

    [<Import("ErrorBoundary", "solid-js")>]
    let solidErrorBoundary: obj = jsNative

    [<Import("Suspense", "solid-js")>]
    let solidSuspense: obj = jsNative

    [<Import("SuspenseList", "solid-js")>]
    let solidSuspenseList: obj = jsNative

    /// Uncurry a 2-argument F# curried function to a tupled JS function
    /// F# function: a -> b -> c  becomes  JS function: (a, b) => c
    let inline uncurry2 (f: 'a -> 'b -> 'c) : obj =
        emitJsExpr f "(a, b) => $0(a)(b)"

    [<Import("Portal", "solid-js/web")>]
    let solidPortal: obj = jsNative

    [<Import("Dynamic", "solid-js/web")>]
    let solidDynamic: obj = jsNative

// ============================================================================
// SPECIALIZED BUILDERS FOR FOR/INDEX
// ============================================================================

/// Builder for For component that accepts a render function as child.
///
/// Supports three usage patterns:
/// 1. Named types (type inference works):
///    For(each = items) { fun item _ -> li () { item.name } }
///
/// 2. Anonymous records with children= parameter:
///    For(each = items, children = fun item _ -> li () { item.name })
///
/// 3. Anonymous records with explicit type annotation:
///    For(each = items) { fun (item: {| name: string |}) _ -> li () { item.name } }
type ForBuilder<'T>(render: ('T -> Accessor<int> -> JSX.Element) -> JSX.Element) =
    member _.Yield(f: 'T -> Accessor<int> -> JSX.Element) = f
    member _.Zero() = fun (_ : 'T) (_ : Accessor<int>) -> unbox null
    member _.Delay(f) = f
    member _.Run(f) = render (f ())

/// Builder for Index component that accepts a render function as child.
///
/// Supports three usage patterns:
/// 1. Named types (type inference works):
///    Index(each = items) { fun getItem index -> li () { getItem().name } }
///
/// 2. Anonymous records with children= parameter:
///    Index(each = items, children = fun getItem index -> li () { getItem().name })
///
/// 3. Anonymous records with explicit type annotation:
///    Index(each = items) { fun (getItem: unit -> {| name: string |}) index -> li () { getItem().name } }
type IndexBuilder<'T>(render: (Accessor<'T> -> int -> JSX.Element) -> JSX.Element) =
    member _.Yield(f: Accessor<'T> -> int -> JSX.Element) = f
    member _.Zero() = fun (_ : Accessor<'T>) (_ : int) -> unbox null
    member _.Delay(f) = f
    member _.Run(f) = render (f ())

// ============================================================================
// SOLID TYPE - Main API
// ============================================================================

/// Solid.js reactive primitives and control flow components.
/// Control flow components use computation expressions for children,
/// matching the Ion component API style.
type Solid =

    // ========================================================================
    // REACTIVE PRIMITIVES
    // ========================================================================

    /// Create a reactive signal with initial value
    /// Returns tuple of (accessor, setter)
    [<ImportMember("solid-js")>]
    static member createSignal<'T> (value: 'T) : Accessor<'T> * Setter<'T> = jsNative

    /// Create a derived/computed value that automatically tracks dependencies
    [<ImportMember("solid-js")>]
    static member createMemo<'T> (fn: unit -> 'T) : Accessor<'T> = jsNative

    /// Create a side effect that runs when dependencies change
    [<ImportMember("solid-js")>]
    static member createEffect (effect: unit -> unit) : unit = jsNative

    /// Create a side effect with explicit initial value
    [<ImportMember("solid-js")>]
    static member createEffect<'T> (effect: 'T -> 'T, initialValue: 'T) : unit = jsNative

    /// Create a root for reactive scope management
    [<ImportMember("solid-js")>]
    static member createRoot<'T> (fn: Action -> 'T) : 'T = jsNative

    // ========================================================================
    // SECONDARY PRIMITIVES
    // ========================================================================

    /// Creates an optimized signal for selection patterns.
    /// Returns a function that efficiently checks if a key equals the source value.
    ///
    /// Usage:
    ///   let selectedId, setSelectedId = Solid.createSignal 1
    ///   let isSelected = Solid.createSelector selectedId
    ///   // In render: isSelected 1 -> true, isSelected 2 -> false
    [<ImportMember("solid-js")>]
    static member createSelector<'T> (source: Accessor<'T>) : 'T -> bool = jsNative

    /// Creates a selector with custom equality function.
    [<ImportMember("solid-js")>]
    static member createSelector<'T, 'U> (source: Accessor<'T>, fn: 'U -> 'T -> bool) : 'U -> bool = jsNative

    /// Defers signal updates to reduce frequency.
    /// Useful for expensive computations or search inputs.
    ///
    /// Usage:
    ///   let search, setSearch = Solid.createSignal ""
    ///   let deferredSearch = Solid.createDeferred(search, timeoutMs = 300)
    [<ImportMember("solid-js"); ParamObject(fromIndex=1)>]
    static member createDeferred<'T> (source: Accessor<'T>, ?timeoutMs: int) : Accessor<'T> = jsNative

    // ========================================================================
    // COMPONENT APIs
    // ========================================================================

    /// Resolves and memoizes children props for manipulation.
    /// Call this to iterate over or modify children in a component.
    ///
    /// Usage:
    ///   let resolved = Solid.children(fun () -> props.children)
    ///   // resolved() returns the resolved children array
    [<ImportMember("solid-js")>]
    static member children (fn: unit -> JSX.Element) : Accessor<JSX.Element[]> = jsNative

    /// Generates a unique ID stable across server/client.
    /// Useful for form label associations, ARIA attributes.
    ///
    /// Usage:
    ///   let id = Solid.createUniqueId()
    ///   Html.label [ Attr.for' id ] { "Label" }
    ///   Html.input [ Attr.id id ] {}
    [<ImportMember("solid-js")>]
    static member createUniqueId () : string = jsNative

    // ========================================================================
    // LIFECYCLE HOOKS
    // ========================================================================

    /// Run callback when component mounts
    [<ImportMember("solid-js")>]
    static member onMount (fn: unit -> unit) : unit = jsNative

    /// Register cleanup function to run on component unmount
    [<ImportMember("solid-js")>]
    static member onCleanup (fn: unit -> unit) : unit = jsNative

    // ========================================================================
    // STORES
    // ========================================================================

    /// Create a reactive store
    [<ImportMember("solid-js/store")>]
    static member createStore<'T> (store: 'T) : Store<'T> * StoreSetter<'T> = jsNative

    /// Reconcile store data
    [<ImportMember("solid-js/store"); NamedParams(fromIndex=1)>]
    static member reconcile<'T> (store: 'T, ?merge: bool, ?key: string) : 'T = jsNative

    /// Unwrap a store to plain object
    [<ImportMember("solid-js/store")>]
    static member unwrap<'T> (store: 'T) : 'T = jsNative

    /// Creates a mutable reactive proxy.
    /// Unlike createStore, the object can be mutated directly.
    ///
    /// Usage:
    ///   let state = Solid.createMutable({| count = 0; name = "Test" |})
    ///   state?count <- 1  // Direct mutation triggers reactivity
    [<ImportMember("solid-js/store")>]
    static member createMutable<'T> (state: 'T) : 'T = jsNative

    /// Batches modifications to a mutable store.
    /// All changes within the callback are applied as a single update.
    ///
    /// Usage:
    ///   Solid.modifyMutable(state, fun s ->
    ///       s?a <- 1
    ///       s?b <- 2
    ///   )  // Triggers only one update
    [<ImportMember("solid-js/store")>]
    static member modifyMutable<'T> (mutable': 'T, fn: 'T -> unit) : unit = jsNative

    /// Creates an Immer-style updater function for stores.
    /// The returned function takes state and returns modified state.
    ///
    /// Usage:
    ///   let state, setState = Solid.createStore({| items = [| 1; 2; 3 |] |})
    ///   setState(Solid.produce(fun s ->
    ///       s?items <- Array.append s?items [| 4 |]
    ///   ))
    [<ImportMember("solid-js/store")>]
    static member produce<'T> (fn: 'T -> unit) : 'T -> 'T = jsNative

    // ========================================================================
    // RESOURCES
    // ========================================================================

    /// Create a resource that fetches data
    [<ImportMember("solid-js"); ParamObject(fromIndex=1)>]
    static member createResource<'T>
        (fetcher: unit -> JS.Promise<'T>, ?initialValue: 'T)
        : Resource<'T> * ResourceManager<'T> = jsNative

    /// Create a resource with a source signal
    [<ImportMember("solid-js"); ParamObject(fromIndex=2)>]
    static member createResource<'S, 'T>
        (source: Accessor<'S option>, fetcher: 'S -> JS.Promise<'T>, ?initialValue: 'T)
        : Resource<'T> * ResourceManager<'T> = jsNative

    // ========================================================================
    // CONTEXT
    // ========================================================================

    /// Create a context
    [<ImportMember("solid-js")>]
    static member createContext<'T> (?defaultValue: 'T) : SolidContext<'T> = jsNative

    /// Use a context value
    [<ImportMember("solid-js")>]
    static member useContext<'T> (context: SolidContext<'T>) : 'T = jsNative

    // ========================================================================
    // UTILITIES
    // ========================================================================

    /// Read signal values without tracking
    [<ImportMember("solid-js")>]
    static member untrack<'T> (fn: unit -> 'T) : 'T = jsNative

    /// Batch multiple updates
    [<ImportMember("solid-js")>]
    static member batch<'T> (fn: unit -> 'T) : 'T = jsNative

    /// Explicit dependency tracking for effects.
    /// Wrap the effect function to only track the specified dependency.
    ///
    /// Usage:
    ///   Solid.createEffect(
    ///       Solid.on(count, fun curr prev _ ->
    ///           printfn "Count changed from %A to %A" prev curr
    ///       )
    ///   )
    [<ImportMember("solid-js"); ParamObject(fromIndex=2)>]
    static member on<'T, 'U> (deps: Accessor<'T>, fn: 'T -> 'T -> 'U -> 'U, ?defer: bool) : 'U option -> 'U = jsNative

    /// Explicit dependency tracking with multiple dependencies.
    [<ImportMember("solid-js"); ParamObject(fromIndex=2)>]
    static member onMany<'T, 'U> (deps: Accessor<'T>[], fn: 'T[] -> 'T[] -> 'U -> 'U, ?defer: bool) : 'U option -> 'U = jsNative

    /// Creates a computation that runs immediately during render phase (before effects).
    /// Unlike createMemo, this is for side effects during the render phase.
    ///
    /// Usage:
    ///   Solid.createComputed(fun _ ->
    ///       // Runs synchronously during render
    ///       count()
    ///   )
    [<ImportMember("solid-js")>]
    static member createComputed<'T> (fn: 'T -> 'T, ?value: 'T) : unit = jsNative

    /// Creates a computation without initial value.
    [<ImportMember("solid-js")>]
    static member createComputed (fn: unit -> unit) : unit = jsNative

    /// Fine-grained control over when effects run.
    /// Returns a tracking function that must be called to establish dependencies.
    [<ImportMember("solid-js")>]
    static member createReaction (onInvalidate: unit -> unit) : (unit -> unit) -> unit = jsNative

    /// Effect that runs during the render phase (synchronously).
    /// Similar to createComputed but with different timing semantics.
    [<ImportMember("solid-js")>]
    static member createRenderEffect<'T> (fn: 'T -> 'T, ?value: 'T) : unit = jsNative

    /// Maps an array with stable item references (index is reactive).
    /// Items are cached - when array reorders, mapped values move with their items.
    [<ImportMember("solid-js")>]
    static member mapArray<'T, 'U> (list: Accessor<'T[]>, mapFn: 'T -> Accessor<int> -> 'U) : Accessor<'U[]> = jsNative

    /// Maps an array with stable index positions (item is reactive).
    /// Indices are stable - when items change, mapped values stay at their positions.
    [<ImportMember("solid-js")>]
    static member indexArray<'T, 'U> (list: Accessor<'T[]>, mapFn: Accessor<'T> -> int -> 'U) : Accessor<'U[]> = jsNative

    /// Catches errors in reactive computations.
    /// Prevents errors from propagating up, allows handling.
    [<ImportMember("solid-js")>]
    static member catchError<'T> (fn: unit -> 'T, handler: exn -> unit) : 'T option = jsNative

    /// Gets the current reactive owner context.
    /// Used for advanced scheduling and context management.
    [<ImportMember("solid-js")>]
    static member getOwner () : Owner option = jsNative

    /// Runs code with a specific reactive owner context.
    /// Use to restore context when crossing async boundaries.
    [<ImportMember("solid-js")>]
    static member runWithOwner<'T> (owner: Owner, fn: unit -> 'T) : 'T = jsNative

    /// Splits props into separate objects by keys.
    /// Returns a tuple where the first element contains specified keys, second contains the rest.
    ///
    /// Usage:
    ///   let local, others = Solid.splitProps(props, [| "class"; "style" |])
    ///   // local contains {| class = ...; style = ... |}
    ///   // others contains remaining props
    [<ImportMember("solid-js")>]
    static member splitProps<'T, 'A, 'B> (props: 'T, keys: string[]) : 'A * 'B = jsNative

    /// Splits props into three sets of keys.
    [<ImportMember("solid-js")>]
    static member splitProps3<'T, 'A, 'B, 'C> (props: 'T, keys1: string[], keys2: string[]) : 'A * 'B * 'C = jsNative

    /// Merges multiple prop objects reactively.
    /// Later sources override earlier ones.
    ///
    /// Usage:
    ///   let merged = Solid.mergeProps(defaultProps, props)
    [<ImportMember("solid-js")>]
    static member mergeProps<'T> ([<ParamArray>] sources: 'T[]) : 'T = jsNative

    /// Merges two prop objects (for better type inference in common case).
    [<ImportMember("solid-js")>]
    static member mergeProps2<'A, 'B> (a: 'A, b: 'B) : obj = jsNative

    /// Create a ref for DOM elements
    static member createRef<'El when 'El :> Browser.Types.Element> () : 'El ref =
        ref Unchecked.defaultof<'El>

    /// Create a ref prop for JSX
    static member inline ref<'El when 'El :> Browser.Types.Element> (f: 'El -> unit) : JSX.Prop =
        "ref", f

    /// Create a ref prop from a ref cell
    static member inline refCell<'El when 'El :> Browser.Types.Element> (r: 'El ref) : JSX.Prop =
        "ref", box(fun el -> r.Value <- el)

    // ========================================================================
    // CONTROL FLOW COMPONENTS - Using ElementBuilder pattern
    // ========================================================================

    /// Conditional rendering - shows children when condition is truthy.
    /// IMPORTANT: Pass the accessor function, not its result!
    ///
    /// Usage:
    ///   Solid.Show(``when`` = isVisible) {  // Note: isVisible, NOT isVisible()
    ///       Ion.div () { "Content is visible!" }
    ///   }
    ///
    ///   Solid.Show(``when`` = isVisible, fallback = Ion.div () { "Loading..." }) {
    ///       Ion.div () { "Content is visible!" }
    ///   }
    static member Show (``when``: Accessor<'T>, ?fallback: JSX.Element, ?keyed: bool) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            // Pass accessor directly - the JSX transform will handle tracking
            // Using $1() calls the accessor in JSX context where SolidJS tracks it
            emitJsExpr (solidShow, ``when``, fallback, keyed, c)
                """<$0 when={$1()} {...($2 !== undefined ? {fallback: $2} : {})} {...($3 !== undefined ? {keyed: $3} : {})}>{$4}</$0>"""
        )

    /// Conditional rendering with render function.
    /// The children function receives an accessor to the truthy value.
    /// IMPORTANT: Pass the accessor function, not its result!
    ///
    /// Usage:
    ///   Solid.ShowWith(``when`` = user) { fun getUser ->  // Note: user, NOT user()
    ///       Ion.div () { $"Hello {getUser().name}" }
    ///   }
    static member ShowWith (``when``: Accessor<'T>, children: Accessor<'T> -> JSX.Element, ?fallback: JSX.Element, ?keyed: bool) : JSX.Element =
        // $0=Show, $1=when accessor, $2=children (render fn), $3=fallback, $4=keyed
        emitJsExpr (solidShow, ``when``, children, fallback, keyed)
            """<$0 when={$1()} {...($3 !== undefined ? {fallback: $3} : {})} {...($4 !== undefined ? {keyed: $4} : {})}>{$2}</$0>"""

    /// Keyed conditional rendering with render function.
    /// When keyed=true, children receive the actual value (not an accessor).
    /// Re-renders whenever the value reference changes.
    /// IMPORTANT: Pass the accessor function, not its result!
    static member ShowKeyed (``when``: Accessor<'T>, children: 'T -> JSX.Element, ?fallback: JSX.Element) : JSX.Element =
        emitJsExpr (solidShow, ``when``, children, fallback)
            """<$0 when={$1()} keyed {...($3 !== undefined ? {fallback: $3} : {})}>{$2}</$0>"""

    /// Iterate over an array with automatic keying by reference.
    /// Children receive (item, indexAccessor).
    /// IMPORTANT: Pass the accessor function, not its result!
    ///
    /// Usage with ElementBuilder (preferred):
    ///   For(each = items) {
    ///       fun item getIndex -> li () { $"{getIndex()}: {item.name}" }
    ///   }
    ///
    /// Usage with optional children parameter:
    ///   For(each = items, children = fun item getIndex -> li () { item.name })
    ///
    ///   // Fallback for empty list
    ///   For(each = items, fallback = div () { "No items" }, children = fun item _ -> li () { item })
    static member For<'T> (each: Accessor<'T[]>, children: 'T -> Accessor<int> -> JSX.Element, ?fallback: JSX.Element) : JSX.Element =
        // Uncurry the F# function before passing to JSX
        let jsChildren = uncurry2 children
        emitJsExpr (solidFor, each, jsChildren, fallback)
            """<$0 each={$1()} {...($3 !== undefined ? {fallback: $3} : {})}>{$2}</$0>"""

    /// Iterate over an array with automatic keying by reference (ElementBuilder variant).
    /// Returns a ForBuilder that accepts the render function via computation expression braces.
    /// IMPORTANT: Pass the accessor function, not its result!
    ///
    /// Usage:
    ///   For(each = items) {
    ///       fun item getIndex -> li () { $"{getIndex()}: {item.name}" }
    ///   }
    static member For<'T> (each: Accessor<'T[]>, ?fallback: JSX.Element) : ForBuilder<'T> =
        ForBuilder<'T>(fun renderFn ->
            // Uncurry the F# function before passing to JSX
            let jsChildren = uncurry2 renderFn
            emitJsExpr (solidFor, each, jsChildren, fallback)
                """<$0 each={$1()} {...($3 !== undefined ? {fallback: $3} : {})}>{$2}</$0>"""
        )

    /// Iterate over an array with automatic keying by index.
    /// Children receive (itemAccessor, index).
    /// Use when items may change but indices are stable.
    /// IMPORTANT: Pass the accessor function, not its result!
    ///
    /// Usage:
    ///   Index(each = items, children = fun getItem index -> li () { getItem().name })
    ///
    ///   // Fallback for empty list:
    ///   Index(each = items, fallback = div () { "No items" }, children = fun getItem _ -> li () { getItem() })
    static member Index<'T> (each: Accessor<'T[]>, children: Accessor<'T> -> int -> JSX.Element, ?fallback: JSX.Element) : JSX.Element =
        // Uncurry the F# function before passing to JSX
        let jsChildren = uncurry2 children
        emitJsExpr (solidIndex, each, jsChildren, fallback)
            """<$0 each={$1()} {...($3 !== undefined ? {fallback: $3} : {})}>{$2}</$0>"""

    /// Iterate over an array with automatic keying by index (ElementBuilder variant).
    /// Returns an IndexBuilder that accepts the render function via computation expression braces.
    /// IMPORTANT: Pass the accessor function, not its result!
    ///
    /// Usage:
    ///   Index(each = items) {
    ///       fun getItem index -> li () { $"{index}: {getItem().name}" }
    ///   }
    static member Index<'T> (each: Accessor<'T[]>, ?fallback: JSX.Element) : IndexBuilder<'T> =
        IndexBuilder<'T>(fun renderFn ->
            // Uncurry the F# function before passing to JSX
            let jsChildren = uncurry2 renderFn
            emitJsExpr (solidIndex, each, jsChildren, fallback)
                """<$0 each={$1()} {...($3 !== undefined ? {fallback: $3} : {})}>{$2}</$0>"""
        )

    /// Switch/Match container for multi-branch conditionals.
    ///
    /// Usage:
    ///   Solid.Switch(fallback = Ion.div () { "Default" }) {
    ///       Solid.Match(``when`` = (fun () -> status() = "loading")) {
    ///           Ion.div () { "Loading..." }
    ///       }
    ///       Solid.Match(``when`` = (fun () -> status() = "success")) {
    ///           Ion.div () { "Success!" }
    ///       }
    ///   }
    static member Switch (?fallback: JSX.Element) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidSwitch, fallback, c)
                """<$0 {...($1 !== undefined ? {fallback: $1} : {})}>{$2}</$0>"""
        )

    /// Match case for Switch - renders when condition is truthy.
    /// IMPORTANT: Pass the accessor function, not its result!
    ///
    /// Usage inside Solid.Switch:
    ///   Solid.Match(``when`` = isActive) {  // Note: isActive, NOT isActive()
    ///       Ion.div () { "This shows when condition is true" }
    ///   }
    static member Match (``when``: Accessor<'T>) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidMatch, ``when``, c)
                """<$0 when={$1()}>{$2}</$0>"""
        )

    /// Match case with render function - receives accessor to the when value.
    /// IMPORTANT: Pass the accessor function, not its result!
    static member MatchWith (``when``: Accessor<'T>, children: Accessor<'T> -> JSX.Element) : JSX.Element =
        emitJsExpr (solidMatch, ``when``, children)
            """<$0 when={$1()}>{$2}</$0>"""

    /// Error boundary for catching errors in child components.
    ///
    /// Usage:
    ///   Solid.ErrorBoundary(fallback = fun err reset -> Ion.div () { $"Error: {err.Message}" }) {
    ///       // Components that might throw
    ///   }
    static member ErrorBoundary (fallback: exn -> Action -> JSX.Element) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidErrorBoundary, fallback, c)
                """<$0 fallback={$1}>{$2}</$0>"""
        )

    /// Portal for rendering children outside the DOM hierarchy.
    ///
    /// Usage:
    ///   Solid.Portal() {
    ///       Ion.div () { "Rendered at document.body" }
    ///   }
    ///
    ///   Solid.Portal(mount = someElement) {
    ///       Ion.div () { "Rendered at someElement" }
    ///   }
    static member Portal (?mount: Browser.Types.Element, ?useShadow: bool) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidPortal, mount, useShadow, c)
                """<$0 {...($1 !== undefined ? {mount: $1} : {})} {...($2 !== undefined ? {useShadow: $2} : {})}>{$3}</$0>"""
        )

    /// Suspense for async content loading.
    ///
    /// Usage:
    ///   Solid.Suspense(fallback = Ion.spinner () {}) {
    ///       // Async content
    ///   }
    static member Suspense (?fallback: JSX.Element) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidSuspense, fallback, c)
                """<$0 {...($1 !== undefined ? {fallback: $1} : {})}>{$2}</$0>"""
        )

    /// SuspenseList for coordinating multiple Suspense boundaries.
    static member SuspenseList (?revealOrder: string, ?tail: string) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidSuspenseList, revealOrder, tail, c)
                """<$0 {...($1 !== undefined ? {revealOrder: $1} : {})} {...($2 !== undefined ? {tail: $2} : {})}>{$3}</$0>"""
        )

    /// Dynamically render different components based on an accessor.
    /// Useful for polymorphic component rendering where the component type changes.
    ///
    /// Usage:
    ///   let component', setComponent = Solid.createSignal<JSX.ElementType>(DivComponent)
    ///   Solid.Dynamic(component = component') {}
    ///
    ///   // Or with props:
    ///   Solid.Dynamic(component = component', props = {| className = "my-class" |})
    static member Dynamic (``component``: Accessor<JSX.ElementType>, ?props: obj) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidDynamic, ``component``, props, c)
                """<$0 component={$1()} {...($2 !== undefined ? $2 : {})}>{$3}</$0>"""
        )

    /// Dynamically render a component with explicit element (no accessor).
    /// For cases where the component type is known statically.
    static member DynamicWith (``component``: JSX.ElementType, ?props: obj) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidDynamic, ``component``, props, c)
                """<$0 component={$1} {...($2 !== undefined ? $2 : {})}>{$3}</$0>"""
        )

    // ========================================================================
    // RENDERING
    // ========================================================================

    /// Render a Solid app to a DOM element
    [<ImportMember("solid-js/web")>]
    static member render (f: unit -> JSX.Element, el: Browser.Types.Element) : unit = jsNative

    /// Render and return a dispose function
    static member renderDisposable (f: unit -> JSX.Element, el: Browser.Types.Element) : IDisposable =
        let disp: unit -> unit = !!Solid.render(f, el)
        { new IDisposable with member _.Dispose() = disp() }

    // ========================================================================
    // LAZY LOADING
    // ========================================================================

    /// Lazy load a component
    [<Import("lazy", "solid-js"); JS.RemoveSurroundingArgs>]
    static member ``lazy``<'T> (import: unit -> JS.Promise<'T>) : JSX.Element = jsNative

    /// Create a lazy component from a dynamic import
    static member inline lazyImport (com: JSX.ElementType) : JSX.Element =
        Solid.``lazy``(fun () ->
            (importValueDynamic com).``then``(fun x ->
                createObj ["default" ==> x]))

    // ========================================================================
    // SSR/RENDERING
    // ========================================================================

    /// Synchronous server-side rendering to string.
    /// Use for simple SSR without Suspense.
    [<ImportMember("solid-js/web")>]
    static member renderToString (fn: unit -> JSX.Element) : string = jsNative

    /// Async server-side rendering with Suspense support.
    /// Waits for all Suspense boundaries to resolve.
    [<ImportMember("solid-js/web")>]
    static member renderToStringAsync (fn: unit -> JSX.Element) : JS.Promise<string> = jsNative

    /// Streaming server-side rendering for large pages.
    /// Returns a readable stream.
    [<ImportMember("solid-js/web")>]
    static member renderToStream (fn: unit -> JSX.Element) : obj = jsNative

    // ========================================================================
    // HYDRATION
    // ========================================================================

    /// Client-side hydration of SSR content.
    /// Attaches reactivity to server-rendered HTML.
    [<ImportMember("solid-js/web")>]
    static member hydrate (fn: unit -> JSX.Element, element: Browser.Types.Element) : (unit -> unit) = jsNative

    /// Generates the script tag for hydration data.
    /// Include this in SSR output for client hydration.
    [<ImportMember("solid-js/web")>]
    static member hydrationScript () : string = jsNative

    /// Boolean indicating if running on server (true) or client (false).
    /// Use for conditional SSR/client code.
    [<ImportMember("solid-js/web")>]
    static member isServer : bool = jsNative

    // ========================================================================
    // TRANSITIONS
    // ========================================================================

    /// Marks updates as low-priority transitions.
    /// Prevents UI blocking during expensive updates.
    ///
    /// Usage:
    ///   Solid.startTransition(fun () ->
    ///       setLargeData(computeExpensiveData())
    ///   )
    [<ImportMember("solid-js")>]
    static member startTransition (fn: unit -> unit) : unit = jsNative

    /// Returns transition state and start function.
    /// The accessor returns true when a transition is pending.
    ///
    /// Usage:
    ///   let isPending, start = Solid.useTransition()
    ///   start(fun () -> setData(newData))
    ///   Solid.Show(``when`` = isPending) { Html.span () { "Loading..." } }
    [<ImportMember("solid-js")>]
    static member useTransition () : Accessor<bool> * ((unit -> unit) -> unit) = jsNative

