<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Timer" alt="Solid Primitives Timer">
</p>

# @solid-primitives/timer

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/timer?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/timer)
[![version](https://img.shields.io/npm/v/@solid-primitives/timer?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/timer)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-3.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Timer primitives related to [`setInterval`](https://developer.mozilla.org/en-US/docs/Web/API/setInterval) and [`setTimeout`](https://developer.mozilla.org/en-US/docs/Web/API/setTimeout).

- [`makeTimer`](#maketimer) - Automatically cleaned up timer
- [`createTimer`](#createtimer) - Fully reactive delay timer
- [`createTimeoutLoop`](#createtimeoutloop) - Delay updates between executions
- [`createPolled`](#createpolled) - Periodically poll a function
- [`createIntervalCounter`](#createintervalcounter) - Periodically incrementing counter

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Timer
femto --resolve
```

## Types

### TimeoutSource

Timeout source - can be static number or reactive accessor returning number or false. When false, timer is disabled/paused.

```fsharp
type TimeoutSource = U2<int, Accessor<U2<int, bool>>>
```

### TimerFunction

Timer function type - built-in setTimeout or setInterval.

```fsharp
[<Erase>]
type TimerFunction =
    | SetTimeout
    | SetInterval
```

## API

### makeTimer

Creates a timer (setTimeout or setInterval) which automatically clears when reactive scope is disposed.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let disposeTimeout = makeTimeout (fun () -> printfn "timeout tick") 1000
let disposeInterval = makeInterval (fun () -> printfn "interval tick") 1000

// Clean up manually if needed
disposeTimeout()
```

**Type signatures:**
```fsharp
let makeTimer (fn: unit -> unit) (delay: int) (timer: obj) : unit -> unit
let makeTimeout (fn: unit -> unit) (delay: int) : unit -> unit
let makeInterval (fn: unit -> unit) (delay: int) : unit -> unit
```

### createTimer

Creates a timer with optionally reactive delay. If delay changes, elapsed fraction of previous delay will be counted for first new delay as well.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

// Static delay
createTimeout (fun () -> printfn "tick") 1000
createInterval (fun () -> printfn "tick") 1000

// Reactive delay
let paused, setPaused = Solid.createSignal false
let delay, setDelay = Solid.createSignal 1000

createTimeoutReactive (fun () -> printfn "tick")
    (fun () -> if paused() then U2.Case2 false else U2.Case1 (delay()))

setDelay 500  // Change delay
setPaused true  // Pause
setPaused false // Resume
```

**Type signatures:**
```fsharp
let createTimer (fn: unit -> unit) (delay: int) (timer: obj) : unit
let createTimerReactive (fn: unit -> unit) (delay: Accessor<U2<int, bool>>) (timer: obj) : unit
let createTimeout (fn: unit -> unit) (delay: int) : unit
let createTimeoutReactive (fn: unit -> unit) (delay: Accessor<U2<int, bool>>) : unit
let createInterval (fn: unit -> unit) (delay: int) : unit
let createIntervalReactive (fn: unit -> unit) (delay: Accessor<U2<int, bool>>) : unit
```

### createTimeoutLoop

Like an interval, except timeout only updates between executions. Changing delay won't affect current timeout, only next one after callback executes.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

// Static timeout
createTimeoutLoop (fun () -> printfn "tick") 1000

// Reactive timeout
let delay, setDelay = Solid.createSignal 1000

createTimeoutLoopReactive (fun () -> printfn "tick")
    (fun () -> if delay() > 0 then U2.Case1 delay() else U2.Case2 false)

setDelay 500  // Only affects next execution
```

**Type signatures:**
```fsharp
let createTimeoutLoop (handler: unit -> unit) (timeout: int) : unit
let createTimeoutLoopReactive (handler: unit -> unit) (timeout: Accessor<U2<int, bool>>) : unit
```

### createPolled

Polls a function periodically, returning an accessor to its latest return value. Called immediately, then every timeout milliseconds.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

// Static timeout
let date = createPolled (fun _ -> System.DateTime.Now) 1000

Html.span () {
    sprintf "The time is: %A" date()
}

// Reactive timeout
let delay, setDelay = Solid.createSignal 1000

let date = createPolledReactive (fun _ -> System.DateTime.Now)
    (fun () -> U2.Case1 delay())

setDelay 500

// With initial value
let count = createPolledWithInit (fun c -> c + 1) 1000 0
```

**Type signatures:**
```fsharp
let createPolled<'T> (fn: 'T option -> 'T) (timeout: int) : Accessor<'T>
let createPolledWithInit<'T> (fn: 'T -> 'T) (timeout: int) (initialValue: 'T) : Accessor<'T>
let createPolledReactive<'T> (fn: 'T option -> 'T) (timeout: Accessor<U2<int, bool>>) : Accessor<'T>
let createPolledReactiveWithInit<'T> (fn: 'T -> 'T) (timeout: Accessor<U2<int, bool>>) (initialValue: 'T) : Accessor<'T>
```

### createIntervalCounter

Creates a counter which increments periodically.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

// Static timeout
let count = createIntervalCounter 1000

Html.span () {
    sprintf "Count: %d" count()
}

// Reactive timeout
let delay, setDelay = Solid.createSignal 1000

let count = createIntervalCounterReactive
    (fun () -> if delay() > 0 then U2.Case1 delay() else U2.Case2 false)

setDelay 500
```

**Type signatures:**
```fsharp
let createIntervalCounter (timeout: int) : Accessor<int>
let createIntervalCounterReactive (timeout: Accessor<U2<int, bool>>) : Accessor<int>
```

## Helper Functions

### pausableDelay

Create a delay accessor that returns false when paused.

```fsharp
let paused, setPaused = Solid.createSignal false
let delay, setDelay = Solid.createSignal 1000

let pausableDelay = pausableDelay paused delay

createIntervalReactive (fun () -> printfn "tick") pausableDelay
```

**Type signature:**
```fsharp
let pausableDelay (paused: Accessor<bool>) (delay: Accessor<int>) : Accessor<U2<int, bool>>
```

### staticDelay

Create a static delay wrapped in U2.

```fsharp
let delay = staticDelay 1000
createTimeout (fun () -> printfn "tick") (U2.Case1 delay)
```

**Type signature:**
```fsharp
let staticDelay (ms: int) : U2<int, bool>
```

### disabledDelay

Create a disabled delay (paused).

```fsharp
let delay = disabledDelay ()
// When used with createTimerReactive, timer is disabled
```

**Type signature:**
```fsharp
let disabledDelay () : U2<int, bool>
```

## Real-World Examples

### Basic Timeout

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let BasicTimeoutExample () =
    let count, setCount = Solid.createSignal 0)

    makeTimeout (fun () ->
        setCount (count() + 1)
        printfn "Timeout tick: %d" count()
    ) 1000

    Html.div () {
        Html.p () {
            sprintf "Count: %d" count()
        }
    }
}
```

### Basic Interval

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let BasicIntervalExample () =
    let count, setCount = Solid.createSignal 0)

    makeInterval (fun () ->
        setCount (count() + 1)
        printfn "Interval tick: %d" count()
    ) 1000

    Html.div () {
        Html.p () {
            sprintf "Count: %d" count()
        }
    }
}
```

### Pausable Timer

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let PausableTimerExample () =
    let paused, setPaused = Solid.createSignal false
    let count, setCount = Solid.createSignal 0)

    let pausableDelay = pausableDelay paused (Solid.createSignal 1000)

    createIntervalReactive (fun () ->
        if not paused() then
            setCount (count() + 1)
    ) pausableDelay

    Html.div () {
        Html.p () {
            sprintf "Count: %d" count()
        }

        Html.button (onClick = fun _ -> setPaused (not paused())) {
            if paused() then "Resume" else "Pause"
        }
    }
}
```

### Adjustable Timer Speed

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let AdjustableSpeedExample () =
    let delay, setDelay = Solid.createSignal 1000
    let count, setCount = Solid.createSignal 0)

    createIntervalReactive (fun () ->
        setCount (count() + 1)
    ) (fun () -> U2.Case1 delay())

    Html.div () {
        Html.p () {
            sprintf "Count: %d (delay: %dms)" count() delay()
        }

        Html.button (onClick = fun _ -> setDelay (delay() - 200)) {
            "Faster"
        }

        Html.button (onClick = fun _ -> setDelay (delay() + 200)) {
            "Slower"
        }
    }
}
```

### Clock with createPolled

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let ClockExample () =
    let currentTime = createPolled (fun _ -> System.DateTime.Now) 1000

    Html.div () {
        Html.p (class' = "clock") {
            sprintf "Current time: %s" (currentTime().ToString("HH:mm:ss"))
        }
    }
}
```

### Countdown Timer

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let CountdownTimerExample () =
    let seconds, setSeconds = Solid.createSignal 10)
    let running, setRunning = Solid.createSignal false

    let timerDelay = Solid.createMemo (fun () ->
        if running() then 1000 else U2.Case2 false
    )

    createTimeoutReactive (fun () ->
        if seconds() > 0 then
            setSeconds (seconds() - 1)
        else
            setRunning false
    ) timerDelay

    Html.div () {
        Html.p () {
            sprintf "Time remaining: %d seconds" seconds()
        }

        Html.button (
            onClick = fun _ -> setRunning (not running()),
            disabled = seconds() = 0
        ) {
            if running() then "Pause" else "Start"
        }

        Html.button (onClick = fun _ ->
            setSeconds 10
            setRunning false
        ) {
            "Reset"
        }
    }
}
```

### Stopwatch

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let StopwatchExample () =
    let startTime = createPolled (fun _ -> System.DateTime.Now) 100
    let elapsed = Solid.createMemo (fun () ->
        System.DateTime.Now - startTime()
    )

    Html.div () {
        Html.p (class' = "stopwatch") {
            sprintf "Elapsed: %A" elapsed()
        }
    }
}
```

### Auto-Saving Form

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

type FormState =
    { name: string
      email: string }

let AutoSaveFormExample () =
    let state, setState = Solid.createSignal { name = ""; email = "" })
    let lastSaved, setLastSaved = Solid.createSignal (System.DateTime.MinValue)

    createPolled (fun prevState ->
        printfn "Auto-saving: %A" state()
        setLastSaved (System.DateTime.Now)
        state()
    ) 3000

    Html.div () {
        Html.input (
            value = state().name,
            onChange = fun e ->
                setState (fun s -> { s with name = ((e.target :?> HTMLInputElement).value) })
        ) {}

        Html.input (
            value = state().email,
            onChange = fun e ->
                setState (fun s -> { s with email = ((e.target :?> HTMLInputElement).value) })
        ) {}

        Html.p (class' = "status") {
            sprintf "Last saved: %A" lastSaved()
        }
    }
}
```

### Periodic Data Fetch

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let PeriodicFetchExample () =
    let data, setData = Solid.createSignal [| |])
    let loading, setLoading = Solid.createSignal false
    let error, setError = Solid.createSignal None)

    let fetchData () =
        promise {
            setLoading true
            try
                do! Fable.Core.JS.Async.Sleep 1000
                let newData = [| 1 .. 5 |] |> Array.map (fun i -> sprintf "Item %d" i)
                setData newData
                setError None
            with ex ->
                setError (Some ex.Message)
            finally
                setLoading false
        }
        |> Promise.start

    createTimeoutLoop (fun () -> fetchData()) 5000

    Html.div () {
        if loading() then
            Html.p () { "Loading..." }
        else
            match error() with
            | Some err ->
                Html.p (class' = "error") { sprintf "Error: %s" err }
            | None ->
                Html.ul () {
                    Solid.For (each = data(), children = fun item _ ->
                        Html.li () { item }
                    )
                }
    }
}
```

### Interval Counter

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let IntervalCounterExample () =
    let count = createIntervalCounter 1000

    Html.div () {
        Html.p () {
            sprintf "Counter: %d" count()
        }
    }
}
```

### Reactive Interval Counter

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let ReactiveIntervalCounterExample () =
    let delay, setDelay = Solid.createSignal 1000
    let count = createIntervalCounterReactive (fun () -> U2.Case1 delay())

    Html.div () {
        Html.p () {
            sprintf "Counter: %d (delay: %dms)" count() delay()
        }

        Html.button (onClick = fun _ -> setDelay 500) {
            "Fast"
        }

        Html.button (onClick = fun _ -> setDelay 2000) {
            "Slow"
        }
    }
}
```

### Debounced Polling

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer
open TakinProfit.Solid.Primitives.Scheduled

let DebouncedPollingExample () =
    let data, setData = Solid.createSignal "Waiting for data..."
    let delay, setDelay = Solid.createSignal 2000

    let fetchData = debounce (fun () ->
        promise {
            do! Fable.Core.JS.Async.Sleep 500
            let timestamp = System.DateTime.Now.ToString("HH:mm:ss")
            setData (sprintf "Data updated at %s" timestamp)
        }
        |> Promise.start
    ) 500

    createIntervalReactive (fun () -> fetchData()) delay

    Html.div () {
        Html.p () {
            sprintf "Status: %s" data()
        }

        Html.button (onClick = fun _ -> setDelay 1000) {
            "Poll faster"
        }

        Html.button (onClick = fun _ -> setDelay 5000) {
            "Poll slower"
        }
    }
}
```

### Session Timeout Warning

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let SessionTimeoutExample () =
    let timeLeft, setTimeLeft = Solid.createSignal 300)  // 5 minutes
    let showWarning, setShowWarning = Solid.createSignal false

    createTimeoutReactive (fun () ->
        if timeLeft() > 0 then
            setTimeLeft (timeLeft() - 1)
            if timeLeft() <= 60 then
                setShowWarning true
        else
            setTimeLeft 0
            setShowWarning false
    ) (fun () -> U2.Case1 1000)

    let minutes = timeLeft() / 60
    let seconds = timeLeft() % 60

    Html.div () {
        Solid.Show (``when`` = (fun () -> showWarning())) {
            Html.div (class' = "warning") {
                sprintf "Session expiring in %d:%02d" minutes seconds
            }
        }

        Html.p () {
            sprintf "Time remaining: %d:%02d" minutes seconds
        }
    }
}
```

### Animation Frame Counter

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let AnimationFrameCounterExample () =
    let frames, setFrames = Solid.createSignal 0)

    let frameCount = createPolled (fun prev ->
        prev + 1
    ) 16)  // ~60fps

    let fps = Solid.createMemo (fun () ->
        // This is a simplified FPS calculation
        frameCount()
    )

    Html.div () {
        Html.p () {
            sprintf "Frame count: %d" frames()
        }

        Html.p () {
            sprintf "Total frames: %d" frameCount()
        }
    }
}
```

### Heartbeat Monitor

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let HeartbeatMonitorExample () =
    let lastBeat, setLastBeat = Solid.createSignal (System.DateTime.Now)
    let beats, setBeats = Solid.createSignal 0)

    let heartbeat = createPolled (fun _ ->
        setBeats (beats() + 1)
        setLastBeat (System.DateTime.Now)
    ) 1000

    let timeSinceLastBeat = Solid.createMemo (fun () ->
        System.DateTime.Now - lastBeat()
    )

    Html.div () {
        Html.div (
            class' = sprintf "heartbeat %s"
                (if timeSinceLastBeat().TotalMilliseconds < 1500.0 then "alive" else "warning"),
            style = {|
                width = "20px"
                height = "20px"
                background = if timeSinceLastBeat().TotalMilliseconds < 1500.0 then "red" else "gray"
                borderRadius = "50%"
                transition = "background 0.3s ease"
            |}
        ) {}

        Html.p () {
            sprintf "Total beats: %d" beats()
        }

        Html.p () {
            sprintf "Last beat: %A" (timeSinceLastBeat().TotalMilliseconds)
        }
    }
}
```

### Polling Progress

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

let PollingProgressExample () =
    let progress, setProgress = Solid.createSignal 0.0)
    let complete, setComplete = Solid.createSignal false

    let simulateProgress = createPolled (fun prev ->
        if prev < 100.0 then
            let newProgress = min 100.0 (prev + (Random.Shared.NextDouble() * 20.0))
            if newProgress >= 100.0 then
                setComplete true
            newProgress
        else
            prev
    ) 500 0.0

    Html.div () {
        Html.div (class' = "progress-container") {
            Html.div (
                class' = "progress-bar",
                style = {|
                    width = sprintf "%.0f%%" progress()
                    background = if complete() then "green" else "blue"
                |}
            ) {}
        }

        Html.p () {
            sprintf "Progress: %.1f%%" progress()
        }

        Solid.Show (``when`` = complete) {
            Html.p (class' = "success") { "Complete!" }
        }
    }
}
```

## API Reference

### Main Functions

| Function | Type Signature |
|----------|---------------|
| `makeTimer` | `(unit -> unit) -> int -> obj -> (unit -> unit)` |
| `makeTimeout` | `(unit -> unit) -> int -> (unit -> unit)` |
| `makeInterval` | `(unit -> unit) -> int -> (unit -> unit)` |
| `createTimer` | `(unit -> unit) -> int -> obj -> unit` |
| `createTimerReactive` | `(unit -> unit) -> Accessor<U2<int, bool>> -> obj -> unit` |
| `createTimeout` | `(unit -> unit) -> int -> unit` |
| `createTimeoutReactive` | `(unit -> unit) -> Accessor<U2<int, bool>> -> unit` |
| `createInterval` | `(unit -> unit) -> int -> unit` |
| `createIntervalReactive` | `(unit -> unit) -> Accessor<U2<int, bool>> -> unit` |
| `createTimeoutLoop` | `(unit -> unit) -> int -> unit` |
| `createTimeoutLoopReactive` | `(unit -> unit) -> Accessor<U2<int, bool>> -> unit` |
| `createPolled<'T>` | `('T option -> 'T) -> int -> Accessor<'T>` |
| `createPolledWithInit<'T>` | `('T -> 'T) -> int -> 'T -> Accessor<'T>` |
| `createPolledReactive<'T>` | `('T option -> 'T) -> Accessor<U2<int, bool>> -> Accessor<'T>` |
| `createPolledReactiveWithInit<'T>` | `('T -> 'T) -> Accessor<U2<int, bool>> -> 'T -> Accessor<'T>` |
| `createIntervalCounter` | `int -> Accessor<int>` |
| `createIntervalCounterReactive` | `Accessor<U2<int, bool>> -> Accessor<int>` |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `pausableDelay` | `Accessor<bool> -> Accessor<int> -> Accessor<U2<int, bool>>` |
| `staticDelay` | `int -> U2<int, bool>` |
| `disabledDelay` | `unit -> U2<int, bool>` |

## Important Notes

### Auto-Cleanup

- `makeTimer` automatically clears when reactive scope is disposed
- Works with `createRoot`, `createEffect`, components

### Reactive Delays

- When delay changes, elapsed fraction carries forward to new delay
- Example: 1000ms changed to 2000ms after 250ms
- 250ms considered 1/4 done
- Next callback after 250ms + 1500ms
- New delay (2000ms) used thereafter

### Pausing Timers

- Use `false` value in reactive delay to pause/disable
- Use `pausableDelay` helper for readable code

### createTimeoutLoop vs createTimer

- `createTimeoutLoop` - delay only updates between executions
- `createTimer` - delay updates immediately, considering elapsed time

### Polling

- `createPolled` calls function immediately, then periodically
- Receives previous value as argument
- Use `createPolledWithInit` for initial value

## Demo

https://codesandbox.io/s/solid-primitives-timer-6n7dt?file=/src/index.tsx

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
