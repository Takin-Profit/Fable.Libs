# TakinProfit.Fable.Solid.Ionic

F# bindings for Ionic Framework using Fable, Solid.js, and Computation Expressions.

## Design Goals

1. **Clean, declarative API** - F# computation expressions eliminate JSX bracket noise
2. **Complete Ionic coverage** - All 95 Ionic web components with full type safety
3. **Native Solid.js integration** - Reactive primitives (`For`, `Show`, `Switch`, signals) as first-class citizens
4. **Type-safe everything** - Attributes, events, colors, sizes, slots, and component methods
5. **Tree-shakeable output** - Only import what you use; dead code elimination friendly
6. **Idiomatic F#** - Leverages discriminated unions, computation expressions, and pattern matching

---

## Consumer API

### Basic Component Usage

```fsharp
open TakinProfit.Fable.Solid.Ionic

let Counter () =
    let count, setCount = Solid.createSignal 0

    Ion.app {
        Ion.header {
            Ion.toolbar {
                color Primary
                Ion.title { "Counter Demo" }
                Ion.buttons {
                    slot End
                    Ion.button {
                        onClick (fun _ -> setCount (count() + 1))
                        Ion.icon { name "add-outline" }
                    }
                }
            }
        }
        Ion.content {
            padding true
            Ion.card {
                Ion.cardHeader {
                    Ion.cardTitle { "Current Count" }
                }
                Ion.cardContent {
                    Ion.badge {
                        color Success
                        text (count() |> string)
                    }
                }
            }
        }
    }
```

### Reactive Attributes

Attributes can accept either static values or accessor functions for reactivity:

```fsharp
let DynamicButton () =
    let isLoading, setLoading = Solid.createSignal false
    let buttonColor, setButtonColor = Solid.createSignal Primary

    Ion.button {
        // Static attribute
        fill Solid
        // Reactive attribute - re-evaluates when signal changes
        color' (fun () -> buttonColor())
        disabled' (fun () -> isLoading())
        onClick (fun _ -> setLoading true)

        Ion.show (fun () -> isLoading()) {
            Ion.spinner { name Crescent }
        }
        Ion.show (fun () -> not (isLoading())) {
            "Submit"
        }
    }
```

### Solid.js Control Flow

Control flow components integrate seamlessly within Ionic builders:

```fsharp
// Iteration with For
Ion.list {
    inset true
    Solid.For items (fun item index ->
        Ion.item {
            key item.Id
            Ion.avatar {
                slot Start
                Ion.img { src item.AvatarUrl }
            }
            Ion.label {
                h2 { item.Name }
                p { item.Email }
            }
            Ion.note {
                slot End
                text (sprintf "#%d" (index() + 1))
            }
        }
    )
}

// Conditionals with Show
Ion.content {
    Solid.Show (fun () -> isLoading())
        { Ion.spinner { name Dots } }

    Solid.Show (fun () -> hasError())
        { Ion.text { color Danger; errorMessage() } }

    Solid.Show (fun () -> isReady()) {
        Ion.card { "Content loaded!" }
    }
}

// Pattern matching with Switch/Match
Solid.Switch' {
    Solid.Match (fun () -> status() = Loading) {
        Ion.spinner {}
    }
    Solid.Match (fun () -> status() = Error) {
        Ion.text { color Danger; "Error occurred" }
    }
    Solid.Match (fun () -> status() = Success) {
        Ion.text { color Success; "Ready" }
    }
}
```

### Form Handling

```fsharp
let LoginForm () =
    let email, setEmail = Solid.createSignal ""
    let password, setPassword = Solid.createSignal ""
    let isValid, setValid = Solid.createSignal false

    Ion.content {
        padding true
        Ion.list {
            Ion.item {
                Ion.input {
                    type' Email
                    label "Email"
                    labelPlacement Floating
                    placeholder "your@email.com"
                    value' (fun () -> email())
                    onIonInput (fun ev -> setEmail ev.detail.value)
                    helperText "Enter your registered email"
                    errorText "Invalid email format"
                }
            }
            Ion.item {
                Ion.input {
                    type' Password
                    label "Password"
                    labelPlacement Floating
                    value' (fun () -> password())
                    onIonInput (fun ev -> setPassword ev.detail.value)
                    Ion.inputPasswordToggle { slot End }
                }
            }
        }
        Ion.button {
            expand Block
            disabled' (fun () -> not (isValid()))
            "Login"
        }
    }
```

### Overlay Components (Modal, Alert, Toast, etc.)

Overlays use the `isOpen` pattern for declarative control:

```fsharp
let ModalExample () =
    let isOpen, setIsOpen = Solid.createSignal false

    Ion.content {
        Ion.button {
            onClick (fun _ -> setIsOpen true)
            "Open Modal"
        }

        Ion.modal {
            isOpen' (fun () -> isOpen())
            onDidDismiss (fun _ -> setIsOpen false)
            // Optional: prevent dismiss under certain conditions
            canDismiss' (fun () -> not hasUnsavedChanges())

            Ion.header {
                Ion.toolbar {
                    Ion.title { "Edit Profile" }
                    Ion.buttons {
                        slot End
                        Ion.button {
                            onClick (fun _ -> setIsOpen false)
                            "Close"
                        }
                    }
                }
            }
            Ion.content {
                padding true
                // Modal content here
            }
        }
    }
```

#### Sheet Modal

```fsharp
Ion.modal {
    isOpen' (fun () -> isSheetOpen())
    onDidDismiss (fun _ -> setSheetOpen false)
    breakpoints [| 0.0; 0.25; 0.5; 1.0 |]
    initialBreakpoint 0.25
    backdropBreakpoint 0.5
    handleBehavior Cycle

    Ion.content {
        Ion.list {
            // Sheet content
        }
    }
}
```

#### Controller API (Imperative)

For programmatic control, use the controller functions:

```fsharp
let showConfirmation () = async {
    let! result = IonAlert.present {
        header "Confirm Delete"
        message "Are you sure you want to delete this item?"
        buttons [
            AlertButton.cancel "Cancel"
            AlertButton.destructive "Delete" (fun () ->
                deleteItem()
                true
            )
        ]
    }
    return result.role = "destructive"
}

let showToast message = async {
    do! IonToast.present {
        message message
        duration 2000
        position Bottom
        color Success
        icon "checkmark-circle"
    }
}
```

---

## Router Strategy

### Decision: Wrap Ionic Router Components

Solid.js is essentially vanilla JavaScript from Ionic's perspective - it's not Angular, React, or Vue which have their own Ionic packages. Therefore, we wrap the native Ionic router components (`ion-router`, `ion-route`, `ion-route-redirect`, `ion-router-outlet`, `ion-router-link`) which are designed for vanilla/Stencil JavaScript.

### Benefits

1. **Native Ionic transitions** - Full iOS/Android page transition animations out of the box
2. **Stacked navigation** - Proper navigation stack with back button support
3. **Navigation guards** - `beforeEnter` and `beforeLeave` hooks for route protection
4. **Nested routes** - Full support for nested routing (tabs, split views)
5. **Single ecosystem** - Everything stays within Ionic's component system

### Router Components

| Component | Builder | Purpose |
|-----------|---------|---------|
| ion-router | `Ion.router` | Root router that coordinates navigation |
| ion-route | `Ion.route` | Defines URL-to-component mapping |
| ion-route-redirect | `Ion.routeRedirect` | Redirects from one URL to another |
| ion-router-outlet | `Ion.routerOutlet` | Renders matched route with animations |
| ion-router-link | `Ion.routerLink` | Link element with transition support |

### Basic Router Setup

```fsharp
open TakinProfit.Fable.Solid.Ionic

let App () =
    Ion.app {
        Ion.router {
            // Simple routes
            Ion.route {
                url "/home"
                component "page-home"
            }
            Ion.route {
                url "/dashboard"
                component "page-dashboard"
            }
            Ion.route {
                url "/login"
                component "page-login"
            }

            // Route with URL parameters
            Ion.route {
                url "/users/:userId"
                component "page-user-detail"
            }

            // Redirect from root
            Ion.routeRedirect {
                from "/"
                to' "/home"
            }
        }

        // Where matched routes render
        Ion.routerOutlet {}
    }
```

### Nested Routes (Tabs Example)

```fsharp
Ion.router {
    // Tab container route
    Ion.route {
        url "/tabs"
        component "page-tabs"

        // Nested tab routes
        Ion.route {
            url "/schedule"
            component "tab-schedule"

            // Deeper nesting
            Ion.route {
                url "/session/:sessionId"
                component "page-session"
            }
        }
        Ion.route {
            url "/speakers"
            component "tab-speakers"

            Ion.route {
                url "/:speakerId"
                component "page-speaker-detail"
            }
        }
        Ion.route {
            url "/map"
            component "tab-map"
        }
    }

    Ion.route { url "/login"; component "page-login" }
    Ion.route { url "/tutorial"; component "page-tutorial" }

    Ion.routeRedirect { from "/"; to' "/tabs/schedule" }
}
```

### Navigation Guards

Routes support `beforeEnter` and `beforeLeave` hooks for authentication, unsaved changes prompts, etc.

```fsharp
/// Navigation hook result type
type NavigationHookResult =
    | Allow
    | Deny
    | Redirect of string

/// Guard that checks if user is logged in
let isLoggedInGuard () : JS.Promise<NavigationHookResult> =
    promise {
        let! isLoggedIn = UserData.isLoggedIn()
        if isLoggedIn then
            return Allow
        else
            return Redirect "/login"
    }

/// Guard that checks for unsaved changes
let hasUnsavedDataGuard () : JS.Promise<NavigationHookResult> =
    promise {
        let! hasUnsaved = checkUnsavedData()
        if hasUnsaved then
            let! shouldDiscard = confirmDiscardChanges()
            return if shouldDiscard then Allow else Deny
        else
            return Allow
    }

/// Confirm dialog for unsaved changes
let confirmDiscardChanges () : JS.Promise<bool> =
    promise {
        let! result = IonAlert.present {
            header "Discard Unsaved Changes?"
            message "Are you sure you want to leave? Any unsaved changes will be lost."
            buttons [
                AlertButton.cancel "Cancel"
                AlertButton.destructive "Discard"
            ]
        }
        return result.role = "destructive"
    }

// Using guards in routes
Ion.router {
    Ion.route {
        url "/home"
        component "page-home"
    }
    Ion.route {
        url "/dashboard"
        component "page-dashboard"
        beforeEnter isLoggedInGuard  // Requires login
    }
    Ion.route {
        url "/new-message"
        component "page-new-message"
        beforeLeave hasUnsavedDataGuard  // Confirm before leaving
    }
    Ion.route {
        url "/login"
        component "page-login"
    }
}
```

### Navigation Links

```fsharp
// Using ion-router-link for navigation with transitions
Ion.routerLink {
    href "/about"
    routerDirection Forward
    "About Us"
}

// Router link in a list item
Ion.item {
    Ion.routerLink {
        href "/settings"
        routerDirection Forward
        slot ""  // Takes full item
        Ion.label { "Settings" }
        Ion.icon { slot End; name "chevron-forward" }
    }
}

// Button-style router link
Ion.routerLink {
    href "/new-item"
    routerDirection Forward
    Ion.button {
        expand Block
        "Create New Item"
    }
}
```

### Programmatic Navigation

```fsharp
/// Get the router element and navigate programmatically
let navigateTo (path: string) =
    promise {
        let router = Browser.Dom.document.querySelector("ion-router")
        match router with
        | null -> ()
        | el ->
            let ionRouter = el :?> IonRouterElement
            do! ionRouter.push(path, Forward)
    }

/// Navigate back
let navigateBack () =
    promise {
        let router = Browser.Dom.document.querySelector("ion-router")
        match router with
        | null -> ()
        | el ->
            let ionRouter = el :?> IonRouterElement
            do! ionRouter.back()
    }

// IonRouterElement interface
type IonRouterElement = {
    push: string -> RouterDirection -> JS.Promise<bool>
    back: unit -> JS.Promise<unit>
    printDebug: unit -> JS.Promise<unit>
}
```

### Router Outlet Lifecycle Events

Components rendered in `ion-router-outlet` receive lifecycle events for animations:

```fsharp
/// Lifecycle events available in routed pages
type IonPageLifecycle =
    | IonViewWillEnter   // About to animate into view
    | IonViewDidEnter    // Finished animating in
    | IonViewWillLeave   // About to animate out
    | IonViewDidLeave    // Finished animating out

// Listening to lifecycle events in a page component
let MyPage () =
    Solid.onMount (fun () ->
        let el = // get element ref
        el.addEventListener("ionViewWillEnter", fun _ ->
            console.log "Page is about to enter"
        )
        el.addEventListener("ionViewDidEnter", fun _ ->
            console.log "Page finished entering"
            // Good place to start animations, fetch data, etc.
        )
    )

    Ion.content {
        // Page content
    }
```

### Tab-Based Navigation

```fsharp
let TabsPage () =
    Ion.page {
        Ion.tabs {
            // Tab content outlet
            Ion.routerOutlet { slot "top" }

            // Tab bar
            Ion.tabBar {
                slot Bottom
                Ion.tabButton {
                    tab "schedule"
                    href "/tabs/schedule"
                    Ion.icon { name "calendar" }
                    Ion.label { "Schedule" }
                }
                Ion.tabButton {
                    tab "speakers"
                    href "/tabs/speakers"
                    Ion.icon { name "people" }
                    Ion.label { "Speakers" }
                }
                Ion.tabButton {
                    tab "map"
                    href "/tabs/map"
                    Ion.icon { name "map" }
                    Ion.label { "Map" }
                }
            }
        }
    }
```

### Router Events

```fsharp
/// Router event detail
type RouterEventDetail = {
    from: string option
    redirectedFrom: string option
    to': string
}

// Listen to route changes
Ion.router {
    onIonRouteWillChange (fun ev ->
        console.log $"Navigating from {ev.detail.from} to {ev.detail.to'}"
    )
    onIonRouteDidChange (fun ev ->
        console.log $"Navigation complete to {ev.detail.to'}"
        // Good place for analytics tracking
    )

    // Routes...
}
```

---

## Ionicons

### Overview

Ionicons is Ionic's icon library with **1,357 icons** available in three variants:
- **Filled** (default): `home`, `heart`, `star`
- **Outline**: `home-outline`, `heart-outline`, `star-outline`
- **Sharp**: `home-sharp`, `heart-sharp`, `star-sharp`

The complete icon list is available in `docs/api/icons.json`.

### Icon Component Usage

```fsharp
// Basic icon usage
Ion.icon { name "home" }

// With size and color
Ion.icon {
    name "heart"
    size Large
    color Danger
}

// Custom SVG source
Ion.icon { src "/assets/my-icon.svg" }

// Accessibility - decorative icons should be hidden
Ion.icon {
    name "heart"
    ariaHidden true
}

// Accessibility - interactive icons need labels
Ion.icon {
    name "heart"
    ariaLabel "Add to favorites"
}

// Platform-specific icons
Ion.icon {
    ios "heart-outline"    // iOS gets outline
    md "heart"             // Android gets filled
}
```

### Type-Safe Icon Names (Generated)

Rather than using raw strings, we generate a type-safe `Ionicon` module from `icons.json`:

```fsharp
// Generated module provides autocomplete and compile-time checking
Ion.icon { name Ionicon.Home }
Ion.icon { name Ionicon.HomeOutline }
Ion.icon { name Ionicon.HomeSharp }

// Instead of error-prone strings
Ion.icon { name "hoem" }  // Typo would compile but fail at runtime
```

### Code Generation Script

Icons are generated from `docs/api/icons.json` using a build script:

```fsharp
// scripts/GenerateIcons.fsx
// Run with: dotnet fsi scripts/GenerateIcons.fsx

open System
open System.IO
open System.Text.Json

type IconEntry = { name: string; tags: string[] }
type IconsFile = { icons: IconEntry[] }

let toFSharpName (name: string) =
    name.Split('-')
    |> Array.map (fun s ->
        if s.Length > 0 then
            Char.ToUpper(s.[0]).ToString() + s.Substring(1)
        else s)
    |> String.concat ""

let generateIcons () =
    let json = File.ReadAllText("docs/api/icons.json")
    let icons = JsonSerializer.Deserialize<IconsFile>(json)

    let sb = System.Text.StringBuilder()
    sb.AppendLine("// Auto-generated from docs/api/icons.json") |> ignore
    sb.AppendLine("// Do not edit manually - run: dotnet fsi scripts/GenerateIcons.fsx") |> ignore
    sb.AppendLine("") |> ignore
    sb.AppendLine("namespace TakinProfit.Fable.Solid.Ionic") |> ignore
    sb.AppendLine("") |> ignore
    sb.AppendLine("[<RequireQualifiedAccess>]") |> ignore
    sb.AppendLine("module Ionicon =") |> ignore

    for icon in icons.icons do
        let fsharpName = toFSharpName icon.name
        sb.AppendLine($"    [<Literal>]") |> ignore
        sb.AppendLine($"    let {fsharpName} = \"{icon.name}\"") |> ignore

    File.WriteAllText("src/TakinProfit.Fable.Solid.Ionic/Ionicons.g.fs", sb.ToString())
    printfn $"Generated {icons.icons.Length} icon constants"

generateIcons()
```

### Generated Output Example

```fsharp
// Auto-generated from docs/api/icons.json
// Do not edit manually - run: dotnet fsi scripts/GenerateIcons.fsx

namespace TakinProfit.Fable.Solid.Ionic

[<RequireQualifiedAccess>]
module Ionicon =
    [<Literal>]
    let Accessibility = "accessibility"
    [<Literal>]
    let AccessibilityOutline = "accessibility-outline"
    [<Literal>]
    let AccessibilitySharp = "accessibility-sharp"
    [<Literal>]
    let Add = "add"
    [<Literal>]
    let AddCircle = "add-circle"
    [<Literal>]
    let AddCircleOutline = "add-circle-outline"
    // ... 1,351 more icons
    [<Literal>]
    let Woman = "woman"
    [<Literal>]
    let WomanOutline = "woman-outline"
    [<Literal>]
    let WomanSharp = "woman-sharp"
```

### Icon Categories (from tags)

The `icons.json` file includes tags for categorization:

| Category | Example Icons |
|----------|---------------|
| Navigation | `arrow-back`, `arrow-forward`, `chevron-down`, `menu` |
| Media | `play`, `pause`, `volume-high`, `camera` |
| Communication | `mail`, `chatbubble`, `call`, `notifications` |
| Commerce | `cart`, `card`, `cash`, `wallet` |
| Social | `share`, `heart`, `thumbs-up`, `people` |
| Files | `document`, `folder`, `cloud`, `download` |
| UI | `close`, `checkmark`, `add`, `remove`, `search` |

### Implementation Phase

Icon generation is part of **Phase 1: Foundation**:

- [ ] Create `scripts/GenerateIcons.fsx` script
- [ ] Add generation to build process
- [ ] Generate `Ionicons.g.fs` with all 1,357 icons
- [ ] Add `Ion.icon` builder with `name`, `src`, `size`, `color`, `ios`, `md` attributes

---

## Type System

### Core Enums

```fsharp
/// Ionic color palette
[<StringEnum>]
type IonColor =
    | Primary
    | Secondary
    | Tertiary
    | Success
    | Warning
    | Danger
    | Light
    | Medium
    | Dark

/// Platform mode
[<StringEnum>]
type IonMode =
    | [<CompiledName("ios")>] Ios
    | [<CompiledName("md")>] Md

/// Button/Input fill style
[<StringEnum>]
type IonFill =
    | Clear
    | Outline
    | Solid
    | Default

/// Component size
[<StringEnum>]
type IonSize =
    | Small
    | Default
    | Large

/// Slot positions
[<StringEnum>]
type IonSlot =
    | Start
    | End
    | Primary
    | Secondary
    | [<CompiledName("icon-only")>] IconOnly

/// Label placement for form components
[<StringEnum>]
type LabelPlacement =
    | Fixed
    | Floating
    | Stacked
    | Start
    | End

/// Input types
[<StringEnum>]
type InputType =
    | Text
    | Password
    | Email
    | Number
    | Search
    | Tel
    | Url
    | Date
    | Time
    | [<CompiledName("datetime-local")>] DatetimeLocal

/// Spinner variants
[<StringEnum>]
type SpinnerName =
    | Bubbles
    | Circles
    | Circular
    | Crescent
    | Dots
    | Lines
    | [<CompiledName("lines-small")>] LinesSmall
    | [<CompiledName("lines-sharp")>] LinesSharp
    | [<CompiledName("lines-sharp-small")>] LinesSharpSmall

/// Button expand options
[<StringEnum>]
type ButtonExpand =
    | Block
    | Full

/// Button shape
[<StringEnum>]
type ButtonShape =
    | Round

/// Router navigation direction (for transitions)
[<StringEnum>]
type RouterDirection =
    | Forward
    | Back
    | Root

/// Toast position
[<StringEnum>]
type ToastPosition =
    | Top
    | Bottom
    | Middle

/// Modal handle behavior
[<StringEnum>]
type HandleBehavior =
    | None
    | Cycle

/// Select interface type
[<StringEnum>]
type SelectInterface =
    | Alert
    | [<CompiledName("action-sheet")>] ActionSheet
    | Popover
    | Modal
```

### Event Types

Each Ionic event has a strongly-typed detail interface:

```fsharp
/// Generic change event detail
type ChangeEventDetail<'T> = {
    value: 'T
}

/// Input-specific event detail
type InputEventDetail = {
    value: string option
    event: Event option
}

/// Input change event detail
type InputChangeEventDetail = {
    value: string option
}

/// Select change event detail
type SelectChangeEventDetail<'T> = {
    value: 'T
}

/// Checkbox change event detail
type CheckboxChangeEventDetail = {
    value: string option
    checked: bool
}

/// Toggle change event detail
type ToggleChangeEventDetail = {
    value: string option
    checked: bool
}

/// Range change event detail
type RangeChangeEventDetail = {
    value: float
}

/// Range knob move event detail
type RangeKnobMoveEventDetail = {
    value: float
}

/// Datetime change event detail
type DatetimeChangeEventDetail = {
    value: string option
}

/// Searchbar change event detail
type SearchbarChangeEventDetail = {
    value: string option
}

/// Segment change event detail
type SegmentChangeEventDetail = {
    value: string option
}

/// Reorder event detail
type ReorderEventDetail = {
    from: int
    to': int
    complete: obj array -> obj array
}

/// Infinite scroll event
type InfiniteScrollEventDetail = {
    complete: unit -> unit
}

/// Refresher event detail
type RefresherEventDetail = {
    complete: unit -> unit
}

/// Modal dismiss event detail
type OverlayDismissEventDetail<'T> = {
    data: 'T option
    role: string option
}

/// Router event detail
type RouterEventDetail = {
    from: string option
    redirectedFrom: string option
    to': string
}

/// Accordion group change event detail
type AccordionGroupChangeEventDetail = {
    value: string option  // or string array for multiple
}

/// Scroll event detail
type ScrollEventDetail = {
    scrollTop: float
    scrollLeft: float
    velocityX: float
    velocityY: float
}
```

### Custom Event Wrappers

```fsharp
/// Typed Ionic custom event
type IonEvent<'Detail> = {
    detail: 'Detail
    target: Browser.Types.HTMLElement
}

/// Strongly typed event handlers
type IonInputEvent = IonEvent<InputEventDetail>
type IonChangeEvent<'T> = IonEvent<ChangeEventDetail<'T>>
type IonSelectEvent<'T> = IonEvent<SelectChangeEventDetail<'T>>
type IonCheckboxEvent = IonEvent<CheckboxChangeEventDetail>
type IonToggleEvent = IonEvent<ToggleChangeEventDetail>
type IonRangeEvent = IonEvent<RangeChangeEventDetail>
type IonSearchbarEvent = IonEvent<SearchbarChangeEventDetail>
type IonScrollEvent = IonEvent<ScrollEventDetail>
type IonDismissEvent<'T> = IonEvent<OverlayDismissEventDetail<'T>>
```

### Component Method Interfaces

```fsharp
/// Modal element interface
type IonModalElement = {
    present: unit -> JS.Promise<unit>
    dismiss: obj option -> string option -> JS.Promise<bool>
    getCurrentBreakpoint: unit -> JS.Promise<float option>
    setCurrentBreakpoint: float -> JS.Promise<unit>
}

/// Toast element interface
type IonToastElement = {
    present: unit -> JS.Promise<unit>
    dismiss: obj option -> string option -> JS.Promise<bool>
}

/// Alert element interface
type IonAlertElement = {
    present: unit -> JS.Promise<unit>
    dismiss: obj option -> string option -> JS.Promise<bool>
}

/// Input element interface
type IonInputElement = {
    setFocus: unit -> JS.Promise<unit>
    getInputElement: unit -> JS.Promise<Browser.Types.HTMLInputElement>
}

/// Content element interface
type IonContentElement = {
    scrollToTop: int -> JS.Promise<unit>
    scrollToBottom: int -> JS.Promise<unit>
    scrollToPoint: float option -> float option -> int -> JS.Promise<unit>
    scrollByPoint: float -> float -> int -> JS.Promise<unit>
    getScrollElement: unit -> JS.Promise<Browser.Types.HTMLElement>
}

/// Infinite scroll element interface
type IonInfiniteScrollElement = {
    complete: unit -> JS.Promise<unit>
}

/// Refresher element interface
type IonRefresherElement = {
    complete: unit -> JS.Promise<unit>
    cancel: unit -> JS.Promise<unit>
}

/// Item sliding element interface
type IonItemSlidingElement = {
    close: unit -> JS.Promise<unit>
    closeOpened: unit -> JS.Promise<bool>
    getOpenAmount: unit -> JS.Promise<float>
    getSlidingRatio: unit -> JS.Promise<float>
    open': string option -> JS.Promise<unit>
}

/// Accordion group element interface
type IonAccordionGroupElement = {
    requestAccordionToggle: string -> bool -> JS.Promise<unit>
}
```

### Alert/Toast Button Configuration

```fsharp
/// Alert button configuration
type AlertButton = {
    text: string
    role: string option
    cssClass: string option
    handler: (unit -> bool) option
}

module AlertButton =
    let cancel text = { text = text; role = Some "cancel"; cssClass = None; handler = None }
    let confirm text handler = { text = text; role = None; cssClass = None; handler = Some handler }
    let destructive text handler = { text = text; role = Some "destructive"; cssClass = Some "ion-color-danger"; handler = Some handler }

/// Alert input configuration
type AlertInput = {
    type': string
    name: string
    placeholder: string option
    value: string option
    label: string option
}

/// Toast button configuration
type ToastButton = {
    text: string option
    icon: string option
    side: string option  // "start" | "end"
    role: string option  // "cancel" | custom
    handler: (unit -> bool) option
}
```

---

## Architecture

### Module Structure

```
src/
├── TakinProfit.Fable.Solid.Ionic/
│   ├── Core.fs                 # Initialization, CSS imports, utilities
│   ├── Types.fs                # All type definitions (enums, events, interfaces)
│   ├── Attributes.fs           # Attribute builder helpers and operations
│   ├── Builder.fs              # Base CE infrastructure
│   │
│   ├── Components/
│   │   ├── App.fs              # ion-app, ion-content, ion-page
│   │   ├── Navigation.fs       # ion-header, ion-footer, ion-toolbar, ion-title, etc.
│   │   ├── Buttons.fs          # ion-button, ion-buttons, ion-fab, ion-fab-button, etc.
│   │   ├── Cards.fs            # ion-card and related
│   │   ├── Lists.fs            # ion-list, ion-item, ion-label, etc.
│   │   ├── Forms.fs            # ion-input, ion-select, ion-checkbox, ion-toggle, etc.
│   │   ├── Overlays.fs         # ion-modal, ion-alert, ion-toast, ion-popover, etc.
│   │   ├── Progress.fs         # ion-spinner, ion-progress-bar, ion-skeleton-text
│   │   ├── Media.fs            # ion-img, ion-avatar, ion-thumbnail, ion-icon
│   │   ├── Layout.fs           # ion-grid, ion-row, ion-col, ion-split-pane
│   │   ├── Tabs.fs             # ion-tabs, ion-tab-bar, ion-tab-button
│   │   ├── Router.fs           # ion-router, ion-route, ion-route-redirect, ion-router-outlet, ion-router-link
│   │   └── Misc.fs             # Remaining components
│   │
│   ├── Controllers.fs          # Programmatic overlay APIs
│   ├── Solid.fs                # Solid.js integration (For, Show, Switch, signals)
│   └── Ion.fs                  # Main Ion module re-exporting all builders
│
└── TakinProfit.Fable.Solid.Ionic.Icons/
    └── Icons.fs                # Optional: Type-safe Ionicon names
```

### Computation Expression Builder Pattern

The CE pattern uses an accumulator record to collect attributes and children:

```fsharp
/// Accumulated builder state
type BuilderState = {
    Attrs: ResizeArray<string * obj>
    Children: ResizeArray<JSX.Element>
}

module BuilderState =
    let empty () = {
        Attrs = ResizeArray()
        Children = ResizeArray()
    }

/// Base builder for all Ionic components
[<AbstractClass>]
type IonBuilder<'T>(tagName: string) =

    member _.Zero() = BuilderState.empty()

    member _.Yield(state: BuilderState) = state

    /// Yield text content
    member _.Yield(text: string) =
        let state = BuilderState.empty()
        state.Children.Add(Solid.textNode text)
        state

    /// Yield child element
    member _.Yield(child: JSX.Element) =
        let state = BuilderState.empty()
        state.Children.Add(child)
        state

    /// Yield signal-derived text
    member _.Yield(accessor: unit -> string) =
        let state = BuilderState.empty()
        state.Children.Add(Solid.textNode (accessor()))
        state

    /// Combine states
    member _.Combine(state1: BuilderState, state2: BuilderState) =
        for attr in state1.Attrs do state2.Attrs.Add(attr)
        for child in state1.Children do state2.Children.Add(child)
        state2

    member _.Delay(f: unit -> BuilderState) = f()

    /// Build the final JSX element
    member _.Run(state: BuilderState) =
        Solid.createElement tagName (state.Attrs |> Seq.toList) (state.Children |> Seq.toList)

/// Button-specific builder with button attributes
type IonButtonBuilder() =
    inherit IonBuilder<IonButtonBuilder>("ion-button")

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, c: IonColor) =
        state.Attrs.Add("color", c.ToString().ToLowerInvariant())
        state

    /// Reactive color (re-evaluates on signal change)
    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", fun () -> (accessor()).ToString().ToLowerInvariant())
        state

    [<CustomOperation("fill")>]
    member _.Fill(state: BuilderState, f: IonFill) =
        state.Attrs.Add("fill", f.ToString().ToLowerInvariant())
        state

    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, s: IonSize) =
        state.Attrs.Add("size", s.ToString().ToLowerInvariant())
        state

    [<CustomOperation("expand")>]
    member _.Expand(state: BuilderState, e: ButtonExpand) =
        state.Attrs.Add("expand", e.ToString().ToLowerInvariant())
        state

    [<CustomOperation("shape")>]
    member _.Shape(state: BuilderState, s: ButtonShape) =
        state.Attrs.Add("shape", s.ToString().ToLowerInvariant())
        state

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, d: bool) =
        state.Attrs.Add("disabled", d)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", accessor)
        state

    [<CustomOperation("onClick")>]
    member _.OnClick(state: BuilderState, handler: Browser.Types.MouseEvent -> unit) =
        state.Attrs.Add("onClick", handler)
        state

    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, t: string) =
        state.Attrs.Add("type", t)
        state

    [<CustomOperation("href")>]
    member _.Href(state: BuilderState, h: string) =
        state.Attrs.Add("href", h)
        state

    [<CustomOperation("routerDirection")>]
    member _.RouterDirection(state: BuilderState, d: RouterDirection) =
        state.Attrs.Add("router-direction", d.ToString().ToLowerInvariant())
        state
```

### Slot Handling

Slots are handled via a dedicated slot operation that wraps children:

```fsharp
[<CustomOperation("slot")>]
member _.Slot(state: BuilderState, slot: IonSlot) =
    // Mark the last child with slot attribute, or set for next child
    state.Attrs.Add("slot", slot.ToString().ToLowerInvariant())
    state

// Alternative: Explicit slot wrapper
module Slot =
    let start content =
        Solid.createElement "span" [("slot", "start")] [content]
    let end' content =
        Solid.createElement "span" [("slot", "end")] [content]
```

Usage:

```fsharp
Ion.item {
    Ion.avatar {
        slot Start  // This avatar goes in the start slot
        Ion.img { src "/avatar.png" }
    }
    Ion.label { "User Name" }
    Ion.icon {
        slot End
        name "chevron-forward"
    }
}
```

---

## Initialization & CSS

### Setup

```fsharp
module TakinProfit.Fable.Solid.Ionic.Core

open Fable.Core
open Fable.Core.JsInterop

/// Initialize Ionic (call once at app startup)
[<Import("initialize", "@ionic/core")>]
let initialize: unit -> unit = jsNative

/// Import Ionic CSS (side-effect import)
[<ImportSideEffects("@ionic/core/css/ionic.bundle.css")>]
let importCss: unit = ()

/// Import Ionicons
[<ImportSideEffects("ionicons/icons")>]
let importIonicons: unit = ()

/// App entry point helper
let startApp (root: Browser.Types.Element) (app: unit -> JSX.Element) =
    importCss
    importIonicons
    initialize()
    Solid.render app root
```

### HTML Entry Point

```html
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8" />
    <meta name="viewport" content="viewport-fit=cover, width=device-width, initial-scale=1.0, minimum-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <meta name="color-scheme" content="light dark" />
    <title>Ionic F# App</title>
    <script type="module" src="./App.fs.js"></script>
</head>
<body></body>
</html>
```

---

## Component Categories

### Category 1: Simple Components (No Children)

Components that only accept attributes:

| Component | Builder | Key Attributes |
|-----------|---------|----------------|
| ion-badge | `Ion.badge` | color |
| ion-icon | `Ion.icon` | name, src, size, color |
| ion-spinner | `Ion.spinner` | name, color, duration |
| ion-progress-bar | `Ion.progressBar` | value, buffer, type', color |
| ion-skeleton-text | `Ion.skeletonText` | animated |
| ion-ripple-effect | `Ion.rippleEffect` | type' |
| ion-img | `Ion.img` | src, alt |
| ion-thumbnail | `Ion.thumbnail` | (container only) |
| ion-avatar | `Ion.avatar` | (container only) |
| ion-backdrop | `Ion.backdrop` | visible, tappable, stopPropagation |

### Category 2: Container Components

Components that wrap children:

| Component | Builder | Key Attributes |
|-----------|---------|----------------|
| ion-app | `Ion.app` | mode |
| ion-content | `Ion.content` | padding, fullscreen, scrollX, scrollY, scrollEvents |
| ion-header | `Ion.header` | collapse, translucent |
| ion-footer | `Ion.footer` | collapse, translucent |
| ion-toolbar | `Ion.toolbar` | color, mode |
| ion-buttons | `Ion.buttons` | slot, collapse |
| ion-title | `Ion.title` | size |
| ion-card | `Ion.card` | button, disabled, href, mode |
| ion-card-header | `Ion.cardHeader` | translucent |
| ion-card-title | `Ion.cardTitle` | - |
| ion-card-subtitle | `Ion.cardSubtitle` | - |
| ion-card-content | `Ion.cardContent` | - |
| ion-list | `Ion.list` | inset, lines, mode |
| ion-list-header | `Ion.listHeader` | lines |
| ion-item | `Ion.item` | button, detail, disabled, href, lines, routerDirection |
| ion-item-group | `Ion.itemGroup` | - |
| ion-item-divider | `Ion.itemDivider` | color, sticky |
| ion-label | `Ion.label` | position, color |
| ion-note | `Ion.note` | color |
| ion-text | `Ion.text` | color |
| ion-chip | `Ion.chip` | color, disabled, outline |
| ion-grid | `Ion.grid` | fixed |
| ion-row | `Ion.row` | - |
| ion-col | `Ion.col` | size, sizeSm, sizeMd, sizeLg, sizeXl, offset, push, pull |

### Category 3: Interactive Components

Components with events and two-way binding:

| Component | Builder | Key Events |
|-----------|---------|------------|
| ion-button | `Ion.button` | onClick |
| ion-back-button | `Ion.backButton` | - |
| ion-menu-button | `Ion.menuButton` | - |
| ion-fab-button | `Ion.fabButton` | onClick |
| ion-input | `Ion.input` | onIonInput, onIonChange, onIonBlur, onIonFocus |
| ion-textarea | `Ion.textarea` | onIonInput, onIonChange, onIonBlur, onIonFocus |
| ion-select | `Ion.select` | onIonChange, onIonCancel, onIonDismiss |
| ion-checkbox | `Ion.checkbox` | onIonChange |
| ion-toggle | `Ion.toggle` | onIonChange |
| ion-radio | `Ion.radio` | onIonFocus, onIonBlur |
| ion-radio-group | `Ion.radioGroup` | onIonChange |
| ion-range | `Ion.range` | onIonChange, onIonInput, onIonKnobMoveStart, onIonKnobMoveEnd |
| ion-searchbar | `Ion.searchbar` | onIonInput, onIonChange, onIonClear, onIonCancel |
| ion-segment | `Ion.segment` | onIonChange |
| ion-segment-button | `Ion.segmentButton` | - |
| ion-datetime | `Ion.datetime` | onIonChange, onIonCancel, onIonFocus, onIonBlur |
| ion-accordion-group | `Ion.accordionGroup` | onIonChange |

### Category 4: Overlay Components

Components that present as overlays with lifecycle events:

| Component | Builder | Key Properties |
|-----------|---------|----------------|
| ion-modal | `Ion.modal` | isOpen, trigger, canDismiss, breakpoints, initialBreakpoint |
| ion-alert | `Ion.alert` | isOpen, trigger, header, message, buttons, inputs |
| ion-toast | `Ion.toast` | isOpen, trigger, message, duration, position, buttons |
| ion-popover | `Ion.popover` | isOpen, trigger, triggerAction, dismissOnSelect |
| ion-action-sheet | `Ion.actionSheet` | isOpen, trigger, header, buttons |
| ion-loading | `Ion.loading` | isOpen, message, duration, spinner |
| ion-picker | `Ion.picker` | isOpen, columns |

All overlays share these events:
- `onDidPresent` / `onWillPresent`
- `onDidDismiss` / `onWillDismiss`

### Category 5: Gesture Components

Components with swipe/drag interactions:

| Component | Builder | Key Events |
|-----------|---------|------------|
| ion-refresher | `Ion.refresher` | onIonRefresh, onIonPull, onIonStart |
| ion-refresher-content | `Ion.refresherContent` | pullingIcon, pullingText, refreshingSpinner, refreshingText |
| ion-infinite-scroll | `Ion.infiniteScroll` | onIonInfinite, threshold, position, disabled |
| ion-infinite-scroll-content | `Ion.infiniteScrollContent` | loadingSpinner, loadingText |
| ion-reorder-group | `Ion.reorderGroup` | onIonItemReorder, disabled |
| ion-reorder | `Ion.reorder` | - |
| ion-item-sliding | `Ion.itemSliding` | onIonDrag |
| ion-item-options | `Ion.itemOptions` | side |
| ion-item-option | `Ion.itemOption` | color, expandable, onClick |

### Category 6: Navigation Components

**Router Components**

| Component | Builder | Key Properties |
|-----------|---------|----------------|
| ion-router | `Ion.router` | useHash, onIonRouteWillChange, onIonRouteDidChange |
| ion-route | `Ion.route` | url, component, beforeEnter, beforeLeave |
| ion-route-redirect | `Ion.routeRedirect` | from, to' |
| ion-router-outlet | `Ion.routerOutlet` | animated, animation, mode |
| ion-router-link | `Ion.routerLink` | href, routerDirection, routerAnimation |

**Tab Components**

| Component | Builder | Key Properties |
|-----------|---------|----------------|
| ion-tabs | `Ion.tabs` | - |
| ion-tab-bar | `Ion.tabBar` | slot, selectedTab, translucent |
| ion-tab-button | `Ion.tabButton` | tab, href, disabled, selected |
| ion-tab | `Ion.tab` | tab |

**Stack Navigation**

| Component | Builder | Key Properties |
|-----------|---------|----------------|
| ion-nav | `Ion.nav` | root, swipeGesture |
| ion-nav-link | `Ion.navLink` | component, routerDirection |

**Menu Components**

| Component | Builder | Key Properties |
|-----------|---------|----------------|
| ion-menu | `Ion.menu` | contentId, menuId, side, type', disabled |
| ion-menu-toggle | `Ion.menuToggle` | menu, autoHide |
| ion-split-pane | `Ion.splitPane` | contentId, when', disabled |

### Category 7: Structural Components

| Component | Builder | Notes |
|-----------|---------|-------|
| ion-accordion | `Ion.accordion` | Use with accordion-group |
| ion-accordion-group | `Ion.accordionGroup` | Container for accordions |
| ion-breadcrumb | `Ion.breadcrumb` | Individual breadcrumb item |
| ion-breadcrumbs | `Ion.breadcrumbs` | Container for breadcrumbs |
| ion-fab | `Ion.fab` | FAB container with positioning |
| ion-fab-list | `Ion.fabList` | Secondary FAB buttons |
| ion-select-option | `Ion.selectOption` | Option within ion-select |
| ion-segment-content | `Ion.segmentContent` | Content area for segment |
| ion-segment-view | `Ion.segmentView` | View container for segment |

---

## Solid.js Integration Module

The Solid module provides F# wrappers for Solid.js primitives:

```fsharp
module TakinProfit.Fable.Solid.Ionic.Solid

open Fable.Core
open Fable.Core.JsInterop

// Re-export from Fable.Solid
type Signal<'T> = unit -> 'T
type Setter<'T> = 'T -> unit

/// Create a reactive signal
[<Import("createSignal", "solid-js")>]
let createSignal<'T> (initial: 'T): Signal<'T> * Setter<'T> = jsNative

/// Create a memoized computation
[<Import("createMemo", "solid-js")>]
let createMemo<'T> (fn: unit -> 'T): Signal<'T> = jsNative

/// Create a side effect
[<Import("createEffect", "solid-js")>]
let createEffect (fn: unit -> unit): unit = jsNative

/// Create a resource (async data)
[<Import("createResource", "solid-js")>]
let createResource<'T, 'S>
    (source: Signal<'S>)
    (fetcher: 'S -> JS.Promise<'T>): Resource<'T> = jsNative

/// Render to DOM
[<Import("render", "solid-js/web")>]
let render (app: unit -> JSX.Element) (root: Browser.Types.Element): unit = jsNative

// Control flow components

/// For - iterate over a list reactively
let For<'T> (items: Signal<'T seq>) (renderFn: 'T -> Signal<int> -> JSX.Element) =
    Fable.Solid.For items renderFn

/// Show - conditional rendering
let Show (condition: Signal<bool>) (content: JSX.Element) =
    Fable.Solid.Show condition content

/// Show with fallback
let ShowWithFallback (condition: Signal<bool>) (fallback: JSX.Element) (content: JSX.Element) =
    Fable.Solid.Show condition content fallback

/// Switch for multiple conditions
type SwitchBuilder() =
    member _.Zero() = []
    member _.Yield(case: JSX.Element) = [case]
    member _.Combine(a, b) = a @ b
    member _.Delay(f) = f()
    member _.Run(cases) = Fable.Solid.Switch cases

/// Match case within Switch
let Match (condition: Signal<bool>) (content: JSX.Element) =
    Fable.Solid.Match condition content

/// Builders
let Switch' = SwitchBuilder()

/// Portal - render outside component tree
[<Import("Portal", "solid-js/web")>]
let Portal: obj = jsNative

/// Suspense - async loading states
[<Import("Suspense", "solid-js")>]
let Suspense (fallback: JSX.Element) (children: JSX.Element) = jsNative

/// ErrorBoundary - error handling
[<Import("ErrorBoundary", "solid-js")>]
let ErrorBoundary (fallback: exn -> JSX.Element) (children: JSX.Element) = jsNative
```

---

## Testing Strategy

### Unit Tests (Bun Test)

Test CE output correctness using Bun's built-in test runner:

```fsharp
// tests/Button.test.fs
module Tests.Button

open Bun.Test
open TakinProfit.Fable.Solid.Ionic

describe "Ion.button" (fun () ->

    it "generates basic button element" (fun () ->
        let result = Ion.button { "Click" } |> renderToString
        expect(result).toContain("<ion-button>")
        expect(result).toContain("Click")
        expect(result).toContain("</ion-button>")
    )

    it "includes color attribute" (fun () ->
        let result = Ion.button { color Primary; "Click" } |> renderToString
        expect(result).toContain("color=\"primary\"")
    )

    it "includes multiple attributes" (fun () ->
        let result =
            Ion.button {
                color Danger
                fill Outline
                size Large
                expand Block
                "Delete"
            } |> renderToString

        expect(result).toContain("color=\"danger\"")
        expect(result).toContain("fill=\"outline\"")
        expect(result).toContain("size=\"large\"")
        expect(result).toContain("expand=\"block\"")
    )

    it "handles disabled state" (fun () ->
        let result = Ion.button { disabled true; "Disabled" } |> renderToString
        expect(result).toContain("disabled")
    )
)

describe "Ion.input" (fun () ->

    it "generates input with type" (fun () ->
        let result = Ion.input { type' Email; label "Email" } |> renderToString
        expect(result).toContain("type=\"email\"")
        expect(result).toContain("label=\"Email\"")
    )

    it "supports label placement" (fun () ->
        let result = Ion.input { labelPlacement Floating; label "Name" } |> renderToString
        expect(result).toContain("label-placement=\"floating\"")
    )
)
```

Run with: `bun test`

### Integration Tests (Example App)

A comprehensive example app that exercises all components:

```
example/
├── src/
│   ├── App.fs              # Main app entry
│   ├── pages/
│   │   ├── Home.fs
│   │   ├── Components.fs   # Component showcase
│   │   ├── Forms.fs        # Form examples
│   │   ├── Lists.fs        # List/item examples
│   │   ├── Overlays.fs     # Modal/toast/alert examples
│   │   └── Navigation.fs   # Tabs/routing examples
│   └── components/
│       └── Shared.fs       # Shared components
├── index.html
├── package.json
└── tsconfig.json
```

Run with: `cd example && bun run dev`

### E2E Tests (Playwright)

Browser tests for runtime behavior:

```typescript
// tests/e2e/counter.spec.ts
import { test, expect } from '@playwright/test';

test.describe('Counter Component', () => {
    test.beforeEach(async ({ page }) => {
        await page.goto('/counter');
    });

    test('increments count on button click', async ({ page }) => {
        const badge = page.locator('ion-badge');
        await expect(badge).toHaveText('0');

        await page.click('ion-button:has-text("+")');
        await expect(badge).toHaveText('1');
    });

    test('decrements count on button click', async ({ page }) => {
        const badge = page.locator('ion-badge');

        // Increment first
        await page.click('ion-button:has-text("+")');
        await expect(badge).toHaveText('1');

        // Then decrement
        await page.click('ion-button:has-text("-")');
        await expect(badge).toHaveText('0');
    });
});

test.describe('Modal Component', () => {
    test('opens and closes modal', async ({ page }) => {
        await page.goto('/overlays');

        // Modal should be hidden initially
        await expect(page.locator('ion-modal')).not.toBeVisible();

        // Open modal
        await page.click('ion-button:has-text("Open Modal")');
        await expect(page.locator('ion-modal')).toBeVisible();

        // Close modal
        await page.click('ion-button:has-text("Close")');
        await expect(page.locator('ion-modal')).not.toBeVisible();
    });
});

test.describe('Form Validation', () => {
    test('validates email input', async ({ page }) => {
        await page.goto('/forms');

        const emailInput = page.locator('ion-input[type="email"]');
        const submitButton = page.locator('ion-button[type="submit"]');

        // Submit button disabled with empty input
        await expect(submitButton).toBeDisabled();

        // Invalid email shows error
        await emailInput.fill('invalid');
        await emailInput.blur();
        await expect(page.locator('.ion-invalid')).toBeVisible();

        // Valid email enables submit
        await emailInput.fill('valid@email.com');
        await expect(submitButton).toBeEnabled();
    });
});
```

Run with: `bunx playwright test`

---

## Implementation Phases

### Phase 1: Foundation

**Core Infrastructure**
- [ ] Project setup (fsproj, package.json, directory structure)
- [ ] Base `BuilderState` type and helper functions
- [ ] Base `IonBuilder<'T>` abstract class with common operations
- [ ] Solid.js interop (`createElement`, `textNode`, `render`)
- [ ] Type definitions (all enums, event types)
- [ ] CSS/initialization setup (`Core.fs`)
- [ ] Basic test harness with Bun

**Ionicons Code Generation**
- [ ] Create `scripts/GenerateIcons.fsx` script
- [ ] Parse `docs/api/icons.json` (1,357 icons)
- [ ] Generate `Ionicons.g.fs` with type-safe icon constants
- [ ] Add to build process (pre-compile step)

**First Components (prove the pattern works)**
- [ ] `Ion.app`
- [ ] `Ion.content`
- [ ] `Ion.button` (full implementation with all attributes)
- [ ] `Ion.text`
- [ ] `Ion.badge`
- [ ] `Ion.icon` (with generated `Ionicon` module support)

**Solid.js Integration**
- [ ] `Solid.For` wrapper
- [ ] `Solid.Show` wrapper
- [ ] `Solid.Switch'` / `Solid.Match` wrappers
- [ ] Signal/accessor attribute support (`color'`, `disabled'`, etc.)

### Phase 2: Layout & Navigation

**Header/Footer/Toolbar**
- [ ] `Ion.header`
- [ ] `Ion.footer`
- [ ] `Ion.toolbar`
- [ ] `Ion.title`
- [ ] `Ion.buttons`
- [ ] `Ion.backButton`
- [ ] `Ion.menuButton`

**Grid System**
- [ ] `Ion.grid`
- [ ] `Ion.row`
- [ ] `Ion.col`

**Cards**
- [ ] `Ion.card`
- [ ] `Ion.cardHeader`
- [ ] `Ion.cardTitle`
- [ ] `Ion.cardSubtitle`
- [ ] `Ion.cardContent`

### Phase 3: Lists & Items

- [ ] `Ion.list`
- [ ] `Ion.listHeader`
- [ ] `Ion.item`
- [ ] `Ion.itemGroup`
- [ ] `Ion.itemDivider`
- [ ] `Ion.label`
- [ ] `Ion.note`
- [ ] `Ion.avatar`
- [ ] `Ion.thumbnail`
- [ ] `Ion.chip`

**Sliding Items**
- [ ] `Ion.itemSliding`
- [ ] `Ion.itemOptions`
- [ ] `Ion.itemOption`

### Phase 4: Form Components

**Text Inputs**
- [ ] `Ion.input` (all types, validation, helper/error text)
- [ ] `Ion.inputPasswordToggle`
- [ ] `Ion.inputOtp`
- [ ] `Ion.textarea`
- [ ] `Ion.searchbar`

**Selection**
- [ ] `Ion.select`
- [ ] `Ion.selectOption`
- [ ] `Ion.checkbox`
- [ ] `Ion.toggle`
- [ ] `Ion.radio`
- [ ] `Ion.radioGroup`

**Advanced Inputs**
- [ ] `Ion.range`
- [ ] `Ion.datetime`
- [ ] `Ion.datetimeButton`

### Phase 5: Overlays

- [ ] `Ion.modal` (including sheet modal, card modal)
- [ ] `Ion.alert`
- [ ] `Ion.toast`
- [ ] `Ion.popover`
- [ ] `Ion.actionSheet`
- [ ] `Ion.loading`
- [ ] `Ion.picker`
- [ ] `Ion.pickerColumn`
- [ ] `Ion.pickerColumnOption`

**Controller APIs**
- [ ] `IonModal.present` / `dismiss`
- [ ] `IonAlert.present` / `dismiss`
- [ ] `IonToast.present` / `dismiss`
- [ ] `IonLoading.present` / `dismiss`

### Phase 6: Progress & Media

**Progress Indicators**
- [ ] `Ion.spinner`
- [ ] `Ion.progressBar`
- [ ] `Ion.skeletonText`

**Media**
- [ ] `Ion.img`
- [ ] `Ion.avatar`
- [ ] `Ion.thumbnail`

**Gestures**
- [ ] `Ion.refresher`
- [ ] `Ion.refresherContent`
- [ ] `Ion.infiniteScroll`
- [ ] `Ion.infiniteScrollContent`
- [ ] `Ion.reorderGroup`
- [ ] `Ion.reorder`

### Phase 7: Navigation & Tabs

**Tabs**
- [ ] `Ion.tabs`
- [ ] `Ion.tabBar`
- [ ] `Ion.tabButton`
- [ ] `Ion.tab`

**Menu**
- [ ] `Ion.menu`
- [ ] `Ion.menuToggle`
- [ ] `Ion.splitPane`

**Ionic Router**
- [ ] `Ion.router`
- [ ] `Ion.route` (with `beforeEnter`/`beforeLeave` guards)
- [ ] `Ion.routeRedirect`
- [ ] `Ion.routerOutlet`
- [ ] `Ion.routerLink`
- [ ] `IonRouterElement` interface (programmatic navigation)
- [ ] `NavigationHookResult` type and guard helpers

**Stack Navigation**
- [ ] `Ion.nav`
- [ ] `Ion.navLink`

### Phase 8: Remaining Components

**Accordion**
- [ ] `Ion.accordion`
- [ ] `Ion.accordionGroup`

**Breadcrumbs**
- [ ] `Ion.breadcrumb`
- [ ] `Ion.breadcrumbs`

**FAB**
- [ ] `Ion.fab`
- [ ] `Ion.fabButton`
- [ ] `Ion.fabList`

**Segment**
- [ ] `Ion.segment`
- [ ] `Ion.segmentButton`
- [ ] `Ion.segmentContent`
- [ ] `Ion.segmentView`

**Miscellaneous**
- [ ] `Ion.backdrop`
- [ ] `Ion.rippleEffect`

### Phase 9: Polish & Release

- [ ] Complete example app with all components
- [ ] API documentation (XML docs)
- [ ] README with getting started guide
- [ ] Playwright E2E test suite
- [ ] Performance optimization (tree-shaking verification)
- [ ] NuGet package configuration
- [ ] NPM peer dependency documentation
- [ ] CI/CD pipeline setup

---

## Dependencies

### F# / NuGet

```xml
<PackageReference Include="Fable.Core" Version="4.*" />
<PackageReference Include="Fable.Browser.Dom" Version="2.*" />
<PackageReference Include="Fable.Solid" Version="1.0.0-beta-004" />
```

### JavaScript / NPM (Consumer App)

```json
{
  "dependencies": {
    "@ionic/core": "^8.4.0",
    "ionicons": "^7.4.0",
    "solid-js": "^1.9.0"
  },
  "devDependencies": {
    "typescript": "^5.0.0"
  }
}
```

---

## Open Design Decisions

### 1. Ionicon Type Safety

**Option A: String-based (Current Plan)**
```fsharp
Ion.icon { name "home-outline" }
```
Pros: Simple, matches Ionic API
Cons: No compile-time checking

**Option B: Generated DU**
```fsharp
Ion.icon { name Ionicons.HomeOutline }
```
Pros: Type-safe, autocomplete
Cons: Large generated file (~1200 icons), must regenerate for updates

**Recommendation**: Start with Option A, provide Option B as separate package `TakinProfit.Fable.Solid.Ionic.Icons`

### 2. CSS Variable Helpers

Should we provide helpers for Ionic CSS custom properties?

```fsharp
// Potential API
Ion.button {
    style [
        IonCss.color "#ff0000"
        IonCss.background "#ffffff"
        IonCss.borderRadius "8px"
    ]
}
```

**Recommendation**: Defer to future version. Users can use standard style attribute.

### 3. Component Method Access

How to access imperative methods like `modal.present()`?

**Option A: Ref-based**
```fsharp
let modalRef = Solid.createRef<IonModalElement>()

Ion.modal {
    ref modalRef
    // ...
}

// Later
modalRef.Value.present() |> ignore
```

**Option B: Controller functions (parallel API)**
```fsharp
IonModal.present {
    header "Modal Title"
    content (fun dismiss ->
        Ion.button { onClick (fun _ -> dismiss()); "Close" }
    )
}
```

**Recommendation**: Support both. Ref-based for inline modals, Controller for programmatic.

---

## References

- [Ionic Component API Docs](./docs/api/) - Local copy (95 components)
- [Fable.Solid](https://github.com/nicktolhurst/Fable.Solid) - Solid.js bindings for Fable
- [Solid.js Documentation](https://www.solidjs.com/docs/latest)
- [Ionic Framework](https://ionicframework.com/docs/components)
- [Ionic Router Documentation](https://ionicframework.com/docs/api/router) - Navigation for vanilla/Stencil
- [Ionicons](https://ionic.io/ionicons)
- [Fun.Blazor](https://slaveoftime.github.io/Fun.Blazor.Docs/) - CE pattern inspiration
