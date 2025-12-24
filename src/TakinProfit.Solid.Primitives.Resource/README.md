<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Resource" alt="Solid Primitives Resource">
</p>

# @solid-primitives/resource

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/resource?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/resource)
[![version](https://img.shields.io/npm/v/@solid-primitives/resource?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/resource)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-0.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Collection of composable primitives to augment `createResource`.

- [`createAggregated`](#createaggregated) - Wraps resource to aggregate data instead of overwriting it
- [`createDeepSignal`](#createdeepsignal) - Provides fine-grained signal for resource storage option
- [`makeAbortable`](#makeabortable) - Sets up AbortSignal with auto-abort on re-fetch or timeout
- [`createAbortable`](#createabortable) - Like `makeAbortable` but with automatic abort on cleanup
- [`makeCache`](#makecache) - Wraps fetcher to cache responses for a certain amount of time
- [`makeRetrying`](#makeretrying) - Wraps fetcher to retry requests after a delay

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Resource
femto --resolve
```

## Types

### AbortableOptions

Options for makeAbortable/createAbortable.

```fsharp
type AbortableOptions = {
    timeout: int option
    noAutoAbort: bool option
}
```

Helper module:

```fsharp
module AbortableOptions =
    let create (timeout: int option) (noAutoAbort: bool option) : AbortableOptions
    let withTimeout (timeout: int) : AbortableOptions
    let noAutoAbort () : AbortableOptions
    let empty : AbortableOptions
```

### CacheOptions

Options for makeCache.

```fsharp
type CacheOptions<'T, 'S> = {
    expires: int option
    storage: Storage option
    storageKey: string option
    sourceHash: ('S -> string) option
}
```

Helper module:

```fsharp
module CacheOptions =
    let create<'T, 'S> (expires: int option) (storage: Storage option) (storageKey: string option) (sourceHash: ('S -> string) option) : CacheOptions<'T, 'S>
    let withLocalStorage<'T, 'S> (storageKey: string) (expires: int) : CacheOptions<'T, 'S>
    let empty<'T, 'S> : CacheOptions<'T, 'S>
```

### RetryOptions

Options for makeRetrying.

```fsharp
type RetryOptions = {
    delay: int option
    retries: int option
}
```

Helper module:

```fsharp
module RetryOptions =
    let create (delay: int option) (retries: int option) : RetryOptions
    let withRetries (retries: int) : RetryOptions
    let withDelay (delay: int) : RetryOptions
    let withBoth (delay: int) (retries: int) : RetryOptions
    let empty : RetryOptions
```

### CacheEntry

Cache entry type returned from makeCache.

```fsharp
[<AllowNullLiteral>]
type CacheEntry<'T, 'S> = {
    abstract source: 'S with get
    abstract data: 'T with get
    abstract ts: float with get
}
```

### InvalidateCallback

Invalidate callback type returned from makeCache.

```fsharp
[<AllowNullLiteral>]
type InvalidateCallback<'S> = {
    abstract Invoke: source: 'S -> unit
    abstract Invoke: unit -> unit
    abstract all: unit -> unit
}
```

### ResourceFetcher

Resource fetcher function type.

```fsharp
type ResourceFetcher<'S, 'T> = 'S -> JS.Promise<'T>
```

## API

### makeAbortable

Creates and handles an AbortSignal for abortable fetchers. Returns tuple of `(signal, abort, filterErrors)`.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let signal, abort, filterErrors = makeAbortable (AbortableOptions.withTimeout 10000)

let fetcher url =
    promise {
        let! response = Fetch.fetch url [RequestProperties.Signal (signal())]
        return! response.json()
    } |> filterErrors

let data = Solid.createResource "https://api.example.com/data" fetcher
```

**Type signatures:**
```fsharp
let makeAbortable (options: AbortableOptions) : (unit -> AbortSignal) * (string option -> unit) * AbortErrorFilter
let makeAbortableDefault () : (unit -> AbortSignal) * (string option -> unit) * AbortErrorFilter
```

### createAbortable

Creates an AbortSignal with automatic cleanup on reactive scope disposal. Same as `makeAbortable` but aborts automatically when scope is disposed.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let CreateAbortableExample () =
    let data, _, refetch =
        Solid.createResourceWithStorage
            "https://api.example.com/data"
            (fun url _ ->
                promise {
                    let! response = Fetch.fetch url [RequestProperties.Signal (createAbortableDefault() |> fun3)]
                    return! response.json()
                }
            )
            createAbortableDefault
```

**Type signatures:**
```fsharp
let createAbortable (options: AbortableOptions) : (unit -> AbortSignal) * (unit -> unit) * AbortErrorFilter
let createAbortableDefault () : (unit -> AbortSignal) * (unit -> unit) * AbortErrorFilter
```

### makeCache

Creates a caching fetcher that wraps an existing fetcher. Returns tuple of `(cachedFetcher, invalidate, expired)`.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let fetcher url =
    promise {
        let! response = Fetch.fetch url
        return! response.json()
    }

let cachedFetcher, invalidate, expired =
    makeCache fetcher (CacheOptions.withLocalStorage "my-cache" 300000)

let data, actions = Solid.createResource "https://api.example.com/data" cachedFetcher

// Invalidate specific entry
invalidate.Invoke("https://api.example.com/data")

// Invalidate all
invalidate.all()

// Check last expired entry
match expired() with
| Some entry -> printfn "Last expired: %A" entry.data
| None -> ()
```

**Type signatures:**
```fsharp
let makeCache<'S, 'T> (fetcher: ResourceFetcher<'S, 'T>) (options: CacheOptions<'T, 'S>) : ResourceFetcher<'S, 'T> * InvalidateCallback<'S> * Accessor<CacheEntry<'T, 'S> option>
let makeCacheSimple<'S, 'T> (fetcher: ResourceFetcher<'S, 'T>) : ResourceFetcher<'S, 'T> * InvalidateCallback<'S> * Accessor<CacheEntry<'T, 'S> option>
```

### makeRetrying

Creates a fetcher that retries multiple times in case of errors.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let baseFetcher url =
    promise {
        let! response = Fetch.fetch url
        return! response.json()
    }

let retryingFetcher =
    makeRetrying baseFetcher (RetryOptions.withBoth 500 5)

let data = Solid.createResource "https://api.example.com/data" retryingFetcher
```

**Type signatures:**
```fsharp
let makeRetrying<'S, 'T> (fetcher: ResourceFetcher<'S, 'T>) (options: RetryOptions) : ResourceFetcher<'S, 'T>
let makeRetryingSimple<'S, 'T> (fetcher: ResourceFetcher<'S, 'T>) : ResourceFetcher<'S, 'T>
```

### createAggregated

Aggregates output of a resource over time.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let currentPage, _ = Solid.createResource "https://api.example.com/page/1" fetcher
let allPages = createAggregated currentPage

// allPages() will contain all fetched pages as they arrive
// Arrays are appended, objects are shallow-merged, strings are concatenated
```

**Type signatures:**
```fsharp
let createAggregated<'T> (resource: Accessor<'T>) : Accessor<'T>
let createAggregatedWithInit<'T, 'I> (resource: Accessor<'T>) (initialValue: 'I) : Accessor<obj>
```

### createDeepSignal

Creates a store-based signal for fine-grained resource reactivity.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let data, _, _ =
    Solid.createResourceWithStorage
        "https://api.example.com/data"
        (fun url _ -> Fetch.fetch url)
        createDeepSignal

// Now you can subscribe to nested properties without full re-renders
Solid.createEffect (fun () ->
    let name = data()?["name"]
    printfn "Name changed: %A" name
)
```

**Type signatures:**
```fsharp
let createDeepSignal<'T> () : Accessor<'T> * Setter<'T>
let createDeepSignalWithInit<'T> (value: 'T) : Accessor<'T> * Setter<'T>
```

### globalCache

The global cache object used by makeCache when no custom cache is provided.

**Type signature:**
```fsharp
let globalCache: obj
```

### serializer

Default serializer function used for hashing sources.

**Type signature:**
```fsharp
let serializer: obj -> string
```

## Helper Functions

### withAbort

Combines makeAbortable with a fetcher function. Returns `(fetcher, abort)` where fetcher includes signal automatically.

```fsharp
let fetcher, abort = withAbort 10000 (fun signal url ->
    promise {
        let! response = Fetch.fetch url [RequestProperties.Signal signal]
        return! response.json()
    }
)
```

**Type signature:**
```fsharp
let inline withAbort (timeout: int) (fetcher: AbortSignal -> 'S -> JS.Promise<'T>) : ('S -> JS.Promise<'T>) * (unit -> unit)
```

### withCacheAndRetry

Combines makeCache and makeRetrying for a robust fetcher.

```fsharp
let fetcher, invalidate, expired =
    withCacheAndRetry
        (fun url -> promise { return! Fetch.fetch url })
        (CacheOptions.withLocalStorage "api-cache" 300000)
        (RetryOptions.withBoth 500 3)
```

**Type signature:**
```fsharp
let inline withCacheAndRetry<'S, 'T> (fetcher: ResourceFetcher<'S, 'T>) (cacheOptions: CacheOptions<'T, 'S>) (retryOptions: RetryOptions) : ResourceFetcher<'S, 'T> * InvalidateCallback<'S> * Accessor<CacheEntry<'T, 'S> option>
```

## Real-World Examples

### Cached Resource with Retry

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let CachedDataExample () =
    let fetcher url =
        promise {
                let! response = Fetch.fetch url
                return! response.json()
        }

    let cachedFetcher, invalidate, _ =
        makeCache fetcher (CacheOptions.withLocalStorage "data-cache" 60000)

    let retryingFetcher =
        makeRetrying cachedFetcher (RetryOptions.withBoth 2000 3)

    let url, setUrl = Solid.createSignal "https://api.example.com/data"
    let data, actions = Solid.createResource url retryingFetcher

    Html.div () {
        Html.button (onClick = fun _ -> invalidate.all()) {
            "Clear Cache"
        }

        Html.button (onClick = fun _ -> setUrl "https://api.example.com/data?refresh=true") {
            "Refresh"
        }

        match data.state with
        | ResourceState.Loading -> Html.p () { "Loading..." }
        | ResourceState.Ready ->
            match data.latest with
            | Some json ->
                Html.pre () {
                    sprintf "%A" json
                }
            | None -> Html.p () { "No data" }
        | ResourceState.Error ->
            Html.p (class' = "error") {
                sprintf "Error: %A" data.error
            }
    }
```

### Abortable Fetch

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let AbortableExample () =
    let signal, abort, filterErrors = makeAbortable (AbortableOptions.withTimeout 10000)

    let fetcher url =
        promise {
                let! response = Fetch.fetch url [RequestProperties.Signal (signal())]
                return! response.json()
        } |> filterErrors

    let url, setUrl = Solid.createSignal "https://api.example.com/data"
    let data, actions = Solid.createResource url fetcher

    Html.div () {
        Html.button (onClick = fun _ -> abort (Some "Cancelled by user")) {
            "Cancel Request"
        }

        match data.state with
        | ResourceState.Loading -> Html.p () { "Loading..." }
        | ResourceState.Ready ->
            match data.latest with
            | Some json -> Html.p () { sprintf "%A" json }
            | None -> Html.p () { "No data" }
        | ResourceState.Error ->
            Html.p (class' = "error") {
                sprintf "Error: %A" data.error
            }
    }
```

### Deep Signal for Fine-Grained Reactivity

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let DeepSignalExample () =
    let data, _, _ =
        Solid.createResourceWithStorage
                "https://api.example.com/user"
                (fun url _ -> Fetch.fetch url)
                createDeepSignal

    let name = Solid.createMemo (fun () -> data()?["name"])
    let email = Solid.createMemo (fun () -> data()?["email"])

    Html.div () {
        Html.h2 () {
            match name() with
            | Some n -> n
            | None -> "Loading name..."
        }

        Html.p () {
            match email() with
            | Some e -> e
            | None -> "Loading email..."
        }

        // Only re-renders when name changes, not when email changes
        Html.p (class' = "name-display") {
            name() |> Option.defaultValue ""
        }
    }
```

### Paginated Data with Aggregation

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

type PageData = {
    items: string array
    total: int
}

let PaginatedExample () =
    let pageNum, setPageNum = Solid.createSignal 1

    let fetchPage (page: int) =
        promise {
                let! response = Fetch.fetch (sprintf "https://api.example.com/data?page=%d" page)
                return! response.json()
        }

    let currentPage, _ = Solid.createResource pageNum fetchPage
    let allPages = createAggregated currentPage

    Html.div () {
        Html.button (onClick = fun _ -> setPageNum (pageNum() - 1), disabled = pageNum() = 1) {
            "Previous"
        }

        Html.span () {
            sprintf "Page %d" pageNum()
        }

        Html.button (onClick = fun _ -> setPageNum (pageNum() + 1)) {
            "Next"
        }

        match allPages() with
        | Some { items = items } ->
            Html.ul () {
                Solid.For (each = items, children = fun item _ ->
                    Html.li () { item }
                )
            }
        | None -> Html.p () { "Loading..." }
    }
```

### Resource with Cache Invalidation

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let CacheInvalidationExample () =
    let fetcher (key: string) =
        promise {
                printfn "Fetching: %s" key
                do! Fable.Core.JS.Async.Sleep 1000
                return sprintf "Data for %s (at %A)" key (System.DateTime.Now)
        }

    let cachedFetcher, invalidate, _ =
        makeCache fetcher (CacheOptions.withLocalStorage "example-cache" 30000)

    let key, setKey = Solid.createSignal "item1"
    let data, actions = Solid.createResource key cachedFetcher

    Html.div () {
        Html.input (
            value = key(),
            onChange = fun e -> setKey ((e.target :?> HTMLInputElement).value)
        ) {}

        Html.button (onClick = fun _ -> invalidate.Invoke(key())) {
            "Invalidate This Key"
        }

        Html.button (onClick = fun _ -> invalidate.all()) {
            "Invalidate All"
        }

        Html.hr () {}

        match data.state with
        | ResourceState.Loading -> Html.p () { "Loading..." }
        | ResourceState.Ready ->
            match data.latest with
            | Some d -> Html.p () { d }
            | None -> Html.p () { "No data" }
        | ResourceState.Error ->
            Html.p (class' = "error") {
                sprintf "Error: %A" data.error
            }
    }
```

### Retry with Exponential Backoff

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let RetryExample () =
    let mutable attemptCount = 0

    let fetcher url =
        promise {
                attemptCount <- attemptCount + 1
                printfn "Attempt %d for %s" attemptCount url

                let! response = Fetch.fetch url

                if response.status >= 500 then
                    failwith "Server error"

                return! response.json()
        }

    let retryingFetcher =
        makeRetrying fetcher (RetryOptions.withBoth 2000 3)

    let url, setUrl = Solid.createSignal "https://api.example.com/unstable-data"
    let data, actions = Solid.createResource url retryingFetcher

    Html.div () {
        match data.state with
        | ResourceState.Loading ->
            Html.p () { sprintf "Loading (attempt %d)..." attemptCount }
        | ResourceState.Ready ->
            match data.latest with
            | Some json ->
                Html.p (class' = "success") {
                    sprintf "Data loaded: %A" json
                }
            | None -> Html.p () { "No data" }
        | ResourceState.Error ->
            Html.p (class' = "error") {
                sprintf "Error after %d attempts: %A" attemptCount data.error
            }
    }
```

### Polling with Abort

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let PollingExample () =
    let signal, abort, _ = makeAbortableDefault ()

    let fetchData () =
        promise {
                let! response = Fetch.fetch "https://api.example.com/status" [RequestProperties.Signal (signal())]
                return! response.json()
        }

    let data, actions = Solid.createResourceWithStorage
                (fun () -> ())
                (fun () _ -> fetchData())
                (fun _ _ -> ())

    let intervalId =
        Browser.setInterval (fun () -> actions.refetch()) 5000

    Solid.onCleanup (fun () ->
        Browser.clearInterval intervalId
    )

    Html.div () {
        Html.button (onClick = fun _ -> abort (Some "Stopped")) {
            "Stop Polling"
        }

        match data.state with
        | ResourceState.Loading -> Html.p () { "Loading..." }
        | ResourceState.Ready ->
            match data.latest with
            | Some { status = s } -> Html.p () { sprintf "Status: %s" s }
            | Some json -> Html.p () { sprintf "%A" json }
            | None -> Html.p () { "No data" }
        | ResourceState.Error ->
            Html.p (class' = "error") {
                sprintf "Error: %A" data.error
            }
    }
```

### Resource Storage with Deep Signal

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

type User = {
    id: int
    name: string
    email: string
}

let DeepStorageExample () =
    let data, setter, _ =
        Solid.createResourceWithStorage
                "https://api.example.com/user"
                (fun url _ -> Fetch.fetch url)
                createDeepSignal

    let name = Solid.createMemo (fun () -> data()?["name"])
    let email = Solid.createMemo (fun () -> data()?["email"])

    let updateName newName =
        match data() with
        | Some user ->
            setter (fun _ -> {| user with name = newName |})
        | None -> ()

    Html.div () {
        Html.input (
            placeholder = "New name",
            onChange = fun e -> updateName ((e.target :?> HTMLInputElement).value)
        ) {}

        Html.h2 () { name() |> Option.defaultValue "Loading..." }
        Html.p () { email() |> Option.defaultValue "Loading..." }
    }
```

### Combined Cache and Retry

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let CombinedExample () =
    let baseFetcher url =
        promise {
                printfn "Fetching: %s" url
                let! response = Fetch.fetch url
                return! response.json()
        }

    let cachedFetcher, invalidate, _ =
        makeCache baseFetcher (CacheOptions.withLocalStorage "robust-cache" 60000)

    let robustFetcher =
        makeRetrying cachedFetcher (RetryOptions.withBoth 3000 5)

    let url, setUrl = Solid.createSignal "https://api.example.com/data"
    let data, actions = Solid.createResource url robustFetcher

    Html.div () {
        Html.button (onClick = fun _ -> actions.refetch()) {
            "Refetch"
        }

        Html.button (onClick = fun _ -> invalidate.all()) {
            "Clear Cache"
        }

        match data.state with
        | ResourceState.Loading -> Html.p () { "Loading..." }
        | ResourceState.Ready ->
            match data.latest with
            | Some json ->
                Html.div (class' = "success") {
                    Html.p () { "Data loaded successfully" }
                    Html.pre () { sprintf "%A" json }
                }
            | None -> Html.p () { "No data" }
        | ResourceState.Error ->
            Html.p (class' = "error") {
                sprintf "Error: %A" data.error
            }
    }
```

### Aggregated Chat Messages

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

type Message = {
    id: int
    text: string
    timestamp: System.DateTime
}

let ChatAggregationExample () =
    let fetchMessages () =
        promise {
                // Simulate API returning messages
                let timestamp = System.DateTime.Now
                return [|
                    {| id = 1; text = "Hello"; timestamp = timestamp |}
                    {| id = 2; text = "World"; timestamp = timestamp.AddSeconds 1.0) |}
                |]
        }

    let page, setPage = Solid.createSignal 1)
    let messages, _ = Solid.createResource page (fun _ -> fetchMessages())
    let allMessages = createAggregatedWithInit messages [||]

    Html.div () {
        Html.button (onClick = fun _ -> setPage (page() + 1)) {
            "Load More Messages"
        }

        Html.div (class' = "chat") {
            Solid.For (each = allMessages(), children = fun msg _ ->
                Html.div (class' = "message") {
                    Html.p () { msg.text }
                    Html.small () { sprintf "%A" msg.timestamp }
                }
            )
        }
    }
```

### Expired Cache Tracking

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource

let ExpiredCacheExample () =
    let fetcher (key: string) =
        promise {
                printfn "Fetching fresh: %s" key
                return {| data = sprintf "Value for %s" key; timestamp = System.DateTime.Now |}
        }

    let cachedFetcher, invalidate, expired =
        makeCache fetcher (CacheOptions.empty)

    let key, setKey = Solid.createSignal "item1"
    let data, _ = Solid.createResource key cachedFetcher

    Html.div () {
        Html.button (onClick = fun _ -> invalidate.Invoke(key())) {
            sprintf "Invalidate %s" key()
        }

        Html.hr () {}

        match expired() with
        | Some { source = s; ts = time } ->
            Html.p (class' = "expired") {
                sprintf "Last expired: %s at %A" s time
            }
        | None ->
            Html.p () { "No expired entries yet" }

        Html.hr () {}

        match data.state with
        | ResourceState.Loading -> Html.p () { "Loading..." }
        | ResourceState.Ready ->
            match data.latest with
            | Some { data = d } -> Html.p () { d }
            | None -> Html.p () { "No data" }
        | ResourceState.Error ->
            Html.p (class' = "error") {
                sprintf "Error: %A" data.error
            }
    }
```

## API Reference

### Main Functions

| Function | Type Signature |
|----------|---------------|
| `makeAbortable` | `AbortableOptions -> (unit -> AbortSignal) * (string option -> unit) * AbortErrorFilter` |
| `makeAbortableDefault` | `unit -> (unit -> AbortSignal) * (string option -> unit) * AbortErrorFilter` |
| `createAbortable` | `AbortableOptions -> (unit -> AbortSignal) * (unit -> unit) * AbortErrorFilter` |
| `createAbortableDefault` | `unit -> (unit -> AbortSignal) * (unit -> unit) * AbortErrorFilter` |
| `makeCache<'S, 'T>` | `ResourceFetcher<'S, 'T> -> CacheOptions<'T, 'S> -> ResourceFetcher<'S, 'T> * InvalidateCallback<'S> * Accessor<CacheEntry<'T, 'S> option>` |
| `makeCacheSimple<'S, 'T>` | `ResourceFetcher<'S, 'T> -> ResourceFetcher<'S, 'T> * InvalidateCallback<'S> * Accessor<CacheEntry<'T, 'S> option>` |
| `makeRetrying<'S, 'T>` | `ResourceFetcher<'S, 'T> -> RetryOptions -> ResourceFetcher<'S, 'T>` |
| `makeRetryingSimple<'S, 'T>` | `ResourceFetcher<'S, 'T> -> ResourceFetcher<'S, 'T>` |
| `createAggregated<'T>` | `Accessor<'T> -> Accessor<'T>` |
| `createAggregatedWithInit<'T, 'I>` | `Accessor<'T> -> 'I -> Accessor<obj>` |
| `createDeepSignal<'T>` | `unit -> Accessor<'T> * Setter<'T>` |
| `createDeepSignalWithInit<'T>` | `'T -> Accessor<'T> * Setter<'T>` |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `withAbort` | `int -> (AbortSignal -> 'S -> JS.Promise<'T>) -> ('S -> JS.Promise<'T>) * (unit -> unit)` |
| `withCacheAndRetry<'S, 'T>` | `ResourceFetcher<'S, 'T> -> CacheOptions<'T, 'S> -> RetryOptions -> ResourceFetcher<'S, 'T> * InvalidateCallback<'S> * Accessor<CacheEntry<'T, 'S> option>` |

### Globals

| Name | Type |
|------|--------|
| `globalCache` | `obj` |
| `serializer` | `obj -> string` |

### Options Helpers

| Module | Function | Type Signature |
|--------|----------|---------------|
| `AbortableOptions` | `create` | `int option -> bool option -> AbortableOptions` |
| `AbortableOptions` | `withTimeout` | `int -> AbortableOptions` |
| `AbortableOptions` | `noAutoAbort` | `unit -> AbortableOptions` |
| `AbortableOptions` | `empty` | `AbortableOptions` |
| `CacheOptions` | `create<'T, 'S>` | `int option -> Storage option -> string option -> ('S -> string) option -> CacheOptions<'T, 'S>` |
| `CacheOptions` | `withLocalStorage<'T, 'S>` | `string -> int -> CacheOptions<'T, 'S>` |
| `CacheOptions` | `empty<'T, 'S>` | `CacheOptions<'T, 'S>` |
| `RetryOptions` | `create` | `int option -> int option -> RetryOptions` |
| `RetryOptions` | `withRetries` | `int -> RetryOptions` |
| `RetryOptions` | `withDelay` | `int -> RetryOptions` |
| `RetryOptions` | `withBoth` | `int -> int -> RetryOptions` |
| `RetryOptions` | `empty` | `RetryOptions` |

## Important Notes

### makeAbortable vs createAbortable

- `makeAbortable` - Manually abort, no auto-cleanup
- `createAbortable` - Automatically aborts on reactive scope disposal

### makeCache Storage

- Uses global cache by default
- Provide custom storage for persistence across reloads
- LocalStorage requires JSON-serializable data

### createAggregated Behavior

- `null` does not overwrite `undefined`
- Arrays: incoming values appended
- Objects: shallow merge
- Strings: concatenated
- Other: put into array

### createDeepSignal Warning

If resource uses deep signal, you cannot rely on reactive changes to base signal. Use with care when combining with `createAggregated`.

### Retry Delays

Default is 5000ms (5 seconds) between retries
Default is 3 retries before throwing error

## Demo

https://primitives.solidjs.community/playground/resource/

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
