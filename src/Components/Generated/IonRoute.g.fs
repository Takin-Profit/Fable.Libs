// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-route>
type IonRouteBuilder() =
    inherit IonBuilderBase("ion-route")

    [<CustomOperation("beforeEnter")>]
    member _.BeforeEnter(state: BuilderState, value: string) =
        state.Attrs.Add("beforeEnter", box value)
        state

    [<CustomOperation("beforeLeave")>]
    member _.BeforeLeave(state: BuilderState, value: string) =
        state.Attrs.Add("beforeLeave", box value)
        state

    [<CustomOperation("component")>]
    member _.Component(state: BuilderState, value: string) =
        state.Attrs.Add("component", box value)
        state

    [<CustomOperation("componentProps")>]
    member _.ComponentProps(state: BuilderState, value: string) =
        state.Attrs.Add("componentProps", box value)
        state

    [<CustomOperation("onIonRouteDataChanged")>]
    member _.OnIonRouteDataChanged(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonRouteDataChanged", box value)
        state

    [<CustomOperation("url")>]
    member _.Url(state: BuilderState, value: string) =
        state.Attrs.Add("url", box value)
        state
