<p>
  <img width="100%" src="https://assets.solidjs.com/banner?project=TransitionGroup&type=core" alt="Solid Transition Group">
</p>

# solid-transition-group

[![Version](https://img.shields.io/npm/v/solid-transition-group?style=for-the-badge)](https://www.npmjs.com/package/solid-transition-group)
[![Downloads](https://img.shields.io/npm/dw/solid-transition-group?color=blue&style=for-the-badge)](https://www.npmjs.com/package/solid-transition-group)

Components for applying animations when children elements enter or leave the DOM. Inspired by React Transition Group and Vue Transitions for SolidJS library.

## Installation

```bash
dotnet add package TakinProfit.Solid.TransitionGroup
femto --resolve
```

## Core Features

- **CSS Transitions** - Automatic CSS class generation for enter/leave animations
- **JavaScript Animations** - Web Animations API support for custom animations
- **Transition Modes** - Control timing of enter/leave transitions
- **Transition Groups** - Animate multiple elements with FLIP technique
- **Move Animations** - Smooth position changes for re-ordered elements

## Types

### TransitionMode

Controls timing sequence of leaving/entering transitions.

```fsharp
[<RequireQualifiedAccess; StringEnum>]
type TransitionMode =
    | [<CompiledName("inout")>] InOut   // Wait for entering element to finish before exiting
    | [<CompiledName("outin")>] OutIn   // Wait for exiting element to finish before entering
```

### TransitionProps

Props for `Transition` component.

```fsharp
type TransitionProps =
    { name: string option                // Auto-generate CSS class names (e.g., "fade" -> .fade-enter)
      enterActiveClass: string option    // CSS class for enter transition duration
      enterClass: string option          // CSS class at start of enter transition
      enterToClass: string option        // CSS class after enter transition starts
      exitActiveClass: string option     // CSS class for exit transition duration
      exitClass: string option           // CSS class at start of exit transition
      exitToClass: string option         // CSS class after exit transition starts
      appear: bool option                // Apply transition on initial render
      mode: string option                // "inout" or "outin"
      onBeforeEnter: (Element -> unit) option
      onEnter: (Element -> (unit -> unit) -> unit) option
      onAfterEnter: (Element -> unit) option
      onBeforeExit: (Element -> unit) option
      onExit: (Element -> (unit -> unit) -> unit) option
      onAfterExit: (Element -> unit) option }
```

### TransitionGroupProps

Props for `TransitionGroup` component (includes all `TransitionProps` plus `moveClass`).

```fsharp
type TransitionGroupProps =
    { name: string option
      enterActiveClass: string option
      enterClass: string option
      enterToClass: string option
      exitActiveClass: string option
      exitClass: string option
      exitToClass: string option
      moveClass: string option          // CSS class for moving elements
      appear: bool option
      onBeforeEnter: (Element -> unit) option
      onEnter: (Element -> (unit -> unit) -> unit) option
      onAfterEnter: (Element -> unit) option
      onBeforeExit: (Element -> unit) option
      onExit: (Element -> (unit -> unit) -> unit) option
      onAfterExit: (Element -> unit) option }
```

## API

### Transition

Applies transition effects to single element/component. Doesn't render extra DOM element.

#### CSS Usage

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

let isVisible, setVisible = Solid.createSignal true)

Html.div () {
    TransitionComponents.Transition (TransitionProps.withName "slide-fade") {
        Solid.Show (``when`` = (fun () -> isVisible())) {
            Html.div () { "Hello" }
        }
    }

    Html.button (Ev.onClick (fun _ -> setVisible (not isVisible()))) {
        "Toggle"
    }
}
```

CSS:

```css
.slide-fade-enter-active,
.slide-fade-exit-active {
  transition: opacity 0.3s, transform 0.3s;
}

.slide-fade-enter,
.slide-fade-exit-to {
  transform: translateX(10px);
  opacity: 0;
}

.slide-fade-enter {
  transform: translateX(-10px);
}
```

#### JavaScript Usage

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

let isVisible, setVisible = Solid.createSignal true)

let props =
    { TransitionProps.empty with
        onEnter = Some (fun el done ->
            let animation = emitJsExpr (el, [| [| "opacity" ==> 0 ]; [| "opacity" ==> 1 ] |], {| duration = 600 |}) "$0.animate($1, $2)"
            emitJsExpr (animation, done) "$0.finished.then($1)"
        )
        onExit = Some (fun el done ->
            let animation = emitJsExpr (el, [| [| "opacity" ==> 1 ]; [| "opacity" ==> 0 ] |], {| duration = 600 |}) "$0.animate($1, $2)"
            emitJsExpr (animation, done) "$0.finished.then($1)"
        )
    }

Html.div () {
    TransitionComponents.Transition props {
        Solid.Show (``when`` = (fun () -> isVisible())) {
            Html.div () { "Hello" }
        }
    }
}
```

**Type signatures:**
```fsharp
let Transition (props: TransitionProps) : ElementBuilder
let TransitionNamed (name: string) : ElementBuilder
```

### TransitionGroup

Applies transition effects to multiple elements/components with FLIP animations.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

let items, setItems = Solid.createSignal [| { id = 1; text = "Item 1" }; { id = 2; text = "Item 2" } |])

Html.ul () {
    TransitionComponents.TransitionGroup (TransitionGroupProps.withName "slide") {
        Solid.For (each = items(), children = fun item _ ->
            Html.li () { item.text }
        )
    }
}
```

**Type signatures:**
```fsharp
let TransitionGroup (props: TransitionGroupProps) : ElementBuilder
let TransitionGroupNamed (name: string) : ElementBuilder
```

## Props Helpers

### TransitionProps

```fsharp
// Default empty props
let empty: TransitionProps

// Create props with name
let withName (name: string) : TransitionProps

// Predefined transitions
let fade: TransitionProps
let slide: TransitionProps

// Enable appear
let withAppear (props: TransitionProps) : TransitionProps

// Set mode
let withModeInOut (props: TransitionProps) : TransitionProps
let withModeOutIn (props: TransitionProps) : TransitionProps

// Convert to JS object
let toJsObj (props: TransitionProps) : obj
```

### TransitionGroupProps

```fsharp
// Default empty props
let empty: TransitionGroupProps

// Create props with name
let withName (name: string) : TransitionGroupProps

// Enable appear
let withAppear (props: TransitionGroupProps) : TransitionGroupProps

// Convert to JS object
let toJsObj (props: TransitionGroupProps) : obj
```

## CSS Classes

Transition components automatically generate CSS classes:

| Name | Description |
|-------|-------------|
| `{name}-enter` | Applied at start of enter transition |
| `{name}-enter-active` | Applied during entire enter transition |
| `{name}-enter-to` | Applied after enter transition starts |
| `{name}-exit` | Applied at start of exit transition |
| `{name}-exit-active` | Applied during entire exit transition |
| `{name}-exit-to` | Applied after exit transition starts |
| `{name}-move` | Applied to moving elements (TransitionGroup only) |

## JavaScript Events

| Event | Parameters | Description |
|--------|-------------|-------------|
| `onBeforeEnter` | `element: Element` | Called before enter transition starts |
| `onEnter` | `element: Element, done: unit -> unit` | Called when enter starts. Call `done` to end |
| `onAfterEnter` | `element: Element` | Called after enter transition ends |
| `onBeforeExit` | `element: Element` | Called before exit transition starts |
| `onExit` | `element: Element, done: unit -> unit` | Called when exit starts. Call `done` to end |
| `onAfterExit` | `element: Element` | Called after exit transition ends |

## JavaScript Animation Helpers

```fsharp
// Create animated transition props
let createAnimatedTransitionProps (enterKeyframes: obj array) (exitKeyframes: obj array) (duration: int) (easing: string) : TransitionProps

// Fade keyframes
let fadeInKeyframes: obj array
let fadeOutKeyframes: obj array

// Slide keyframes
let slideInFromLeftKeyframes: obj array
let slideOutToLeftKeyframes: obj array
let slideInFromRightKeyframes: obj array
let slideOutToRightKeyframes: obj array

// Scale keyframes
let scaleInKeyframes: obj array
let scaleOutKeyframes: obj array

// Predefined transitions
let fadeTransitionProps (duration: int) : TransitionProps
let slideLeftTransitionProps (duration: int) : TransitionProps
let slideRightTransitionProps (duration: int) : TransitionProps
let scaleTransitionProps (duration: int) : TransitionProps
```

## Real-World Examples

### Basic Fade Transition

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

let BasicFadeTransitionExample () =
    let show, setShow = Solid.createSignal false)

    Html.div () {
        Html.button (Ev.onClick (fun _ -> setShow (not show()))) {
            "Toggle"
        }

        TransitionComponents.Transition (TransitionProps.fade) {
            Solid.Show (``when`` = (fun () -> show())) {
                Html.div (class' = "content") {
                    "Hello, World!"
                }
            }
        }
    }
}
```

### Slide Transition with CSS

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

let SlideTransitionExample () =
    let currentTab, setCurrentTab = Solid.createSignal "home")

    let tabs = [|
        { id = "home"; label = "Home" }
        { id = "profile"; label = "Profile" }
        { id = "settings"; label = "Settings" }
    |]

    Html.div () {
        Html.nav () {
            Solid.For (each = tabs, children = fun tab _ ->
                Html.button (
                    Ev.onClick (fun _ -> setCurrentTab tab.id),
                    classList = {| active = currentTab() = tab.id |}
                ) {
                    tab.label
                }
            )
        }

        TransitionComponents.Transition (TransitionProps.slide) {
            Solid.For (each = tabs, children = fun tab _ ->
                Html.div (
                    style = {| display = if currentTab() = tab.id then "block" else "none" |},
                    key = tab.id
                ) {
                    sprintf "Content for %s" tab.label
                }
            )
        }
    }
}
```

### Transition Group for List

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

type TodoItem = { id: int; text: string }

let TransitionGroupListExample () =
    let todos, setTodos = Solid.createSignal [| { id = 1; text = "Learn Solid" }; { id = 2; text = "Build apps" } |])

    let addTodo () =
        let newId = todos() |> Array.map (fun t -> t.id) |> Array.max + 1
        setTodos (Array.append todos() [| { id = newId; text = "New todo" } |])

    let removeTodo id =
        setTodos (todos() |> Array.filter (fun t -> t.id <> id))

    Html.div () {
        Html.button (Ev.onClick (fun _ -> addTodo())) {
            "Add Todo"
        }

        Html.ul () {
            TransitionComponents.TransitionGroup (TransitionGroupProps.withName "list") {
                Solid.For (each = todos(), children = fun todo _ ->
                    Html.li (
                        Ev.onClick (fun _ -> removeTodo todo.id),
                        key = string todo.id
                    ) {
                        todo.text
                    }
                )
            }
        }
    }
}
```

### Animated Transition with JavaScript

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

let AnimatedTransitionExample () =
    let show, setShow = Solid.createSignal true)

    Html.div () {
        Html.button (Ev.onClick (fun _ -> setShow (not show()))) {
            "Toggle"
        }

        TransitionComponents.Transition (TransitionHelpers.fadeTransitionProps 600) {
            Solid.Show (``when`` = (fun () -> show())) {
                Html.div (class' = "card") {
                    "Animated content!"
                }
            }
        }
    }
}
```

### Transition Mode - InOut

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

let InOutModeExample () =
    let currentPage, setCurrentPage = Solid.createSignal "page1")

    Html.div () {
        Html.button (
            Ev.onClick (fun _ ->
                setCurrentPage (if currentPage() = "page1" then "page2" else "page1")
            )
        ) {
            "Switch Page"
        }

        TransitionComponents.Transition (TransitionProps.withModeInOut (TransitionProps.fade)) {
            Solid.Show (``when`` = (fun () -> currentPage() = "page1"), key = "page1") {
                Html.div () { "Page 1 Content" }
            }

            Solid.Show (``when`` = (fun () -> currentPage() = "page2"), key = "page2") {
                Html.div () { "Page 2 Content" }
            }
        }
    }
}
```

### Transition Mode - OutIn

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

let OutInModeExample () =
    let currentPage, setCurrentPage = Solid.createSignal "page1")

    Html.div () {
        Html.button (
            Ev.onClick (fun _ ->
                setCurrentPage (if currentPage() = "page1" then "page2" else "page1")
            )
        ) {
            "Switch Page"
        }

        TransitionComponents.Transition (TransitionProps.withModeOutIn (TransitionProps.fade)) {
            Solid.Show (``when`` = (fun () -> currentPage() = "page1"), key = "page1") {
                Html.div () { "Page 1 Content" }
            }

            Solid.Show (``when`` = (fun () -> currentPage() = "page2"), key = "page2") {
                Html.div () { "Page 2 Content" }
            }
        }
    }
}
```

### Appear on Mount

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

let AppearExample () =
    Html.div () {
        TransitionComponents.Transition (TransitionProps.withAppear (TransitionProps.fade)) {
            Html.div () { "Content fades in on mount" }
        }
    }
}
```

### Animated List with Move

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

let AnimatedListExample () =
    let items, setItems = Solid.createSignal [| "Item 1"; "Item 2"; "Item 3" |])

    let moveUp () =
        if items().Length > 1 then
            let moved = items()[0] :: (items() |> List.tail |> List.ofArray)
            setItems (moved |> List.toArray)

    let moveDown () =
        if items().Length > 1 then
            let moved = (items() |> Array.toList |> List.tail) @ [| items()[0] |]
            setItems (moved |> List.toArray)

    Html.div () {
        Html.button (Ev.onClick (fun _ -> moveUp())) {
            "Move First Down"
        }

        Html.button (Ev.onClick (fun _ -> moveDown())) {
            "Move Last Up"
        }

        Html.ul () {
            TransitionComponents.TransitionGroup (TransitionGroupProps.withName "move") {
                Solid.For (each = items(), children = fun (item, i) _ ->
                    Html.li (
                        key = sprintf "item-%d" i,
                        style = {| transition = "all 0.5s ease" |}
                    ) {
                        item
                    }
                )
            }
        }
    }
}
```

### Modal with Animation

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

let ModalExample () =
    let isOpen, setIsOpen = Solid.createSignal false)
    let modalContent, setModalContent = Solid.createSignal "")

    let openModal content =
        setIsOpen true
        setModalContent content

    let closeModal () =
        setIsOpen false

    Html.div () {
        Html.button (Ev.onClick (fun _ -> openModal "Modal content here...")) {
            "Open Modal"
        }

        TransitionComponents.Transition (TransitionProps.fade) {
            Solid.Show (``when`` = (fun () -> isOpen())) {
                Html.div (class' = "modal-backdrop") {
                    Html.div (class' = "modal") {
                        Html.h2 () { "Modal" }
                        Html.p () { modalContent() }
                        Html.button (Ev.onClick (fun _ -> closeModal())) {
                            "Close"
                        }
                    }
                }
            }
        }
    }
}
```

### Accordion with Animation

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

type AccordionItem = { id: string; title: string; content: string }

let AccordionExample () =
    let openId, setOpenId = Solid.createSignal None)

    let items = [|
        { id = "1"; title = "Section 1"; content = "Content 1" }
        { id = "2"; title = "Section 2"; content = "Content 2" }
        { id = "3"; title = "Section 3"; content = "Content 3" }
    |]

    let toggle id =
        setOpenId (if openId() = Some id then None else Some id)

    Html.div () {
        Solid.For (each = items, children = fun item _ ->
            Html.div () {
                Html.button (Ev.onClick (fun _ -> toggle item.id)) {
                    item.title
                }

                TransitionComponents.Transition (TransitionProps.fade) {
                    Solid.Show (``when`` = (fun () -> openId() = Some item.id), key = item.id) {
                        Html.div (class' = "accordion-content") {
                            item.content
                        }
                    }
                }
            }
        )
    }
}
```

### Draggable List with FLIP

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

let DraggableListExample () =
    let items, setItems = Solid.createSignal [| { id = 1; text = "Item 1" }; { id = 2; text = "Item 2" } |])

    let swap index1 index2 =
        let arr = items() |> Array.copy
        let temp = arr.[index1]
        arr.[index1] <- arr.[index2]
        arr.[index2] <- temp
        setItems arr

    Html.ul () {
        TransitionComponents.TransitionGroup (TransitionGroupProps.withName "flip") {
            Solid.For (each = items(), children = fun (item, index) _ ->
                Html.li (
                    key = string item.id,
                    style = {| transform = "transition: all 0.3s ease" |}
                ) {
                    item.text
                    Html.button (Ev.onClick (fun _ -> if index > 0 then swap index (index - 1)), disabled = index = 0) {
                        "↑"
                    }
                    Html.button (Ev.onClick (fun _ -> if index < items().Length - 1 then swap index (index + 1)), disabled = index = items().Length - 1) {
                        "↓"
                    }
                }
            )
        }
    }
}
```

### Toast Notifications

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

type Toast = { id: int; message: string; type: string }

let ToastExample () =
    let toasts, setToasts = Solid.createSignal [| |])

    let addToast message ``type`` =
        let newId = System.DateTime.Now.Ticks |> int
        setToasts (Array.append toasts() [| { id = newId; message = message; ``type`` = ``type`` } |])
        // Auto dismiss after 3 seconds
        Browser.Dom.window.setTimeout (fun () ->
            setToasts (toasts() |> Array.filter (fun t -> t.id <> newId))
        ) 3000 |> ignore

    Html.div () {
        Html.button (Ev.onClick (fun _ -> addToast "Success message!" "success")) {
            "Success Toast"
        }

        Html.button (Ev.onClick (fun _ -> addToast "Error message!" "error")) {
            "Error Toast"
        }

        Html.div (class' = "toast-container") {
            TransitionComponents.TransitionGroup (TransitionGroupProps.withName "toast") {
                Solid.For (each = toasts(), children = fun toast _ ->
                    Html.div (
                        classList = {| toast = true; success = toast.``type`` = "success"; error = toast.``type`` = "error" |},
                        key = string toast.id
                    ) {
                        toast.message
                    }
                )
            }
        }
    }
}
```

### Page Transitions

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup

let PageTransitionExample () =
    let currentPage, setCurrentPage = Solid.createSignal "home")

    let pages = [|
        { id = "home"; title = "Home"; component = fun () -> Html.div () { "Home Page" } }
        { id = "about"; title = "About"; component = fun () -> Html.div () { "About Page" } }
        { id = "contact"; title = "Contact"; component = fun () -> Html.div () { "Contact Page" } }
    |]

    Html.div () {
        Html.nav () {
            Solid.For (each = pages, children = fun page _ ->
                Html.a (href = page.id, Ev.onClick (fun _ -> setCurrentPage page.id)) {
                    page.title
                }
            )
        }

        TransitionComponents.Transition (TransitionProps.withModeInOut (TransitionProps.fade)) {
            Solid.For (each = pages, children = fun page _ ->
                Html.div (
                    style = {| display = if currentPage() = page.id then "block" else "none" |},
                    key = page.id
                ) {
                    page.component()
                }
            )
        }
    }
}
```

### Animated Route Changes

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup
open TakinProfit.Solid.Router

let AnimatedRouteExample () =
    let location = SolidRouter.useLocation ()

    Html.div () {
        TransitionComponents.Transition (TransitionProps.fade) {
            Html.div (key = location.pathname) {
                // Route content here
                Html.p () { sprintf "Current: %s" location.pathname }
            }
        }
    }
}
```

## API Reference

### Components

| Component | Type Signature |
|-----------|---------------|
| `TransitionComponents.Transition` | `TransitionProps -> ElementBuilder` |
| `TransitionComponents.TransitionNamed` | `string -> ElementBuilder` |
| `TransitionComponents.TransitionGroup` | `TransitionGroupProps -> ElementBuilder` |
| `TransitionComponents.TransitionGroupNamed` | `string -> ElementBuilder` |

### Props Helpers

| Helper | Type Signature |
|---------|---------------|
| `TransitionProps.empty` | `TransitionProps` |
| `TransitionProps.withName` | `string -> TransitionProps` |
| `TransitionProps.fade` | `TransitionProps` |
| `TransitionProps.slide` | `TransitionProps` |
| `TransitionProps.withAppear` | `TransitionProps -> TransitionProps` |
| `TransitionProps.withModeInOut` | `TransitionProps -> TransitionProps` |
| `TransitionProps.withModeOutIn` | `TransitionProps -> TransitionProps` |
| `TransitionGroupProps.empty` | `TransitionGroupProps` |
| `TransitionGroupProps.withName` | `string -> TransitionGroupProps` |
| `TransitionGroupProps.withAppear` | `TransitionGroupProps -> TransitionGroupProps` |

### Animation Helpers

| Helper | Type Signature |
|---------|---------------|
| `createAnimatedTransitionProps` | `obj array -> obj array -> int -> string -> TransitionProps` |
| `fadeInKeyframes` | `obj array` |
| `fadeOutKeyframes` | `obj array` |
| `slideInFromLeftKeyframes` | `obj array` |
| `slideOutToLeftKeyframes` | `obj array` |
| `slideInFromRightKeyframes` | `obj array` |
| `slideOutToRightKeyframes` | `obj array` |
| `scaleInKeyframes` | `obj array` |
| `scaleOutKeyframes` | `obj array` |
| `fadeTransitionProps` | `int -> TransitionProps` |
| `slideLeftTransitionProps` | `int -> TransitionProps` |
| `slideRightTransitionProps` | `int -> TransitionProps` |
| `scaleTransitionProps` | `int -> TransitionProps` |

## Important Notes

### CSS Transitions

- Classes auto-generated based on `name` prop
- Default name is `"s"` (not `"slide"` or `"fade"`)
- Must define transition in CSS for smooth animations

### JavaScript Animations

- Call `done` to end transition manually
- If `done` not provided, waits for `transitionend` or `animationend`
- Use Web Animations API for smooth custom animations

### Transition Modes

- Default: enter and exit simultaneously
- `InOut`: wait for enter before exit
- `OutIn`: wait for exit before enter

### Appear

- Default: no transition on initial render
- Set `appear = true` for initial transition
- May cause flash with SSR - handle manually

### TransitionGroup

- Supports FLIP animations for moving elements
- `moveClass` applied when element changes position
- Must set `key` on children for proper animations

## Demo

Kitchen sink demo: https://solid-transition-group.netlify.app/

Source code: https://github.com/solidjs-community/solid-transition-group/blob/main/dev/src/pages/kitchen-sink.tsx

## License

MIT
