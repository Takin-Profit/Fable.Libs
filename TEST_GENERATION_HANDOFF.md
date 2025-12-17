# Test Generation Handoff Document

## Objective

Create a comprehensive test generator script (`scripts/GenerateTests.fsx`) that generates F# unit tests for all 97 Ionic component builders in the TakinProfit.Fable.Solid.Ionic library.

## Current State

### What's Working
- The test generator script `scripts/GenerateTests.fsx` exists and runs
- It successfully generates 95 test files with ~1042 estimated tests
- Tests for properties, events, and slots are generated
- The `Ion.selectModal` component was added to `src/Ion.fs` (was missing)

### Remaining Compile Errors (as of last test run)

1. **Type mismatch for enum-like props** - Props like `shape`, `handleBehavior` expect enum values (e.g., `ButtonShape`) but we're passing strings
   - Files affected: `IonButton.test.fs`, `IonModal.test.fs`
   - The generated components have both `shape` (takes enum) and `shapeStr` (takes string)
   - Fix attempted: Added logic to use `Str` suffix when sample value is a string - needs verification

2. **Reactive prop tests for F# keywords** - Props like `checked` and `fixed` are escaped to `checked'` and `fixed'`
   - The reactive version shouldn't add another `'` (would be `checked''` which is wrong)
   - Files affected: `IonCheckbox.test.fs`, `IonGrid.test.fs`, `IonToggle.test.fs`
   - Fix attempted: Added check `not (baseOpName.EndsWith("'"))` before generating reactive tests

## Key Files

### Source Files
| File | Purpose |
|------|---------|
| `scripts/GenerateTests.fsx` | **Main script** - Generates F# test files from JSON API metadata |
| `scripts/GenerateComponentsFull.fsx` | Reference - Similar script that generates component builders |
| `scripts/api-full/*.json` | JSON API metadata for each component (props, events, methods, slots) |
| `src/Ion.fs` | The Ion module exposing all 97 component builders |
| `src/Components/Generated/*.g.fs` | Generated component builder classes |

### Test Files
| File | Purpose |
|------|---------|
| `tests/unit/builders/generated/*.test.fs` | **Output** - Generated test files |
| `tests/unit/builders/*.test.fs` | Existing handwritten tests (reference for patterns) |
| `tests/Bun.Test.fs` | Bun test API bindings (describe, it, expect) |
| `tests/TakinProfit.Fable.Solid.Ionic.Tests.fsproj` | Test project file |

## Generator Architecture

### Data Flow
```
scripts/api-full/ion-button.json  ──┐
scripts/api-full/ion-input.json   ──┼──> GenerateTests.fsx ──> tests/unit/builders/generated/IonButton.test.fs
scripts/api-full/*.json           ──┘                          tests/unit/builders/generated/IonInput.test.fs
                                                               etc...
```

### Key Functions in GenerateTests.fsx

```fsharp
// Helpers
getIonAccessor : tag:string -> string
// Converts "ion-action-sheet" -> "actionSheet"
// FIXED: Uses Substring(4) instead of Replace("ion-","") to avoid removing "ion-" from middle of words

getSampleValue : prop:PropInfo -> string option
// Returns sample value for testing, or None for untestable types (HTMLElement, Animation, etc.)

getExpectedAttrValue : prop:PropInfo -> sampleValue:string -> string
// Returns the expected attribute value for assertion

// Generators
generateCreationTest : api:ComponentAPI -> string
// Generates "creates an ion-{tag} element" test

generatePropTest : api:ComponentAPI -> prop:PropInfo -> string list
// Generates tests for each property (and reactive variant for booleans)

generateEventTest : api:ComponentAPI -> event:EventInfo -> string
// Generates test for event handler attachment

generateSlotTest : api:ComponentAPI -> slot:SlotInfo -> string option
// Generates test for slot content placement

generateTestFile : api:ComponentAPI -> string
// Assembles complete test module file
```

## Issues to Resolve

### Issue 1: Enum vs String Type Mismatch

**Problem**: Some props expect F# enum types (e.g., `ButtonShape`, `HandleBehavior`) but we generate string values.

**Current approach**: In `getSampleValue`, we return strings like `"round"` for shape props. We then try to use the `Str` suffix operation (e.g., `shapeStr` instead of `shape`).

**Files to check**:
- `scripts/GenerateTests.fsx` lines 183-190 (useStrSuffix logic)
- `src/Components/Generated/IonButton.g.fs` (see `shape` vs `shapeStr` pattern)

**To verify**: Run `bun run test 2>&1 | grep -E "error FSHARP"` and check if type mismatch errors remain.

### Issue 2: Keyword-Escaped Props and Reactive Tests

**Problem**: F# keywords like `checked`, `fixed`, `type` are escaped with `'` suffix (becoming `checked'`, `fixed'`). The reactive version uses the same name (e.g., `checked'` accepts `unit -> bool`), but the generator was incorrectly trying to create `checked''`.

**Current fix**: In `generatePropTest`, added check:
```fsharp
if isBoolType prop.type_ && not (baseOpName.EndsWith("'")) then
```

**Files to check**:
- `scripts/GenerateTests.fsx` lines 215-228
- `src/Components/Generated/IonCheckbox.g.fs` (see `checked'` pattern)

### Issue 3: Missing Components in Ion Module

**Problem**: Some components exist in `scripts/api-full/` but weren't in `src/Ion.fs`.

**Fixed**: Added `selectModal` to Ion.fs

**To verify**: Run tests and check for "is not defined" errors. Any such errors indicate missing components that need to be added to `src/Ion.fs`.

## Test Pattern Reference

From existing handwritten tests (`tests/unit/builders/Button.test.fs`):

```fsharp
describe "Ion.button" (fun () ->

    it "creates an ion-button element" (fun () ->
        let el = Ion.button { "" }
        expect(el?tagName).toBe "ION-BUTTON")

    it "sets color attribute" (fun () ->
        let el =
            Ion.button {
                color IonColor.Primary
                ""
            }
        expect(el?getAttribute "color").toBe "primary")

    it "handles click events" (fun () ->
        let mutable clicked = false
        let el =
            Ion.button {
                onClick (fun _ -> clicked <- true)
                "Click me"
            }
        el?click ()
        expect(clicked).toBe true))
```

## Commands

```bash
# Generate test files
dotnet fsi scripts/GenerateTests.fsx

# Run all tests (compiles F# to JS via Fable, then runs with Bun)
bun run test

# Just compile without running
bun run test:build

# Check for compile errors
bun run test 2>&1 | grep -E "error FSHARP"
```

## Next Steps

1. Run `rm -rf tests/unit/builders/generated && dotnet fsi scripts/GenerateTests.fsx` to regenerate
2. Run `bun run test` to see remaining errors
3. Fix any remaining type mismatches in `getSampleValue` or `generatePropTest`
4. Add any missing components to `src/Ion.fs`
5. Verify all tests pass
6. Run `bd sync` to sync beads

## Related bd Issues

- `ionic_fable-e59` (in_progress): "Write unit tests for core components"
- `ionic_fable-gx9` (open): "Phase 3: Testing Infrastructure"
