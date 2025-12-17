// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-radio-group>
type IonRadioGroupBuilder() =
    inherit IonBuilderBase("ion-radio-group")

    [<CustomOperation("allowEmptySelection")>]
    member _.AllowEmptySelection(state: BuilderState, value: bool) =
        state.Attrs.Add("allowEmptySelection", box value)
        state

    [<CustomOperation("allowEmptySelection'")>]
    member _.AllowEmptySelectionReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("allowEmptySelection", box accessor)
        state

    [<CustomOperation("compareWith")>]
    member _.CompareWith(state: BuilderState, value: string) =
        state.Attrs.Add("compareWith", box value)
        state

    [<CustomOperation("errorText")>]
    member _.ErrorText(state: BuilderState, value: string) =
        state.Attrs.Add("errorText", box value)
        state

    [<CustomOperation("helperText")>]
    member _.HelperText(state: BuilderState, value: string) =
        state.Attrs.Add("helperText", box value)
        state

    [<CustomOperation("name")>]
    member _.Name(state: BuilderState, value: string) =
        state.Attrs.Add("name", box value)
        state

    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonChange", box value)
        state

    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state
