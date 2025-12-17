// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-menu>
type IonMenuBuilder() =
    inherit IonBuilderBase("ion-menu")

    [<CustomOperation("contentId")>]
    member _.ContentId(state: BuilderState, value: string) =
        state.Attrs.Add("contentId", box value)
        state

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("maxEdgeStart")>]
    member _.MaxEdgeStart(state: BuilderState, value: float) =
        state.Attrs.Add("maxEdgeStart", box value)
        state

    [<CustomOperation("menuId")>]
    member _.MenuId(state: BuilderState, value: string) =
        state.Attrs.Add("menuId", box value)
        state

    [<CustomOperation("onIonDidClose")>]
    member _.OnIonDidClose(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonDidClose", box value)
        state

    [<CustomOperation("onIonDidOpen")>]
    member _.OnIonDidOpen(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonDidOpen", box value)
        state

    [<CustomOperation("onIonWillClose")>]
    member _.OnIonWillClose(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonWillClose", box value)
        state

    [<CustomOperation("onIonWillOpen")>]
    member _.OnIonWillOpen(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonWillOpen", box value)
        state

    [<CustomOperation("side")>]
    member _.Side(state: BuilderState, value: string) =
        state.Attrs.Add("side", box value)
        state

    [<CustomOperation("swipeGesture")>]
    member _.SwipeGesture(state: BuilderState, value: bool) =
        state.Attrs.Add("swipeGesture", box value)
        state

    [<CustomOperation("swipeGesture'")>]
    member _.SwipeGestureReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("swipeGesture", box accessor)
        state

    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state
