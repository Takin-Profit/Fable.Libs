// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-segment-button>
type IonSegmentButtonBuilder() =
    inherit IonBuilderBase("ion-segment-button")

    [<CustomOperation("contentId")>]
    member _.ContentId(state: BuilderState, value: string) =
        state.Attrs.Add("contentId", box value)
        state

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("layout")>]
    member _.Layout(state: BuilderState, value: string) =
        state.Attrs.Add("layout", box value)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state

    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: string) =
        state.Attrs.Add("value", box value)
        state
