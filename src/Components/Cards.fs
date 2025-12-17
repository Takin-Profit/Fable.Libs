/// Card components - Card, CardHeader, CardTitle, CardSubtitle, CardContent
namespace TakinProfit.Fable.Solid.Ionic

open Fable.Core
open Fable.Core.JsInterop

// ============================================================================
// ION.CARD BUILDER
// ============================================================================

/// Builder for ion-card component (content container with shadow)
type IonCardBuilder() =
    inherit IonBuilder<IonCardBuilder>("ion-card")

    /// Make the entire card clickable
    [<CustomOperation("button")>]
    member _.Button(state: BuilderState, value: bool) =
        BuilderState.addAttr "button" value state

    /// Set card as a link
    [<CustomOperation("href")>]
    member _.Href(state: BuilderState, value: string) = BuilderState.addAttr "href" value state

    /// Set link target
    [<CustomOperation("target")>]
    member _.Target(state: BuilderState, value: string) =
        BuilderState.addAttr "target" value state

    /// Set download attribute for links
    [<CustomOperation("download")>]
    member _.Download(state: BuilderState, value: string) =
        BuilderState.addAttr "download" value state

    /// Set router direction for navigation
    [<CustomOperation("routerDirection")>]
    member _.RouterDirection(state: BuilderState, value: RouterDirection) =
        BuilderState.addAttr "router-direction" (Core.enumToLower value) state

// ============================================================================
// ION.CARD-HEADER BUILDER
// ============================================================================

/// Builder for ion-card-header component
type IonCardHeaderBuilder() =
    inherit IonBuilder<IonCardHeaderBuilder>("ion-card-header")

    /// Enable translucent effect
    [<CustomOperation("translucent")>]
    member _.Translucent(state: BuilderState, value: bool) =
        BuilderState.addAttr "translucent" value state

// ============================================================================
// ION.CARD-TITLE BUILDER
// ============================================================================

/// Builder for ion-card-title component
type IonCardTitleBuilder() =
    inherit IonBuilder<IonCardTitleBuilder>("ion-card-title")

// ============================================================================
// ION.CARD-SUBTITLE BUILDER
// ============================================================================

/// Builder for ion-card-subtitle component
type IonCardSubtitleBuilder() =
    inherit IonBuilder<IonCardSubtitleBuilder>("ion-card-subtitle")

// ============================================================================
// ION.CARD-CONTENT BUILDER
// ============================================================================

/// Builder for ion-card-content component
type IonCardContentBuilder() =
    inherit IonBuilder<IonCardContentBuilder>("ion-card-content")
