// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-segment-view>
/// 
type IonSegmentViewBuilder() =
    inherit IonBuilderBase("ion-segment-view")

    /// If `true`, the segment view cannot be interacted with.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// Emitted when the segment view is scrolled.
    [<CustomOperation("onIonSegmentViewScroll")>]
    member _.OnIonSegmentViewScroll(state: BuilderState, handler: (CustomEvent<SegmentViewScrollEvent> -> unit)) =
        state.Attrs.Add("onIonSegmentViewScroll", box handler)
        state
