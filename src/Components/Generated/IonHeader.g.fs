// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-header>
/// 
type IonHeaderBuilder() =
    inherit IonBuilderBase("ion-header")

    /// Describes the scroll effect that will be applied to the header. Only applies in 
    [<CustomOperation("collapse")>]
    member _.Collapse(state: BuilderState, value: string) =
        state.Attrs.Add("collapse", box value)
        state

    /// The mode determines which platform styles to use.
    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("modeStr")>]
    member _.ModeStr(state: BuilderState, value: string) =
        state.Attrs.Add("mode", box value)
        state

    /// If `true`, the header will be translucent. Only applies when the mode is `"ios"`
    [<CustomOperation("translucent")>]
    member _.Translucent(state: BuilderState, value: bool) =
        state.Attrs.Add("translucent", box value)
        state

    [<CustomOperation("translucent'")>]
    member _.TranslucentReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("translucent", box accessor)
        state
