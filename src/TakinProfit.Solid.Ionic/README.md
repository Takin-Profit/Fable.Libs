# TakinProfit.Solid.Ionic

Fable bindings for [Ionic Framework](https://ionicframework.com/) - a complete mobile UI toolkit with 95 fully-typed components.

## Installation

```bash
# Install the NuGet package
dotnet add package TakinProfit.Solid.Ionic

# Use Femto to install npm dependencies
femto --resolve
```

Or manually:
```bash
npm install @ionic/core ionicons
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Ionic

let App () =
    Ion.app () {
        Ion.header () {
            Ion.toolbar () {
                Ion.title () { "My App" }
            }
        }
        Ion.content () {
            Ion.button (color = IonColor.Primary) {
                "Click Me"
            }
        }
    }
```

## Core Components

### App Structure

```fsharp
Ion.app () {
    Ion.header () {
        Ion.toolbar () {
            Ion.buttons (slot = "start") {
                Ion.menuButton () {}
            }
            Ion.title () { "Page Title" }
            Ion.buttons (slot = "end") {
                Ion.button () { "Save" }
            }
        }
    }
    Ion.content (className = "ion-padding") {
        // page content
    }
    Ion.footer () {
        Ion.toolbar () {
            Ion.title () { "Footer" }
        }
    }
}
```

### Buttons

```fsharp
// Basic button
Ion.button () { "Click Me" }

// With color and fill
Ion.button (color = IonColor.Primary, fill = ButtonFill.Solid) {
    "Primary"
}

// With icon
Ion.button () {
    Ion.icon (icon = Ionicons.add) {}
    "Add Item"
}

// Block button (full width)
Ion.button (expand = ButtonExpand.Block) { "Full Width" }

// With click handler
Ion.button (onClick = fun _ -> setCount(count() + 1)) {
    $"Count: {count()}"
}
```

### Cards

```fsharp
Ion.card () {
    Ion.cardHeader () {
        Ion.cardTitle () { "Card Title" }
        Ion.cardSubtitle () { "Card Subtitle" }
    }
    Ion.cardContent () {
        "This is the card content. It can contain any HTML."
    }
}
```

### Lists

```fsharp
Ion.list () {
    Ion.listHeader () { "My Items" }

    Solid.For(each = items, children = fun item _ ->
        Ion.item () {
            Ion.label () { item.name }
            Ion.checkbox (``checked`` = item.completed) {}
        }
    )
}

// List with avatars
Ion.list () {
    Ion.item () {
        Ion.avatar (slot = "start") {
            Ion.img (src = "/avatar.jpg") {}
        }
        Ion.label () {
            Html.h2 () { "John Doe" }
            Html.p () { "john@example.com" }
        }
    }
}
```

### Forms

```fsharp
Ion.list () {
    Ion.item () {
        Ion.label (position = LabelPosition.Floating) { "Email" }
        Ion.input (``type`` = InputType.Email, value = email()) {}
    }
    Ion.item () {
        Ion.label (position = LabelPosition.Floating) { "Password" }
        Ion.input (``type`` = InputType.Password) {}
    }
    Ion.item () {
        Ion.label () { "Remember me" }
        Ion.toggle () {}
    }
}
```

### Navigation

```fsharp
Ion.tabs () {
    Ion.tabBar (slot = "bottom") {
        Ion.tabButton (tab = "home") {
            Ion.icon (icon = Ionicons.home) {}
            Ion.label () { "Home" }
        }
        Ion.tabButton (tab = "settings") {
            Ion.icon (icon = Ionicons.settings) {}
            Ion.label () { "Settings" }
        }
    }
}
```

### Modals & Overlays

```fsharp
let isOpen, setIsOpen = Solid.createSignal false

Ion.modal (isOpen = isOpen()) {
    Ion.header () {
        Ion.toolbar () {
            Ion.title () { "Modal Title" }
            Ion.buttons (slot = "end") {
                Ion.button (onClick = fun _ -> setIsOpen false) {
                    "Close"
                }
            }
        }
    }
    Ion.content () {
        "Modal content here"
    }
}
```

## Ionicons

Access 1,357 icons via the `Ionicons` module:

```fsharp
Ion.icon (icon = Ionicons.heart) {}
Ion.icon (icon = Ionicons.heartOutline) {}
Ion.icon (icon = Ionicons.add, size = IconSize.Large) {}
Ion.icon (icon = Ionicons.settings, color = IonColor.Primary) {}
```

## Integration with SolidJS

### Conditional Rendering

```fsharp
Solid.Show(``when`` = isLoading, fallback = content) {
    Ion.spinner () {}
}
```

### List Iteration

```fsharp
Ion.list () {
    Solid.For(each = todos, children = fun todo getIndex ->
        Ion.item () {
            Ion.label () { todo.text }
            Ion.note (slot = "end") { $"#{getIndex()}" }
        }
    )
}
```

## License

MIT
