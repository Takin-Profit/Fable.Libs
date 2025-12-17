// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-refresher-content>
/// 
type IonRefresherContentBuilder() =
    inherit IonBuilderBase("ion-refresher-content")

    /// A static icon or a spinner to display when you begin to pull down. A spinner nam
    [<CustomOperation("pullingIcon")>]
    member _.PullingIcon(state: BuilderState, value: string) =
        state.Attrs.Add("pulling-icon", box value)
        state

    /// The text you want to display when you begin to pull down. `pullingText` can acce
    [<CustomOperation("pullingText")>]
    member _.PullingText(state: BuilderState, value: string) =
        state.Attrs.Add("pulling-text", box value)
        state

    /// An animated SVG spinner that shows when refreshing begins
    [<CustomOperation("refreshingSpinner")>]
    member _.RefreshingSpinner(state: BuilderState, value: string) =
        state.Attrs.Add("refreshing-spinner", box value)
        state

    /// The text you want to display when performing a refresh. `refreshingText` can acc
    [<CustomOperation("refreshingText")>]
    member _.RefreshingText(state: BuilderState, value: string) =
        state.Attrs.Add("refreshing-text", box value)
        state
