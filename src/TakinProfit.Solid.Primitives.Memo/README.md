<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Memo" alt="Solid Primitives Memo">
</p>

# @solid-primitives/memo

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/memo?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/memo)
[![size](https://img.shields.io/npm/v/@solid-primitives/memo?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/memo)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-3.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Collection of custom `createMemo` primitives that extend functionality while keeping usage similar.

- [`createLatest`](#createlatest) - Combined memo of list of sources, returns value of last updated
- [`createLatestMany`](#createlatestmany) - Combined memo of list of sources, returns values of last updated
- [`createWritableMemo`](#createwritablememo) - Memo with overwritable setter
- [`createLazyMemo`](#createlazymemo) - Lazily evaluated memo
- [`createPureReaction`](#createpurereaction) - Reaction that runs before render (non-batching)
- [`createMemoCache`](#creatememocache) - Cached memo with key-based caching
- [`createReducer`](#createreducer) - Predictable state updates (React's useReducer equivalent)

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Memo
femto --resolve
```

## Types

### MemoOptions

Options for memo primitives.

```fsharp
type MemoOptions<'T> = {
    name: string option           // Debug name
    equals: ('T -> 'T -> bool) option  // Custom equality
}
```

Helper module:

```fsharp
module MemoOptions =
    let empty<'T>() : MemoOptions<'T>
    let withName<'T>(name: string) : MemoOptions<'T>
    let withEquals<'T>(equals: 'T -> 'T -> bool) : MemoOptions<'T>
```

### EffectOptions

Options for effect-like primitives.

```fsharp
type EffectOptions = {
    name: string option  // Debug name
}
```

Helper module:

```fsharp
module EffectOptions =
    let empty : EffectOptions
    let withName(name: string) : EffectOptions
```

### CacheOptions

Options for memo cache.

```fsharp
type CacheOptions<'T> = {
    size: int option           // Maximum cache size
    name: string option       // Debug name
    equals: ('T -> 'T -> bool) option  // Custom equality
}
```

Helper module:

```fsharp
module CacheOptions =
    let empty<'T>() : CacheOptions<'T>
    let withSize<'T>(size: int) : CacheOptions<'T>
```

## API

### createLatest

Combined memo of multiple sources. Last updated source will be the value of returned signal.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

let count, setCount = Solid.createSignal 1
let text, setText = Solid.createSignal "hello"

let lastUpdated = createLatest [| count :> obj; text :> obj |]
lastUpdated() // => "hello"

setCount 4
lastUpdated() // => 4
```

**Type signature:**
```fsharp
let createLatest (sources: Accessor<'T> array) : Accessor<'T>
let createLatestWithOptions (sources: Accessor<'T> array) (options: MemoOptions<'T>) : Accessor<'T>
```

### createLatestMany

Combined memo of multiple sources. Returns values of sources updated in last tick.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

let count, setCount = Solid.createSignal 1
let text, setText = Solid.createSignal "hello"

let lastUpdated = createLatestMany [| count :> obj; text :> obj |]
lastUpdated() // => [| 1; "hello" |]

setCount 4
lastUpdated() // => [| 4 |]
```

**Type signature:**
```fsharp
let createLatestMany (sources: Accessor<'T> array) : Accessor<'T array>
let createLatestManyWithOptions (sources: Accessor<'T> array) (options: EffectOptions) : Accessor<'T array>
```

### createWritableMemo

Solid's `createMemo` which value can be overwritten by a setter.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

let count, setCount = Solid.createSignal 1
let result, setResult = createWritableMemo (fun () -> count() * 2)

result() // => 2
setResult 5  // overwrites calculation result
result() // => 5
```

**Type signature:**
```fsharp
let createWritableMemo (fn: unit -> 'T) : Accessor<'T> * ('T -> unit)
let createWritableMemoWithValue (fn: 'T -> 'T) (value: 'T) : Accessor<'T> * ('T -> unit)
let createWritableMemoWithOptions (fn: 'T -> 'T) (value: 'T) (options: MemoOptions<'T>) : Accessor<'T> * ('T -> unit)
```

### createLazyMemo

Lazily evaluated `createMemo`. Will run calculation only if being listened to.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

let double = createLazyMemo (fun () -> count() * 2)
double() // => calculated value
```

With previous value:

```fsharp
let memo = createLazyMemoWithPrev (fun prev -> count() + prev) 123
memo() // => calculated value
```

**Type signature:**
```fsharp
let createLazyMemo (calc: unit -> 'T) : Accessor<'T>
let createLazyMemoWithPrev (calc: 'T -> 'T) (value: 'T) : Accessor<'T>
let createLazyMemoWithOptions (calc: 'T -> 'T) (value: 'T) (options: EffectOptions) : Accessor<'T>
```

### createPureReaction

Solid's `createReaction` that is based on pure computation (runs before render, and is non-batching).

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

let count, setCount = Solid.createSignal 0

let track = createPureReaction (fun () ->
    printfn "Triggered!"
)

track (fun () -> count() |> ignore)
setCount 1  // triggers callback

// Note: sources need to be re-tracked every time
setCount 2  // doesn't trigger callback (not tracked)
```

**Type signature:**
```fsharp
let createPureReaction (onInvalidate: unit -> unit) : ((unit -> unit) -> unit)
let createPureReactionWithOptions (onInvalidate: unit -> unit) (options: EffectOptions) : ((unit -> unit) -> unit)
```

### createMemoCache

Custom, lazily-evaluated, cached memo. Caching is based on a key.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

let count, setCount = Solid.createSignal 1

let double = createMemoCache count (fun n _ -> n * 2)
double() // => 2 (cached for key=1)
```

With options:

```fsharp
let double = createMemoCacheWithOptions count (fun n _ -> n * 2) (CacheOptions.withSize 10)
```

Without upfront key:

```fsharp
let double = createMemoCacheKeyless (fun n _ -> n * 2)
double 5  // => 10 (cached for key=5)
```

**Type signature:**
```fsharp
let createMemoCache (key: Accessor<'Key>) (calc: 'Key -> 'Value option -> 'Value) : Accessor<'Value>
let createMemoCacheWithOptions (key: Accessor<'Key>) (calc: 'Key -> 'Value option -> 'Value) (options: CacheOptions<'Value>) : Accessor<'Value>
let createMemoCacheKeyless (calc: 'Key -> 'Value option -> 'Value) : ('Key -> 'Value)
let createMemoCacheKeylessWithOptions (calc: 'Key -> 'Value option -> 'Value) (options: CacheOptions<'Value>) : ('Key -> 'Value)
```

### createReducer

Primitive for updating signal in a predictable way. SolidJS equivalent of React's `useReducer`.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

let count, double = createReducer (fun c -> c * 2) 1

count() // => 1
double()
count() // => 2
double()
count() // => 4
```

With action:

```fsharp
let dispatcher state action =
    match action with
    | "double" -> state * 2
    | "increment" -> state + 1
    | _ -> state

let count, dispatch = createReducerWithAction dispatcher 1
dispatch "double"
count() // => 2
```

**Type signature:**
```fsharp
let createReducer (dispatcher: 'State -> 'State) (initialValue: 'State) : Accessor<'State> * (unit -> unit)
let createReducerWithAction (dispatcher: 'State -> 'Action -> 'State) (initialValue: 'State) : Accessor<'State> * ('Action -> unit)
let createReducerWithArgs (dispatcher: 'State -> 'A -> 'B -> 'State) (initialValue: 'State) : Accessor<'State> * ('A -> 'B -> unit)
```

## Helper Functions

### createWritableMemoFromProp

Create a writable memo from a prop (useful for child components).

```fsharp
let selectedId, setSelectedId = createWritableMemoFromProp (fun () -> props.selectedId)
```

### createCounter

Create a simple counter reducer.

```fsharp
let count, increment, decrement = createCounter 0
count() // => 0
increment()
count() // => 1
```

### createToggle

Create a toggle reducer.

```fsharp
let active, toggle = createToggle false
active() // => false
toggle()
active() // => true
```

**Type signatures:**
```fsharp
let inline createWritableMemoFromProp (getProp: unit -> 'T) : Accessor<'T> * ('T -> unit)
let inline createCounter (initial: int) : Accessor<int> * (unit -> unit) * (unit -> unit)
let inline createToggle (initial: bool) : Accessor<bool> * (unit -> unit)
```

## Real-World Examples

### Latest Updated Value

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

let LatestValueTracker () =
    let count, setCount = Solid.createSignal 0
    let text, setText = Solid.createSignal ""
    let active, setActive = Solid.createSignal false

    let latest = createLatest [| count :> obj; text :> obj; active :> obj |]

    Html.div (class' = "tracker") {
        Html.h2 () { "Latest Update" }

        Html.div (class' = "controls") {
            Html.button (onClick = fun _ -> setCount (count() + 1)) { "Increment" }
            Html.input (value = text(), onChange = fun e -> setText ((e.target :?> HTMLInputElement).value)) {}
            Html.button (onClick = fun _ -> setActive (not active())) {
                if active() then "Deactivate" else "Activate"
            }
        }

        Html.div (class' = "latest") {
            sprintf "Latest value: %A" latest()
        }
    }
```

### Writable Memo for Props

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

type ChildProps = {
    selectedId: string
}

let Child (props: ChildProps) =
    let selectedId, setSelectedId = createWritableMemo (fun () -> props.selectedId)

    Html.div (class' = "child") {
        Html.p () { sprintf "Selected ID: %s" selectedId() }
        Html.button (onClick = fun _ -> setSelectedId "1") { "Select 1" }
        Html.button (onClick = fun _ -> setSelectedId "2") { "Select 2" }
    }
```

### Lazy Computed Value

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

let LazyComputed () =
    let count, setCount = Solid.createSignal 0

    // Only calculates when accessed
    let expensive = createLazyMemo (fun () ->
        printfn "Calculating..."
        System.Threading.Thread.Sleep 100  // Simulate expensive work
        count() * 1000
    )

    Html.div (class' = "lazy-demo") {
        Html.button (onClick = fun _ -> setCount (count() + 1)) {
            sprintf "Count: %d" count()
        }

        Html.button (onClick = fun _ ->
            printfn "Accessing expensive value..."
            let value = expensive()
            printfn "Value: %d" value
        ) {
            "Compute"
        }
    }
```

### Memo Cache for Expensive Calculations

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

let MemoCacheDemo () =
    let input, setInput = Solid.createSignal ""

    // Cache expensive calculations based on input
    let cached = createMemoCache input (fun text _ ->
        printfn "Calculating for: %s" text
        // Simulate expensive calculation
        text.ToUpper()
    )

    Html.div (class' = "cache-demo") {
        Html.input (
            value = input(),
            onChange = fun e -> setInput ((e.target :?> HTMLInputElement).value),
            placeholder = "Enter text..."
        ) {}

        Html.p () {
            sprintf "Cached result: %s" cached()
        }
    }
```

### State Reducer

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

type CounterState = {
    count: int
    step: int
}

type CounterAction =
    | Increment
    | Decrement
    | SetStep of int

let reducer (state: CounterState) (action: CounterAction) : CounterState =
    match action with
    | Increment -> { state with count = state.count + state.step }
    | Decrement -> { state with count = state.count - state.step }
    | SetStep step -> { state with step = step }

let ReducerCounter () =
    let state, dispatch = createReducerWithAction reducer {| count = 0; step = 1 |}

    Html.div (class' = "reducer-counter") {
        Html.h2 () { sprintf "Count: %d" state().count }
        Html.p () { sprintf "Step: %d" state().step }

        Html.button (onClick = fun _ -> dispatch Increment) { "+" }
        Html.button (onClick = fun _ -> dispatch Decrement) { "-" }

        Html.div () {
            Html.button (onClick = fun _ -> dispatch (SetStep 1)) { "Step 1" }
            Html.button (onClick = fun _ -> dispatch (SetStep 5)) { "Step 5" }
            Html.button (onClick = fun _ -> dispatch (SetStep 10)) { "Step 10" }
        }
    }
```

### Form State with Reducer

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

type FormState = {
    name: string
    email: string
    age: int
}

type FormAction =
    | UpdateName of string
    | UpdateEmail of string
    | UpdateAge of int
    | Reset

let formReducer (state: FormState) (action: FormAction) : FormState =
    match action with
    | UpdateName name -> { state with name = name }
    | UpdateEmail email -> { state with email = email }
    | UpdateAge age -> { state with age = age }
    | Reset -> {| name = ""; email = ""; age = 0 |}

let FormComponent () =
    let state, dispatch = createReducerWithAction formReducer {| name = ""; email = ""; age = 0 |}

    Html.form (class' = "form") {
        Html.div (class' = "field") {
            Html.label () { "Name:" }
            Html.input (
                type' = "text",
                value = state().name,
                onChange = fun e ->
                    dispatch (UpdateName ((e.target :?> HTMLInputElement).value))
            ) {}
        }

        Html.div (class' = "field") {
            Html.label () { "Email:" }
            Html.input (
                type' = "email",
                value = state().email,
                onChange = fun e ->
                    dispatch (UpdateEmail ((e.target :?> HTMLInputElement).value))
            ) {}
        }

        Html.div (class' = "field") {
            Html.label () { "Age:" }
            Html.input (
                type' = "number",
                value = string state().age,
                onChange = fun e ->
                    match System.Int32.TryParse(((e.target :?> HTMLInputElement).value)) with
                    | true, age -> dispatch (UpdateAge age)
                    | false -> ()
            ) {}
        }

        Html.button (
            type' = "button",
            onClick = fun _ -> dispatch Reset
        ) {
            "Reset Form"
        }

        Html.div (class' = "state-preview") {
            sprintf "State: %A" state()
        }
    }
```

### Multiple Sources Tracker

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

let MultiSourceTracker () =
    let source1, setSource1 = Solid.createSignal "A"
    let source2, setSource2 = Solid.createSignal "B"
    let source3, setSource3 = Solid.createSignal "C"

    let latestMany = createLatestMany [| source1 :> obj; source2 :> obj; source3 :> obj |]

    Html.div (class' = "multi-tracker") {
        Html.h2 () { "Multi-Source Tracker" }

        Html.div (class' = "controls") {
            Html.button (onClick = fun _ -> setSource1 "X") { "Set Source 1" }
            Html.button (onClick = fun _ -> setSource2 "Y") { "Set Source 2" }
            Html.button (onClick = fun _ -> setSource3 "Z") { "Set Source 3" }
        }

        Html.div (class' = "updates") {
            sprintf "Last updated: %A" latestMany()
        }
    }
```

### Toggle State

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

let ToggleSwitch () =
    let enabled, toggle = createToggle false

    Html.div (class' = "toggle-switch") {
        Html.button (
            class' = sprintf "toggle %s" (if enabled() then "on" else "off"),
            onClick = toggle
        ) {
            if enabled() then "ON" else "OFF"
        }
    }
```

### Counter with Increment/Decrement

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Memo

let CounterComponent () =
    let count, increment, decrement = createCounter 0

    Html.div (class' = "counter") {
        Html.button (onClick = decrement) { "-" }
        Html.span () { sprintf "%d" count() }
        Html.button (onClick = increment) { "+" }
    }
```

## API Reference

### Memo Primitives

| Function | Type Signature |
|----------|---------------|
| `createLatest` | `Accessor<'T> array -> Accessor<'T>` |
| `createLatestWithOptions` | `Accessor<'T> array -> MemoOptions<'T> -> Accessor<'T>` |
| `createLatestMany` | `Accessor<'T> array -> Accessor<'T array>` |
| `createLatestManyWithOptions` | `Accessor<'T> array -> EffectOptions -> Accessor<'T array>` |
| `createWritableMemo` | `(unit -> 'T) -> Accessor<'T> * ('T -> unit)` |
| `createWritableMemoWithValue` | `('T -> 'T) -> 'T -> Accessor<'T> * ('T -> unit)` |
| `createWritableMemoWithOptions` | `('T -> 'T) -> 'T -> MemoOptions<'T> -> Accessor<'T> * ('T -> unit)` |
| `createLazyMemo` | `(unit -> 'T) -> Accessor<'T>` |
| `createLazyMemoWithPrev` | `('T -> 'T) -> 'T -> Accessor<'T>` |
| `createLazyMemoWithOptions` | `('T -> 'T) -> 'T -> EffectOptions -> Accessor<'T>` |
| `createPureReaction` | `(unit -> unit) -> ((unit -> unit) -> unit)` |
| `createPureReactionWithOptions` | `(unit -> unit) -> EffectOptions -> ((unit -> unit) -> unit)` |
| `createMemoCache` | `Accessor<'Key> -> ('Key -> 'Value option -> 'Value) -> Accessor<'Value>` |
| `createMemoCacheWithOptions` | `Accessor<'Key> -> ('Key -> 'Value option -> 'Value) -> CacheOptions<'Value> -> Accessor<'Value>` |
| `createMemoCacheKeyless` | `('Key -> 'Value option -> 'Value) -> ('Key -> 'Value)` |
| `createMemoCacheKeylessWithOptions` | `('Key -> 'Value option -> 'Value) -> CacheOptions<'Value> -> ('Key -> 'Value)` |
| `createReducer` | `('State -> 'State) -> 'State -> Accessor<'State> * (unit -> unit)` |
| `createReducerWithAction` | `('State -> 'Action -> 'State) -> 'State -> Accessor<'State> * ('Action -> unit)` |
| `createReducerWithArgs` | `('State -> 'A -> 'B -> 'State) -> 'State -> Accessor<'State> * ('A -> 'B -> unit)` |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `createWritableMemoFromProp` | `(unit -> 'T) -> Accessor<'T> * ('T -> unit)` |
| `createCounter` | `int -> Accessor<int> * (unit -> unit) * (unit -> unit)` |
| `createToggle` | `bool -> Accessor<bool> * (unit -> unit)` |

### Options Helpers

| Module | Function | Type Signature |
|---------|----------|---------------|
| `MemoOptions` | `empty` | `unit -> MemoOptions<'T>` |
| `MemoOptions` | `withName` | `string -> MemoOptions<'T>` |
| `MemoOptions` | `withEquals` | `('T -> 'T -> bool) -> MemoOptions<'T>` |
| `EffectOptions` | `empty` | `EffectOptions` |
| `EffectOptions` | `withName` | `string -> EffectOptions` |
| `CacheOptions` | `empty` | `unit -> CacheOptions<'T>` |
| `CacheOptions` | `withSize` | `int -> CacheOptions<'T>` |

## Important Notes

### Lazy Memo Limitations

- Does NOT support custom `equals` function (always set to `false`)
- Always notifies observers to read and evaluate (cannot eagerly check equality)
- Implementation always executes with owner context it was created under (won't activate Suspense below creation point)
- Wrap with `runWithOwner` for ownerless behavior

### When You May Not Need Lazy Memo

Consider improving data architecture instead - create memos only where you intend to use them:

```fsharp
// Instead of:
let double = createLazyMemo (fun () -> count() * 2)

// Consider:
let getDouble (n: int) = n * 2
// Only create memo where needed
let double = Solid.createMemo (fun () -> getDouble (count()))
```

## Demos

- [Memo Demo](https://codesandbox.io/s/solid-primitives-memo-demo-3w0oz?file=/index.tsx)
- [Reducer Demo](https://codesandbox.io/s/solid-primitives-reducer-demo-7nrfs2?file=/index.tsx)

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
