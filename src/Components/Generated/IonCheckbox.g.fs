// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-checkbox>
/// 
type IonCheckboxBuilder() =
    inherit IonBuilderBase("ion-checkbox")

    /// How to control the alignment of the checkbox and label on the cross axis. `"star
    [<CustomOperation("alignment")>]
    member _.Alignment(state: BuilderState, value: string) =
        state.Attrs.Add("alignment", box value)
        state

    /// If `true`, the checkbox is selected.
    [<CustomOperation("checked'")>]
    member _.Checked(state: BuilderState, value: bool) =
        state.Attrs.Add("checked", box value)
        state

    [<CustomOperation("checked''")>]
    member _.CheckedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("checked", box accessor)
        state

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// If `true`, the user cannot interact with the checkbox.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// Text that is placed under the checkbox label and displayed when an error is dete
    [<CustomOperation("errorText")>]
    member _.ErrorText(state: BuilderState, value: string) =
        state.Attrs.Add("error-text", box value)
        state

    /// Text that is placed under the checkbox label and displayed when no error is dete
    [<CustomOperation("helperText")>]
    member _.HelperText(state: BuilderState, value: string) =
        state.Attrs.Add("helper-text", box value)
        state

    /// If `true`, the checkbox will visually appear as indeterminate.
    [<CustomOperation("indeterminate")>]
    member _.Indeterminate(state: BuilderState, value: bool) =
        state.Attrs.Add("indeterminate", box value)
        state

    [<CustomOperation("indeterminate'")>]
    member _.IndeterminateReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("indeterminate", box accessor)
        state

    /// How to pack the label and checkbox within a line. `"start"`: The label and check
    [<CustomOperation("justify")>]
    member _.Justify(state: BuilderState, value: string) =
        state.Attrs.Add("justify", box value)
        state

    /// Where to place the label relative to the checkbox. `"start"`: The label will app
    [<CustomOperation("labelPlacement")>]
    member _.LabelPlacement(state: BuilderState, value: string) =
        state.Attrs.Add("label-placement", box value)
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

    /// If true, screen readers will announce it as a required field. This property work
    [<CustomOperation("required")>]
    member _.Required(state: BuilderState, value: bool) =
        state.Attrs.Add("required", box value)
        state

    [<CustomOperation("required'")>]
    member _.RequiredReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("required", box accessor)
        state

    /// The value of the checkbox does not mean if it's checked or not, use the `checked
    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state

    /// Emitted when the checkbox loses focus.
    [<CustomOperation("onIonBlur")>]
    member _.OnIonBlur(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonBlur", box handler)
        state

    /// Emitted when the checked property has changed as a result of a user action such 
    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, handler: (CustomEvent<obj> -> unit)) =
        state.Attrs.Add("onIonChange", box handler)
        state

    /// Emitted when the checkbox has focus.
    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonFocus", box handler)
        state
