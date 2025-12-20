/// Solid.js resource primitives (caching, retrying, aborting)
///
/// Bindings for @solid-primitives/resource
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/resource
namespace TakinProfit.Solid.Primitives.Resource

open Browser.Types
open Fable.Core
open Fable.Core.JsInterop
open Fetch
open TakinProfit.Solid

// =============================================================================
// Type Definitions
// =============================================================================

/// Options for makeAbortable/createAbortable
type AbortableOptions =
    {
        /// Time in milliseconds after which the fetcher aborts automatically
        timeout: int option
        /// If true, calling signal() will NOT auto-abort a previous request
        noAutoAbort: bool option
    }

/// Helper to create AbortableOptions
module AbortableOptions =
    let create (timeout: int option) (noAutoAbort: bool option) : AbortableOptions =
        { timeout = timeout; noAutoAbort = noAutoAbort }

    let withTimeout (timeout: int) : AbortableOptions =
        { timeout = Some timeout; noAutoAbort = None }

    let noAutoAbort () : AbortableOptions =
        { timeout = None; noAutoAbort = Some true }

    let empty : AbortableOptions =
        { timeout = None; noAutoAbort = None }

/// Cache entry type returned from makeCache
[<AllowNullLiteral>]
type CacheEntry<'T, 'S> =
    /// The source/key that was used for this request
    abstract source: 'S with get
    /// The cached data
    abstract data: 'T with get
    /// Timestamp when this entry expires
    abstract ts: float with get

/// Options for makeCache
type CacheOptions<'T, 'S> =
    {
        /// Custom expiry time in ms
        expires: int option
        /// Storage (like localStorage) to persist the cache
        storage: Storage option
        /// Key to use when storing in storage
        storageKey: string option
        /// Function to hash the source into a cache key
        sourceHash: ('S -> string) option
    }

/// Helper to create CacheOptions
module CacheOptions =
    let create<'T, 'S>
        (expires: int option)
        (storage: Storage option)
        (storageKey: string option)
        (sourceHash: ('S -> string) option)
        : CacheOptions<'T, 'S> =
        {
            expires = expires
            storage = storage
            storageKey = storageKey
            sourceHash = sourceHash
        }

    let withLocalStorage<'T, 'S> (storageKey: string) (expires: int) : CacheOptions<'T, 'S> =
        {
            expires = Some expires
            storage = Some Browser.Dom.window.localStorage
            storageKey = Some storageKey
            sourceHash = None
        }

    let empty<'T, 'S> : CacheOptions<'T, 'S> =
        { expires = None; storage = None; storageKey = None; sourceHash = None }

/// Options for makeRetrying
type RetryOptions =
    {
        /// Number of milliseconds to wait before retrying (default: 5000)
        delay: int option
        /// Number of times to retry before throwing (default: 3)
        retries: int option
    }

/// Helper to create RetryOptions
module RetryOptions =
    let create (delay: int option) (retries: int option) : RetryOptions =
        { delay = delay; retries = retries }

    let withRetries (retries: int) : RetryOptions =
        { delay = None; retries = Some retries }

    let withDelay (delay: int) : RetryOptions =
        { delay = Some delay; retries = None }

    let withBoth (delay: int) (retries: int) : RetryOptions =
        { delay = Some delay; retries = Some retries }

    let empty : RetryOptions =
        { delay = None; retries = None }

/// Invalidate callback type returned from makeCache
[<AllowNullLiteral>]
type InvalidateCallback<'S> =
    /// Invalidate a specific source/key
    [<Emit("$0($1)")>]
    abstract Invoke: source: 'S -> unit
    /// Invalidate the default source (true)
    [<Emit("$0()")>]
    abstract Invoke: unit -> unit
    /// Invalidate all cached entries
    abstract all: unit -> unit

/// Filter function to filter out abort errors
type AbortErrorFilter = exn -> unit

/// Resource fetcher function type
type ResourceFetcher<'S, 'T> = 'S -> JS.Promise<'T>

// =============================================================================
// makeAbortable / createAbortable
// =============================================================================

[<AutoOpen>]
module Abortable =

    /// Creates and handles an AbortSignal for abortable fetchers.
    /// Returns [signal, abort, filterAbortError].
    ///
    /// - `signal()` returns an AbortSignal; if noAutoAbort is false, also aborts previous signal
    /// - `abort(reason)` manually aborts the current signal with optional reason
    /// - `filterAbortError` can be used to filter out AbortError exceptions
    ///
    /// @param options - Configuration for abort behavior
    /// @returns Tuple of (signal accessor, abort function, filter function)
    ///
    /// Usage:
    ///   let signal, abort, filterErrors = makeAbortable (AbortableOptions.withTimeout 10000)
    ///   let fetcher url =
    ///       Fetch.fetch url [RequestProperties.Signal (signal())]
    ///       |> Promise.bind (fun r -> r.json())
    [<Import("makeAbortable", "@solid-primitives/resource")>]
    let makeAbortable (options: AbortableOptions) : (unit -> AbortSignal) * (string option -> unit) * AbortErrorFilter = jsNative

    /// makeAbortable with no options (uses defaults)
    [<Import("makeAbortable", "@solid-primitives/resource")>]
    let makeAbortableDefault () : (unit -> AbortSignal) * (string option -> unit) * AbortErrorFilter = jsNative

    /// Creates an AbortSignal with automatic cleanup on reactive scope disposal.
    /// Same as makeAbortable but aborts automatically when the scope is disposed.
    ///
    /// Only use within a reactive scope (inside createRoot, createEffect, etc.)
    ///
    /// @param options - Configuration for abort behavior
    /// @returns Tuple of (signal accessor, abort function, filter function)
    [<Import("createAbortable", "@solid-primitives/resource")>]
    let createAbortable (options: AbortableOptions) : (unit -> AbortSignal) * (unit -> unit) * AbortErrorFilter = jsNative

    /// createAbortable with no options
    [<Import("createAbortable", "@solid-primitives/resource")>]
    let createAbortableDefault () : (unit -> AbortSignal) * (unit -> unit) * AbortErrorFilter = jsNative

// =============================================================================
// makeCache
// =============================================================================

[<AutoOpen>]
module Cache =

    /// Creates a caching fetcher that wraps an existing fetcher.
    /// Returns [cachedFetcher, invalidate, expired].
    ///
    /// - `cachedFetcher` - The wrapped fetcher that uses the cache
    /// - `invalidate(source)` - Invalidate a specific cache entry
    /// - `invalidate.all()` - Invalidate all cache entries
    /// - `expired` - Accessor to the last automatically expired entry
    ///
    /// @param fetcher - The original fetcher to wrap
    /// @param options - Cache configuration
    /// @returns Tuple of (cached fetcher, invalidate callback, expired accessor)
    ///
    /// Usage:
    ///   let originalFetcher url = Fetch.fetch url |> Promise.bind (fun r -> r.json())
    ///   let cachedFetcher, invalidate, expired =
    ///       makeCache originalFetcher (CacheOptions.withLocalStorage "my-cache" 300000)
    ///
    ///   // Use with createResource
    ///   let data, actions = Solid.createResource(url, cachedFetcher)
    ///
    ///   // Invalidate specific entry
    ///   invalidate.Invoke("https://api.example.com/data")
    ///
    ///   // Invalidate all
    ///   invalidate.all()
    [<Import("makeCache", "@solid-primitives/resource")>]
    let makeCache<'S, 'T>
        (fetcher: ResourceFetcher<'S, 'T>)
        (options: CacheOptions<'T, 'S>)
        : ResourceFetcher<'S, 'T> * InvalidateCallback<'S> * Accessor<CacheEntry<'T, 'S> option> = jsNative

    /// makeCache without options (uses global cache with defaults)
    [<Import("makeCache", "@solid-primitives/resource")>]
    let makeCacheSimple<'S, 'T>
        (fetcher: ResourceFetcher<'S, 'T>)
        : ResourceFetcher<'S, 'T> * InvalidateCallback<'S> * Accessor<CacheEntry<'T, 'S> option> = jsNative

    /// The global cache object used by makeCache when no custom cache is provided
    [<Import("cache", "@solid-primitives/resource")>]
    let globalCache: obj = jsNative

    /// Default serializer function used for hashing sources
    [<Import("serializer", "@solid-primitives/resource")>]
    let serializer: obj -> string = jsNative

// =============================================================================
// makeRetrying
// =============================================================================

[<AutoOpen>]
module Retrying =

    /// Creates a fetcher that retries multiple times in case of errors.
    ///
    /// @param fetcher - The original fetcher to wrap
    /// @param options - Retry configuration (delay, retries)
    /// @returns A wrapped fetcher that retries on error
    ///
    /// Usage:
    ///   let fetcher = makeRetrying (fun url -> Fetch.fetch url |> Promise.bind (fun r -> r.json()))
    ///                               (RetryOptions.withBoth 500 5)
    ///
    ///   let data, actions = Solid.createResource(url, fetcher)
    [<Import("makeRetrying", "@solid-primitives/resource")>]
    let makeRetrying<'S, 'T>
        (fetcher: ResourceFetcher<'S, 'T>)
        (options: RetryOptions)
        : ResourceFetcher<'S, 'T> = jsNative

    /// makeRetrying with default options (3 retries, 5s delay)
    [<Import("makeRetrying", "@solid-primitives/resource")>]
    let makeRetryingSimple<'S, 'T>
        (fetcher: ResourceFetcher<'S, 'T>)
        : ResourceFetcher<'S, 'T> = jsNative

// =============================================================================
// createAggregated
// =============================================================================

[<AutoOpen>]
module Aggregated =

    /// Aggregates the output of a resource over time.
    ///
    /// Aggregation behavior:
    /// - null will not overwrite undefined
    /// - If previous value is an Array, incoming values will be appended
    /// - If any values are Objects, current is shallow-merged into previous
    /// - If previous value is a string, more string data will be appended
    /// - Otherwise the incoming data is put into an array
    ///
    /// Objects and Arrays are re-created on each operation (immutable),
    /// so <For> should work fine with the result.
    ///
    /// @param resource - The resource accessor to aggregate
    /// @returns Accessor to the aggregated value
    ///
    /// Usage:
    ///   let currentPage, _ = Solid.createResource(pageNum, fetchPage)
    ///   let allPages = createAggregated currentPage
    ///   // allPages() will contain all fetched pages as they arrive
    [<Import("createAggregated", "@solid-primitives/resource")>]
    let createAggregated<'T> (resource: Accessor<'T>) : Accessor<'T> = jsNative

    /// createAggregated with initial value
    [<Import("createAggregated", "@solid-primitives/resource")>]
    let createAggregatedWithInit<'T, 'I> (resource: Accessor<'T>) (initialValue: 'I) : Accessor<obj> = jsNative

// =============================================================================
// createDeepSignal
// =============================================================================

[<AutoOpen>]
module DeepSignal =

    /// Creates a store-based signal for fine-grained resource reactivity.
    ///
    /// Pass this to createResource's storage option to enable fine-grained
    /// reactivity on resource contents. This allows subscribing to nested
    /// properties without re-rendering when other properties change.
    ///
    /// @returns A signal-like storage function for createResource
    ///
    /// Usage:
    ///   // This adds fine-grained reactivity to the contents of data():
    ///   let data, actions = Solid.createResourceWithStorage fetcher createDeepSignal
    ///
    ///   // Now you can subscribe to nested paths without full re-renders
    ///   Solid.createEffect(fun () ->
    ///       let name = data()?name  // Only re-runs when .name changes
    ///       console.log("Name changed:", name)
    ///   )
    ///
    /// Warning: If your resource uses deep signal, you cannot rely on reactive
    /// changes to the base signal. If combining with createAggregated, you'll
    /// need to use deepTrack or read a reactive part that changes every time.
    [<Import("createDeepSignal", "@solid-primitives/resource")>]
    let createDeepSignal<'T> () : Accessor<'T> * Setter<'T> = jsNative

    /// createDeepSignal with initial value
    [<Import("createDeepSignal", "@solid-primitives/resource")>]
    let createDeepSignalWithInit<'T> (value: 'T) : Accessor<'T> * Setter<'T> = jsNative

// =============================================================================
// Utility Functions
// =============================================================================

[<AutoOpen>]
module ResourceHelpers =

    /// Combines makeAbortable with a fetcher function.
    /// Returns (fetcher, abort) where fetcher includes the signal automatically.
    let inline withAbort
        (timeout: int)
        (fetcher: AbortSignal -> 'S -> JS.Promise<'T>)
        : (('S -> JS.Promise<'T>) * (unit -> unit)) =
        let options = AbortableOptions.withTimeout timeout
        let signal, abort, _ = makeAbortable options
        let wrappedFetcher source = fetcher (signal()) source
        (wrappedFetcher, fun () -> abort None)

    /// Combines makeCache and makeRetrying for a robust fetcher.
    /// Returns (fetcher, invalidate, expired).
    let inline withCacheAndRetry<'S, 'T>
        (fetcher: ResourceFetcher<'S, 'T>)
        (cacheOptions: CacheOptions<'T, 'S>)
        (retryOptions: RetryOptions)
        : ResourceFetcher<'S, 'T> * InvalidateCallback<'S> * Accessor<CacheEntry<'T, 'S> option> =
        let retryingFetcher = makeRetrying fetcher retryOptions
        makeCache retryingFetcher cacheOptions
