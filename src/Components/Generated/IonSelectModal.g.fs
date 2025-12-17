// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-select-modal>
/// 
type IonSelectModalBuilder() =
    inherit IonBuilderBase("ion-select-modal")

    /// 
    [<CustomOperation("header")>]
    member _.Header(state: BuilderState, value: string) =
        state.Attrs.Add("header", box value)
        state

    /// 
    [<CustomOperation("multiple")>]
    member _.Multiple(state: BuilderState, value: bool) =
        state.Attrs.Add("multiple", box value)
        state

    [<CustomOperation("multiple'")>]
    member _.MultipleReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("multiple", box accessor)
        state

    /// 
    [<CustomOperation("options")>]
    member _.Options(state: BuilderState, value: string) =
        state.Attrs.Add("options", box value)
        state
