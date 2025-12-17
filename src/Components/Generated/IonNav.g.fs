// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-nav>
type IonNavBuilder() =
    inherit IonBuilderBase("ion-nav")

    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    [<CustomOperation("animation")>]
    member _.Animation(state: BuilderState, value: string) =
        state.Attrs.Add("animation", box value)
        state

    [<CustomOperation("onIonNavDidChange")>]
    member _.OnIonNavDidChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonNavDidChange", box value)
        state

    [<CustomOperation("onIonNavWillChange")>]
    member _.OnIonNavWillChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonNavWillChange", box value)
        state

    [<CustomOperation("root")>]
    member _.Root(state: BuilderState, value: string) =
        state.Attrs.Add("root", box value)
        state

    [<CustomOperation("rootParams")>]
    member _.RootParams(state: BuilderState, value: string) =
        state.Attrs.Add("rootParams", box value)
        state

    [<CustomOperation("swipeGesture")>]
    member _.SwipeGesture(state: BuilderState, value: bool) =
        state.Attrs.Add("swipeGesture", box value)
        state

    [<CustomOperation("swipeGesture'")>]
    member _.SwipeGestureReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("swipeGesture", box accessor)
        state
