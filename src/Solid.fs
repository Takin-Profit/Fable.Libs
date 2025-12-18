/// Solid.js bindings for control flow components and reactive primitives
/// This module provides idiomatic F# bindings that match the actual Solid.js API
/// and align with the computation expression pattern used by Ion components.
namespace TakinProfit.Fable.Solid.Ionic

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

    [<Import("Portal", "solid-js/web")>]
    let solidPortal: obj = jsNative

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
    /// Usage:
    ///   Solid.For(each = items) { fun item getIndex ->  // Note: items, NOT items()
    ///       Ion.li () { $"{getIndex()}: {item.name}" }
    ///   }
    static member For (each: Accessor<'T[]>, children: 'T -> Accessor<int> -> JSX.Element, ?fallback: JSX.Element) : JSX.Element =
        emitJsExpr (solidFor, each, children, fallback) 
            """<$0 each={$1()} {...($3 !== undefined ? {fallback: $3} : {})}>{$2}</$0>"""

    /// Iterate over an array with automatic keying by index.
    /// Children receive (itemAccessor, index).
    /// Use when items may change but indices are stable.
    /// IMPORTANT: Pass the accessor function, not its result!
    /// 
    /// Usage:
    ///   Solid.Index(each = items) { fun getItem index ->  // Note: items, NOT items()
    ///       Ion.li () { $"{index}: {getItem().name}" }
    ///   }
    static member Index (each: Accessor<'T[]>, children: Accessor<'T> -> int -> JSX.Element, ?fallback: JSX.Element) : JSX.Element =
        emitJsExpr (solidIndex, each, children, fallback) 
            """<$0 each={$1()} {...($3 !== undefined ? {fallback: $3} : {})}>{$2}</$0>"""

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
