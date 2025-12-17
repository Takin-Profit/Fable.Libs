// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-input-password-toggle>
/// 
type IonInputPasswordToggleBuilder() =
    inherit IonBuilderBase("ion-input-password-toggle")

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// The icon that can be used to represent hiding a password. If not set, the "eyeOf
    [<CustomOperation("hideIcon")>]
    member _.HideIcon(state: BuilderState, value: string) =
        state.Attrs.Add("hide-icon", box value)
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

    /// The icon that can be used to represent showing a password. If not set, the "eye"
    [<CustomOperation("showIcon")>]
    member _.ShowIcon(state: BuilderState, value: string) =
        state.Attrs.Add("show-icon", box value)
        state
