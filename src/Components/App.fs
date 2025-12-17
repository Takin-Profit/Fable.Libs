/// First Ionic components - Ion.app, Ion.content, Ion.button, Ion.text, Ion.badge, Ion.icon
namespace TakinProfit.Fable.Solid.Ionic

open Fable.Core
open Fable.Core.JsInterop

// ============================================================================
// ION.APP BUILDER
// ============================================================================

/// Builder for ion-app component (root application container)
type IonAppBuilder() =
    inherit IonBuilder<IonAppBuilder>("ion-app")

// ============================================================================
// ION.CONTENT BUILDER
// ============================================================================

/// Builder for ion-content component (scrollable content container)
type IonContentBuilder() =
    inherit IonBuilder<IonContentBuilder>("ion-content")

    /// Enable padding utility classes
    [<CustomOperation("padding")>]
    member _.Padding(state: BuilderState, value: bool) =
        BuilderState.addAttr "padding" value state

    /// Enable fullscreen mode (removes header/footer padding)
    [<CustomOperation("fullscreen")>]
    member _.Fullscreen(state: BuilderState, value: bool) =
        BuilderState.addAttr "fullscreen" value state

    /// Enable horizontal scrolling
    [<CustomOperation("scrollX")>]
    member _.ScrollX(state: BuilderState, value: bool) =
        BuilderState.addAttr "scroll-x" value state

    /// Enable vertical scrolling
    [<CustomOperation("scrollY")>]
    member _.ScrollY(state: BuilderState, value: bool) =
        BuilderState.addAttr "scroll-y" value state

    /// Enable scroll events
    [<CustomOperation("scrollEvents")>]
    member _.ScrollEvents(state: BuilderState, value: bool) =
        BuilderState.addAttr "scroll-events" value state

    /// Fixed slot content (prevents scrolling)
    [<CustomOperation("fixedSlot")>]
    member _.FixedSlot(state: BuilderState, value: string) =
        BuilderState.addAttr "fixed-slot" value state

// ============================================================================
// ION.BUTTON BUILDER
// ============================================================================

/// Builder for ion-button component with full attribute support
type IonButtonBuilder() =
    inherit IonBuilder<IonButtonBuilder>("ion-button")

    /// Set button fill style
    [<CustomOperation("fill")>]
    member _.Fill(state: BuilderState, value: IonFill) =
        BuilderState.addAttr "fill" (Core.enumToLower value) state

    /// Set button size
    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, value: IonSize) =
        BuilderState.addAttr "size" (Core.enumToLower value) state

    /// Set button expand mode (full width)
    [<CustomOperation("expand")>]
    member _.Expand(state: BuilderState, value: ButtonExpand) =
        BuilderState.addAttr "expand" (Core.enumToLower value) state

    /// Set button shape
    [<CustomOperation("shape")>]
    member _.Shape(state: BuilderState, value: ButtonShape) =
        BuilderState.addAttr "shape" (Core.enumToLower value) state

    /// Set button type attribute
    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) = BuilderState.addAttr "type" value state

    /// Set button href (makes it a link)
    [<CustomOperation("href")>]
    member _.Href(state: BuilderState, value: string) = BuilderState.addAttr "href" value state

    /// Set button download attribute
    [<CustomOperation("download")>]
    member _.Download(state: BuilderState, value: string) =
        BuilderState.addAttr "download" value state

    /// Set button target attribute
    [<CustomOperation("target")>]
    member _.Target(state: BuilderState, value: string) =
        BuilderState.addAttr "target" value state

    /// Set router direction for navigation transitions
    [<CustomOperation("routerDirection")>]
    member _.RouterDirection(state: BuilderState, value: RouterDirection) =
        BuilderState.addAttr "router-direction" (Core.enumToLower value) state

    /// Set strong visual emphasis
    [<CustomOperation("strong")>]
    member _.Strong(state: BuilderState, value: bool) =
        BuilderState.addAttr "strong" value state

// ============================================================================
// ION.TEXT BUILDER
// ============================================================================

/// Builder for ion-text component (styled text container)
type IonTextBuilder() =
    inherit IonBuilder<IonTextBuilder>("ion-text")

// ============================================================================
// ION.BADGE BUILDER
// ============================================================================

/// Builder for ion-badge component (notification badge)
type IonBadgeBuilder() =
    inherit IonBuilder<IonBadgeBuilder>("ion-badge")

// ============================================================================
// ION.ICON BUILDER
// ============================================================================

/// Builder for ion-icon component
type IonIconBuilder() =
    inherit IonBuilder<IonIconBuilder>("ion-icon")

    /// Set icon name (e.g., "home", "heart-outline")
    [<CustomOperation("name")>]
    member _.Name(state: BuilderState, value: string) = BuilderState.addAttr "name" value state

    /// Set custom icon source (SVG path)
    [<CustomOperation("src")>]
    member _.Src(state: BuilderState, value: string) = BuilderState.addAttr "src" value state

    /// Set icon size
    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, value: IonSize) =
        BuilderState.addAttr "size" (Core.enumToLower value) state

    /// Set icon for iOS platform
    [<CustomOperation("ios")>]
    member _.Ios(state: BuilderState, value: string) = BuilderState.addAttr "ios" value state

    /// Set icon for Android/Material Design platform
    [<CustomOperation("md")>]
    member _.Md(state: BuilderState, value: string) = BuilderState.addAttr "md" value state

    /// Set ARIA label for accessibility
    [<CustomOperation("ariaLabel")>]
    member _.AriaLabel(state: BuilderState, value: string) =
        BuilderState.addAttr "aria-label" value state

    /// Set ARIA hidden for decorative icons
    [<CustomOperation("ariaHidden")>]
    member _.AriaHidden(state: BuilderState, value: bool) =
        BuilderState.addAttr "aria-hidden" (if value then "true" else "false") state

// ============================================================================
// ION MODULE - PUBLIC API
// ============================================================================

/// Main Ion module exposing all component builders
[<RequireQualifiedAccess>]
module Ion =
    /// ion-app: Root application container
    let app = IonAppBuilder()

    /// ion-content: Scrollable content container
    let content = IonContentBuilder()

    /// ion-button: Interactive button component
    let button = IonButtonBuilder()

    /// ion-text: Styled text container
    let text = IonTextBuilder()

    /// ion-badge: Notification badge
    let badge = IonBadgeBuilder()

    /// ion-icon: Icon component
    let icon = IonIconBuilder()
