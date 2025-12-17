# Test Coverage TODO - Explicit Task List

## IMPORTANT: What We Are Testing

**We are NOT testing Ionic functionality.** Ionic components work correctly - that's Ionic's job.

**We ARE testing that our F# code generation is correct:**
1. Builder operations produce correct HTML attributes
2. Builder operations produce correct attribute VALUES
3. Nested builders produce correct parent-child DOM structures
4. Event handler operations attach correctly
5. Slot operations add children correctly
6. The `Ion` module exposes all components

---

## Current Status

- **1270 tests passing**
- **95 generated test files** in `tests/unit/builders/generated/`
- **13 handwritten test files** in `tests/unit/builders/`

---

## TASK LIST

### TASK 1: Component Nesting Tests (HIGH PRIORITY)

**File to create:** `tests/unit/builders/Nesting.test.fs`

**Why:** We need to verify that nested builders produce correct DOM hierarchies. This is NOT currently tested.

**Explicit instructions:**

1. Create the file `tests/unit/builders/Nesting.test.fs`
2. Add the module header:
```fsharp
module TakinProfit.Fable.Solid.Ionic.Tests.NestingTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing
```

3. Write these specific tests:

**Test 1: Card with nested header and content**
```fsharp
describe "Component Nesting" (fun () ->

    it "nests card header inside card" (fun () ->
        let el =
            Ion.card {
                Ion.cardHeader {
                    Ion.cardTitle { "My Title" }
                }
            }

        // Verify card was created
        expect(el?tagName).toBe "ION-CARD"
        // Verify card has a child
        expect(el?children?length > 0).toBe true
        // Verify first child is card-header
        expect(el?children?(0)?tagName).toBe "ION-CARD-HEADER")
```

**Test 2: List with nested items**
```fsharp
    it "nests items inside list" (fun () ->
        let el =
            Ion.list {
                Ion.item { "Item 1" }
                Ion.item { "Item 2" }
                Ion.item { "Item 3" }
            }

        expect(el?tagName).toBe "ION-LIST"
        expect(el?children?length).toBe 3
        expect(el?children?(0)?tagName).toBe "ION-ITEM"
        expect(el?children?(1)?tagName).toBe "ION-ITEM"
        expect(el?children?(2)?tagName).toBe "ION-ITEM")
```

**Test 3: Button with icon slot**
```fsharp
    it "nests icon in button start slot" (fun () ->
        let el =
            Ion.button {
                slotStart (Ion.icon { name "home" })
                "Home"
            }

        expect(el?tagName).toBe "ION-BUTTON"
        expect(el?children?length > 0).toBe true)
```

**Test 4: Toolbar with buttons**
```fsharp
    it "nests buttons inside toolbar" (fun () ->
        let el =
            Ion.toolbar {
                Ion.buttons {
                    Ion.button { "Back" }
                    Ion.button { "Forward" }
                }
                Ion.title { "Page Title" }
            }

        expect(el?tagName).toBe "ION-TOOLBAR"
        expect(el?children?length >= 2).toBe true)
```

**Test 5: Tabs structure**
```fsharp
    it "creates complete tabs structure" (fun () ->
        let el =
            Ion.tabs {
                Ion.tabBar {
                    Ion.tabButton {
                        tab "home"
                        Ion.icon { name "home" }
                        Ion.label { "Home" }
                    }
                    Ion.tabButton {
                        tab "settings"
                        Ion.icon { name "settings" }
                        Ion.label { "Settings" }
                    }
                }
            }

        expect(el?tagName).toBe "ION-TABS"
        expect(el?children?length > 0).toBe true)
```

**Test 6: Modal with content**
```fsharp
    it "nests header and content inside modal" (fun () ->
        let el =
            Ion.modal {
                Ion.header {
                    Ion.toolbar {
                        Ion.title { "Modal Title" }
                    }
                }
                Ion.content {
                    Ion.list {
                        Ion.item { "Item in modal" }
                    }
                }
            }

        expect(el?tagName).toBe "ION-MODAL"
        expect(el?children?length >= 2).toBe true)
```

**Test 7: Form controls in item**
```fsharp
    it "nests checkbox inside item" (fun () ->
        let el =
            Ion.item {
                Ion.checkbox {
                    checked' true
                }
                Ion.label { "Accept terms" }
            }

        expect(el?tagName).toBe "ION-ITEM"
        expect(el?children?length >= 2).toBe true)
```

**Test 8: Accordion group structure**
```fsharp
    it "creates accordion group with accordions" (fun () ->
        let el =
            Ion.accordionGroup {
                Ion.accordion {
                    value "first"
                    Ion.item {
                        Ion.label { "Section 1" }
                    }
                }
                Ion.accordion {
                    value "second"
                    Ion.item {
                        Ion.label { "Section 2" }
                    }
                }
            }

        expect(el?tagName).toBe "ION-ACCORDION-GROUP"
        expect(el?children?length).toBe 2)
```

4. Add the file to the test project (it should be picked up automatically by the glob pattern)

5. Run `bun run test` to verify all tests pass

---

### TASK 2: Router Integration Tests (HIGH PRIORITY)

**File to create:** `tests/unit/builders/RouterIntegration.test.fs`

**Why:** Router components need to work together. We have individual tests but not integration tests.

**Explicit instructions:**

1. Create the file `tests/unit/builders/RouterIntegration.test.fs`

2. Write these specific tests:

```fsharp
module TakinProfit.Fable.Solid.Ionic.Tests.RouterIntegrationTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

describe "Router Integration" (fun () ->

    it "creates router with nested routes" (fun () ->
        let el =
            Ion.router {
                root "/"
                Ion.route {
                    url "/home"
                    component' "home-page"
                }
                Ion.route {
                    url "/about"
                    component' "about-page"
                }
                Ion.route {
                    url "/settings"
                    component' "settings-page"
                }
            }

        expect(el?tagName).toBe "ION-ROUTER"
        expect(el?getAttribute "root").toBe "/"
        // Router should have route children
        expect(el?children?length).toBe 3
        expect(el?children?(0)?tagName).toBe "ION-ROUTE"
        expect(el?children?(0)?getAttribute "url").toBe "/home")

    it "creates router with route redirect" (fun () ->
        let el =
            Ion.router {
                Ion.routeRedirect {
                    from "/"
                    to' "/home"
                }
                Ion.route {
                    url "/home"
                    component' "home-page"
                }
            }

        expect(el?tagName).toBe "ION-ROUTER"
        expect(el?children?(0)?tagName).toBe "ION-ROUTE-REDIRECT"
        expect(el?children?(0)?getAttribute "from").toBe "/"
        expect(el?children?(0)?getAttribute "to").toBe "/home")

    it "creates router outlet with animated attribute" (fun () ->
        let el =
            Ion.routerOutlet {
                animated true
            }

        expect(el?tagName).toBe "ION-ROUTER-OUTLET"
        expect(el?getAttribute "animated").toBe "true")

    it "creates nav with nested nav-link" (fun () ->
        let el =
            Ion.nav {
                animated true
                swipeGesture true
            }

        expect(el?tagName).toBe "ION-NAV"
        expect(el?getAttribute "animated").toBe "true"
        expect(el?getAttribute "swipe-gesture").toBe "true")

    it "creates router link with all attributes" (fun () ->
        let el =
            Ion.routerLink {
                href "/about"
                routerDirection RouterDirection.Forward
                "Go to About"
            }

        expect(el?tagName).toBe "ION-ROUTER-LINK"
        expect(el?getAttribute "href").toBe "/about"
        expect(el?getAttribute "router-direction").toBe "forward"
        expect(el?textContent).toBe "Go to About")

    it "creates button with router attributes" (fun () ->
        let el =
            Ion.button {
                href "/settings"
                routerDirection RouterDirection.Forward
                "Settings"
            }

        expect(el?tagName).toBe "ION-BUTTON"
        expect(el?getAttribute "href").toBe "/settings"
        expect(el?getAttribute "router-direction").toBe "forward"))
```

---

### TASK 3: Complete App Structure Test (MEDIUM PRIORITY)

**File to create:** `tests/unit/builders/AppStructure.test.fs`

**Why:** Verify a complete app structure can be built with correct nesting.

```fsharp
module TakinProfit.Fable.Solid.Ionic.Tests.AppStructureTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

describe "App Structure" (fun () ->

    it "creates complete page structure" (fun () ->
        let el =
            Ion.page {
                Ion.header {
                    Ion.toolbar {
                        Ion.title { "My App" }
                    }
                }
                Ion.content {
                    "Page content"
                }
                Ion.footer {
                    Ion.toolbar {
                        Ion.title { "Footer" }
                    }
                }
            }

        expect(el?tagName).toBe "ION-PAGE"
        expect(el?children?length).toBe 3
        expect(el?children?(0)?tagName).toBe "ION-HEADER"
        expect(el?children?(1)?tagName).toBe "ION-CONTENT"
        expect(el?children?(2)?tagName).toBe "ION-FOOTER")

    it "creates split pane layout" (fun () ->
        let el =
            Ion.splitPane {
                contentId "main-content"
                Ion.menu {
                    contentId "main-content"
                    Ion.content {
                        Ion.list {
                            Ion.item { "Menu Item 1" }
                            Ion.item { "Menu Item 2" }
                        }
                    }
                }
            }

        expect(el?tagName).toBe "ION-SPLIT-PANE"
        expect(el?getAttribute "content-id").toBe "main-content")

    it "creates grid layout" (fun () ->
        let el =
            Ion.grid {
                Ion.row {
                    Ion.col { "Column 1" }
                    Ion.col { "Column 2" }
                    Ion.col { "Column 3" }
                }
            }

        expect(el?tagName).toBe "ION-GRID"
        expect(el?children?(0)?tagName).toBe "ION-ROW"
        expect(el?children?(0)?children?length).toBe 3))
```

---

### TASK 4: Enum Type Coverage Tests (MEDIUM PRIORITY)

**File to create:** `tests/unit/builders/EnumTypes.test.fs`

**Why:** Verify all enum types work correctly with both enum values and string overloads.

```fsharp
module TakinProfit.Fable.Solid.Ionic.Tests.EnumTypeTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

describe "Enum Types" (fun () ->

    // IonMode tests
    it "sets mode with IonMode.Ios enum" (fun () ->
        let el = Ion.button { mode IonMode.Ios; "" }
        expect(el?getAttribute "mode").toBe "ios")

    it "sets mode with IonMode.Md enum" (fun () ->
        let el = Ion.button { mode IonMode.Md; "" }
        expect(el?getAttribute "mode").toBe "md")

    it "sets mode with modeStr string" (fun () ->
        let el = Ion.button { modeStr "ios"; "" }
        expect(el?getAttribute "mode").toBe "ios")

    // IonColor tests
    it "sets color with IonColor.Primary" (fun () ->
        let el = Ion.button { color IonColor.Primary; "" }
        expect(el?getAttribute "color").toBe "primary")

    it "sets color with IonColor.Secondary" (fun () ->
        let el = Ion.button { color IonColor.Secondary; "" }
        expect(el?getAttribute "color").toBe "secondary")

    it "sets color with IonColor.Tertiary" (fun () ->
        let el = Ion.button { color IonColor.Tertiary; "" }
        expect(el?getAttribute "color").toBe "tertiary")

    it "sets color with IonColor.Success" (fun () ->
        let el = Ion.button { color IonColor.Success; "" }
        expect(el?getAttribute "color").toBe "success")

    it "sets color with IonColor.Warning" (fun () ->
        let el = Ion.button { color IonColor.Warning; "" }
        expect(el?getAttribute "color").toBe "warning")

    it "sets color with IonColor.Danger" (fun () ->
        let el = Ion.button { color IonColor.Danger; "" }
        expect(el?getAttribute "color").toBe "danger")

    it "sets color with IonColor.Light" (fun () ->
        let el = Ion.button { color IonColor.Light; "" }
        expect(el?getAttribute "color").toBe "light")

    it "sets color with IonColor.Medium" (fun () ->
        let el = Ion.button { color IonColor.Medium; "" }
        expect(el?getAttribute "color").toBe "medium")

    it "sets color with IonColor.Dark" (fun () ->
        let el = Ion.button { color IonColor.Dark; "" }
        expect(el?getAttribute "color").toBe "dark")

    // RouterDirection tests
    it "sets routerDirection with Forward" (fun () ->
        let el = Ion.button { routerDirection RouterDirection.Forward; href "/test"; "" }
        expect(el?getAttribute "router-direction").toBe "forward")

    it "sets routerDirection with Back" (fun () ->
        let el = Ion.button { routerDirection RouterDirection.Back; href "/test"; "" }
        expect(el?getAttribute "router-direction").toBe "back")

    it "sets routerDirection with Root" (fun () ->
        let el = Ion.button { routerDirection RouterDirection.Root; href "/test"; "" }
        expect(el?getAttribute "router-direction").toBe "root")

    it "sets routerDirection with routerDirectionStr" (fun () ->
        let el = Ion.button { routerDirectionStr "forward"; href "/test"; "" }
        expect(el?getAttribute "router-direction").toBe "forward")

    // ButtonShape tests
    it "sets shape with ButtonShape.Round" (fun () ->
        let el = Ion.button { shape ButtonShape.Round; "" }
        expect(el?getAttribute "shape").toBe "round")

    it "sets shape with shapeStr" (fun () ->
        let el = Ion.button { shapeStr "round"; "" }
        expect(el?getAttribute "shape").toBe "round")

    // HandleBehavior tests (for modal)
    it "sets handleBehavior with HandleBehavior.Cycle" (fun () ->
        let el = Ion.modal { handleBehavior HandleBehavior.Cycle; "" }
        expect(el?getAttribute "handle-behavior").toBe "cycle")

    it "sets handleBehavior with HandleBehavior.None" (fun () ->
        let el = Ion.modal { handleBehavior HandleBehavior.None; "" }
        expect(el?getAttribute "handle-behavior").toBe "none"))
```

---

### TASK 5: Slot Content Tests (MEDIUM PRIORITY)

**File to create:** `tests/unit/builders/SlotContent.test.fs`

**Why:** Verify slot operations add content correctly.

```fsharp
module TakinProfit.Fable.Solid.Ionic.Tests.SlotContentTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

describe "Slot Content" (fun () ->

    it "adds content to button start slot" (fun () ->
        let el =
            Ion.button {
                slotStart (Ion.icon { name "arrow-back" })
                "Back"
            }

        expect(el?tagName).toBe "ION-BUTTON"
        expect(el?childNodes?length >= 2).toBe true)

    it "adds content to button end slot" (fun () ->
        let el =
            Ion.button {
                "Next"
                slotEnd (Ion.icon { name "arrow-forward" })
            }

        expect(el?tagName).toBe "ION-BUTTON"
        expect(el?childNodes?length >= 2).toBe true)

    it "adds content to button icon-only slot" (fun () ->
        let el =
            Ion.button {
                slotIconOnly (Ion.icon { name "heart" })
            }

        expect(el?tagName).toBe "ION-BUTTON"
        expect(el?childNodes?length > 0).toBe true)

    it "adds content to item start slot" (fun () ->
        let el =
            Ion.item {
                slotStart (Ion.icon { name "star" })
                "Starred Item"
            }

        expect(el?tagName).toBe "ION-ITEM"
        expect(el?childNodes?length >= 2).toBe true)

    it "adds content to item end slot" (fun () ->
        let el =
            Ion.item {
                "Item with badge"
                slotEnd (Ion.badge { "5" })
            }

        expect(el?tagName).toBe "ION-ITEM")

    it "adds content to toolbar start slot" (fun () ->
        let el =
            Ion.toolbar {
                slotStart (Ion.buttons { Ion.backButton { () } })
                Ion.title { "Page" }
            }

        expect(el?tagName).toBe "ION-TOOLBAR")

    it "adds content to toolbar end slot" (fun () ->
        let el =
            Ion.toolbar {
                Ion.title { "Page" }
                slotEnd (Ion.buttons { Ion.button { "Edit" } })
            }

        expect(el?tagName).toBe "ION-TOOLBAR")

    it "adds content to range start and end slots" (fun () ->
        let el =
            Ion.range {
                slotStart (Ion.icon { name "sunny" })
                slotEnd (Ion.icon { name "sunny-outline" })
            }

        expect(el?tagName).toBe "ION-RANGE"
        expect(el?childNodes?length >= 2).toBe true))
```

---

### TASK 6: Event Handler Attachment Tests (LOW PRIORITY)

**File to create:** `tests/unit/builders/EventHandlers.test.fs`

**Why:** Verify event handlers are attached (we can't test they fire in JSDOM, but we can test attachment).

```fsharp
module TakinProfit.Fable.Solid.Ionic.Tests.EventHandlerTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

describe "Event Handlers" (fun () ->

    it "attaches onClick to button" (fun () ->
        let mutable called = false
        let el =
            Ion.button {
                onClick (fun _ -> called <- true)
                "Click me"
            }

        expect(el?tagName).toBe "ION-BUTTON"
        // Trigger click
        el?click()
        expect(called).toBe true)

    it "attaches onIonChange to checkbox" (fun () ->
        let el =
            Ion.checkbox {
                onIonChange (fun _ -> ())
            }

        expect(el?tagName).toBe "ION-CHECKBOX"
        expect(el).toBeDefined ())

    it "attaches onIonChange to input" (fun () ->
        let el =
            Ion.input {
                onIonChange (fun _ -> ())
                onIonInput (fun _ -> ())
            }

        expect(el?tagName).toBe "ION-INPUT"
        expect(el).toBeDefined ())

    it "attaches onIonChange to select" (fun () ->
        let el =
            Ion.select {
                onIonChange (fun _ -> ())
            }

        expect(el?tagName).toBe "ION-SELECT"
        expect(el).toBeDefined ())

    it "attaches onIonChange to toggle" (fun () ->
        let el =
            Ion.toggle {
                onIonChange (fun _ -> ())
            }

        expect(el?tagName).toBe "ION-TOGGLE"
        expect(el).toBeDefined ())

    it "attaches onIonRefresh to refresher" (fun () ->
        let el =
            Ion.refresher {
                onIonRefresh (fun _ -> ())
            }

        expect(el?tagName).toBe "ION-REFRESHER"
        expect(el).toBeDefined ())

    it "attaches overlay events to modal" (fun () ->
        let el =
            Ion.modal {
                onDidDismiss (fun _ -> ())
                onDidPresent (fun _ -> ())
                onWillDismiss (fun _ -> ())
                onWillPresent (fun _ -> ())
                ""
            }

        expect(el?tagName).toBe "ION-MODAL"
        expect(el).toBeDefined ())

    it "attaches onIonInfinite to infinite scroll" (fun () ->
        let el =
            Ion.infiniteScroll {
                onIonInfinite (fun _ -> ())
            }

        expect(el?tagName).toBe "ION-INFINITE-SCROLL"
        expect(el).toBeDefined ()))
```

---

### TASK 7: Escaped Keyword Props Tests (LOW PRIORITY)

**File to create:** `tests/unit/builders/EscapedKeywords.test.fs`

**Why:** Verify F# keyword props work correctly (fixed', checked', type', component', interface').

```fsharp
module TakinProfit.Fable.Solid.Ionic.Tests.EscapedKeywordTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

describe "Escaped Keyword Props" (fun () ->

    // fixed' - IonGrid
    it "sets fixed attribute on grid using fixed'" (fun () ->
        let el = Ion.grid { fixed' true }
        expect(el?getAttribute "fixed").toBe "true")

    // checked' - IonCheckbox
    it "sets checked attribute on checkbox using checked'" (fun () ->
        let el = Ion.checkbox { checked' true }
        expect(el?getAttribute "checked").toBe "true")

    // checked' - IonToggle
    it "sets checked attribute on toggle using checked'" (fun () ->
        let el = Ion.toggle { checked' true }
        expect(el?getAttribute "checked").toBe "true")

    // type' - IonButton
    it "sets type attribute on button using type'" (fun () ->
        let el = Ion.button { type' "submit"; "" }
        expect(el?getAttribute "type").toBe "submit")

    // type' - IonInput
    it "sets type attribute on input using type'" (fun () ->
        let el = Ion.input { type' "email" }
        expect(el?getAttribute "type").toBe "email")

    // component' - IonRoute
    it "sets component attribute on route using component'" (fun () ->
        let el = Ion.route { component' "my-page"; url "/test" }
        expect(el?getAttribute "component").toBe "my-page")

    // interface' - IonSelect
    it "sets interface attribute on select using interface'" (fun () ->
        let el = Ion.select { interface' "action-sheet" }
        expect(el?getAttribute "interface").toBe "action-sheet"))
```

---

## HOW TO RUN TESTS

```bash
# Run all tests
bun run test

# Just compile (check for errors)
bun run test:build

# Regenerate generated tests (if needed)
dotnet fsi scripts/GenerateTests.fsx
```

---

## CHECKLIST FOR EACH NEW TEST FILE

1. [ ] Create file in `tests/unit/builders/` directory
2. [ ] Add correct module declaration
3. [ ] Add required opens:
   - `open Fable.Core.JsInterop`
   - `open TakinProfit.Fable.Solid.Ionic`
   - `open TakinProfit.Fable.Solid.Ionic.Testing`
4. [ ] Use `describe` and `it` from Bun.Test.fs
5. [ ] Use `expect(...).toBe(...)` assertions
6. [ ] Run `bun run test` to verify tests pass
7. [ ] Commit changes

---

## TEST PATTERNS TO FOLLOW

### Pattern 1: Element Creation
```fsharp
it "creates an ion-xxx element" (fun () ->
    let el = Ion.xxx { "" }
    expect(el?tagName).toBe "ION-XXX")
```

### Pattern 2: Attribute Setting
```fsharp
it "sets xxx attribute" (fun () ->
    let el = Ion.component { xxx "value"; "" }
    expect(el?getAttribute "xxx").toBe "value")
```

### Pattern 3: Boolean Attribute
```fsharp
it "sets xxx boolean attribute" (fun () ->
    let el = Ion.component { xxx true; "" }
    expect(el?getAttribute "xxx").toBe "true")
```

### Pattern 4: Child Nesting
```fsharp
it "nests child inside parent" (fun () ->
    let el = Ion.parent { Ion.child { "" } }
    expect(el?tagName).toBe "ION-PARENT"
    expect(el?children?(0)?tagName).toBe "ION-CHILD")
```

### Pattern 5: Event Handler
```fsharp
it "attaches onXxx handler" (fun () ->
    let el = Ion.component { onXxx (fun _ -> ()); "" }
    expect(el).toBeDefined ())
```

---

## FILES STRUCTURE AFTER ALL TASKS

```
tests/unit/builders/
├── generated/                    # Auto-generated (95 files) - DO NOT EDIT
├── AppStructure.test.fs          # TASK 3
├── Button.test.fs                # Existing
├── DateTime.test.fs              # Existing
├── EnumTypes.test.fs             # TASK 4
├── EscapedKeywords.test.fs       # TASK 7
├── EventHandlers.test.fs         # TASK 6
├── FabTabs.test.fs               # Existing
├── FormControls.test.fs          # Existing
├── Icon.test.fs                  # Existing
├── LayoutDisplay.test.fs         # Existing
├── MenuListAdvanced.test.fs      # Existing
├── Minimal.test.fs               # Existing
├── Navigation.test.fs            # Existing
├── Nesting.test.fs               # TASK 1 (HIGH PRIORITY)
├── Overlays.test.fs              # Existing
├── Pickers.test.fs               # Existing
├── RouterIntegration.test.fs     # TASK 2 (HIGH PRIORITY)
├── ScrollRouter.test.fs          # Existing
└── SlotContent.test.fs           # TASK 5
```

---

## PRIORITY ORDER

1. **TASK 1: Nesting.test.fs** - Most important, tests core builder composition
2. **TASK 2: RouterIntegration.test.fs** - Important for app navigation
3. **TASK 3: AppStructure.test.fs** - Tests complete page layouts
4. **TASK 4: EnumTypes.test.fs** - Ensures all enum values work
5. **TASK 5: SlotContent.test.fs** - Tests slot operations
6. **TASK 6: EventHandlers.test.fs** - Tests event attachment
7. **TASK 7: EscapedKeywords.test.fs** - Tests F# keyword handling
