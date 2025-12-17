// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-reorder-group>
type IonReorderGroupBuilder() =
    inherit IonBuilderBase("ion-reorder-group")

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("onIonItemReorder")>]
    member _.OnIonItemReorder(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonItemReorder", box value)
        state

    [<CustomOperation("onIonReorderEnd")>]
    member _.OnIonReorderEnd(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonReorderEnd", box value)
        state

    [<CustomOperation("onIonReorderMove")>]
    member _.OnIonReorderMove(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonReorderMove", box value)
        state

    [<CustomOperation("onIonReorderStart")>]
    member _.OnIonReorderStart(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonReorderStart", box value)
        state
