# Fable-Ionic Approach Evaluation

## The Problem

We're building F# bindings for Ionic Framework targeting SolidJS. The core challenge is:

**How do we render Ionic web components from F# in a way that preserves SolidJS's fine-grained reactivity and performance?**

### Why This Matters

SolidJS achieves its performance through compile-time JSX transformation. When you write:

```jsx
<ion-button prop:color={color()} on:click={handler}>Click</ion-button>
```

The SolidJS compiler transforms this into optimized code that:

1. Creates the DOM element once
2. Sets up reactive subscriptions that update only the specific property when `color()` changes
3. Never re-renders the entire component

If we bypass JSX compilation, we lose these optimizations.

---

## Approaches Evaluated

### 1. Current Approach: Computation Expression Builders with `h()`

**Pattern:**

```fsharp
Ion.button {
    color Primary
    onClick handler
    "Click"
}
```

**How it works:**

- CE builder accumulates attributes and children
- `Run` method calls `h("ion-button", props, children)` from `solid-js/h`

**Problems:**

1. **`h()` is the slowest rendering path** - Per SolidJS Discord: "JSX > html\`\` > h()"
2. **No compile-time optimization** - Every render goes through runtime property diffing
3. **F# namespace constraints** - Can't import `h` at namespace level, requires workarounds
4. **Reactivity concerns** - Must carefully wrap accessors to preserve reactivity

**Performance hierarchy (from SolidJS core team):**

- JSX (compile-time): Fastest, direct DOM manipulation
- `html\`\`` (tagged templates): **Near-identical to JSX** - optimized once per source position
- `h()` (hyperscript): No caching, slowest

**Why `html\`\`` is nearly as fast as JSX:**

ECMAScript tagged template literals have "magic" - the string parts array is the same object reference per source position. This means:

```javascript
// Template is parsed/compiled ONCE at first call, then cached and reused
html`<div title=${() => value()}>${() => text()}</div>`
```

The optimization happens at runtime but **only once per template source location**. Every subsequent component instantiation reuses the cached template structure.

**`h()` cannot be optimized the same way** because:
- Tree structure is built across multiple `h()` calls
- No single template string to cache
- Would require runtime tree-shape caching (not implemented in Solid)

**Key Question:** Does F# have anything equivalent to tagged template literals with cached string parts?

---

### 2. Partas.Solid Approach

**Pattern:**

```fsharp
IonButton(color = Primary).on("click", handler) { "Click" }
```

**How it works:**

- Components defined as `[<Erase>]` types with `interface RegularNode`
- Fable plugin transforms to JSX at compile time
- Properties become JSX attributes directly

**Advantages:**

1. **Compiles to JSX** - Gets full SolidJS compile-time optimization
2. **Clean DSL** - Oxpecker-style syntax, not "Feliz-ugly"
3. **Type-safe** - F# types for properties and events
4. **Prop spreading** - `.spread props` for component composition
5. **`SolidTypeComponent`** - Define component implementation with its props type

**Disadvantages:**

1. **Plugin dependency** - Requires Partas.Solid Fable plugin
2. **Namespace convention** - Types must be in `Partas.Solid.*` namespace
3. **Learning curve** - Different mental model from CE builders

**Key feature for Ionic:**
Custom web components work via:

```fsharp
[<Erase; CompiledName("ion-button")>]
type IonButton() =
    interface RegularNode
    member val color: string = "" with get, set
```

Events use `.on()` extension:

```fsharp
IonButton().on("ionFocus", handler) { "Click" }
```

---

### 3. Direct JSX.html (Fable 4.23+)

**Pattern:**

```fsharp
JSX.html """<ion-button prop:color=${color} on:click=${handler}>Click</ion-button>"""
```

**How it works:**

- Fable 4.23+ compiles `JSX.html` to actual JSX
- String interpolation for dynamic values
- Direct SolidJS compilation path

**Advantages:**

1. **Native JSX output** - Best possible performance
2. **No plugin needed** - Built into Fable
3. **Familiar to JSX users** - Same syntax as TypeScript

**Disadvantages:**

1. **String-based** - No F# type checking for attributes
2. **Ugly syntax** - Embedded strings feel wrong in F#
3. **No autocomplete** - IDE can't help with attribute names
4. **Error-prone** - Typos compile but fail at runtime

---

### 4. Hybrid: Type-Safe Wrapper over JSX.html

**Pattern:**

```fsharp
Ion.button [
    Ion.Color Primary
    Ion.OnClick handler
] [ text "Click" ]
```

**How it works:**

- F# functions build type-safe attribute lists
- Final render uses `JSX.html` with interpolated values
- Gets compile-time JSX while maintaining type safety

**Advantages:**

1. **Type-safe attributes** - F# compiler catches errors
2. **JSX output** - Full SolidJS optimization
3. **No plugin** - Uses built-in Fable JSX support

**Disadvantages:**

1. **Feliz-like syntax** - User explicitly doesn't want this
2. **More boilerplate** - Have to define attribute functions
3. **Two-phase design** - Build attrs, then render

---

## Ionic-Specific Requirements

### 1. Property Binding with `prop:` Prefix

Ionic web components need `prop:` prefix for property binding (not attributes):

```jsx
// Correct - sets JavaScript property
<ion-button prop:color="primary" />

// Wrong - sets HTML attribute (may not work)
<ion-button color="primary" />
```

**Impact:** Any approach must support `prop:` prefix generation.

### 2. Event Binding with `on:` Prefix

Ionic events use `on:` prefix for SolidJS:

```jsx
<ion-input on:ionChange={handler} />
```

**Impact:** Event handlers must compile to `on:eventName` format.

### 3. `defineCustomElement()` Calls

Each Ionic component must be registered before use:

```typescript
import { defineCustomElement } from '@ionic/core/components/ion-button';
defineCustomElement();
```

**Impact:** Generated code needs these imports.

### 4. Reactive Expressions Must Be Wrapped

With `html\`\``, reactive values must be manually wrapped in functions:

```javascript
// JSX - implicit reactivity
<div id={props.id}>{firstName() + lastName()}</div>

// html`` - explicit wrapping required
html`<div id=${() => props.id}>${() => firstName() + lastName()}</div>`
```

**Impact:** Any `html\`\`` approach must ensure all dynamic values are wrapped in `() =>`.

---

## Critical Question: Does F# Have Tagged Template Equivalent?

The `html\`\`` performance comes from ECMAScript's tagged template literal semantics where the strings array is **referentially identical** across calls from the same source position.

**F# does not have this feature natively.** However, Fable compiles to JavaScript, so we can:

1. **Import `html` directly** and call it with interpolated strings
2. **Use Fable's `Emit` attribute** to generate raw tagged template calls

```fsharp
// Option A: Import html and construct template
[<Import("default", "solid-js/html")>]
let html: TemplateStringsArray -> obj[] -> JSX.Element = jsNative

// Option B: Use Emit for raw JS output
[<Emit("html`<ion-button prop:color=${$0} on:click=${$1}>${$2}</ion-button>`")>]
let ionButton (color: unit -> string) (onClick: Event -> unit) (children: unit -> string): JSX.Element = jsNative
```

**The Emit approach** would generate the exact tagged template call in JavaScript, preserving the caching semantics. But it requires generating per-component emit functions.

---

## Revised Recommendation

### Primary: `html\`\`` via Fable Emit

**Rationale:**

1. **Near-JSX performance** - Template cached once per source position
2. **No plugin required** - Uses Fable's built-in Emit
3. **Simpler than Partas.Solid** - No plugin setup, namespace conventions
4. **Can preserve CE API** - Run method generates Emit call

**Implementation approach:**

```fsharp
// Generated per-component emit function
[<Emit("html`<ion-button prop:color=${$0} prop:fill=${$1} on:click=${$2}>${$3}</ion-button>`")>]
let private renderIonButton
    (color: unit -> string option)
    (fill: unit -> string option)
    (onClick: Event -> unit)
    (children: JSX.Element[]) : JSX.Element = jsNative

// CE builder's Run method calls this
member _.Run(state: BuilderState) =
    renderIonButton
        (fun () -> state.Color)
        (fun () -> state.Fill)
        state.OnClick
        (state.Children |> Array.ofSeq)
```

**Tradeoff:** Requires generating an Emit function per component, but this can be automated.

### Secondary: Partas.Solid

If the Emit approach has issues (complex prop spreading, too much codegen), Partas.Solid remains viable.

### Do NOT Use: Raw `h()`

The `h()` hyperscript approach has no caching and rebuilds the tree on every call. Avoid.

---

## Open Questions

1. **Can Partas.Solid handle `prop:` prefix?** Need to verify if `CompiledName("prop:color")` works or if we need a different approach.
2. **How does Partas.Solid handle reactive properties?** When passing a signal accessor, does it preserve reactivity in the JSX output?
3. **Plugin compatibility** - Does Partas.Solid work with latest Fable 4.x?
4. **Build tooling** - What's needed to set up the Fable plugin pipeline?
5. **Emit template generation** - Can we generate correct Emit strings for all 95 Ionic components?
6. **Optional props in Emit** - How to handle optional properties in tagged template approach?

---

## Next Steps

1. **Test Emit approach** - Create proof-of-concept with ion-button using Emit tagged template
2. **Verify template caching** - Confirm Fable's Emit preserves tagged template semantics
3. **Handle optional props** - Figure out pattern for conditional attributes in templates
4. If Emit works: Update generator to produce Emit-based renderers
5. If Emit has issues: Evaluate Partas.Solid as fallback
