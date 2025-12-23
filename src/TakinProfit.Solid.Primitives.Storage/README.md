# TakinProfit.Solid.Primitives.Storage

Fable bindings for [@solid-primitives/storage](https://github.com/solidjs-community/solid-primitives/tree/main/packages/storage) - reactive localStorage, sessionStorage, and cookie persistence.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Storage
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Storage

// Create a persisted signal
let count, setCount = Solid.createSignal 0
let options = persistenceOptions<int>(fun o ->
    o.name <- Some "my-counter"
)
let pCount, setPCount, _ = makePersisted (count, setCount) options

// Value persists across page reloads
setPCount 42
```

## API

### makePersisted

Persist a signal to storage:

```fsharp
let value, setValue = Solid.createSignal "default"
let options = persistenceOptions<string>(fun o ->
    o.name <- Some "my-key"
    // Uses localStorage by default
)
let pValue, setPValue, init = makePersisted (value, setValue) options
```

### makePersistedStore

Persist a store:

```fsharp
let store, setStore = Solid.createStore {| count = 0; name = "Test" |}
let options = persistenceOptions<{| count: int; name: string |}>(fun o ->
    o.name <- Some "my-store"
)
let pStore, setPStore, _ = makePersistedStore (store, setStore) options
```

### Cookie Storage

```fsharp
let options = persistenceOptions<string>(fun o ->
    o.name <- Some "my-cookie"
    o.storage <- Some cookieStorage
)
let pValue, setPValue, _ = makePersisted (value, setValue) options
```

### Cross-Tab Sync

Synchronize across browser tabs:

```fsharp
let options = persistenceOptions<string>(fun o ->
    o.name <- Some "synced-value"
    o.sync <- Some storageSync
)
let pValue, setPValue, _ = makePersisted (value, setValue) options
```

### Custom Serialization

```fsharp
let options = persistenceOptions<MyType>(fun o ->
    o.name <- Some "my-data"
    o.serialize <- Some (fun v -> Thoth.Json.Encode.Auto.toString(0, v))
    o.deserialize <- Some (fun s -> Thoth.Json.Decode.Auto.fromString<MyType>(s) |> Result.toOption |> Option.get)
)
```

## Storage Utilities

```fsharp
// Combine multiple storages
let storage = multiplexStorage [| localStorage; cookieStorage |]

// Create object-based storage (for testing/SSR)
let storage = makeObjectStorage {| initial = "value" |}
```

## License

MIT
