// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-list>
/// 
type IonListBuilder() =
    inherit IonBuilderBase("ion-list")

    /// If `true`, the list will have margin around it and rounded corners.
    [<CustomOperation("inset")>]
    member _.Inset(state: BuilderState, value: bool) =
        state.Attrs.Add("inset", box value)
        state

    [<CustomOperation("inset'")>]
    member _.InsetReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("inset", box accessor)
        state

    /// How the bottom border should be displayed on all items.
    [<CustomOperation("lines")>]
    member _.Lines(state: BuilderState, value: string) =
        state.Attrs.Add("lines", box value)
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
