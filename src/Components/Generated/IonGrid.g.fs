// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-grid>
/// 
type IonGridBuilder() =
    inherit IonBuilderBase("ion-grid")

    /// If `true`, the grid will have a fixed width based on the screen size.
    [<CustomOperation("fixed'")>]
    member _.Fixed(state: BuilderState, value: bool) =
        state.Attrs.Add("fixed", box value)
        state

    [<CustomOperation("fixed''")>]
    member _.FixedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("fixed", box accessor)
        state
