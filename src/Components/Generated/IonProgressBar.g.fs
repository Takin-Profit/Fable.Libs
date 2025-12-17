// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-progress-bar>
/// 
type IonProgressBarBuilder() =
    inherit IonBuilderBase("ion-progress-bar")

    /// If the buffer and value are smaller than 1, the buffer circles will show. The bu
    [<CustomOperation("buffer")>]
    member _.Buffer(state: BuilderState, value: float) =
        state.Attrs.Add("buffer", box value)
        state

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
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

    /// If true, reverse the progress bar direction.
    [<CustomOperation("reversed")>]
    member _.Reversed(state: BuilderState, value: bool) =
        state.Attrs.Add("reversed", box value)
        state

    [<CustomOperation("reversed'")>]
    member _.ReversedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("reversed", box accessor)
        state

    /// The state of the progress bar, based on if the time the process takes is known o
    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state

    /// The value determines how much of the active bar should display when the `type` i
    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: float) =
        state.Attrs.Add("value", box value)
        state
