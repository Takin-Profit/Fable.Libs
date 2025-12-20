/// Solid.js storage primitives for persistent reactive state
///
/// Bindings for @solid-primitives/storage
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/storage
namespace TakinProfit.Solid.Primitives.Storage

open Fable.Core
open Fable.Core.JsInterop
open Fable.Core.JS
open TakinProfit.Solid

// =============================================================================
// Storage Interfaces
// =============================================================================

/// Synchronous storage interface (like localStorage)
type ISyncStorage =
    abstract getItem: string -> string
    abstract setItem: string * string -> unit
    abstract removeItem: string -> unit

/// Asynchronous storage interface
type IAsyncStorage =
    abstract getItem: string -> Promise<string>
    abstract setItem: string * string -> Promise<obj>
    abstract removeItem: string -> Promise<unit>

/// Synchronous storage with options
type ISyncStorageWithOptions<'O> =
    abstract getItem: string * 'O -> string
    abstract setItem: string * string * 'O -> unit
    abstract removeItem: string * 'O -> unit

/// Async storage with options
type IAsyncStorageWithOptions<'O> =
    abstract getItem: string * 'O -> Promise<string>
    abstract setItem: string * string * 'O -> Promise<obj>
    abstract removeItem: string * 'O -> Promise<unit>

// =============================================================================
// Persistence Sync Types
// =============================================================================

/// Data passed to sync subscribers
type IPersistenceSyncData =
    abstract key: string
    abstract newValue: string option
    abstract timeStamp: float
    abstract url: string option

/// Callback for persistence sync
type PersistenceSyncCallback = IPersistenceSyncData -> unit

/// Persistence sync API - a tuple of [subscribe, update]
/// subscribe: registers a callback to receive sync events
/// update: sends an update to other instances
type PersistenceSyncAPI = (PersistenceSyncCallback -> unit) * (string -> string option -> unit)

// =============================================================================
// Persistence Options Interface
// =============================================================================

/// Options for makePersisted with sync storage
type IPersistenceOptions<'T> =
    abstract name: string option with get, set
    abstract storage: ISyncStorage option with get, set
    abstract serialize: ('T -> string) option with get, set
    abstract deserialize: (string -> 'T) option with get, set
    abstract sync: PersistenceSyncAPI option with get, set

/// Options for makePersisted with async storage
type IAsyncPersistenceOptions<'T> =
    abstract name: string option with get, set
    abstract storage: IAsyncStorage option with get, set
    abstract serialize: ('T -> string) option with get, set
    abstract deserialize: (string -> 'T) option with get, set
    abstract sync: PersistenceSyncAPI option with get, set

/// Options for makePersisted with storage that takes options
type IPersistenceOptionsWithStorage<'T, 'O> =
    abstract name: string option with get, set
    abstract storage: ISyncStorageWithOptions<'O> option with get, set
    abstract storageOptions: 'O option with get, set
    abstract serialize: ('T -> string) option with get, set
    abstract deserialize: (string -> 'T) option with get, set
    abstract sync: PersistenceSyncAPI option with get, set

// =============================================================================
// Main Functions
// =============================================================================

[<AutoOpen>]
module Storage =

    // =========================================================================
    // makePersisted - Internal imports with Emit to control JS generation
    // =========================================================================

    // These use Emit to ensure the signal is passed as a single array [accessor, setter]
    // rather than being destructured into separate arguments

    [<Import("makePersisted", "@solid-primitives/storage"); Emit("$0([$1, $2], $3)")>]
    let private makePersistedImport<'T>
        (accessor: Accessor<'T>)
        (setter: Setter<'T>)
        (options: IPersistenceOptions<'T>)
        : Accessor<'T> * Setter<'T> * U2<Promise<string>, string option> = jsNative

    [<Import("makePersisted", "@solid-primitives/storage"); Emit("$0([$1, $2], $3)")>]
    let private makePersistedAsyncImport<'T>
        (accessor: Accessor<'T>)
        (setter: Setter<'T>)
        (options: IAsyncPersistenceOptions<'T>)
        : Accessor<'T> * Setter<'T> * Promise<string option> = jsNative

    [<Import("makePersisted", "@solid-primitives/storage"); Emit("$0([$1, $2], $3)")>]
    let private makePersistedWithOptionsImport<'T, 'O>
        (accessor: Accessor<'T>)
        (setter: Setter<'T>)
        (options: IPersistenceOptionsWithStorage<'T, 'O>)
        : Accessor<'T> * Setter<'T> * U2<Promise<string>, string option> = jsNative

    [<Import("makePersisted", "@solid-primitives/storage"); Emit("$0([$1, $2], $3)")>]
    let private makePersistedStoreImport<'T>
        (store: Store<'T>)
        (setter: StoreSetter<'T>)
        (options: IPersistenceOptions<'T>)
        : Store<'T> * StoreSetter<'T> * U2<Promise<string>, string option> = jsNative

    // =========================================================================
    // makePersisted - Public API with tuple signature
    // =========================================================================

    /// Persists a signal to storage (localStorage by default).
    /// Returns (accessor, setter, init) where init is the initial value from storage.
    ///
    /// Usage:
    ///   let value, setValue = Solid.createSignal "default"
    ///   let options = jsOptions<IPersistenceOptions<string>>(fun o ->
    ///       o.name <- Some "my-key"
    ///       o.storage <- Some localStorage
    ///   )
    ///   let pValue, setPValue, init = makePersisted (value, setValue) options
    let makePersisted<'T>
        (signal: Accessor<'T> * Setter<'T>)
        (options: IPersistenceOptions<'T>)
        : Accessor<'T> * Setter<'T> * U2<Promise<string>, string option> =
        let accessor, setter = signal
        makePersistedImport accessor setter options

    /// Persists a signal with async storage.
    let makePersistedAsync<'T>
        (signal: Accessor<'T> * Setter<'T>)
        (options: IAsyncPersistenceOptions<'T>)
        : Accessor<'T> * Setter<'T> * Promise<string option> =
        let accessor, setter = signal
        makePersistedAsyncImport accessor setter options

    /// Persists a signal with storage that takes options.
    let makePersistedWithOptions<'T, 'O>
        (signal: Accessor<'T> * Setter<'T>)
        (options: IPersistenceOptionsWithStorage<'T, 'O>)
        : Accessor<'T> * Setter<'T> * U2<Promise<string>, string option> =
        let accessor, setter = signal
        makePersistedWithOptionsImport accessor setter options

    /// Persists a store to storage.
    /// Returns (store, setStore, init).
    ///
    /// Usage:
    ///   let store, setStore = Solid.createStore({| count = 0 |})
    ///   let options = jsOptions<IPersistenceOptions<{| count: int |}>>(fun o ->
    ///       o.name <- Some "my-store"
    ///   )
    ///   let pStore, setPStore, init = makePersistedStore (store, setStore) options
    let makePersistedStore<'T>
        (store: Store<'T> * StoreSetter<'T>)
        (options: IPersistenceOptions<'T>)
        : Store<'T> * StoreSetter<'T> * U2<Promise<string>, string option> =
        let st, setter = store
        makePersistedStoreImport st setter options

    // =========================================================================
    // Cookie Storage
    // =========================================================================

    /// Cookie storage - handles cookies similar to localStorage.
    ///
    /// Usage:
    ///   let options = jsOptions<IPersistenceOptions<string>>(fun o ->
    ///       o.storage <- Some cookieStorage
    ///   )
    [<Import("cookieStorage", "@solid-primitives/storage")>]
    let cookieStorage: ISyncStorage = jsNative

    // =========================================================================
    // Sync APIs
    // =========================================================================

    /// Synchronize localStorage across browser tabs/windows.
    /// This only works with localStorage.
    ///
    /// Usage:
    ///   let options = jsOptions<IPersistenceOptions<string>>(fun o ->
    ///       o.sync <- Some storageSync
    ///   )
    [<Import("storageSync", "@solid-primitives/storage")>]
    let storageSync: PersistenceSyncAPI = jsNative

    /// Synchronize using post message or broadcast channel API.
    ///
    /// Usage with window:
    ///   let sync = messageSync window
    ///
    /// Usage with BroadcastChannel:
    ///   let channel = BroadcastChannel.Create("my-channel")
    ///   let sync = messageSync channel
    [<Import("messageSync", "@solid-primitives/storage")>]
    let messageSync (channel: obj) : PersistenceSyncAPI = jsNative

    /// Synchronize persisted storage via WebSocket.
    ///
    /// Usage:
    ///   let ws = WebSocket.Create("wss://example.com/sync")
    ///   let sync = wsSync ws true
    [<Import("wsSync", "@solid-primitives/storage")>]
    let wsSync (ws: obj) (warnOnError: bool) : PersistenceSyncAPI = jsNative

    /// Multiplex multiple sync APIs together.
    ///
    /// Usage:
    ///   let sync = multiplexSync [| storageSync; wsSync ws true |]
    [<Import("multiplexSync", "@solid-primitives/storage")>]
    let multiplexSync (syncAPIs: PersistenceSyncAPI[]) : PersistenceSyncAPI = jsNative

    // =========================================================================
    // Storage Utilities
    // =========================================================================

    /// Combine multiple storages into a single storage.
    /// Items are stored in all storages, read from the first available.
    ///
    /// Usage:
    ///   let storage = multiplexStorage [| localStorage :> ISyncStorage; cookieStorage |]
    [<Import("multiplexStorage", "@solid-primitives/storage")>]
    let multiplexStorage (storages: ISyncStorage[]) : ISyncStorage = jsNative

    /// Create a minimal Storage API wrapper for an object.
    /// Useful as a server fallback or for testing.
    ///
    /// Usage:
    ///   let storage = makeObjectStorage {| key1 = "value1" |}
    [<Import("makeObjectStorage", "@solid-primitives/storage")>]
    let makeObjectStorage (object: obj) : ISyncStorage = jsNative

    /// Add a .clear method to a storage without one.
    [<Import("addClearMethod", "@solid-primitives/storage")>]
    let addClearMethod (storage: ISyncStorage) : ISyncStorage = jsNative

    /// Add a .withOptions method to a storage.
    [<Import("addWithOptionsMethod", "@solid-primitives/storage")>]
    let addWithOptionsMethod (storage: ISyncStorage) : ISyncStorage = jsNative

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module StorageHelpers =

    /// Create persistence options with common settings.
    ///
    /// Usage:
    ///   let options = persistenceOptions (fun o ->
    ///       o.name <- Some "my-key"
    ///       o.storage <- Some cookieStorage
    ///   )
    let inline persistenceOptions<'T> (configure: IPersistenceOptions<'T> -> unit) : IPersistenceOptions<'T> =
        jsOptions<IPersistenceOptions<'T>> configure

    /// Create async persistence options.
    let inline asyncPersistenceOptions<'T> (configure: IAsyncPersistenceOptions<'T> -> unit) : IAsyncPersistenceOptions<'T> =
        jsOptions<IAsyncPersistenceOptions<'T>> configure
