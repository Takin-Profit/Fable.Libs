// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-range>
/// 
type IonRangeBuilder() =
    inherit IonBuilderBase("ion-range")

    /// The start position of the range active bar. This feature is only available with 
    [<CustomOperation("activeBarStart")>]
    member _.ActiveBarStart(state: BuilderState, value: float) =
        state.Attrs.Add("active-bar-start", box value)
        state

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// How long, in milliseconds, to wait to trigger the `ionInput` event after each ch
    [<CustomOperation("debounce")>]
    member _.Debounce(state: BuilderState, value: float) =
        state.Attrs.Add("debounce", box value)
        state

    /// If `true`, the user cannot interact with the range.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// Show two knobs.
    [<CustomOperation("dualKnobs")>]
    member _.DualKnobs(state: BuilderState, value: bool) =
        state.Attrs.Add("dual-knobs", box value)
        state

    [<CustomOperation("dualKnobs'")>]
    member _.DualKnobsReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("dual-knobs", box accessor)
        state

    /// The text to display as the control's label. Use this over the `label` slot if yo
    [<CustomOperation("label")>]
    member _.Label(state: BuilderState, value: string) =
        state.Attrs.Add("label", box value)
        state

    /// Where to place the label relative to the range. `"start"`: The label will appear
    [<CustomOperation("labelPlacement")>]
    member _.LabelPlacement(state: BuilderState, value: string) =
        state.Attrs.Add("label-placement", box value)
        state

    /// Maximum integer value of the range.
    [<CustomOperation("max")>]
    member _.Max(state: BuilderState, value: float) =
        state.Attrs.Add("max", box value)
        state

    /// Minimum integer value of the range.
    [<CustomOperation("min")>]
    member _.Min(state: BuilderState, value: float) =
        state.Attrs.Add("min", box value)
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

    /// The name of the control, which is submitted with the form data.
    [<CustomOperation("name")>]
    member _.Name(state: BuilderState, value: string) =
        state.Attrs.Add("name", box value)
        state

    /// If `true`, a pin with integer value is shown when the knob is pressed.
    [<CustomOperation("pin")>]
    member _.Pin(state: BuilderState, value: bool) =
        state.Attrs.Add("pin", box value)
        state

    [<CustomOperation("pin'")>]
    member _.PinReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("pin", box accessor)
        state

    /// A callback used to format the pin text. By default the pin text is set to `Math.
    [<CustomOperation("pinFormatter")>]
    member _.PinFormatter(state: BuilderState, value: obj) =
        state.Attrs.Add("pinFormatter", box value)
        state

    /// If `true`, the knob snaps to tick marks evenly spaced based on the step property
    [<CustomOperation("snaps")>]
    member _.Snaps(state: BuilderState, value: bool) =
        state.Attrs.Add("snaps", box value)
        state

    [<CustomOperation("snaps'")>]
    member _.SnapsReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("snaps", box accessor)
        state

    /// Specifies the value granularity.
    [<CustomOperation("step")>]
    member _.Step(state: BuilderState, value: float) =
        state.Attrs.Add("step", box value)
        state

    /// If `true`, tick marks are displayed based on the step value. Only applies when `
    [<CustomOperation("ticks")>]
    member _.Ticks(state: BuilderState, value: bool) =
        state.Attrs.Add("ticks", box value)
        state

    [<CustomOperation("ticks'")>]
    member _.TicksReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("ticks", box accessor)
        state

    /// the value of the range.
    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: float) =
        state.Attrs.Add("value", box value)
        state

    /// Emitted when the range loses focus.
    [<CustomOperation("onIonBlur")>]
    member _.OnIonBlur(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonBlur", box handler)
        state

    /// The `ionChange` event is fired for `<ion-range>` elements when the user modifies
    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, handler: (CustomEvent<RangeChangeEventDetail> -> unit)) =
        state.Attrs.Add("onIonChange", box handler)
        state

    /// Emitted when the range has focus.
    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonFocus", box handler)
        state

    /// The `ionInput` event is fired for `<ion-range>` elements when the value is modif
    [<CustomOperation("onIonInput")>]
    member _.OnIonInput(state: BuilderState, handler: (CustomEvent<RangeChangeEventDetail> -> unit)) =
        state.Attrs.Add("onIonInput", box handler)
        state

    /// Emitted when the user finishes moving the range knob, whether through mouse drag
    [<CustomOperation("onIonKnobMoveEnd")>]
    member _.OnIonKnobMoveEnd(state: BuilderState, handler: (CustomEvent<RangeKnobMoveEndEventDetail> -> unit)) =
        state.Attrs.Add("onIonKnobMoveEnd", box handler)
        state

    /// Emitted when the user starts moving the range knob, whether through mouse drag, 
    [<CustomOperation("onIonKnobMoveStart")>]
    member _.OnIonKnobMoveStart(state: BuilderState, handler: (CustomEvent<RangeKnobMoveStartEventDetail> -> unit)) =
        state.Attrs.Add("onIonKnobMoveStart", box handler)
        state

    /// Slot: end - Content is placed to the right of the range slider in LTR, and to the left in RTL.
    /// Usage: Add slot="end" attribute to child element
    [<CustomOperation("slotEnd")>]
    member _.SlotEnd(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="end" to the child
        state.Children.Add(content)
        state

    /// Slot: label - The label text to associate with the range. Use the "labelPlacement" property to control where the label is placed relative to the range.
    /// Usage: Add slot="label" attribute to child element
    [<CustomOperation("slotLabel")>]
    member _.SlotLabel(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="label" to the child
        state.Children.Add(content)
        state

    /// Slot: start - Content is placed to the left of the range slider in LTR, and to the right in RTL.
    /// Usage: Add slot="start" attribute to child element
    [<CustomOperation("slotStart")>]
    member _.SlotStart(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="start" to the child
        state.Children.Add(content)
        state
