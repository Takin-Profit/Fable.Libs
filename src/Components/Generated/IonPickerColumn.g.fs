// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-picker-column>
/// 
type IonPickerColumnBuilder() =
    inherit IonBuilderBase("ion-picker-column")

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// If `true`, the user cannot interact with the picker.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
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

    /// The selected option in the picker.
    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: float) =
        state.Attrs.Add("value", box value)
        state

    /// Emitted when the value has changed.  This event will not emit when programmatica
    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, handler: (CustomEvent<PickerColumnChangeEventDetail> -> unit)) =
        state.Attrs.Add("onIonChange", box handler)
        state

    /// Slot: prefix - Content to show on the left side of the picker options.
    /// Usage: Add slot="prefix" attribute to child element
    [<CustomOperation("slotPrefix")>]
    member _.SlotPrefix(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="prefix" to the child
        state.Children.Add(content)
        state

    /// Slot: suffix - Content to show on the right side of the picker options.
    /// Usage: Add slot="suffix" attribute to child element
    [<CustomOperation("slotSuffix")>]
    member _.SlotSuffix(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="suffix" to the child
        state.Children.Add(content)
        state
