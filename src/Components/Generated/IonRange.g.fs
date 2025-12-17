// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-range>
type IonRangeBuilder() =
    inherit IonBuilderBase("ion-range")

    [<CustomOperation("activeBarStart")>]
    member _.ActiveBarStart(state: BuilderState, value: float) =
        state.Attrs.Add("activeBarStart", box value)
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

    [<CustomOperation("dualKnobs")>]
    member _.DualKnobs(state: BuilderState, value: bool) =
        state.Attrs.Add("dualKnobs", box value)
        state

    [<CustomOperation("dualKnobs'")>]
    member _.DualKnobsReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("dualKnobs", box accessor)
        state

    [<CustomOperation("label")>]
    member _.Label(state: BuilderState, value: string) =
        state.Attrs.Add("label", box value)
        state

    [<CustomOperation("labelPlacement")>]
    member _.LabelPlacement(state: BuilderState, value: LabelPlacement) =
        state.Attrs.Add("labelPlacement", box value)
        state

    [<CustomOperation("max")>]
    member _.Max(state: BuilderState, value: float) =
        state.Attrs.Add("max", box value)
        state

    [<CustomOperation("min")>]
    member _.Min(state: BuilderState, value: float) =
        state.Attrs.Add("min", box value)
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

    [<CustomOperation("onIonKnobMoveEnd")>]
    member _.OnIonKnobMoveEnd(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonKnobMoveEnd", box value)
        state

    [<CustomOperation("onIonKnobMoveStart")>]
    member _.OnIonKnobMoveStart(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonKnobMoveStart", box value)
        state

    [<CustomOperation("pin")>]
    member _.Pin(state: BuilderState, value: bool) =
        state.Attrs.Add("pin", box value)
        state

    [<CustomOperation("pin'")>]
    member _.PinReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("pin", box accessor)
        state

    [<CustomOperation("pinFormatter")>]
    member _.PinFormatter(state: BuilderState, value: string) =
        state.Attrs.Add("pinFormatter", box value)
        state

    [<CustomOperation("snaps")>]
    member _.Snaps(state: BuilderState, value: bool) =
        state.Attrs.Add("snaps", box value)
        state

    [<CustomOperation("snaps'")>]
    member _.SnapsReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("snaps", box accessor)
        state

    [<CustomOperation("step")>]
    member _.Step(state: BuilderState, value: float) =
        state.Attrs.Add("step", box value)
        state

    [<CustomOperation("ticks")>]
    member _.Ticks(state: BuilderState, value: bool) =
        state.Attrs.Add("ticks", box value)
        state

    [<CustomOperation("ticks'")>]
    member _.TicksReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("ticks", box accessor)
        state

    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state
