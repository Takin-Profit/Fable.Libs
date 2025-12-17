// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-textarea>
type IonTextareaBuilder() =
    inherit IonBuilderBase("ion-textarea")

    [<CustomOperation("autoGrow")>]
    member _.AutoGrow(state: BuilderState, value: bool) =
        state.Attrs.Add("autoGrow", box value)
        state

    [<CustomOperation("autoGrow'")>]
    member _.AutoGrowReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("autoGrow", box accessor)
        state

    [<CustomOperation("autocapitalize")>]
    member _.Autocapitalize(state: BuilderState, value: string) =
        state.Attrs.Add("autocapitalize", box value)
        state

    [<CustomOperation("autofocus")>]
    member _.Autofocus(state: BuilderState, value: bool) =
        state.Attrs.Add("autofocus", box value)
        state

    [<CustomOperation("autofocus'")>]
    member _.AutofocusReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("autofocus", box accessor)
        state

    [<CustomOperation("clearOnEdit")>]
    member _.ClearOnEdit(state: BuilderState, value: bool) =
        state.Attrs.Add("clearOnEdit", box value)
        state

    [<CustomOperation("clearOnEdit'")>]
    member _.ClearOnEditReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("clearOnEdit", box accessor)
        state

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
        state

    [<CustomOperation("cols")>]
    member _.Cols(state: BuilderState, value: float) =
        state.Attrs.Add("cols", box value)
        state

    [<CustomOperation("counter")>]
    member _.Counter(state: BuilderState, value: bool) =
        state.Attrs.Add("counter", box value)
        state

    [<CustomOperation("counter'")>]
    member _.CounterReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("counter", box accessor)
        state

    [<CustomOperation("counterFormatter")>]
    member _.CounterFormatter(state: BuilderState, value: obj) =
        state.Attrs.Add("counterFormatter", box value)
        state

    [<CustomOperation("debounce")>]
    member _.Debounce(state: BuilderState, value: float) =
        state.Attrs.Add("debounce", box value)
        state

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("enterkeyhint")>]
    member _.Enterkeyhint(state: BuilderState, value: string) =
        state.Attrs.Add("enterkeyhint", box value)
        state

    [<CustomOperation("errorText")>]
    member _.ErrorText(state: BuilderState, value: string) =
        state.Attrs.Add("errorText", box value)
        state

    [<CustomOperation("fill")>]
    member _.Fill(state: BuilderState, value: IonFill) =
        state.Attrs.Add("fill", box value)
        state

    [<CustomOperation("helperText")>]
    member _.HelperText(state: BuilderState, value: string) =
        state.Attrs.Add("helperText", box value)
        state

    [<CustomOperation("inputmode")>]
    member _.Inputmode(state: BuilderState, value: string) =
        state.Attrs.Add("inputmode", box value)
        state

    [<CustomOperation("label")>]
    member _.Label(state: BuilderState, value: string) =
        state.Attrs.Add("label", box value)
        state

    [<CustomOperation("labelPlacement")>]
    member _.LabelPlacement(state: BuilderState, value: LabelPlacement) =
        state.Attrs.Add("labelPlacement", box value)
        state

    [<CustomOperation("maxlength")>]
    member _.Maxlength(state: BuilderState, value: float) =
        state.Attrs.Add("maxlength", box value)
        state

    [<CustomOperation("minlength")>]
    member _.Minlength(state: BuilderState, value: float) =
        state.Attrs.Add("minlength", box value)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("name")>]
    member _.Name(state: BuilderState, value: string) =
        state.Attrs.Add("name", box value)
        state

    [<CustomOperation("onIonBlur")>]
    member _.OnIonBlur(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonBlur", box value)
        state

    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonChange", box value)
        state

    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonFocus", box value)
        state

    [<CustomOperation("onIonInput")>]
    member _.OnIonInput(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonInput", box value)
        state

    [<CustomOperation("placeholder")>]
    member _.Placeholder(state: BuilderState, value: string) =
        state.Attrs.Add("placeholder", box value)
        state

    [<CustomOperation("readonly")>]
    member _.Readonly(state: BuilderState, value: bool) =
        state.Attrs.Add("readonly", box value)
        state

    [<CustomOperation("readonly'")>]
    member _.ReadonlyReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("readonly", box accessor)
        state

    [<CustomOperation("required")>]
    member _.Required(state: BuilderState, value: bool) =
        state.Attrs.Add("required", box value)
        state

    [<CustomOperation("required'")>]
    member _.RequiredReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("required", box accessor)
        state

    [<CustomOperation("rows")>]
    member _.Rows(state: BuilderState, value: float) =
        state.Attrs.Add("rows", box value)
        state

    [<CustomOperation("shape")>]
    member _.Shape(state: BuilderState, value: ButtonShape) =
        state.Attrs.Add("shape", box value)
        state

    [<CustomOperation("spellcheck")>]
    member _.Spellcheck(state: BuilderState, value: bool) =
        state.Attrs.Add("spellcheck", box value)
        state

    [<CustomOperation("spellcheck'")>]
    member _.SpellcheckReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("spellcheck", box accessor)
        state

    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state

    [<CustomOperation("wrap")>]
    member _.Wrap(state: BuilderState, value: string) =
        state.Attrs.Add("wrap", box value)
        state
