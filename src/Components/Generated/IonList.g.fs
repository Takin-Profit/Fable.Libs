// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-list>
type IonListBuilder() =
    inherit IonBuilderBase("ion-list")

    [<CustomOperation("inset")>]
    member _.Inset(state: BuilderState, value: bool) =
        state.Attrs.Add("inset", box value)
        state

    [<CustomOperation("inset'")>]
    member _.InsetReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("inset", box accessor)
        state

    [<CustomOperation("lines")>]
    member _.Lines(state: BuilderState, value: string) =
        state.Attrs.Add("lines", box value)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state
