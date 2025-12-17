// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-input-otp>
/// 
type IonInputOtpBuilder() =
    inherit IonBuilderBase("ion-input-otp")

    /// Indicates whether and how the text value should be automatically capitalized as 
    [<CustomOperation("autocapitalize")>]
    member _.Autocapitalize(state: BuilderState, value: string) =
        state.Attrs.Add("autocapitalize", box value)
        state

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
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

    /// The fill for the input boxes. If `"solid"` the input boxes will have a backgroun
    [<CustomOperation("fill")>]
    member _.Fill(state: BuilderState, value: string) =
        state.Attrs.Add("fill", box value)
        state

    /// A hint to the browser for which keyboard to display. Possible values: `"none"`, 
    [<CustomOperation("inputmode")>]
    member _.Inputmode(state: BuilderState, value: string) =
        state.Attrs.Add("inputmode", box value)
        state

    /// The number of input boxes to display.
    [<CustomOperation("length")>]
    member _.Length(state: BuilderState, value: float) =
        state.Attrs.Add("length", box value)
        state

    /// A regex pattern string for allowed characters. Defaults based on type.  For numb
    [<CustomOperation("pattern")>]
    member _.Pattern(state: BuilderState, value: string) =
        state.Attrs.Add("pattern", box value)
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

    /// Where separators should be shown between input boxes. Can be a comma-separated s
    [<CustomOperation("separators")>]
    member _.Separators(state: BuilderState, value: float) =
        state.Attrs.Add("separators", box value)
        state

    /// The shape of the input boxes. If "round" they will have an increased border radi
    [<CustomOperation("shape")>]
    member _.Shape(state: BuilderState, value: string) =
        state.Attrs.Add("shape", box value)
        state

    /// The size of the input boxes.
    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, value: string) =
        state.Attrs.Add("size", box value)
        state

    /// The type of input allowed in the input boxes.
    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state

    /// The value of the input group.
    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state

    /// Emitted when the input group loses focus.
    [<CustomOperation("onIonBlur")>]
    member _.OnIonBlur(state: BuilderState, handler: (CustomEvent<Browser.Types.FocusEvent> -> unit)) =
        state.Attrs.Add("onIonBlur", box handler)
        state

    /// The `ionChange` event is fired when the user modifies the input's value. Unlike 
    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, handler: (CustomEvent<InputOtpChangeEventDetail> -> unit)) =
        state.Attrs.Add("onIonChange", box handler)
        state

    /// Emitted when all input boxes have been filled with valid values.
    [<CustomOperation("onIonComplete")>]
    member _.OnIonComplete(state: BuilderState, handler: (CustomEvent<InputOtpCompleteEventDetail> -> unit)) =
        state.Attrs.Add("onIonComplete", box handler)
        state

    /// Emitted when the input group has focus.
    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, handler: (CustomEvent<Browser.Types.FocusEvent> -> unit)) =
        state.Attrs.Add("onIonFocus", box handler)
        state

    /// The `ionInput` event is fired each time the user modifies the input's value. Unl
    [<CustomOperation("onIonInput")>]
    member _.OnIonInput(state: BuilderState, handler: (CustomEvent<InputOtpInputEventDetail> -> unit)) =
        state.Attrs.Add("onIonInput", box handler)
        state
