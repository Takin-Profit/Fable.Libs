/// Tests for Solid.js timer primitives
module TakinProfit.Solid.Primitives.Timer.Tests

open Browser.Dom
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer
open TakinProfit.Vitest

// =============================================================================
// makeTimer Tests
// =============================================================================

describe "makeTimer" (fun () ->

    it "returns a clear function" (fun () ->
        Solid.createRoot (fun _ ->
            let clear = makeTimer (fun () -> ()) 1000 window?setTimeout
            expect(clear).toBeDefined()
            clear() // clean up immediately
        )
    )

    it "can be cleared immediately without error" (fun () ->
        Solid.createRoot (fun _ ->
            let clear = makeTimer (fun () -> ()) 1000 window?setInterval
            clear()
            expect(true).toBe true
        )
    )
)

describe "makeTimeout" (fun () ->

    it "creates a timeout timer" (fun () ->
        Solid.createRoot (fun _ ->
            let clear = makeTimeout (fun () -> ()) 1000
            expect(clear).toBeDefined()
            clear()
        )
    )
)

describe "makeInterval" (fun () ->

    it "creates an interval timer" (fun () ->
        Solid.createRoot (fun _ ->
            let clear = makeInterval (fun () -> ()) 1000
            expect(clear).toBeDefined()
            clear()
        )
    )
)

// =============================================================================
// createTimer Tests
// =============================================================================

describe "createTimer" (fun () ->

    it "creates a timer without error" (fun () ->
        Solid.createRoot (fun _ ->
            createTimer (fun () -> ()) 1000 window?setTimeout
            expect(true).toBe true
        )
    )

    it "works with setInterval" (fun () ->
        Solid.createRoot (fun _ ->
            createTimer (fun () -> ()) 1000 window?setInterval
            expect(true).toBe true
        )
    )
)

describe "createTimeout" (fun () ->

    it "creates a timeout" (fun () ->
        Solid.createRoot (fun _ ->
            createTimeout (fun () -> ()) 1000
            expect(true).toBe true
        )
    )
)

describe "createInterval" (fun () ->

    it "creates an interval" (fun () ->
        Solid.createRoot (fun _ ->
            createInterval (fun () -> ()) 1000
            expect(true).toBe true
        )
    )
)

// =============================================================================
// createTimeoutLoop Tests
// =============================================================================

describe "createTimeoutLoop" (fun () ->

    it "creates a timeout loop without error" (fun () ->
        Solid.createRoot (fun _ ->
            createTimeoutLoop (fun () -> ()) 1000
            expect(true).toBe true
        )
    )

    it "works with reactive timeout" (fun () ->
        Solid.createRoot (fun _ ->
            let delay, _ = Solid.createSignal 1000
            // Convert int accessor to U2<int, bool> accessor
            let delayU2 = fun () -> U2.Case1 (delay())
            createTimeoutLoopReactive (fun () -> ()) delayU2
            expect(true).toBe true
        )
    )
)

// =============================================================================
// createPolled Tests
// =============================================================================

describe "createPolled" (fun () ->

    it "returns an accessor" (fun () ->
        Solid.createRoot (fun _ ->
            let counter = createPolled (fun _ -> 42) 1000
            expect(counter).toBeDefined()
        )
    )

    it "accessor returns polled value" (fun () ->
        Solid.createRoot (fun _ ->
            let getter = createPolled (fun _ -> 42) 1000
            let value = getter()
            expect(value).toBe 42
        )
    )
)

describe "createPolledWithInit" (fun () ->

    it "returns accessor with initial value" (fun () ->
        Solid.createRoot (fun _ ->
            let counter = createPolledWithInit (fun prev -> prev + 1) 1000 10
            expect(counter).toBeDefined()
            expect(counter()).toBe 11 // starts from 10, fn called once = 11
        )
    )
)

// =============================================================================
// createIntervalCounter Tests
// =============================================================================

describe "createIntervalCounter" (fun () ->

    it "returns an accessor" (fun () ->
        Solid.createRoot (fun _ ->
            let count = createIntervalCounter 1000
            expect(count).toBeDefined()
        )
    )

    it "starts at 0" (fun () ->
        Solid.createRoot (fun _ ->
            let count = createIntervalCounter 1000
            // The counter starts at -1 and increments, so first call returns 0
            expect(count()).toBe 0
        )
    )
)

describe "createIntervalCounterReactive" (fun () ->

    it "works with reactive timeout" (fun () ->
        Solid.createRoot (fun _ ->
            let delay, _ = Solid.createSignal 1000
            let delayU2 = fun () -> U2.Case1 (delay())
            let count = createIntervalCounterReactive delayU2
            expect(count).toBeDefined()
        )
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "TimerHelpers" (fun () ->

    it "pausableDelay returns false when paused" (fun () ->
        Solid.createRoot (fun _ ->
            let paused, _ = Solid.createSignal true
            let delay, _ = Solid.createSignal 1000
            let result = pausableDelay paused delay

            match result() with
            | U2.Case2 false -> expect(true).toBe true
            | _ -> failwith "Expected false when paused"
        )
    )

    it "pausableDelay returns delay when not paused" (fun () ->
        Solid.createRoot (fun _ ->
            let paused, _ = Solid.createSignal false
            let delay, _ = Solid.createSignal 1000
            let result = pausableDelay paused delay

            match result() with
            | U2.Case1 ms -> expect(ms).toBe 1000
            | _ -> failwith "Expected delay value"
        )
    )

    it "staticDelay creates U2.Case1" (fun () ->
        let result = staticDelay 500
        match result with
        | U2.Case1 ms -> expect(ms).toBe 500
        | _ -> failwith "Expected Case1"
    )

    it "disabledDelay creates U2.Case2 false" (fun () ->
        let result = disabledDelay()
        match result with
        | U2.Case2 false -> expect(true).toBe true
        | _ -> failwith "Expected Case2 false"
    )
)
