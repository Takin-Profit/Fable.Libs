// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-item-options>
/// 
type IonItemOptionsBuilder() =
    inherit IonBuilderBase("ion-item-options")

    /// The side the option button should be on. Possible values: `"start"` and `"end"`.
    [<CustomOperation("side")>]
    member _.Side(state: BuilderState, value: string) =
        state.Attrs.Add("side", box value)
        state

    /// Emitted when the item has been fully swiped.
    [<CustomOperation("onIonSwipe")>]
    member _.OnIonSwipe(state: BuilderState, handler: (CustomEvent<obj> -> unit)) =
        state.Attrs.Add("onIonSwipe", box handler)
        state
