// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-item-sliding>
type IonItemSlidingBuilder() =
    inherit IonBuilderBase("ion-item-sliding")

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("onIonDrag")>]
    member _.OnIonDrag(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonDrag", box value)
        state
