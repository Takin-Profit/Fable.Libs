// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-back-button>
/// 
type IonBackButtonBuilder() =
    inherit IonBuilderBase("ion-back-button")

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// The url to navigate back to by default when there is no history.
    [<CustomOperation("defaultHref")>]
    member _.DefaultHref(state: BuilderState, value: string) =
        state.Attrs.Add("default-href", box value)
        state

    /// If `true`, the user cannot interact with the button.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// The built-in named SVG icon name or the exact `src` of an SVG file to use for th
    [<CustomOperation("icon")>]
    member _.Icon(state: BuilderState, value: string) =
        state.Attrs.Add("icon", box value)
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

    /// When using a router, it specifies the transition animation when navigating to an
    [<CustomOperation("routerAnimation")>]
    member _.RouterAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("routerAnimation", box value)
        state

    /// The text to display in the back button.
    [<CustomOperation("text")>]
    member _.Text(state: BuilderState, value: string) =
        state.Attrs.Add("text", box value)
        state

    /// The type of the button.
    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state
