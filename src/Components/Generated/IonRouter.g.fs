// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-router>
/// 
type IonRouterBuilder() =
    inherit IonBuilderBase("ion-router")

    /// The root path to use when matching URLs. By default, this is set to "/", but you
    [<CustomOperation("root")>]
    member _.Root(state: BuilderState, value: string) =
        state.Attrs.Add("root", box value)
        state

    /// The router can work in two "modes": - With hash: `/index.html#/path/to/page` - W
    [<CustomOperation("useHash")>]
    member _.UseHash(state: BuilderState, value: bool) =
        state.Attrs.Add("use-hash", box value)
        state

    [<CustomOperation("useHash'")>]
    member _.UseHashReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("use-hash", box accessor)
        state

    /// Emitted when the route had changed
    [<CustomOperation("onIonRouteDidChange")>]
    member _.OnIonRouteDidChange(state: BuilderState, handler: (CustomEvent<RouterEventDetail> -> unit)) =
        state.Attrs.Add("onIonRouteDidChange", box handler)
        state

    /// Event emitted when the route is about to change
    [<CustomOperation("onIonRouteWillChange")>]
    member _.OnIonRouteWillChange(state: BuilderState, handler: (CustomEvent<RouterEventDetail> -> unit)) =
        state.Attrs.Add("onIonRouteWillChange", box handler)
        state
