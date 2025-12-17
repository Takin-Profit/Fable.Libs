# Test Coverage TODO

This document outlines the current test coverage and what still needs to be tested for the TakinProfit.Fable.Solid.Ionic library.

## Current Test Infrastructure

- **Test Framework**: Bun test with JSDOM
- **Total Tests**: ~1270 passing tests
- **Generated Tests**: 95 component test files in `tests/unit/builders/generated/`
- **Handwritten Tests**: 13 test files in `tests/unit/builders/`

## What Is Currently Tested

### 1. Element Creation (✅ Complete)
Every component has a test verifying:
- Correct HTML tag name is created (e.g., `ION-BUTTON`)
- Element is defined

### 2. Property Binding (✅ Mostly Complete)
Generated tests cover:
- String properties
- Boolean properties
- Number properties
- Enum properties (IonMode, RouterDirection, ButtonShape, HandleBehavior)
- `Str` suffix variants for enum types

**Limitations**:
- Only first 20 props per component are tested (to avoid huge test files)
- Props without `attribute` field (JS-only properties) are skipped
- Complex types (HTMLElement, Animation, functions) are skipped

### 3. Event Handlers (⚠️ Partial)
Generated tests verify:
- Event handler operations exist and can be called
- Element is created when handler is attached

**NOT Tested**:
- Actual event firing and handler invocation
- Event detail types
- Custom event data

### 4. Slots (✅ Basic Coverage)
Generated tests verify:
- Named slot operations exist
- Content can be added to slots
- Child nodes are present after slot content is added

**NOT Tested**:
- Default (unnamed) slots
- Multiple items in same slot
- Proper slot attribute assignment on child elements

### 5. Router Components (✅ Handwritten Tests)
Covered in `ScrollRouter.test.fs`:
- `Ion.router` - root, useHash
- `Ion.route` - url
- `Ion.routeRedirect` - from, to
- `Ion.routerOutlet` - animated
- `Ion.routerLink` - href, routerDirection
- `Ion.nav` - animated, swipeGesture
- `Ion.navLink` - routerDirection

---

## What Is NOT Tested

### 1. Component Methods (❌ Not Generated)

Methods like `present()`, `dismiss()`, `getCurrentBreakpoint()` are NOT generated in the component builders and therefore NOT tested.

**Components with methods**:
| Component | Methods |
|-----------|---------|
| ion-modal | present, dismiss, onDidDismiss, onWillDismiss, getCurrentBreakpoint, setCurrentBreakpoint |
| ion-alert | present, dismiss, onDidDismiss, onWillDismiss |
| ion-toast | present, dismiss, onDidDismiss, onWillDismiss |
| ion-popover | present, dismiss, onDidDismiss, onWillDismiss |
| ion-action-sheet | present, dismiss, onDidDismiss, onWillDismiss |
| ion-loading | present, dismiss, onDidDismiss, onWillDismiss |
| ion-picker-legacy | present, dismiss, onDidDismiss, onWillDismiss, getColumn |
| ion-nav | push, pop, setRoot, canGoBack, getActive, etc. |
| ion-content | scrollToTop, scrollToBottom, scrollByPoint, scrollToPoint, getScrollElement |
| ion-infinite-scroll | complete |
| ion-refresher | complete, cancel |
| ion-item-sliding | open, close, closeOpened, getSlidingRatio |
| ion-accordion-group | requestAccordionToggle |
| ion-menu | open, close, toggle, setOpen, isOpen, isActive |
| ion-datetime | confirm, reset, cancel |
| ion-input | setFocus, getInputElement |
| ion-textarea | setFocus, getInputElement |
| ion-searchbar | setFocus, getInputElement |
| ion-select | open |
| ion-range | (none documented) |

**Action Required**: Either generate method bindings or document that they should be accessed via native DOM interop.

### 2. Reactive Properties (❌ Intentionally Skipped)

Reactive props (e.g., `disabled'`, `checked'`, `isOpen'`) that accept `unit -> bool` are NOT tested because:
- They pass functions to the DOM
- Solid.js reactivity doesn't run in JSDOM
- The function is stored as attribute value, not evaluated

**Note**: Handwritten tests in `Overlays.test.fs` and `FormControls.test.fs` test reactive props but may fail or show false positives. These should be removed or marked as skipped.

### 3. Event Detail Types (❌ Not Tested)

Custom events have typed detail objects (e.g., `CheckboxChangeEventDetail`, `InputChangeEventDetail`). Type correctness is NOT runtime tested.

**Components with typed events**:
- ion-checkbox: `ionChange` → `CheckboxChangeEventDetail`
- ion-input: `ionChange` → `InputChangeEventDetail`, `ionInput` → `InputInputEventDetail`
- ion-toggle: `ionChange` → `ToggleChangeEventDetail`
- ion-range: `ionChange` → `RangeChangeEventDetail`, `ionKnobMoveStart/End` → detail types
- ion-segment: `ionChange` → `SegmentChangeEventDetail`
- ion-select: `ionChange` → `SelectChangeEventDetail<T>`
- ion-datetime: `ionChange` → `DatetimeChangeEventDetail`
- ion-searchbar: `ionChange` → `SearchbarChangeEventDetail`
- ion-textarea: `ionChange` → `TextareaChangeEventDetail`
- ion-accordion-group: `ionChange` → `AccordionGroupChangeEventDetail`
- ion-refresher: `ionRefresh` → `RefresherEventDetail`
- ion-modal: `ionBreakpointDidChange` → `ModalBreakpointChangeEventDetail`
- ion-router: `ionRouteWillChange`, `ionRouteDidChange` → `RouterEventDetail`

### 4. Color Enum Values (⚠️ Partial)

Tests use `IonColor.Primary` but don't verify all color values work:
- Primary, Secondary, Tertiary
- Success, Warning, Danger
- Light, Medium, Dark

### 5. Slot Content with Proper Attributes (❌ Not Tested)

Slots require child elements to have `slot="name"` attribute. Current tests just add string content without verifying proper slot assignment.

**Example of what should be tested**:
```fsharp
it "properly assigns slot attribute to child" (fun () ->
    let el =
        Ion.button {
            slotStart (Html.span { "icon" })  // Should have slot="start"
        }
    let child = el?firstChild
    expect(child?getAttribute "slot").toBe "start")
```

### 6. Builder Composition (❌ Not Tested)

Nested builders and complex compositions are not tested:
```fsharp
Ion.card {
    Ion.cardHeader {
        Ion.cardTitle { "Title" }
        Ion.cardSubtitle { "Subtitle" }
    }
    Ion.cardContent { "Content" }
}
```

### 7. CSS Custom Properties / CSS Parts (❌ Not Applicable)

CSS custom properties (`--background`, `--color`, etc.) and CSS parts are styling concerns and cannot be tested in JSDOM without a real rendering engine.

### 8. Mode Switching (⚠️ Minimal)

Tests set `mode` to `IonMode.Ios` but don't verify:
- Mode affects component rendering
- Mode inheritance from parent/app

### 9. Form Integration (❌ Not Tested)

Form-related functionality:
- Form submission with ion-button `type="submit"`
- Form validation states
- `form` attribute association

### 10. Accessibility (❌ Not Tested)

ARIA attributes and accessibility features:
- `aria-label`, `aria-labelledby`, `aria-describedby`
- Keyboard navigation
- Screen reader compatibility

---

## Handwritten Tests Status

All handwritten test files have been updated to use non-reactive props:

1. **`Overlays.test.fs`** - ✅ Fixed: Converted `isOpen'`, `visible'`, `handle'` to non-reactive versions
2. **`FormControls.test.fs`** - ✅ Fixed: Converted `checked'` to `checked'` (non-reactive, escaped keyword)
3. **`LayoutDisplay.test.fs`** - ✅ Fixed: Converted `fixed'` to `fixed'` (non-reactive, escaped keyword)

---

## Recommendations

### High Priority

1. **Document Method Access Pattern**
   - Create documentation showing how to access methods via native DOM interop:
   ```fsharp
   let modal = Ion.modal { ... }
   modal?present() |> Promise.map (fun _ -> ...)
   ```

2. **Add Composition Tests**
   - Test nested builders work correctly
   - Test multiple children in components
   - Test mixing text and element children

### Medium Priority

3. **Improve Slot Testing**
   - Test that slot operations properly add content
   - Document slot attribute requirement for child elements

4. **Test All Enum Values**
   - Add tests for all IonColor values
   - Add tests for all IonMode values
   - Add tests for other enum types

5. **Remove Test Count Limit**
   - Currently limited to 20 props per component
   - Consider testing all props or documenting why some are skipped

### Low Priority

6. **Integration Tests**
   - Consider adding Playwright/browser tests for actual rendering
   - Would enable testing overlays, animations, methods

7. **Type Safety Tests**
   - Compile-time type checking is the primary safety net
   - Consider adding tests that verify F# type errors for incorrect usage

---

## Test File Organization

```
tests/
├── unit/
│   └── builders/
│       ├── generated/           # Auto-generated (95 files)
│       │   ├── IonButton.test.fs
│       │   ├── IonModal.test.fs
│       │   └── ...
│       ├── Button.test.fs       # Handwritten
│       ├── DateTime.test.fs
│       ├── FabTabs.test.fs
│       ├── FormControls.test.fs
│       ├── Icon.test.fs
│       ├── LayoutDisplay.test.fs
│       ├── MenuListAdvanced.test.fs
│       ├── Minimal.test.fs
│       ├── Navigation.test.fs
│       ├── Overlays.test.fs
│       ├── Pickers.test.fs
│       └── ScrollRouter.test.fs
├── Bun.Test.fs                  # Test framework bindings
└── setup.ts                     # JSDOM setup
```

---

## Commands

```bash
# Run all tests
bun run test

# Regenerate tests
dotnet fsi scripts/GenerateTests.fsx

# Build tests only (check for compile errors)
bun run test:build

# Check for F# compile errors
bun run test 2>&1 | grep -E "error FSHARP"
```
