# TakinProfit.Solid.Primitives.Scroll

Fable bindings for [@solid-primitives/scroll](https://github.com/solidjs-community/solid-primitives/tree/main/packages/scroll) - reactive scroll position tracking.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Scroll
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let scroll = useWindowScrollPosition()

Solid.createEffect (fun () ->
    printfn "Scroll: x=%f y=%f" scroll.x scroll.y
)
```

## API

### useWindowScrollPosition

Singleton for window scroll (shared across components):

```fsharp
let scroll = useWindowScrollPosition()
scroll.x  // horizontal scroll
scroll.y  // vertical scroll
```

### createScrollPosition

Track scroll on window or specific element:

```fsharp
// Window scroll
let scroll = createScrollPosition()

// Specific element
let scroll = createScrollPositionFor myElement

// Reactive element reference
let scroll = createScrollPositionForRef (fun () -> ref())
```

### Utilities

```fsharp
// Find scrollable parent
let parent = getScrollParent (Some element)

// Check if element is scrollable
let scrollable = isScrollable element

// Get position once (non-reactive)
let pos = getScrollPosition element
```

### Helper Functions

```fsharp
hasScrolledPast 100.0 scroll  // true if scrolled past 100px
isAtTop scroll                 // true if at top
hasHorizontalScroll scroll     // true if scrolled horizontally
```

## License

MIT
