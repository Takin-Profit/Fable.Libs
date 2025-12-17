// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-backdrop>
/// 
type IonBackdropBuilder() =
    inherit IonBuilderBase("ion-backdrop")

    /// If `true`, the backdrop will stop propagation on tap.
    [<CustomOperation("stopPropagation")>]
    member _.StopPropagation(state: BuilderState, value: bool) =
        state.Attrs.Add("stop-propagation", box value)
        state

    [<CustomOperation("stopPropagation'")>]
    member _.StopPropagationReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("stop-propagation", box accessor)
        state

    /// If `true`, the backdrop will can be clicked and will emit the `ionBackdropTap` e
    [<CustomOperation("tappable")>]
    member _.Tappable(state: BuilderState, value: bool) =
        state.Attrs.Add("tappable", box value)
        state

    [<CustomOperation("tappable'")>]
    member _.TappableReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("tappable", box accessor)
        state

    /// If `true`, the backdrop will be visible.
    [<CustomOperation("visible")>]
    member _.Visible(state: BuilderState, value: bool) =
        state.Attrs.Add("visible", box value)
        state

    [<CustomOperation("visible'")>]
    member _.VisibleReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("visible", box accessor)
        state

    /// Emitted when the backdrop is tapped.
    [<CustomOperation("onIonBackdropTap")>]
    member _.OnIonBackdropTap(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonBackdropTap", box handler)
        state
