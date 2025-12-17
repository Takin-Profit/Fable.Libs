// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-tab>
type IonTabBuilder() =
    inherit IonBuilderBase("ion-tab")

    [<CustomOperation("component")>]
    member _.Component(state: BuilderState, value: string) =
        state.Attrs.Add("component", box value)
        state

    [<CustomOperation("tab")>]
    member _.Tab(state: BuilderState, value: string) =
        state.Attrs.Add("tab", box value)
        state
