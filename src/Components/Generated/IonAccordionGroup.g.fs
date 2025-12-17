// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-accordion-group>
type IonAccordionGroupBuilder() =
    inherit IonBuilderBase("ion-accordion-group")

    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("expand")>]
    member _.Expand(state: BuilderState, value: ButtonExpand) =
        state.Attrs.Add("expand", box value)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("multiple")>]
    member _.Multiple(state: BuilderState, value: bool) =
        state.Attrs.Add("multiple", box value)
        state

    [<CustomOperation("multiple'")>]
    member _.MultipleReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("multiple", box accessor)
        state

    [<CustomOperation("onIonChange")>]
    member _.OnIonChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonChange", box value)
        state

    [<CustomOperation("readonly")>]
    member _.Readonly(state: BuilderState, value: bool) =
        state.Attrs.Add("readonly", box value)
        state

    [<CustomOperation("readonly'")>]
    member _.ReadonlyReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("readonly", box accessor)
        state

    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: obj array) =
        state.Attrs.Add("value", box value)
        state
