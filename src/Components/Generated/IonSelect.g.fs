// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-select>
/// 
type IonSelectBuilder() =
    inherit IonBuilderBase("ion-select")

    /// The text to display on the cancel button.
    [<CustomOperation("cancelText")>]
    member _.CancelText(state: BuilderState, value: string) =
        state.Attrs.Add("cancel-text", box value)
        state

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// This property allows developers to specify a custom function or property name fo
    [<CustomOperation("compareWith")>]
    member _.CompareWith(state: BuilderState, value: obj) =
        state.Attrs.Add("compare-with", box value)
        state

    /// If `true`, the user cannot interact with the select.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// Text that is placed under the select and displayed when an error is detected.
    [<CustomOperation("errorText")>]
    member _.ErrorText(state: BuilderState, value: string) =
        state.Attrs.Add("error-text", box value)
        state

    /// The toggle icon to show when the select is open. If defined, the icon rotation b
    [<CustomOperation("expandedIcon")>]
    member _.ExpandedIcon(state: BuilderState, value: string) =
        state.Attrs.Add("expanded-icon", box value)
        state

    /// The fill for the item. If `"solid"` the item will have a background. If `"outlin
    [<CustomOperation("fill")>]
    member _.Fill(state: BuilderState, value: string) =
        state.Attrs.Add("fill", box value)
        state

    /// Text that is placed under the select and displayed when no error is detected.
    [<CustomOperation("helperText")>]
    member _.HelperText(state: BuilderState, value: string) =
        state.Attrs.Add("helper-text", box value)
        state

    /// The interface the select should use: `action-sheet`, `popover`, `alert`, or `mod
    [<CustomOperation("interface'")>]
    member _.Interface(state: BuilderState, value: string) =
        state.Attrs.Add("interface", box value)
        state

    /// Any additional options that the `alert`, `action-sheet` or `popover` interface c
    [<CustomOperation("interfaceOptions")>]
    member _.InterfaceOptions(state: BuilderState, value: string) =
        state.Attrs.Add("interface-options", box value)
        state

    /// How to pack the label and select within a line. `justify` does not apply when th
    [<CustomOperation("justify")>]
    member _.Justify(state: BuilderState, value: string) =
        state.Attrs.Add("justify", box value)
        state

    /// The visible label associated with the select.  Use this if you need to render a 
    [<CustomOperation("label")>]
    member _.Label(state: BuilderState, value: string) =
        state.Attrs.Add("label", box value)
        state

    /// Where to place the label relative to the select. `"start"`: The label will appea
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

    /// If `true`, the select can accept multiple values.
    [<CustomOperation("multiple")>]
    member _.Multiple(state: BuilderState, value: bool) =
        state.Attrs.Add("multiple", box value)
        state

    [<CustomOperation("multiple'")>]
    member _.MultipleReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("multiple", box accessor)
        state

    /// The name of the control, which is submitted with the form data.
    [<CustomOperation("name")>]
    member _.Name(state: BuilderState, value: string) =
        state.Attrs.Add("name", box value)
        state

    /// The text to display on the ok button.
    [<CustomOperation("okText")>]
    member _.OkText(state: BuilderState, value: string) =
        state.Attrs.Add("ok-text", box value)
        state

    /// The text to display when the select is empty.
    [<CustomOperation("placeholder")>]
    member _.Placeholder(state: BuilderState, value: string) =
        state.Attrs.Add("placeholder", box value)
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

    /// The text to display instead of the selected option's value.
    [<CustomOperation("selectedText")>]
    member _.SelectedText(state: BuilderState, value: string) =
        state.Attrs.Add("selected-text", box value)
        state

    /// The shape of the select. If "round" it will have an increased border radius.
    [<CustomOperation("shape")>]
    member _.Shape(state: BuilderState, value: ButtonShape) =
        state.Attrs.Add("shape", box value)
        state

    [<CustomOperation("shapeStr")>]
    member _.ShapeStr(state: BuilderState, value: string) =
        state.Attrs.Add("shape", box value)
        state

    /// The toggle icon to use. Defaults to `chevronExpand` for `ios` mode, or `caretDow
    [<CustomOperation("toggleIcon")>]
    member _.ToggleIcon(state: BuilderState, value: string) =
        state.Attrs.Add("toggle-icon", box value)
        state

    /// The value of the select.
    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state

    /// Emitted when the select loses focus.
    [<CustomOperation("onIonBlur")>]
    member _.OnIonBlur(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonBlur", box handler)
        state

    /// Emitted when the selection is cancelled.
    [<CustomOperation("onIonCancel")>]
    member _.OnIonCancel(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonCancel", box handler)
        state

    /// Emitted when the value has changed.  This event will not emit when programmatica
    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, handler: (CustomEvent<obj> -> unit)) =
        state.Attrs.Add("onIonChange", box handler)
        state

    /// Emitted when the overlay is dismissed.
    [<CustomOperation("onIonDismiss")>]
    member _.OnIonDismiss(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonDismiss", box handler)
        state

    /// Emitted when the select has focus.
    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonFocus", box handler)
        state

    /// Slot: end - Content to display at the trailing edge of the select.
    /// Usage: Add slot="end" attribute to child element
    [<CustomOperation("slotEnd")>]
    member _.SlotEnd(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="end" to the child
        state.Children.Add(content)
        state

    /// Slot: label - The label text to associate with the select. Use the `labelPlacement` property to control where the label is placed relative to the select. Use this if you need to render a label with custom HTML.
    /// Usage: Add slot="label" attribute to child element
    [<CustomOperation("slotLabel")>]
    member _.SlotLabel(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="label" to the child
        state.Children.Add(content)
        state

    /// Slot: start - Content to display at the leading edge of the select.
    /// Usage: Add slot="start" attribute to child element
    [<CustomOperation("slotStart")>]
    member _.SlotStart(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="start" to the child
        state.Children.Add(content)
        state
