// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-refresher>
/// 
type IonRefresherBuilder() =
    inherit IonBuilderBase("ion-refresher")

    /// Time it takes to close the refresher. Does not apply when the refresher content 
    [<CustomOperation("closeDuration")>]
    member _.CloseDuration(state: BuilderState, value: string) =
        state.Attrs.Add("close-duration", box value)
        state

    /// If `true`, the refresher will be hidden.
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

    /// How much to multiply the pull speed by. To slow the pull animation down, pass a 
    [<CustomOperation("pullFactor")>]
    member _.PullFactor(state: BuilderState, value: float) =
        state.Attrs.Add("pull-factor", box value)
        state

    /// The maximum distance of the pull until the refresher will automatically go into 
    [<CustomOperation("pullMax")>]
    member _.PullMax(state: BuilderState, value: float) =
        state.Attrs.Add("pull-max", box value)
        state

    /// The minimum distance the user must pull down until the refresher will go into th
    [<CustomOperation("pullMin")>]
    member _.PullMin(state: BuilderState, value: float) =
        state.Attrs.Add("pull-min", box value)
        state

    /// Time it takes the refresher to snap back to the `refreshing` state. Does not app
    [<CustomOperation("snapbackDuration")>]
    member _.SnapbackDuration(state: BuilderState, value: string) =
        state.Attrs.Add("snapback-duration", box value)
        state

    /// Emitted while the user is pulling down the content and exposing the refresher.
    [<CustomOperation("onIonPull")>]
    member _.OnIonPull(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPull", box handler)
        state

    /// Emitted when the user lets go of the content and has pulled down further than th
    [<CustomOperation("onIonRefresh")>]
    member _.OnIonRefresh(state: BuilderState, handler: (CustomEvent<RefresherEventDetail> -> unit)) =
        state.Attrs.Add("onIonRefresh", box handler)
        state

    /// Emitted when the user begins to start pulling down.
    [<CustomOperation("onIonStart")>]
    member _.OnIonStart(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonStart", box handler)
        state
