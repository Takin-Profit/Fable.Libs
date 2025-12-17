// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-infinite-scroll>
type IonInfiniteScrollBuilder() =
    inherit IonBuilderBase("ion-infinite-scroll")

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("onIonInfinite")>]
    member _.OnIonInfinite(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonInfinite", box value)
        state

    [<CustomOperation("position")>]
    member _.Position(state: BuilderState, value: ToastPosition) =
        state.Attrs.Add("position", box value)
        state

    [<CustomOperation("threshold")>]
    member _.Threshold(state: BuilderState, value: string) =
        state.Attrs.Add("threshold", box value)
        state
