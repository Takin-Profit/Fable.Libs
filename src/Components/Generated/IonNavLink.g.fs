// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-nav-link>
type IonNavLinkBuilder() =
    inherit IonBuilderBase("ion-nav-link")

    [<CustomOperation("component")>]
    member _.Component(state: BuilderState, value: string) =
        state.Attrs.Add("component", box value)
        state

    [<CustomOperation("componentProps")>]
    member _.ComponentProps(state: BuilderState, value: string) =
        state.Attrs.Add("componentProps", box value)
        state

    [<CustomOperation("routerAnimation")>]
    member _.RouterAnimation(state: BuilderState, value: string) =
        state.Attrs.Add("routerAnimation", box value)
        state

    [<CustomOperation("routerDirection")>]
    member _.RouterDirection(state: BuilderState, value: RouterDirection) =
        state.Attrs.Add("routerDirection", box value)
        state
