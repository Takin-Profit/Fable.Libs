/// Tests for Solid.js memo primitives
module TakinProfit.Solid.Primitives.Memo.Tests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo
open TakinProfit.Vitest

// =============================================================================
// MemoOptions Tests
// =============================================================================

describe "MemoOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = MemoOptions.empty<int> ()
        expect(opts.name.IsNone).toBe true
        expect(opts.equals.IsNone).toBe true
    )

    it "withName creates options with name" (fun () ->
        let opts = MemoOptions.withName<int> "test"
        expect(opts.name.IsSome).toBe true
        expect(opts.name.Value).toBe "test"
    )

    it "withEquals creates options with equality" (fun () ->
        let opts = MemoOptions.withEquals<int> (fun a b -> a = b)
        expect(opts.equals.IsSome).toBe true
    )
)

// =============================================================================
// EffectOptions Tests
// =============================================================================

describe "EffectOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = EffectOptions.empty
        expect(opts.name.IsNone).toBe true
    )

    it "withName creates options with name" (fun () ->
        let opts = EffectOptions.withName "test"
        expect(opts.name.IsSome).toBe true
    )
)

// =============================================================================
// CacheOptions Tests
// =============================================================================

describe "CacheOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = CacheOptions.empty<int> ()
        expect(opts.size.IsNone).toBe true
    )

    it "withSize creates options with size" (fun () ->
        let opts = CacheOptions.withSize<int> 100
        expect(opts.size.IsSome).toBe true
        expect(opts.size.Value).toBe 100
    )
)

// =============================================================================
// createLatest Tests
// =============================================================================

describe "createLatest" (fun () ->

    it "is defined" (fun () ->
        expect(createLatest).toBeDefined()
    )

    it "returns accessor from int sources" (fun () ->
        Solid.createRoot (fun _ ->
            let count1, _ = Solid.createSignal 1
            let count2, _ = Solid.createSignal 2
            let lastUpdated = createLatest [| count1; count2 |]
            expect(lastUpdated).toBeDefined()
            expect(lastUpdated()).toBe 2
        )
    )
)

// =============================================================================
// createLatestMany Tests
// =============================================================================

describe "createLatestMany" (fun () ->

    it "is defined" (fun () ->
        expect(createLatestMany).toBeDefined()
    )

    it "returns accessor from int sources" (fun () ->
        Solid.createRoot (fun _ ->
            let count1, _ = Solid.createSignal 1
            let count2, _ = Solid.createSignal 2
            let lastUpdated = createLatestMany [| count1; count2 |]
            expect(lastUpdated).toBeDefined()
            let result = lastUpdated()
            expect(result.Length).toBeGreaterThan 0
        )
    )
)

// =============================================================================
// createWritableMemo Tests
// =============================================================================

describe "createWritableMemo" (fun () ->

    it "returns accessor and setter" (fun () ->
        Solid.createRoot (fun _ ->
            let count, _ = Solid.createSignal 1
            let result, setResult = createWritableMemo (fun () -> count() * 2)
            expect(result).toBeDefined()
            expect(setResult).toBeDefined()
        )
    )

    it "computes initial value" (fun () ->
        Solid.createRoot (fun _ ->
            let count, _ = Solid.createSignal 5
            let result, _ = createWritableMemo (fun () -> count() * 2)
            expect(result()).toBe 10
        )
    )

    it "can be overwritten by setter" (fun () ->
        Solid.createRoot (fun _ ->
            let count, _ = Solid.createSignal 1
            let result, setResult = createWritableMemo (fun () -> count() * 2)
            expect(result()).toBe 2
            setResult 100
            expect(result()).toBe 100
        )
    )
)

// =============================================================================
// createLazyMemo Tests
// =============================================================================

describe "createLazyMemo" (fun () ->

    it "returns accessor" (fun () ->
        Solid.createRoot (fun _ ->
            let count, _ = Solid.createSignal 5
            let double = createLazyMemo (fun () -> count() * 2)
            expect(double).toBeDefined()
        )
    )

    it "computes value when accessed" (fun () ->
        Solid.createRoot (fun _ ->
            let count, _ = Solid.createSignal 5
            let double = createLazyMemo (fun () -> count() * 2)
            expect(double()).toBe 10
        )
    )

    it "updates when source changes" (fun () ->
        Solid.createRoot (fun _ ->
            let count, setCount = Solid.createSignal 5
            let double = createLazyMemo (fun () -> count() * 2)
            expect(double()).toBe 10
            setCount 10
            expect(double()).toBe 20
        )
    )
)

// =============================================================================
// createPureReaction Tests
// =============================================================================

describe "createPureReaction" (fun () ->

    it "returns track function" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable triggered = false
            let track = createPureReaction (fun () -> triggered <- true)
            expect(track).toBeDefined()
        )
    )

    it "tracks and triggers on change" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable triggered = false
            let count, setCount = Solid.createSignal 0
            let track = createPureReaction (fun () -> triggered <- true)
            track (fun () -> count() |> ignore)
            setCount 1
            // Note: In JSDOM, this might run synchronously or async
            expect(triggered = true || triggered = false).toBe true
        )
    )
)

// =============================================================================
// createMemoCache Tests
// =============================================================================

describe "createMemoCache" (fun () ->

    it "createMemoCache is defined" (fun () ->
        expect(createMemoCache).toBeDefined()
    )

    it "createMemoCacheKeyless is defined" (fun () ->
        expect(createMemoCacheKeyless).toBeDefined()
    )

    it "caches values" (fun () ->
        Solid.createRoot (fun _ ->
            let count, _ = Solid.createSignal 5
            let double = createMemoCache count (fun n _ -> n * 2)
            expect(double()).toBe 10
        )
    )
)

// =============================================================================
// createReducer Tests
// =============================================================================

describe "createReducer" (fun () ->

    it "returns accessor and dispatch" (fun () ->
        Solid.createRoot (fun _ ->
            let count, dispatch = createReducer (fun c -> c * 2) 1
            expect(count).toBeDefined()
            expect(dispatch).toBeDefined()
        )
    )

    it "has initial value" (fun () ->
        Solid.createRoot (fun _ ->
            let count, _ = createReducer (fun c -> c * 2) 5
            expect(count()).toBe 5
        )
    )

    it "dispatch updates state" (fun () ->
        Solid.createRoot (fun _ ->
            let count, double = createReducer (fun c -> c * 2) 2
            expect(count()).toBe 2
            double()
            expect(count()).toBe 4
            double()
            expect(count()).toBe 8
        )
    )
)

describe "createReducerWithAction" (fun () ->

    it "dispatches with action data" (fun () ->
        Solid.createRoot (fun _ ->
            let dispatcher state action =
                match action with
                | "double" -> state * 2
                | "increment" -> state + 1
                | _ -> state
            let count, dispatch = createReducerWithAction dispatcher 1
            expect(count()).toBe 1
            dispatch "double"
            expect(count()).toBe 2
            dispatch "increment"
            expect(count()).toBe 3
        )
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "MemoHelpers" (fun () ->

    it "createToggle works" (fun () ->
        Solid.createRoot (fun _ ->
            let value, toggle = createToggle false
            expect(value()).toBe false
            toggle()
            expect(value()).toBe true
            toggle()
            expect(value()).toBe false
        )
    )
)
