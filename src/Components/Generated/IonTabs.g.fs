// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-tabs>
type IonTabsBuilder() =
    inherit IonBuilderBase("ion-tabs")

    [<CustomOperation("onIonTabsDidChange")>]
    member _.OnIonTabsDidChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonTabsDidChange", box value)
        state

    [<CustomOperation("onIonTabsWillChange")>]
    member _.OnIonTabsWillChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonTabsWillChange", box value)
        state
