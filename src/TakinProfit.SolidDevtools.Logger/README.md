# TakinProfit.SolidDevtools.Logger

Fable bindings for [@solid-devtools/logger](https://github.com/thetarnav/solid-devtools/tree/main/packages/logger) - console debugging utilities for SolidJS.

## Installation

```bash
dotnet add package TakinProfit.SolidDevtools.Logger
npm install @solid-devtools/logger
```

> **Note**: Requires debugger setup to be initialized first. Import `solid-devtools/setup` or use `SolidDevtools.setup()`.

## Debug Computations

```fsharp
open TakinProfit.SolidDevtools.Logger

// Debug the current computation (call inside effect/memo)
createEffect (fun () ->
    debugComputation()
    // ... effect logic
)

// Debug with options
createEffect (fun () ->
    debugComputationWith DebugComputationOptions.skipInitialRun
    // ... effect logic
)
```

### DebugComputationOptions

```fsharp
DebugComputationOptions.empty           // Default (log initial run)
DebugComputationOptions.skipInitialRun  // Skip logging initial run

// Custom
DebugComputationOptions.withInitialRun false
```

## Debug Signals

```fsharp
let count, setCount = createSignal 0

// Debug a single signal
debugSignal count

// Debug with options
debugSignalWith count DebugSignalOptions.skipObservers

// Debug multiple signals
let a, _ = createSignal 1
let b, _ = createSignal 2
debugSignals [| a; b |]
```

### DebugSignalOptions

```fsharp
DebugSignalOptions.empty             // Default
DebugSignalOptions.skipObservers     // Don't track observers
DebugSignalOptions.skipInitialValue  // Don't log initial value

// Chain options
DebugSignalOptions.empty
|> DebugSignalOptions.withObservers false
|> DebugSignalOptions.withInitialValue false
```

## Debug Owner

```fsharp
// Debug all signals in current component
let MyComponent props =
    debugOwnerSignals()
    // ... component logic

// Debug all computations in current component
let MyComponent props =
    debugOwnerComputations()
    // ... component logic
```

## Debug Props

```fsharp
let MyComponent props =
    debugProps props  // Logs all prop values and changes

    Html.div [
        text props.title
    ]
```

## Console Output

When debugging, the console will show:
- **Initial state**: Value, name, dependencies, execution time
- **Updates**: New value, previous value, sources that triggered update
- **Disposal**: When computation/owner is cleaned up
- **Observer changes**: When signal observers change
