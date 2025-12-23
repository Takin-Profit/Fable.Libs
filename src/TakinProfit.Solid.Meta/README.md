# TakinProfit.Solid.Meta

Fable bindings for [@solidjs/meta](https://github.com/solidjs/solid-meta) - SEO and document head management for SolidJS applications.

## Installation

```bash
# Install the NuGet package
dotnet add package TakinProfit.Solid.Meta

# Use Femto to install npm dependencies
femto --resolve
```

Or manually:
```bash
npm install @solidjs/meta
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Meta

let App () =
    SolidMeta.withMetaProvider (fun () ->
        Html.fragment () {
            SolidMeta.Title () { "My App" }
            SolidMeta.Meta (name = "description", content = "Welcome to my app")
            // Your app content
        }
    )
```

## Components

### MetaProvider

Required at the app root for SSR support:

```fsharp
SolidMeta.withMetaProvider (fun () ->
    Html.fragment () {
        SolidMeta.Title () { "Page Title" }
        App()
    }
)
```

### Title

Sets the document title (reactive):

```fsharp
// Static title
SolidMeta.Title () { "My Page Title" }

// Dynamic title
SolidMeta.Title () { $"Count: {count()}" }
```

### Meta Tags

```fsharp
// Standard meta tag
SolidMeta.Meta (name = "description", content = "Page description")

// Open Graph
SolidMeta.Meta (property = "og:title", content = "Page Title")
SolidMeta.Meta (property = "og:description", content = "Page description")
SolidMeta.Meta (property = "og:image", content = "https://example.com/image.jpg")

// Twitter Card
SolidMeta.Meta (name = "twitter:card", content = "summary_large_image")

// Charset
SolidMeta.Meta (charset = "UTF-8")

// HTTP-Equiv
SolidMeta.Meta (httpEquiv = "refresh", content = "30")
```

### Link Tags

```fsharp
// Stylesheet
SolidMeta.Link (rel = "stylesheet", href = "/styles.css")

// Favicon
SolidMeta.Link (rel = "icon", href = "/favicon.ico")

// Preconnect (performance)
SolidMeta.Link (rel = "preconnect", href = "https://fonts.googleapis.com")

// Canonical URL
SolidMeta.Link (rel = "canonical", href = "https://example.com/page")

// With additional attributes
SolidMeta.Link (
    rel = "stylesheet",
    href = "/print.css",
    media = "print"
)
```

### Style Tags

Inline styles in the document head:

```fsharp
SolidMeta.Style () { "body { margin: 0; padding: 0; }" }
```

### Base Tag

Sets the base URL for all relative URLs:

```fsharp
SolidMeta.Base (href = "/app/")
SolidMeta.Base (href = "https://example.com/", target = "_blank")
```

## SEO Best Practices

```fsharp
let PageHead (title: string) (description: string) =
    Html.fragment () {
        SolidMeta.Title () { title }
        SolidMeta.Meta (name = "description", content = description)
        SolidMeta.Meta (property = "og:title", content = title)
        SolidMeta.Meta (property = "og:description", content = description)
        SolidMeta.Meta (name = "twitter:card", content = "summary")
    }
```

## License

MIT
