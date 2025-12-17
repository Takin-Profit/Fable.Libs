// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-menu-toggle>
/// 
type IonMenuToggleBuilder() =
    inherit IonBuilderBase("ion-menu-toggle")

    /// Automatically hides the content when the corresponding menu is not active.  By d
    [<CustomOperation("autoHide")>]
    member _.AutoHide(state: BuilderState, value: bool) =
        state.Attrs.Add("auto-hide", box value)
        state

    [<CustomOperation("autoHide'")>]
    member _.AutoHideReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("auto-hide", box accessor)
        state

    /// Optional property that maps to a Menu's `menuId` prop. Can also be `start` or `e
    [<CustomOperation("menu")>]
    member _.Menu(state: BuilderState, value: string) =
        state.Attrs.Add("menu", box value)
        state
