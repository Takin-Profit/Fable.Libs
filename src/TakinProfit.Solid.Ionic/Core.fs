/// Core initialization, CSS imports, and utilities for TakinProfit.Solid.Ionic
namespace TakinProfit.Solid.Ionic

open Fable.Core
open Fable.Core.JsInterop
open Browser.Dom

/// Core Ionic initialization and CSS management
[<RequireQualifiedAccess>]
module Core =

    // ============================================================================
    // IONIC INITIALIZATION
    // ============================================================================

    /// Initialize Ionic with configuration
    [<Import("initialize", "@ionic/core/components")>]
    let private initializeCore: IonicConfig -> unit = jsNative

    /// Initialize Ionic (call once at app startup) - no config
    [<Import("initialize", "@ionic/core/components")>]
    let initialize: unit -> unit = jsNative

    /// Setup Ionic for SolidJS applications
    /// Adds the 'ion-ce' class to document for custom elements build
    /// and initializes Ionic with the provided configuration
    let setupIonicSolid (config: IonicConfig option) : unit =
        // Add ion-ce class for custom elements build
        // This ensures elements are visible (CE build has no hydration)
        if not (isNull document) && not (isNull document.documentElement) then
            document.documentElement.classList.add("ion-ce")
        // Initialize Ionic with config
        match config with
        | Some cfg -> initializeCore cfg
        | None -> initialize ()

    // ============================================================================
    // CSS IMPORTS
    // ============================================================================

    /// Import Ionic CSS bundle (side effect)
    [<ImportAll("@ionic/core/css/ionic.bundle.css")>]
    let private ionicCss: obj = jsNative

    /// Import all Ionicons
    [<ImportAll("ionicons/icons")>]
    let private allIcons: obj = jsNative

    /// Register icons globally so ion-icon can find them by name
    [<Import("addIcons", "ionicons")>]
    let private addIcons: obj -> unit = jsNative

    /// Force CSS imports and register all icons
    let private ensureImports () =
        // Force evaluation to ensure CSS import happens
        ionicCss |> ignore
        // Register all icons so they can be referenced by name
        addIcons allIcons

    // ============================================================================
    // APP STARTUP HELPER
    // ============================================================================

    /// Render function type from solid-js/web (uncurried)
    [<Import("render", "solid-js/web")>]
    let private solidRenderRaw: obj = jsNative

    /// Wrapper to call SolidJS render with proper argument order
    let private solidRender (app: unit -> obj) (root: Browser.Types.Element) : unit =
        // Call render(app, root) - not curried
        emitJsExpr (solidRenderRaw, app, root) "$0($1, $2)"

    /// App entry point helper
    /// Initializes Ionic, imports CSS/icons, and renders the app
    /// Takes a component function that returns JSX.Element
    let startApp (root: Browser.Types.Element) (app: unit -> JSX.Element) =
        ensureImports ()
        setupIonicSolid None
        solidRender (fun () -> app () |> box) root

    /// App entry point helper with Ionic configuration
    /// Initializes Ionic with config, imports CSS/icons, and renders the app
    /// Takes a component function that returns JSX.Element
    let startAppWithConfig (config: IonicConfig) (root: Browser.Types.Element) (app: unit -> JSX.Element) =
        ensureImports ()
        setupIonicSolid (Some config)
        solidRender (fun () -> app () |> box) root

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

    /// Create an empty IonicConfig for customization
    let createConfig () : IonicConfig = createEmpty<IonicConfig>
