// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-picker-legacy-column>
type IonPickerLegacyColumnBuilder() =
    inherit IonBuilderBase("ion-picker-legacy-column")

    [<CustomOperation("col")>]
    member _.Col(state: BuilderState, value: string) =
        state.Attrs.Add("col", box value)
        state
