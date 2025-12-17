// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-refresher>
type IonRefresherBuilder() =
    inherit IonBuilderBase("ion-refresher")

    [<CustomOperation("closeDuration")>]
    member _.CloseDuration(state: BuilderState, value: string) =
        state.Attrs.Add("closeDuration", box value)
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

    [<CustomOperation("onIonPull")>]
    member _.OnIonPull(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPull", box value)
        state

    [<CustomOperation("onIonRefresh")>]
    member _.OnIonRefresh(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonRefresh", box value)
        state

    [<CustomOperation("onIonStart")>]
    member _.OnIonStart(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonStart", box value)
        state

    [<CustomOperation("pullFactor")>]
    member _.PullFactor(state: BuilderState, value: float) =
        state.Attrs.Add("pullFactor", box value)
        state

    [<CustomOperation("pullMax")>]
    member _.PullMax(state: BuilderState, value: float) =
        state.Attrs.Add("pullMax", box value)
        state

    [<CustomOperation("pullMin")>]
    member _.PullMin(state: BuilderState, value: float) =
        state.Attrs.Add("pullMin", box value)
        state

    [<CustomOperation("snapbackDuration")>]
    member _.SnapbackDuration(state: BuilderState, value: string) =
        state.Attrs.Add("snapbackDuration", box value)
        state
