// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-progress-bar>
type IonProgressBarBuilder() =
    inherit IonBuilderBase("ion-progress-bar")

    [<CustomOperation("buffer")>]
    member _.Buffer(state: BuilderState, value: float) =
        state.Attrs.Add("buffer", box value)
        state

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("reversed")>]
    member _.Reversed(state: BuilderState, value: bool) =
        state.Attrs.Add("reversed", box value)
        state

    [<CustomOperation("reversed'")>]
    member _.ReversedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("reversed", box accessor)
        state

    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state

    [<CustomOperation("value")>]
    member _.Value(state: BuilderState, value: float) =
        state.Attrs.Add("value", box value)
        state
