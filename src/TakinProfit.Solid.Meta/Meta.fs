/// Solid Meta bindings for SEO and document head management
/// This module provides idiomatic F# bindings for @solidjs/meta
namespace TakinProfit.Solid.Meta

open System
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// ============================================================================
// META COMPONENT IMPORTS
// ============================================================================

[<AutoOpen>]
module private MetaImports =
    [<Import("MetaProvider", "@solidjs/meta")>]
    let solidMetaProvider: obj = jsNative

    [<Import("Title", "@solidjs/meta")>]
    let solidTitle: obj = jsNative

    [<Import("Meta", "@solidjs/meta")>]
    let solidMeta: obj = jsNative

    [<Import("Link", "@solidjs/meta")>]
    let solidLink: obj = jsNative

    [<Import("Style", "@solidjs/meta")>]
    let solidStyle: obj = jsNative

    [<Import("Base", "@solidjs/meta")>]
    let solidBase: obj = jsNative

// ============================================================================
// SOLID META - Main API
// ============================================================================

/// Solid Meta - SEO and document head management for Solid.js applications.
/// Provides components for managing title, meta tags, links, and styles in the document head.
type SolidMeta =

    // ========================================================================
    // META PROVIDER
    // ========================================================================

    /// Root provider for meta tags - required at the app root for SSR support.
    /// DEPRECATED: Use withMetaProvider instead - ElementBuilder pattern cannot work with context providers.
    ///
    /// Usage:
    ///   SolidMeta.MetaProvider () {
    ///       App()
    ///   }
    [<Obsolete("Use withMetaProvider instead - ElementBuilder pattern cannot work with context providers")>]
    static member MetaProvider () =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidMetaProvider, c)
                """<$0>{$1}</$0>"""
        )

    /// Root provider for meta tags - required at the app root for SSR support.
    /// Uses function-based children to defer evaluation until inside the provider context.
    ///
    /// Usage:
    ///   SolidMeta.withMetaProvider (fun () ->
    ///       Html.fragment () {
    ///           SolidMeta.Title () { "Page Title" }
    ///           App()
    ///       }
    ///   )
    static member withMetaProvider (children: unit -> JSX.Element) : JSX.Element =
        emitJsExpr (solidMetaProvider, children)
            """<$0>{$1}</$0>"""


    // ========================================================================
    // TITLE
    // ========================================================================

    /// Sets the document title.
    ///
    /// Usage:
    ///   SolidMeta.Title () { "My Page Title" }
    ///
    ///   // Or with reactive content:
    ///   SolidMeta.Title () { $"Count: {count()}" }
    static member Title () =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidTitle, c)
                """<$0>{$1}</$0>"""
        )

    // ========================================================================
    // META TAGS
    // ========================================================================

    /// Creates a meta tag in the document head.
    ///
    /// Usage:
    ///   // Standard meta tag
    ///   SolidMeta.Meta (name = "description", content = "Page description")
    ///
    ///   // Open Graph
    ///   SolidMeta.Meta (property = "og:title", content = "Page Title")
    ///
    ///   // Charset
    ///   SolidMeta.Meta (charset = "UTF-8")
    static member Meta (?name: string, ?property: string, ?content: string, ?charset: string, ?httpEquiv: string) : JSX.Element =
        emitJsExpr (solidMeta, name, property, content, charset, httpEquiv)
            """<$0 {...($1 !== undefined ? {name: $1} : {})} {...($2 !== undefined ? {property: $2} : {})} {...($3 !== undefined ? {content: $3} : {})} {...($4 !== undefined ? {charset: $4} : {})} {...($5 !== undefined ? {"http-equiv": $5} : {})} />"""

    // ========================================================================
    // LINK TAGS
    // ========================================================================

    /// Creates a link tag in the document head.
    ///
    /// Usage:
    ///   // Stylesheet
    ///   SolidMeta.Link (rel = "stylesheet", href = "/styles.css")
    ///
    ///   // Favicon
    ///   SolidMeta.Link (rel = "icon", href = "/favicon.ico")
    ///
    ///   // Preconnect
    ///   SolidMeta.Link (rel = "preconnect", href = "https://fonts.googleapis.com")
    static member Link (rel: string, href: string, ?``type``: string, ?media: string, ?sizes: string, ?crossorigin: string) : JSX.Element =
        emitJsExpr (solidLink, rel, href, ``type``, media, sizes, crossorigin)
            """<$0 rel={$1} href={$2} {...($3 !== undefined ? {type: $3} : {})} {...($4 !== undefined ? {media: $4} : {})} {...($5 !== undefined ? {sizes: $5} : {})} {...($6 !== undefined ? {crossorigin: $6} : {})} />"""

    // ========================================================================
    // STYLE TAGS
    // ========================================================================

    /// Creates an inline style tag in the document head.
    ///
    /// Usage:
    ///   SolidMeta.Style () { "body { margin: 0; padding: 0; }" }
    static member Style () =
        ElementBuilder(fun state ->
            let c = frag state.Children
            emitJsExpr (solidStyle, c)
                """<$0>{$1}</$0>"""
        )

    // ========================================================================
    // BASE TAG
    // ========================================================================

    /// Creates a base tag in the document head.
    /// Sets the base URL for all relative URLs in the document.
    ///
    /// Usage:
    ///   SolidMeta.Base (href = "/app/")
    ///   SolidMeta.Base (href = "https://example.com/", target = "_blank")
    static member Base (href: string, ?target: string) : JSX.Element =
        emitJsExpr (solidBase, href, target)
            """<$0 href={$1} {...($2 !== undefined ? {target: $2} : {})} />"""
