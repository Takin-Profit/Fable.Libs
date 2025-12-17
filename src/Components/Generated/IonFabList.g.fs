// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-fab-list>
type IonFabListBuilder() =
    inherit IonBuilderBase("ion-fab-list")

    [<CustomOperation("activated")>]
    member _.Activated(state: BuilderState, value: bool) =
        state.Attrs.Add("activated", box value)
        state

    [<CustomOperation("activated'")>]
    member _.ActivatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("activated", box accessor)
        state

    [<CustomOperation("side")>]
    member _.Side(state: BuilderState, value: string) =
        state.Attrs.Add("side", box value)
        state
