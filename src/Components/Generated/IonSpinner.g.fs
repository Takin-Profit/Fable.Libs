// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-spinner>
type IonSpinnerBuilder() =
    inherit IonBuilderBase("ion-spinner")

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
        state

    [<CustomOperation("duration")>]
    member _.Duration(state: BuilderState, value: float) =
        state.Attrs.Add("duration", box value)
        state

    [<CustomOperation("name")>]
    member _.Name(state: BuilderState, value: string) =
        state.Attrs.Add("name", box value)
        state

    [<CustomOperation("paused")>]
    member _.Paused(state: BuilderState, value: bool) =
        state.Attrs.Add("paused", box value)
        state

    [<CustomOperation("paused'")>]
    member _.PausedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("paused", box accessor)
        state
