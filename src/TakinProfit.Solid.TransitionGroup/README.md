# TakinProfit.Solid.TransitionGroup

Fable bindings for [solid-transition-group](https://github.com/solidjs/solid-transition-group) - animation primitives for SolidJS.

## Installation

```bash
dotnet add package TakinProfit.Solid.TransitionGroup
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

// Animate mounting/unmounting
Transition(
    name = "fade",
    enterActiveClass = "fade-in",
    exitActiveClass = "fade-out"
) {
    Solid.Show(``when`` = isVisible) {
        Html.div () { "Animated content" }
    }
}
```

## License

MIT
