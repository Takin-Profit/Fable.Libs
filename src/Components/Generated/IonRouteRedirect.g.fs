// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-route-redirect>
/// 
type IonRouteRedirectBuilder() =
    inherit IonBuilderBase("ion-route-redirect")

    /// A redirect route, redirects "from" a URL "to" another URL. This property is that
    [<CustomOperation("from")>]
    member _.From(state: BuilderState, value: string) =
        state.Attrs.Add("from", box value)
        state

    /// A redirect route, redirects "from" a URL "to" another URL. This property is that
    [<CustomOperation("to'")>]
    member _.To(state: BuilderState, value: string) =
        state.Attrs.Add("to", box value)
        state

    /// Internal event that fires when any value of this rule is added/removed from the 
    [<CustomOperation("onIonRouteRedirectChanged")>]
    member _.OnIonRouteRedirectChanged(state: BuilderState, handler: (CustomEvent<obj> -> unit)) =
        state.Attrs.Add("onIonRouteRedirectChanged", box handler)
        state
