// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-app>
type IonAppBuilder() =
    inherit IonBuilderBase("ion-app")

    [<CustomOperation("setFocus")>]
    member _.SetFocus(state: BuilderState, value: obj array) =
        state.Attrs.Add("setFocus", box value)
        state
