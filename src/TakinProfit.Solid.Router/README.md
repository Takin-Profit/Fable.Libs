![Banner](https://assets.solidjs.com/banner?project=Router&type=core)

<div align="center">

[![Version](https://img.shields.io/npm/v/@solidjs/router.svg?style=for-the-badge&color=blue&logo=npm)](https://npmjs.com/package/@solidjs/router)
[![Downloads](https://img.shields.io/npm/dm/@solidjs/router.svg?style=for-the-badge&color=green&logo=npm)](https://npmjs.com/package/@solidjs/router)
[![Stars](https://img.shields.io/github/stars/solidjs/solid-router?style=for-the-badge&color=yellow&logo=github)](https://github.com/solidjs/solid-router)
[![Discord](https://img.shields.io/discord/722131463138705510?label=join&style=for-the-badge&color=5865F2&logo=discord&logoColor=white)](https://discord.com/invite/solidjs)
[![Reddit](https://img.shields.io/reddit/subreddit-subscribers/solidjs?label=join&style=for-the-badge&color=FF4500&logo=reddit&logoColor=white)](https://reddit.com/r/solidjs)

</div>

**Solid Router** brings fine-grained reactivity to route navigation, enabling your single-page application to become multi-paged without full page reloads. Fully integrated into the SolidJS ecosystem.

This package provides idiomatic F# bindings for @solidjs/router.

Explore the official [documentation](https://docs.solidjs.com/solid-router) for detailed guides and examples.

## Installation

```bash
dotnet add package TakinProfit.Solid.Router
femto --resolve
```

## Core Features

- **Multiple Routing Modes**:
  - [History-Based](#router) for standard browser navigation
  - [Hash-Based](#withhashrouter) for URL hash navigation
  - [Memory-Based](#withmemoryrouter) for testing in non-browser environments
- **TypeScript**: Full type safety with F#
- **Declarative**: Define routes as functions or configs
- **Dynamic Parameters**: Flexible URL patterns with parameters and wildcards
- **Reactive Hooks**: Fine-grained access to router state

## Getting Started

### Set Up the Router

Start your application by rendering a router component:

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

Solid.render (fun () ->
    SolidRouter.withRouter (fun () ->
        Html.div () { "App content" }
    )
) Browser.Dom.document.getElementById "app"
```

### Configure Your Routes

Solid Router allows you to configure routes using F# functions:

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let Home () =
    Html.div () { "Welcome Home!" }

let Users () =
    Html.div () { "Users List" }

let App () =
    SolidRouter.withRouter (fun () ->
        Html.fragment () {
            Html.h1 () { "My Site" }

            SolidRouter.withRoute "/" (fun () ->
                Home ()
            )

            SolidRouter.withRoute "/users" (fun () ->
                Users ()
            )
        }
    )

Solid.render (fun () -> App ()) Browser.Dom.document.getElementById "app"
```

### Create Links to Your Routes

Use the `A` component for client-side navigation:

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let App () =
    SolidRouter.withRouter (fun () ->
        Html.nav () {
            Html.a (href = "/", SolidRouter.props.class' "nav-link") { "Home" }
            Html.a (href = "/users", SolidRouter.props.class' "nav-link") { "Users" }
        }

        Html.h1 () { "My Site" }

        SolidRouter.withRoute "/" (fun () ->
            Home ()
        )

        SolidRouter.withRoute "/users" (fun () ->
            Users ()
        )
    )
```

## Dynamic Routes

If you don't know the path ahead of time, you can use dynamic parameters:

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let User () =
    let params = SolidRouter.useParams<{| id: string |}>()

    Html.div () {
        Html.h1 () { sprintf "User %s" params.id }
    }

let App () =
    SolidRouter.withRouter (fun () ->
        SolidRouter.withRoute "/" (fun () ->
            Home ()
        )

        SolidRouter.withRoute "/users/:id" (fun () ->
            User ()
        )
    )
```

## Nested Routes

You can nest routes by using function-based children:

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let Users () =
    Html.div () {
        Html.h2 () { "Users" }

        SolidRouter.withRoute "/" (fun () ->
            Html.p () { "All users" }
        )

        SolidRouter.withRoute "/:id" (fun () ->
            User ()
        )
    }

let App () =
    SolidRouter.withRouter (fun () ->
        Html.nav () {
            Html.a (href = "/") { "Home" }
            Html.a (href = "/users") { "Users" }
        }

        SolidRouter.withRoute "/" (fun () ->
            Home ()
        )

        SolidRouter.withRoute "/users" (fun () ->
            Users ()
        )
    )
```

## Router Components

### withRouter

Root router component - wraps application with routing context.

```fsharp
SolidRouter.withRouter (fun () ->
    // Your app content
)
```

### withHashRouter

Hash-based router for applications that can't use history API. Uses URL hash (#) for navigation.

```fsharp
SolidRouter.withHashRouter (fun () ->
    // Your app content
)
```

### withMemoryRouter

In-memory router for testing - doesn't modify browser URL.

```fsharp
SolidRouter.withMemoryRouter (fun () ->
    // Your app content
), initialPath = "/test"
```

### withRoute

Route definition - renders children when path matches.

```fsharp
SolidRouter.withRoute "/users/:id" (fun () ->
    Html.div () { "User page" }
)
```

### A

Enhanced anchor with SPA navigation and active class styling.

```fsharp
SolidRouter.A (href = "/users", activeClass = "active", inactiveClass = "inactive") {
    "Users"
}
```

### Navigate

Programmatic navigation component - navigates immediately on render.

```fsharp
Solid.Show (``when`` = shouldRedirect) {
    SolidRouter.Navigate (href = "/login")
}
```

## Router Hooks

### useLocation

Returns reactive location object.

```fsharp
let location = SolidRouter.useLocation ()

Html.div () {
    sprintf "Current path: %s" location.pathname
}
```

### useNavigate

Returns function for programmatic navigation.

```fsharp
let navigate = SolidRouter.useNavigate ()

Html.button (Ev.onClick (fun _ ->
    navigate "/dashboard" None
)) {
    "Go to Dashboard"
}
```

### useParams

Returns route parameters from URL.

```fsharp
let params = SolidRouter.useParams<{| id: string |}>()

Html.div () {
    sprintf "User ID: %s" params.id
}
```

### useSearchParams

Returns search query parameters and a setter function.

```fsharp
let searchParams, setSearchParams = SolidRouter.useSearchParams<{| page: string option |}>()

Html.div () {
    sprintf "Page: %s" (searchParams.page |> Option.defaultValue "1")

    Html.button (Ev.onClick (fun _ ->
        setSearchParams {| page = Some ((searchParams.page |> Option.defaultValue "1") |> int |> (+) 1 |> string) |}
    )) {
        "Next Page"
    }
}
```

### useMatch

Returns match information if current path matches provided path.

```fsharp
let match' = SolidRouter.useMatch (fun () -> "/users/*")

Html.div (
    classList = {| active = match'().IsSome |}
) {
    "On users page"
}
```

### useCurrentMatches

Returns all matches for current route.

```fsharp
let matches = SolidRouter.useCurrentMatches ()

let breadcrumbs = Solid.createMemo (fun () ->
    matches() |> Array.map (fun m -> m.route.info.breadcrumb)
)
```

### useIsRouting

Returns signal indicating whether route is in transition.

```fsharp
let isRouting = SolidRouter.useIsRouting ()

Html.div (
    classList = {| "grey-out" = isRouting() |}
) {
    MyAwesomeContent ()
}
```

### useBeforeLeave

Registers callback to intercept navigation.

```fsharp
SolidRouter.useBeforeLeave (fun args ->
    if form.isDirty && not args.defaultPrevented then
        args.preventDefault() |> ignore
        Browser.Dom.window.setTimeout (fun () ->
            if Browser.Dom.window.confirm "Discard unsaved changes?" then
                args.retry true |> ignore
        ) 1000 |> ignore
)
```

### useResolvedPath

Resolves a relative path to an absolute path.

```fsharp
let resolvedPath = SolidRouter.useResolvedPath (fun () -> "../sibling")
```

### usePreloadRoute

Returns function to manually preload a route.

```fsharp
let preload = SolidRouter.usePreloadRoute ()

preload "/users/settings" {| preloadData = true |}
```

## Data APIs

### query

Creates a cached async query function.

```fsharp
let getUser = SolidRouter.query (fun id ->
    promise {
        let! response = Browser.Dom.window.fetch (sprintf "/api/users/%s" id)
        return! response.json()
    }
) "users"
```

### action

Defines a server action for form submissions.

```fsharp
let deleteTodo = SolidRouter.action (fun (formData: FormData) ->
    promise {
        let id = formData.get("id") |> string |> int
        do! api.deleteTodo id
    }
)
```

### createAsync

Creates an async resource for route data loading.

```fsharp
let user = SolidRouter.createAsync (fun () ->
    getUser params.id
)

Html.div () {
    Html.h1 () { user().name }
}
```

### createAsyncStore

Creates an async store for route data loading with deep reactivity.

```fsharp
let todos = SolidRouter.createAsyncStore (fun () ->
    getTodos()
)
```

### useAction

Returns function to invoke an action directly.

```fsharp
let submit = SolidRouter.useAction deleteTodo

submit (box (FormData.create [| "id", "123" |]))
```

### useSubmission / useSubmissions

Returns submission state for optimistic updates.

```fsharp
let submission = SolidRouter.useSubmission deleteTodo

Html.p () {
    if submission().pending then "Saving..." else "Saved"
}
```

### revalidate

Invalidates query caches.

```fsharp
do! SolidRouter.revalidate (Some "users")
```

## Response Helpers

### redirect

Creates a redirect response.

```fsharp
let getUser = SolidRouter.query (fun id ->
    promise {
        let! user = api.getCurrentUser ()
        if not user then
            return SolidRouter.redirect "/login"
        return user
    }
)
```

### reload

Reloads data on current page.

```fsharp
let updateTodo = SolidRouter.action (fun (todo: Todo) ->
    promise {
        do! updateTodo todo.id todo
        return SolidRouter.reload (revalidate = Some getUser.keyFor todo.id)
    }
)
```

### json

Creates a JSON response.

```fsharp
return SolidRouter.json {| message = "Success" |}
```

## Props

### A Component Props

| Prop | Type | Description |
|-------|-------|-------------|
| href | string | The path to navigate to |
| replace | bool | Don't add new entry to browser history |
| noScroll | bool | Turn off default scroll to top behavior |
| activeClass | string | Class to show when link is active |
| inactiveClass | string | Class to show when link is inactive |
| end | bool | Only consider link active when location matches exactly |

### Navigate Component Props

| Prop | Type | Description |
|-------|-------|-------------|
| href | string | The path to navigate to |
| state | obj | Custom state to push to history |

### Route Props

| Prop | Type | Description |
|-------|-------|-------------|
| path | string | Path pattern to match |
| component | JSX.ElementType | Component to render for matched segment |

## Real-World Examples

### Basic Navigation

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let BasicNavigationExample () =
    let Home () =
        Html.div () { "Home Page" }

    let About () =
        Html.div () { "About Page" }

    let App () =
        SolidRouter.withRouter (fun () ->
            Html.nav () {
                SolidRouter.A (href = "/", activeClass = "active") { "Home" }
                SolidRouter.A (href = "/about", activeClass = "active") { "About" }
            }

            SolidRouter.withRoute "/" (fun () ->
                Home ()
            )

            SolidRouter.withRoute "/about" (fun () ->
                About ()
            )
        )

    App ()
```

### Dynamic Route with Params

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let User () =
    let params = SolidRouter.useParams<{| id: string |}>()

    Html.div () {
        Html.h1 () { sprintf "User Profile: %s" params.id }
        Html.p () { "User details here..." }
    }

let App () =
    SolidRouter.withRouter (fun () ->
        SolidRouter.withRoute "/users/:id" (fun () ->
            User ()
        )
    )

    App ()
```

### Query Parameters

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let Search () =
    let searchParams, setSearchParams = SolidRouter.useSearchParams<{| q: string option |}>()

    Html.div () {
        Html.input (
            ``type`` = "text",
            value = (searchParams.q |> Option.defaultValue ""),
            Ev.onInput (fun e ->
                setSearchParams {| q = if e.Value = "" then None else Some e.Value |}
            ),
            placeholder = "Search..."
        ) {}

        Html.p () {
            sprintf "Searching for: %s" (searchParams.q |> Option.defaultValue "nothing")
        }
    }

let App () =
    SolidRouter.withRouter (fun () ->
        SolidRouter.withRoute "/search" (fun () ->
            Search ()
        )
    )

    App ()
```

### Navigation Guard

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let ProtectedRoute () =
    let isAuthenticated = Solid.createSignal false)

    SolidRouter.useBeforeLeave (fun args ->
        if isAuthenticated() |> not then
            args.preventDefault() |> ignore
            args.retry false |> ignore
    )

    Html.div () { "Protected Content" }

let App () =
    SolidRouter.withRouter (fun () ->
        SolidRouter.withRoute "/protected" (fun () ->
            ProtectedRoute ()
        )
    )

    App ()
```

### Programmatic Navigation

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let ProgrammaticNavigationExample () =
    let navigate = SolidRouter.useNavigate ()

    Html.div () {
        Html.button (Ev.onClick (fun _ ->
            navigate "/home" None
        )) {
            "Go Home"
        }

        Html.button (Ev.onClick (fun _ ->
            navigate "/profile" (Some {| state = box "from button" |})
        )) {
            "Go to Profile"
        }

        Html.button (Ev.onClick (fun _ ->
            navigate "/back" None
        )) {
            "Go Back"
        }
    }
```

### Active Link Styling

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let ActiveLinkStylingExample () =
    SolidRouter.withRouter (fun () ->
        Html.nav () {
            SolidRouter.A (
                href = "/",
                activeClass = "nav-link active",
                inactiveClass = "nav-link inactive"
            ) { "Home" }

            SolidRouter.A (
                href = "/users",
                activeClass = "nav-link active",
                inactiveClass = "nav-link inactive",
                end = true
            ) { "Users" }
        }
    )
```

### Lazy Loading Routes

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let Users () =
    Html.div () { "Users List" }

let App () =
    SolidRouter.withRouter (fun () ->
        SolidRouter.withRoute "/" (fun () ->
            Html.div () { "Home" }
        )

        SolidRouter.withRoute "/users" (fun () ->
            Users ()
        )
    )

    App ()
```

### Nested Layouts

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let MainLayout (children: unit -> JSX.Element) =
    Html.div () {
        Html.header () { "Site Header" }
        children ()
        Html.footer () { "Site Footer" }
    }

let App () =
    SolidRouter.withRouter (fun () ->
        MainLayout (fun () ->
            Html.fragment () {
                SolidRouter.withRoute "/" (fun () ->
                    Html.div () { "Home" }
                )

                SolidRouter.withRoute "/users" (fun () ->
                    Html.div () { "Users" }
                )
            }
        )
    )

    App ()
```

### Redirect Component

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let RedirectExample () =
    let shouldRedirect, setShouldRedirect = Solid.createSignal false)

    Html.div () {
        Html.button (Ev.onClick (fun _ -> setShouldRedirect true) {
            "Trigger Redirect"
        }

        Solid.Show (``when`` = (fun () -> shouldRedirect())) {
            SolidRouter.Navigate (href = "/new-location")
        }
    }
```

### Hash Router

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let HashRouterExample () =
    SolidRouter.withHashRouter (fun () ->
        Html.nav () {
            SolidRouter.A (href = "#/") { "Home" }
            SolidRouter.A (href = "#/about") { "About" }
            SolidRouter.A (href = "#/contact") { "Contact" }
        }

        SolidRouter.withRoute "/" (fun () ->
            Html.div () { "Home Page" }
        )

        SolidRouter.withRoute "/about" (fun () ->
            Html.div () { "About Page" }
        )
    )

    HashRouterExample ()
```

### Memory Router (Testing)

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let MemoryRouterExample () =
    let navigate = SolidRouter.useNavigate ()

    Html.div () {
        SolidRouter.withMemoryRouter (fun () ->
            SolidRouter.withRoute "/test" (fun () ->
                Html.div () { "Test Route" }
            )
        ), initialPath = "/test"

        Html.button (Ev.onClick (fun _ ->
            navigate "/test" None
        )) {
            "Go to Test"
        }
    }
```

### Route Data Loading

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let getUser = SolidRouter.query (fun id ->
    promise {
        let! response = Browser.Dom.window.fetch (sprintf "https://api.example.com/users/%s" id)
        return! response.json()
    }
) "users"

let UserProfile () =
    let params = SolidRouter.useParams<{| id: string |}>()
    let user = SolidRouter.createAsync (fun () ->
        getUser params.id
    )

    match user() with
    | null -> Html.div () { "Loading..." }
    | u ->
        Html.div () {
            Html.h1 () { u?["name"] |> string }
            Html.p () { u?["email"] |> string }
        }

let App () =
    SolidRouter.withRouter (fun () ->
        SolidRouter.withRoute "/users/:id" (fun () ->
            UserProfile ()
        )
    )

    App ()
```

### Form Submission with Action

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let deleteTodo = SolidRouter.action (fun (formData: FormData) ->
    promise {
        let id = formData.get("id") |> string |> int
        do! Browser.Dom.window.fetch (
            sprintf "https://api.example.com/todos/%d" id,
            {| method = "DELETE" |}
        ) |> ignore
    }
)

let TodoItem (todo: {| id: int; text: string |}) =
    Html.div () {
        Html.span () { todo.text }
        Html.form (action = deleteTodo, method = "post") {
            Html.input (``type`` = "hidden", name = "id", value = string todo.id) {}
            Html.button (``type`` = "submit") { "Delete" }
        }
    }

let TodoList () =
    let todos = Solid.createSignal [| { id = 1; text = "Learn F#" }; { id = 2; text = "Build apps" } |])

    Html.div () {
        Solid.For (each = todos(), children = fun todo _ ->
            TodoItem todo
        )
    }

let App () =
    SolidRouter.withRouter (fun () ->
        SolidRouter.withRoute "/todos" (fun () ->
            TodoList ()
        )
    )

    App ()
```

### Current Route Information

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let RouteInfoExample () =
    let location = SolidRouter.useLocation ()
    let matches = SolidRouter.useCurrentMatches ()

    Html.div () {
        Html.h2 () { "Current Route Info" }
        Html.p () { sprintf "Path: %s" location.pathname }
        Html.p () { sprintf "Search: %s" location.search }
        Html.p () { sprintf "Hash: %s" location.hash }

        Html.h3 () { "Matches:" }
        Solid.For (each = matches(), children = fun m _ ->
            Html.p () { sprintf "Route: %s" m.route.path }
        )
    }
```

### Breadcrumbs

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Router

let Breadcrumbs () =
    let matches = SolidRouter.useCurrentMatches ()

    Html.nav (class' = "breadcrumbs") {
        Solid.For (each = matches(), children = fun (m, i) _ ->
            Html.fragment () {
                if i > 0 then Html.span () { " / " }
                Html.span (class' = "breadcrumb") { m.route.path }
            }
        )
    }

let App () =
    SolidRouter.withRouter (fun () ->
        Html.div () {
            Breadcrumbs ()
            SolidRouter.withRoute "/" (fun () -> Html.div () { "Home" })
            SolidRouter.withRoute "/users" (fun () -> Html.div () { "Users" })
        }
    )

    App ()
```

## API Reference

### Components

| Component | Type Signature |
|-----------|---------------|
| `SolidRouter.withRouter` | `(unit -> JSX.Element) -> JSX.Element` |
| `SolidRouter.withHashRouter` | `(unit -> JSX.Element) -> JSX.Element` |
| `SolidRouter.withMemoryRouter` | `(unit -> JSX.Element) -> JSX.Element, ?initialPath: string` |
| `SolidRouter.withRoute` | `string -> (unit -> JSX.Element) -> JSX.Element` |
| `SolidRouter.A` | `href: string, ?replace: bool, ?noScroll: bool, ?activeClass: string, ?inactiveClass: string, ?end: bool -> JSX.Element` |
| `SolidRouter.Navigate` | `href: string, ?state: obj -> JSX.Element` |

### Hooks

| Hook | Type Signature |
|-------|---------------|
| `SolidRouter.useLocation` | `unit -> Location` |
| `SolidRouter.useNavigate` | `unit -> NavigateFunction` |
| `SolidRouter.useParams<'T>` | `unit -> 'T` |
| `SolidRouter.useSearchParams<'T>` | `unit -> 'T * ('T -> unit)` |
| `SolidRouter.useMatch` | `(unit -> string) -> Accessor<Match option>` |
| `SolidRouter.useCurrentMatches` | `unit -> Accessor<Match[]>` |
| `SolidRouter.useIsRouting` | `unit -> Accessor<bool>` |
| `SolidRouter.useBeforeLeave` | `(BeforeLeaveEventArgs -> unit) -> unit` |
| `SolidRouter.useResolvedPath` | `(unit -> string) -> Accessor<string>` |
| `SolidRouter.usePreloadRoute` | `unit -> (string -> unit)` |

### Data APIs

| Function | Type Signature |
|----------|---------------|
| `SolidRouter.query<'T, 'R>` | `('T -> JS.Promise<'R>) -> 'T -> JS.Promise<'R>` |
| `SolidRouter.action<'T, 'R>` | `('T -> JS.Promise<'R>) -> Action<'T, 'R>` |
| `SolidRouter.createAsync<'T>` | `(unit -> JS.Promise<'T>) -> Accessor<'T>` |
| `SolidRouter.createAsyncStore<'T>` | `(unit -> JS.Promise<'T>) -> Store<'T>` |
| `SolidRouter.useAction<'T, 'R>` | `Action<'T, 'R> -> 'T -> JS.Promise<'R>` |
| `SolidRouter.useSubmission<'T, 'R>` | `Action<'T, 'R> -> Submission<'T, 'R>` |
| `SolidRouter.useSubmissions<'T, 'R>` | `Action<'T, 'R> -> Accessor<Submission<'T, 'R>[]>` |
| `SolidRouter.revalidate` | `?key: string -> JS.Promise<unit>` |

### Response Helpers

| Function | Type Signature |
|----------|---------------|
| `SolidRouter.redirect` | `string -> ?status: int -> RouterResponse` |
| `SolidRouter.reload` | `?revalidate: bool -> RouterResponse` |
| `SolidRouter.json<'T>` | `'T -> ?status: int -> ?headers: obj -> RouterResponse` |

## Important Notes

### Function-Based Children

- Always use function-based children (`fun () -> ...`) for routes
- This ensures hooks are called in proper context
- Defers evaluation until inside router context

### Active Link Matching

- By default, matches include descendant locations
- Use `end = true` for exact matching
- Particularly useful for root route `/`

### Navigation Options

- `replace = true` - don't add new history entry
- `noScroll = true` - disable scroll to top
- `state` - custom state for history

### Hash Router

- Use `withHashRouter` when history API unavailable
- Uses URL hash (#) for navigation
- Same API as regular router

### Memory Router

- Use `withMemoryRouter` for testing
- Doesn't modify browser URL
- Accepts `initialPath` parameter

## Documentation

Full documentation: https://docs.solidjs.com/solid-router

## License

MIT
