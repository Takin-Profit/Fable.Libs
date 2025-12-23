# TakinProfit.Solid.Primitives.Timer

Fable bindings for [@solid-primitives/timer](https://github.com/solidjs-community/solid-primitives/tree/main/packages/timer) - reactive timer primitives for SolidJS.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Timer
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Timer

// Create a counter that increments every second
let count = createIntervalCounter 1000

Html.span () { $"Count: {count()}" }
```

## API

### createTimeout / createInterval

Simple timers with automatic cleanup:

```fsharp
// Run once after 1 second
createTimeout (fun () -> printfn "timeout!") 1000

// Run every 1 second
createInterval (fun () -> printfn "tick") 1000
```

### Reactive Timers

Timers with reactive delay that can be paused:

```fsharp
let paused, setPaused = Solid.createSignal false
let delay, setDelay = Solid.createSignal 1000

// Timer pauses when delay returns false
createIntervalReactive (fun () -> printfn "tick")
    (pausableDelay paused delay)

// Pause the timer
setPaused true

// Change the delay
setDelay 500
```

### createPolled

Poll a function periodically:

```fsharp
// Poll every second, get current time
let currentTime = createPolled (fun _ -> System.DateTime.Now) 1000

Html.span () { $"Time: {currentTime()}" }
```

### createIntervalCounter

Simple incrementing counter:

```fsharp
let count = createIntervalCounter 1000

// With reactive delay
let delay = fun () -> U2.Case1 1000
let count = createIntervalCounterReactive delay
```

### createTimeoutLoop

Like interval but delay only updates between executions:

```fsharp
createTimeoutLoop (fun () -> printfn "tick") 1000
```

### makeTimer

Low-level timer with manual cleanup:

```fsharp
let dispose = makeTimeout (fun () -> printfn "done") 1000

// Cancel early if needed
dispose()
```

## Helper Functions

```fsharp
// Create pausable delay accessor
let delay = pausableDelay pausedSignal delaySignal

// Wrap static delay
let d = staticDelay 1000  // U2.Case1 1000

// Create disabled delay
let d = disabledDelay()   // U2.Case2 false
```

## License

MIT
