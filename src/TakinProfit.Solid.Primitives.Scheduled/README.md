<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Scheduled" alt="Solid Primitives Scheduled">
</p>

# @solid-primitives/scheduled

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/scheduled?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/scheduled)
[![version](https://img.shields.io/npm/v/@solid-primitives/scheduled?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/scheduled)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-2.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Primitives for creating scheduled — throttled or debounced — callbacks.

- [`debounce`](#debounce) - Creates a callback that is **debounced** and cancellable
- [`throttle`](#throttle) - Creates a callback that is **throttled** and cancellable
- [`scheduleIdle`](#scheduleidle) - Creates a callback throttled using `window.requestIdleCallback()`
- [`leading`](#leading) - Creates a scheduled callback that will be called on **leading** edge
- [`leadingAndTrailing`](#leadingandtrailing) - Creates a callback called on **leading** for first call, **trailing** thereafter
- [`createScheduled`](#createscheduled) - Creates a signal used for scheduling execution of Solid computations by tracking

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Scheduled
femto --resolve
```

## Types

### Scheduled

A scheduled (debounced/throttled) function with a clear method. Call it with args to schedule execution, call `.clear()` to cancel.

```fsharp
[<AllowNullLiteral>]
type Scheduled<'Args> =
    abstract Invoke: args: 'Args -> unit
    abstract clear: unit -> unit
```

### Scheduled

A scheduled function that takes no arguments.

```fsharp
[<AllowNullLiteral>]
type Scheduled =
    abstract Invoke: unit -> unit
    abstract clear: unit -> unit
```

### Scheduled1<'T>

Scheduled function for single argument.

```fsharp
[<AllowNullLiteral>]
type Scheduled1<'T> =
    abstract Invoke: arg: 'T -> unit
    abstract clear: unit -> unit
```

### Scheduled2<'T1, 'T2>

Scheduled function for two arguments.

```fsharp
[<AllowNullLiteral>]
type Scheduled2<'T1, 'T2> =
    abstract Invoke: arg1: 'T1 * arg2: 'T2 -> unit
    abstract clear: unit -> unit
```

### Scheduled3<'T1, 'T2, 'T3>

Scheduled function for three arguments.

```fsharp
[<AllowNullLiteral>]
type Scheduled3<'T1, 'T2, 'T3> =
    abstract Invoke: arg1: 'T1 * arg2: 'T2 * arg3: 'T3 -> unit
    abstract clear: unit -> unit
```

## API

### debounce

Creates a callback that is debounced and cancellable. The debounced callback is called on **trailing** edge.

The timeout will be automatically cleared on root dispose.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let trigger = debounce (fun (msg: string) -> printfn "%s" msg) 250

trigger.Invoke "Hello!"
trigger.clear()  // clears a timeout in progress
```

**Type signatures:**
```fsharp
let debounce (callback: 'T -> unit) (wait: int) : Scheduled1<'T>
let debounceOpt (callback: 'T -> unit) (wait: int option) : Scheduled1<'T>
let debounce0 (callback: unit -> unit) (wait: int) : Scheduled
let debounce2<'T1, 'T2> (callback: 'T1 -> 'T2 -> unit) (wait: int) : Scheduled2<'T1, 'T2>
```

### throttle

Creates a callback that is throttled and cancellable. The throttled callback is called on **trailing** edge.

The timeout will be automatically cleared on root dispose.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let trigger = throttle (fun (msg: string) -> printfn "%s" msg) 250

trigger.Invoke "Hello!"
trigger.clear()  // clears a timeout in progress
```

**Type signatures:**
```fsharp
let throttle (callback: 'T -> unit) (wait: int) : Scheduled1<'T>
let throttleOpt (callback: 'T -> unit) (wait: int option) : Scheduled1<'T>
let throttle0 (callback: unit -> unit) (wait: int) : Scheduled
let throttle2<'T1, 'T2> (callback: 'T1 -> 'T2 -> unit) (wait: int) : Scheduled2<'T1, 'T2>
```

### scheduleIdle

Creates a callback throttled using `window.requestIdleCallback()`. The throttled callback is called on **trailing** edge.

The timeout will be automatically cleared on root dispose.

**Note:** `requestIdleCallback` is not available in Safari. If not available, `scheduleIdle` will fallback to `throttle` with default timeout.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let trigger = scheduleIdle (fun (msg: string) -> printfn "%s" msg) 250

trigger.Invoke "Hello!"
trigger.clear()  // clears a scheduled callback
```

**Type signatures:**
```fsharp
let scheduleIdle (callback: 'T -> unit) (maxWait: int) : Scheduled1<'T>
let scheduleIdleOpt (callback: 'T -> unit) (maxWait: int option) : Scheduled1<'T>
let scheduleIdle0 (callback: unit -> unit) (maxWait: int) : Scheduled
```

### leading

Creates a scheduled and cancellable callback that will be called on **leading** edge.

The timeout will be automatically cleared on root dispose.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

// With debounce
let trigger1 = leading (fun cb -> debounce cb 250) (fun (msg: string) -> printfn "%s" msg)
trigger1.Invoke "Hello!"

// With throttle
let trigger2 = leading (fun cb -> throttle cb 250) (fun (msg: string) -> printfn "%s" msg)
trigger2.Invoke "Hello!"
```

**Type signatures:**
```fsharp
let leading<'T> (schedule: ('T -> unit) -> int -> Scheduled1<'T>) (callback: 'T -> unit) (wait: int) : Scheduled1<'T>
let leading0 (schedule: (unit -> unit) -> int -> Scheduled) (callback: unit -> unit) (wait: int) : Scheduled
let leadingOpt<'T> (schedule: ('T -> unit) -> int option -> Scheduled1<'T>) (callback: 'T -> unit) (wait: int option) : Scheduled1<'T>
```

### leadingAndTrailing

Creates a scheduled and cancellable callback that will be called on **leading** edge for first call, and **trailing** edge thereafter.

The timeout will be automatically cleared on root dispose.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

// With debounce
let trigger1 = leadingAndTrailing (fun cb -> debounce cb 250) (fun (msg: string) -> printfn "%s" msg)
trigger1.Invoke "Hello!"

// With throttle
let trigger2 = leadingAndTrailing (fun cb -> throttle cb 250) (fun (msg: string) -> printfn "%s" msg)
trigger2.Invoke "Hello!"
```

**Type signatures:**
```fsharp
let leadingAndTrailing<'T> (schedule: ('T -> unit) -> int -> Scheduled1<'T>) (callback: 'T -> unit) (wait: int) : Scheduled1<'T>
let leadingAndTrailing0 (schedule: (unit -> unit) -> int -> Scheduled) (callback: unit -> unit) (wait: int) : Scheduled
let leadingAndTrailingOpt<'T> (schedule: ('T -> unit) -> int option -> Scheduled1<'T>) (callback: 'T -> unit) (wait: int option) : Scheduled1<'T>
```

### createScheduled

Creates a signal used for scheduling execution of Solid computations by tracking.

Returns a signal that returns `true` if dirty (callback should be called), `false` otherwise.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let count, setCount = Solid.createSignal 0

// With debounce
let scheduled = createScheduled (fun fn ->
    let d = debounce0 fn 1000
    fun () -> d.Invoke()
)

Solid.createEffect (fun () ->
    let value = count()
    if scheduled() then
        printfn "count: %d" value
)

// Or with createMemo for debounced value
let debouncedCount = Solid.createMemo (fun prev ->
    let value = count()
    if scheduled() then value else prev
)
```

**Type signature:**
```fsharp
let createScheduled (schedule: (unit -> unit) -> (unit -> unit)) : Accessor<bool>
```

### debouncedValue

Creates a debounced accessor from a signal. Returns a new accessor that only updates after wait period.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let count, setCount = Solid.createSignal 0

let debouncedCount = debouncedValue count 500
// debouncedCount() will only update 500ms after last setCount call
```

**Type signature:**
```fsharp
let debouncedValue (signal: Accessor<'T>) (wait: int) : Accessor<'T>
```

### throttledValue

Creates a throttled accessor from a signal. Returns a new accessor that updates at most once per wait period.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let count, setCount = Solid.createSignal 0

let throttledCount = throttledValue count 500
// throttledCount() will update at most once per 500ms
```

**Type signature:**
```fsharp
let throttledValue (signal: Accessor<'T>) (wait: int) : Accessor<'T>
```

## Real-World Examples

### Debounced Search Input

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let DebouncedSearch () =
    let searchText, setSearchText = Solid.createSignal ""
    let results, setResults = Solid.createSignal [||]

    let debouncedSearch = debounce (fun (query: string) ->
        promise {
            printfn "Searching for: %s" query
            do! Fable.Core.JS.Async.Sleep 500
            setResults [| sprintf "Result for %s" query |]
        }
        |> Promise.start
    ) 500

    Solid.createEffect (fun () ->
        debouncedSearch.Invoke(searchText())
    )

    Html.div () {
        Html.input (
            value = searchText(),
            onChange = fun e -> setSearchText ((e.target :?> HTMLInputElement).value),
            placeholder = "Search..."
        ) {}

        Html.ul () {
            Solid.For (each = results(), children = fun result _ ->
                Html.li () { result }
            )
        }
    }
```

### Throttled Window Resize

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let ThrottledResize () =
    let width, setWidth = Solid.createSignal Browser.Dom.window.innerWidth

    let handleResize = throttle (fun () ->
        setWidth Browser.Dom.window.innerWidth
    ) 250

    Solid.onMount (fun () ->
        Browser.Dom.window.addEventListener ("resize", handleResize.Invoke)
    )

    Solid.onCleanup (fun () ->
        Browser.Dom.window.removeEventListener ("resize", handleResize.Invoke)
    )

    Html.div () {
        Html.p () {
            sprintf "Window width: %d px" width()
        }
    }
```

### Debounced Click Handler

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let DebouncedButton () =
    let clickCount, setClickCount = Solid.createSignal 0)

    let debouncedClick = debounce (fun () ->
        setClickCount (clickCount() + 1)
        printfn "Button clicked!"
    ) 500

    Html.div () {
        Html.button (
            onClick = fun _ -> debouncedClick.Invoke()
        ) {
            sprintf "Click me (count: %d)" clickCount()
        }
    }
```

### Leading Throttled Scroll

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let ThrottledScroll () =
    let scrollTop, setScrollTop = Solid.createSignal 0)

    let handleScroll = leading (fun cb -> throttle cb 100) (fun () ->
        setScrollTop (Browser.Dom.window.document.documentElement.scrollTop)
    )

    Solid.onMount (fun () ->
        Browser.Dom.window.addEventListener ("scroll", handleScroll.Invoke)
    )

    Solid.onCleanup (fun () ->
        Browser.Dom.window.removeEventListener ("scroll", handleScroll.Invoke)
    )

    Html.div () {
        Html.div (style = {| height = "200vh"; background = "lightgray" |}) {
            "Scroll down to see throttled position"
        }

        Html.p () {
            sprintf "Scroll position: %d px" scrollTop()
        }
    }
```

### Idle Task Scheduler

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let IdleTaskScheduler () =
    let taskLog, setTaskLog = Solid.createSignal ""

    let scheduleTask = scheduleIdle (fun (task: string) ->
        setTaskLog (sprintf "Completed: %s" task)
    ) 250

    Html.div () {
        Html.button (onClick = fun _ -> scheduleTask.Invoke "Task 1")) {
            "Schedule Task 1"
        }

        Html.button (onClick = fun _ -> scheduleTask.Invoke "Task 2")) {
            "Schedule Task 2"
        }

        Html.p () {
            taskLog()
        }
    }
```

### Debounced Auto-Save

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

type Todo = {
    id: int
    text: string
}

let AutoSave () =
    let text, setText = Solid.createSignal ""
    let saveStatus, setSaveStatus = Solid.createSignal ""

    let debouncedSave = debounce (fun (t: string) ->
        promise {
            printfn "Saving: %s" t
            setSaveStatus "Saving..."
            do! Fable.Core.JS.Async.Sleep 1000
            setSaveStatus "Saved!"
        }
        |> Promise.start
    ) 1500

    Solid.createEffect (fun () ->
        debouncedSave.Invoke(text())
    )

    Html.div () {
        Html.textarea (
            value = text(),
            onChange = fun e -> setText ((e.target :?> HTMLTextAreaElement).value),
            placeholder = "Type something..."
        ) {}

        Html.p (class' = sprintf "status %s" saveStatus()) {
            saveStatus()
        }
    }
```

### Leading Edge API Call

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let LeadingApiCall () =
    let data, setData = Solid.createSignal ""
    let loading, setLoading = Solid.createSignal false

    let leadingFetch = leading (fun cb -> throttle cb 2000) (fun () ->
        promise {
            setLoading true
            printfn "Fetching data..."
            do! Fable.Core.JS.Async.Sleep 500
            setData (sprintf "Data at %A" (System.DateTime.Now))
            setLoading false
        }
        |> Promise.start
    )

    Html.div () {
        Html.button (
            onClick = fun _ -> leadingFetch.Invoke(),
            disabled = loading()
        ) {
            if loading() then "Fetching..." else "Fetch Data"
        }

        Html.p () { data() }
    }
```

### Debounced Form Validation

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let FormValidation () =
    let email, setEmail = Solid.createSignal ""
    let isValid, setIsValid = Solid.createSignal None)

    let debouncedValidate = debounce (fun (e: string) ->
        if System.Text.RegularExpressions.Regex.IsMatch(e, @"^[^@]+@[^@]+\.[^@]+$") then
            setIsValid (Some true)
        else
            setIsValid (Some false)
    ) 500

    Solid.createEffect (fun () ->
        debouncedValidate.Invoke(email())
    )

    Html.div () {
        Html.input (
            ``type`` = "email",
            value = email(),
            onChange = fun e -> setEmail ((e.target :?> HTMLInputElement).value),
            placeholder = "Enter email"
        ) {}

        match isValid() with
        | Some true ->
            Html.p (class' = "valid") { "Valid email" }
        | Some false ->
            Html.p (class' = "invalid") { "Invalid email" }
        | None -> ()
    }
```

### Throttled Mouse Move

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let ThrottledMouseMove () =
    let mouseX, setMouseX = Solid.createSignal 0)
    let mouseY, setMouseY = Solid.createSignal 0)

    let handleMouseMove = throttle (fun (e: Browser.Types.MouseEvent) ->
        setMouseX e.clientX
        setMouseY e.clientY
    ) 50

    Html.div (style = {| height = "400px"; border = "1px solid black" |}, onMouseMove = handleMouseMove.Invoke) {
        Html.p () {
            sprintf "Mouse position: (%d, %d)" mouseX() mouseY()
        }
    }
```

### createScheduled with debounce

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let CreateScheduledDebounce () =
    let count, setCount = Solid.createSignal 0)

    let scheduled = createScheduled (fun fn ->
        let d = debounce0 fn 1000
        fun () -> d.Invoke()
    )

    Solid.createEffect (fun () ->
        let value = count()
        if scheduled() then
            printfn "Count changed to: %d" value
    )

    Html.div () {
        Html.button (onClick = fun _ -> setCount (count() + 1)) {
            sprintf "Increment: %d" count()
        }
    }
```

### Debounced Memoized Value

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let DebouncedMemoExample () =
    let count, setCount = Solid.createSignal 0)

    let scheduled = createScheduled (fun fn ->
        let d = debounce0 fn 500
        fun () -> d.Invoke()
    )

    let debouncedCount = Solid.createMemo (fun prev ->
        let value = count()
        if scheduled() then value else prev
    )

    Html.div () {
        Html.input (
            ``type`` = "number",
            value = string count(),
            onChange = fun e ->
                match System.Int32.TryParse(((e.target :?> HTMLInputElement).value)) with
                | true, n -> setCount n
                | false -> ()
        ) {}

        Html.p () {
            sprintf "Original: %d" count()
        }

        Html.p () {
            sprintf "Debounced: %d" debouncedCount()
        }
    }
```

### LeadingAndTrailing Example

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let LeadingAndTrailingExample () =
    let clickCount, setClickCount = Solid.createSignal 0)
    let log, setLog = Solid.createSignal [||]

    let handleClick = leadingAndTrailing (fun cb -> debounce cb 1000) (fun () ->
        setClickCount (clickCount() + 1)
        setLog (Array.append log() [| sprintf "Click at %A" (System.DateTime.Now) |])
    )

    Html.div () {
        Html.button (onClick = fun _ -> handleClick.Invoke()) {
            sprintf "Click me (%d)" clickCount()
        }

        Html.h3 () { "Click Log:" }

        Html.ul () {
            Solid.For (each = log(), children = fun entry _ ->
                Html.li () { entry }
            )
        }
    }
```

### Throttled Value Helper

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let ThrottledValueExample () =
    let count, setCount = Solid.createSignal 0)

    let throttledCount = throttledValue count 500

    Html.div () {
        Html.button (onClick = fun _ -> setCount (count() + 1)) {
            "Increment"
        }

        Html.p () {
            sprintf "Original: %d" count()
        }

        Html.p () {
            sprintf "Throttled: %d" throttledCount()
        }
    }
```

### Debounced Value Helper

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let DebouncedValueExample () =
    let text, setText = Solid.createSignal ""

    let debouncedText = debouncedValue text 500

    Html.div () {
        Html.input (
            value = text(),
            onChange = fun e -> setText ((e.target :?> HTMLInputElement).value),
            placeholder = "Type something..."
        ) {}

        Html.p () {
            sprintf "Original: %s" text()
        }

        Html.p () {
            sprintf "Debounced: %s" debouncedText()
        }
    }
```

### Cancelable Debounce

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scheduled

let CancelableDebounceExample () =
    let result, setResult = Solid.createSignal ""

    let debounced = debounce (fun (msg: string) ->
        promise {
            printfn "Processing: %s" msg
            do! Fable.Core.JS.Async.Sleep 2000
            setResult (sprintf "Done: %s" msg)
        }
        |> Promise.start
    ) 1000

    Html.div () {
        Html.button (onClick = fun _ -> debounced.Invoke "Hello World")) {
            "Start Debounce"
        }

        Html.button (onClick = fun _ -> debounced.clear()) {
            "Cancel"
        }

        Html.p () { result() }
    }
```

## Scheduling Explanation

This package provides 6 different methods for scheduling a callback. Pick one that suits your application.

```
TOP: scheduled function triggered
BOTTOM: called user callback

1. debounce           (trailing only)
2. throttle           (trailing only)
3. leading debounce   (leading only)
4. leading throttle   (leading only)
5. leadingAndTrailing debounce (leading for first, trailing thereafter)
6. leadingAndTrailing throttle (leading for first, trailing thereafter)

   █   █     █
------------------------>
1.                  █
2.        █         █
3. █
4. █         █
5. █                █
6. █      █         █
```

## API Reference

### Main Functions

| Function | Type Signature |
|----------|---------------|
| `debounce` | `('T -> unit) -> int -> Scheduled1<'T>` |
| `debounceOpt` | `('T -> unit) -> int option -> Scheduled1<'T>` |
| `debounce0` | `(unit -> unit) -> int -> Scheduled` |
| `debounce2<'T1, 'T2>` | `('T1 -> 'T2 -> unit) -> int -> Scheduled2<'T1, 'T2>` |
| `throttle` | `('T -> unit) -> int -> Scheduled1<'T>` |
| `throttleOpt` | `('T -> unit) -> int option -> Scheduled1<'T>` |
| `throttle0` | `(unit -> unit) -> int -> Scheduled` |
| `throttle2<'T1, 'T2>` | `('T1 -> 'T2 -> unit) -> int -> Scheduled2<'T1, 'T2>` |
| `scheduleIdle` | `('T -> unit) -> int -> Scheduled1<'T>` |
| `scheduleIdleOpt` | `('T -> unit) -> int option -> Scheduled1<'T>` |
| `scheduleIdle0` | `(unit -> unit) -> int -> Scheduled` |
| `leading<'T>` | `(('T -> unit) -> int -> Scheduled1<'T>) -> ('T -> unit) -> int -> Scheduled1<'T>` |
| `leading0` | `((unit -> unit) -> int -> Scheduled) -> (unit -> unit) -> int -> Scheduled` |
| `leadingOpt<'T>` | `(('T -> unit) -> int option -> Scheduled1<'T>) -> ('T -> unit) -> int option -> Scheduled1<'T>` |
| `leadingAndTrailing<'T>` | `(('T -> unit) -> int -> Scheduled1<'T>) -> ('T -> unit) -> int -> Scheduled1<'T>` |
| `leadingAndTrailing0` | `((unit -> unit) -> int -> Scheduled) -> (unit -> unit) -> int -> Scheduled` |
| `leadingAndTrailingOpt<'T>` | `(('T -> unit) -> int option -> Scheduled1<'T>) -> ('T -> unit) -> int option -> Scheduled1<'T>` |
| `createScheduled` | `((unit -> unit) -> (unit -> unit)) -> Accessor<bool>` |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `debouncedValue` | `Accessor<'T> -> int -> Accessor<'T>` |
| `throttledValue` | `Accessor<'T> -> int -> Accessor<'T>` |

## Important Notes

### Auto-Cleanup

- All scheduled functions automatically clear their timeout on root dispose
- This prevents memory leaks in Solid components
- Works with `createRoot`, `createEffect`, etc.

### Leading vs Trailing

- **Leading**: Call immediately on first trigger, then wait
- **Trailing**: Wait for delay, then call
- `debounce` and `throttle` default to trailing edge

### scheduleIdle

- Uses `window.requestIdleCallback()` if available
- Falls back to `throttle` in Safari
- Callbacks batched using `setTimeout` if not supported

### Helper Functions

- `debouncedValue` creates a signal that debounces updates
- `throttledValue` creates a signal that throttles updates
- Both use `createScheduled` internally

## Demo

https://primitives.solidjs.community/playground/scheduled/

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
