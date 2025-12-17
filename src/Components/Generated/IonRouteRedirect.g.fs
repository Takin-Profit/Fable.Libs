// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-route-redirect>
type IonRouteRedirectBuilder() =
    inherit IonBuilderBase("ion-route-redirect")

    [<CustomOperation("from")>]
    member _.From(state: BuilderState, value: string) =
        state.Attrs.Add("from", box value)
        state

    [<CustomOperation("onIonRouteRedirectChanged")>]
    member _.OnIonRouteRedirectChanged(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonRouteRedirectChanged", box value)
        state

    [<CustomOperation("to'")>]
    member _.To(state: BuilderState, value: string) =
        state.Attrs.Add("to", box value)
        state
