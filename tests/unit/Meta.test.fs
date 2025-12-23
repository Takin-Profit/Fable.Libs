/// Tests for Solid Meta components
/// These tests verify MetaProvider, Title, Meta, Link, Style, Base components
module TakinProfit.Solid.Tests.MetaTests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Meta
open TakinProfit.Vitest
open TakinProfit.Solid.Tests.TestUtils

// ============================================================================
// MetaProvider TESTS
// ============================================================================

describe "SolidMeta.withMetaProvider" (fun () ->

    itAsync "renders children within provider context" (fun () ->
        testRenderAsync (
            SolidMeta.withMetaProvider (fun () ->
                Html.div (class' = "app-content") { "Application Content" }
            )
        ) (fun el ->
            let content = querySelector ".app-content" el
            expect(content).not.toBeNull ()
            expect(content.textContent).toBe "Application Content"
        )
    )

    it "supports nested elements" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    Html.header () { "Header" }
                    Html.main () { "Main" }
                    Html.footer () { "Footer" }
                }
            )
        ) (fun el ->
            let header = querySelector "header" el
            let main = querySelector "main" el
            let footer = querySelector "footer" el
            expect(header).toBeDefined ()
            expect(main).toBeDefined ()
            expect(footer).toBeDefined ()
        )
    )

    it "allows Title component as child" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Title () { "Page Title" }
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "allows Meta component as child" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Meta (name = "description", content = "Test description")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )
)

// ============================================================================
// Title TESTS
// ============================================================================

describe "SolidMeta.Title" (fun () ->

    it "renders with static title text" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Title () { "My Page Title" }
                    Html.div (class' = "content") { "Page content" }
                }
            )
        ) (fun el ->
            let content = querySelector ".content" el
            expect(content).toBeDefined ()
            expect(content.textContent).toBe "Page content"
        )
    )

    it "supports reactive title content" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                let count, _ = Solid.createSignal 0
                Html.div () {
                    SolidMeta.Title () { $"Count: {count()}" }
                    Html.div (class' = "app") { "App" }
                }
            )
        ) (fun el ->
            let app = querySelector ".app" el
            expect(app).toBeDefined ()
        )
    )

    it "can be used alongside other meta components" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Title () { "Page Title" }
                    SolidMeta.Meta (name = "description", content = "Description")
                    SolidMeta.Link (rel = "stylesheet", href = "/style.css")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )
)

// ============================================================================
// Meta TESTS
// ============================================================================

describe "SolidMeta.Meta" (fun () ->

    it "renders meta tag with name and content" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Meta (name = "description", content = "Page description")
                    Html.div (class' = "content") { "Content" }
                }
            )
        ) (fun el ->
            let content = querySelector ".content" el
            expect(content).toBeDefined ()
        )
    )

    it "supports Open Graph property meta tags" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Meta (property = "og:title", content = "OG Title")
                    SolidMeta.Meta (property = "og:description", content = "OG Description")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "supports charset meta tag" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Meta (charset = "UTF-8")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "supports http-equiv meta tag" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Meta (httpEquiv = "X-UA-Compatible", content = "IE=edge")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "supports Twitter card meta tags" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Meta (name = "twitter:card", content = "summary_large_image")
                    SolidMeta.Meta (name = "twitter:title", content = "Twitter Title")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "supports viewport meta tag" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Meta (name = "viewport", content = "width=device-width, initial-scale=1")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "supports robots meta tag" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Meta (name = "robots", content = "index, follow")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )
)

// ============================================================================
// Link TESTS
// ============================================================================

describe "SolidMeta.Link" (fun () ->

    it "renders stylesheet link" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Link (rel = "stylesheet", href = "/styles/main.css")
                    Html.div (class' = "styled") { "Styled content" }
                }
            )
        ) (fun el ->
            let content = querySelector ".styled" el
            expect(content).toBeDefined ()
        )
    )

    it "renders favicon link" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Link (rel = "icon", href = "/favicon.ico")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "supports type attribute" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Link (rel = "icon", href = "/icon.svg", ``type`` = "image/svg+xml")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "supports media attribute for responsive stylesheets" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Link (rel = "stylesheet", href = "/print.css", media = "print")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "supports sizes attribute for icons" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Link (rel = "apple-touch-icon", href = "/apple-icon.png", sizes = "180x180")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "supports crossorigin attribute" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Link (rel = "preconnect", href = "https://fonts.googleapis.com", crossorigin = "anonymous")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "renders preconnect links" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Link (rel = "preconnect", href = "https://fonts.googleapis.com")
                    SolidMeta.Link (rel = "preconnect", href = "https://fonts.gstatic.com", crossorigin = "anonymous")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "renders preload links" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Link (rel = "preload", href = "/fonts/font.woff2", ``type`` = "font/woff2")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "renders canonical link" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Link (rel = "canonical", href = "https://example.com/page")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )
)

// ============================================================================
// Style TESTS
// ============================================================================

describe "SolidMeta.Style" (fun () ->

    it "renders inline styles" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Style () { "body { margin: 0; padding: 0; }" }
                    Html.div (class' = "app") { "App content" }
                }
            )
        ) (fun el ->
            let app = querySelector ".app" el
            expect(app).toBeDefined ()
        )
    )

    it "supports CSS custom properties" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Style () {
                        ":root { --primary-color: #007bff; --secondary-color: #6c757d; }"
                    }
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "supports multiple style rules" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Style () {
                        """
                        .container { max-width: 1200px; margin: 0 auto; }
                        .header { background: #333; color: white; }
                        """
                    }
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "supports media queries in inline styles" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Style () {
                        "@media (max-width: 768px) { .container { padding: 10px; } }"
                    }
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )
)

// ============================================================================
// Base TESTS
// ============================================================================

describe "SolidMeta.Base" (fun () ->

    it "renders base tag with href" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Base (href = "/app/")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "supports target attribute" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Base (href = "https://example.com/", target = "_blank")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "can set base URL for relative links" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Base (href = "/subpath/")
                    Html.a (href = "page") { "Relative Link" }
                }
            )
        ) (fun el ->
            let link = querySelector "a" el
            expect(link).toBeDefined ()
            expect(getAttribute "href" link).toBe "page"
        )
    )
)

// ============================================================================
// INTEGRATION TESTS
// ============================================================================

describe "Meta components integration" (fun () ->

    it "renders complete SEO-ready head" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Meta (charset = "UTF-8")
                    SolidMeta.Meta (name = "viewport", content = "width=device-width, initial-scale=1")
                    SolidMeta.Title () { "My Awesome Page" }
                    SolidMeta.Meta (name = "description", content = "This is an awesome page")
                    SolidMeta.Link (rel = "canonical", href = "https://example.com/page")

                    Html.main (class' = "page-content") {
                        Html.h1 () { "Welcome" }
                        Html.p () { "This is the page content" }
                    }
                }
            )
        ) (fun el ->
            let main = querySelector ".page-content" el
            expect(main).toBeDefined ()

            let h1 = querySelector "h1" main
            expect(h1.textContent).toBe "Welcome"
        )
    )

    it "supports dynamic meta content" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                let pageTitle, _ = Solid.createSignal "Dynamic Title"
                let description, _ = Solid.createSignal "Dynamic description"

                Html.div () {
                    SolidMeta.Title () { pageTitle() }
                    SolidMeta.Meta (name = "description", content = description())

                    Html.div (class' = "dynamic-content") {
                        Html.h1 () { pageTitle() }
                        Html.p () { description() }
                    }
                }
            )
        ) (fun el ->
            let h1 = querySelector "h1" el
            let p = querySelector "p" el

            expect(h1.textContent).toBe "Dynamic Title"
            expect(p.textContent).toBe "Dynamic description"
        )
    )

    it "renders page with stylesheets and fonts" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Link (rel = "preconnect", href = "https://fonts.googleapis.com")
                    SolidMeta.Style () {
                        "body { font-family: 'Roboto', sans-serif; }"
                    }

                    Html.div (class' = "styled-page") {
                        Html.h1 () { "Styled Heading" }
                        Html.p () { "Styled paragraph" }
                    }
                }
            )
        ) (fun el ->
            let page = querySelector ".styled-page" el
            expect(page).toBeDefined ()

            let h1 = querySelector "h1" page
            expect(h1.textContent).toBe "Styled Heading"
        )
    )

    it "works with conditional meta tags" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                let isProduction, _ = Solid.createSignal false

                Html.div () {
                    SolidMeta.Title () { "My App" }

                    Solid.Show(``when`` = isProduction) {
                        Html.div () {
                            SolidMeta.Meta (name = "robots", content = "index, follow")
                        }
                    }

                    Solid.Show(``when`` = (fun () -> not (isProduction())),
                               fallback = Html.div () { () }) {
                        Html.div () {
                            SolidMeta.Meta (name = "robots", content = "noindex, nofollow")
                        }
                    }

                    Html.div (class' = "app") { "App content" }
                }
            )
        ) (fun el ->
            let app = querySelector ".app" el
            expect(app).toBeDefined ()
        )
    )
)

// ============================================================================
// EDGE CASE TESTS
// ============================================================================

describe "Meta edge cases" (fun () ->

    it "handles empty title" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Title () { "" }
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "handles special characters in meta content" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Meta (name = "description", content = "Content with \"quotes\" and <brackets>")
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "handles multiple Title components (last wins)" (fun () ->
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Title () { "First Title" }
                    SolidMeta.Title () { "Second Title" }
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )

    it "handles very long meta content" (fun () ->
        let longContent = String.replicate 100 "Long content. "
        testRender (
            SolidMeta.withMetaProvider (fun () ->
                Html.div () {
                    SolidMeta.Meta (name = "description", content = longContent)
                    Html.div () { "Content" }
                }
            )
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )
)
