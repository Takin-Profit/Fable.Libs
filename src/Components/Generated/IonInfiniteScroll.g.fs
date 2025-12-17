// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-infinite-scroll>
/// 
type IonInfiniteScrollBuilder() =
    inherit IonBuilderBase("ion-infinite-scroll")

    /// If `true`, the infinite scroll will be hidden and scroll event listeners will be
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// The position of the infinite scroll element. The value can be either `top` or `b
    [<CustomOperation("position")>]
    member _.Position(state: BuilderState, value: string) =
        state.Attrs.Add("position", box value)
        state

    /// The threshold distance from the bottom of the content to call the `infinite` out
    [<CustomOperation("threshold")>]
    member _.Threshold(state: BuilderState, value: string) =
        state.Attrs.Add("threshold", box value)
        state

    /// Emitted when the scroll reaches the threshold distance. From within your infinit
    [<CustomOperation("onIonInfinite")>]
    member _.OnIonInfinite(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonInfinite", box handler)
        state
