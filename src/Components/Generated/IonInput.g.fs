// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-input>
/// 
type IonInputBuilder() =
    inherit IonBuilderBase("ion-input")

    /// Indicates whether and how the text value should be automatically capitalized as 
    [<CustomOperation("autocapitalize")>]
    member _.Autocapitalize(state: BuilderState, value: string) =
        state.Attrs.Add("autocapitalize", box value)
        state

    /// Indicates whether the value of the control can be automatically completed by the
    [<CustomOperation("autocomplete")>]
    member _.Autocomplete(state: BuilderState, value: string) =
        state.Attrs.Add("autocomplete", box value)
        state

    /// Whether auto correction should be enabled when the user is entering/editing the 
    [<CustomOperation("autocorrect")>]
    member _.Autocorrect(state: BuilderState, value: string) =
        state.Attrs.Add("autocorrect", box value)
        state

    /// Sets the [`autofocus` attribute](https://developer.mozilla.org/en-US/docs/Web/HT
    [<CustomOperation("autofocus")>]
    member _.Autofocus(state: BuilderState, value: bool) =
        state.Attrs.Add("autofocus", box value)
        state

    [<CustomOperation("autofocus'")>]
    member _.AutofocusReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("autofocus", box accessor)
        state

    /// If `true`, a clear icon will appear in the input when there is a value. Clicking
    [<CustomOperation("clearInput")>]
    member _.ClearInput(state: BuilderState, value: bool) =
        state.Attrs.Add("clear-input", box value)
        state

    [<CustomOperation("clearInput'")>]
    member _.ClearInputReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("clear-input", box accessor)
        state

    /// The icon to use for the clear button. Only applies when `clearInput` is set to `
    [<CustomOperation("clearInputIcon")>]
    member _.ClearInputIcon(state: BuilderState, value: string) =
        state.Attrs.Add("clear-input-icon", box value)
        state

    /// If `true`, the value will be cleared after focus upon edit. Defaults to `true` w
    [<CustomOperation("clearOnEdit")>]
    member _.ClearOnEdit(state: BuilderState, value: bool) =
        state.Attrs.Add("clear-on-edit", box value)
        state

    [<CustomOperation("clearOnEdit'")>]
    member _.ClearOnEditReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("clear-on-edit", box accessor)
        state

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// If `true`, a character counter will display the ratio of characters used and the
    [<CustomOperation("counter")>]
    member _.Counter(state: BuilderState, value: bool) =
        state.Attrs.Add("counter", box value)
        state

    [<CustomOperation("counter'")>]
    member _.CounterReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("counter", box accessor)
        state

    /// A callback used to format the counter text. By default the counter text is set t
    [<CustomOperation("counterFormatter")>]
    member _.CounterFormatter(state: BuilderState, value: obj) =
        state.Attrs.Add("counterFormatter", box value)
        state

    /// Set the amount of time, in milliseconds, to wait to trigger the `ionInput` event
    [<CustomOperation("debounce")>]
    member _.Debounce(state: BuilderState, value: float) =
        state.Attrs.Add("debounce", box value)
        state

    /// If `true`, the user cannot interact with the input.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// A hint to the browser for which enter key to display. Possible values: `"enter"`
    [<CustomOperation("enterkeyhint")>]
    member _.Enterkeyhint(state: BuilderState, value: string) =
        state.Attrs.Add("enterkeyhint", box value)
        state

    /// Text that is placed under the input and displayed when an error is detected.
    [<CustomOperation("errorText")>]
    member _.ErrorText(state: BuilderState, value: string) =
        state.Attrs.Add("error-text", box value)
        state

    /// The fill for the item. If `"solid"` the item will have a background. If `"outlin
    [<CustomOperation("fill")>]
    member _.Fill(state: BuilderState, value: string) =
        state.Attrs.Add("fill", box value)
        state

    /// Text that is placed under the input and displayed when no error is detected.
    [<CustomOperation("helperText")>]
    member _.HelperText(state: BuilderState, value: string) =
        state.Attrs.Add("helper-text", box value)
        state

    /// A hint to the browser for which keyboard to display. Possible values: `"none"`, 
    [<CustomOperation("inputmode")>]
    member _.Inputmode(state: BuilderState, value: string) =
        state.Attrs.Add("inputmode", box value)
        state

    /// The visible label associated with the input.  Use this if you need to render a p
    [<CustomOperation("label")>]
    member _.Label(state: BuilderState, value: string) =
        state.Attrs.Add("label", box value)
        state

    /// Where to place the label relative to the input. `"start"`: The label will appear
    [<CustomOperation("labelPlacement")>]
    member _.LabelPlacement(state: BuilderState, value: string) =
        state.Attrs.Add("label-placement", box value)
        state

    /// The maximum value, which must not be less than its minimum (min attribute) value
    [<CustomOperation("max")>]
    member _.Max(state: BuilderState, value: float) =
        state.Attrs.Add("max", box value)
        state

    /// If the value of the type attribute is `text`, `email`, `search`, `password`, `te
    [<CustomOperation("maxlength")>]
    member _.Maxlength(state: BuilderState, value: float) =
        state.Attrs.Add("maxlength", box value)
        state

    /// The minimum value, which must not be greater than its maximum (max attribute) va
    [<CustomOperation("min")>]
    member _.Min(state: BuilderState, value: float) =
        state.Attrs.Add("min", box value)
        state

    /// If the value of the type attribute is `text`, `email`, `search`, `password`, `te
    [<CustomOperation("minlength")>]
    member _.Minlength(state: BuilderState, value: float) =
        state.Attrs.Add("minlength", box value)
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

    /// If `true`, the user can enter more than one value. This attribute applies when t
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

    /// A regular expression that the value is checked against. The pattern must match t
    [<CustomOperation("pattern")>]
    member _.Pattern(state: BuilderState, value: string) =
        state.Attrs.Add("pattern", box value)
        state

    /// Instructional text that shows before the input has a value. This property applie
    [<CustomOperation("placeholder")>]
    member _.Placeholder(state: BuilderState, value: string) =
        state.Attrs.Add("placeholder", box value)
        state

    /// If `true`, the user cannot modify the value.
    [<CustomOperation("readonly")>]
    member _.Readonly(state: BuilderState, value: bool) =
        state.Attrs.Add("readonly", box value)
        state

    [<CustomOperation("readonly'")>]
    member _.ReadonlyReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("readonly", box accessor)
        state

    /// If `true`, the user must fill in a value before submitting a form.
    [<CustomOperation("required")>]
    member _.Required(state: BuilderState, value: bool) =
        state.Attrs.Add("required", box value)
        state

    [<CustomOperation("required'")>]
    member _.RequiredReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("required", box accessor)
        state

    /// The shape of the input. If "round" it will have an increased border radius.
    [<CustomOperation("shape")>]
    member _.Shape(state: BuilderState, value: ButtonShape) =
        state.Attrs.Add("shape", box value)
        state

    [<CustomOperation("shapeStr")>]
    member _.ShapeStr(state: BuilderState, value: string) =
        state.Attrs.Add("shape", box value)
        state

    /// If `true`, the element will have its spelling and grammar checked.
    [<CustomOperation("spellcheck")>]
    member _.Spellcheck(state: BuilderState, value: bool) =
        state.Attrs.Add("spellcheck", box value)
        state

    [<CustomOperation("spellcheck'")>]
    member _.SpellcheckReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("spellcheck", box accessor)
        state

    /// Works with the min and max attributes to limit the increments at which a value c
    [<CustomOperation("step")>]
    member _.Step(state: BuilderState, value: string) =
        state.Attrs.Add("step", box value)
        state

    /// The type of control to display. The default type is text.
    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state

    /// The value of the input.
    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state

    /// Emitted when the input loses focus.
    [<CustomOperation("onIonBlur")>]
    member _.OnIonBlur(state: BuilderState, handler: (CustomEvent<Browser.Types.FocusEvent> -> unit)) =
        state.Attrs.Add("onIonBlur", box handler)
        state

    /// The `ionChange` event is fired when the user modifies the input's value. Unlike 
    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, handler: (CustomEvent<InputChangeEventDetail> -> unit)) =
        state.Attrs.Add("onIonChange", box handler)
        state

    /// Emitted when the input has focus.
    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, handler: (CustomEvent<Browser.Types.FocusEvent> -> unit)) =
        state.Attrs.Add("onIonFocus", box handler)
        state

    /// The `ionInput` event is fired each time the user modifies the input's value. Unl
    [<CustomOperation("onIonInput")>]
    member _.OnIonInput(state: BuilderState, handler: (CustomEvent<InputInputEventDetail> -> unit)) =
        state.Attrs.Add("onIonInput", box handler)
        state

    /// Slot: end - Content to display at the trailing edge of the input. (EXPERIMENTAL)
    /// Usage: Add slot="end" attribute to child element
    [<CustomOperation("slotEnd")>]
    member _.SlotEnd(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="end" to the child
        state.Children.Add(content)
        state

    /// Slot: label - The label text to associate with the input. Use the `labelPlacement` property to control where the label is placed relative to the input. Use this if you need to render a label with custom HTML. (EXPERIMENTAL)
    /// Usage: Add slot="label" attribute to child element
    [<CustomOperation("slotLabel")>]
    member _.SlotLabel(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="label" to the child
        state.Children.Add(content)
        state

    /// Slot: start - Content to display at the leading edge of the input. (EXPERIMENTAL)
    /// Usage: Add slot="start" attribute to child element
    [<CustomOperation("slotStart")>]
    member _.SlotStart(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="start" to the child
        state.Children.Add(content)
        state
