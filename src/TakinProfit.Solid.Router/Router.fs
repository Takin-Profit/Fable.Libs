/// Solid Router bindings for SPA navigation
/// This module provides idiomatic F# bindings for @solidjs/router
namespace TakinProfit.Solid.Router

open System
open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Solid

// ============================================================================
// ROUTER COMPONENT IMPORTS
// ============================================================================

[<AutoOpen>]
module private RouterImports =
    [<Import("Router", "@solidjs/router")>]
    let solidRouter: obj = jsNative

    [<Import("HashRouter", "@solidjs/router")>]
    let solidHashRouter: obj = jsNative

    [<Import("MemoryRouter", "@solidjs/router")>]
    let solidMemoryRouter: obj = jsNative

    [<Import("createMemoryHistory", "@solidjs/router")>]
    let createMemoryHistory: unit -> obj = jsNative

    [<Import("Route", "@solidjs/router")>]
    let solidRoute: obj = jsNative

    [<Import("A", "@solidjs/router")>]
    let solidA: obj = jsNative

    [<Import("Navigate", "@solidjs/router")>]
    let solidNavigate: obj = jsNative

// ============================================================================
// SOLID ROUTER - Main API
// ============================================================================

/// Solid Router - SPA navigation for Solid.js applications.
/// Provides components and hooks for client-side routing.
type SolidRouter =

    // ========================================================================
    // ROUTER COMPONENTS
    // ========================================================================

    /// Root router component - wraps the application with routing context.
    /// DEPRECATED: Use withRouter instead - ElementBuilder pattern cannot work with context providers.
    ///
    /// Usage:
    ///   SolidRouter.Router () {
    ///       SolidRouter.Route (path = "/") {
    ///           Html.div () { "Home" }
    ///       }
    ///   }
    [<Obsolete("Use withRouter instead - ElementBuilder pattern cannot work with context providers")>]
    static member Router () =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidRouter, c)
                """<$0>$1</$0>"""
        )

    /// Root router component - wraps the application with routing context.
    /// Uses function-based children to defer evaluation until inside the router context.
    ///
    /// Usage:
    ///   SolidRouter.withRouter (fun () ->
    ///       Html.fragment () {
    ///           SolidRouter.Route (path = "/") {
    ///               Html.div () { "Home" }
    ///           }
    ///       }
    ///   )
    static member withRouter (children: unit -> JSX.Element) : JSX.Element =
        emitJsExpr (solidRouter, children)
            """<$0>{$1}</$0>"""

    /// Hash-based router for applications that can't use history API.
    /// Uses URL hash (#) for navigation (e.g., example.com/#/path).
    /// DEPRECATED: Use withHashRouter instead - ElementBuilder pattern cannot work with context providers.
    [<Obsolete("Use withHashRouter instead - ElementBuilder pattern cannot work with context providers")>]
    static member HashRouter () =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidHashRouter, c)
                """<$0>$1</$0>"""
        )

    /// Hash-based router for applications that can't use history API.
    /// Uses URL hash (#) for navigation (e.g., example.com/#/path).
    /// Uses function-based children to defer evaluation until inside the router context.
    ///
    /// Usage:
    ///   SolidRouter.withHashRouter (fun () ->
    ///       Html.fragment () {
    ///           SolidRouter.Route (path = "/") {
    ///               Html.div () { "Home" }
    ///           }
    ///       }
    ///   )
    static member withHashRouter (children: unit -> JSX.Element) : JSX.Element =
        emitJsExpr (solidHashRouter, children)
            """<$0>{$1}</$0>"""

    /// In-memory router for testing - doesn't modify browser URL.
    /// DEPRECATED: Use withMemoryRouter instead - ElementBuilder pattern cannot work with context providers.
    ///
    /// Usage:
    ///   SolidRouter.MemoryRouter (initialPath = "/test") {
    ///       SolidRouter.Route (path = "/test") {
    ///           Html.div () { "Test Content" }
    ///       }
    ///   }
    [<Obsolete("Use withMemoryRouter instead - ElementBuilder pattern cannot work with context providers")>]
    static member MemoryRouter (?initialPath: string) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidMemoryRouter, initialPath, c)
                """<$0 {...($1 !== undefined ? {initialPath: $1} : {})}>{$2}</$0>"""
        )

    /// In-memory router for testing - doesn't modify browser URL.
    /// Uses function-based children to defer evaluation until inside the router context.
    ///
    /// Usage:
    ///   SolidRouter.withMemoryRouter((fun () ->
    ///       SolidRouter.withRoute("/test", fun () ->
    ///           Html.div () { "Test Content" }
    ///       )
    ///   ), initialPath = "/test")
    static member withMemoryRouter (children: unit -> JSX.Element, ?initialPath: string) : JSX.Element =
        let history = createMemoryHistory()
        match initialPath with
        | Some path -> history?set({| value = path |}) |> ignore
        | None -> ()
        emitJsExpr (solidMemoryRouter, history, children)
            """<$0 history={$1}>{$2}</$0>"""


    /// Route definition - renders children when path matches.
    /// Note: For using hooks like useParams/useLocation inside Route children,
    /// use withRoute instead which defers child evaluation.
    ///
    /// Usage:
    ///   SolidRouter.Route (path = "/users/:id") {
    ///       Html.div () { "User page" }
    ///   }
    static member Route (path: string, ?``component``: JSX.ElementType) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidRoute, path, ``component``, c)
                """<$0 path={$1} {...($2 !== undefined ? {component: $2} : {})}>{$3}</$0>"""
        )

    /// Route definition with function-based children for deferred evaluation.
    /// Use this when you need to call router hooks inside the route children.
    ///
    /// Usage:
    ///   SolidRouter.withRoute("/users/:id", fun () ->
    ///       let params = SolidRouter.useParams<{| id: string |}>()
    ///       Html.div () { $"User: {params.id}" }
    ///   )
    static member withRoute (path: string, children: unit -> JSX.Element) : JSX.Element =
        emitJsExpr (solidRoute, path, children)
            """<$0 path={$1} component={$2} />"""

    /// Enhanced anchor with SPA navigation.
    /// Performs client-side navigation instead of full page reload.
    ///
    /// Usage:
    ///   SolidRouter.A (href = "/about", activeClass = "is-active") {
    ///       "About Us"
    ///   }
    static member A (href: string, ?replace: bool, ?noScroll: bool, ?activeClass: string, ?inactiveClass: string, ?``end``: bool) =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidA, href, replace, noScroll, activeClass, inactiveClass, ``end``, c)
                """<$0 href={$1} {...($2 !== undefined ? {replace: $2} : {})} {...($3 !== undefined ? {noScroll: $3} : {})} {...($4 !== undefined ? {activeClass: $4} : {})} {...($5 !== undefined ? {inactiveClass: $5} : {})} {...($6 !== undefined ? {end: $6} : {})}>{$7}</$0>"""
        )

    /// Programmatic navigation component - navigates on render.
    ///
    /// Usage:
    ///   Solid.Show(``when`` = shouldRedirect) {
    ///       SolidRouter.Navigate (href = "/login")
    ///   }
    static member Navigate (href: string, ?state: obj) : JSX.Element =
        emitJsExpr (solidNavigate, href, state)
            """<$0 href={$1} {...($2 !== undefined ? {state: $2} : {})} />"""

    // ========================================================================
    // ROUTER HOOKS
    // ========================================================================

    /// Returns the current reactive location object.
    ///
    /// Usage:
    ///   let location = SolidRouter.useLocation()
    ///   Html.div () { $"Current path: {location.pathname}" }
    [<ImportMember("@solidjs/router")>]
    static member useLocation () : Location = jsNative

    /// Returns a function for programmatic navigation.
    ///
    /// Usage:
    ///   let navigate = SolidRouter.useNavigate()
    ///   Html.button [
    ///       Ev.onClick (fun _ -> navigate "/dashboard" None)
    ///   ] { "Go to Dashboard" }
    [<ImportMember("@solidjs/router")>]
    static member useNavigate () : NavigateFunction = jsNative

    /// Returns route parameters from the URL.
    /// Generic type should match the expected params structure.
    ///
    /// Usage:
    ///   // For route "/users/:id"
    ///   let params = SolidRouter.useParams<{| id: string |}>()
    ///   Html.div () { $"User ID: {params.id}" }
    [<ImportMember("@solidjs/router")>]
    static member useParams<'T> () : 'T = jsNative

    /// Returns search query parameters and a setter function.
    ///
    /// Usage:
    ///   let searchParams, setSearchParams = SolidRouter.useSearchParams<{| q: string option |}>()
    ///   Html.input [
    ///       Ev.onInput (fun e -> setSearchParams {| q = Some e.Value |})
    ///   ] {}
    [<ImportMember("@solidjs/router")>]
    static member useSearchParams<'T> () : 'T * ('T -> unit) = jsNative

    /// Returns an accessor that indicates if the given path matches current location.
    ///
    /// Usage:
    ///   let match' = SolidRouter.useMatch (fun () -> "/users/*")
    ///   Solid.Show(``when`` = (fun () -> match'().IsSome)) {
    ///       Html.span () { "On users page" }
    ///   }
    [<ImportMember("@solidjs/router")>]
    static member useMatch (path: unit -> string) : Accessor<Match option> = jsNative

    /// Returns an accessor with all matched routes.
    [<ImportMember("@solidjs/router")>]
    static member useCurrentMatches () : Accessor<Match[]> = jsNative

    /// Returns whether routing/navigation is currently in progress.
    [<ImportMember("@solidjs/router")>]
    static member useIsRouting () : Accessor<bool> = jsNative

    /// Registers a callback to intercept navigation.
    /// Use for confirmation dialogs or to prevent losing unsaved data.
    ///
    /// Usage:
    ///   SolidRouter.useBeforeLeave(fun args ->
    ///       if hasUnsavedChanges() then
    ///           args.retry(false)  // Cancel navigation
    ///       else
    ///           args.retry(true)   // Allow navigation
    ///   )
    [<ImportMember("@solidjs/router")>]
    static member useBeforeLeave (callback: BeforeLeaveEventArgs -> unit) : unit = jsNative

    /// Resolves a relative path to an absolute path.
    [<ImportMember("@solidjs/router")>]
    static member useResolvedPath (path: unit -> string) : Accessor<string> = jsNative

    /// Returns a function to preload route data.
    [<ImportMember("@solidjs/router")>]
    static member usePreloadRoute () : (string -> unit) = jsNative

    // ========================================================================
    // DATA APIs
    // ========================================================================

    /// Creates a cached async query function.
    /// Results are cached and deduplicated.
    ///
    /// Usage:
    ///   let getUser = SolidRouter.query(fun id -> fetchUser id)
    ///   let userId = SolidRouter.useParams<{| id: string |}>().id
    ///   let userData = SolidRouter.createAsync(fun () -> getUser userId)
    [<ImportMember("@solidjs/router")>]
    static member query<'T, 'R> (fn: 'T -> JS.Promise<'R>) : 'T -> JS.Promise<'R> = jsNative

    /// Defines a server action for form submissions.
    [<ImportMember("@solidjs/router")>]
    static member action<'T, 'R> (fn: 'T -> JS.Promise<'R>) : Action<'T, 'R> = jsNative

    /// Creates an async resource for route data loading.
    [<ImportMember("@solidjs/router")>]
    static member createAsync<'T> (fn: unit -> JS.Promise<'T>) : Accessor<'T> = jsNative

    /// Creates an async store for route data loading.
    [<ImportMember("@solidjs/router")>]
    static member createAsyncStore<'T> (fn: unit -> JS.Promise<'T>) : Store<'T> = jsNative

    /// Returns a function to invoke an action.
    [<ImportMember("@solidjs/router")>]
    static member useAction<'T, 'R> (action: Action<'T, 'R>) : 'T -> JS.Promise<'R> = jsNative

    /// Returns the current form submission state.
    [<ImportMember("@solidjs/router")>]
    static member useSubmission<'T, 'R> (action: Action<'T, 'R>) : Submission<'T, 'R> = jsNative

    /// Returns all pending submissions for an action.
    [<ImportMember("@solidjs/router")>]
    static member useSubmissions<'T, 'R> (action: Action<'T, 'R>) : Accessor<Submission<'T, 'R>[]> = jsNative

    /// Invalidates query caches, optionally for a specific key.
    [<ImportMember("@solidjs/router")>]
    static member revalidate (?key: string) : JS.Promise<unit> = jsNative

    // ========================================================================
    // RESPONSE HELPERS
    // ========================================================================

    /// Creates a redirect response (for use in actions/loaders).
    ///
    /// Usage:
    ///   SolidRouter.action(fun formData -> promise {
    ///       do! saveData formData
    ///       return SolidRouter.redirect "/success"
    ///   })
    [<ImportMember("@solidjs/router")>]
    static member redirect (path: string, ?status: int) : RouterResponse = jsNative

    /// Creates a reload response to refresh route data.
    [<ImportMember("@solidjs/router"); ParamObject(fromIndex=0)>]
    static member reload (?revalidate: bool) : RouterResponse = jsNative

    /// Creates a JSON response.
    [<ImportMember("@solidjs/router"); ParamObject(fromIndex=1)>]
    static member json<'T> (data: 'T, ?status: int, ?headers: obj) : RouterResponse = jsNative
