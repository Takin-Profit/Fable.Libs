<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Map" alt="Solid Primitives Map">
</p>

# @solid-primitives/map

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/map?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/map)
[![size](https://img.shields.io/npm/v/@solid-primitives/map?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/map)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-2.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Reactive versions of `Map` and `WeakMap` built-in data structures.

- [`ReactiveMap`](#reactivemap) - Reactive Map with signal-based reads
- [`ReactiveWeakMap`](#reactiveweakmap) - Reactive WeakMap with signal-based reads

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Map
femto --resolve
```

## Types

### ReactiveMap

A reactive version of Map data structure. All reads (get, has, size) are signals, all writes (set, delete) cause updates.

```fsharp
[<AllowNullLiteral>]
type ReactiveMap<'K, 'V> =
    abstract size: int with get              // Number of entries (reactive)
    abstract get: key: 'K -> 'V option   // Get value by key (reactive)
    abstract has: key: 'K -> bool         // Check if key exists (reactive)
    abstract set: key: 'K * value: 'V -> ReactiveMap<'K, 'V>   // Set value
    abstract delete: key: 'K -> bool       // Delete key
    abstract clear: unit -> unit            // Clear all entries
    abstract forEach: callback: ('V -> 'K -> unit) -> unit  // Iterate
    abstract keys: unit -> 'K seq       // Get keys (reactive)
    abstract values: unit -> 'V seq     // Get values (reactive)
    abstract entries: unit -> ('K * 'V) seq  // Get entries (reactive)
```

### ReactiveWeakMap

A reactive version of WeakMap data structure. All reads (get, has) are signals, all writes (set, delete) cause updates.

```fsharp
[<AllowNullLiteral>]
type ReactiveWeakMap<'K, 'V> =
    abstract get: key: 'K -> 'V option   // Get value by key (reactive)
    abstract has: key: 'K -> bool         // Check if key exists (reactive)
    abstract set: key: 'K * value: 'V -> ReactiveWeakMap<'K, 'V>   // Set value
    abstract delete: key: 'K -> bool       // Delete key
```

## API

### ReactiveMap

Create and use a reactive Map.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Map

type User = { id: int; name: string }
type Item = { name: string; count: int }

// Create empty ReactiveMap
let userPoints = ReactiveMap.create<User, int>()

// Create from initial entries
let initialMap = ReactiveMap.createFrom [|
    ("foo", [1; 2; 3])
    ("bar", [4; 5; 6])
|]

// Reactive reads in effects
Solid.createEffect (fun () ->
    userPoints.get user1 |> printfn "Points: %A"  // Reactive
    userPoints.has user1 |> printfn "Has user: %A"  // Reactive
    userPoints.size |> printfn "Size: %d"  // Reactive
)

// Write operations
userPoints.set(user1, 100) |> ignore
userPoints.delete user1 |> ignore
userPoints.clear()

// Iteration
userPoints.forEach (fun value key ->
    printfn "%s: %A" (string key) value
)
```

**Type signatures:**
```fsharp
static member create<'K, 'V>() : ReactiveMap<'K, 'V>
static member createFrom<'K, 'V>(entries: ('K * 'V) array) : ReactiveMap<'K, 'V>
```

### ReactiveWeakMap

Create and use a reactive WeakMap.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Map

type User = { id: int; name: string }

// Create empty ReactiveWeakMap
let userData = ReactiveWeakMap.create<User, int>()

// Reactive reads in effects
Solid.createEffect (fun () ->
    userData.get user1 |> printfn "Data: %A"  // Reactive
    userData.has user1 |> printfn "Has user: %A"  // Reactive
)

// Write operations
userData.set(user1, 42) |> ignore
userData.delete user1 |> ignore
```

**Type signatures:**
```fsharp
static member create<'K, 'V>() : ReactiveWeakMap<'K, 'V>
static member createFrom<'K, 'V>(entries: ('K * 'V) array) : ReactiveWeakMap<'K, 'V>
```

## Helper Functions

### Creation

```fsharp
// Create empty maps
let userPoints = createReactiveMap<User, int>()
let userData = createReactiveWeakMap<User, int>()

// Create from entries
let map = createReactiveMapFrom [|
    ("foo", 1)
    ("bar", 2)
|]
let weakMap = createReactiveWeakMapFrom [|
    (user1, 100)
    (user2, 200)
|]
```

### Conversion

```fsharp
// Convert to list
let entries = toList map
let keys = keysList map
let values = valuesList map
```

### Access

```fsharp
// Safe access
let value = tryGet user1 userPoints
let hasUser = containsKey user1 userPoints
let empty = isEmpty userPoints
```

### Update

```fsharp
// Update using function
update user1 (fun opt ->
    match opt with
    | Some v -> v + 10
    | None -> 100
) userPoints

// Update if exists
updateIfExists user1 (fun v -> v + 10) userPoints

// Get or add default
let points = getOrAdd user1 (fun () -> 0) userPoints
```

**Type signatures:**
```fsharp
let createReactiveMap<'K, 'V>() : ReactiveMap<'K, 'V>
let createReactiveMapFrom<'K, 'V>(entries: ('K * 'V) list) : ReactiveMap<'K, 'V>
let createReactiveWeakMap<'K, 'V>() : ReactiveWeakMap<'K, 'V>
let createReactiveWeakMapFrom<'K, 'V>(entries: ('K * 'V) list) : ReactiveWeakMap<'K, 'V>

let toList<'K, 'V>(map: ReactiveMap<'K, 'V>) : ('K * 'V) list
let keysList<'K, 'V>(map: ReactiveMap<'K, 'V>) : 'K list
let valuesList<'K, 'V>(map: ReactiveMap<'K, 'V>) : 'V list

let tryGet<'K, 'V>(key: 'K)(map: ReactiveMap<'K, 'V>) : 'V option
let containsKey<'K, 'V>(key: 'K)(map: ReactiveMap<'K, 'V>) : bool
let isEmpty<'K, 'V>(map: ReactiveMap<'K, 'V>) : bool

let update<'K, 'V>(key: 'K)(f: 'V option -> 'V)(map: ReactiveMap<'K, 'V>) : unit
let updateIfExists<'K, 'V>(key: 'K)(f: 'V -> 'V)(map: ReactiveMap<'K, 'V>) : unit
let getOrAdd<'K, 'V>(key: 'K)(defaultValue: unit -> 'V)(map: ReactiveMap<'K, 'V>) : 'V
```

## Real-World Examples

### User Points System

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Map

type User = { id: int; name: string }

let UserPointsSystem () =
    let userPoints = createReactiveMap<User, int>()

    let addPoints (user: User) (points: int) =
        update user.id (fun opt ->
            match opt with
            | Some current -> current + points
            | None -> points
        ) userPoints

    let removeUser (user: User) =
        userPoints.delete user.id |> ignore

    Html.div (class' = "points-system") {
        Html.h2 () { sprintf "Total Users: %d" userPoints.size }

        Html.div (class' = "add-points") {
            Html.input (
                type' = "number",
                placeholder = "User ID"
            ) {}
            Html.input (
                type' = "number",
                placeholder = "Points"
            ) {}
            Html.button () { "Add Points" }
        }

        Html.div (class' = "users") {
            Html.ul () {
                Solid.For (each = toList userPoints, children = fun (userId, points) _ ->
                    Html.li () {
                        sprintf "User %d: %d points" userId points
                    }
                )
            }
        }
    }
```

### Shopping Cart

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Map

type CartItem = { name: string; price: float }

let ShoppingCart () =
    let cart = createReactiveMap<string, CartItem>()

    let addItem (name: string) (item: CartItem) =
        cart.set(name, item) |> ignore

    let removeItem (name: string) =
        cart.delete name |> ignore

    let updateQuantity (name: string) (newCount: int) =
        match cart.get name with
        | Some item ->
            cart.set(name, { item with price = item.price * float newCount })
            |> ignore
        | None -> ()

    let total = Solid.createMemo (fun () ->
        cart.values()
        |> Seq.sumBy (fun item -> item.price)
    )

    Html.div (class' = "shopping-cart") {
        Html.h2 () { "Shopping Cart" }

        Html.div (class' = "total") {
            sprintf "Total: $%.2f" total()
        }

        Html.div (class' = "items") {
            Solid.For (each = toList cart, children = fun (name, item) _ ->
                Html.div (class' = "item") {
                    Html.span (class' = "name") { name }
                    Html.span (class' = "price") {
                        sprintf "$%.2f" item.price
                    }
                    Html.button (
                        onClick = fun _ -> removeItem name,
                        class' = "remove"
                    ) {
                        "×"
                    }
                }
            )
        }
    }
```

### Cache Store with Expiration

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Map

type CacheEntry<'V> = {
    value: 'V
    expiresAt: float option
}

let CacheStore () =
    let cache = createReactiveMap<string, CacheEntry<'V>>()

    let ttlMilliseconds = 60000.0  // 1 minute TTL

    let get (key: string) : 'V option =
        match tryGet key cache with
        | Some entry ->
            match entry.expiresAt with
            | Some expires ->
                if System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() < expires then
                    Some entry.value
                else
                    cache.delete key |> ignore
                    None
            | None -> Some entry.value
        | None -> None

    let set (key: string) (value: 'V) (ttlMs: float) =
        let expiresAt = if ttlMs > 0.0 then Some (System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + ttlMs) else None
        cache.set(key, { value = value; expiresAt = expiresAt }) |> ignore

    let clear () =
        cache.clear()

    Html.div (class' = "cache-demo") {
        Html.h2 () { sprintf "Cache Size: %d" cache.size }

        Html.div (class' = "stats") {
            Html.p () { sprintf "Items: %d" (keysList cache).Length }
        }

        Html.button (
            onClick = clear
        ) {
            "Clear Cache"
        }
    }
```

### Task Queue

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Map

type Task = { id: int; description: string; completed: bool }

let TaskQueue () =
    let tasks = createReactiveMap<int, Task>()

    let addTask (description: string) =
        let taskId = (tasks.values() |> Array.length) + 1
        tasks.set(taskId, { id = taskId; description = description; completed = false })
        |> ignore

    let completeTask (taskId: int) =
        updateIfExists taskId (fun task ->
            { task with completed = true }
        ) tasks

    let removeTask (taskId: int) =
        tasks.delete taskId |> ignore

    let completedCount = Solid.createMemo (fun () ->
        tasks.values() |> Array.filter (fun t -> t.completed) |> Array.length
    )

    let totalCount = Solid.createMemo (fun () ->
        tasks.size
    )

    Html.div (class' = "task-queue") {
        Html.h2 () { "Task Queue" }

        Html.div (class' = "stats") {
            sprintf "Completed: %d / %d" completedCount() totalCount()
        }

        Html.ul (class' = "tasks") {
            Solid.For (each = toList tasks, children = fun (taskId, task) _ ->
                Html.li (
                    class' = sprintf "task %s" (if task.completed then "completed" else "")
                ) {
                    Html.input (
                        type' = "checkbox",
                        checked = task.completed,
                        onChange = fun _ ->
                            if task.completed then
                                updateIfExists taskId (fun t -> { t with completed = false }) tasks
                            else
                                completeTask taskId
                    ) {}

                    Html.span () { task.description }

                    Html.button (
                        onClick = fun _ -> removeTask taskId,
                        class' = "delete"
                    ) {
                        "×"
                    }
                }
            )
        }

        Html.div (class' = "add-task") {
            Html.input (
                type' = "text",
                placeholder = "New task..."
            ) {}
            Html.button () { "Add Task" }
        }
    }
```

### Session Store with ReactiveWeakMap

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Map

type SessionData = { userId: int; timestamp: float }

let SessionStore () =
    let sessions = createReactiveWeakMap<obj, SessionData>()

    let createSession (obj: obj) (userId: int) =
        sessions.set(obj, {
            userId = userId
            timestamp = System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() |> float
        })
        |> ignore

    let getSession (obj: obj) : SessionData option =
        sessions.get obj

    let isSessionValid (obj: obj) : bool =
        match getSession obj with
        | Some session ->
            let now = System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() |> float
            (now - session.timestamp) < 3600000.0  // 1 hour validity
        | None -> false

    let activeCount = Solid.createMemo (fun () ->
        // Can't track size with WeakMap
        // This is just for demonstration
        0
    )

    Html.div (class' = "session-store") {
        Html.h2 () { "Session Store" }

        Html.p () {
            "Sessions are stored in a ReactiveWeakMap - they'll be automatically "
            "garbage collected when the object is no longer referenced."
        }

        Html.div (class' = "actions") {
            Html.button () { "Create Session" }
            Html.button () { "Check Session" }
        }
    }
```

### Multi-Value Store

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Map

type User = { id: int; name: string }

let MultiValueStore () =
    let userValues = createReactiveMap<User, int list>()

    let addValue (user: User) (value: int) =
        update user.id (fun opt ->
            match opt with
            | Some values -> values @ [value]
            | None -> [value]
        ) userValues

    let removeValue (user: User) (value: int) =
        update user.id (fun opt ->
            match opt with
            | Some values -> values |> List.filter (fun v -> v <> value)
            | None -> []
        ) userValues

    let getValues (user: User) : int list =
        defaultArg (tryGet user.id userValues) []

    let sumValues (user: User) : int =
        getValues user |> List.sum

    Html.div (class' = "multi-value-store") {
        Html.h2 () { "Multi-Value Store" }

        Html.div (class' = "user-entry") {
            Html.input (type' = "text", placeholder = "User ID") {}
            Html.input (type' = "number", placeholder = "Value") {}
            Html.button () { "Add Value" }
        }

        Html.div (class' = "user-values") {
            Solid.For (each = toList userValues, children = fun (userId, values) _ ->
                Html.div () {
                    Html.h3 () { sprintf "User %d" userId }
                    Html.p () { sprintf "Values: %A" values }
                    Html.p () { sprintf "Sum: %d" (List.sum values) }
                }
            )
        }
    }
```

### Dynamic Form Fields

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Map

let DynamicForm () =
    let fields = createReactiveMap<string, string>()

    let addField (name: string) (value: string) =
        fields.set(name, value) |> ignore

    let updateField (name: string) (value: string) =
        fields.set(name, value) |> ignore

    let removeField (name: string) =
        fields.delete name |> ignore

    let hasFields = Solid.createMemo (fun () ->
        not (isEmpty fields)
    )

    Html.div (class' = "dynamic-form") {
        Html.h2 () { "Dynamic Form" }

        Solid.Show (``when`` = hasFields) {
            Html.form () {
                Solid.For (each = toList fields, children = fun (name, value) _ ->
                    Html.div (class' = "field") {
                        Html.label () { name }
                        Html.input (
                            type' = "text",
                            value = value,
                            onChange = fun e ->
                                updateField name ((e.target :?> HTMLInputElement).value)
                        ) {}
                        Html.button (
                            type' = "button",
                            onClick = fun _ -> removeField name
                        ) {
                            "×"
                        }
                    }
                )
            }
        }

        Html.div (class' = "add-field") {
            Html.input (type' = "text", placeholder = "Field name") {}
            Html.input (type' = "text", placeholder = "Field value") {}
            Html.button () { "Add Field" }
        }
    }
```

## Important Notes

### Reactive Reads

All read operations (`get`, `has`, `size`) are reactive - they will trigger effects when the underlying data changes.

### Shallow Wrapping

Values are shallowly wrapped in ReactiveMap. To cause updates, you must use the `.set()` method:

```fsharp
// This WON'T cause updates
let user = { id = 1; name = "John" }
map.set("user1", user) |> ignore
user.name <- "Jane"  // No update triggered

// This WILL cause updates
let updatedUser = { id = 1; name = "John" }
map.set("user1", updatedUser) |> ignore
updatedUser.name <- "Jane"  // Still won't update
map.set("user1", { updatedUser with name = "Jane" }) |> ignore  // Update triggered
```

### ReactiveWeakMap Limitations

ReactiveWeakMap doesn't have:
- `size` property
- `keys()` method
- `values()` method
- `entries()` method
- `forEach()` method

This is due to WeakMap's nature - it cannot enumerate its keys/values.

## API Reference

### ReactiveMap

| Member | Type | Reactive |
|---------|--------|-----------|
| `size` | `int` | ✅ |
| `get` | `'K -> 'V option` | ✅ |
| `has` | `'K -> bool` | ✅ |
| `set` | `'K * 'V -> ReactiveMap<'K, 'V>` | ❌ |
| `delete` | `'K -> bool` | ❌ |
| `clear` | `unit -> unit` | ❌ |
| `forEach` | `('V -> 'K -> unit) -> unit` | ❌ |
| `keys` | `unit -> 'K seq` | ✅ |
| `values` | `unit -> 'V seq` | ✅ |
| `entries` | `unit -> ('K * 'V) seq` | ✅ |

### ReactiveWeakMap

| Member | Type | Reactive |
|---------|--------|-----------|
| `get` | `'K -> 'V option` | ✅ |
| `has` | `'K -> bool` | ✅ |
| `set` | `'K * 'V -> ReactiveWeakMap<'K, 'V>` | ❌ |
| `delete` | `'K -> bool` | ❌ |

### Static Methods

| Method | Type Signature |
|---------|---------------|
| `ReactiveMap.create` | `unit -> ReactiveMap<'K, 'V>` |
| `ReactiveMap.createFrom` | `('K * 'V) array -> ReactiveMap<'K, 'V>` |
| `ReactiveWeakMap.create` | `unit -> ReactiveWeakMap<'K, 'V>` |
| `ReactiveWeakMap.createFrom` | `('K * 'V) array -> ReactiveWeakMap<'K, 'V>` |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `createReactiveMap` | `unit -> ReactiveMap<'K, 'V>` |
| `createReactiveMapFrom` | `('K * 'V) list -> ReactiveMap<'K, 'V>` |
| `createReactiveWeakMap` | `unit -> ReactiveWeakMap<'K, 'V>` |
| `createReactiveWeakMapFrom` | `('K * 'V) list -> ReactiveWeakMap<'K, 'V>` |
| `toList` | `ReactiveMap<'K, 'V> -> ('K * 'V) list` |
| `keysList` | `ReactiveMap<'K, 'V> -> 'K list` |
| `valuesList` | `ReactiveMap<'K, 'V> -> 'V list` |
| `tryGet` | `'K -> ReactiveMap<'K, 'V> -> 'V option` |
| `containsKey` | `'K -> ReactiveMap<'K, 'V> -> bool` |
| `isEmpty` | `ReactiveMap<'K, 'V> -> bool` |
| `update` | `'K -> ('V option -> 'V) -> ReactiveMap<'K, 'V> -> unit` |
| `updateIfExists` | `'K -> ('V -> 'V) -> ReactiveMap<'K, 'V> -> unit` |
| `getOrAdd` | `'K -> (unit -> 'V) -> ReactiveMap<'K, 'V> -> 'V` |

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
