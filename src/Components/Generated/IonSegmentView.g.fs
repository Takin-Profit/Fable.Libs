// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-segment-view>
type IonSegmentViewBuilder() =
    inherit IonBuilderBase("ion-segment-view")

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("onIonSegmentViewScroll")>]
    member _.OnIonSegmentViewScroll(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonSegmentViewScroll", box value)
        state
