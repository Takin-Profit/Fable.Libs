// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-route>
/// 
type IonRouteBuilder() =
    inherit IonBuilderBase("ion-route")

    /// A navigation hook that is fired when the route tries to enter. Returning `true` 
    [<CustomOperation("beforeEnter")>]
    member _.BeforeEnter(state: BuilderState, value: obj) =
        state.Attrs.Add("beforeEnter", box value)
        state

    /// A navigation hook that is fired when the route tries to leave. Returning `true` 
    [<CustomOperation("beforeLeave")>]
    member _.BeforeLeave(state: BuilderState, value: obj) =
        state.Attrs.Add("beforeLeave", box value)
        state

    /// Name of the component to load/select in the navigation outlet (`ion-tabs`, `ion-
    [<CustomOperation("component'")>]
    member _.Component(state: BuilderState, value: string) =
        state.Attrs.Add("component", box value)
        state

    /// A key value `{ 'red': true, 'blue': 'white'}` containing props that should be pa
    [<CustomOperation("componentProps")>]
    member _.ComponentProps(state: BuilderState, value: obj) =
        state.Attrs.Add("componentProps", box value)
        state

    /// Relative path that needs to match in order for this route to apply.  Accepts pat
    [<CustomOperation("url")>]
    member _.Url(state: BuilderState, value: string) =
        state.Attrs.Add("url", box value)
        state

    /// Used internally by `ion-router` to know when this route did change.
    [<CustomOperation("onIonRouteDataChanged")>]
    member _.OnIonRouteDataChanged(state: BuilderState, handler: (CustomEvent<obj> -> unit)) =
        state.Attrs.Add("onIonRouteDataChanged", box handler)
        state
