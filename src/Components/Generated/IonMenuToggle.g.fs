// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-menu-toggle>
type IonMenuToggleBuilder() =
    inherit IonBuilderBase("ion-menu-toggle")

    [<CustomOperation("autoHide")>]
    member _.AutoHide(state: BuilderState, value: bool) =
        state.Attrs.Add("autoHide", box value)
        state

    [<CustomOperation("autoHide'")>]
    member _.AutoHideReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("autoHide", box accessor)
        state

    [<CustomOperation("menu")>]
    member _.Menu(state: BuilderState, value: string) =
        state.Attrs.Add("menu", box value)
        state
