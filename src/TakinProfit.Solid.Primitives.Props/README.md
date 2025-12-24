<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Props" alt="Solid Primitives Props">
</p>

# @solid-primitives/props

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/props?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/props)
[![size](https://img.shields.io/npm/v/@solid-primitives/props?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/props)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-3.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Library of primitives focused around component props.

- [`combineProps`](#combineprops) — Reactively merges multiple props objects while smartly combining Solid's JSX/DOM attributes
- [`filterProps`](#filterprops) — Create new props object with only property names matching predicate
- [`stringStyleToObject`](#stringstyletoobject) — Convert inline string styles to object form
- [`combineStyle`](#combinestyle) — Combines two style strings or objects

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Props
femto --resolve
```

## Types

### CSSProperties

CSS properties object (JSX.CSSProperties equivalent). Use inline record syntax:

```fsharp
type CSSProperties = obj
```

Example:

```fsharp
let styles = {| margin = "24px"; padding = "16px" |}
```

### StyleValue

Style can be either a string or CSS properties object.

```fsharp
type StyleValue = U2<string, CSSProperties>
```

### CombinePropsOptions

Options for `combineProps`.

```fsharp
type CombinePropsOptions = {
    reverseEventHandlers: bool option
}
```

Helper module:

```fsharp
module CombinePropsOptions =
    let empty: CombinePropsOptions
    let reverseHandlers: CombinePropsOptions
```

## API

### stringStyleToObject

Converts inline string styles to object form.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

let styles = stringStyleToObject "margin: 24px; border: 1px solid #121212"
// styles = {| margin = "24px"; border = "1px solid #121212" |}
```

**Type signature:**
```fsharp
let stringStyleToObject (style: string) : CSSProperties
```

### combineStyle

Combines two styles together (string, object, or mixed).

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

// Combine two style strings
let styles1 = combineStyleString "margin: 24px" "padding: 16px"

// Combine two style objects (later values override earlier)
let styles2 = combineStyleObject {| margin = "24px" |} {| margin = "2rem"; padding = "16px" |}

// Combine mixed styles
let styles3 = combineStyle (StyleValue.fromString "margin: 24px") (StyleValue.fromObject {| padding = "16px" |})
```

**Type signatures:**
```fsharp
let combineStyleString (a: string) (b: string) : string
let combineStyleObject (a: CSSProperties) (b: CSSProperties) : CSSProperties
let combineStyleMixed (a: StyleValue) (b: StyleValue) : CSSProperties
let combineStyle (a: StyleValue) (b: StyleValue) : CSSProperties
```

### combineProps

Reactively merges multiple props objects while smartly combining Solid's JSX/DOM attributes.

- Event handlers (onClick, onclick, onMouseMove, etc.) and refs are chained
- `class`, `className`, `classList`, and `style` are combined
- Other props: last object overrides previous ones

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

type ButtonProps = {
    onClick: unit -> unit
    style: obj
}

let MyButton (props: ButtonProps) =
    let baseProps = {| onClick = fun () -> printfn "Base clicked" |}

    let combined = combineProps2 props baseProps

    Html.button (props = combined) {
        "Click me"
    }
```

Combine multiple props:

```fsharp
let combined = combineProps3 props1 props2 props3
let combined = combineProps4 props1 props2 props3 props4
let combined = combinePropsArray [| props1; props2; props3 |]
```

With options (reverse event handler order):

```fsharp
let combined = combinePropsWithOptions [| parentProps; childProps |] CombinePropsOptions.reverseHandlers
```

**Type signatures:**
```fsharp
let combineProps2<'A, 'B> (a: 'A) (b: 'B) : obj
let combineProps3<'A, 'B, 'C> (a: 'A) (b: 'B) (c: 'C) : obj
let combineProps4<'A, 'B, 'C, 'D> (a: 'A) (b: 'B) (c: 'C) (d: 'D) : obj
let combinePropsArray (sources: obj array) : obj
let combinePropsWithOptions (sources: obj array) (options: CombinePropsOptions) : obj
let combinePropsReversed (sources: obj array) : obj
```

### filterProps

Creates new props object with only property names matching predicate.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

type MyProps = {
    id: string
    dataValue: string
    ariaLabel: string
    onClick: unit -> unit
}

let MyComponent (props: MyProps) =
    let dataProps = filterProps props (fun key -> key.StartsWith("data-"))
    let ariaProps = filterProps props (fun key -> key.StartsWith("aria-"))

    Html.div (props = dataProps) {
        Html.button (props = ariaProps) { "Button" }
    }
```

**Type signature:**
```fsharp
let filterProps<'T> (props: 'T) (predicate: string -> bool) : 'T
```

### createPropsPredicate

Creates a cached predicate function for filtering props dynamically.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

let MyComponent (props: 'T) =
    // Cached predicate - only evaluated once per prop access
    let dataPredicate = createPropsPredicate props (fun key -> key.StartsWith("data-"))
    let dataProps = filterProps props dataPredicate

    Html.div (props = dataProps) { ... }
```

**Type signature:**
```fsharp
let createPropsPredicate<'T> (props: 'T) (predicate: string -> bool) : (string -> bool)
```

## Helper Functions

### filterDataProps

Filter props to only include data-* attributes.

```fsharp
let dataProps = filterDataProps props
```

### filterAriaProps

Filter props to only include aria-* attributes.

```fsharp
let ariaProps = filterAriaProps props
```

### filterEventProps

Filter props to only include event handlers (on* properties).

```fsharp
let eventProps = filterEventProps props
```

### filterPropsExcluding

Filter props to exclude certain keys.

```fsharp
let filtered = filterPropsExcluding props [| "id"; "className" |]
```

### filterPropsIncluding

Filter props to include only certain keys.

```fsharp
let filtered = filterPropsIncluding props [| "id"; "style" |]
```

**Type signatures:**
```fsharp
let filterDataProps<'T> (props: 'T) : 'T
let filterAriaProps<'T> (props: 'T) : 'T
let filterEventProps<'T> (props: 'T) : 'T
let filterPropsExcluding<'T> (props: 'T) (excludeKeys: string array) : 'T
let filterPropsIncluding<'T> (props: 'T) (includeKeys: string array) : 'T
```

## Real-World Examples

### Headless Button with Props Merging

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

type ButtonProps = {
    variant: string
    size: string
    disabled: bool
    onClick: unit -> unit
    style: obj
}

let createBaseButtonProps (variant: string) : obj =
    {| style = {| backgroundColor = "blue"; color = "white"; padding = "8px 16px" |}
       class' = "base-button"
    |}

let HeadlessButton (props: ButtonProps) =
    let baseProps = createBaseButtonProps props.variant
    let combined = combineProps2 props baseProps

    Html.button (props = combined) {
        "Click Me"
    }
```

### Filter Data Attributes

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

type DataProps = {
    id: string
    dataTestId: string
    dataValue: string
    className: string
    onClick: unit -> unit
}

let FilteredComponent (props: DataProps) =
    let dataProps = filterDataProps props
    let domProps = filterPropsExcluding props [| "dataTestId" |]

    Html.div (props = dataProps) {
        Html.button (props = domProps) { "Button" }
    }
```

### Combine Styles

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

let StyledComponent () =
    let baseStyle = {| margin = "24px"; padding = "16px" |}
    let overrideStyle = {| margin = "48px"; border = "1px solid black" |}

    let combinedStyle = combineStyleObject baseStyle overrideStyle
    // Result: {| margin = "48px"; padding = "16px"; border = "1px solid black" |}

    Html.div (style = combinedStyle) {
        "Content"
    }
```

### Props Composition with Multiple Sources

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

type BaseProps = {
    className: string
    onClick: unit -> unit
}

type OverrideProps = {
    className: string
    style: obj
}

let ComposedButton (baseProps: BaseProps) (overrideProps: OverrideProps) =
    let extraProps = {| disabled = true |}

    let combined = combineProps3 baseProps overrideProps extraProps

    Html.button (props = combined) {
        "Click Me"
    }
```

### ARIA Attributes Handling

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

type AccessibleProps = {
    id: string
    ariaLabel: string
    ariaExpanded: bool
    className: string
    onClick: unit -> unit
}

let AccessibleButton (props: AccessibleProps) =
    let ariaProps = filterAriaProps props
    let domProps = filterPropsIncluding props [| "id"; "className"; "onClick" |]

    Html.button (props = combineProps2 domProps ariaProps) {
        "Accessible Button"
    }
```

### Event Handler Chaining

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

let EventChainExample () =
    let clickCount, setClickCount = Solid.createSignal 0

    let parentClick () =
        printfn "Parent clicked"
        setClickCount (clickCount() + 1)

    let childClick () =
        printfn "Child clicked"

    let combined = combineProps2
        {| onClick = parentClick |}
        {| onClick = childClick |}

    Html.button (props = combined) {
        sprintf "Clicks: %d" clickCount()
    }
```

### Reverse Event Handler Order

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

let ReverseOrderExample () =
    let logs, setLogs = Solid.createSignal [||]

    let addLog (msg: string) =
        setLogs (Array.append logs() [| msg |])

    let combined = combinePropsWithOptions
        [|
            {| onClick = fun _ -> addLog "First" |}
            {| onClick = fun _ -> addLog "Second" |}
            {| onClick = fun _ -> addLog "Third" |}
        |]
        CombinePropsOptions.reverseHandlers

    Html.button (props = combined) {
        "Click to see reverse order"
    }

    Html.ul () {
        Solid.For (each = logs(), children = fun log _ ->
            Html.li () { log }
        )
    }
```

### String Style to Object

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

let StyleParser () =
    let inlineStyle = "margin: 24px; padding: 16px; border: 1px solid #121212"

    let styleObj = stringStyleToObject inlineStyle
    // styleObj = {| margin = "24px"; padding = "16px"; border = "1px solid #121212" |}

    Html.div (style = styleObj) {
        "Parsed Styles"
    }
```

### Filter Props with Predicate

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

type MixedProps = {
    dataId: string
    ariaLabel: string
    onClick: unit -> unit
    className: string
    style: obj
}

let PredicateFilterExample (props: MixedProps) =
    let dataOnly = filterProps props (fun key -> key.StartsWith("data-"))
    let ariaOnly = filterProps props (fun key -> key.StartsWith("aria-"))
    let handlersOnly = filterProps props (fun key -> key.StartsWith("on"))

    Html.div () {
        Html.div (class' = "data-attrs") {
            Html.h3 () { "Data Attributes:" }
            Html.p () { sprintf "%A" dataOnly }
        }

        Html.div (class' = "aria-attrs") {
            Html.h3 () { "ARIA Attributes:" }
            Html.p () { sprintf "%A" ariaOnly }
        }

        Html.div (class' = "handlers") {
            Html.h3 () { "Event Handlers:" }
            Html.p () { sprintf "%A" handlersOnly }
        }
    }
```

### Cached Props Predicate

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

type CachedProps = {
    dataId: string
    dataName: string
    dataValue: int
    className: string
}

let CachedFilterExample (props: CachedProps) =
    // Create cached predicate - only evaluated once per access
    let dataPredicate = createPropsPredicate props (fun key -> key.StartsWith("data-"))

    let dataProps = filterProps props dataPredicate

    Html.div (props = dataProps) {
        sprintf "Data: %A" dataProps
    }
```

### Complex Props Merging

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

let ComplexMergeExample () =
    let themeProps = {| class' = "dark-theme"; style = {| color = "white" |} |}
    let layoutProps = {| class' = "flex-layout"; style = {| display = "flex" |} |}
    let behaviorProps = {| onClick = fun _ -> printfn "Clicked" |}

    let combined = combinePropsArray [| themeProps; layoutProps; behaviorProps |]

    Html.div (props = combined) {
        "Complex Merged Props"
    }
```

### Exclude Specific Props

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

type ExcludableProps = {
    id: string
    testId: string
    className: string
    style: obj
    onClick: unit -> unit
}

let ExcludeExample (props: ExcludableProps) =
    // Exclude testId and id from production builds
    let productionProps = filterPropsExcluding props [| "testId" |]

    Html.button (props = productionProps) {
        "Button"
    }
```

### Include Only Specific Props

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

type IncludableProps = {
    id: string
    className: string
    style: obj
    onClick: unit -> unit
    onMouseEnter: unit -> unit
}

let IncludeExample (props: IncludableProps) =
    // Only include DOM-related props
    let domProps = filterPropsIncluding props [| "className"; "style"; "onClick" |}

    Html.button (props = domProps) {
        "Button"
    }
```

### Mixed Style Combining

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props

let MixedStyleExample () =
    let stringStyle = "margin: 24px; padding: 16px"
    let objectStyle = {| margin = "48px"; border = "1px solid black" |}

    let combined = combineStyle
        (StyleValue.fromString stringStyle)
        (StyleValue.fromObject objectStyle)

    Html.div (style = combined) {
        "Mixed Style"
    }
```

## API Reference

### Style Functions

| Function | Type Signature |
|----------|---------------|
| `stringStyleToObject` | `string -> CSSProperties` |
| `combineStyleString` | `string -> string -> string` |
| `combineStyleObject` | `CSSProperties -> CSSProperties -> CSSProperties` |
| `combineStyleMixed` | `StyleValue -> StyleValue -> CSSProperties` |
| `combineStyle` | `StyleValue -> StyleValue -> CSSProperties` |

### Props Functions

| Function | Type Signature |
|----------|---------------|
| `combineProps2` | `'A -> 'B -> obj` |
| `combineProps3` | `'A -> 'B -> 'C -> obj` |
| `combineProps4` | `'A -> 'B -> 'C -> 'D -> obj` |
| `combinePropsArray` | `obj array -> obj` |
| `combinePropsWithOptions` | `obj array -> CombinePropsOptions -> obj` |
| `combinePropsReversed` | `obj array -> obj` |
| `filterProps` | `'T -> (string -> bool) -> 'T` |
| `createPropsPredicate` | `'T -> (string -> bool) -> (string -> bool)` |

### Helper Functions

| Function | Type Signature |
|----------|---------------|
| `filterDataProps` | `'T -> 'T` |
| `filterAriaProps` | `'T -> 'T` |
| `filterEventProps` | `'T -> 'T` |
| `filterPropsExcluding` | `'T -> string array -> 'T` |
| `filterPropsIncluding` | `'T -> string array -> 'T` |

### StyleValue Helper

| Function | Type Signature |
|----------|---------------|
| `StyleValue.fromString` | `string -> StyleValue` |
| `StyleValue.fromObject` | `CSSProperties -> StyleValue` |

### CombinePropsOptions

| Property | Type |
|----------|--------|
| `reverseEventHandlers` | `bool option` |

### Helper Values

| Value | Type |
|--------|--------|
| `CombinePropsOptions.empty` | `CombinePropsOptions` |
| `CombinePropsOptions.reverseHandlers` | `CombinePropsOptions` |

## Important Notes

### Event Handler Chaining

- All `on*` properties are chained (executed left-to-right by default)
- Chained functions always return `void`
- To get return values from callbacks, split and handle those props separately

### Style Combining

- String styles are parsed and merged with object styles
- Later values override earlier values in objects
- Use `combineStyle` for mixing string and object styles

### Props Filtering

- `filterProps` predicate runs lazily on property read
- Signals accessed within predicate are tracked
- Use `createPropsPredicate` to cache predicate evaluation

### Order of Operations

- Props are combined left-to-right
- Last prop object values override previous ones
- Event handlers follow combinePropsOptions.reverseEventHandlers

## Demo

https://codesandbox.io/s/combineprops-demo-ytw247?file=/index.tsx

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
