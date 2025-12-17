// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-input-otp>
type IonInputOtpBuilder() =
    inherit IonBuilderBase("ion-input-otp")

    [<CustomOperation("autocapitalize")>]
    member _.Autocapitalize(state: BuilderState, value: string) =
        state.Attrs.Add("autocapitalize", box value)
        state

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
        state

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("fill")>]
    member _.Fill(state: BuilderState, value: IonFill) =
        state.Attrs.Add("fill", box value)
        state

    [<CustomOperation("inputmode")>]
    member _.Inputmode(state: BuilderState, value: string) =
        state.Attrs.Add("inputmode", box value)
        state

    [<CustomOperation("length")>]
    member _.Length(state: BuilderState, value: float) =
        state.Attrs.Add("length", box value)
        state

    [<CustomOperation("onIonBlur")>]
    member _.OnIonBlur(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonBlur", box value)
        state

    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonChange", box value)
        state

    [<CustomOperation("onIonComplete")>]
    member _.OnIonComplete(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonComplete", box value)
        state

    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonFocus", box value)
        state

    [<CustomOperation("onIonInput")>]
    member _.OnIonInput(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonInput", box value)
        state

    [<CustomOperation("pattern")>]
    member _.Pattern(state: BuilderState, value: string) =
        state.Attrs.Add("pattern", box value)
        state

    [<CustomOperation("readonly")>]
    member _.Readonly(state: BuilderState, value: bool) =
        state.Attrs.Add("readonly", box value)
        state

    [<CustomOperation("readonly'")>]
    member _.ReadonlyReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("readonly", box accessor)
        state

    [<CustomOperation("separators")>]
    member _.Separators(state: BuilderState, value: obj array) =
        state.Attrs.Add("separators", box value)
        state

    [<CustomOperation("shape")>]
    member _.Shape(state: BuilderState, value: ButtonShape) =
        state.Attrs.Add("shape", box value)
        state

    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, value: IonSize) =
        state.Attrs.Add("size", box value)
        state

    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: float) =
        state.Attrs.Add("type", box value)
        state

    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state
