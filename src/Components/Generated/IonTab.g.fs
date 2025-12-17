// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-tab>
/// 
type IonTabBuilder() =
    inherit IonBuilderBase("ion-tab")

    /// The component to display inside of the tab.
    [<CustomOperation("component'")>]
    member _.Component(state: BuilderState, value: Browser.Types.HTMLElement) =
        state.Attrs.Add("component", box value)
        state

    /// A tab id must be provided for each `ion-tab`. It's used internally to reference 
    [<CustomOperation("tab")>]
    member _.Tab(state: BuilderState, value: string) =
        state.Attrs.Add("tab", box value)
        state
