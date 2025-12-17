// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-radio-group>
/// 
type IonRadioGroupBuilder() =
    inherit IonBuilderBase("ion-radio-group")

    /// If `true`, the radios can be deselected.
    [<CustomOperation("allowEmptySelection")>]
    member _.AllowEmptySelection(state: BuilderState, value: bool) =
        state.Attrs.Add("allow-empty-selection", box value)
        state

    [<CustomOperation("allowEmptySelection'")>]
    member _.AllowEmptySelectionReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("allow-empty-selection", box accessor)
        state

    /// This property allows developers to specify a custom function or property name fo
    [<CustomOperation("compareWith")>]
    member _.CompareWith(state: BuilderState, value: obj) =
        state.Attrs.Add("compare-with", box value)
        state

    /// The error text to display at the top of the radio group.
    [<CustomOperation("errorText")>]
    member _.ErrorText(state: BuilderState, value: string) =
        state.Attrs.Add("error-text", box value)
        state

    /// The helper text to display at the top of the radio group.
    [<CustomOperation("helperText")>]
    member _.HelperText(state: BuilderState, value: string) =
        state.Attrs.Add("helper-text", box value)
        state

    /// The name of the control, which is submitted with the form data.
    [<CustomOperation("name")>]
    member _.Name(state: BuilderState, value: string) =
        state.Attrs.Add("name", box value)
        state

    /// the value of the radio group.
    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state

    /// Emitted when the value has changed.  This event will not emit when programmatica
    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, handler: (CustomEvent<obj> -> unit)) =
        state.Attrs.Add("onIonChange", box handler)
        state
