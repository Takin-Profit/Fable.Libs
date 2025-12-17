// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-nav>
/// 
type IonNavBuilder() =
    inherit IonBuilderBase("ion-nav")

    /// If `true`, the nav should animate the transition of components.
    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    /// By default `ion-nav` animates transition between pages based in the mode (ios or
    [<CustomOperation("animation")>]
    member _.Animation(state: BuilderState, value: obj) =
        state.Attrs.Add("animation", box value)
        state

    /// Root NavComponent to load
    [<CustomOperation("root")>]
    member _.Root(state: BuilderState, value: Browser.Types.HTMLElement) =
        state.Attrs.Add("root", box value)
        state

    /// Any parameters for the root component
    [<CustomOperation("rootParams")>]
    member _.RootParams(state: BuilderState, value: obj) =
        state.Attrs.Add("rootParams", box value)
        state

    /// If the nav component should allow for swipe-to-go-back.
    [<CustomOperation("swipeGesture")>]
    member _.SwipeGesture(state: BuilderState, value: bool) =
        state.Attrs.Add("swipe-gesture", box value)
        state

    [<CustomOperation("swipeGesture'")>]
    member _.SwipeGestureReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("swipe-gesture", box accessor)
        state

    /// Event fired when the nav has changed components
    [<CustomOperation("onIonNavDidChange")>]
    member _.OnIonNavDidChange(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonNavDidChange", box handler)
        state

    /// Event fired when the nav will change components
    [<CustomOperation("onIonNavWillChange")>]
    member _.OnIonNavWillChange(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonNavWillChange", box handler)
        state
