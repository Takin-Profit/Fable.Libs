<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Keyed" alt="Solid Primitives Keyed">
</p>

# @solid-primitives/keyed

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/keyed?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/keyed)
[![size](https://img.shields.io/npm/v/@solid-primitives/keyed?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/keyed)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-3.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Control Flow primitives and components that require specifying explicit keys to identify or rerender elements.

- [`keyArray`](#keyarray) - Reactively maps an array by specified key with a callback function
- [`Key`](#key) - Creates a list of elements by mapping items by provided key
- [`Entries`](#entries) - Creates a list of elements by mapping object entries
- [`MapEntries`](#mapentries) - Creates a list of elements by mapping Map entries
- [`SetValues`](#setvalues) - Creates a list of elements by mapping Set values
- [`Rerun`](#rerun) - Causes children to rerender when `on` changes

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Keyed
femto --resolve
```

## API

### keyArray

Reactively maps an array by specified key with a callback function - underlying helper for `<Key>` control flow.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

let items, setItems = Solid.createSignal [|
    { id = 1; name = "Item 1" }
    { id = 2; name = "Item 2" }
|]

let mapped = keyArray items (fun item index -> item().id) (fun item index ->
    let name, setName = Solid.createSignal item().name
    // Both item and index are signals
    Html.div () {
        Html.span () { sprintf "%d: " index() }
        name()
    }
)
```

**Type signature:**
```fsharp
let keyArray<'T, 'K, 'U>
    (items: Accessor<'T array option>)
    (keyFn: 'T -> int -> 'K)
    (mapFn: Accessor<'T> -> Accessor<int> -> 'U)
    : Accessor<'U array>
```

With fallback:

```fsharp
let fallback = Html.div () { "No items" }
let mapped = keyArrayWithFallback items keyFn mapFn {| fallback = Solid.createMemo (fun () -> fallback) |}
```

### Key

Creates a list of elements by mapping items by provided key. Both value and index arguments are signals.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

let items, setItems = Solid.createSignal [|
    { id = 1; name = "Item 1" }
    { id = 2; name = "Item 2" }
|]

// With key function
Keyed.Key items (fun item -> item().id) (fun item index ->
    Html.div (dataId = string item().id) {
        Html.span () { sprintf "%d: " index() }
        item().name
    }
)

// With string property name
Keyed.KeyBy items "id" (fun item index ->
    Html.div () { item().name }
)

// With fallback
Keyed.KeyWithFallback items (fun item -> item().id) (Html.div () { "No items" }) (fun item index ->
    Html.div () { item().name }
)
```

**Type signatures:**
```fsharp
static member inline Key<'T, 'K>
    (each: Accessor<'T array>, by: 'T -> 'K)
    : (Accessor<'T> -> Accessor<int> -> JSX.Element) -> JSX.Element

static member inline KeyBy<'T>
    (each: Accessor<'T array>, by: string)
    : (Accessor<'T> -> Accessor<int> -> JSX.Element) -> JSX.Element

static member inline KeyWithFallback<'T, 'K>
    (each: Accessor<'T array>, by: 'T -> 'K, fallback: JSX.Element)
    : (Accessor<'T> -> Accessor<int> -> JSX.Element) -> JSX.Element
```

### Entries

Creates a list of elements by mapping object entries. Key is static, value and index are signals.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

let obj, setObj = Solid.createSignal {| name = "John"; age = 30; city = "NYC" |}

// Without index
Keyed.Entries obj (fun key value ->
    Html.div () {
        Html.span (class' = "key") { key }
        Html.span (class' = "separator") { ": " }
        value()
    }
)

// With index
Keyed.Entries obj (fun key value index ->
    Html.div (dataIndex = string index()) {
        Html.span (class' = "key") { key }
        Html.span (class' = "separator") { ": " }
        value()
    }
)

// With fallback
Keyed.EntriesWithFallback obj (Html.div () { "No items" }) (fun key value index ->
    Html.div () {
        Html.span (class' = "key") { key }
        Html.span (class' = "separator") { ": " }
        value()
    }
)
```

**Type signatures:**
```fsharp
static member inline Entries<'V>
    (of': obj)
    : (string -> Accessor<'V> -> Accessor<int> -> JSX.Element) -> JSX.Element

static member inline EntriesWithFallback<'V>
    (of': obj, fallback: JSX.Element)
    : (string -> Accessor<'V> -> Accessor<int> -> JSX.Element) -> JSX.Element
```

### MapEntries

Creates a list of elements by mapping Map entries. Key is static, value and index are signals.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

let map, setMap = Solid.createSignal (Map.ofArray [| ("name", "John"); ("age", "30"); ("city", "NYC") |])

// Without index
Keyed.MapEntries map (fun key value ->
    Html.div () {
        Html.span (class' = "key") { key }
        Html.span (class' = "separator") { ": " }
        value()
    }
)

// With index
Keyed.MapEntries map (fun key value index ->
    Html.div (dataIndex = string index()) {
        Html.span (class' = "key") { key }
        Html.span (class' = "separator") { ": " }
        value()
    }
)

// With fallback
Keyed.MapEntriesWithFallback map (Html.div () { "No items" }) (fun key value index ->
    Html.div () {
        Html.span (class' = "key") { key }
        Html.span (class' = "separator") { ": " }
        value()
    }
)
```

**Type signatures:**
```fsharp
static member inline MapEntries<'K, 'V>
    (of': JS.Map<'K, 'V>)
    : ('K -> Accessor<'V> -> Accessor<int> -> JSX.Element) -> JSX.Element

static member inline MapEntriesWithFallback<'K, 'V>
    (of': JS.Map<'K, 'V>, fallback: JSX.Element)
    : ('K -> Accessor<'V> -> Accessor<int> -> JSX.Element) -> JSX.Element
```

### SetValues

Creates a list of elements by mapping Set values. Value is static, index is a signal.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

let set, setSet = Solid.createSignal (Set.ofArray [| "Apple"; "Banana"; "Cherry" |])

// Without index
Keyed.SetValues set (fun value index ->
    Html.div () {
        Html.span (class' = "index") { string index() }
        Html.span (class' = "separator") { ". " }
        value
    }
)

// With fallback
Keyed.SetValuesWithFallback set (Html.div () { "No items" }) (fun value index ->
    Html.div () {
        Html.span (class' = "index") { string index() }
        Html.span (class' = "separator") { ". " }
        value
    }
)
```

**Type signatures:**
```fsharp
static member inline SetValues<'T>
    (of': JS.Set<'T>)
    : ('T -> Accessor<int> -> JSX.Element) -> JSX.Element

static member inline SetValuesWithFallback<'T>
    (of': JS.Set<'T>, fallback: JSX.Element)
    : ('T -> Accessor<int> -> JSX.Element) -> JSX.Element
```

### Rerun

Causes children to rerender when `on` key changes. Equivalent of `v-key` in Vue, and `{#key}` in Svelte.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

let count, setCount = Solid.createSignal 0

// Static value - whole button rerenders on change
Keyed.Rerun count() {
    Html.button (
        onClick = fun _ -> setCount (count() + 1)
    ) {
        sprintf "Count: %d" count()
    }
}

// Accessor dependency
Keyed.RerunOn count {
    Html.button (
        onClick = fun _ -> setCount (count() + 1)
    ) {
        sprintf "Count: %d" count()
    }
}

// Function children - receives current and previous values
Keyed.RerunWith count (fun current previous ->
    Html.button (
        class' = sprintf "transition %s"
            (match previous with
             | Some _ -> "fade"
             | None -> "")
        onClick = fun _ -> setCount (count() + 1)
    ) {
        sprintf "Count: %d" current
    }
)

// Array of dependencies
Keyed.RerunArray [| count |] {
    Html.button (
        onClick = fun _ -> setCount (count() + 1)
    ) {
        sprintf "Count: %d" count()
    }
}
```

**Type signatures:**
```fsharp
static member Rerun<'T>(on: 'T) : JSX.Element
static member RerunOn<'T>(on: Accessor<'T>) : JSX.Element
static member inline RerunWith<'T>
    (on: Accessor<'T>)
    : ('T -> 'T option -> JSX.Element) -> JSX.Element
static member RerunArray(on: Accessor<obj> array) : JSX.Element
```

## Real-World Examples

### Todo List with Reordering

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

type Todo = {
    id: int
    text: string
    completed: bool
}

let TodoList () =
    let todos, setTodos = Solid.createSignal [|
        { id = 1; text = "Learn Fable"; completed = false }
        { id = 2; text = "Build Solid app"; completed = false }
        { id = 3; text = "Deploy"; completed = true }
    |]

    let toggleTodo (id: int) =
        setTodos (fun ts ->
            ts |> Array.map (fun t ->
                if t.id = id then { t with completed = not t.completed } else t
            )
        )

    let deleteTodo (id: int) =
        setTodos (fun ts -> ts |> Array.filter (fun t -> t.id <> id))

    Html.div (class' = "todo-list") {
        Html.h2 () { "Todo List" }

        Keyed.Key todos (fun item -> item().id) (fun todo index ->
            Html.div (
                class' = sprintf "todo-item %s" (if todo().completed then "completed" else "")
            ) {
                Html.input (
                    type' = "checkbox",
                    checked = todo().completed,
                    onChange = fun _ -> toggleTodo todo().id
                ) {}

                Html.span () { todo().text }

                Html.button (
                    onClick = fun _ -> deleteTodo todo().id,
                    class' = "delete-btn"
                ) {
                    "×"
                }
            }
        )
    }
```

### Configuration Panel

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

let ConfigPanel () =
    let config, setConfig = Solid.createSignal {|
        username = "john"
        email = "john@example.com"
        notifications = true
        theme = "dark"
    |}

    let updateConfig (key: string) (value: string) =
        setConfig (fun c -> Map.add key value c)

    Html.div (class' = "config-panel") {
        Html.h2 () { "Settings" }

        Keyed.Entries config (fun key value index ->
            Html.div (class' = "config-item") {
                Html.label () { sprintf "%s:" (System.Char.ToUpper(key.[0]) + key.[1..]) }
                match key with
                | "theme" ->
                    Html.select (
                        value = value(),
                        onChange = fun e ->
                            updateConfig key ((e.target :?> HTMLSelectElement).value)
                    ) {
                        Html.option (value = "light") { "Light" }
                        Html.option (value = "dark") { "Dark" }
                    }
                | "notifications" ->
                    Html.input (
                        type' = "checkbox",
                        checked = value() |> System.Boolean.Parse,
                        onChange = fun _ ->
                            updateConfig key (string (not (value() |> System.Boolean.Parse)))
                    ) {}
                | _ ->
                    Html.input (
                        type' = "text",
                        value = value(),
                        onChange = fun e ->
                            updateConfig key ((e.target :?> HTMLInputElement).value)
                    ) {}
            }
        )
    }
```

### Animated Counter with Rerun

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

let AnimatedCounter () =
    let count, setCount = Solid.createSignal 0

    Keyed.RerunWith count (fun current previous ->
        let animationClass =
            match previous with
            | Some prev when current > prev -> "bounce-up"
            | Some prev when current < prev -> "bounce-down"
            | _ -> ""

        Html.div (
            class' = sprintf "counter-container %s" animationClass
        ) {
            Html.button (
                onClick = fun _ -> setCount (current - 1),
                class' = "decrement"
            ) { "-" }

            Html.span (class' = "count") {
                string current
            }

            Html.button (
                onClick = fun _ -> setCount (current + 1),
                class' = "increment"
            ) { "+" }
        }
    )
```

### Tag Manager with Set

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

let TagManager () =
    let tags, setTags = Solid.createSignal (Set.ofArray [| "Fable"; "Solid"; "F#" |])
    let input, setInput = Solid.createSignal ""

    let addTag () =
        let tag = input().Trim()
        if tag <> "" && not (tags().Contains tag) then
            setTags (Set.add tag)
        setInput ""

    let removeTag (tag: string) =
        setTags (Set.remove tag)

    Html.div (class' = "tag-manager") {
        Html.h2 () { "Tags" }

        Html.div (class' = "add-tag") {
            Html.input (
                type' = "text",
                value = input(),
                placeholder = "Add tag...",
                onChange = fun e -> setInput ((e.target :?> HTMLInputElement).value),
                onKeyPress = fun e ->
                    if (e :?> KeyboardEvent).key = "Enter" then
                        addTag()
            ) {}

            Html.button (
                onClick = addTag,
                disabled = input().Trim() = ""
            ) {
                "Add"
            }
        }

        Keyed.SetValuesWithFallback tags (Html.p () { "No tags yet" }) (fun tag index ->
            Html.div (class' = "tag") {
                Html.span (class' = "tag-text") { tag }
                Html.button (
                    onClick = fun _ -> removeTag tag,
                    class' = "remove-btn"
                ) {
                    "×"
                }
            }
        )
    }
```

### Map-Based Route Handler

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

let RouteHandler () =
    let routes, setRoutes = Solid.createSignal (Map.ofArray [|
        ("", "Home")
        ("about", "About")
        ("contact", "Contact")
    |])

    let currentRoute, setCurrentRoute = Solid.createSignal "Home"

    Html.nav (class' = "nav") {
        Keyed.MapEntries routes (fun route name index ->
            let isActive = currentRoute() = name()

            Html.button (
                onClick = fun _ -> setCurrentRoute name(),
                class' = sprintf "nav-item %s" (if isActive then "active" else "")
            ) {
                name()
            }
        )
    }

    Html.div (class' = "content") {
        sprintf "Current route: %s" currentRoute()
    }
```

### Keyed List with Editable Items

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

type EditableItem = {
    id: int
    text: string
}

let EditableList () =
    let items, setItems = Solid.createSignal [|
        { id = 1; text = "First item" }
        { id = 2; text = "Second item" }
        { id = 3; text = "Third item" }
    |]

    let updateItem (id: int) (newText: string) =
        setItems (fun is ->
            is |> Array.map (fun i ->
                if i.id = id then { i with text = newText } else i
            )
        )

    let addItem () =
        let maxId = items() |> Array.map (fun i -> i.id) |> Array.max
        setItems (Array.append items() [| { id = maxId + 1; text = "New item" } |])

    let removeItem (id: int) =
        setItems (fun is -> is |> Array.filter (fun i -> i.id <> id))

    Html.div (class' = "editable-list") {
        Html.h2 () { "Editable List" }

        Html.button (
            onClick = addItem,
            class' = "add-btn"
        ) {
            "Add Item"
        }

        Keyed.KeyWithFallback items (fun item -> item().id) (Html.p () { "No items" }) (fun item index ->
            Html.div (class' = "list-item") {
                Html.input (
                    type' = "text",
                    value = item().text,
                    onChange = fun e ->
                        updateItem item().id ((e.target :?> HTMLInputElement).value)
                ) {}

                Html.button (
                    onClick = fun _ -> removeItem item().id,
                    class' = "remove-btn"
                ) {
                    "Delete"
                }
            }
        )
    }
```

### Transition Group with Rerun

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Keyed

// Using with solid-transition-group
let TransitionWithRerun () =
    let visible, setVisible = Solid.createSignal true
    let count, setCount = Solid.createSignal 1

    Html.div () {
        Html.button (
            onClick = fun _ -> setVisible (not visible())
        ) {
            if visible() then "Hide" else "Show"
        }

        Solid.Show (``when`` = visible) {
            Html.div (class' = "transition-container") {
                Keyed.RerunArray [| count |] {
                    Html.button (
                        onClick = fun _ -> setCount (count() + 1),
                        class' = "animated-button"
                    ) {
                        sprintf "Count: %d" count()
                    }
                }
            }
        }
    }
```

## API Reference

### Primitives

| Function | Type Signature |
|----------|---------------|
| `keyArray` | `Accessor<'T array option> -> ('T -> int -> 'K) -> (Accessor<'T> -> Accessor<int> -> 'U) -> Accessor<'U array>` |
| `keyArrayWithFallback` | `Accessor<'T array option> -> ('T -> int -> 'K) -> (Accessor<'T> -> Accessor<int> -> 'U) -> {| fallback: Accessor<'U> |} -> Accessor<'U array>` |

### Key Component

| Function | Type Signature |
|----------|---------------|
| `Keyed.Key<'T, 'K>` | `(Accessor<'T array>, 'T -> 'K) -> (Accessor<'T> -> Accessor<int> -> JSX.Element) -> JSX.Element` |
| `Keyed.KeyBy<'T>` | `(Accessor<'T array>, string) -> (Accessor<'T> -> Accessor<int> -> JSX.Element) -> JSX.Element` |
| `Keyed.KeyWithFallback<'T, 'K>` | `(Accessor<'T array>, 'T -> 'K, JSX.Element) -> (Accessor<'T> -> Accessor<int> -> JSX.Element) -> JSX.Element` |
| `Keyed.KeyByWithFallback<'T>` | `(Accessor<'T array>, string, JSX.Element) -> (Accessor<'T> -> Accessor<int> -> JSX.Element) -> JSX.Element` |

### Entries Component

| Function | Type Signature |
|----------|---------------|
| `Keyed.Entries<'V>` | `obj -> (string -> Accessor<'V> -> Accessor<int> -> JSX.Element) -> JSX.Element` |
| `Keyed.EntriesWithFallback<'V>` | `(obj, JSX.Element) -> (string -> Accessor<'V> -> Accessor<int> -> JSX.Element) -> JSX.Element` |

### MapEntries Component

| Function | Type Signature |
|----------|---------------|
| `Keyed.MapEntries<'K, 'V>` | `JS.Map<'K, 'V> -> ('K -> Accessor<'V> -> Accessor<int> -> JSX.Element) -> JSX.Element` |
| `Keyed.MapEntriesWithFallback<'K, 'V>` | `(JS.Map<'K, 'V>, JSX.Element) -> ('K -> Accessor<'V> -> Accessor<int> -> JSX.Element) -> JSX.Element` |

### SetValues Component

| Function | Type Signature |
|----------|---------------|
| `Keyed.SetValues<'T>` | `JS.Set<'T> -> ('T -> Accessor<int> -> JSX.Element) -> JSX.Element` |
| `Keyed.SetValuesWithFallback<'T>` | `(JS.Set<'T>, JSX.Element) -> ('T -> Accessor<int> -> JSX.Element) -> JSX.Element` |

### Rerun Component

| Function | Type Signature |
|----------|---------------|
| `Keyed.Rerun<'T>` | `'T -> JSX.Element` |
| `Keyed.RerunOn<'T>` | `Accessor<'T> -> JSX.Element` |
| `Keyed.RerunWith<'T>` | `Accessor<'T> -> ('T -> 'T option -> JSX.Element) -> JSX.Element` |
| `Keyed.RerunArray` | `Accessor<obj> array -> JSX.Element` |

## Demo

- Key demo: https://codesandbox.io/s/solid-primitives-keyed-key-demo-gh7gd?file=/index.tsx
- Rerun demo: https://codesandbox.io/s/solid-primitives-keyed-rerun-demo-14vjr?file=/index.tsx

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
