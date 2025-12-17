// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-spinner>
/// 
type IonSpinnerBuilder() =
    inherit IonBuilderBase("ion-spinner")

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// Duration of the spinner animation in milliseconds. The default varies based on t
    [<CustomOperation("duration")>]
    member _.Duration(state: BuilderState, value: float) =
        state.Attrs.Add("duration", box value)
        state

    /// The name of the SVG spinner to use. If a name is not provided, the platform's de
    [<CustomOperation("name")>]
    member _.Name(state: BuilderState, value: string) =
        state.Attrs.Add("name", box value)
        state

    /// If `true`, the spinner's animation will be paused.
    [<CustomOperation("paused")>]
    member _.Paused(state: BuilderState, value: bool) =
        state.Attrs.Add("paused", box value)
        state

    [<CustomOperation("paused'")>]
    member _.PausedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("paused", box accessor)
        state
