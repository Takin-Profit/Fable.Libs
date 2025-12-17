// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-split-pane>
/// 
type IonSplitPaneBuilder() =
    inherit IonBuilderBase("ion-split-pane")

    /// The `id` of the main content. When using a router this is typically `ion-router-
    [<CustomOperation("contentId")>]
    member _.ContentId(state: BuilderState, value: string) =
        state.Attrs.Add("content-id", box value)
        state

    /// If `true`, the split pane will be hidden.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// When the split-pane should be shown. Can be a CSS media query expression, or a s
    [<CustomOperation("when'")>]
    member _.When(state: BuilderState, value: bool) =
        state.Attrs.Add("when", box value)
        state

    [<CustomOperation("when''")>]
    member _.WhenReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("when", box accessor)
        state

    /// Expression to be called when the split-pane visibility has changed
    [<CustomOperation("onIonSplitPaneVisible")>]
    member _.OnIonSplitPaneVisible(state: BuilderState, handler: (CustomEvent<obj> -> unit)) =
        state.Attrs.Add("onIonSplitPaneVisible", box handler)
        state
