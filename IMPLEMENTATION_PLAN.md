# Ionic Fable Implementation Plan

**Date**: 2025-12-18
**Status**: APPROVED - Ready for Implementation
**API**: Function-based with optional parameters + ElementBuilder CE for children

This document provides definitive implementation guidance based on analysis of the ionic-solidjs reference implementation, @ionic/core types, and a working prototype in `example-raw/src/App.fs`.

---

## Executive Summary

The library uses a **function-based API** where:
- **Props** are passed as optional function parameters (preserves reactivity)
- **Children** are collected via a simple computation expression (ElementBuilder)
- **Rendering** uses `JSX.html` template strings with `prop:` and `on:` prefixes

```fsharp
// Target API
Ion.button (color = Primary, onClick = fun _ -> increment()) {
    Ion.icon (name = "add")
    "Click me"
}
```

**Why this pattern?**
- Props as function params preserve SolidJS reactive accessors
- Old CE pattern with CustomOperations evaluated props eagerly, breaking reactivity
- `JSX.html` templates provide optimal performance (cached per source position)

---

## API Design

### Old Pattern (BROKEN - Do Not Use)
```fsharp
// Props evaluated eagerly when CE runs - signals lost
Ion.button {
    color Primary           // evaluated immediately
    onClick handler         // evaluated immediately
    "Click me"
}
```

### New Pattern (CORRECT)
```fsharp
// Props as function params - accessors preserved until JSX.html evaluates
Ion.button (color = Primary, onClick = handler) {
    "Click me"
}
```

### Comparison Table
| Feature | Old Pattern | New Pattern |
|---------|-------------|-------------|
| Props | CE CustomOperations | Function optional params |
| Children | CE Yield | CE Yield (ElementBuilder) |
| Events | CE CustomOperations | Function optional params |
| Reactivity | Broken (Run evaluates early) | Works (accessors preserved) |
| Type safety | Loose (string attrs) | Strong (typed params) |
| Performance | h() - no caching | JSX.html - cached templates |

---

## Implementation Decisions

### Decision 1: defineCustomElement() Strategy
**Answer: Per-component registration, called when component function is invoked**

```fsharp
// Generated code
[<Import("defineCustomElement", "@ionic/core/components/ion-button")>]
let private defineIonButton: unit -> unit = jsNative

type Ion =
    static member button (?color: IonColor, ?onClick: MouseEvent -> unit) =
        defineIonButton()  // Register when first used
        ElementBuilder(fun children ->
            JSX.html $"""<ion-button prop:color={color} on:click={onClick}>{frag children}</ion-button>"""
        )
```

**Rationale**:
- Tree-shaking: only used components are registered
- Lazy registration: element defined only when component is actually used
- Matches ionic-solidjs pattern

### Decision 2: Property Binding Strategy
**Answer: Always use `prop:` prefix in JSX.html templates**

```fsharp
JSX.html $"""<ion-button prop:color={color} prop:disabled={disabled}>...</ion-button>"""
```

**Rationale**:
- SolidJS requires `prop:` for web component property binding
- Properties ensure correct type handling (booleans, arrays, objects)
- Attributes convert everything to strings, breaking complex types

### Decision 3: Event Handling Syntax
**Answer: Use `on:` prefix in JSX.html templates**

```fsharp
JSX.html $"""<ion-button on:click={onClick} on:ionFocus={onFocus}>...</ion-button>"""
```

**Rationale**:
- SolidJS uses `on:` for native event listeners on custom elements
- Custom Ionic events like `ionChange` use `on:ionChange`

### Decision 4: Method Generation Strategy
**Answer: Generate interface types for ref-based access**

```fsharp
[<AllowNullLiteral>]
type IonModalElement =
    inherit Browser.Types.HTMLElement
    abstract present: unit -> JS.Promise<unit>
    abstract dismiss: data: obj option -> role: string option -> JS.Promise<bool>
    abstract onDidDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>
    abstract onWillDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>

// Usage
let modalRef = ref Unchecked.defaultof<IonModalElement>

Ion.modal (ref' = (fun el -> modalRef.Value <- unbox el), isOpen = isOpen()) {
    "Modal content"
}

// Later
modalRef.Value.present() |> Promise.start
```

### Decision 5: IonicConfig Implementation
**Answer: Full IonicConfig type with StringEnum types**

```fsharp
[<AllowNullLiteral>]
type IonicConfig =
    abstract animated: bool option with get, set
    abstract rippleEffect: bool option with get, set
    abstract mode: IonMode option with get, set
    abstract spinner: SpinnerName option with get, set
    abstract loadingSpinner: SpinnerName option with get, set
    abstract tabButtonLayout: TabButtonLayout option with get, set
    abstract logLevel: LogLevel option with get, set
    abstract menuType: MenuType option with get, set
    abstract backButtonIcon: string option with get, set
    abstract backButtonText: string option with get, set
    abstract toastDuration: float option with get, set
    // ... animation builders as obj

[<Import("initialize", "@ionic/core/components")>]
let private initializeCore: IonicConfig -> unit = jsNative

let setupIonicSolid (config: IonicConfig option) =
    if not (isNull document) then
        document.documentElement.classList.add("ion-ce")
    match config with
    | Some cfg -> initializeCore cfg
    | None -> initializeCore (createEmpty<IonicConfig>)
```

### Decision 6: Duplicate Component Files
**Answer: Delete all manual component files**

Files to delete:
- `src/Components/Navigation.fs`
- `src/Components/Layout.fs`
- `src/Components/Cards.fs`
- `src/Components/App.fs`

### Decision 7: Ion Module Generation
**Answer: Generate Ion module with all components as static methods**

```fsharp
// Generated Ion.fs
type Ion =
    static member app (?mode: IonMode) = ...
    static member button (?color: IonColor, ?fill: ButtonFill, ?disabled: bool, ?onClick: MouseEvent -> unit) = ...
    static member content (?scrollEvents: bool, ?fullscreen: bool) = ...
    // ... all 97 components
```

### Decision 8: CSS Custom Properties
**Answer: Document in XML comments**

```fsharp
/// <summary>Creates an ion-action-sheet element</summary>
/// <remarks>
/// CSS Custom Properties:
/// --backdrop-opacity, --button-background, --button-color, etc.
/// </remarks>
static member actionSheet (...) = ...
```

---

## Core Implementation

### Builder.fs - ElementBuilder

Replace `IonBuilderBase` with `ElementBuilder`:

```fsharp
namespace TakinProfit.Fable.Solid.Ionic

open Fable.Core
open Fable.Core.JsInterop

/// Builder for collecting children only - props handled by component functions
type ElementBuilder(render: JSX.Element list -> JSX.Element) =
    member _.Zero() : JSX.Element list = []
    member _.Yield(x: JSX.Element) : JSX.Element list = [x]
    member _.Yield(x: string) : JSX.Element list = [unbox<JSX.Element> x]
    member _.Yield(accessor: unit -> int) : JSX.Element list = [unbox<JSX.Element> accessor]
    member _.Yield(accessor: unit -> string) : JSX.Element list = [unbox<JSX.Element> accessor]
    member _.YieldFrom(xs: JSX.Element list) : JSX.Element list = xs
    member _.Combine(a: JSX.Element list, b: unit -> JSX.Element list) : JSX.Element list = a @ b()
    member _.Delay(f: unit -> JSX.Element list) = f
    member _.Run(f: unit -> JSX.Element list) : JSX.Element = render (f())

/// Helper to wrap children as fragment for JSX interpolation
let frag (items: JSX.Element list) : JSX.Element =
    let arr = items |> List.toArray
    match arr with
    | [||] -> JSX.html $"""<></>"""
    | [| single |] -> single
    | many -> JSX.html $"""<>{many}</>"""
```

### GenerateComponentsFull.fsx - Generate Static Methods

The generator produces static methods on the Ion type:

```fsharp
// Generated output for ion-button
[<Import("defineCustomElement", "@ionic/core/components/ion-button")>]
let private defineIonButton: unit -> unit = jsNative

type Ion =
    /// Creates an ion-button element
    /// CSS Custom Properties: --background, --color, --border-radius, etc.
    static member button
        (
            ?buttonType: string,
            ?color: IonColor,
            ?disabled: bool,
            ?expand: ButtonExpand,
            ?fill: ButtonFill,
            ?href: string,
            ?mode: IonMode,
            ?shape: ButtonShape,
            ?size: IonSize,
            ?strong: bool,
            ?``type``: string,
            ?onClick: MouseEvent -> unit,
            ?onIonFocus: CustomEvent<FocusEvent> -> unit,
            ?onIonBlur: CustomEvent<FocusEvent> -> unit,
            ?ref': IonButtonElement -> unit
        ) =
        defineIonButton()
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""
                <ion-button
                    prop:buttonType={buttonType}
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:expand={expand}
                    prop:fill={fill}
                    prop:href={href}
                    prop:mode={mode}
                    prop:shape={shape}
                    prop:size={size}
                    prop:strong={strong}
                    prop:type={``type``}
                    on:click={onClick}
                    on:ionFocus={onIonFocus}
                    on:ionBlur={onIonBlur}
                    ref={ref'}
                >{c}</ion-button>
            """
        )
```

### Handling Optional Props in JSX.html

When an optional param is `None`, it should not appear in the output. Fable's `JSX.html` handles this - undefined values are omitted from the generated JSX.

---

## Appendix A: Comprehensive Type Definitions

All string literal unions use `[<StringEnum>]` for TypeScript-level type safety.

### Core Enums

```fsharp
[<StringEnum>]
type IonMode =
    | [<CompiledName("ios")>] Ios
    | [<CompiledName("md")>] Md

[<StringEnum>]
type IonColor =
    | Primary | Secondary | Tertiary
    | Success | Warning | Danger
    | Light | Medium | Dark

[<StringEnum>]
type SpinnerName =
    | Bubbles | Circles | Circular | Crescent | Dots | Lines
    | [<CompiledName("lines-small")>] LinesSmall
    | [<CompiledName("lines-sharp")>] LinesSharp
    | [<CompiledName("lines-sharp-small")>] LinesSharpSmall
```

### Configuration Types

```fsharp
[<StringEnum>]
type LogLevel =
    | [<CompiledName("OFF")>] Off
    | [<CompiledName("ERROR")>] Error
    | [<CompiledName("WARN")>] Warn

[<StringEnum>]
type TabButtonLayout =
    | [<CompiledName("icon-top")>] IconTop
    | [<CompiledName("icon-start")>] IconStart
    | [<CompiledName("icon-end")>] IconEnd
    | [<CompiledName("icon-bottom")>] IconBottom
    | [<CompiledName("icon-hide")>] IconHide
    | [<CompiledName("label-hide")>] LabelHide

[<StringEnum>]
type MenuType = | Overlay | Reveal | Push
```

### Input Types

```fsharp
[<StringEnum>]
type TextFieldType =
    | Date | Email | Number | Password | Search
    | Tel | Text | Url | Time | Week | Month
    | [<CompiledName("datetime-local")>] DatetimeLocal

[<StringEnum>]
type AutocompleteType =
    | On | Off | Name | Email | Username
    | [<CompiledName("new-password")>] NewPassword
    | [<CompiledName("current-password")>] CurrentPassword
    // ... full list in Types.fs
```

### Component Types

```fsharp
[<StringEnum>]
type ButtonExpand = | Block | Full

[<StringEnum>]
type ButtonShape = | Round

[<StringEnum>]
type ButtonFill = | Clear | Outline | Solid | Default

[<StringEnum>]
type IonSize = | Small | Default | Large

[<StringEnum>]
type ToastPosition = | Top | Bottom | Middle

[<StringEnum>]
type ToastLayout = | Baseline | Stacked

[<StringEnum>]
type PopoverSize = | Cover | Auto

[<StringEnum>]
type TriggerAction =
    | Click | Hover
    | [<CompiledName("context-menu")>] ContextMenu

[<StringEnum>]
type PositionSide = | Top | Right | Bottom | Left | Start | End

[<StringEnum>]
type PositionAlign = | Start | Center | End

[<StringEnum>]
type ModalHandleBehavior = | None | Cycle

[<StringEnum>]
type NavDirection = | Back | Forward | Root

[<StringEnum>]
type ItemLines = | Full | Inset | None

[<StringEnum>]
type DatetimePresentation =
    | Date | Time | Month | Year
    | [<CompiledName("date-time")>] DateTime
    | [<CompiledName("time-date")>] TimeDate
    | [<CompiledName("month-year")>] MonthYear
```

---

## Appendix B: Handling Union Types

Many Ionic properties accept multiple types. Use Fable's erased unions:

```fsharp
// For cssClass which accepts string | string[]
?cssClass: U2<string, string array>

// Usage with !^ operator
Ion.modal (cssClass = !^"my-class") { ... }
Ion.modal (cssClass = !^[| "class1"; "class2" |]) { ... }
```

| Ionic Type | F# Type |
|------------|---------|
| `string \| string[]` | `U2<string, string array>` |
| `string \| HTMLElement` | `U2<string, Browser.Types.HTMLElement>` |
| `boolean \| ((data, role) => Promise<boolean>)` | `U2<bool, CanDismissCallback>` |

---

## Implementation Phases

### Phase 1: Core Infrastructure

1. **Update Builder.fs**
   - Replace `IonBuilderBase` and `BuilderState` with `ElementBuilder`
   - Add `frag` helper function
   - Remove all CustomOperation-based builder code

2. **Update GenerateComponentsFull.fsx**
   - Generate static methods with optional parameters
   - Generate `JSX.html` template strings with `prop:` and `on:` prefixes
   - Call `defineCustomElement` in each component function
   - Generate single `Ion` type with all components

3. **Update Types.fs**
   - Ensure all StringEnum types are complete
   - Add element interface types for overlay components
   - Add IonicConfig type

4. **Update Core.fs**
   - Add `setupIonicSolid` function
   - Update `startApp` to accept config

### Phase 2: Cleanup

1. **Delete manual component files**
   - `src/Components/Navigation.fs`
   - `src/Components/Layout.fs`
   - `src/Components/Cards.fs`
   - `src/Components/App.fs`

2. **Delete old Ion.fs** (will be regenerated)

3. **Delete `src/Components/Generated/` directory** (replaced by Ion module)

### Phase 3: Testing

1. **Update GenerateTests.fsx** for new API syntax
2. **Regenerate all tests**
3. **Run tests**: `bun test`
4. **Manual verification** with example-raw app

---

## File Change Summary

| File | Action | Description |
|------|--------|-------------|
| `src/Builder.fs` | Rewrite | Replace with ElementBuilder |
| `scripts/GenerateComponentsFull.fsx` | Major update | Generate function-based Ion module |
| `src/Types.fs` | Expand | Add missing StringEnum types, element interfaces |
| `src/Core.fs` | Update | Add setupIonicSolid, update startApp |
| `src/Ion.fs` | Delete & Regenerate | Will be auto-generated |
| `src/Components/Generated/*.g.fs` | Delete | Replaced by Ion module |
| `src/Components/Navigation.fs` | Delete | Manual duplicate |
| `src/Components/Layout.fs` | Delete | Manual duplicate |
| `src/Components/Cards.fs` | Delete | Manual duplicate |
| `src/Components/App.fs` | Delete | Manual duplicate |
| `scripts/GenerateTests.fsx` | Update | New test syntax |
| `tests/unit/builders/generated/*.test.fs` | Regenerate | New API |

---

## Verification Plan

### Automated Tests
```bash
cd /Users/takinprofit/Dev/ionic_fable
dotnet fsi scripts/GenerateComponentsFull.fsx
dotnet fsi scripts/GenerateTests.fsx
dotnet build src/TakinProfit.Fable.Solid.Ionic.fsproj
dotnet build tests/Tests.fsproj
bun test
```

### Manual Verification
1. Update `example-raw` to use library instead of inline definitions
2. Run: `cd example-raw && bun run fable && bunx vite`
3. Test reactive counter:
   - Click Increment → count increases
   - Click Decrement → count decreases
   - Click Reset → count resets to 0
   - Badge updates reactively

---

## Questions Resolved

1. **API pattern**: Function params + ElementBuilder CE for children
2. **Reactivity**: Props as function params preserve signal accessors
3. **defineCustomElement()**: Called inside component function (lazy registration)
4. **Property binding**: `prop:` prefix in JSX.html templates
5. **Event syntax**: `on:` prefix in JSX.html templates
6. **Performance**: JSX.html templates are cached (near-JSX speed)
7. **Method access**: Interface types for ref-based access
8. **IonicConfig**: Full type with StringEnum enums
9. **Type safety**: StringEnum with CompiledName for all unions
10. **Union types**: U2/U3 erased unions with !^ operator

---

## Risks and Mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| F# optional param limit (~6 practical) | Medium | Group less common props, use method overloads |
| JSX.html template complexity | Low | Generate templates carefully, test thoroughly |
| Breaking change to API | High | Clear documentation, migration guide |
| Type mapping edge cases | Low | Iterative refinement as issues found |

---

**This document supersedes all previous implementation plans.**

All decisions are final based on the working prototype in `example-raw/src/App.fs`.
