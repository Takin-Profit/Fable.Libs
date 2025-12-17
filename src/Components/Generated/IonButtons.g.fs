// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-buttons>
/// 
type IonButtonsBuilder() =
    inherit IonBuilderBase("ion-buttons")

    /// If true, buttons will disappear when its parent toolbar has fully collapsed if t
    [<CustomOperation("collapse")>]
    member _.Collapse(state: BuilderState, value: bool) =
        state.Attrs.Add("collapse", box value)
        state

    [<CustomOperation("collapse'")>]
    member _.CollapseReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("collapse", box accessor)
        state
