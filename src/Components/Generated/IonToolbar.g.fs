// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-toolbar>
/// 
type IonToolbarBuilder() =
    inherit IonBuilderBase("ion-toolbar")

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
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

    /// Slot: end - Content is placed to the right of the toolbar text in LTR, and to the left in RTL.
    /// Usage: Add slot="end" attribute to child element
    [<CustomOperation("slotEnd")>]
    member _.SlotEnd(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="end" to the child
        state.Children.Add(content)
        state

    /// Slot: primary - Content is placed to the right of the toolbar text in `ios` mode, and to the far right in `md` mode.
    /// Usage: Add slot="primary" attribute to child element
    [<CustomOperation("slotPrimary")>]
    member _.SlotPrimary(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="primary" to the child
        state.Children.Add(content)
        state

    /// Slot: secondary - Content is placed to the left of the toolbar text in `ios` mode, and directly to the right in `md` mode.
    /// Usage: Add slot="secondary" attribute to child element
    [<CustomOperation("slotSecondary")>]
    member _.SlotSecondary(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="secondary" to the child
        state.Children.Add(content)
        state

    /// Slot: start - Content is placed to the left of the toolbar text in LTR, and to the right in RTL.
    /// Usage: Add slot="start" attribute to child element
    [<CustomOperation("slotStart")>]
    member _.SlotStart(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="start" to the child
        state.Children.Add(content)
        state
