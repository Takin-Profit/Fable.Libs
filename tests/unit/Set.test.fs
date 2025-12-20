/// Tests for Solid.js reactive Set primitives
module TakinProfit.Solid.Primitives.Set.Tests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set
open TakinProfit.Vitest

// =============================================================================
// ReactiveSet Tests
// =============================================================================

describe "ReactiveSet" (fun () ->

    it "can be created empty" (fun () ->
        let set = ReactiveSet.create<int>()
        expect(set).toBeDefined()
        expect(set.size).toBe 0
    )

    it "can be created with initial values" (fun () ->
        let set = ReactiveSet.createFrom [| 1; 2; 3 |]
        expect(set.size).toBe 3
    )

    it "add adds values and returns the set" (fun () ->
        let set = ReactiveSet.create<int>()
        let result = set.add(42)
        expect(result).toBeDefined()
        expect(set.size).toBe 1
    )

    it "add does not duplicate values" (fun () ->
        let set = ReactiveSet.createFrom [| 1; 2; 3 |]
        set.add(2) |> ignore
        expect(set.size).toBe 3
    )

    it "has returns true for existing values" (fun () ->
        let set = ReactiveSet.createFrom [| 1; 2; 3 |]
        expect(set.has(2)).toBe true
    )

    it "has returns false for missing values" (fun () ->
        let set = ReactiveSet.create<int>()
        expect(set.has(99)).toBe false
    )

    it "delete removes values" (fun () ->
        let set = ReactiveSet.createFrom [| 1; 2; 3 |]
        let deleted = set.delete(2)
        expect(deleted).toBe true
        expect(set.size).toBe 2
        expect(set.has(2)).toBe false
    )

    it "delete returns false for missing values" (fun () ->
        let set = ReactiveSet.create<int>()
        let deleted = set.delete(99)
        expect(deleted).toBe false
    )

    it "clear removes all values" (fun () ->
        let set = ReactiveSet.createFrom [| 1; 2; 3 |]
        set.clear()
        expect(set.size).toBe 0
    )

    it "values returns all values" (fun () ->
        let set = ReactiveSet.createFrom [| 1; 2; 3 |]
        let values = set.values() |> Seq.toArray
        expect(values.Length).toBe 3
    )

    it "entries returns all entries" (fun () ->
        let set = ReactiveSet.createFrom [| 1; 2; 3 |]
        let entries = set.entries() |> Seq.toArray
        expect(entries.Length).toBe 3
    )
)

// =============================================================================
// ReactiveWeakSet Tests
// =============================================================================

describe "ReactiveWeakSet" (fun () ->

    it "can be created empty" (fun () ->
        let set = ReactiveWeakSet.create<obj>()
        expect(set).toBeDefined()
    )

    it "add adds values and returns the set" (fun () ->
        let set = ReactiveWeakSet.create<obj>()
        let value = obj()
        let result = set.add(value)
        expect(result).toBeDefined()
    )

    it "has returns true for existing values" (fun () ->
        let set = ReactiveWeakSet.create<obj>()
        let value = obj()
        set.add(value) |> ignore
        expect(set.has(value)).toBe true
    )

    it "has returns false for missing values" (fun () ->
        let set = ReactiveWeakSet.create<obj>()
        let value = obj()
        expect(set.has(value)).toBe false
    )

    it "delete removes values" (fun () ->
        let set = ReactiveWeakSet.create<obj>()
        let value = obj()
        set.add(value) |> ignore
        let deleted = set.delete(value)
        expect(deleted).toBe true
        expect(set.has(value)).toBe false
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "SetHelpers" (fun () ->

    it "createReactiveSet creates empty set" (fun () ->
        let set = createReactiveSet<int>()
        expect(set).toBeDefined()
        expect(set.size).toBe 0
    )

    it "createReactiveSetFrom creates set with values" (fun () ->
        let set = createReactiveSetFrom [1; 2; 3]
        expect(set.size).toBe 3
    )

    it "createReactiveWeakSet creates empty weak set" (fun () ->
        let set = createReactiveWeakSet<obj>()
        expect(set).toBeDefined()
    )

    it "toList converts set to list" (fun () ->
        let set = ReactiveSet.createFrom [| 1; 2; 3 |]
        let list = toList set
        expect(list.Length).toBe 3
    )

    it "toArray converts set to array" (fun () ->
        let set = ReactiveSet.createFrom [| 1; 2; 3 |]
        let arr = toArray set
        expect(arr.Length).toBe 3
    )

    it "contains checks for value existence" (fun () ->
        let set = ReactiveSet.createFrom [| 1; 2; 3 |]
        expect(set |> contains 2).toBe true
        expect(set |> contains 99).toBe false
    )

    it "isEmpty checks if set is empty" (fun () ->
        let emptySet = ReactiveSet.create<int>()
        let fullSet = ReactiveSet.createFrom [| 1 |]
        expect(emptySet |> isEmpty).toBe true
        expect(fullSet |> isEmpty).toBe false
    )

    it "addValue adds to set" (fun () ->
        let set = ReactiveSet.create<int>()
        set |> addValue 42
        expect(set.has(42)).toBe true
    )

    it "removeValue removes from set" (fun () ->
        let set = ReactiveSet.createFrom [| 1; 2; 3 |]
        set |> removeValue 2
        expect(set.has(2)).toBe false
    )

    it "toggle adds and removes values" (fun () ->
        let set = ReactiveSet.create<int>()
        set |> toggle 42
        expect(set.has(42)).toBe true
        set |> toggle 42
        expect(set.has(42)).toBe false
    )

    it "addMany adds multiple values" (fun () ->
        let set = ReactiveSet.create<int>()
        set |> addMany [1; 2; 3]
        expect(set.size).toBe 3
    )

    it "removeMany removes multiple values" (fun () ->
        let set = ReactiveSet.createFrom [| 1; 2; 3; 4; 5 |]
        set |> removeMany [2; 4]
        expect(set.size).toBe 3
    )
)
