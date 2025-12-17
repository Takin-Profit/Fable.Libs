// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-radio>
type IonRadioBuilder() =
    inherit IonBuilderBase("ion-radio")

    [<CustomOperation("alignment")>]
    member _.Alignment(state: BuilderState, value: string) =
        state.Attrs.Add("alignment", box value)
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

    [<CustomOperation("justify")>]
    member _.Justify(state: BuilderState, value: string) =
        state.Attrs.Add("justify", box value)
        state

    [<CustomOperation("labelPlacement")>]
    member _.LabelPlacement(state: BuilderState, value: LabelPlacement) =
        state.Attrs.Add("labelPlacement", box value)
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

    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonFocus", box value)
        state

    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state
