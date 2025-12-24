<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Promise" alt="Solid Primitives Promise">
</p>

# @solid-primitives/promise

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/promise?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/promise)
[![size](https://img.shields.io/npm/v/@solid-primitives/promise?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/promise)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-2.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Library of reactive primitives and helpers for handling promises.

- [`promiseTimeout`](#promisetimeout) — Creates a promise that resolves (or rejects) after given time
- [`raceTimeout`](#racetimeout) — Combination of `Promise.race()` and `promiseTimeout`
- [`until`](#until) — Promised one-time watch for changes. Await a reactive condition
- [`changed`](#changed) — Resolver for `until` that resolves when source changes

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Promise
femto --resolve
```

## Types

### Until

Promise that can be disposed from outside. Used by `until()` and `raceTimeout()`.

```fsharp
type Until<'T> =
    inherit JS.Promise<'T>
    abstract dispose: unit -> unit
```

## API

### promiseTimeout

Creates a promise that resolves (or rejects) after given time.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

// Use in promise CE to wait
promise {
    do! promiseTimeout 1000  // Wait 1 second
    printfn "Done!"
}
|> Promise.start

// Use with rejection
promise {
    try
        do! promiseTimeoutReject 1000 true "Timeout occurred"
        printfn "Completed!"
    with e ->
        printfn "Error: %A" e  // "Timeout occurred"
}
|> Promise.start
```

**Type signatures:**
```fsharp
let promiseTimeout (ms: int) : JS.Promise<unit>
let promiseTimeoutReject (ms: int) (throwOnTimeout: bool) (reason: string) : JS.Promise<unit>
```

### raceTimeout

Combination of `Promise.race()` and `promiseTimeout`. Resolves with first promise to complete, or `None` on timeout.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

// Use promise CE to create promises
let myPromise = promise {
    do! delay 500
    return "done"
}

promise {
    let! result = raceTimeout myPromise 1000
    match result with
    | Some s -> printfn "Got: %s" s  // "done"
    | None -> printfn "Timed out"
}
|> Promise.start
```

With rejection:

```fsharp
promise {
    try
        let! result = raceTimeoutReject myPromise 1000 true "Timed out"
        printfn "Got: %s" result
    with e ->
        printfn "Error: %A" e  // "Timed out"
}
|> Promise.start
```

Race multiple promises:

```fsharp
let promises = [|
    promise {
        do! delay 500
        return 1
    }
    promise {
        do! delay 1000
        return 2
    }
|]

promise {
    let! result = raceTimeoutMany promises 1500
    // result: Some 1 (first to complete)
}
|> Promise.start
```

**Type signatures:**
```fsharp
let raceTimeout (promise: JS.Promise<'T>) (ms: int) : JS.Promise<'T option>
let raceTimeoutReject (promise: JS.Promise<'T>) (ms: int) (throwOnTimeout: bool) (reason: string) : JS.Promise<'T>
let raceTimeoutMany (promises: JS.Promise<'T> array) (ms: int) : JS.Promise<'T option>
let raceTimeoutManyReject (promises: JS.Promise<'T> array) (ms: int) (throwOnTimeout: bool) (reason: string) : JS.Promise<'T>
```

### until

Promised one-time watch for changes. Await a reactive condition.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

let count, setCount = Solid.createSignal 0

// Wait for condition in promise CE
promise {
    do! until (fun () -> count() > 5)
    printfn "Count is now greater than 5"
}
|> Promise.start

// Use with createResource
let state, setState = Solid.createSignal (None: string option)
let data = Solid.createResource (fun () ->
    promise {
        do! until (fun () -> state())
        return state().Value
    }
)
```

**Type signature:**
```fsharp
let until<'T> (condition: Accessor<'T>) : Until<'T>
```

### changed

A resolver for `until` that resolves when source changes.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

let count, setCount = Solid.createSignal 0

// Wait for count to change twice
promise {
    do! until (changed count 2)
}
|> Promise.start

// Wait for count to change once
promise {
    do! until (changedOnce count)
}
|> Promise.start
```

**Type signatures:**
```fsharp
let changed (source: Accessor<'T>) (times: int) : Accessor<bool>
let changedOnce (source: Accessor<'T>) : Accessor<bool>
```

## Helper Functions

### untilWithTimeout

Await a condition with timeout. Returns `Some` value on success, `None` on timeout.

```fsharp
let count, setCount = Solid.createSignal 0

promise {
    let! result = untilWithTimeout (fun () -> count()) 2000
    match result with
    | Some v -> printfn "Count: %d" v
    | None -> printfn "Timed out waiting for count"
}
|> Promise.start
```

### untilWithTimeoutReject

Await a condition with timeout, rejecting on timeout.

```fsharp
let count, setCount = Solid.createSignal 0

promise {
    try
        let! result = untilWithTimeoutReject (fun () -> count()) 2000 "Timeout"
        printfn "Count: %d" result
    with e ->
        printfn "Error: %A" e
}
|> Promise.start
```

### delay

Create a delay promise (alias for `promiseTimeout`).

```fsharp
promise {
    do! delay 1000  // Wait 1 second
    printfn "Done!"
}
|> Promise.start
```

### waitFor

Wait for a signal to become truthy (alias for `until`).

```fsharp
let count, setCount = Solid.createSignal 0

promise {
    do! waitFor (fun () -> count() > 5)
}
|> Promise.start
```

**Type signatures:**
```fsharp
let untilWithTimeout<'T> (condition: Accessor<'T>) (ms: int) : JS.Promise<'T option>
let untilWithTimeoutReject<'T> (condition: Accessor<'T>) (ms: int) (reason: string) : JS.Promise<'T>
let delay (ms: int) : JS.Promise<unit>
let waitFor<'T> (signal: Accessor<'T>) : Until<'T>
```

## Real-World Examples

### Debounced Action

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

let DebouncedButton () =
    let clickCount, setClickCount = Solid.createSignal 0
    let debouncing, setDebouncing = Solid.createSignal false

    let handleClick () =
        if not debouncing() then
            setDebouncing true
            setClickCount (clickCount() + 1)

            promise {
                do! delay 1000  // Wait 1 second
                setDebouncing false
            }
            |> Promise.start

    Html.div (class' = "debounced-button") {
        Html.h2 () { sprintf "Clicks: %d" clickCount() }

        Html.button (
            onClick = handleClick,
            disabled = debouncing()
        ) {
            if debouncing() then "Debouncing..." else "Click Me"
        }
    }
```

### Wait for Data to Load

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

let DataWaiter () =
    let loading, setLoading = Solid.createSignal true
    let data, setData = Solid.createSignal (None: string option)

    let loadData () =
        promise {
            setLoading true
            do! delay 2000  // Simulate API call
            setData (Some "Sample data loaded!")
            setLoading false
        }
        |> Promise.start

    let waitForData () =
        promise {
            do! until (fun () -> data().IsSome)
            printfn "Data is ready: %s" data().Value
        }
        |> Promise.start

    Html.div (class' = "data-waiter") {
        Html.h2 () { "Data Waiter" }

        Html.button (onClick = loadData) { "Load Data" }

        Solid.Show (``when`` = loading) {
            Html.p () { "Loading..." }
        }

        Solid.Show (``when`` = (fun () -> data().IsSome)) {
            Html.p () { data().Value }
        }
    }
```

### Timeout Fetch Request

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

let TimeoutFetch () =
    let result, setResult = Solid.createSignal (None: Result<string, string> option)
    let fetching, setFetching = Solid.createSignal false

    let fetchData () =
        promise {
            setFetching true

            // Create fetch promise
            let fetchPromise = promise {
                do! delay 3000  // Slow request
                return "Data fetched!"
            }

            match! raceTimeout fetchPromise 2000 with
            | Some data ->
                setResult (Some (Ok data))
            | None ->
                setResult (Some (Error "Request timed out"))

            setFetching false
        }
        |> Promise.start

    Html.div (class' = "timeout-fetch") {
        Html.h2 () { "Timeout Fetch" }

        Html.button (
            onClick = fetchData,
            disabled = fetching()
        ) {
            if fetching() then "Fetching..." else "Fetch Data"
        }

        match result() with
        | Some (Ok data) ->
            Html.p (class' = "success") { data }
        | Some (Error err) ->
            Html.p (class' = "error") { err }
        | None -> ()
    }
```

### Wait for Multiple Conditions

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

let MultipleConditions () =
    let count, setCount = Solid.createSignal 0
    let text, setText = Solid.createSignal ""
    let active, setActive = Solid.createSignal false

    let allReady = Solid.createMemo (fun () ->
        count() > 5 && text().Length > 0 && active()
    )

    let waitForAll () =
        promise {
            do! until (fun () -> allReady())
            printfn "All conditions met!"
        }
        |> Promise.start

    Html.div (class' = "multiple-conditions") {
        Html.h2 () { "Multiple Conditions" }

        Html.button (
            onClick = fun _ -> setCount (count() + 1)
        ) {
            sprintf "Count: %d" count()
        }

        Html.input (
            value = text(),
            onChange = fun e -> setText ((e.target :?> HTMLInputElement).value),
            placeholder = "Enter text"
        ) {}

        Html.button (
            onClick = fun _ -> setActive (not active())
        ) {
            if active() then "Active" else "Inactive"
        }

        Html.div (class' = sprintf "status %s" (if allReady() then "ready" else "waiting")) {
            if allReady() then "✓ All ready" else "? Waiting for conditions"
        }

        Html.button (onClick = waitForAll) {
            "Wait for All"
        }
    }
```

### Retry Failed Request

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

let RetryRequest () =
    let result, setResult = Solid.createSignal (None: string option)
    let attempt, setAttempt = Solid.createSignal 0
    let fetching, setFetching = Solid.createSignal false
    let maxAttempts = 3

    let fetchData () =
        promise {
            setAttempt 0

            for _ in 1 .. maxAttempts do
                setFetching true
                setAttempt (attempt() + 1)

                promise {
                    try
                        do! delay 2000  // Simulate request
                        setResult (Some "Success!")
                        setFetching false
                        return ()
                    with e ->
                        // Wait before retry
                        do! delay 1000
                        setFetching false
                }
                |> Promise.start

            setResult (Some "Failed after max attempts")
        }
        |> Promise.start

    Html.div (class' = "retry-request") {
        Html.h2 () { "Retry Request" }

        Html.button (
            onClick = fetchData,
            disabled = fetching()
        ) {
            sprintf "Fetch (Attempt %d/%d)" attempt() maxAttempts
        }

        Solid.Show (``when`` = fetching) {
            Html.p () { "Fetching..." }
        }

        match result() with
        | Some data ->
            Html.p (class' = sprintf "%s" (if data = "Success!" then "success" else "error")) {
                data
            }
        | None -> ()
    }
```

### Wait for Signal Change

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

let WaitForChange () =
    let count, setCount = Solid.createSignal 0
    let waiting, setWaiting = Solid.createSignal false

    let waitForChange () =
        promise {
            setWaiting true
            printfn "Waiting for count to change..."
            do! until (changedOnce count)
            printfn "Count changed to: %d" count()
            setWaiting false
        }
        |> Promise.start

    Html.div (class' = "wait-for-change") {
        Html.h2 () { "Wait for Change" }

        Html.button (
            onClick = fun _ -> setCount (count() + 1)
        ) {
            sprintf "Count: %d" count()
        }

        Html.button (
            onClick = waitForChange,
            disabled = waiting()
        ) {
            if waiting() then "Waiting..." else "Wait for Change"
        }
    }
```

### Sequential Operations with Timeout

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

let SequentialOperations () =
    let steps, setSteps = Solid.createSignal [||]
    let running, setRunning = Solid.createSignal false
    let error, setError = Solid.createSignal (None: string option)

    let runOperations () =
        promise {
            setRunning true
            setError None

            for i in 1 .. 5 do
                let step = sprintf "Step %d" i

                try
                    setSteps (Array.append steps() [| step |])

                    // Race operation against timeout
                    let operation = promise {
                        do! delay 1500  // Each step takes 1.5s
                        return step
                    }

                    match! raceTimeout operation 2000 with
                    | Some s -> printfn "Completed: %s" s
                    | None ->
                        setError (Some sprintf "Timeout at: %s" step)
                        setRunning false
                        return ()
                | _ -> ()
        }
        |> Promise.start

    Html.div (class' = "sequential-operations") {
        Html.h2 () { "Sequential Operations" }

        Html.button (
            onClick = runOperations,
            disabled = running()
        ) {
            if running() then "Running..." else "Start Operations"
        }

        Html.ul (class' = "steps") {
            Solid.For (each = steps(), children = fun step _ ->
                Html.li () { step }
            )
        }

        match error() with
        | Some err ->
            Html.p (class' = "error") { err }
        | None -> ()
    }
```

### Wait for User Interaction

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

let UserInteractionWait () =
    let confirmed, setConfirmed = Solid.createSignal false
    let waiting, setWaiting = Solid.createSignal false

    let waitForConfirmation () =
        promise {
            setWaiting true
            printfn "Waiting for user confirmation..."

            do! until (fun () -> confirmed())

            printfn "User confirmed!"
            setWaiting false
        }
        |> Promise.start

    Html.div (class' = "user-interaction") {
        Html.h2 () { "User Interaction Wait" }

        Html.button (
            onClick = fun _ -> setConfirmed (not confirmed())
        ) {
            if confirmed() then "✓ Confirmed" else "Confirm"
        }

        Html.div (class' = sprintf "status %s" (if confirmed() then "confirmed" else "pending")) {
            if waiting() then "Waiting for confirmation..." else "Not waiting"
        }

        Html.button (onClick = waitForConfirmation) {
            "Start Waiting"
        }
    }
```

### Race Multiple Operations

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

let RaceOperations () =
    let result, setResult = Solid.createSignal (None: string option)
    let running, setRunning = Solid.createSignal false

    let raceOperations () =
        promise {
            setRunning true

            let operations = [|
                promise {
                    do! delay 3000
                    return "Operation A (3s)"
                }
                promise {
                    do! delay 1500
                    return "Operation B (1.5s)"
                }
                promise {
                    do! delay 4000
                    return "Operation C (4s)"
                }
            |]

            match! raceTimeoutMany operations 5000 with
            | Some winner ->
                setResult (Some winner)
            | None ->
                setResult (Some "All operations timed out")

            setRunning false
        }
        |> Promise.start

    Html.div (class' = "race-operations") {
        Html.h2 () { "Race Operations" }

        Html.button (
            onClick = raceOperations,
            disabled = running()
        ) {
            if running() then "Racing..." else "Race Operations"
        }

        match result() with
        | Some res ->
            Html.p (class' = "result") {
                sprintf "Winner: %s" res
            }
        | None -> ()
    }
```

### Resource with Timeout

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Promise

let ResourceWithTimeout () =
    let shouldFetch, setShouldFetch = Solid.createSignal false

    let fetchData = promise {
        do! delay 3000
        return "Data loaded!"
    }

    // Use until with timeout in createResource
    let data = Solid.createResource (fun () ->
        promise {
            do! until (fun () -> shouldFetch())

            match! raceTimeout fetchData 2000 with
            | Some d -> return d
            | None -> return "Timeout!"
        }
    )

    Html.div (class' = "resource-timeout") {
        Html.h2 () { "Resource with Timeout" }

        Html.button (
            onClick = fun _ -> setShouldFetch (not shouldFetch())
        ) {
            if shouldFetch() then "Refetch" else "Fetch"
        }

        match data.state with
        | ResourceState.Loading ->
            Html.p () { "Loading..." }
        | ResourceState.Ready ->
            match data.latest with
            | Some d -> Html.p () { d }
            | None -> Html.p () { "No data" }
        | ResourceState.Error ->
            Html.p (class' = "error") {
                sprintf "Error: %A" data.error
            }
    }
```

## API Reference

### Main Functions

| Function | Type Signature |
|----------|---------------|
| `promiseTimeout` | `int -> JS.Promise<unit>` |
| `promiseTimeoutReject` | `int -> bool -> string -> JS.Promise<unit>` |
| `raceTimeout` | `JS.Promise<'T> -> int -> JS.Promise<'T option>` |
| `raceTimeoutReject` | `JS.Promise<'T> -> int -> bool -> string -> JS.Promise<'T>` |
| `raceTimeoutMany` | `JS.Promise<'T> array -> int -> JS.Promise<'T option>` |
| `raceTimeoutManyReject` | `JS.Promise<'T> array -> int -> bool -> string -> JS.Promise<'T>` |
| `until` | `Accessor<'T> -> Until<'T>` |
| `changed` | `Accessor<'T> -> int -> Accessor<bool>` |
| `changedOnce` | `Accessor<'T> -> Accessor<bool>` |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `untilWithTimeout` | `Accessor<'T> -> int -> JS.Promise<'T option>` |
| `untilWithTimeoutReject` | `Accessor<'T> -> int -> string -> JS.Promise<'T>` |
| `delay` | `int -> JS.Promise<unit>` |
| `waitFor` | `Accessor<'T> -> Until<'T>` |

### Until Type

| Method | Type Signature |
|---------|---------------|
| `dispose` | `unit -> unit` |

## Important Notes

### Computation Expressions

- `promise { }` - Creates JavaScript Promises (use with `let!`)
- `async { }` - Creates F# Async computations (use with `let!` and `Async.Sleep`)
- Always use `promise { }` when working with `promiseTimeout`, `delay`, `until`, and `raceTimeout`

### until Behavior

- Internally memoized - no need to wrap in `createMemo`
- Resolves when condition becomes truthy
- Rejects when root is disposed
- Has `dispose()` method to manually stop computation

### Stopping until Computation

Two ways to stop:

1. Using `dispose()` method:
```fsharp
let promise = until condition
promise.dispose()
```

2. Root disposal (automatic in components):
```fsharp
Solid.createRoot (fun dispose ->
    promise {
        do! until condition
    } |> Promise.catch (fun _ -> ())
    dispose()  // Will reject -> promise
)
```

### Promise Disposal

Always catch promise rejections when disposing:
```fsharp
promise {
    do! until condition
}
|> Promise.catch (fun _ -> ())
```

## Demos

- until + createResource: https://codesandbox.io/s/until-resource-demo-sfs7c?file=/src/index.tsx
- until as resource fetcher: https://codesandbox.io/s/until-as-resource-fetcher-6sl0e?file=/src/index.tsx

## Inspiration

Original idea for `until` primitive comes from [VueUse's function of the same name](https://vueuse.org/shared/until).

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
