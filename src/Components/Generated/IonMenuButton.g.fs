// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-menu-button>
/// 
type IonMenuButtonBuilder() =
    inherit IonBuilderBase("ion-menu-button")

    /// Automatically hides the menu button when the corresponding menu is not active
    [<CustomOperation("autoHide")>]
    member _.AutoHide(state: BuilderState, value: bool) =
        state.Attrs.Add("auto-hide", box value)
        state

    [<CustomOperation("autoHide'")>]
    member _.AutoHideReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("auto-hide", box accessor)
        state

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// If `true`, the user cannot interact with the menu button.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// Optional property that maps to a Menu's `menuId` prop. Can also be `start` or `e
    [<CustomOperation("menu")>]
    member _.Menu(state: BuilderState, value: string) =
        state.Attrs.Add("menu", box value)
        state

    /// The mode determines which platform styles to use.
    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("modeStr")>]
    member _.ModeStr(state: BuilderState, value: string) =
        state.Attrs.Add("mode", box value)
        state

    /// The type of the button.
    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state
