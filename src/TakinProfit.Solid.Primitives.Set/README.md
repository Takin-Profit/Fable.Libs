<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Set" alt="Solid Primitives Set">
</p>

# @solid-primitives/set

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/set?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/set)
[![version](https://img.shields.io/npm/v/@solid-primitives/set?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/set)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-2.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

The JavaScript built-in `Set` & `WeakSet` data structures as reactive signals.

- [`ReactiveSet`](#reactiveset) - A reactive version of JavaScript built-in `Set` class
- [`ReactiveWeakSet`](#reactiveweakset) - A reactive version of JavaScript built-in `WeakSet` class

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Set
femto --resolve
```

## Types

### ReactiveSet<'T>

A reactive version of Set data structure. All reads (has, size) are signals, all writes (add, delete) cause updates.

```fsharp
[<AllowNullLiteral>]
type ReactiveSet<'T> =
    abstract size: int with get          // Gets number of elements (reactive)
    abstract has: value: 'T -> bool     // Checks if a value exists (reactive)
    abstract add: value: 'T -> ReactiveSet<'T>    // Adds a value
    abstract delete: value: 'T -> bool   // Deletes a value
    abstract clear: unit -> unit          // Clears all elements
    abstract forEach: callback: ('T -> 'T -> unit) -> unit  // Iterates over elements
    abstract keys: unit -> 'T seq      // Returns iterator of keys
    abstract values: unit -> 'T seq    // Returns iterator of values (reactive)
    abstract entries: unit -> ('T * 'T) seq  // Returns iterator of entries (reactive)
```

### ReactiveWeakSet<'T>

A reactive version of WeakSet data structure. All reads (has) are signals, all writes (add, delete) cause updates.

**Note:** WeakSet does not have size, keys(), values(), entries() or forEach().

```fsharp
[<AllowNullLiteral>]
type ReactiveWeakSet<'T> =
    abstract has: value: 'T -> bool     // Checks if a value exists (reactive)
    abstract add: value: 'T -> ReactiveWeakSet<'T>    // Adds a value
    abstract delete: value: 'T -> bool   // Deletes a value
```

## API

### ReactiveSet

A reactive version of a JavaScript built-in `Set` class.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

let set = ReactiveSet.createFrom [| 1; 1; 2; 3 |]

// Listen for changes reactively
Solid.createEffect (fun () ->
    printfn "Size: %d" set.size
    printfn "Has 2: %b" (set.has 2)
    printfn "Values: %A" (set.values() |> Seq.toList)
)

// Apply changes like normal Set
set.add(4) |> ignore
set.delete(2) |> ignore
set.clear()
```

**Type signatures:**
```fsharp
type ReactiveSet =
    static member create<'T> () : ReactiveSet<'T>
    static member createFrom<'T> (values: 'T array) : ReactiveSet<'T>
```

### ReactiveWeakSet

A reactive version of a JavaScript built-in `WeakSet` class.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

let set = ReactiveWeakSet.createFrom [| box 1; box 1; box 2; box 3 |]

// Listen for changes reactively
Solid.createEffect (fun () ->
    printfn "Has 2: %b" (set.has (box 2))
)

// Apply changes like normal Set
set.add(box 4) |> ignore
set.delete(box 2) |> ignore
```

**Type signatures:**
```fsharp
type ReactiveWeakSet =
    static member create<'T> () : ReactiveWeakSet<'T>
    static member createFrom<'T> (values: 'T array) : ReactiveWeakSet<'T>
```

## Helper Functions

### createReactiveSet<'T>

Create an empty ReactiveSet.

```fsharp
let set = createReactiveSet<int>()
```

**Type signature:**
```fsharp
let createReactiveSet<'T> () : ReactiveSet<'T>
```

### createReactiveSetFrom<'T>

Create a ReactiveSet from initial values.

```fsharp
let set = createReactiveSetFrom [1; 2; 3]
```

**Type signature:**
```fsharp
let createReactiveSetFrom<'T> (values: 'T list) : ReactiveSet<'T>
```

### createReactiveWeakSet<'T>

Create an empty ReactiveWeakSet.

```fsharp
let set = createReactiveWeakSet<obj>()
```

**Type signature:**
```fsharp
let createReactiveWeakSet<'T> () : ReactiveWeakSet<'T>
```

### createReactiveWeakSetFrom<'T>

Create a ReactiveWeakSet from initial values.

```fsharp
let set = createReactiveWeakSetFrom [box 1; box 2; box 3]
```

**Type signature:**
```fsharp
let createReactiveWeakSetFrom<'T> (values: 'T list) : ReactiveWeakSet<'T>
```

### toList<'T>

Convert ReactiveSet to a list.

```fsharp
let items = toList set
```

**Type signature:**
```fsharp
let toList<'T> (set: ReactiveSet<'T>) : 'T list
```

### toArray<'T>

Convert ReactiveSet to an array.

```fsharp
let items = toArray set
```

**Type signature:**
```fsharp
let toArray<'T> (set: ReactiveSet<'T>) : 'T array
```

### contains<'T>

Check if ReactiveSet contains a value.

```fsharp
if contains 5 set then
    printfn "Contains 5"
```

**Type signature:**
```fsharp
let contains<'T> (value: 'T) (set: ReactiveSet<'T>) : bool
```

### isEmpty<'T>

Check if ReactiveSet is empty.

```fsharp
if isEmpty set then
    printfn "Set is empty"
```

**Type signature:**
```fsharp
let isEmpty<'T> (set: ReactiveSet<'T>) : bool
```

### addValue<'T>

Add a value to ReactiveSet (returns unit for pipeline).

```fsharp
addValue 5 set
```

**Type signature:**
```fsharp
let addValue<'T> (value: 'T) (set: ReactiveSet<'T>) : unit
```

### removeValue<'T>

Remove a value from ReactiveSet (returns unit for pipeline).

```fsharp
removeValue 5 set
```

**Type signature:**
```fsharp
let removeValue<'T> (value: 'T) (set: ReactiveSet<'T>) : unit
```

### toggle<'T>

Toggle a value in ReactiveSet (add if missing, remove if present).

```fsharp
toggle 5 set
```

**Type signature:**
```fsharp
let toggle<'T> (value: 'T) (set: ReactiveSet<'T>) : unit
```

### addMany<'T>

Add multiple values to ReactiveSet.

```fsharp
addMany [5; 6; 7] set
```

**Type signature:**
```fsharp
let addMany<'T> (values: 'T seq) (set: ReactiveSet<'T>) : unit
```

### removeMany<'T>

Remove multiple values from ReactiveSet.

```fsharp
removeMany [5; 6; 7] set
```

**Type signature:**
```fsharp
let removeMany<'T> (values: 'T seq) (set: ReactiveSet<'T>) : unit
```

## Real-World Examples

### Basic ReactiveSet

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

let BasicReactiveSetExample () =
    let numbers = createReactiveSet<int>()

    Solid.createEffect (fun () ->
        printfn "Set size: %d" numbers.size
    )

    Html.div () {
        Html.button (onClick = fun _ -> addValue 1 numbers) {
            "Add 1"
        }

        Html.button (onClick = fun _ -> addValue 2 numbers) {
            "Add 2"
        }

        Html.button (onClick = fun _ -> addValue 3 numbers) {
            "Add 3"
        }

        Html.button (onClick = fun _ -> numbers.clear()) {
            "Clear"
        }

        Html.p () {
            sprintf "Numbers: %A" (toList numbers)
        }
    }
```

### Toggle Items

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

let ToggleItemsExample () =
    let items = createReactiveSetFrom ["Apple"; "Banana"; "Cherry"]
    let newItem, setNewItem = Solid.createSignal ""

    let toggleItem item =
        toggle item items

    Html.div () {
        Html.ul () {
            Solid.For (each = items.values() |> Seq.toArray, children = fun item _ ->
                Html.li (
                    onClick = fun _ -> toggleItem item,
                    class' = "clickable"
                ) {
                    item
                }
            )
        }

        Html.input (
            value = newItem(),
            onChange = fun e -> setNewItem ((e.target :?> HTMLInputElement).value),
            placeholder = "New item"
        ) {}

        Html.button (onClick = fun _ ->
            if newItem() <> "" then
                toggle (newItem()) items
                setNewItem ""
        ) {
            "Toggle"
        }
    }
```

### Reactive Filtering

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

let ReactiveFilteringExample () =
    let allItems = createReactiveSetFrom [1 .. 10]
    let filter, setFilter = Solid.createSignal ""

    let filteredItems = Solid.createMemo (fun () ->
        let f = filter()
        allItems.values()
        |> Seq.filter (fun item ->
            f = "" || (string item).Contains(f)
        )
        |> Seq.toArray
    )

    Html.div () {
        Html.input (
            value = filter(),
            onChange = fun e -> setFilter ((e.target :?> HTMLInputElement).value),
            placeholder = "Filter..."
        ) {}

        Html.ul () {
            Solid.For (each = filteredItems, children = fun item _ ->
                Html.li () { string item }
            )
        }

        Html.p () {
            sprintf "Showing %d of %d items" filteredItems.Length allItems.size
        }
    }
```

### Multi-Select Component

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

type Item =
    { id: int
      name: string }

let availableItems = [|
    { id = 1; name = "Item 1" }
    { id = 2; name = "Item 2" }
    { id = 3; name = "Item 3" }
    { id = 4; name = "Item 4" }
|]

let MultiSelectExample () =
    let selected = createReactiveSet<Item>()

    let toggleSelection item =
        if contains item selected then
            removeValue item selected
        else
            addValue item selected

    let isAllSelected =
        Solid.createMemo (fun () -> selected.size = availableItems.Length)

    let selectAll () =
        addMany availableItems selected

    let clearAll () =
        selected.clear()

    Html.div () {
        Html.button (onClick = fun _ -> selectAll()) {
            "Select All"
        }

        Html.button (onClick = fun _ -> clearAll()) {
            "Clear All"
        }

        Html.p () {
            sprintf "Selected: %d of %d" selected.size availableItems.Length
        }

        Html.ul () {
            Solid.For (each = availableItems, children = fun item _ ->
                Html.li (
                    onClick = fun _ -> toggleSelection item,
                    class' = sprintf "item %s" (if contains item selected then "selected" else "")
                ) {
                    item.name
                }
            )
        }
    }
```

### ReactiveSet with Initial Values

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

let ReactiveSetWithInitialValuesExample () =
    let items = createReactiveSetFrom ["Red"; "Green"; "Blue"]
    let newItem, setNewItem = Solid.createSignal "Yellow"

    Html.div () {
        Html.input (
            value = newItem(),
            onChange = fun e -> setNewItem ((e.target :?> HTMLInputElement).value),
            placeholder = "New color"
        ) {}

        Html.button (onClick = fun _ ->
            if newItem() <> "" then
                addValue (newItem()) items
        ) {
            "Add Color"
        }

        Html.ul () {
            Solid.For (each = items.values() |> Seq.toArray, children = fun color _ ->
                Html.li (
                    onClick = fun _ -> removeValue color items
                ) {
                    color
                }
            )
        }

        Html.p () {
            sprintf "Total colors: %d" items.size
        }
    }
```

### Size-Dependent UI

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

let SizeDependentUIExample () =
    let tags = createReactiveSetFrom ["react"; "solid"; "fable"]

    let isLargeSet = Solid.createMemo (fun () -> tags.size >= 5)

    Html.div () {
        Html.p (class' = sprintf "count %s" (if isLargeSet() then "large" else "small")) {
            sprintf "Tags: %d" tags.size
        }

        Solid.Show (``when`` = (fun () -> isLargeSet())) {
            Html.p (class' = "warning") {
                "You have many tags!"
            }
        }

        Html.ul () {
            Solid.For (each = tags.values() |> Seq.toArray, children = fun tag _ ->
                Html.li (
                    onClick = fun _ -> removeValue tag tags
                ) {
                    tag
                }
            )
        }

        Html.button (onClick = fun _ -> addValue "javascript" tags) {
            "Add Tag"
        }
    }
```

### Set Operations

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

let SetOperationsExample () =
    let setA = createReactiveSetFrom [1; 2; 3; 4]
    let setB = createReactiveSetFrom [3; 4; 5; 6]

    // Union of two sets
    let union = Solid.createMemo (fun () ->
        [| setA.values() |> Seq.toArray; setB.values() |> Seq.toArray |]
        |> Array.concat
        |> Set.ofArray
    )

    // Intersection of two sets
    let intersection = Solid.createMemo (fun () ->
        setA.values()
        |> Seq.filter (fun x -> contains x setB)
        |> Set.ofSeq
    )

    Html.div () {
        Html.h3 () { "Set A" }
        Html.ul () {
            Solid.For (each = setA.values() |> Seq.toArray, children = fun item _ ->
                Html.li () { string item }
            )
        }

        Html.h3 () { "Set B" }
        Html.ul () {
            Solid.For (each = setB.values() |> Seq.toArray, children = fun item _ ->
                Html.li () { string item }
            )
        }

        Html.h3 () { "Union" }
        Html.ul () {
            Solid.For (each = union() |> Set.toArray, children = fun item _ ->
                Html.li () { string item }
            )
        }

        Html.h3 () { "Intersection" }
        Html.ul () {
            Solid.For (each = intersection() |> Set.toArray, children = fun item _ ->
                Html.li () { string item }
            )
        }
    }
```

### Tag Manager

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

let TagManagerExample () =
    let allTags = createReactiveSetFrom ["work"; "personal"; "urgent"]
    let input, setInput = Solid.createSignal ""

    let addTag () =
        if input() <> "" then
            addValue (input().ToLower()) allTags
            setInput ""

    let removeTag tag =
        removeValue tag allTags

    Html.div () {
        Html.input (
            value = input(),
            onChange = fun e -> setInput ((e.target :?> HTMLInputElement).value),
            placeholder = "Add tag..."
        ) {}

        Html.button (onClick = fun _ -> addTag()) {
            "Add"
        }

        Html.div (class' = "tags") {
            Solid.For (each = allTags.values() |> Seq.toArray |> Array.sort, children = fun tag _ ->
                Html.span (
                    class' = "tag",
                    onClick = fun _ -> removeTag tag
                ) {
                    sprintf "%s ×" tag
                }
            )
        }

        Html.p () {
            sprintf "Total tags: %d" allTags.size
        }
    }
```

### Contains Check Example

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

let ContainsCheckExample () =
    let items = createReactiveSetFrom ["apple"; "banana"; "orange"]
    let search, setSearch = Solid.createSignal ""

    let hasItem = Solid.createMemo (fun () ->
        let s = search().ToLower()
        items.values()
        |> Seq.exists (fun item -> item.ToLower() = s)
    )

    Html.div () {
        Html.input (
            value = search(),
            onChange = fun e -> setSearch ((e.target :?> HTMLInputElement).value),
            placeholder = "Search..."
        ) {}

        Html.p (class' = sprintf "result %s" (if hasItem() then "found" else "not-found")) {
            if search() <> "" then
                if hasItem() then
                    sprintf "'%s' is in the set" search()
                else
                    sprintf "'%s' is NOT in the set" search()
            else
                "Enter a search term"
        }

        Html.ul () {
            Solid.For (each = items.values() |> Seq.toArray, children = fun item _ ->
                Html.li () { item }
            )
        }
    }
```

### Bulk Operations

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

let BulkOperationsExample () =
    let items = createReactiveSet<int>()

    let addRange start count =
        [start .. (start + count - 1)]
        |> addMany items

    let removeRange start count =
        [start .. (start + count - 1)]
        |> removeMany items

    Html.div () {
        Html.button (onClick = fun _ -> addRange 1 10) {
            "Add 1-10"
        }

        Html.button (onClick = fun _ -> addRange 11 10) {
            "Add 11-20"
        }

        Html.button (onClick = fun _ -> removeRange 1 5) {
            "Remove 1-5"
        }

        Html.button (onClick = fun _ -> items.clear()) {
            "Clear All"
        }

        Html.p () {
            sprintf "Total items: %d" items.size
        }

        Html.p () {
            sprintf "First 10: %A" (items.values() |> Seq.take 10 |> Seq.toList)
        }
    }
```

### Toggle All Items

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

let ToggleAllItemsExample () =
    let allItems = [1 .. 10] |> Array.map box
    let selected = createReactiveSet<obj>()

    let allSelected = Solid.createMemo (fun () -> selected.size = allItems.Length)

    let toggleAll () =
        if allSelected() then
            selected.clear()
        else
            addMany (Seq.ofArray allItems) selected

    Html.div () {
        Html.button (onClick = fun _ -> toggleAll()) {
            if allSelected() then "Deselect All" else "Select All"
        }

        Html.ul () {
            Solid.For (each = allItems, children = fun item _ ->
                Html.li (
                    onClick = fun _ -> toggle item selected,
                    class' = sprintf "item %s" (if contains item selected then "selected" else "")
                ) {
                    sprintf "Item %A" item
                }
            )
        }

        Html.p () {
            sprintf "Selected: %d / %d" selected.size allItems.Length
        }
    }
```

### Set to Array Conversion

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Set

let SetToArrayConversionExample () =
    let items = createReactiveSetFrom ["A"; "B"; "C"; "D"; "E"]

    let sortedArray = Solid.createMemo (fun () ->
        items.values()
        |> Seq.toArray
        |> Array.sort
    )

    Html.div () {
        Html.h3 () { "As List:" }
        Html.p () {
            sprintf "%A" (toList items)
        }

        Html.h3 () { "As Array:" }
        Html.p () {
            sprintf "%A" (toArray items)
        }

        Html.h3 () { "Sorted Array:" }
        Html.p () {
            sprintf "%A" sortedArray()
        }

        Html.button (onClick = fun _ -> addValue "F" items) {
            "Add F"
        }
    }
```

## API Reference

### Main Types

| Type | Methods |
|------|---------|
| `ReactiveSet<'T>` | `size`, `has`, `add`, `delete`, `clear`, `forEach`, `keys`, `values`, `entries` |
| `ReactiveWeakSet<'T>` | `has`, `add`, `delete` |

### Static Methods

| Type | Method | Type Signature |
|------|---------|---------------|
| `ReactiveSet` | `create<'T>` | `unit -> ReactiveSet<'T>` |
| `ReactiveSet` | `createFrom<'T>` | `'T array -> ReactiveSet<'T>` |
| `ReactiveWeakSet` | `create<'T>` | `unit -> ReactiveWeakSet<'T>` |
| `ReactiveWeakSet` | `createFrom<'T>` | `'T array -> ReactiveWeakSet<'T>` |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `createReactiveSet<'T>` | `unit -> ReactiveSet<'T>` |
| `createReactiveSetFrom<'T>` | `'T list -> ReactiveSet<'T>` |
| `createReactiveWeakSet<'T>` | `unit -> ReactiveWeakSet<'T>` |
| `createReactiveWeakSetFrom<'T>` | `'T list -> ReactiveWeakSet<'T>` |
| `toList<'T>` | `ReactiveSet<'T> -> 'T list` |
| `toArray<'T>` | `ReactiveSet<'T> -> 'T array` |
| `contains<'T>` | `'T -> ReactiveSet<'T> -> bool` |
| `isEmpty<'T>` | `ReactiveSet<'T> -> bool` |
| `addValue<'T>` | `'T -> ReactiveSet<'T> -> unit` |
| `removeValue<'T>` | `'T -> ReactiveSet<'T> -> unit` |
| `toggle<'T>` | `'T -> ReactiveSet<'T> -> unit` |
| `addMany<'T>` | `'T seq -> ReactiveSet<'T> -> unit` |
| `removeMany<'T>` | `'T seq -> ReactiveSet<'T> -> unit` |

## Important Notes

### ReactiveSet Behavior

- All read operations (`size`, `has`, `values`, etc.) are reactive
- All write operations (`add`, `delete`, `clear`) cause updates
- Accessing properties directly in `createEffect` tracks changes

### ReactiveWeakSet Limitations

- Does not have `size` property
- No `keys()`, `values()`, `entries()` or `forEach()` methods
- Only has `has()`, `add()`, and `delete()` methods
- WeakSets hold weak references to objects

### Helper Functions

- Helper functions return `unit` for pipeline operations
- `contains` and `isEmpty` are convenience wrappers
- `addMany` and `removeMany` for bulk operations

### Iteration

- `values()` returns reactive iterator
- Use `Seq.toList` or `Seq.toArray` to convert
- `entries()` returns tuples of `(value, value)`

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
