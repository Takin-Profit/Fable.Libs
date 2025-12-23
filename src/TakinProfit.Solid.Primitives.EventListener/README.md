# TakinProfit.Solid.Primitives.EventListener

Fable bindings for [@solid-primitives/event-listener](https://github.com/solidjs-community/solid-primitives/tree/main/packages/event-listener) - reactive DOM event listeners.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.EventListener
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.EventListener

// Listen to window resize
createEventListener Browser.Dom.window "resize" (fun _ ->
    printfn "Window resized!"
)
```

## License

MIT
