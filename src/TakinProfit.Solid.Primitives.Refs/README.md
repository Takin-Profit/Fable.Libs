<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Refs" alt="Solid Primitives Refs">
</p>

# @solid-primitives/refs

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/refs?style=for-the-badge&label=size)](https://bundlephobia.com/package/@solid-primitives/refs)
[![version](https://img.shields.io/npm/v/@solid-primitives/refs?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/refs)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-2.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Collection of primitives, components and directives that help managing references to JSX elements, keeping track of mounted/unmounted elements.

##### Primitives:

- [`mergeRefs`](#mergerefs) - Utility for chaining multiple `ref` assignments with `props.ref` forwarding
- [`resolveElements`](#resolveelements) - Utility for resolving recursively nested JSX children to a single element or an array of elements
- [`resolveFirst`](#resolvefirst) - Utility for resolving recursively nested JSX children in search of first element that matches a predicate
- [`<Refs>`](#refs) - Get up-to-date references of multiple children elements
- [`<Ref>`](#ref) - Get up-to-date reference to a single child element

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Refs
femto --resolve
```

## Types

### Ref

Type for ref prop - can be element, setter function, or undefined.

```fsharp
type Ref<'T> = U3<'T, ('T -> unit), unit>
```

Helper module:

```fsharp
module Ref =
    let element<'T> (el: 'T) : Ref<'T>
    let setter<'T> (fn: 'T -> unit) : Ref<'T>
    let empty<'T> : Ref<'T>
```

### ResolveChildrenReturn

Return type from resolveElements - accessor with toArray method.

```fsharp
[<AllowNullLiteral>]
type ResolveChildrenReturn<'T> =
    abstract Invoke: unit -> U2<'T, 'T array> option
    abstract toArray: unit -> 'T array
```

## API

### mergeRefs

Utility for chaining multiple ref assignments with props.ref forwarding.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

type ButtonProps = {
    ref: Ref<Browser.Types.HTMLElement>
}

let Button (props: ButtonProps) =
    let mutable localRef: Browser.Types.HTMLElement option = None
    let localSetter = fun el -> localRef <- Some el

    let merged = mergeRefs2 props.ref localSetter

    Html.button (ref' merged) {
        "Click me"
    }

    Solid.onMount (fun () ->
        printfn "Local ref: %A" localRef
    )
```

Merge multiple refs:

```fsharp
let refs = [| props.ref; Ref.setter localSetter |]
let merged = mergeRefs refs
```

**Type signatures:**
```fsharp
let mergeRefs<'T> (refs: Ref<'T> array) : 'T -> unit
let mergeRefs2<'T> (ref1: Ref<'T>) (ref2: 'T -> unit) : 'T -> unit
```

### resolveElements

Utility for resolving recursively nested JSX children to a single element or an array of elements. Returns accessor with `toArray` method.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

type ParentProps = {
    children: JSX.Element
}

let MyComponent (props: ParentProps) =
    let children = resolveElements (fun () -> props.children)

    Html.div () {
        Solid.For (each = children.toArray(), children = fun child _ ->
            Html.div () { sprintf "Element: %s" (child.tagName) }
        )
    }
```

**Type signature:**
```fsharp
let resolveElements (fn: unit -> JSX.Element) : ResolveChildrenReturn<Element>
```

### resolveFirst

Utility for resolving recursively nested JSX children in search of first element that matches a predicate. Returns `Element option`.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

type ParentProps = {
    children: JSX.Element
}

let MyComponent (props: ParentProps) =
    let firstChild = resolveFirst (fun () -> props.children)

    match firstChild() with
    | Some el ->
        Html.div () {
            sprintf "First child: %s" el.tagName
        }
    | None ->
        Html.div () { "No children" }
```

**Type signature:**
```fsharp
let resolveFirst (fn: unit -> JSX.Element) : unit -> Element option
```

### defaultElementPredicate

Default predicate for resolving elements (checks `instanceof Element`).

```fsharp
let predicate = defaultElementPredicate
```

**Type signature:**
```fsharp
let defaultElementPredicate: obj -> bool
```

### Ref Component

Get up-to-date reference to a single child element.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

let SingleRefExample () =
    let buttonRef, setButtonRef = Solid.createSignal (None: Browser.Types.HTMLElement option)

    Html.div () {
        RefComponent setButtonRef {
            Html.button (onClick = fun _ ->
                match buttonRef() with
                | Some el ->
                    el.style.backgroundColor <- "red"
                    printfn "Button clicked!"
                | None -> ()
            ) {
                "Click me to change color"
            }
        }

        Html.p () {
            match buttonRef() with
            | Some el -> sprintf "Ref is set to: %s" el.tagName
            | None -> "Ref is not set yet"
        }
    }
```

**Type signature:**
```fsharp
let RefComponent (setRef: Element option -> unit) : ElementBuilder
```

### Refs Component

Get up-to-date references of multiple children elements.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

let items, setItems = Solid.createSignal [| 1; 2; 3; 4; 5 |]

let MultipleRefsExample () =
    let divRefs, setDivRefs = Solid.createSignal [||]

    Html.div () {
        RefsComponent setDivRefs {
            Solid.For (each = items(), children = fun item _ ->
                Html.div (class' = "item") {
                    sprintf "Item %d" item
                }
            )
        }

        Html.p () {
            sprintf "Found %d elements" divRefs().Length
        }

        Html.ul () {
            Solid.For (each = divRefs(), children = fun el _ ->
                Html.li () {
                    sprintf "Element: %s" el.tagName
                }
            )
        }
    }
```

**Type signature:**
```fsharp
let RefsComponent (setRefs: Element array -> unit) : ElementBuilder
```

## Helper Functions

### isElement

Check if an item is an Element (client-side).

```fsharp
let isEl = isElement someObj
```

**Type signature:**
```fsharp
let isElement (item: obj) : bool
```

### getChildrenArray

Get resolved children as array.

```fsharp
let children = resolveElements (fun () -> props.children)
let array = getChildrenArray children
```

**Type signature:**
```fsharp
let getChildrenArray (resolved: ResolveChildrenReturn<Element>) : Element array
```

### getFirstChild

Get first resolved child.

```fsharp
let children = resolveElements (fun () -> props.children)
let first = getFirstChild children
```

**Type signature:**
```fsharp
let getFirstChild (resolved: ResolveChildrenReturn<Element>) : Element option
```

### createLocalRef

Create a local ref setter that stores to a mutable variable.

```fsharp
let mutableRef, setter = createLocalRef<Browser.Types.HTMLElement>()
```

**Type signature:**
```fsharp
let createLocalRef<'T> () : 'T option ref * ('T -> unit)
```

### filterByTagName

Filter elements by tag name.

```fsharp
let divs = filterByTagName "DIV" elements
```

**Type signature:**
```fsharp
let filterByTagName (tagName: string) (elements: Element array) : Element array
```

### findById

Find element by id.

```fsharp
let element = findById "my-button" elements
```

**Type signature:**
```fsharp
let findById (id: string) (elements: Element array) : Element option
```

### findByClassName

Find element by class name.

```fsharp
let element = findByClassName "active" elements
```

**Type signature:**
```fsharp
let findByClassName (className: string) (elements: Element array) : Element option
```

## Real-World Examples

### Button with Ref Forwarding

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

type ButtonProps = {
    ref: Ref<Browser.Types.HTMLElement>
    onClick: unit -> unit
    children: JSX.Element
}

let MyButton (props: ButtonProps) =
    let mutable internalRef: Browser.Types.HTMLElement option = None

    let merged = mergeRefs [| props.ref; Ref.setter (fun el -> internalRef <- Some el) |]

    Html.button (ref' merged, onClick = props.onClick) {
        props.children
    }

let ButtonUsage () =
    let buttonRef, setButtonRef = Solid.createSignal (Ref.empty<Browser.Types.HTMLElement>)

    Html.div () {
        MyButton (ref = setButtonRef, onClick = fun _ ->
            match buttonRef() with
            | Ref (U3.Case1 el) ->
                printfn "Button ref: %s" el.tagName
            | _ -> ()
        ) {
            "Click me"
        }
    }
```

### Access All Child Elements

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

type ContainerProps = {
    children: JSX.Element
}

let ElementContainer (props: ContainerProps) =
    let elements = resolveElements (fun () -> props.children)
    let elementCount = Solid.createMemo (fun () -> elements.toArray().Length)

    Html.div (class' = "container") {
        Html.p () { sprintf "Contains %d elements" elementCount() }

        Solid.For (each = elements.toArray(), children = fun el _ ->
            Html.div (class' = "element") {
                sprintf "Tag: %s" el.tagName
            }
        )
    }
```

### Find First Specific Element

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

type ParentProps = {
    children: JSX.Element
}

let FirstFinder (props: ParentProps) =
    let firstButton = resolveFirst (fun () -> props.children)

    Html.div () {
        match firstButton() with
        | Some el when el.tagName = "BUTTON" ->
            Html.p () { sprintf "Found button: %s" el.id }
        | Some el ->
            Html.p () { sprintf "First element is %s" el.tagName }
        | None ->
            Html.p () { "No elements found" }

        props.children
    }
```

### Multiple Child Refs

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

let MultipleRefsExample () =
    let items = [| 1; 2; 3; 4 |]
    let elementRefs, setElementRefs = Solid.createSignal [||]

    Html.div () {
        RefsComponent setElementRefs {
            Solid.For (each = items, children = fun i _ ->
                Html.div (id = sprintf "item-%d" i) {
                    sprintf "Item %d" i
                }
            )
        }

        Html.h3 () { "Element References:" }

        Html.ul () {
            Solid.For (each = elementRefs(), children = fun el _ ->
                Html.li () {
                    sprintf "%s: %s" el.id el.tagName
                }
            )
        }
    }
```

### Filter Elements by Tag

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

type FilteredContainerProps = {
    children: JSX.Element
}

let FilteredContainer (props: FilteredContainerProps) =
    let elements = resolveElements (fun () -> props.children)
    let divs = Solid.createMemo (fun () -> filterByTagName "DIV" (elements.toArray()))

    Html.div () {
        Html.h3 () { "DIV Elements:" }

        Solid.For (each = divs(), children = fun el _ ->
            Html.div (class' = "div-item") {
                "This is a DIV"
            }
        )

        Html.hr () {}

        Html.h3 () { "All Elements:" }

        Solid.For (each = elements.toArray(), children = fun el _ ->
            Html.span () { sprintf "%s " el.tagName }
        )
    }
```

### Element Access Pattern

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

type WrapperProps = {
    children: JSX.Element
}

let ElementAccess (props: WrapperProps) =
    let elements = resolveElements (fun () -> props.children)
    let firstChild = Solid.createMemo (fun () -> getFirstChild elements)

    Html.div () {
        match firstChild() with
        | Some el ->
            Html.p () { sprintf "First child: %s" el.tagName }
        | None ->
            Html.p () { "No children" }

        props.children
    }
```

### Conditional Rendering with Refs

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

let ConditionalRefsExample () =
    let showElements, setShowElements = Solid.createSignal true
    let elementRefs, setElementRefs = Solid.createSignal [||]

    Html.div () {
        Html.button (onClick = fun _ -> setShowElements (not showElements())) {
            if showElements() then "Hide" else "Show"
        }

        RefsComponent setElementRefs {
            Solid.Show (``when`` = showElements) {
                Html.div () { "Element 1" }
                Html.div () { "Element 2" }
                Html.div () { "Element 3" }
            }
        }

        Html.p () {
            sprintf "Current refs: %d" elementRefs().Length
        }
    }
```

### Element with Local Ref

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

let LocalRefExample () =
    let mutable buttonRef: Browser.Types.HTMLElement option = None
    let clicked, setClicked = Solid.createSignal false

    let localRefVar, localRefSetter = createLocalRef<Browser.Types.HTMLElement>()

    let mergedRef = mergeRefs [| localRefSetter |]

    Html.div () {
        Html.button (
            ref' mergedRef,
            onClick = fun _ ->
                match buttonRef with
                | Some el ->
                    el.style.backgroundColor <- if clicked() then "green" else "red"
                    setClicked (not clicked())
                | None -> ()
        ) {
            if clicked() then "Reset" else "Click to toggle color"
        }
    }
```

### Find Element by Id

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

type IdFinderProps = {
    children: JSX.Element
    targetId: string
}

let IdFinder (props: IdFinderProps) =
    let elements = resolveElements (fun () -> props.children)
    let targetElement = Solid.createMemo (fun () ->
        findById props.targetId (elements.toArray())
    )

    Html.div () {
        Html.h3 () { sprintf "Looking for ID: %s" props.targetId }

        match targetElement() with
        | Some el ->
            Html.p (class' = "found") {
                sprintf "Found element: %s" el.tagName
            }
        | None ->
            Html.p (class' = "not-found") {
                "Element not found"
            }

        props.children
    }
```

### Dynamic Ref Updates

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

let DynamicRefsExample () =
    let count, setCount = Solid.createSignal 3)
    let elementRefs, setElementRefs = Solid.createSignal [||]

    let renderCount = Solid.createMemo (fun () -> count())

    Html.div () {
        Html.input (
            ``type`` = "number",
            value = string count(),
            onChange = fun e ->
                match System.Int32.TryParse(((e.target :?> HTMLInputElement).value)) with
                | true, n -> setCount n
                | false -> ()
        ) {}

        RefsComponent setElementRefs {
            Solid.For (each = Array.init count() (fun i -> i + 1), children = fun i _ ->
                Html.div (class' = "dynamic-item") {
                    sprintf "Item %d" i
                }
            )
        }

        Html.p () {
            sprintf "Tracking %d elements" elementRefs().Length
        }
    }
```

### Nested Element Resolution

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Refs

let NestedElementExample () =
    let elements = resolveElements (fun () ->
        Html.div () {
            Html.p () { "Level 1" }
            Html.div () {
                Html.p () { "Level 2" }
                Html.div () {
                    Html.p () { "Level 3" }
                }
            }
        }
    )

    Html.div () {
        Html.h3 () { "Nested Elements:" }

        Solid.For (each = elements.toArray(), children = fun el _ ->
            Html.div (class' = sprintf "level-%s" (string el.tagName.[0])) {
                sprintf "Tag: %s" el.tagName
            }
        )
    }
```

## API Reference

### Main Functions

| Function | Type Signature |
|----------|---------------|
| `mergeRefs` | `Ref<'T> array -> 'T -> unit` |
| `mergeRefs2` | `Ref<'T> -> ('T -> unit) -> 'T -> unit` |
| `resolveElements` | `(unit -> JSX.Element) -> ResolveChildrenReturn<Element>` |
| `resolveFirst` | `(unit -> JSX.Element) -> unit -> Element option` |
| `defaultElementPredicate` | `obj -> bool` |

### Components

| Component | Type Signature |
|-----------|---------------|
| `RefComponent` | `(Element option -> unit) -> ElementBuilder` |
| `RefsComponent` | `(Element array -> unit) -> ElementBuilder` |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `isElement` | `obj -> bool` |
| `getChildrenArray` | `ResolveChildrenReturn<Element> -> Element array` |
| `getFirstChild` | `ResolveChildrenReturn<Element> -> Element option` |
| `createLocalRef<'T>` | `unit -> 'T option ref * ('T -> unit)` |
| `filterByTagName` | `string -> Element array -> Element array` |
| `findById` | `string -> Element array -> Element option` |
| `findByClassName` | `string -> Element array -> Element option` |

### Ref Helpers

| Function | Type Signature |
|----------|---------------|
| `Ref.element<'T>` | `'T -> Ref<'T>` |
| `Ref.setter<'T>` | `('T -> unit) -> Ref<'T>` |
| `Ref.empty<'T>` | `Ref<'T>` |

## Important Notes

### Server-Side Rendering

- `defaultElementPredicate` uses `instanceof Element` check on client
- On server, it checks for object with `t` property (generated by JSX compilation)

### Ref Updates

- `Ref` and `Refs` components keep refs up-to-date as children mount/unmount
- Refs are reactive and will update automatically
- Use `Solid.onMount` to access refs after initial mount

### mergeRefs Behavior

- Chains multiple ref assignments together
- Useful for forwarding props.ref to internal element references
- All refs are called in order when element mounts

### resolveElements Behavior

- Recursively resolves nested JSX children
- Returns accessor with `toArray()` method
- Can filter elements by custom predicate

## Demo

https://stackblitz.com/edit/solid-vite-unocss-bkbgap?file=index.tsx

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
