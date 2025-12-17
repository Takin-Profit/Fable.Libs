// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-router>
type IonRouterBuilder() =
    inherit IonBuilderBase("ion-router")

    [<CustomOperation("onIonRouteDidChange")>]
    member _.OnIonRouteDidChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonRouteDidChange", box value)
        state

    [<CustomOperation("onIonRouteWillChange")>]
    member _.OnIonRouteWillChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonRouteWillChange", box value)
        state

    [<CustomOperation("root")>]
    member _.Root(state: BuilderState, value: string) =
        state.Attrs.Add("root", box value)
        state

    [<CustomOperation("useHash")>]
    member _.UseHash(state: BuilderState, value: bool) =
        state.Attrs.Add("useHash", box value)
        state

    [<CustomOperation("useHash'")>]
    member _.UseHashReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("useHash", box accessor)
        state
