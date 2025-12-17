// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-fab>
/// 
type IonFabBuilder() =
    inherit IonBuilderBase("ion-fab")

    /// If `true`, both the `ion-fab-button` and all `ion-fab-list` inside `ion-fab` wil
    [<CustomOperation("activated")>]
    member _.Activated(state: BuilderState, value: bool) =
        state.Attrs.Add("activated", box value)
        state

    [<CustomOperation("activated'")>]
    member _.ActivatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("activated", box accessor)
        state

    /// If `true`, the fab will display on the edge of the header if `vertical` is `"top
    [<CustomOperation("edge")>]
    member _.Edge(state: BuilderState, value: bool) =
        state.Attrs.Add("edge", box value)
        state

    [<CustomOperation("edge'")>]
    member _.EdgeReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("edge", box accessor)
        state

    /// Where to align the fab horizontally in the viewport.
    [<CustomOperation("horizontal")>]
    member _.Horizontal(state: BuilderState, value: string) =
        state.Attrs.Add("horizontal", box value)
        state

    /// Where to align the fab vertically in the viewport.
    [<CustomOperation("vertical")>]
    member _.Vertical(state: BuilderState, value: string) =
        state.Attrs.Add("vertical", box value)
        state
