// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-segment>
/// 
type IonSegmentBuilder() =
    inherit IonBuilderBase("ion-segment")

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// If `true`, the user cannot interact with the segment.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// The mode determines which platform styles to use.
    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("modeStr")>]
    member _.ModeStr(state: BuilderState, value: string) =
        state.Attrs.Add("mode", box value)
        state

    /// If `true`, the segment buttons will overflow and the user can swipe to see them.
    [<CustomOperation("scrollable")>]
    member _.Scrollable(state: BuilderState, value: bool) =
        state.Attrs.Add("scrollable", box value)
        state

    [<CustomOperation("scrollable'")>]
    member _.ScrollableReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("scrollable", box accessor)
        state

    /// If `true`, navigating to an `ion-segment-button` with the keyboard will focus an
    [<CustomOperation("selectOnFocus")>]
    member _.SelectOnFocus(state: BuilderState, value: bool) =
        state.Attrs.Add("select-on-focus", box value)
        state

    [<CustomOperation("selectOnFocus'")>]
    member _.SelectOnFocusReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("select-on-focus", box accessor)
        state

    /// If `true`, users will be able to swipe between segment buttons to activate them.
    [<CustomOperation("swipeGesture")>]
    member _.SwipeGesture(state: BuilderState, value: bool) =
        state.Attrs.Add("swipe-gesture", box value)
        state

    [<CustomOperation("swipeGesture'")>]
    member _.SwipeGestureReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("swipe-gesture", box accessor)
        state

    /// the value of the segment.
    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: float) =
        state.Attrs.Add("value", box value)
        state

    /// Emitted when the value property has changed and any dragging pointer has been re
    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, handler: (CustomEvent<SegmentChangeEventDetail> -> unit)) =
        state.Attrs.Add("onIonChange", box handler)
        state
