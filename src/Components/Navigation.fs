/// Navigation components - Header, Footer, Toolbar, Title, Buttons, BackButton, MenuButton
namespace TakinProfit.Fable.Solid.Ionic

open Fable.Core
open Fable.Core.JsInterop

// ============================================================================
// ION.HEADER BUILDER
// ============================================================================

/// Header collapse mode
[<StringEnum>]
type HeaderCollapse =
    | Condense
    | Fade

/// Builder for ion-header component
type IonHeaderBuilder() =
    inherit IonBuilder<IonHeaderBuilder>("ion-header")

    /// Set collapse mode for iOS-style collapse effect
    [<CustomOperation("collapse")>]
    member _.Collapse(state: BuilderState, value: HeaderCollapse) =
        BuilderState.addAttr "collapse" (Core.enumToLower value) state

    /// Enable translucent effect (iOS only)
    [<CustomOperation("translucent")>]
    member _.Translucent(state: BuilderState, value: bool) =
        BuilderState.addAttr "translucent" value state

// ============================================================================
// ION.FOOTER BUILDER
// ============================================================================

/// Builder for ion-footer component
type IonFooterBuilder() =
    inherit IonBuilder<IonFooterBuilder>("ion-footer")

    /// Set collapse mode
    [<CustomOperation("collapse")>]
    member _.Collapse(state: BuilderState, value: HeaderCollapse) =
        BuilderState.addAttr "collapse" (Core.enumToLower value) state

    /// Enable translucent effect (iOS only)
    [<CustomOperation("translucent")>]
    member _.Translucent(state: BuilderState, value: bool) =
        BuilderState.addAttr "translucent" value state

// ============================================================================
// ION.TOOLBAR BUILDER
// ============================================================================

/// Builder for ion-toolbar component
type IonToolbarBuilder() =
    inherit IonBuilder<IonToolbarBuilder>("ion-toolbar")

// ============================================================================
// ION.TITLE BUILDER
// ============================================================================

/// Title size options
[<StringEnum>]
type TitleSize =
    | Small
    | Large

/// Builder for ion-title component
type IonTitleBuilder() =
    inherit IonBuilder<IonTitleBuilder>("ion-title")

    /// Set title size
    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, value: TitleSize) =
        BuilderState.addAttr "size" (Core.enumToLower value) state

// ============================================================================
// ION.BUTTONS BUILDER
// ============================================================================

/// Buttons collapse mode
[<StringEnum>]
type ButtonsCollapse = | [<CompiledName("true")>] True

/// Builder for ion-buttons container component
type IonButtonsBuilder() =
    inherit IonBuilder<IonButtonsBuilder>("ion-buttons")

    /// Enable collapse on iOS
    [<CustomOperation("collapse")>]
    member _.Collapse(state: BuilderState, value: bool) =
        BuilderState.addAttr "collapse" value state

// ============================================================================
// ION.BACK-BUTTON BUILDER
// ============================================================================

/// Builder for ion-back-button component
type IonBackButtonBuilder() =
    inherit IonBuilder<IonBackButtonBuilder>("ion-back-button")

    /// Set default href when there's no history
    [<CustomOperation("defaultHref")>]
    member _.DefaultHref(state: BuilderState, value: string) =
        BuilderState.addAttr "default-href" value state

    /// Set custom icon
    [<CustomOperation("icon")>]
    member _.Icon(state: BuilderState, value: string) = BuilderState.addAttr "icon" value state

    /// Set custom text
    [<CustomOperation("text")>]
    member _.Text(state: BuilderState, value: string) = BuilderState.addAttr "text" value state

    /// Set button type (for form submission)
    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) = BuilderState.addAttr "type" value state

// ============================================================================
// ION.MENU-BUTTON BUILDER
// ============================================================================

/// Builder for ion-menu-button component
type IonMenuButtonBuilder() =
    inherit IonBuilder<IonMenuButtonBuilder>("ion-menu-button")

    /// Automatically hide when menu is disabled/hidden
    [<CustomOperation("autoHide")>]
    member _.AutoHide(state: BuilderState, value: bool) =
        BuilderState.addAttr "auto-hide" value state

    /// Target specific menu by ID
    [<CustomOperation("menu")>]
    member _.Menu(state: BuilderState, value: string) = BuilderState.addAttr "menu" value state

    /// Set button type
    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) = BuilderState.addAttr "type" value state
