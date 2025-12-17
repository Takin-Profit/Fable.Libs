// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-reorder-group>
/// 
type IonReorderGroupBuilder() =
    inherit IonBuilderBase("ion-reorder-group")

    /// If `true`, the reorder will be hidden.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// Event that needs to be listened to in order to complete the reorder action.
    [<CustomOperation("onIonItemReorder")>]
    member _.OnIonItemReorder(state: BuilderState, handler: (CustomEvent<ItemReorderEventDetail> -> unit)) =
        state.Attrs.Add("onIonItemReorder", box handler)
        state

    /// Event that is emitted when the reorder gesture ends. The from and to properties 
    [<CustomOperation("onIonReorderEnd")>]
    member _.OnIonReorderEnd(state: BuilderState, handler: (CustomEvent<ReorderEndEventDetail> -> unit)) =
        state.Attrs.Add("onIonReorderEnd", box handler)
        state

    /// Event that is emitted as the reorder gesture moves.
    [<CustomOperation("onIonReorderMove")>]
    member _.OnIonReorderMove(state: BuilderState, handler: (CustomEvent<ReorderMoveEventDetail> -> unit)) =
        state.Attrs.Add("onIonReorderMove", box handler)
        state

    /// Event that is emitted when the reorder gesture starts.
    [<CustomOperation("onIonReorderStart")>]
    member _.OnIonReorderStart(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonReorderStart", box handler)
        state
