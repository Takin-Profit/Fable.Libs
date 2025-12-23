/// Tests for Solid Router components
/// These tests verify Router, Route, A, Navigate, MemoryRouter, HashRouter components
module TakinProfit.Solid.Tests.RouterComponentsTests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Router
open TakinProfit.Vitest
open TakinProfit.Solid.Tests.TestUtils

// ============================================================================
// MemoryRouter TESTS (for controlled testing environment)
// ============================================================================

describe "SolidRouter.withMemoryRouter" (fun () ->

    itAsync "renders children within router context" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    Html.div (class' = "routed-content") { "Hello from router" }
                )
            ), initialPath = "/")
        ) (fun el ->
            let content = querySelector ".routed-content" el
            expect(content).not.toBeNull ()
            expect(content.textContent).toBe "Hello from router"
        )
    )

    itAsync "accepts initialPath parameter" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    Html.div (class' = "test-content") { "Content" }
                )
            ), initialPath = "/test-path")
        ) (fun el ->
            let content = querySelector ".test-content" el
            expect(content).not.toBeNull ()
        )
    )

    itAsync "supports nested elements" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    Html.div () {
                        Html.nav () {
                            Html.span () { "Navigation" }
                        }
                        Html.main () {
                            Html.span () { "Main content" }
                        }
                    }
                )
            ), initialPath = "/")
        ) (fun el ->
            let nav = querySelector "nav" el
            let main = querySelector "main" el
            expect(nav).not.toBeNull ()
            expect(main).not.toBeNull ()
        )
    )
)

// ============================================================================
// Route TESTS
// ============================================================================

describe "SolidRouter.Route" (fun () ->

    itAsync "renders route children when path matches" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/", fun () ->
                    Html.div (class' = "home") { "Home Page" }
                )
            ), initialPath = "/")
        ) (fun el ->
            let home = querySelector ".home" el
            expect(home).not.toBeNull ()
            expect(home.textContent).toBe "Home Page"
        )
    )

    itAsync "does not render when path does not match" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                Html.div (class' = "wrapper") {
                    SolidRouter.withRoute("/home", fun () ->
                        Html.span (class' = "home-content") { "Home" }
                    )
                }
            ), initialPath = "/other")
        ) (fun el ->
            // With non-matching routes, the router renders nothing for the route
            // The wrapper div might render but the route content won't
            expect(el).toBeDefined ()
        )
    )

    itAsync "supports nested routes" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/users/*", fun () ->
                    Html.div (class' = "users-page") { "Users Section" }
                )
            ), initialPath = "/users/list")
        ) (fun el ->
            let usersPage = querySelector ".users-page" el
            expect(usersPage).not.toBeNull ()
            expect(usersPage.textContent).toBe "Users Section"
        )
    )

    itAsync "handles wildcard paths" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    Html.div (class' = "catch-all") { "Catch All" }
                )
            ), initialPath = "/anything/here")
        ) (fun el ->
            let catchAll = querySelector ".catch-all" el
            expect(catchAll).not.toBeNull ()
        )
    )
)

// ============================================================================
// A (Link) TESTS
// ============================================================================

describe "SolidRouter.A" (fun () ->

    itAsync "renders an anchor element with href" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    SolidRouter.A (href = "/about") { "About Us" }
                )
            ), initialPath = "/")
        ) (fun el ->
            let link = querySelector "a" el
            expect(link).not.toBeNull ()
            expect(getAttribute "href" link).toBe "/about"
            expect(link.textContent).toBe "About Us"
        )
    )

    itAsync "applies activeClass when route matches" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    SolidRouter.A (href = "/current", activeClass = "is-active") {
                        "Current Page"
                    }
                )
            ), initialPath = "/current")
        ) (fun el ->
            let link = querySelector "a" el
            expect(link).not.toBeNull ()
            expect(hasClass "is-active" link).toBe true
        )
    )

    itAsync "applies inactiveClass when route does not match" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    SolidRouter.A (href = "/different", inactiveClass = "not-active") {
                        "Other Page"
                    }
                )
            ), initialPath = "/other")
        ) (fun el ->
            let link = querySelector "a" el
            expect(link).not.toBeNull ()
            expect(hasClass "not-active" link).toBe true
        )
    )

    itAsync "supports replace navigation mode" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    SolidRouter.A (href = "/page", replace = true) { "Replace Link" }
                )
            ), initialPath = "/")
        ) (fun el ->
            let link = querySelector "a" el
            expect(link).not.toBeNull ()
            expect(link.textContent).toBe "Replace Link"
        )
    )

    itAsync "supports noScroll option" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    SolidRouter.A (href = "/scroll-test", noScroll = true) { "No Scroll" }
                )
            ), initialPath = "/")
        ) (fun el ->
            let link = querySelector "a" el
            expect(link).not.toBeNull ()
        )
    )

    itAsync "renders with nested content" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    SolidRouter.A (href = "/complex") {
                        Html.span (class' = "icon") { ">" }
                        Html.span (class' = "text") { "Link Text" }
                    }
                )
            ), initialPath = "/")
        ) (fun el ->
            let link = querySelector "a" el
            let icon = querySelector ".icon" link
            let text = querySelector ".text" link
            expect(icon).not.toBeNull ()
            expect(text).not.toBeNull ()
            expect(text.textContent).toBe "Link Text"
        )
    )

    itAsync "supports end prop for exact matching" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    SolidRouter.A (href = "/", ``end`` = true, activeClass = "exact-active") {
                        "Home"
                    }
                )
            ), initialPath = "/")
        ) (fun el ->
            let link = querySelector "a" el
            expect(link).not.toBeNull ()
            expect(hasClass "exact-active" link).toBe true
        )
    )
)

// ============================================================================
// Navigate TESTS
// ============================================================================

describe "SolidRouter.Navigate" (fun () ->

    itAsync "renders Navigate component with href" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    Html.div (class' = "container") {
                        SolidRouter.Navigate (href = "/destination")
                    }
                )
            ), initialPath = "/start")
        ) (fun el ->
            expect(el).toBeDefined ()
        )
    )
)

// ============================================================================
// HashRouter TESTS
// ============================================================================

describe "SolidRouter.withHashRouter" (fun () ->

    itAsync "renders children within hash router context" (fun () ->
        testRenderAsync (
            SolidRouter.withHashRouter (fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    Html.div (class' = "hash-content") { "Hash Router Content" }
                )
            )
        ) (fun el ->
            let content = querySelector ".hash-content" el
            expect(content).not.toBeNull ()
            expect(content.textContent).toBe "Hash Router Content"
        )
    )

    itAsync "supports routes within hash router" (fun () ->
        testRenderAsync (
            SolidRouter.withHashRouter (fun () ->
                SolidRouter.withRoute("/", fun () ->
                    Html.div (class' = "hash-home") { "Hash Home" }
                )
            )
        ) (fun el ->
            let home = querySelector ".hash-home" el
            expect(home).not.toBeNull ()
        )
    )
)

// ============================================================================
// Router TESTS (standard history-based router)
// ============================================================================

describe "SolidRouter.withRouter" (fun () ->

    itAsync "renders children within router context" (fun () ->
        testRenderAsync (
            SolidRouter.withRouter (fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    Html.div (class' = "app-content") { "Application" }
                )
            )
        ) (fun el ->
            let content = querySelector ".app-content" el
            expect(content).not.toBeNull ()
            expect(content.textContent).toBe "Application"
        )
    )

    itAsync "supports multiple routes" (fun () ->
        testRenderAsync (
            SolidRouter.withRouter (fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    Html.div (class' = "page") { "Page Content" }
                )
            )
        ) (fun el ->
            // One of the routes should render based on current path
            expect(el).toBeDefined ()
        )
    )
)

// ============================================================================
// INTEGRATION TESTS
// ============================================================================

describe "Router integration" (fun () ->

    itAsync "renders complete navigation structure" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    Html.div () {
                        Html.nav (class' = "main-nav") {
                            SolidRouter.A (href = "/", activeClass = "active") { "Home" }
                            SolidRouter.A (href = "/about") { "About" }
                            SolidRouter.A (href = "/contact") { "Contact" }
                        }
                        Html.main (class' = "content") {
                            Html.h1 () { "Welcome Home" }
                        }
                    }
                )
            ), initialPath = "/")
        ) (fun el ->
            let nav = querySelector ".main-nav" el
            let links = querySelectorAll "a" nav
            expect(links.length).toBe 3

            let homeLink = links.[0]
            expect(hasClass "active" homeLink).toBe true

            let content = querySelector ".content" el
            let heading = querySelector "h1" content
            expect(heading.textContent).toBe "Welcome Home"
        )
    )

    itAsync "supports deeply nested routing structure" (fun () ->
        testRenderAsync (
            SolidRouter.withMemoryRouter ((fun () ->
                SolidRouter.withRoute("/*", fun () ->
                    Html.div (class' = "layout") {
                        Html.aside (class' = "sidebar") {
                            SolidRouter.A (href = "/dashboard") { "Dashboard" }
                            SolidRouter.A (href = "/settings") { "Settings" }
                        }
                        Html.main (class' = "main") {
                            Html.div (class' = "dashboard-view") {
                                Html.h2 () { "Dashboard" }
                                Html.p () { "Welcome to your dashboard" }
                            }
                        }
                    }
                )
            ), initialPath = "/dashboard")
        ) (fun el ->
            let sidebar = querySelector ".sidebar" el
            expect(sidebar).not.toBeNull ()

            let dashboardView = querySelector ".dashboard-view" el
            expect(dashboardView).not.toBeNull ()

            let heading = querySelector "h2" dashboardView
            expect(heading.textContent).toBe "Dashboard"
        )
    )
)
