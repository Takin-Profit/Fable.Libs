// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-infinite-scroll-content>
/// 
type IonInfiniteScrollContentBuilder() =
    inherit IonBuilderBase("ion-infinite-scroll-content")

    /// An animated SVG spinner that shows while loading.
    [<CustomOperation("loadingSpinner")>]
    member _.LoadingSpinner(state: BuilderState, value: string) =
        state.Attrs.Add("loading-spinner", box value)
        state

    /// Optional text to display while loading. `loadingText` can accept either plaintex
    [<CustomOperation("loadingText")>]
    member _.LoadingText(state: BuilderState, value: string) =
        state.Attrs.Add("loading-text", box value)
        state
