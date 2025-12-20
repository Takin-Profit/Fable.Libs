/// Tests for Solid.js reactive Map primitives
module TakinProfit.Solid.Primitives.Map.Tests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Map
open TakinProfit.Vitest

// =============================================================================
// ReactiveMap Tests
// =============================================================================

describe "ReactiveMap" (fun () ->

    it "can be created empty" (fun () ->
        let map = ReactiveMap.create<string, int>()
        expect(map).toBeDefined()
        expect(map.size).toBe 0
    )

    it "can be created with initial entries" (fun () ->
        let map = ReactiveMap.createFrom [| ("foo", 1); ("bar", 2) |]
        expect(map.size).toBe 2
    )

    it "set adds entries and returns the map" (fun () ->
        let map = ReactiveMap.create<string, int>()
        let result = map.set("key", 42)
        expect(result).toBeDefined()
        expect(map.size).toBe 1
    )

    it "get returns Some for existing keys" (fun () ->
        let map = ReactiveMap.createFrom [| ("foo", 100) |]
        let value = map.get("foo")
        expect(value).toBeDefined()
    )

    it "get returns None for missing keys" (fun () ->
        let map = ReactiveMap.create<string, int>()
        let value = map.get("missing")
        expect(value).toBeUndefined()
    )

    it "has returns true for existing keys" (fun () ->
        let map = ReactiveMap.createFrom [| ("foo", 1) |]
        expect(map.has("foo")).toBe true
    )

    it "has returns false for missing keys" (fun () ->
        let map = ReactiveMap.create<string, int>()
        expect(map.has("missing")).toBe false
    )

    it "delete removes entries" (fun () ->
        let map = ReactiveMap.createFrom [| ("foo", 1) |]
        let deleted = map.delete("foo")
        expect(deleted).toBe true
        expect(map.size).toBe 0
    )

    it "delete returns false for missing keys" (fun () ->
        let map = ReactiveMap.create<string, int>()
        let deleted = map.delete("missing")
        expect(deleted).toBe false
    )

    it "clear removes all entries" (fun () ->
        let map = ReactiveMap.createFrom [| ("a", 1); ("b", 2); ("c", 3) |]
        map.clear()
        expect(map.size).toBe 0
    )

    it "keys returns all keys" (fun () ->
        let map = ReactiveMap.createFrom [| ("a", 1); ("b", 2) |]
        let keys = map.keys() |> Seq.toArray
        expect(keys.Length).toBe 2
    )

    it "values returns all values" (fun () ->
        let map = ReactiveMap.createFrom [| ("a", 1); ("b", 2) |]
        let values = map.values() |> Seq.toArray
        expect(values.Length).toBe 2
    )

    it "entries returns all entries" (fun () ->
        let map = ReactiveMap.createFrom [| ("a", 1); ("b", 2) |]
        let entries = map.entries() |> Seq.toArray
        expect(entries.Length).toBe 2
    )
)

// =============================================================================
// ReactiveWeakMap Tests
// =============================================================================

describe "ReactiveWeakMap" (fun () ->

    it "can be created empty" (fun () ->
        let map = ReactiveWeakMap.create<obj, int>()
        expect(map).toBeDefined()
    )

    it "set adds entries and returns the map" (fun () ->
        let map = ReactiveWeakMap.create<obj, int>()
        let key = obj()
        let result = map.set(key, 42)
        expect(result).toBeDefined()
    )

    it "get returns value for existing keys" (fun () ->
        let map = ReactiveWeakMap.create<obj, int>()
        let key = obj()
        map.set(key, 100) |> ignore
        let value = map.get(key)
        expect(value).toBeDefined()
    )

    it "has returns true for existing keys" (fun () ->
        let map = ReactiveWeakMap.create<obj, int>()
        let key = obj()
        map.set(key, 1) |> ignore
        expect(map.has(key)).toBe true
    )

    it "has returns false for missing keys" (fun () ->
        let map = ReactiveWeakMap.create<obj, int>()
        let key = obj()
        expect(map.has(key)).toBe false
    )

    it "delete removes entries" (fun () ->
        let map = ReactiveWeakMap.create<obj, int>()
        let key = obj()
        map.set(key, 1) |> ignore
        let deleted = map.delete(key)
        expect(deleted).toBe true
        expect(map.has(key)).toBe false
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "MapHelpers" (fun () ->

    it "createReactiveMap creates empty map" (fun () ->
        let map = createReactiveMap<string, int>()
        expect(map).toBeDefined()
        expect(map.size).toBe 0
    )

    it "createReactiveMapFrom creates map with entries" (fun () ->
        let map = createReactiveMapFrom [("a", 1); ("b", 2)]
        expect(map.size).toBe 2
    )

    it "createReactiveWeakMap creates empty weak map" (fun () ->
        let map = createReactiveWeakMap<obj, int>()
        expect(map).toBeDefined()
    )

    it "toList converts map to list" (fun () ->
        let map = ReactiveMap.createFrom [| ("a", 1); ("b", 2) |]
        let list = toList map
        expect(list.Length).toBe 2
    )

    it "keysList returns keys as list" (fun () ->
        let map = ReactiveMap.createFrom [| ("a", 1); ("b", 2) |]
        let keys = keysList map
        expect(keys.Length).toBe 2
    )

    it "valuesList returns values as list" (fun () ->
        let map = ReactiveMap.createFrom [| ("a", 1); ("b", 2) |]
        let values = valuesList map
        expect(values.Length).toBe 2
    )

    it "tryGet returns Some for existing keys" (fun () ->
        let map = ReactiveMap.createFrom [| ("foo", 42) |]
        let result = map |> tryGet "foo"
        expect(result).toBeDefined()
    )

    it "containsKey checks for key existence" (fun () ->
        let map = ReactiveMap.createFrom [| ("foo", 1) |]
        expect(map |> containsKey "foo").toBe true
        expect(map |> containsKey "bar").toBe false
    )

    it "isEmpty checks if map is empty" (fun () ->
        let emptyMap = ReactiveMap.create<string, int>()
        let fullMap = ReactiveMap.createFrom [| ("a", 1) |]
        expect(emptyMap |> isEmpty).toBe true
        expect(fullMap |> isEmpty).toBe false
    )
)
