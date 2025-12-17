// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-searchbar>
/// 
type IonSearchbarBuilder() =
    inherit IonBuilderBase("ion-searchbar")

    /// If `true`, enable searchbar animation.
    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    /// Indicates whether and how the text value should be automatically capitalized as 
    [<CustomOperation("autocapitalize")>]
    member _.Autocapitalize(state: BuilderState, value: string) =
        state.Attrs.Add("autocapitalize", box value)
        state

    /// Set the input's autocomplete property.
    [<CustomOperation("autocomplete")>]
    member _.Autocomplete(state: BuilderState, value: string) =
        state.Attrs.Add("autocomplete", box value)
        state

    /// Set the input's autocorrect property.
    [<CustomOperation("autocorrect")>]
    member _.Autocorrect(state: BuilderState, value: string) =
        state.Attrs.Add("autocorrect", box value)
        state

    /// Set the cancel button icon. Only applies to `md` mode. Defaults to `arrow-back-s
    [<CustomOperation("cancelButtonIcon")>]
    member _.CancelButtonIcon(state: BuilderState, value: string) =
        state.Attrs.Add("cancel-button-icon", box value)
        state

    /// Set the cancel button text. Only applies to `ios` mode.
    [<CustomOperation("cancelButtonText")>]
    member _.CancelButtonText(state: BuilderState, value: string) =
        state.Attrs.Add("cancel-button-text", box value)
        state

    /// Set the clear icon. Defaults to `close-circle` for `ios` and `close-sharp` for `
    [<CustomOperation("clearIcon")>]
    member _.ClearIcon(state: BuilderState, value: string) =
        state.Attrs.Add("clear-icon", box value)
        state

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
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

    /// A hint to the browser for which keyboard to display. Possible values: `"none"`, 
    [<CustomOperation("inputmode")>]
    member _.Inputmode(state: BuilderState, value: string) =
        state.Attrs.Add("inputmode", box value)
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

    /// If used in a form, set the name of the control, which is submitted with the form
    [<CustomOperation("name")>]
    member _.Name(state: BuilderState, value: string) =
        state.Attrs.Add("name", box value)
        state

    /// Set the input's placeholder. `placeholder` can accept either plaintext or HTML a
    [<CustomOperation("placeholder")>]
    member _.Placeholder(state: BuilderState, value: string) =
        state.Attrs.Add("placeholder", box value)
        state

    /// The icon to use as the search icon. Defaults to `search-outline` in `ios` mode a
    [<CustomOperation("searchIcon")>]
    member _.SearchIcon(state: BuilderState, value: string) =
        state.Attrs.Add("search-icon", box value)
        state

    /// Sets the behavior for the cancel button. Defaults to `"never"`. Setting to `"foc
    [<CustomOperation("showCancelButton")>]
    member _.ShowCancelButton(state: BuilderState, value: string) =
        state.Attrs.Add("show-cancel-button", box value)
        state

    /// Sets the behavior for the clear button. Defaults to `"focus"`. Setting to `"focu
    [<CustomOperation("showClearButton")>]
    member _.ShowClearButton(state: BuilderState, value: string) =
        state.Attrs.Add("show-clear-button", box value)
        state

    /// If `true`, enable spellcheck on the input.
    [<CustomOperation("spellcheck")>]
    member _.Spellcheck(state: BuilderState, value: bool) =
        state.Attrs.Add("spellcheck", box value)
        state

    [<CustomOperation("spellcheck'")>]
    member _.SpellcheckReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("spellcheck", box accessor)
        state

    /// Set the type of the input.
    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state

    /// the value of the searchbar.
    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state

    /// Emitted when the input loses focus.
    [<CustomOperation("onIonBlur")>]
    member _.OnIonBlur(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonBlur", box handler)
        state

    /// Emitted when the cancel button is clicked.
    [<CustomOperation("onIonCancel")>]
    member _.OnIonCancel(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonCancel", box handler)
        state

    /// The `ionChange` event is fired for `<ion-searchbar>` elements when the user modi
    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, handler: (CustomEvent<SearchbarChangeEventDetail> -> unit)) =
        state.Attrs.Add("onIonChange", box handler)
        state

    /// Emitted when the clear input button is clicked.
    [<CustomOperation("onIonClear")>]
    member _.OnIonClear(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonClear", box handler)
        state

    /// Emitted when the input has focus.
    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonFocus", box handler)
        state

    /// Emitted when the `value` of the `ion-searchbar` element has changed.
    [<CustomOperation("onIonInput")>]
    member _.OnIonInput(state: BuilderState, handler: (CustomEvent<SearchbarInputEventDetail> -> unit)) =
        state.Attrs.Add("onIonInput", box handler)
        state
