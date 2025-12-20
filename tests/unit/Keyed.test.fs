/// Tests for Solid.js keyed control flow primitives
module TakinProfit.Solid.Primitives.Keyed.Tests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed
open TakinProfit.Vitest

// =============================================================================
// keyArray Tests
// =============================================================================

describe "keyArray" (fun () ->

    it "is defined" (fun () ->
        expect(keyArray).toBeDefined()
    )

    it "keyArrayWithFallback is defined" (fun () ->
        expect(keyArrayWithFallback).toBeDefined()
    )
)

// =============================================================================
// Keyed.Key Tests
// =============================================================================

describe "Keyed.Key" (fun () ->

    it "is defined" (fun () ->
        expect(Keyed.Key).toBeDefined()
    )

    it "KeyWithFallback is defined" (fun () ->
        expect(Keyed.KeyWithFallback).toBeDefined()
    )
)

describe "Keyed.KeyBy" (fun () ->

    it "is defined" (fun () ->
        expect(Keyed.KeyBy).toBeDefined()
    )

    it "KeyByWithFallback is defined" (fun () ->
        expect(Keyed.KeyByWithFallback).toBeDefined()
    )
)

// =============================================================================
// Keyed.Entries Tests
// =============================================================================

describe "Keyed.Entries" (fun () ->

    it "is defined" (fun () ->
        expect(Keyed.Entries).toBeDefined()
    )

    it "EntriesWithFallback is defined" (fun () ->
        expect(Keyed.EntriesWithFallback).toBeDefined()
    )
)

// =============================================================================
// Keyed.MapEntries Tests
// =============================================================================

describe "Keyed.MapEntries" (fun () ->

    it "is defined" (fun () ->
        expect(Keyed.MapEntries).toBeDefined()
    )

    it "MapEntriesWithFallback is defined" (fun () ->
        expect(Keyed.MapEntriesWithFallback).toBeDefined()
    )
)

// =============================================================================
// Keyed.SetValues Tests
// =============================================================================

describe "Keyed.SetValues" (fun () ->

    it "is defined" (fun () ->
        expect(Keyed.SetValues).toBeDefined()
    )

    it "SetValuesWithFallback is defined" (fun () ->
        expect(Keyed.SetValuesWithFallback).toBeDefined()
    )
)

// =============================================================================
// Keyed.Rerun Tests
// =============================================================================

describe "Keyed.Rerun" (fun () ->

    it "returns ElementBuilder" (fun () ->
        Solid.createRoot (fun _ ->
            let builder = Keyed.Rerun(42)
            expect(builder).toBeDefined()
        )
    )

    it "creates element with children" (fun () ->
        Solid.createRoot (fun _ ->
            let element = Keyed.Rerun(42) { "content" }
            expect(element).toBeDefined()
        )
    )
)

describe "Keyed.RerunOn" (fun () ->

    it "returns ElementBuilder with accessor" (fun () ->
        Solid.createRoot (fun _ ->
            let count, _ = Solid.createSignal 0
            let builder = Keyed.RerunOn(count)
            expect(builder).toBeDefined()
        )
    )

    it "creates element with children" (fun () ->
        Solid.createRoot (fun _ ->
            let count, _ = Solid.createSignal 0
            let element = Keyed.RerunOn(count) { "content" }
            expect(element).toBeDefined()
        )
    )
)

describe "Keyed.RerunWith" (fun () ->

    it "is defined" (fun () ->
        expect(Keyed.RerunWith).toBeDefined()
    )
)

describe "Keyed.RerunArray" (fun () ->

    it "returns ElementBuilder" (fun () ->
        Solid.createRoot (fun _ ->
            let count, _ = Solid.createSignal 0
            let builder = Keyed.RerunArray([| fun () -> box (count()) |])
            expect(builder).toBeDefined()
        )
    )
)
