<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Mutation%20Observer" alt="Solid Primitives Mutation Observer">
</p>

# @solid-primitives/mutation-observer

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/mutation-observer?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/mutation-observer)
[![size](https://img.shields.io/npm/v/@solid-primitives/mutation-observer?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/mutation-observer)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-2.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Primitive providing ability to watch for changes made to DOM tree. A wrapper for Browser's [MutationObserver](https://developer.mozilla.org/en-US/docs/Web/API/MutationObserver) API.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.MutationObserver
femto --resolve
```

## Types

### MutationRecord

Represents an individual DOM mutation.

```fsharp
[<AllowNullLiteral>]
type MutationRecord =
    abstract ``type``: string with get              // "attributes", "characterData", or "childList"
    abstract target: Node with get                   // The node affected by mutation
    abstract addedNodes: NodeList with get           // Nodes added by mutation
    abstract removedNodes: NodeList with get         // Nodes removed by mutation
    abstract previousSibling: Node option with get   // Previous sibling
    abstract nextSibling: Node option with get        // Next sibling
    abstract attributeName: string option with get    // Name of changed attribute
    abstract attributeNamespace: string option with get // Namespace of changed attribute
    abstract oldValue: string option with get         // Old value before change
```

### NodeList

A collection of nodes.

```fsharp
[<AllowNullLiteral>]
type NodeList =
    abstract length: int with get
    abstract item: index: int -> Node
```

### MutationObserver

Browser's MutationObserver API.

```fsharp
[<AllowNullLiteral>]
type MutationObserver =
    abstract disconnect: unit -> unit
    abstract observe: target: Node * options: obj -> unit
    abstract takeRecords: unit -> MutationRecord array
```

### MutationObserverOptions

Options for MutationObserver.

```fsharp
type MutationObserverOptions = {
    attributes: bool option                     // Watch for attribute changes
    attributeOldValue: bool option              // Record old attribute values
    attributeFilter: string array option        // List of attribute names to observe
    childList: bool option                     // Watch for child node additions/removals
    characterData: bool option                  // Watch for text content changes
    characterDataOldValue: bool option         // Record old character data values
    subtree: bool option                        // Watch entire subtree
}
```

Helper module:

```fsharp
module MutationObserverOptions =
    let empty: MutationObserverOptions
    let attributes: MutationObserverOptions
    let attributesSubtree: MutationObserverOptions
    let childList: MutationObserverOptions
    let childListSubtree: MutationObserverOptions
    let characterData: MutationObserverOptions
    let all: MutationObserverOptions
    let toJsObj (opts: MutationObserverOptions) : obj
```

### MutationObserverResult

Result from createMutationObserver.

```fsharp
type MutationObserverResult = {
    add: Node -> MutationObserverOptions option -> unit
    start: unit -> unit
    stop: unit -> unit
    instance: MutationObserver
    isSupported: bool
}
```

## API

### createMutationObserver

Create a MutationObserver for a single node.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver

let mutable ref: HTMLElement option = None

let observer = createMutationObserver
    (fun () -> ref.Value :> Node)
    MutationObserverOptions.all
    (fun records ->
        printfn "Mutations detected: %d" records.Length
        records |> Array.iter (fun r ->
            printfn "Type: %s, Target: %A" r.``type`` r.target
        )
    )

// Add node to observe
ref.Value |> Option.iter (fun el ->
    observer.add el None
    observer.start()
)
```

**Type signature:**
```fsharp
let createMutationObserver
    (node: unit -> Node)
    (options: MutationObserverOptions)
    (callback: MutationRecord array -> MutationObserver -> unit)
    : MutationObserverResult
```

### createMutationObserverMany

Create a MutationObserver for multiple nodes.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver

let el1, setEl1 = Solid.createSignal (None: HTMLElement option)
let el2, setEl2 = Solid.createSignal (None: HTMLElement option)
let el3, setEl3 = Solid.createSignal (None: HTMLElement option)

let observer = createMutationObserverMany
    (fun () ->
        [| el1.Value :> Node; el2.Value :> Node; el3.Value :> Node |]
        |> Array.choose id
    )
    MutationObserverOptions.childListSubtree
    (fun records ->
        printfn "Mutations: %d" records.Length
    )

observer.start()
```

**Type signature:**
```fsharp
let createMutationObserverMany
    (nodes: unit -> Node array)
    (options: MutationObserverOptions)
    (callback: MutationRecord array -> MutationObserver -> unit)
    : MutationObserverResult
```

### createMutationObserverEmpty

Create a MutationObserver without initial nodes. Use `add` to start observing.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver

let observer = createMutationObserverEmpty (fun records ->
    printfn "Mutations detected"
)

// Add node to observe later
let el = document.getElementById("my-element")
observer.add el (Some MutationObserverOptions.childList)
observer.start()
```

**Type signature:**
```fsharp
let createMutationObserverEmpty
    (callback: MutationRecord array -> MutationObserver -> unit)
    : MutationObserverResult
```

### mutationObserver Directive

Standalone mutationObserver directive for use with `use:` syntax.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver

Html.div (use:mixtureObserver={| options = MutationObserverOptions.childList; callback = fun records _ -> printfn "Mutated!" |}) {
    "Content..."
}
```

**Type signature:**
```fsharp
let mutationObserver: Element -> (unit -> obj * (MutationRecord array -> MutationObserver -> unit)) -> unit
```

## Helper Functions

### observeAttributes

Create an observer for attribute changes only.

```fsharp
let observer = observeAttributes node (fun records _ ->
    printfn "Attributes changed"
)
```

**Type signature:**
```fsharp
let observeAttributes
    (node: unit -> Node)
    (callback: MutationRecord array -> unit)
    : MutationObserverResult
```

### observeChildList

Create an observer for child list changes only.

```fsharp
let observer = observeChildList node (fun records _ ->
    printfn "Children changed"
)
```

**Type signature:**
```fsharp
let observeChildList
    (node: unit -> Node)
    (callback: MutationRecord array -> unit)
    : MutationObserverResult
```

### observeSubtree

Create an observer for all changes in subtree.

```fsharp
let observer = observeSubtree node (fun records _ ->
    printfn "Subtree changed"
)
```

**Type signature:**
```fsharp
let observeSubtree
    (node: unit -> Node)
    (callback: MutationRecord array -> unit)
    : MutationObserverResult
```

### NodeList Helpers

```fsharp
// Convert NodeList to array
let nodes = nodeListToArray record.addedNodes

// Get added nodes from records
let added = getAddedNodes records

// Get removed nodes from records
let removed = getRemovedNodes records
```

**Type signatures:**
```fsharp
let nodeListToArray (nodeList: NodeList) : Node array
let getAddedNodes (records: MutationRecord array) : Node array
let getRemovedNodes (records: MutationRecord array) : Node array
let getAttributeMutations (records: MutationRecord array) : MutationRecord array
let getChildListMutations (records: MutationRecord array) : MutationRecord array
let getCharacterDataMutations (records: MutationRecord array) : MutationRecord array
```

## Real-World Examples

### Watch for DOM Changes

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver

let DomChangeWatcher () =
    let mutable contentRef: HTMLElement option = None

    let observer = createMutationObserver
        (fun () -> contentRef.Value :> Node)
        MutationObserverOptions.childListSubtree
        (fun records ->
            printfn "DOM changed: %d mutations" records.Length
            let added = getAddedNodes records
            let removed = getRemovedNodes records
            if not added.IsEmpty then
                printfn "Added %d nodes" added.Length
            if not removed.IsEmpty then
                printfn "Removed %d nodes" removed.Length
        )

    Html.div () {
        Html.h2 () { "DOM Change Watcher" }

        Html.div (ref = fun el -> contentRef <- Some el) {
            Html.button (onClick = fun _ ->
                let newDiv = document.createElement("div")
                newDiv.innerText <- "New item"
                contentRef.Value |> Option.iter (fun parent ->
                    parent.appendChild(newDiv) |> ignore
                )
            ) {
                "Add Item"
            }

            Html.button (onClick = fun _ ->
                contentRef.Value |> Option.iter (fun parent ->
                    if parent.lastChild <> null then
                        parent.removeChild(parent.lastChild) |> ignore
                )
            ) {
                "Remove Item"
            }

            Solid.onMount (fun () ->
                observer.start()
            )

            Solid.onCleanup (fun () ->
                observer.stop()
            )
        }
    }
```

### Watch Attribute Changes

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver

let AttributeWatcher () =
    let mutable elementRef: HTMLElement option = None

    let observer = observeAttributes
        (fun () -> elementRef.Value :> Node)
        (fun records ->
            records |> Array.iter (fun r ->
                match r.attributeName with
                | Some attr ->
                    printfn "Attribute %s changed: %A" attr r.oldValue
                | None -> ()
            )
        )

    Html.div () {
        Html.h2 () { "Attribute Watcher" }

        Html.div (ref = fun el -> elementRef <- Some el) {
            Html.button (
                onClick = fun _ ->
                    elementRef.Value |> Option.iter (fun el ->
                        let current = el.getAttribute("data-value")
                        el.setAttribute("data-value",
                            match current with
                            | null | "" -> "1"
                            | v -> string (int v + 1)
                        )
                    )
            ) {
                "Toggle Value"
            }

            Html.span (class' = "current-value") {
                match elementRef.Value |> Option.bind (fun e -> e.getAttribute("data-value")) with
                | Some v -> v
                | None -> "No value"
            }

            Solid.onMount (fun () ->
                observer.start()
            )

            Solid.onCleanup (fun () ->
                observer.stop()
            )
        }
    }
```

### Infinite Scroll Loader

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver

let items, setItems = Solid.createSignal [|"Item 1"; "Item 2"; "Item 3"|]
let loading, setLoading = Solid.createSignal false

let InfiniteScroll () =
    let mutable listRef: HTMLElement option = None

    let observer = observeChildList
        (fun () -> listRef.Value :> Node)
        (fun records ->
            let added = getAddedNodes records
            if not added.IsEmpty then
                printfn "Items added, loading more..."
                promise {
                    do! Fable.Core.JS.Async.Sleep 1000
                    let currentCount = items().Length
                    let newItems = [| for i in 1 .. 10 -> sprintf "Item %d" (currentCount + i) |]
                    setItems (Array.append items() newItems)
                }
                |> Promise.start
        )

    Html.div (class' = "infinite-scroll") {
        Html.h2 () { "Infinite Scroll" }

        Html.div (
            ref = fun el -> listRef <- Some el,
            class' = "item-list"
        ) {
            Solid.For (each = items(), children = fun item _ ->
                Html.div (class' = "item") { item }
            )
        }

        if loading() then
            Html.div (class' = "loading") { "Loading more items..." }

        Solid.onMount (fun () ->
            observer.start()
        )

        Solid.onCleanup (fun () ->
            observer.stop()
        )
    }
```

### Auto-Resize Observer

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver

let AutoResizeObserver () =
    let mutable resizeRef: HTMLElement option = None
    let size, setSize = Solid.createSignal {| Width = 0.0; Height = 0.0 |}

    let observer = observeSubtree
        (fun () -> resizeRef.Value :> Node)
        (fun records ->
            resizeRef.Value |> Option.iter (fun el ->
                let rect = el.getBoundingClientRect()
                setSize {| Width = rect.width; Height = rect.height |}
            )
        )

    Html.div (class' = "auto-resize") {
        Html.h2 () { "Auto Resize Observer" }

        Html.div (
            ref = fun el -> resizeRef <- Some el,
            style = fun () -> sprintf "width: %dpx; height: %dpx" (int size().Width) (int size().Height)
        ) {
            Html.p () {
                sprintf "Size: %.0f x %.0f" size().Width size().Height
            }

            Html.button (onClick = fun _ ->
                resizeRef.Value |> Option.iter (fun el ->
                    el.style.width <- sprintf "%dpx" (int (size().Width * 1.5))
                )
            ) {
                "Resize Width"
            }
        }

        Solid.onMount (fun () ->
            observer.start()
        )

        Solid.onCleanup (fun () ->
            observer.stop()
        )
    }
```

### Text Content Watcher

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver

let TextWatcher () =
    let mutable textRef: HTMLElement option = None
    let textContent, setTextContent = Solid.createSignal ""

    let observer = createMutationObserver
        (fun () -> textRef.Value :> Node)
        {|
            MutationObserverOptions.empty()
            with characterData = Some true
            with childList = Some true
            with subtree = Some true
        |}
        (fun records ->
            records |> Array.iter (fun r ->
                if r.``type`` = "characterData" || r.``type`` = "childList" then
                    match textRef.Value with
                    | Some el -> setTextContent (el.innerText)
                    | None -> ()
            )
        )

    Html.div () {
        Html.h2 () { "Text Content Watcher" }

        Html.div (
            ref = fun el -> textRef <- Some el,
            class' = "text-editor"
        ) {
            Html.input (
                type' = "text",
                placeholder = "Type here..."
            ) {}

            Html.div (class' = "output") {
                sprintf "Text: %s" textContent()
            }

            Solid.onMount (fun () ->
                observer.start()
            )

            Solid.onCleanup (fun () ->
                observer.stop()
            )
        }
    }
```

### Content Appearance Detection

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver

let ContentAppearance () =
    let mutable containerRef: HTMLElement option = None
    let hasContent, setHasContent = Solid.createSignal false

    let observer = observeChildList
        (fun () -> containerRef.Value :> Node)
        (fun records ->
            let added = getAddedNodes records
            let removed = getRemovedNodes records
            let currentCount = containerRef.Value |> Option.map (fun el -> el.childElementCount) |> Option.defaultValue 0

            setHasContent (currentCount > 0)

            if not added.IsEmpty then
                printfn "Content appeared!"

            if not removed.IsEmpty then
                printfn "Content disappeared!"
        )

    Html.div (class' = "content-appearance") {
        Html.h2 () { "Content Appearance" }

        Html.div (ref = fun el -> containerRef <- Some el) {
            Html.button (onClick = fun _ ->
                containerRef.Value |> Option.iter (fun el ->
                    let div = document.createElement("div")
                    div.innerText <- "Content!"
                    el.appendChild(div) |> ignore
                )
            ) {
                "Add Content"
            }

            Html.button (onClick = fun _ ->
                containerRef.Value |> Option.iter (fun el ->
                    while el.firstChild <> null do
                        el.removeChild(el.firstChild) |> ignore
                )
            ) {
                "Clear Content"
            }

            Html.div (class' = sprintf "status %s" (if hasContent() then "visible" else "empty")) {
                if hasContent() then
                    "Content is visible!"
                else
                    "No content"
            }

            Solid.onMount (fun () ->
                observer.start()
            )

            Solid.onCleanup (fun () ->
                observer.stop()
            )
        }
    }
```

### Directive Usage Example

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver

let DirectiveExample () =
    let mutationCount, setMutationCount = Solid.createSignal 0

    Html.div (class' = "directive-example") {
        Html.h2 () { sprintf "Mutations: %d" mutationCount() }

        Html.div (use:mixtureObserver={|
            options = MutationObserverOptions.all
            callback = fun records _ ->
                setMutationCount (mutationCount() + 1)
        |}) {
            Html.p () { "This div is being watched for mutations." }

            Html.button (onClick = fun _ ->
                let newSpan = document.createElement("span")
                newSpan.innerText <- "Mutated!"
            ) {
                "Add Element"
            }
        }
    }
```

### Multiple Elements Observer

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.MutationObserver

let MultiElementObserver () =
    let mutable el1Ref: HTMLElement option = None
    let mutable el2Ref: HTMLElement option = None
    let mutable el3Ref: HTMLElement option = None

    let observer = createMutationObserverMany
        (fun () ->
            [|
                el1Ref.Value :> Node
                el2Ref.Value :> Node
                el3Ref.Value :> Node
            |] |> Array.choose id
        )
        MutationObserverOptions.childList
        (fun records ->
            printfn "One of %d elements changed" records.Length
        )

    Html.div (class' = "multi-element") {
        Html.h2 () { "Multi-Element Observer" }

        Html.div (ref = fun el -> el1Ref <- Some el) { "Element 1" }
        Html.div (ref = fun el -> el2Ref <- Some el) { "Element 2" }
        Html.div (ref = fun el -> el3Ref <- Some el) { "Element 3" }

        Html.button (onClick = fun _ ->
            [ el1Ref.Value; el2Ref.Value; el3Ref.Value ]
            |> Array.choose id
            |> Array.iter (fun el ->
                let newChild = document.createElement("div")
                newChild.innerText <- "New item"
                el.appendChild(newChild) |> ignore
            )
        ) {
            "Add to All"
        }

        Solid.onMount (fun () ->
            observer.start()
        )

        Solid.onCleanup (fun () ->
            observer.stop()
        )
    }
```

## API Reference

### Main Functions

| Function | Type Signature |
|----------|---------------|
| `createMutationObserver` | `(unit -> Node) -> MutationObserverOptions -> (MutationRecord array -> MutationObserver -> unit) -> MutationObserverResult` |
| `createMutationObserverMany` | `(unit -> Node array) -> MutationObserverOptions -> (MutationRecord array -> MutationObserver -> unit) -> MutationObserverResult` |
| `createMutationObserverEmpty` | `(MutationRecord array -> MutationObserver -> unit) -> MutationObserverResult` |
| `mutationObserver` | `Element -> (unit -> obj * (MutationRecord array -> MutationObserver -> unit)) -> unit` |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `observeAttributes` | `(unit -> Node) -> (MutationRecord array -> unit) -> MutationObserverResult` |
| `observeChildList` | `(unit -> Node) -> (MutationRecord array -> unit) -> MutationObserverResult` |
| `observeSubtree` | `(unit -> Node) -> (MutationRecord array -> unit) -> MutationObserverResult` |
| `nodeListToArray` | `NodeList -> Node array` |
| `getAddedNodes` | `MutationRecord array -> Node array` |
| `getRemovedNodes` | `MutationRecord array -> Node array` |
| `getAttributeMutations` | `MutationRecord array -> MutationRecord array` |
| `getChildListMutations` | `MutationRecord array -> MutationRecord array` |
| `getCharacterDataMutations` | `MutationRecord array -> MutationRecord array` |

### MutationObserverResult

| Field | Type |
|--------|--------|
| `add` | `Node -> MutationObserverOptions option -> unit` |
| `start` | `unit -> unit` |
| `stop` | `unit -> unit` |
| `instance` | `MutationObserver` |
| `isSupported` | `bool` |

### Options Presets

| Preset | Description |
|---------|-------------|
| `MutationObserverOptions.empty` | Default empty options |
| `MutationObserverOptions.attributes` | Watch for attribute changes |
| `MutationObserverOptions.attributesSubtree` | Watch for attribute changes in subtree |
| `MutationObserverOptions.childList` | Watch for child list changes |
| `MutationObserverOptions.childListSubtree` | Watch for child list changes in subtree |
| `MutationObserverOptions.characterData` | Watch for text content changes |
| `MutationObserverOptions.all` | Watch for all types of changes |

## Important Notes

### Browser Support

The `isSupported` property on MutationObserverResult indicates if MutationObserver is supported in the current browser environment.

### Performance Considerations

- Use specific options (e.g., `childList` instead of `all`) to limit what is watched
- Always call `stop()` when done observing to prevent memory leaks
- Consider using `onCleanup` to automatically stop observing

### Mutation Types

- `attributes` - Attribute changes
- `characterData` - Text content changes
- `childList` - Child node additions/removals

## Demo

https://codesandbox.io/s/solid-mutation-observer-p59tu?file=/index.tsx

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
