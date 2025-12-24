<p>
  <img width="100%" src="https://assets.solidjs.com/banner?project=Meta&type=core" alt="Solid Meta">
</p>

# Solid Meta [![npm Version](https://img.shields.io/npm/v/@solidjs/meta.svg?style=flat-square)](https://www.npmjs.org/package/@solidjs/meta)

Asynchronous SSR-ready Document Head management for Solid based on [React Head](https://github.com/tizmagik/react-head)

> For Solid 1.0 use 0.27.x or greater.
> For versions of Solid 0.x use 0.26.x.

## Installation

```bash
dotnet add package TakinProfit.Solid.Meta
femto --resolve
```

## How it works

1. Wrap your App with `SolidMeta.withMetaProvider()`
2. Insert head tags anywhere in your component hierarchy using `Title`, `Meta`, `Style`, `Link`, and `Base` components
3. On the server, render the `<head>` element or use `getAssets()` from `solid-js/web` to insert assets

On the server, tags are collected, and then on the client the server-generated tags are removed in favor of client-rendered tags so that SPAs still work as expected.

> **IMPORTANT**: Be sure to avoid adding any normal `<title />` tags in any server files, as they would override the functionality of `@solidjs/meta`!

## Basic Usage

### App Root Setup

Wrap your app with `withMetaProvider`:

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Meta

let App() =
    SolidMeta.withMetaProvider (fun () ->
        Html.fragment () {
            SolidMeta.Title () { "My App Title" }
            // Rest of your app
            MainContent()
        }
    )
```

### Setting the Title

```fsharp
open TakinProfit.Solid.Meta

// Static title
SolidMeta.Title () { "My Page Title" }

// Dynamic title with signals
let pageTitle, setPageTitle = Solid.createSignal "Home"

SolidMeta.Title () { pageTitle() }

// Computed title
let count, setCount = Solid.createSignal 0
let pageTitle = Solid.createMemo (fun () -> $"Count: {count()}")

SolidMeta.Title () { pageTitle() }
```

### Meta Tags

```fsharp
open TakinProfit.Solid.Meta

// Standard meta tag
SolidMeta.Meta (
    name = "description",
    content = "Page description"
)

// Open Graph
SolidMeta.Meta (
    property = "og:title",
    content = "Page Title"
)

SolidMeta.Meta (
    property = "og:type",
    content = "website"
)

SolidMeta.Meta (
    property = "og:url",
    content = "https://example.com"
)

// Twitter Card
SolidMeta.Meta (
    name = "twitter:card",
    content = "summary"
)

SolidMeta.Meta (
    name = "twitter:title",
    content = "Page Title"
)

// Charset
SolidMeta.Meta (charset = "UTF-8")

// HTTP Equivalent
SolidMeta.Meta (
    httpEquiv = "X-UA-Compatible",
    content = "IE=edge"
)
```

### Link Tags

```fsharp
open TakinProfit.Solid.Meta

// Stylesheet
SolidMeta.Link (
    rel = "stylesheet",
    href = "/styles.css"
)

// Favicon
SolidMeta.Link (
    rel = "icon",
    type' = "image/x-icon",
    href = "/favicon.ico"
)

// Preconnect
SolidMeta.Link (
    rel = "preconnect",
    href = "https://fonts.googleapis.com"
)

// Preload
SolidMeta.Link (
    rel = "preload",
    href = "/font.woff2",
    ``as` = "font",
    ``type` = "font/woff2",
    crossorigin = "anonymous"
)

// Canonical URL
SolidMeta.Link (
    rel = "canonical",
    href = "https://example.com/page"
)

// Apple Touch Icon
SolidMeta.Link (
    rel = "apple-touch-icon",
    sizes = "180x180",
    href = "/apple-touch-icon.png"
)
```

### Style Tags

```fsharp
open TakinProfit.Solid.Meta

// Inline style
SolidMeta.Style () {
    """
    body {
        margin: 0;
        padding: 0;
        font-family: system-ui, sans-serif;
    }
    """
}

// Dynamic style with signals
let primaryColor, setPrimaryColor = Solid.createSignal "#007bff"

SolidMeta.Style () {
    sprintf """
    button {
        background-color: %s;
        color: white;
    }
    """ primaryColor()
}
```

### Base Tag

```fsharp
open TakinProfit.Solid.Meta

// Base URL for relative links
SolidMeta.Base (href = "/app/")

// Base URL with target
SolidMeta.Base (
    href = "https://example.com/",
    target = "_blank"
)
```

## Server-Side Rendering

### Basic Server Setup

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Meta
open SolidJS.Web

let renderPage (app: JSX.Element) : string =
    let appHtml = renderToString (fun () ->
        SolidMeta.withMetaProvider (fun () ->
            app
        )
    )

    let assets = getAssets()

    sprintf """
    <!doctype html>
    <html>
        <head>
            %s
        </head>
        <body>
            <div id="root">%s</div>
        </body>
    </html>
    """ assets appHtml
```

### Full Server Example with Router

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Meta
open TakinProfit.Solid.Router
open SolidJS.Web

let App() =
    Router() {
        Route(path = "/", component = HomePage)
        Route(path = "/about", component = AboutPage)
    }

let renderServerPage() : string =
    let appHtml = renderToString (fun () ->
        SolidMeta.withMetaProvider (fun () ->
            Html.fragment () {
                SolidMeta.Title () { "My Solid App" }
                SolidMeta.Meta (
                    name = "description",
                    content = "A SolidJS application"
                )
                App()
            }
        )
    )

    let assets = getAssets()

    sprintf """
    <!doctype html>
    <html lang="en">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
            %s
        </head>
        <body>
            <div id="root">%s</div>
            <script src="/client.js"></script>
        </body>
    </html>
    """ assets appHtml
```

## Client-Side Setup

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Meta

let HomePage() =
    Html.div () {
        SolidMeta.Title () { "Home Page - My App" }
        SolidMeta.Meta (
            name = "description",
            content = "Welcome to the home page"
        )
        SolidMeta.Link (
            rel = "canonical",
            href = "https://example.com/"
        )

        Html.h1 () { "Welcome to Home" }
        Html.p () { "This is the home page" }
    }

let AboutPage() =
    Html.div () {
        SolidMeta.Title () { "About Us - My App" }
        SolidMeta.Meta (
            name = "description",
            content = "Learn more about us"
        )

        Html.h1 () { "About Us" }
        Html.p () { "This is the about page" }
    }

let App() =
    SolidMeta.withMetaProvider (fun () ->
        Router() {
            Route(path = "/", component = HomePage)
            Route(path = "/about", component = AboutPage)
        }
    )
```

## Dynamic Meta Tags

Based on Route Parameters

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Meta
open TakinProfit.Solid.Router

type BlogPost = {
    id: int
    title: string
    content: string
}

let BlogPostPage() =
    let params = useParams()
    let postId = int params.id

    let post, setPost = Solid.createResource(
        postId,
        fun id -> fetchPost id
    )

    match post.state with
    | ResourceState.Ready ->
        Html.div () {
            SolidMeta.Title () { post.current.title }
            SolidMeta.Meta (
                name = "description",
                content = post.current.content
            )
            SolidMeta.Meta (
                property = "og:title",
                content = post.current.title
            )

            Html.h1 () { post.current.title }
            Html.p () { post.current.content }
        }
    | ResourceState.Pending ->
        Html.div () { "Loading..." }
    | ResourceState.Errored ->
        Html.div () { "Error loading post" }
    | _ -> ()
```

## Real-World Example

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Meta

type RouteData = {
    title: string
    description: string
}

let PageComponent (route: RouteData) =
    Html.div () {
        // Set page-specific title and meta tags
        SolidMeta.Title () { route.title }
        SolidMeta.Meta (
            name = "description",
            content = route.description
        )
        SolidMeta.Meta (
            property = "og:title",
            content = route.title
        )
        SolidMeta.Link (
            rel = "canonical",
            href = sprintf "https://example.com%s" (Browser.Dom.window.location.pathname)
        )

        // Page content
        Html.h1 () { route.title }
        Html.p () { route.description }
    }

let App() =
    SolidMeta.withMetaProvider (fun () ->
        Html.fragment () {
            // Default title for fallback
            SolidMeta.Title () { "My App" }
            SolidMeta.Meta (
                name = "viewport",
                content = "width=device-width, initial-scale=1.0"
            )

            Router() {
                Route(
                    path = "/",
                    component = fun () -> PageComponent {
                        title = "Home"
                        description = "Welcome to my app"
                    }
                )
                Route(
                    path = "/about",
                    component = fun () -> PageComponent {
                        title = "About Us"
                        description = "Learn more about us"
                    }
                )
            }
        }
    )
```

## API Reference

### withMetaProvider

```fsharp
SolidMeta.withMetaProvider (children: unit -> JSX.Element) : JSX.Element
```

Wraps your app to enable meta tag collection. Required at app root for SSR support.

### Title

```fsharp
SolidMeta.Title () : ElementBuilder
```

Sets the document title. Accepts children as text or reactive value.

### Meta

```fsharp
SolidMeta.Meta (
    ?name: string,
    ?property: string,
    ?content: string,
    ?charset: string,
    ?httpEquiv: string
) : JSX.Element
```

Creates a meta tag in the document head. Provide `name` for standard meta tags or `property` for Open Graph.

### Link

```fsharp
SolidMeta.Link (
    rel: string,
    href: string,
    ?type': string,
    ?media: string,
    ?sizes: string,
    ?crossorigin: string
) : JSX.Element
```

Creates a link tag in the document head. Used for stylesheets, favicons, preconnect, etc.

### Style

```fsharp
SolidMeta.Style () : ElementBuilder
```

Creates an inline style tag in the document head. Accepts CSS string as children.

### Base

```fsharp
SolidMeta.Base (
    href: string,
    ?target: string
) : JSX.Element
```

Creates a base tag in the document head. Sets the base URL for all relative URLs in the document.

## Notes

- **ElementBuilder Pattern**: All components except `withMetaProvider` use the ElementBuilder pattern with computation expression children `{ }`
- **withMetaProvider is Required**: Must wrap your app with `withMetaProvider` for meta tags to work correctly
- **Avoid Duplicate Title Tags**: Don't use HTML `<title />` tags in your app, as they conflict with `SolidMeta.Title`
- **SSR Compatible**: Meta tags work seamlessly with server-side rendering
- **Client Updates**: Meta tags update reactively on the client without page reload

## License

MIT
