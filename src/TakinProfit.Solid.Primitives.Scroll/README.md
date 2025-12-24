<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Scroll" alt="Solid Primitives Scroll">
</p>

# @solid-primitives/scroll

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/scroll?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/scroll)
[![version](https://img.shields.io/npm/v/@solid-primitives/scroll?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/scroll)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-2.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Reactive primitives to react to element/window scrolling.

- [`createScrollPosition`](#createscrollposition) - Reactive primitive providing a store-like object with current scroll position
- [`useWindowScrollPosition`](#usewindowscrollposition) - Singleton reactive object with current window scroll position
- [`getScrollPosition`](#getscrollposition) - Get scroll position of element/window
- [`getScrollParent`](#getscrollparent) - Find scrollable parent element
- [`isScrollable`](#isscrollable) - Check if element is scrollable

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Scroll
femto --resolve
```

## Types

### Position

Scroll position with x and y coordinates.

```fsharp
[<AllowNullLiteral>]
type Position =
    abstract x: float with get
    abstract y: float with get
```

## API

### createScrollPosition

Reactive primitive providing a store-like object with current scroll position. Target defaults to window if not specified.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

// Window scroll (default)
let windowScroll = createScrollPosition ()

Solid.createEffect (fun () ->
    printfn "Scroll: x=%f y=%f" windowScroll.x windowScroll.y
)
```

With element:

```fsharp
let elRef, setElRef = Solid.createSignal<Browser.Types.Element option> None

let scroll = createScrollPositionAccessor (fun () ->
    elRef() |> Option.toObj
)

Solid.createEffect (fun () ->
    printfn "Element scroll: %f" scroll.y
)
```

**Type signatures:**
```fsharp
let createScrollPosition () : Position
let createScrollPositionFor (target: Element) : Position
let createScrollPositionForWindow (target: Window) : Position
let createScrollPositionAccessor (target: Accessor<obj>) : Position
let createScrollPositionForRef (target: Accessor<Element option>) : Position
```

### useWindowScrollPosition

Returns a reactive object with current window scroll position. This is a singleton root primitive - object instance, signals and event-listeners are shared between dependents, making it optimized for use in multiple places at once.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let scroll = useWindowScrollPosition ()

Solid.createEffect (fun () ->
    printfn "Window scroll: x=%f y=%f" scroll.x scroll.y
)
```

**Type signature:**
```fsharp
let useWindowScrollPosition () : Position
```

### getScrollPosition

Get an `{ x: number, y: number }` object of element/window scroll position.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

// Get element scroll
let el = Browser.Dom.document.getElementById "my-div"
let elPos = getScrollPosition el

// Get window scroll
let windowPos = getWindowScrollPosition ()
```

**Type signatures:**
```fsharp
let getScrollPosition (target: obj) : Position
let getElementScrollPosition (el: Element) : Position
let getWindowScrollPosition () : Position
```

### getScrollParent

Get scroll parent of an element (the first scrollable ancestor).

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let el = Browser.Dom.document.getElementById "my-div"
let scrollParent = getScrollParent (Some el)
```

**Type signature:**
```fsharp
let getScrollParent (node: Element option) : Element
```

### isScrollable

Check if an element is scrollable.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let el = Browser.Dom.document.getElementById "my-div"
if isScrollable el then
    printfn "Element is scrollable"
```

**Type signature:**
```fsharp
let isScrollable (node: Element) : bool
```

## Helper Functions

### scrollX

Get x (horizontal) scroll position as an accessor.

```fsharp
let x = scrollX windowScroll
x() // -> float
```

**Type signature:**
```fsharp
let scrollX (pos: Position) : Accessor<float>
```

### scrollY

Get y (vertical) scroll position as an accessor.

```fsharp
let y = scrollY windowScroll
y() // -> float
```

**Type signature:**
```fsharp
let scrollY (pos: Position) : Accessor<float>
```

### createScrollPositionLazy

Create a scroll position tracker for a ref that will be populated later.

```fsharp
let mutable myEl: Element option = None
let scroll = createScrollPositionLazy (fun () -> myEl)
```

**Type signature:**
```fsharp
let createScrollPositionLazy (getRef: unit -> Element option) : Position
```

### hasScrolledPast

Check if user has scrolled past a certain threshold.

```fsharp
if hasScrolledPast 100.0 windowScroll then
    printfn "User scrolled past 100px"
```

**Type signature:**
```fsharp
let hasScrolledPast (threshold: float) (pos: Position) : bool
```

### isAtTop

Check if user is at the top of the scroll container.

```fsharp
if isAtTop windowScroll then
    printfn "At the top"
```

**Type signature:**
```fsharp
let isAtTop (pos: Position) : bool
```

### hasHorizontalScroll

Check if user is scrolled horizontally.

```fsharp
if hasHorizontalScroll windowScroll then
    printfn "Scrolled horizontally"
```

**Type signature:**
```fsharp
let hasHorizontalScroll (pos: Position) : bool
```

## Real-World Examples

### Window Scroll Position

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let WindowScrollExample () =
    let scroll = createScrollPosition ()

    let isScrolled = Solid.createMemo (fun () -> scroll.y > 100.0)

    Html.div () {
        Html.nav (class' = sprintf "nav %s" (if isScrolled() then "scrolled" else "")) {
            "Navigation"
        }

        Html.div (style = {| height = "200vh"; background = "lightgray" |}) {
            sprintf "Scroll position: %.0f" scroll.y
        }
    }
```

### Element Scroll Position

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let ElementScrollExample () =
    let elRef, setElRef = Solid.createSignal<Browser.Types.Element option> None

    let scroll = createScrollPositionForRef elRef

    Html.div () {
        Html.div (
            ref = fun el -> setElRef (Some el),
            style = {| height = "200px"; overflow = "auto"; border = "1px solid black" |}
        ) {
            Html.div (style = {| height = "500px"; background = "lightblue" |}) {
                sprintf "Scroll position: %.0f" scroll.y
            }
        }

        Html.p () {
            sprintf "Element is scrolled: %b" (scroll.y > 0.0)
        }
    }
```

### Back to Top Button

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let BackToTopButton () =
    let scroll = createScrollPosition ()

    let scrollToTop () =
        Browser.Dom.window.scrollTo (0.0, 0.0)

    Html.div () {
        Solid.Show (``when`` = (fun () -> hasScrolledPast 300.0 scroll)) {
            Html.button (
                class' = "back-to-top",
                onClick = fun _ -> scrollToTop ()
            ) {
                "↑ Back to Top"
            }
        }
    }
```

### Scroll-Dependent Header

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let ScrollHeaderExample () =
    let scroll = createScrollPosition ()

    let isHeaderHidden = Solid.createMemo (fun () -> scroll.y > 50.0 && scroll.y < 150.0)

    Html.div () {
        Html.header (
            class' = sprintf "header %s" (if isHeaderHidden() then "hidden" else ""),
            style = {|
                position = "sticky"
                top = "0"
                transition = "transform 0.3s ease"
                transform = if isHeaderHidden() then "translateY(-100%)" else "translateY(0)"
            |}
        ) {
            "Scroll to hide/show header"
        }

        Html.div (style = {| height = "200vh"; background = "lightgray" |}) {
            sprintf "Current Y: %.0f" scroll.y
        }
    }
```

### Lazy Load on Scroll

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let LazyLoadExample () =
    let scroll = useWindowScrollPosition ()
    let loaded, setLoaded = Solid.createSignal false)

    let elementRef, setElementRef = Solid.createSignal<Browser.Types.HTMLElement option> None

    Solid.createEffect (fun () ->
        match elementRef() with
        | Some el ->
            let rect = el.getBoundingClientRect()
            let windowHeight = Browser.Dom.window.innerHeight

            // Load when element is within 100px of viewport
            if rect.top < (float windowHeight + 100.0) then
                setLoaded true
        | None -> ()
    )

    Html.div () {
        Html.div (style = {| height = "100vh"; background = "lightgray" |}) {
            "Scroll down"
        }

        Html.div (
            ref = fun el -> setElementRef (Some el),
            style = {| minHeight = "200px"; background = "white"; border = "1px solid black" |}
        ) {
            if loaded() then
                Html.p () { "Content loaded!" }
            else
                Html.p () { "Loading..." }
        }
    }
```

### Scroll Progress Bar

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let ScrollProgressBarExample () =
    let scroll = createScrollPosition ()
    let docHeight = Browser.Dom.window.document.documentElement.scrollHeight
    let windowHeight = float Browser.Dom.window.innerHeight

    let progress = Solid.createMemo (fun () ->
        let maxScroll = max 0.0 (float docHeight - windowHeight)
        if maxScroll > 0.0 then
            (scroll.y / maxScroll) * 100.0
        else
            0.0
    )

    Html.div () {
        Html.div (
            class' = "progress-bar",
            style = {|
                position = "fixed"
                top = "0"
                left = "0"
                height = "4px"
                background = "blue"
                width = sprintf "%.1f%%" progress()
            |}
        ) {}

        Html.div (style = {| height = "200vh"; background = "lightgray" |}) {
            sprintf "Progress: %.1f%%" progress()
        }
    }
```

### Horizontal Scroll Detection

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let HorizontalScrollExample () =
    let scroll = createScrollPosition ()

    let showLeftArrow = Solid.createMemo (fun () -> scroll.x > 10.0)
    let showRightArrow = Solid.createMemo (fun () ->
        let el = Browser.Dom.document.getElementById "scroll-container"
        match el with
        | null -> false
        | e ->
            let maxScroll = e.scrollWidth - e.clientWidth
            scroll.x < (float maxScroll - 10.0)
    )

    Html.div () {
        Html.div (
            id = "scroll-container",
            style = {| display = "flex"; overflowX = "auto"; whiteSpace = "nowrap"; border = "1px solid black" |}
        ) {
            [1 .. 20]
            |> List.map (fun i ->
                Html.div (style = {| minWidth = "200px"; margin = "10px"; background = "lightblue" |}) {
                    sprintf "Item %d" i
                }
            )
        }

        Html.button (
            disabled = not (showLeftArrow()),
            onClick = fun _ ->
                let el = Browser.Dom.document.getElementById "scroll-container"
                match el with
                | null -> ()
                | e -> e.scrollLeft <- (int scroll.x) - 200
        ) {
            "←"
        }

        Html.button (
            disabled = not (showRightArrow()),
            onClick = fun _ ->
                let el = Browser.Dom.document.getElementById "scroll-container"
                match el with
                | null -> ()
                | e -> e.scrollLeft <- (int scroll.x) + 200
        ) {
            "→"
        }
    }
```

### Scroll Spy / Active Link

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

type Section =
    { id: string
      title: string }

let sections = [|
    { id = "section1"; title = "Section 1" }
    { id = "section2"; title = "Section 2" }
    { id = "section3"; title = "Section 3" }
|]

let ScrollSpyExample () =
    let scroll = createScrollPosition ()
    let activeSection, setActiveSection = Solid.createSignal sections.[0].id

    Solid.createEffect (fun () ->
        let scrollY = scroll.y + 100.0 // Offset for header

        let active =
            sections
            |> Array.rev
            |> Array.tryFind (fun section ->
                let el = Browser.Dom.document.getElementById section.id
                match el with
                | null -> false
                | e -> (e.offsetTop) < (int scrollY)
            )

        match active with
        | Some section -> setActiveSection section.id
        | None -> ()
    )

    Html.div () {
        Html.nav (style = {| position = "sticky"; top = "0"; background = "white"; padding = "10px"; border = "1px solid black" |}) {
            Solid.For (each = sections, children = fun section _ ->
                Html.a (
                    href = sprintf "#%s" section.id,
                    style = {|
                        display = "block"
                        margin = "5px 0"
                        color = if activeSection() = section.id then "red" else "blue"
                    |}
                ) {
                    section.title
                }
            )
        }

        Solid.For (each = sections, children = fun section _ ->
            Html.section (
                id = section.id,
                style = {| height = "80vh"; background = "lightgray"; margin = "20px 0"; border = "1px solid black" |}
            ) {
                Html.h2 () { section.title }
                Html.p () { "Content..." }
            }
        )
    }
```

### Parallax Effect

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let ParallaxExample () =
    let scroll = createScrollPosition ()

    let translateY = Solid.createMemo (fun () ->
        scroll.y * 0.5
    )

    Html.div () {
        Html.div (
            class' = "parallax-bg",
            style = {|
                height = "300px"
                background = "lightblue"
                position = "relative"
                transform = sprintf "translateY(%.0fpx)" (-translateY())
                transition = "none"
            |}
        ) {
            Html.h1 (style = {| paddingTop = "100px"; textAlign = "center" |}) {
                "Parallax Background"
            }
        }

        Html.div (style = {| height = "100vh"; background = "white" |}) {
            "Scroll to see parallax effect"
        }
    }
```

### Scroll to Element Button

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let ScrollToElementExample () =
    let targetRef, setTargetRef = Solid.createSignal<Browser.Types.HTMLElement option> None

    let scrollToTarget () =
        match targetRef() with
        | Some el ->
            el.scrollIntoView ( {| behavior = "smooth"; block = "start" |})
        | None -> ()

    Html.div () {
        Html.button (onClick = fun _ -> scrollToTarget ()) {
            "Scroll to Target"
        }

        Html.div (style = {| height = "100vh"; background = "lightgray" |}) {
            "Scroll down..."
        }

        Html.div (
            ref = fun el -> setTargetRef (Some el),
            style = {| height = "100vh"; background = "lightblue"; border = "2px solid red" |}
        ) {
            "Target Element"
        }
    }
```

### Virtual Scroll Indicator

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let VirtualScrollIndicatorExample () =
    let scroll = createScrollPosition ()
    let containerRef, setContainerRef = Solid.createSignal<Browser.Types.HTMLElement option> None

    let containerHeight = Solid.createMemo (fun () ->
        match containerRef() with
        | Some el -> float el.clientHeight
        | None -> 0.0
    )

    let totalHeight = 2000.0 // Simulated total content height

    let scrollPercentage = Solid.createMemo (fun () ->
        if totalHeight > 0.0 then
            min 100.0 (scroll.y / totalHeight * 100.0)
        else
            0.0
    )

    Html.div () {
        Html.div (
            ref = fun el -> setContainerRef (Some el),
            style = {| height = "300px"; overflow = "auto"; position = "relative"; border = "1px solid black" |}
        ) {
            Html.div (style = {| height = sprintf "%.0fpx" totalHeight; background = "lightgray" |}) {
                sprintf "Total height: %.0fpx" totalHeight
            }
        }

        Html.div (
            class' = "scroll-indicator",
            style = {|
                position = "absolute"
                right = "0"
                top = sprintf "%d%%" (int (scrollPercentage() * (containerHeight() / totalHeight)))
                height = sprintf "%.0fpx" (containerHeight() / totalHeight * containerHeight())
                width = "10px"
                background = "rgba(0, 0, 255, 0.5)"
            |}
        ) {}
    }
```

### Sticky Sidebar

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let StickySidebarExample () =
    let scroll = createScrollPosition ()
    let sidebarRef, setSidebarRef = Solid.createSignal<Browser.Types.HTMLElement option> None

    let isSticky = Solid.createMemo (fun () ->
        match sidebarRef() with
        | Some el ->
            let rect = el.getBoundingClientRect()
            scroll.y > (float rect.top)
        | None -> false
    )

    Html.div () {
        Html.div (style = {| display = "flex"; height = "100vh" |}) {
            Html.main (style = {| flex = "1"; background = "lightgray"; overflow = "auto" |}) {
                Html.div (style = {| height = "200vh" |}) {
                    sprintf "Scroll position: %.0f" scroll.y
                }
            }

            Html.aside (
                ref = fun el -> setSidebarRef (Some el),
                style = {|
                    width = "200px"
                    background = "white"
                    padding = "20px"
                    marginLeft = "20px"
                    position = if isSticky() then "sticky" else "static"
                    top = if isSticky() then "0" else "auto"
                    border = "1px solid black"
                |}
            ) {
                "Sidebar"
            }
        }
    }
```

### Scrollable Table

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Scroll

let ScrollableTableExample () =
    let scroll = createScrollPosition ()
    let tableContainerRef, setTableContainerRef = Solid.createSignal<Browser.Types.HTMLElement option> None

    let showShadow = Solid.createMemo (fun () ->
        match tableContainerRef() with
        | Some el ->
            let maxScroll = float (el.scrollWidth - el.clientWidth)
            scroll.x < maxScroll && scroll.x > 0.0
        | None -> false
    )

    let data =
        [|
            for i in 1 .. 10 ->
                [| sprintf "Cell %d-1" i; sprintf "Cell %d-2" i; sprintf "Cell %d-3" i; sprintf "Cell %d-4" i |]
        |]

    Html.div () {
        Html.div (
            ref = fun el -> setTableContainerRef (Some el),
            style = {| overflowX = "auto"; maxWidth = "500px"; border = "1px solid black" |}
        ) {
            Html.table () {
                Html.thead () {
                    Html.tr () {
                        Html.th () { "Column 1" }
                        Html.th () { "Column 2" }
                        Html.th () { "Column 3" }
                        Html.th () { "Column 4" }
                    }
                }

                Html.tbody () {
                    Solid.For (each = data, children = fun row _ ->
                        Html.tr () {
                            Solid.For (each = row, children = fun cell _ ->
                                Html.td () { cell }
                            )
                        }
                    )
                }
            }

            Solid.Show (``when`` = showShadow) {
                Html.div (
                    class' = "shadow-indicator",
                    style = {|
                        position = "absolute"
                        right = "0"
                        top = "0"
                        bottom = "0"
                        width = "20px"
                        background = "linear-gradient(to left, rgba(0,0,0,0.2), transparent)"
                        pointerEvents = "none"
                    |}
                ) {}
            }
        }
    }
```

## API Reference

### Main Functions

| Function | Type Signature |
|----------|---------------|
| `createScrollPosition` | `unit -> Position` |
| `createScrollPositionFor` | `Element -> Position` |
| `createScrollPositionForWindow` | `Window -> Position` |
| `createScrollPositionAccessor` | `Accessor<obj> -> Position` |
| `createScrollPositionForRef` | `Accessor<Element option> -> Position` |
| `useWindowScrollPosition` | `unit -> Position` |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `getScrollPosition` | `obj -> Position` |
| `getElementScrollPosition` | `Element -> Position` |
| `getWindowScrollPosition` | `unit -> Position` |
| `getScrollParent` | `Element option -> Element` |
| `isScrollable` | `Element -> bool` |
| `scrollX` | `Position -> Accessor<float>` |
| `scrollY` | `Position -> Accessor<float>` |
| `createScrollPositionLazy` | `(unit -> Element option) -> Position` |
| `hasScrolledPast` | `float -> Position -> bool` |
| `isAtTop` | `Position -> bool` |
| `hasHorizontalScroll` | `Position -> bool` |

## Important Notes

### Position Type

- `Position` is a reactive store-like object with `x` and `y` properties
- Access properties directly for reactive tracking
- Use helper functions to create accessors

### createScrollPosition Behavior

- Defaults to window if no target specified
- Accepts Element, Window, or reactive accessor
- Returns 0 values if target is undefined/null

### useWindowScrollPosition

- Singleton root primitive
- Shared between dependents for better performance
- Use for multiple components tracking window scroll

### Scroll Parent

- `getScrollParent` finds first scrollable ancestor
- Returns `document.scrollingElement` if no scrollable parent found

## Demo

https://codesandbox.io/s/solid-primitives-scroll-xy19c8?file=/index.tsx

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
