// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-infinite-scroll-content>
type IonInfiniteScrollContentBuilder() =
    inherit IonBuilderBase("ion-infinite-scroll-content")

    [<CustomOperation("loadingSpinner")>]
    member _.LoadingSpinner(state: BuilderState, value: string) =
        state.Attrs.Add("loadingSpinner", box value)
        state

    [<CustomOperation("loadingText")>]
    member _.LoadingText(state: BuilderState, value: string) =
        state.Attrs.Add("loadingText", box value)
        state
