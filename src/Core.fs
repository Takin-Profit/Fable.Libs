/// Core initialization, CSS imports, and utilities for TakinProfit.Fable.Solid.Ionic
namespace TakinProfit.Fable.Solid.Ionic

open Fable.Core
open Fable.Core.JsInterop
open Browser.Dom

/// Core Ionic initialization and CSS management
[<RequireQualifiedAccess>]
module Core =

    // ============================================================================
    // IONIC INITIALIZATION
    // ============================================================================

    /// Initialize Ionic (call once at app startup)
    [<Import("initialize", "@ionic/core")>]
    let initialize: unit -> unit = jsNative

    // ============================================================================
    // CSS IMPORTS
    // ============================================================================

    /// Import Ionic CSS bundle
    [<Import("*", "@ionic/core/css/ionic.bundle.css")>]
    let private ionicCss: obj = jsNative

    /// Import Ionicons
    [<Import("*", "ionicons/icons")>]
    let private ionicons: obj = jsNative

    /// Force CSS and icon imports (side effects)
    let private ensureImports () =
        let _ = ionicCss
        let _ = ionicons
        ()

    // ============================================================================
    // APP STARTUP HELPER
    // ============================================================================

    /// Render function type from solid-js/web
    [<Import("render", "solid-js/web")>]
    let private solidRender: (unit -> obj) -> Browser.Types.Element -> unit = jsNative

    /// App entry point helper
    /// Initializes Ionic, imports CSS/icons, and renders the app
    let startApp (root: Browser.Types.Element) (app: unit -> obj) =
        ensureImports ()
        initialize ()
        solidRender app root

    // ============================================================================
    // UTILITY FUNCTIONS
    // ============================================================================

    /// Convert optional value to attribute object (null if None)
    let inline optAttr (value: 'a option) : obj =
        match value with
        | Some v -> box v
        | None -> box null

    /// Convert optional boolean to attribute value
    let inline optBoolAttr (value: bool option) : obj =
        match value with
        | Some true -> box true
        | Some false -> box false
        | None -> box null

    /// Convert string enum to lowercase string
    let inline enumToLower (value: 'T) : string = value.ToString().ToLowerInvariant()
