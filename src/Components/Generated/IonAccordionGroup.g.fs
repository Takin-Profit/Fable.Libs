// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-accordion-group>
/// 
type IonAccordionGroupBuilder() =
    inherit IonBuilderBase("ion-accordion-group")

    /// If `true`, all accordions inside of the accordion group will animate when expand
    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    /// If `true`, the accordion group cannot be interacted with.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// Describes the expansion behavior for each accordion. Possible values are `"compa
    [<CustomOperation("expand")>]
    member _.Expand(state: BuilderState, value: string) =
        state.Attrs.Add("expand", box value)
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

    /// If `true`, the accordion group can have multiple accordion components expanded a
    [<CustomOperation("multiple")>]
    member _.Multiple(state: BuilderState, value: bool) =
        state.Attrs.Add("multiple", box value)
        state

    [<CustomOperation("multiple'")>]
    member _.MultipleReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("multiple", box accessor)
        state

    /// If `true`, the accordion group cannot be interacted with, but does not alter the
    [<CustomOperation("readonly")>]
    member _.Readonly(state: BuilderState, value: bool) =
        state.Attrs.Add("readonly", box value)
        state

    [<CustomOperation("readonly'")>]
    member _.ReadonlyReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("readonly", box accessor)
        state

    /// The value of the accordion group. This controls which accordions are expanded. T
    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state

    /// Emitted when the value property has changed as a result of a user action such as
    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, handler: (CustomEvent<obj> -> unit)) =
        state.Attrs.Add("onIonChange", box handler)
        state
