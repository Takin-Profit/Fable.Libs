// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-split-pane>
type IonSplitPaneBuilder() =
    inherit IonBuilderBase("ion-split-pane")

    [<CustomOperation("contentId")>]
    member _.ContentId(state: BuilderState, value: string) =
        state.Attrs.Add("contentId", box value)
        state

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("onIonSplitPaneVisible")>]
    member _.OnIonSplitPaneVisible(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonSplitPaneVisible", box value)
        state

    [<CustomOperation("when'")>]
    member _.When(state: BuilderState, value: bool) =
        state.Attrs.Add("when", box value)
        state

    [<CustomOperation("when''")>]
    member _.WhenReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("when", box accessor)
        state
