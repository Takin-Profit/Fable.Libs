// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-refresher-content>
type IonRefresherContentBuilder() =
    inherit IonBuilderBase("ion-refresher-content")

    [<CustomOperation("pullingIcon")>]
    member _.PullingIcon(state: BuilderState, value: string) =
        state.Attrs.Add("pullingIcon", box value)
        state

    [<CustomOperation("pullingText")>]
    member _.PullingText(state: BuilderState, value: string) =
        state.Attrs.Add("pullingText", box value)
        state

    [<CustomOperation("refreshingSpinner")>]
    member _.RefreshingSpinner(state: BuilderState, value: string) =
        state.Attrs.Add("refreshingSpinner", box value)
        state

    [<CustomOperation("refreshingText")>]
    member _.RefreshingText(state: BuilderState, value: string) =
        state.Attrs.Add("refreshingText", box value)
        state
