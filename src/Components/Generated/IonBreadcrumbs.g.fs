// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-breadcrumbs>
/// 
type IonBreadcrumbsBuilder() =
    inherit IonBuilderBase("ion-breadcrumbs")

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// The number of breadcrumbs to show after the collapsed indicator. If `itemsBefore
    [<CustomOperation("itemsAfterCollapse")>]
    member _.ItemsAfterCollapse(state: BuilderState, value: float) =
        state.Attrs.Add("items-after-collapse", box value)
        state

    /// The number of breadcrumbs to show before the collapsed indicator. If `itemsBefor
    [<CustomOperation("itemsBeforeCollapse")>]
    member _.ItemsBeforeCollapse(state: BuilderState, value: float) =
        state.Attrs.Add("items-before-collapse", box value)
        state

    /// The maximum number of breadcrumbs to show before collapsing.
    [<CustomOperation("maxItems")>]
    member _.MaxItems(state: BuilderState, value: float) =
        state.Attrs.Add("max-items", box value)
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

    /// Emitted when the collapsed indicator is clicked on.
    [<CustomOperation("onIonCollapsedClick")>]
    member _.OnIonCollapsedClick(state: BuilderState, handler: (CustomEvent<BreadcrumbCollapsedClickEventDetail> -> unit)) =
        state.Attrs.Add("onIonCollapsedClick", box handler)
        state
