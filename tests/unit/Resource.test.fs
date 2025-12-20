/// Tests for Solid.js resource primitives
module TakinProfit.Solid.Primitives.Resource.Tests

open Browser.Dom
open Fable.Core
open Fable.Core.JsInterop
open Fetch
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Resource
open TakinProfit.Vitest

// =============================================================================
// AbortableOptions Tests
// =============================================================================

describe "AbortableOptions" (fun () ->

    it "create sets timeout and noAutoAbort" (fun () ->
        let opts = AbortableOptions.create (Some 5000) (Some true)
        expect(opts.timeout).toEqual (Some 5000)
        expect(opts.noAutoAbort).toEqual (Some true)
    )

    it "withTimeout creates options with timeout only" (fun () ->
        let opts = AbortableOptions.withTimeout 10000
        expect(opts.timeout).toEqual (Some 10000)
        expect(opts.noAutoAbort).toEqual None
    )

    it "noAutoAbort creates options with noAutoAbort true" (fun () ->
        let opts = AbortableOptions.noAutoAbort()
        expect(opts.timeout).toEqual None
        expect(opts.noAutoAbort).toEqual (Some true)
    )

    it "empty creates default options" (fun () ->
        let opts = AbortableOptions.empty
        expect(opts.timeout).toEqual None
        expect(opts.noAutoAbort).toEqual None
    )
)

// =============================================================================
// CacheOptions Tests
// =============================================================================

describe "CacheOptions" (fun () ->

    it "withLocalStorage creates options for localStorage" (fun () ->
        let opts = CacheOptions.withLocalStorage<obj, string> "test-key" 60000
        expect(opts.expires).toEqual (Some 60000)
        expect(opts.storageKey).toEqual (Some "test-key")
        expect(opts.storage.IsSome).toBe true
    )

    it "empty creates default options" (fun () ->
        let opts = CacheOptions.empty<obj, string>
        expect(opts.expires).toEqual None
        expect(opts.storage).toEqual None
        expect(opts.storageKey).toEqual None
    )
)

// =============================================================================
// RetryOptions Tests
// =============================================================================

describe "RetryOptions" (fun () ->

    it "withRetries sets retries only" (fun () ->
        let opts = RetryOptions.withRetries 5
        expect(opts.retries).toEqual (Some 5)
        expect(opts.delay).toEqual None
    )

    it "withDelay sets delay only" (fun () ->
        let opts = RetryOptions.withDelay 1000
        expect(opts.delay).toEqual (Some 1000)
        expect(opts.retries).toEqual None
    )

    it "withBoth sets both delay and retries" (fun () ->
        let opts = RetryOptions.withBoth 500 3
        expect(opts.delay).toEqual (Some 500)
        expect(opts.retries).toEqual (Some 3)
    )

    it "empty creates default options" (fun () ->
        let opts = RetryOptions.empty
        expect(opts.delay).toEqual None
        expect(opts.retries).toEqual None
    )
)

// =============================================================================
// makeAbortable Tests
// =============================================================================

describe "makeAbortable" (fun () ->

    it "returns signal, abort, and filterErrors functions" (fun () ->
        Solid.createRoot (fun _ ->
            let signal, abort, filterErrors = makeAbortable AbortableOptions.empty
            expect(signal).toBeDefined()
            expect(abort).toBeDefined()
            expect(filterErrors).toBeDefined()
        )
    )

    it "signal returns an AbortSignal" (fun () ->
        Solid.createRoot (fun _ ->
            let signal, abort, _ = makeAbortable AbortableOptions.empty
            let abortSig = signal()
            expect(abortSig).toBeDefined()
            expect(abortSig.aborted).toBe false
            abort None
        )
    )

    it "abort aborts the signal" (fun () ->
        Solid.createRoot (fun _ ->
            let signal, abort, _ = makeAbortable AbortableOptions.empty
            let abortSig = signal()
            expect(abortSig.aborted).toBe false
            abort (Some "test reason")
            expect(abortSig.aborted).toBe true
        )
    )
)

describe "makeAbortableDefault" (fun () ->

    it "works without options" (fun () ->
        Solid.createRoot (fun _ ->
            let signal, abort, filterErrors = makeAbortableDefault()
            expect(signal).toBeDefined()
            expect(abort).toBeDefined()
            expect(filterErrors).toBeDefined()
            let _abortSig = signal()
            abort None
        )
    )
)

// =============================================================================
// createAbortable Tests
// =============================================================================

describe "createAbortable" (fun () ->

    it "returns signal, abort, and filterErrors functions" (fun () ->
        Solid.createRoot (fun _ ->
            let signal, abort, filterErrors = createAbortable AbortableOptions.empty
            expect(signal).toBeDefined()
            expect(abort).toBeDefined()
            expect(filterErrors).toBeDefined()
        )
    )

    it "signal returns an AbortSignal" (fun () ->
        Solid.createRoot (fun _ ->
            let signal, _, _ = createAbortable AbortableOptions.empty
            let abortSig = signal()
            expect(abortSig).toBeDefined()
            expect(abortSig.aborted).toBe false
        )
    )
)

describe "createAbortableDefault" (fun () ->

    it "works without options" (fun () ->
        Solid.createRoot (fun _ ->
            let signal, abort, filterErrors = createAbortableDefault()
            expect(signal).toBeDefined()
            expect(abort).toBeDefined()
            expect(filterErrors).toBeDefined()
        )
    )
)

// =============================================================================
// makeCache Tests
// =============================================================================

describe "makeCacheSimple" (fun () ->

    it "returns wrapped fetcher, invalidate, and expired" (fun () ->
        Solid.createRoot (fun _ ->
            let originalFetcher (url: string) = Promise.create (fun resolve _ -> resolve {| data = url |})
            let cachedFetcher, invalidate, expired = makeCacheSimple originalFetcher

            expect(cachedFetcher).toBeDefined()
            expect(invalidate).toBeDefined()
            expect(invalidate.all).toBeDefined()
            expect(expired).toBeDefined()
        )
    )
)

describe "makeCache" (fun () ->

    it "accepts cache options" (fun () ->
        Solid.createRoot (fun _ ->
            let originalFetcher (url: string) = Promise.create (fun resolve _ -> resolve {| data = url |})
            let opts = CacheOptions.empty<{| data: string |}, string>
            let cachedFetcher, invalidate, _ = makeCache originalFetcher opts

            expect(cachedFetcher).toBeDefined()
            expect(invalidate).toBeDefined()
        )
    )
)

// =============================================================================
// makeRetrying Tests
// =============================================================================

describe "makeRetryingSimple" (fun () ->

    it "returns wrapped fetcher" (fun () ->
        Solid.createRoot (fun _ ->
            let originalFetcher (url: string) = Promise.create (fun resolve _ -> resolve {| data = url |})
            let retryingFetcher = makeRetryingSimple originalFetcher

            expect(retryingFetcher).toBeDefined()
        )
    )
)

describe "makeRetrying" (fun () ->

    it "accepts retry options" (fun () ->
        Solid.createRoot (fun _ ->
            let originalFetcher (url: string) = Promise.create (fun resolve _ -> resolve {| data = url |})
            let opts = RetryOptions.withBoth 100 2
            let retryingFetcher = makeRetrying originalFetcher opts

            expect(retryingFetcher).toBeDefined()
        )
    )
)

// =============================================================================
// createAggregated Tests
// =============================================================================

describe "createAggregated" (fun () ->

    it "returns an accessor" (fun () ->
        Solid.createRoot (fun _ ->
            let data, _ = Solid.createSignal "initial"
            let aggregated = createAggregated data

            expect(aggregated).toBeDefined()
        )
    )

    it "aggregates string values" (fun () ->
        Solid.createRoot (fun _ ->
            let data, setData = Solid.createSignal "Hello"
            let aggregated = createAggregated data

            // First access
            let result1 = aggregated()
            expect(result1).toBeDefined()

            setData "World"
        )
    )
)

describe "createAggregatedWithInit" (fun () ->

    it "uses initial value" (fun () ->
        Solid.createRoot (fun _ ->
            let data, _ = Solid.createSignal 42
            let aggregated = createAggregatedWithInit data [||]

            expect(aggregated).toBeDefined()
        )
    )
)

// =============================================================================
// createDeepSignal Tests
// =============================================================================

describe "createDeepSignal" (fun () ->

    it "returns getter and setter" (fun () ->
        Solid.createRoot (fun _ ->
            let getter, setter = createDeepSignal<{| name: string; age: int |}>()

            expect(getter).toBeDefined()
            expect(setter).toBeDefined()
        )
    )
)

describe "createDeepSignalWithInit" (fun () ->

    it "initializes with value" (fun () ->
        Solid.createRoot (fun _ ->
            let value = {| name = "John"; age = 30 |}
            let getter, setter = createDeepSignalWithInit value

            expect(getter).toBeDefined()
            expect(setter).toBeDefined()
        )
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "ResourceHelpers" (fun () ->

    it "withCacheAndRetry combines both" (fun () ->
        Solid.createRoot (fun _ ->
            let originalFetcher (url: string) = Promise.create (fun resolve _ -> resolve {| data = url |})
            let cacheOpts = CacheOptions.empty<{| data: string |}, string>
            let retryOpts = RetryOptions.withBoth 100 2

            let combinedFetcher, invalidate, expired =
                withCacheAndRetry originalFetcher cacheOpts retryOpts

            expect(combinedFetcher).toBeDefined()
            expect(invalidate).toBeDefined()
            expect(expired).toBeDefined()
        )
    )
)

// =============================================================================
// Global Exports Tests
// =============================================================================

describe "global exports" (fun () ->

    it "globalCache is defined" (fun () ->
        expect(globalCache).toBeDefined()
    )

    it "serializer is defined" (fun () ->
        expect(serializer).toBeDefined()
    )

    it "serializer can serialize objects" (fun () ->
        let result = serializer {| key = "value" |}
        expect(result).toBeDefined()
    )
)
