/// Tests for Solid.js storage primitives
/// Verifies bindings generate correct JavaScript and work at runtime
module TakinProfit.Solid.Primitives.Storage.Tests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Storage
open TakinProfit.Vitest

// =============================================================================
// makePersisted Tests
// =============================================================================

describe "makePersisted" (fun () ->

    it "function is imported correctly" (fun () ->
        expect(makePersisted).toBeDefined()
    )

    it "works with signal and options created via jsOptions" (fun () ->
        Solid.createRoot (fun _ ->
            // Create a mock storage using makeObjectStorage
            let mockData = {| testKey = "initial" |}
            let storage = makeObjectStorage mockData

            // Create signal
            let value, setValue = Solid.createSignal "default"

            // Create typed options using jsOptions
            let options = jsOptions<IPersistenceOptions<string>>(fun o ->
                o.name <- Some "test-key"
                o.storage <- Some storage
            )

            // Call makePersisted - this verifies the binding works
            let pValue, pSetValue, init = makePersisted (value, setValue) options

            // Verify return types are correct
            expect(pValue).toBeDefined()
            expect(pSetValue).toBeDefined()
            // init can be null, string, or Promise
        )
    )

    it "works with persistenceOptions helper" (fun () ->
        Solid.createRoot (fun _ ->
            let storage = makeObjectStorage {| key = "value" |}
            let value, setValue = Solid.createSignal 42

            let options = persistenceOptions<int>(fun o ->
                o.name <- Some "int-key"
                o.storage <- Some storage
            )

            let pValue, pSetValue, _ = makePersisted (value, setValue) options

            expect(pValue).toBeDefined()
            expect(pSetValue).toBeDefined()
        )
    )

    it "options object has correct shape" (fun () ->
        let options = jsOptions<IPersistenceOptions<string>>(fun o ->
            o.name <- Some "my-key"
        )

        // Verify the POJO has the expected structure
        expect(options?name).toEqual(Some "my-key")
    )

    it "options with custom serialize/deserialize" (fun () ->
        Solid.createRoot (fun _ ->
            let storage = makeObjectStorage {||}
            let value, setValue = Solid.createSignal {| count = 0 |}

            let options = persistenceOptions<{| count: int |}>(fun o ->
                o.name <- Some "custom-serializer"
                o.storage <- Some storage
                o.serialize <- Some (fun v -> $"count:{v.count}")
                o.deserialize <- Some (fun s ->
                    let parts = s.Split(':')
                    {| count = int parts.[1] |}
                )
            )

            let pValue, pSetValue, _ = makePersisted (value, setValue) options
            expect(pValue).toBeDefined()
        )
    )
)

// =============================================================================
// makePersistedStore Tests
// =============================================================================

describe "makePersistedStore" (fun () ->

    it "function is imported correctly" (fun () ->
        expect(makePersistedStore).toBeDefined()
    )

    it "works with store and options" (fun () ->
        Solid.createRoot (fun _ ->
            let storage = makeObjectStorage {||}
            let store, setStore = Solid.createStore {| count = 0; name = "test" |}

            let options = persistenceOptions<{| count: int; name: string |}>(fun o ->
                o.name <- Some "store-key"
                o.storage <- Some storage
            )

            let pStore, pSetStore, _ = makePersistedStore (store, setStore) options

            expect(pStore).toBeDefined()
            expect(pSetStore).toBeDefined()
        )
    )
)

// =============================================================================
// cookieStorage Tests
// =============================================================================

describe "cookieStorage" (fun () ->

    it "is defined and imported" (fun () ->
        expect(cookieStorage).toBeDefined()
    )

    it "has getItem method" (fun () ->
        expect(cookieStorage?getItem).toBeDefined()
    )

    it "has setItem method" (fun () ->
        expect(cookieStorage?setItem).toBeDefined()
    )

    it "has removeItem method" (fun () ->
        expect(cookieStorage?removeItem).toBeDefined()
    )

    it "can be used in options" (fun () ->
        let options = persistenceOptions<string>(fun o ->
            o.storage <- Some cookieStorage
        )

        expect(options?storage).toBeDefined()
    )
)

// =============================================================================
// Sync API Tests
// =============================================================================

describe "storageSync" (fun () ->

    it "is a tuple with subscribe and update functions" (fun () ->
        let subscribe, update = storageSync
        expect(subscribe).toBeDefined()
        expect(update).toBeDefined()
    )

    it "can be used in options" (fun () ->
        let options = persistenceOptions<string>(fun o ->
            o.sync <- Some storageSync
        )

        expect(options?sync).toBeDefined()
    )
)

describe "messageSync" (fun () ->

    it "returns a sync API tuple when called with window" (fun () ->
        let sync = messageSync Browser.Dom.window
        let subscribe, update = sync
        expect(subscribe).toBeDefined()
        expect(update).toBeDefined()
    )
)

describe "wsSync" (fun () ->

    it "function is imported correctly" (fun () ->
        expect(wsSync).toBeDefined()
    )
)

describe "multiplexSync" (fun () ->

    it "combines multiple sync APIs" (fun () ->
        let sync1 = storageSync
        let sync2 = messageSync Browser.Dom.window

        let combined = multiplexSync [| sync1; sync2 |]
        let subscribe, update = combined

        expect(subscribe).toBeDefined()
        expect(update).toBeDefined()
    )
)

// =============================================================================
// Storage Utility Tests
// =============================================================================

describe "makeObjectStorage" (fun () ->

    it "creates a storage wrapper for an object" (fun () ->
        let obj = {| key1 = "value1"; key2 = "value2" |}
        let storage = makeObjectStorage obj

        expect(storage).toBeDefined()
        expect(storage?getItem).toBeDefined()
        expect(storage?setItem).toBeDefined()
        expect(storage?removeItem).toBeDefined()
    )

    it "storage conforms to ISyncStorage interface" (fun () ->
        let storage: ISyncStorage = makeObjectStorage {| test = "data" |}

        // These should compile - verifies interface is correct
        expect(storage.getItem).toBeDefined()
        expect(storage.setItem).toBeDefined()
        expect(storage.removeItem).toBeDefined()
    )
)

describe "multiplexStorage" (fun () ->

    it "function is imported correctly" (fun () ->
        expect(multiplexStorage).toBeDefined()
    )

    it "combines multiple storages" (fun () ->
        let storage1 = makeObjectStorage {| a = "1" |}
        let storage2 = makeObjectStorage {| b = "2" |}

        let combined = multiplexStorage [| storage1; storage2 |]
        expect(combined).toBeDefined()
        expect(combined?getItem).toBeDefined()
    )
)

describe "addClearMethod" (fun () ->

    it "function is imported correctly" (fun () ->
        expect(addClearMethod).toBeDefined()
    )

    it "adds clear method to storage" (fun () ->
        let storage = makeObjectStorage {||}
        let enhanced = addClearMethod storage

        expect(enhanced?clear).toBeDefined()
    )
)

describe "addWithOptionsMethod" (fun () ->

    it "function is imported correctly" (fun () ->
        expect(addWithOptionsMethod).toBeDefined()
    )
)

// =============================================================================
// Options Interface Tests - Verify POJO generation
// =============================================================================

describe "IPersistenceOptions POJO generation" (fun () ->

    it "creates correct POJO with name only" (fun () ->
        let options = jsOptions<IPersistenceOptions<string>>(fun o ->
            o.name <- Some "test-name"
        )

        // Verify it's a plain object with the right property
        expect(options?name).toEqual(Some "test-name")
    )

    it "creates correct POJO with multiple properties" (fun () ->
        let storage = makeObjectStorage {||}

        let options = jsOptions<IPersistenceOptions<int>>(fun o ->
            o.name <- Some "multi-prop"
            o.storage <- Some storage
            o.sync <- Some storageSync
        )

        expect(options?name).toEqual(Some "multi-prop")
        expect(options?storage).toBeDefined()
        expect(options?sync).toBeDefined()
    )

    it "serialize function is preserved in options" (fun () ->
        let mySerializer (x: int) = $"num:{x}"

        let options = jsOptions<IPersistenceOptions<int>>(fun o ->
            o.serialize <- Some mySerializer
        )

        // The function should be callable
        let serializeFn: int -> string = unbox options?serialize
        expect(serializeFn 42).toEqual("num:42")
    )

    it "deserialize function is preserved in options" (fun () ->
        let myDeserializer (s: string) = int (s.Replace("num:", ""))

        let options = jsOptions<IPersistenceOptions<int>>(fun o ->
            o.deserialize <- Some myDeserializer
        )

        let deserializeFn: string -> int = unbox options?deserialize
        expect(deserializeFn "num:123").toEqual(123)
    )
)
