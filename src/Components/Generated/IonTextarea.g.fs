// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-textarea>
/// 
type IonTextareaBuilder() =
    inherit IonBuilderBase("ion-textarea")

    /// If `true`, the textarea container will grow and shrink based on the contents of 
    [<CustomOperation("autoGrow")>]
    member _.AutoGrow(state: BuilderState, value: bool) =
        state.Attrs.Add("auto-grow", box value)
        state

    [<CustomOperation("autoGrow'")>]
    member _.AutoGrowReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("auto-grow", box accessor)
        state

    /// Indicates whether and how the text value should be automatically capitalized as 
    [<CustomOperation("autocapitalize")>]
    member _.Autocapitalize(state: BuilderState, value: string) =
        state.Attrs.Add("autocapitalize", box value)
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

    /// If `true`, the value will be cleared after focus upon edit.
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

    /// The visible width of the text control, in average character widths. If it is spe
    [<CustomOperation("cols")>]
    member _.Cols(state: BuilderState, value: float) =
        state.Attrs.Add("cols", box value)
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

    /// If `true`, the user cannot interact with the textarea.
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

    /// Text that is placed under the textarea and displayed when an error is detected.
    [<CustomOperation("errorText")>]
    member _.ErrorText(state: BuilderState, value: string) =
        state.Attrs.Add("error-text", box value)
        state

    /// The fill for the item. If `"solid"` the item will have a background. If `"outlin
    [<CustomOperation("fill")>]
    member _.Fill(state: BuilderState, value: string) =
        state.Attrs.Add("fill", box value)
        state

    /// Text that is placed under the textarea and displayed when no error is detected.
    [<CustomOperation("helperText")>]
    member _.HelperText(state: BuilderState, value: string) =
        state.Attrs.Add("helper-text", box value)
        state

    /// A hint to the browser for which keyboard to display. Possible values: `"none"`, 
    [<CustomOperation("inputmode")>]
    member _.Inputmode(state: BuilderState, value: string) =
        state.Attrs.Add("inputmode", box value)
        state

    /// The visible label associated with the textarea.  Use this if you need to render 
    [<CustomOperation("label")>]
    member _.Label(state: BuilderState, value: string) =
        state.Attrs.Add("label", box value)
        state

    /// Where to place the label relative to the textarea. `"start"`: The label will app
    [<CustomOperation("labelPlacement")>]
    member _.LabelPlacement(state: BuilderState, value: string) =
        state.Attrs.Add("label-placement", box value)
        state

    /// This attribute specifies the maximum number of characters that the user can ente
    [<CustomOperation("maxlength")>]
    member _.Maxlength(state: BuilderState, value: float) =
        state.Attrs.Add("maxlength", box value)
        state

    /// This attribute specifies the minimum number of characters that the user can ente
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

    /// The name of the control, which is submitted with the form data.
    [<CustomOperation("name")>]
    member _.Name(state: BuilderState, value: string) =
        state.Attrs.Add("name", box value)
        state

    /// Instructional text that shows before the input has a value.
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

    /// The number of visible text lines for the control.
    [<CustomOperation("rows")>]
    member _.Rows(state: BuilderState, value: float) =
        state.Attrs.Add("rows", box value)
        state

    /// The shape of the textarea. If "round" it will have an increased border radius.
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

    /// The value of the textarea.
    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state

    /// Indicates how the control wraps text.
    [<CustomOperation("wrap")>]
    member _.Wrap(state: BuilderState, value: string) =
        state.Attrs.Add("wrap", box value)
        state

    /// Emitted when the input loses focus.
    [<CustomOperation("onIonBlur")>]
    member _.OnIonBlur(state: BuilderState, handler: (CustomEvent<Browser.Types.FocusEvent> -> unit)) =
        state.Attrs.Add("onIonBlur", box handler)
        state

    /// The `ionChange` event is fired when the user modifies the textarea's value. Unli
    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, handler: (CustomEvent<TextareaChangeEventDetail> -> unit)) =
        state.Attrs.Add("onIonChange", box handler)
        state

    /// Emitted when the input has focus.
    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, handler: (CustomEvent<Browser.Types.FocusEvent> -> unit)) =
        state.Attrs.Add("onIonFocus", box handler)
        state

    /// The `ionInput` event is fired each time the user modifies the textarea's value. 
    [<CustomOperation("onIonInput")>]
    member _.OnIonInput(state: BuilderState, handler: (CustomEvent<TextareaInputEventDetail> -> unit)) =
        state.Attrs.Add("onIonInput", box handler)
        state

    /// Slot: end - Content to display at the trailing edge of the textarea. (EXPERIMENTAL)
    /// Usage: Add slot="end" attribute to child element
    [<CustomOperation("slotEnd")>]
    member _.SlotEnd(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="end" to the child
        state.Children.Add(content)
        state

    /// Slot: label - The label text to associate with the textarea. Use the `labelPlacement` property to control where the label is placed relative to the textarea. Use this if you need to render a label with custom HTML. (EXPERIMENTAL)
    /// Usage: Add slot="label" attribute to child element
    [<CustomOperation("slotLabel")>]
    member _.SlotLabel(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="label" to the child
        state.Children.Add(content)
        state

    /// Slot: start - Content to display at the leading edge of the textarea. (EXPERIMENTAL)
    /// Usage: Add slot="start" attribute to child element
    [<CustomOperation("slotStart")>]
    member _.SlotStart(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="start" to the child
        state.Children.Add(content)
        state
