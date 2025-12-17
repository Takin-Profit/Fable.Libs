// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-item-options>
type IonItemOptionsBuilder() =
    inherit IonBuilderBase("ion-item-options")

    [<CustomOperation("onIonSwipe")>]
    member _.OnIonSwipe(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonSwipe", box value)
        state

    [<CustomOperation("side")>]
    member _.Side(state: BuilderState, value: string) =
        state.Attrs.Add("side", box value)
        state
