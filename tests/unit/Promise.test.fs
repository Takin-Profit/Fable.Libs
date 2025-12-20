/// Tests for Solid.js promise primitives
module TakinProfit.Solid.Primitives.Promise.Tests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise
open TakinProfit.Vitest

// =============================================================================
// promiseTimeout Tests
// =============================================================================

describe "promiseTimeout" (fun () ->

    it "is defined" (fun () ->
        expect(promiseTimeout).toBeDefined()
    )

    it "promiseTimeoutReject is defined" (fun () ->
        expect(promiseTimeoutReject).toBeDefined()
    )
)

// =============================================================================
// raceTimeout Tests
// =============================================================================

describe "raceTimeout" (fun () ->

    it "is defined" (fun () ->
        expect(raceTimeout).toBeDefined()
    )

    it "raceTimeoutReject is defined" (fun () ->
        expect(raceTimeoutReject).toBeDefined()
    )

    it "raceTimeoutMany is defined" (fun () ->
        expect(raceTimeoutMany).toBeDefined()
    )

    it "raceTimeoutManyReject is defined" (fun () ->
        expect(raceTimeoutManyReject).toBeDefined()
    )
)

// =============================================================================
// until Tests
// =============================================================================

describe "until" (fun () ->

    it "is defined" (fun () ->
        expect(until).toBeDefined()
    )

    it "returns promise with dispose method" (fun () ->
        Solid.createRoot (fun _ ->
            let count, _ = Solid.createSignal 0
            let promise = until (fun () -> count() > 5)
            expect(promise).toBeDefined()
            expect(promise.dispose).toBeDefined()
            // Clean up by disposing the promise
            promise.dispose()
        )
    )
)


// =============================================================================
// changed Tests
// =============================================================================

describe "changed" (fun () ->

    it "is defined" (fun () ->
        expect(changed).toBeDefined()
    )

    it "changedOnce is defined" (fun () ->
        expect(changedOnce).toBeDefined()
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "PromiseHelpers" (fun () ->

    it "delay is defined" (fun () ->
        expect(delay).toBeDefined()
    )

    it "waitFor is defined" (fun () ->
        expect(waitFor).toBeDefined()
    )

    it "untilWithTimeout is defined" (fun () ->
        expect(untilWithTimeout).toBeDefined()
    )

    it "untilWithTimeoutReject is defined" (fun () ->
        expect(untilWithTimeoutReject).toBeDefined()
    )
)
