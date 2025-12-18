# Generator Update Implementation Plan

## Goal
Update the Fable Ionic library generators to use the new function-based API pattern that was proven to work in `example-raw/src/App.fs`.

## Background

The working prototype uses this pattern (validated with reactive counter demo):

```fsharp
Ion.button (color = "primary", onClick = fun _ -> setCount (count () + 1)) {
    "Increment"
}
```

This differs from the existing `IonBuilderBase` CE pattern:
```fsharp
Ion.button {
    color "primary"
    onClick (fun _ -> ...)
    "Increment"
}
```

**Key differences**:
| Feature | Old Pattern | New Pattern |
|---------|-------------|-------------|
| Props | CE CustomOperations | Function optional params |
| Children | CE Yield | CE Yield (ElementBuilder) |
| Events | CE CustomOperations | Function optional params |
| Reactivity | Broken (Run evaluates early) | Works (accessors preserved) |
| Type safety | Loose (string attrs) | Strong (typed params) |

---

## Proposed Changes

### 1. Update `src/Builder.fs`

Replace `IonBuilderBase` with new `ElementBuilder` type:

#### [MODIFY] [Builder.fs](file:///Users/takinprofit/Dev/ionic_fable/src/Builder.fs)

- Remove `BuilderState` record and `IonBuilderBase` class
- Add new `ElementBuilder` type that only handles children
- Add `frag` helper for converting child list to JSX array

```fsharp
/// Builder for collecting children only - props are handled by component functions
type ElementBuilder(render: JSX.Element list -> JSX.Element) =
    member _.Zero() : JSX.Element list = []
    member _.Yield(x: JSX.Element) : JSX.Element list = [x]
    member _.Yield(x: string) : JSX.Element list = [unbox<JSX.Element> x]
    member _.Yield(accessor: unit -> int) : JSX.Element list = [unbox<JSX.Element> accessor]
    member _.Yield(accessor: unit -> string) : JSX.Element list = [unbox<JSX.Element> accessor]
    member _.YieldFrom(xs: JSX.Element list) : JSX.Element list = xs
    member _.Combine(a, b) : JSX.Element list = a @ b()
    member _.Delay(f) = f
    member _.Run(f) : JSX.Element = render (f())

/// Helper to wrap children as array for JS interop
let frag (items: JSX.Element list) : JSX.Element =
    let arr = items |> List.toArray
    match arr with
    | [||] -> JSX.html $"""<></>"""
    | [| single |] -> single
    | many -> JSX.html $"""<>{many}</>"""
```

---

### 2. Update `scripts/GenerateComponentsFull.fsx`

Major rewrite to generate function-based components:

#### [MODIFY] [GenerateComponentsFull.fsx](file:///Users/takinprofit/Dev/ionic_fable/scripts/GenerateComponentsFull.fsx)

**Key changes**:

1. **Generate static methods instead of builders**:
```fsharp
// Old: type IonButtonBuilder() = inherit IonBuilderBase("ion-button")
// New:
type Ion =
    static member button (?color: IonColor, ?disabled: bool, ?onClick: MouseEvent -> unit) =
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-button prop:color={color} on:click={onClick}>{c}</ion-button>"""
        )
```

2. **Move defineCustomElement to static method body**:
```fsharp
static member button (?...) =
    defineButton()  // Call registration when component is used
    ElementBuilder(...)
```

3. **Generate all props as optional function parameters**

4. **Generate events as `on:eventName` in JSX template**

5. **Generate Ion module aggregating all components**

---

### 3. Update `scripts/GenerateTests.fsx`

Update tests for new API syntax:

#### [MODIFY] [GenerateTests.fsx](file:///Users/takinprofit/Dev/ionic_fable/scripts/GenerateTests.fsx)

**Key changes**:

1. Update test syntax from CE operations to function params:
```fsharp
// Old:
Ion.button { color "primary"; "" }

// New:
Ion.button (color = "primary") { "" }
```

2. Update event handler tests
3. Maintain verification using `getAttribute` or property checks

---

### 4. Keep `src/Types.fs` unchanged

The existing `StringEnum` types (IonColor, IonMode, etc.) remain valid and will be used as parameter types.

---

### 5. Delete `src/Ion.fs`

The Ion module will be generated as part of component generation.

---

## Files Summary

| File | Action | Description |
|------|--------|-------------|
| `src/Builder.fs` | Rewrite | Replace IonBuilderBase with ElementBuilder |
| `scripts/GenerateComponentsFull.fsx` | Major update | Generate function-based Ion module |
| `scripts/GenerateTests.fsx` | Update | New test syntax for function API |
| `src/Components/Generated/*.g.fs` | Delete & Regenerate | Will be replaced by Ion module |
| `src/Ion.fs` | Delete | Will be auto-generated |
| `tests/unit/builders/generated/*.test.fs` | Regenerate | New test syntax |

---

## User Review Required

> [!IMPORTANT]
> **API Design Decision**: This changes the public API significantly. The new pattern:
> ```fsharp
> Ion.button (color = "primary", onClick = handler) { "Click me" }
> ```
> Is this the desired API surface for the library?

> [!WARNING]
> **Breaking Change**: Any existing code using the old CE pattern will break.

---

## Verification Plan

### Automated Tests
1. **Regenerate and compile**:
   ```bash
   cd /Users/takinprofit/Dev/ionic_fable
   dotnet fsi scripts/GenerateComponentsFull.fsx
   dotnet fsi scripts/GenerateTests.fsx
   dotnet build src/TakinProfit.Fable.Solid.Ionic.fsproj
   dotnet build tests/Tests.fsproj
   ```

2. **Run unit tests**:
   ```bash
   cd tests && bun test
   ```

### Manual Verification
1. **Update example-raw to use library**:
   - Add project reference back to Example.fsproj
   - Update App.fs to import from library instead of inline definitions
   - Run: `cd example-raw && bun run fable && bunx vite`
   - Open http://localhost:5173

2. **Test reactive counter**:
   - Click Increment button → count should increase
   - Click Decrement button → count should decrease
   - Click Reset → count should reset to 0
   - Badge should update reactively

---

## Risks and Mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| F# optional param limit (<=6) | Medium | Group less common props, use overloads |
| Generated code size | Low | Function-based is more compact than CE |
| Type mapping edge cases | Low | Iterative refinement as issues found |
