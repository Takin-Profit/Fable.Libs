// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-breadcrumbs>
type IonBreadcrumbsBuilder() =
    inherit IonBuilderBase("ion-breadcrumbs")

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
        state

    [<CustomOperation("itemsAfterCollapse")>]
    member _.ItemsAfterCollapse(state: BuilderState, value: float) =
        state.Attrs.Add("itemsAfterCollapse", box value)
        state

    [<CustomOperation("itemsBeforeCollapse")>]
    member _.ItemsBeforeCollapse(state: BuilderState, value: float) =
        state.Attrs.Add("itemsBeforeCollapse", box value)
        state

    [<CustomOperation("maxItems")>]
    member _.MaxItems(state: BuilderState, value: float) =
        state.Attrs.Add("maxItems", box value)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("onIonCollapsedClick")>]
    member _.OnIonCollapsedClick(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonCollapsedClick", box value)
        state
