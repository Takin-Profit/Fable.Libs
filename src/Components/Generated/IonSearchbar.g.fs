// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-searchbar>
type IonSearchbarBuilder() =
    inherit IonBuilderBase("ion-searchbar")

    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    [<CustomOperation("autocapitalize")>]
    member _.Autocapitalize(state: BuilderState, value: string) =
        state.Attrs.Add("autocapitalize", box value)
        state

    [<CustomOperation("autocomplete")>]
    member _.Autocomplete(state: BuilderState, value: string) =
        state.Attrs.Add("autocomplete", box value)
        state

    [<CustomOperation("autocorrect")>]
    member _.Autocorrect(state: BuilderState, value: string) =
        state.Attrs.Add("autocorrect", box value)
        state

    [<CustomOperation("cancelButtonIcon")>]
    member _.CancelButtonIcon(state: BuilderState, value: string) =
        state.Attrs.Add("cancelButtonIcon", box value)
        state

    [<CustomOperation("cancelButtonText")>]
    member _.CancelButtonText(state: BuilderState, value: string) =
        state.Attrs.Add("cancelButtonText", box value)
        state

    [<CustomOperation("clearIcon")>]
    member _.ClearIcon(state: BuilderState, value: string) =
        state.Attrs.Add("clearIcon", box value)
        state

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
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

    [<CustomOperation("inputmode")>]
    member _.Inputmode(state: BuilderState, value: string) =
        state.Attrs.Add("inputmode", box value)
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

    [<CustomOperation("onIonCancel")>]
    member _.OnIonCancel(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonCancel", box value)
        state

    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonChange", box value)
        state

    [<CustomOperation("onIonClear")>]
    member _.OnIonClear(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonClear", box value)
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

    [<CustomOperation("searchIcon")>]
    member _.SearchIcon(state: BuilderState, value: string) =
        state.Attrs.Add("searchIcon", box value)
        state

    [<CustomOperation("showCancelButton")>]
    member _.ShowCancelButton(state: BuilderState, value: string) =
        state.Attrs.Add("showCancelButton", box value)
        state

    [<CustomOperation("showClearButton")>]
    member _.ShowClearButton(state: BuilderState, value: string) =
        state.Attrs.Add("showClearButton", box value)
        state

    [<CustomOperation("spellcheck")>]
    member _.Spellcheck(state: BuilderState, value: bool) =
        state.Attrs.Add("spellcheck", box value)
        state

    [<CustomOperation("spellcheck'")>]
    member _.SpellcheckReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("spellcheck", box accessor)
        state

    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: float) =
        state.Attrs.Add("type", box value)
        state

    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state
