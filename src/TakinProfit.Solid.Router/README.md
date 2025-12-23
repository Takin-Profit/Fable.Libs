# TakinProfit.Solid.Router

Fable bindings for [@solidjs/router](https://github.com/solidjs/solid-router) - SPA routing for SolidJS applications.

## Installation

```bash
# Install the NuGet package
dotnet add package TakinProfit.Solid.Router

# Use Femto to install npm dependencies
femto --resolve
```

Or manually:
```bash
npm install @solidjs/router
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

// Wrap your app with the router
let App () =
    SolidRouter.withRouter (fun () ->
        Html.fragment () {
            SolidRouter.withRoute("/", fun () ->
                Html.div () { "Home" }
            )
            SolidRouter.withRoute("/users/:id", fun () ->
                let params = SolidRouter.useParams<{| id: string |}>()
                Html.div () { $"User: {params.id}" }
            )
        }
    )

Solid.render(App, Browser.Dom.document.getElementById("app"))
```

## Router Components

### Router Setup

```fsharp
// Standard router (uses History API)
SolidRouter.withRouter (fun () ->
    // routes here
)

// Hash-based router (example.com/#/path)
SolidRouter.withHashRouter (fun () ->
    // routes here
)

// Memory router (for testing)
SolidRouter.withMemoryRouter((fun () ->
    // routes here
), initialPath = "/test")
```

### Route Definitions

```fsharp
// Basic route with component function
SolidRouter.withRoute("/about", fun () ->
    Html.div () { "About Page" }
)

// Route with parameters
SolidRouter.withRoute("/users/:id", fun () ->
    let params = SolidRouter.useParams<{| id: string |}>()
    Html.div () { $"User ID: {params.id}" }
)

// Nested routes using Route builder
SolidRouter.Route (path = "/dashboard") {
    Html.div () { "Dashboard" }
}
```

### Navigation Links

```fsharp
// Link component with active styling
SolidRouter.A (href = "/about", activeClass = "is-active") {
    "About Us"
}

// With additional options
SolidRouter.A (
    href = "/settings",
    replace = true,      // Replace history instead of push
    noScroll = true,     // Don't scroll to top
    ``end`` = true       // Match exact path
) {
    "Settings"
}
```

### Programmatic Navigation

```fsharp
// Navigate component (redirects on render)
Solid.Show(``when`` = shouldRedirect) {
    SolidRouter.Navigate (href = "/login")
}
```

## Router Hooks

### useNavigate

```fsharp
let navigate = SolidRouter.useNavigate()

Html.button [
    Ev.onClick (fun _ -> navigate "/dashboard" None)
] { "Go to Dashboard" }
```

### useLocation

```fsharp
let location = SolidRouter.useLocation()

Html.div () { $"Current path: {location.pathname}" }
```

### useParams

```fsharp
// For route "/users/:id"
let params = SolidRouter.useParams<{| id: string |}>()
Html.div () { $"User ID: {params.id}" }
```

### useSearchParams

```fsharp
let searchParams, setSearchParams = SolidRouter.useSearchParams<{| q: string option |}>()

Html.input [
    Attr.value (searchParams.q |> Option.defaultValue "")
    Ev.onInput (fun e -> setSearchParams {| q = Some e.Value |})
] {}
```

### useMatch

```fsharp
let match' = SolidRouter.useMatch (fun () -> "/users/*")

Solid.Show(``when`` = (fun () -> match'().IsSome)) {
    Html.span () { "On users page" }
}
```

### useBeforeLeave

```fsharp
SolidRouter.useBeforeLeave(fun args ->
    if hasUnsavedChanges() then
        args.retry(false)   // Cancel navigation
    else
        args.retry(true)    // Allow navigation
)
```

## Data APIs

### Query (Cached Fetching)

```fsharp
let getUser = SolidRouter.query(fun id -> fetchUser id)

// Use with createAsync
let userData = SolidRouter.createAsync(fun () -> getUser userId)
```

### Actions (Form Submissions)

```fsharp
let saveAction = SolidRouter.action(fun formData -> promise {
    do! saveData formData
    return SolidRouter.redirect "/success"
})

let submit = SolidRouter.useAction saveAction
```

## License

MIT
