// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-item-divider>
/// 
type IonItemDividerBuilder() =
    inherit IonBuilderBase("ion-item-divider")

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

    /// When it's set to `true`, the item-divider will stay visible when it reaches the 
    [<CustomOperation("sticky")>]
    member _.Sticky(state: BuilderState, value: bool) =
        state.Attrs.Add("sticky", box value)
        state

    [<CustomOperation("sticky'")>]
    member _.StickyReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("sticky", box accessor)
        state

    /// Slot: end - Content is placed to the right of the divider text in LTR, and to the left in RTL.
    /// Usage: Add slot="end" attribute to child element
    [<CustomOperation("slotEnd")>]
    member _.SlotEnd(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="end" to the child
        state.Children.Add(content)
        state

    /// Slot: start - Content is placed to the left of the divider text in LTR, and to the right in RTL.
    /// Usage: Add slot="start" attribute to child element
    [<CustomOperation("slotStart")>]
    member _.SlotStart(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="start" to the child
        state.Children.Add(content)
        state
