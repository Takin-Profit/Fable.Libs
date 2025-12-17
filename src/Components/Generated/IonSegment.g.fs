// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-segment>
type IonSegmentBuilder() =
    inherit IonBuilderBase("ion-segment")

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
        state

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonChange", box value)
        state

    [<CustomOperation("scrollable")>]
    member _.Scrollable(state: BuilderState, value: bool) =
        state.Attrs.Add("scrollable", box value)
        state

    [<CustomOperation("scrollable'")>]
    member _.ScrollableReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("scrollable", box accessor)
        state

    [<CustomOperation("selectOnFocus")>]
    member _.SelectOnFocus(state: BuilderState, value: bool) =
        state.Attrs.Add("selectOnFocus", box value)
        state

    [<CustomOperation("selectOnFocus'")>]
    member _.SelectOnFocusReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("selectOnFocus", box accessor)
        state

    [<CustomOperation("swipeGesture")>]
    member _.SwipeGesture(state: BuilderState, value: bool) =
        state.Attrs.Add("swipeGesture", box value)
        state

    [<CustomOperation("swipeGesture'")>]
    member _.SwipeGestureReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("swipeGesture", box accessor)
        state

    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state
