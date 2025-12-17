// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-datetime-button>
/// 
type IonDatetimeButtonBuilder() =
    inherit IonBuilderBase("ion-datetime-button")

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// The ID of the `ion-datetime` instance associated with the datetime button.
    [<CustomOperation("datetime")>]
    member _.Datetime(state: BuilderState, value: string) =
        state.Attrs.Add("datetime", box value)
        state

    /// If `true`, the user cannot interact with the button.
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

    /// Slot: date-target - Content displayed inside of the date button.
    /// Usage: Add slot="date-target" attribute to child element
    [<CustomOperation("slotDateTarget")>]
    member _.SlotDateTarget(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="date-target" to the child
        state.Children.Add(content)
        state

    /// Slot: time-target - Content displayed inside of the time button.
    /// Usage: Add slot="time-target" attribute to child element
    [<CustomOperation("slotTimeTarget")>]
    member _.SlotTimeTarget(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="time-target" to the child
        state.Children.Add(content)
        state
