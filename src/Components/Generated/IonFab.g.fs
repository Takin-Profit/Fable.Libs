// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-fab>
type IonFabBuilder() =
    inherit IonBuilderBase("ion-fab")

    [<CustomOperation("activated")>]
    member _.Activated(state: BuilderState, value: bool) =
        state.Attrs.Add("activated", box value)
        state

    [<CustomOperation("activated'")>]
    member _.ActivatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("activated", box accessor)
        state

    [<CustomOperation("edge")>]
    member _.Edge(state: BuilderState, value: bool) =
        state.Attrs.Add("edge", box value)
        state

    [<CustomOperation("edge'")>]
    member _.EdgeReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("edge", box accessor)
        state

    [<CustomOperation("horizontal")>]
    member _.Horizontal(state: BuilderState, value: string) =
        state.Attrs.Add("horizontal", box value)
        state

    [<CustomOperation("vertical")>]
    member _.Vertical(state: BuilderState, value: string) =
        state.Attrs.Add("vertical", box value)
        state
