// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-grid>
type IonGridBuilder() =
    inherit IonBuilderBase("ion-grid")

    [<CustomOperation("fixed")>]
    member _.Fixed(state: BuilderState, value: bool) =
        state.Attrs.Add("fixed", box value)
        state

    [<CustomOperation("fixed'")>]
    member _.FixedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("fixed", box accessor)
        state
