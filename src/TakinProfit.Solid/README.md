# TakinProfit.Solid

Fable bindings for [SolidJS](https://www.solidjs.com/) - a declarative, efficient, and flexible JavaScript library for building user interfaces.

## Installation

```bash
# Install the NuGet package
dotnet add package TakinProfit.Solid

# Use Femto to automatically install npm dependencies
dotnet tool install femto --global
femto --resolve
```

Or manually install the npm peer dependency:
```bash
npm install solid-js
# or
bun add solid-js
```

## Quick Start

```fsharp
open TakinProfit.Solid

// Create a reactive signal
let count, setCount = createSignal 0

// Create computed values
let doubled = createMemo (fun () -> count() * 2)

// Create side effects
createEffect (fun () ->
    printfn "Count is: %d" (count())
)

// Update signal
setCount 5
```

## Reactive Primitives

### Signals

```fsharp
// Basic signal
let name, setName = createSignal "World"

// Read value
let currentName = name()

// Update value
setName "F#"
```

### Memos (Computed Values)

```fsharp
let a, setA = createSignal 1
let b, setB = createSignal 2

// Automatically tracks dependencies
let sum = createMemo (fun () -> a() + b())

// Use like an accessor
printfn "Sum: %d" (sum())
```

### Effects

```fsharp
// Basic effect
createEffect (fun () ->
    Browser.Dom.console.log("Value changed:", count())
)

// Effect with cleanup
createEffect (fun () ->
    let id = Browser.Dom.window.setInterval(tick, 1000)
    onCleanup (fun () ->
        Browser.Dom.window.clearInterval(id)
    )
)
```

## HTML Elements

HTML elements use a function-based API with optional named parameters for props:

```fsharp
// Basic div with text
div () { "Hello World" }

// With props
div (class' = "container", id = "main") {
    "Content here"
}

// Button with click handler
button (onClick = fun _ -> setCount(count() + 1)) {
    $"Count: {count()}"
}

// Input with value binding
input (
    type' = "text",
    value = name(),
    onInput = fun e -> setName(e.target?value)
) {}

// Anchor link
a (href = "/about", target = "_blank") {
    "About Us"
}

// Dynamic classes with classList (two syntaxes available)
// Option 1: Function parameter
div (classList = {| active = isActive(); disabled = isDisabled() |}) {
    "Conditionally styled content"
}

// Option 2: Custom operation inside braces
div () {
    classList' {| active = isActive(); disabled = isDisabled() |}
    "Conditionally styled content"
}

// Both accept: anonymous records, records, Map, or any object
// If both are used, the custom operation overrides the function param
```

## Control Flow Components

Control flow components use the same non-qualified style with computation expression children `{ }`.

### Show

```fsharp
// Basic conditional
Show(``when`` = isVisible) {
    div () { "Content is visible!" }
}

// With fallback
Show(``when`` = isLoading, fallback = div () { "Loading..." }) {
    div () { "Loaded!" }
}
```

### For (Lists)

`For` iterates over an array with automatic keying by reference. Children receive `(item, indexAccessor)`.

**Three API patterns are supported:**

```fsharp
// Pattern 1: Named types (type inference works automatically)
type Item = { name: string }
let items: Accessor<Item[]> = ...

For(each = items) {
    fun item getIndex -> li () { $"{getIndex()}: {item.name}" }
}

// Pattern 2: Anonymous records with children= parameter
For(each = items, children = fun item getIndex ->
    li () { $"{getIndex()}: {item.name}" }
)

// Pattern 3: Anonymous records with explicit type annotation
For(each = items) {
    fun (item: {| name: string |}) getIndex ->
        li () { $"{getIndex()}: {item.name}" }
}

// With fallback for empty list
For(each = items, fallback = div () { "No items" }) {
    fun item _ -> li () { item.name }
}
```

> **Note:** For anonymous record types, use Pattern 2 or 3 due to F# type inference limitations.

### Index

`Index` iterates over an array with automatic keying by index. Children receive `(itemAccessor, index)` - note that `item` is an accessor (reactive) and `index` is a plain number.

```fsharp
// Pattern 1: Named types
Index(each = items) {
    fun getItem index -> li () { $"{index}: {getItem().name}" }
}

// Pattern 2: Anonymous records with children= parameter
Index(each = items, children = fun getItem index ->
    li () { $"{index}: {getItem().name}" }
)

// Pattern 3: Anonymous records with explicit type annotation
Index(each = items) {
    fun (getItem: unit -> {| name: string |}) index ->
        li () { $"{index}: {getItem().name}" }
}
```

### Switch/Match

```fsharp
Switch(fallback = span () { "Unknown" }) {
    Match(``when`` = isLoading) {
        div () { "Loading..." }
    }
    Match(``when`` = hasError) {
        div () { "Error!" }
    }
    Match(``when`` = hasData) {
        div () { "Data loaded" }
    }
}
```

### ErrorBoundary

```fsharp
ErrorBoundary(fallback = fun err reset ->
    div () { $"Error: {err.Message}" }
) {
    dangerousComponent
}
```

### Suspense

```fsharp
Suspense(fallback = div () { "Loading..." }) {
    asyncComponent
}
```

### Portal

```fsharp
// Render at document.body (default)
Portal() {
    div (class' = "modal") { modalContent }
}

// Render at specific element
Portal(mount = someElement) {
    div () { "Rendered at someElement" }
}
```

### Dynamic

```fsharp
// Render component based on accessor
let component', setComponent = createSignal<JSX.ElementType>(DivComponent)

Dynamic(``component`` = component') {
    // children
}
```

## Stores

```fsharp
// Create a store for complex state
let store, setStore = createStore {|
    user = {| name = "John"; age = 30 |}
    items = [| "a"; "b"; "c" |]
|}

// Read nested values (reactive)
let userName = store.Value.user.name

// Update nested values
setStore.UpdatePath [| "user"; "name"; "Jane" |]
```

## Resources

```fsharp
// Async data fetching
let userId, setUserId = createSignal 1

let user, { mutate = mutateUser; refetch = refetchUser } =
    createResource(
        userId,
        fun id -> fetchUser id
    )

// Access resource state
match user.state with
| ResourceState.Pending -> printfn "Loading..."
| ResourceState.Ready -> printfn "User: %A" user.current
| ResourceState.Errored -> printfn "Error: %A" user.error
| _ -> ()
```

## Context

```fsharp
// Create context
let ThemeContext = createContext "light"

// Provide value
ThemeContext.Provider("dark", children)

// Consume context
let theme = useContext ThemeContext
```

## Lifecycle

```fsharp
// Run once after mount
onMount (fun () ->
    printfn "Component mounted!"
)

// Run on cleanup/unmount
onCleanup (fun () ->
    printfn "Cleaning up..."
)
```

## Batching Updates

```fsharp
// Batch multiple updates for efficiency
batch (fun () ->
    setA 1
    setB 2
    setC 3
)
```

## Untracked Access

```fsharp
// Read without tracking
let value = untrack (fun () -> count())
```

## Additional Packages

- **[TakinProfit.Solid.Router](../TakinProfit.Solid.Router)** - Routing for SolidJS
- **[TakinProfit.Solid.Meta](../TakinProfit.Solid.Meta)** - Document head management
- **[TakinProfit.Solid.Primitives.*](../TakinProfit.Solid.Primitives.Timer)** - Various utility primitives
- **[TakinProfit.SolidDevtools](../TakinProfit.SolidDevtools)** - Development tools
- **[TakinProfit.Solid.VitePluginPwa](../TakinProfit.Solid.VitePluginPwa)** - PWA support

## License

MIT
