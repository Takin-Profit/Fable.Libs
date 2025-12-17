// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-buttons>
type IonButtonsBuilder() =
    inherit IonBuilderBase("ion-buttons")

    [<CustomOperation("collapse")>]
    member _.Collapse(state: BuilderState, value: bool) =
        state.Attrs.Add("collapse", box value)
        state

    [<CustomOperation("collapse'")>]
    member _.CollapseReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("collapse", box accessor)
        state
